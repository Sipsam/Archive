#include <windows.h>
#include <d3d11.h>
#include <dwmapi.h>
#include <dxgi1_6.h>
#include <windows.graphics.capture.interop.h>
#include <windows.graphics.directx.direct3d11.interop.h>
#include <winrt/Windows.Foundation.Metadata.h>
#include <winrt/Windows.Graphics.Capture.h>
#include <winrt/Windows.Graphics.DirectX.Direct3D11.h>

#include <chrono>
#include <filesystem>
#include <fstream>
#include <iostream>
#include <stdexcept>
#include <string>

using namespace winrt;
using namespace winrt::Windows::Graphics::Capture;
using namespace winrt::Windows::Graphics::DirectX;
using namespace winrt::Windows::Graphics::DirectX::Direct3D11;
using winrt::Windows::Foundation::Metadata::ApiInformation;

namespace
{
    struct Window
    {
        HWND handle;
        DWORD pid;
        UINT dpi;
        RECT client;
        RECT visibleFrame;
    };

    Window ReadWindow(HWND handle, DWORD requestedPid)
    {
        Window window{handle};
        POINT origin{};
        if (!GetWindowThreadProcessId(handle, &window.pid) || window.pid != requestedPid ||
            !IsWindowVisible(handle) || IsIconic(handle) ||
            !GetClientRect(handle, &window.client) || !ClientToScreen(handle, &origin))
            throw std::runtime_error("The requested Player window is unavailable");
        window.dpi = GetDpiForWindow(handle);
        OffsetRect(&window.client, origin.x, origin.y);
        check_hresult(DwmGetWindowAttribute(handle, DWMWA_EXTENDED_FRAME_BOUNDS,
            &window.visibleFrame, sizeof(window.visibleFrame)));
        return window;
    }

    void Record(HWND handle, DWORD pid, int seconds, int fps, const std::filesystem::path& root)
    {
        if (!SetProcessDpiAwarenessContext(DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2))
            throw_last_error();
        if (!GraphicsCaptureSession::IsSupported()) throw std::runtime_error("WGC is unavailable");
        const auto window = ReadWindow(handle, pid);
        const auto& client = window.client;
        const auto& bounds = window.visibleFrame;
        const LONG width = client.right - client.left;
        const LONG height = client.bottom - client.top;
        if (width < 320 || height < 180 || width > 2560 || height > 1440 ||
            !EqualRect(&client, &bounds))
            throw std::runtime_error("Use a borderless Player at the requested capture size");
        const auto activation = get_activation_factory<GraphicsCaptureItem, IGraphicsCaptureItemInterop>();
        GraphicsCaptureItem item{nullptr};
        check_hresult(activation->CreateForWindow(handle, guid_of<GraphicsCaptureItem>(), put_abi(item)));
        if (item.Size().Width != width || item.Size().Height != height)
            throw std::runtime_error("WGC size differs from the Player client area");

        com_ptr<ID3D11Device> device;
        com_ptr<ID3D11DeviceContext> context;
        check_hresult(D3D11CreateDevice(nullptr, D3D_DRIVER_TYPE_HARDWARE, nullptr,
            D3D11_CREATE_DEVICE_BGRA_SUPPORT, nullptr, 0, D3D11_SDK_VERSION,
            device.put(), nullptr, context.put()));
        auto dxgi = device.as<IDXGIDevice>();
        com_ptr<IDXGIAdapter> adapter;
        check_hresult(dxgi->GetAdapter(adapter.put()));
        DXGI_ADAPTER_DESC adapterDescription{};
        check_hresult(adapter->GetDesc(&adapterDescription));
        const auto monitor = MonitorFromWindow(handle, MONITOR_DEFAULTTONEAREST);
        DXGI_OUTPUT_DESC1 outputDescription{};
        bool foundOutput = false;
        for (UINT index = 0; !foundOutput; ++index)
        {
            com_ptr<IDXGIOutput> output;
            const auto result = adapter->EnumOutputs(index, output.put());
            if (result == DXGI_ERROR_NOT_FOUND) break;
            check_hresult(result);
            DXGI_OUTPUT_DESC desc{};
            check_hresult(output->GetDesc(&desc));
            if (desc.Monitor != monitor) continue;
            check_hresult(output.as<IDXGIOutput6>()->GetDesc1(&outputDescription));
            foundOutput = true;
        }
        if (!foundOutput || outputDescription.ColorSpace != DXGI_COLOR_SPACE_RGB_FULL_G22_NONE_P709)
            throw std::runtime_error("The capture monitor did not report SDR BT.709");
        std::ofstream graphics(root / L"capture-device.txt");
        graphics.exceptions(std::ios::badbit | std::ios::failbit);
        graphics << to_string(adapterDescription.Description) << "\nD3D11\nSDR RGB BT.709\n";
        graphics.close();
        com_ptr<IInspectable> inspectable;
        check_hresult(CreateDirect3D11DeviceFromDXGIDevice(dxgi.get(), inspectable.put()));
        auto pool = Direct3D11CaptureFramePool::CreateFreeThreaded(inspectable.as<IDirect3DDevice>(),
            DirectXPixelFormat::B8G8R8A8UIntNormalized, 2, item.Size());
        auto session = pool.CreateCaptureSession(item);
        if (!ApiInformation::IsPropertyPresent(L"Windows.Graphics.Capture.GraphicsCaptureSession",
            L"IsCursorCaptureEnabled")) throw std::runtime_error("WGC cursor exclusion is unavailable");
        session.IsCursorCaptureEnabled(false);
        if (ApiInformation::IsPropertyPresent(L"Windows.Graphics.Capture.GraphicsCaptureSession", L"MinUpdateInterval"))
            session.MinUpdateInterval(winrt::Windows::Foundation::TimeSpan{10'000'000 / fps});

        D3D11_TEXTURE2D_DESC description{};
        description.Width = width;
        description.Height = height;
        description.Format = DXGI_FORMAT_B8G8R8A8_UNORM;
        description.ArraySize = description.MipLevels = description.SampleDesc.Count = 1;
        description.Usage = D3D11_USAGE_STAGING;
        description.CPUAccessFlags = D3D11_CPU_ACCESS_READ;
        com_ptr<ID3D11Texture2D> staging;
        check_hresult(device->CreateTexture2D(&description, nullptr, staging.put()));

        std::ofstream raw(root / L"frames.bgra", std::ios::binary);
        std::ofstream clock(root / L"video-clock.csv");
        std::ofstream rejected(root / L"wgc-rejected.csv");
        raw.exceptions(std::ios::badbit | std::ios::failbit);
        clock.exceptions(std::ios::badbit | std::ios::failbit);
        rejected.exceptions(std::ios::badbit | std::ios::failbit);
        clock << "frame,qpc100ns,foregroundHwnd\n";
        rejected << "afterOutputFrame,qpc100ns,reason\n";
        std::ofstream geometry(root / L"window.csv");
        geometry.exceptions(std::ios::badbit | std::ios::failbit);
        geometry << "hwnd,pid,dpi,left,top,width,height\n" << reinterpret_cast<uintptr_t>(handle)
                 << ',' << window.pid << ',' << window.dpi << ',' << client.left << ',' << client.top
                 << ',' << width << ',' << height << '\n';
        geometry.close();

        winrt::handle frameReady{CreateEventW(nullptr, FALSE, FALSE, nullptr)};
        if (!frameReady) throw_last_error();
        auto signal = pool.FrameArrived(auto_revoke, [ready = frameReady.get()](auto&&, auto&&)
        {
            SetEvent(ready);
        });
        session.StartCapture();
        auto deadline = std::chrono::steady_clock::now() + std::chrono::seconds(5);
        int count = 0;
        int64_t previous = 0;
        while (std::chrono::steady_clock::now() < deadline)
        {
            auto frame = pool.TryGetNextFrame();
            if (!frame)
            {
                if (WaitForSingleObject(frameReady.get(), 50) == WAIT_FAILED) throw_last_error();
                continue;
            }
            const auto observed = ReadWindow(handle, pid);
            const auto size = frame.ContentSize();
            if (size.Width != width || size.Height != height || !EqualRect(&observed.client, &client))
                throw std::runtime_error("Player client area changed during capture");
            const auto qpc = frame.SystemRelativeTime().count();
            if (qpc <= previous)
            {
                rejected << count - 1 << ',' << qpc << ',' << (qpc == previous ? "DUPLICATE_TIMESTAMP" : "REVERSED_TIMESTAMP") << '\n';
                continue;
            }
            if (count == 0) deadline = std::chrono::steady_clock::now() + std::chrono::seconds(seconds);
            previous = qpc;
            auto surface = frame.Surface().as<::Windows::Graphics::DirectX::Direct3D11::IDirect3DDxgiInterfaceAccess>();
            com_ptr<ID3D11Texture2D> texture;
            check_hresult(surface->GetInterface(__uuidof(ID3D11Texture2D), texture.put_void()));
            context->CopyResource(staging.get(), texture.get());
            frame.Close();
            D3D11_MAPPED_SUBRESOURCE mapped;
            check_hresult(context->Map(staging.get(), 0, D3D11_MAP_READ, 0, &mapped));
            const auto* row = static_cast<const char*>(mapped.pData);
            const auto rowBytes = static_cast<size_t>(width) * 4;
            if (mapped.RowPitch == rowBytes)
                raw.write(row, rowBytes * height);
            else
            {
                for (LONG y = 0; y < height; ++y)
                    raw.write(row + static_cast<size_t>(y) * mapped.RowPitch, rowBytes);
            }
            context->Unmap(staging.get(), 0);
            clock << count++ << ',' << qpc << ',' << reinterpret_cast<uintptr_t>(GetForegroundWindow()) << '\n';
        }
        raw.close();
        clock.close();
        rejected.close();
        signal.revoke();
        session.Close();
        pool.Close();
        if (count < 2) throw std::runtime_error("WGC returned fewer than two frames");
    }
}

int wmain(int argc, wchar_t** argv)
{
    if (argc != 6)
    {
        std::cerr << "Usage: TrailerWindowCapture HWND PID seconds max-fps take-directory\n";
        return 2;
    }
    try
    {
        const auto handle = reinterpret_cast<HWND>(std::stoull(argv[1]));
        const auto pid = std::stoul(argv[2]);
        const auto seconds = std::stoi(argv[3]);
        const auto fps = std::stoi(argv[4]);
        if (!pid || seconds < 1 || seconds > 30 || (fps != 30 && fps != 60))
            throw std::runtime_error("Invalid PID, duration or FPS");
        init_apartment(apartment_type::multi_threaded);
        Record(handle, pid, seconds, fps, argv[5]);
        uninit_apartment();
        return 0;
    }
    catch (const hresult_error& error)
    {
        std::wcerr << L"WGC error 0x" << std::hex << static_cast<uint32_t>(error.code()) << L": " << error.message().c_str() << L'\n';
    }
    catch (const std::exception& error)
    {
        std::cerr << error.what() << '\n';
    }
    return 1;
}
