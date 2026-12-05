#include <windows.h>
#include <audioclient.h>
#include <audioclientactivationparams.h>
#include <mmdeviceapi.h>
#include <wrl.h>

#include <algorithm>
#include <array>
#include <chrono>
#include <cstdint>
#include <filesystem>
#include <fstream>
#include <iostream>
#include <stdexcept>
#include <string>

using Microsoft::WRL::ComPtr;

namespace
{
    void Check(HRESULT result)
    {
        if (FAILED(result)) throw result;
    }

    struct Handle
    {
        HANDLE value;
        explicit Handle(HANDLE handle) : value(handle)
        {
            if (!value) Check(HRESULT_FROM_WIN32(GetLastError()));
        }
        ~Handle() { CloseHandle(value); }
        Handle(const Handle&) = delete;
        Handle& operator=(const Handle&) = delete;
    };

    class Activation final : public Microsoft::WRL::RuntimeClass<
        Microsoft::WRL::RuntimeClassFlags<Microsoft::WRL::ClassicCom>,
        IActivateAudioInterfaceCompletionHandler, Microsoft::WRL::FtmBase>
    {
    public:
        Handle done{CreateEventW(nullptr, FALSE, FALSE, nullptr)};
        HRESULT result = E_PENDING;
        ComPtr<IAudioClient> client;

        STDMETHOD(ActivateCompleted)(IActivateAudioInterfaceAsyncOperation* operation) override
        {
            HRESULT activationResult = E_FAIL;
            ComPtr<IUnknown> instance;
            result = operation->GetActivateResult(&activationResult, &instance);
            if (SUCCEEDED(result)) result = activationResult;
            if (SUCCEEDED(result)) result = instance.As(&client);
            SetEvent(done.value);
            return S_OK;
        }
    };

    template<class T>
    void Write(std::ostream& output, T field)
    {
        output.write(reinterpret_cast<const char*>(&field), sizeof(field));
    }

    void WriteHeader(std::ostream& output, const WAVEFORMATEX& format, uint32_t bytes)
    {
        output.seekp(0);
        output.write("RIFF", 4);
        Write(output, uint32_t{36} + bytes);
        output.write("WAVEfmt ", 8);
        Write(output, uint32_t{16});
        Write(output, format.wFormatTag);
        Write(output, format.nChannels);
        Write(output, format.nSamplesPerSec);
        Write(output, format.nAvgBytesPerSec);
        Write(output, format.nBlockAlign);
        Write(output, format.wBitsPerSample);
        output.write("data", 4);
        Write(output, bytes);
    }

    void Record(DWORD pid, int seconds, const std::filesystem::path& root)
    {
        Handle process{OpenProcess(SYNCHRONIZE, FALSE, pid)};
        auto activation = Microsoft::WRL::Make<Activation>();
        if (!activation) throw E_OUTOFMEMORY;
        AUDIOCLIENT_ACTIVATION_PARAMS input{};
        input.ActivationType = AUDIOCLIENT_ACTIVATION_TYPE_PROCESS_LOOPBACK;
        input.ProcessLoopbackParams.TargetProcessId = pid;
        input.ProcessLoopbackParams.ProcessLoopbackMode = PROCESS_LOOPBACK_MODE_INCLUDE_TARGET_PROCESS_TREE;
        PROPVARIANT properties{};
        properties.vt = VT_BLOB;
        properties.blob = {sizeof(input), reinterpret_cast<BYTE*>(&input)};
        ComPtr<IActivateAudioInterfaceAsyncOperation> operation;
        Check(ActivateAudioInterfaceAsync(VIRTUAL_AUDIO_DEVICE_PROCESS_LOOPBACK, __uuidof(IAudioClient),
            &properties, activation.Get(), &operation));
        if (WaitForSingleObject(activation->done.value, 5000) != WAIT_OBJECT_0)
            throw std::runtime_error("WASAPI activation timed out");
        Check(activation->result);

        WAVEFORMATEX format{};
        format.wFormatTag = WAVE_FORMAT_PCM;
        format.nChannels = 2;
        format.nSamplesPerSec = 48000;
        format.wBitsPerSample = 16;
        format.nBlockAlign = format.nChannels * (format.wBitsPerSample / 8);
        format.nAvgBytesPerSec = format.nSamplesPerSec * format.nBlockAlign;
        auto& client = activation->client;
        Check(client->Initialize(AUDCLNT_SHAREMODE_SHARED,
            AUDCLNT_STREAMFLAGS_LOOPBACK | AUDCLNT_STREAMFLAGS_EVENTCALLBACK | AUDCLNT_STREAMFLAGS_AUTOCONVERTPCM,
            0, 0, &format, nullptr));
        Handle ready{CreateEventW(nullptr, FALSE, FALSE, nullptr)};
        Check(client->SetEventHandle(ready.value));
        ComPtr<IAudioCaptureClient> capture;
        Check(client->GetService(IID_PPV_ARGS(&capture)));

        std::ofstream wav(root / L"field.wav", std::ios::binary);
        std::ofstream clock(root / L"audio-clock.csv");
        wav.exceptions(std::ios::badbit | std::ios::failbit);
        clock.exceptions(std::ios::badbit | std::ios::failbit);
        WriteHeader(wav, format, 0);
        clock << "wavSample,frames,devicePosition,qpc100ns,flags\n";
        uint32_t bytes = 0;
        std::array<char, 4096> silence{};
        const auto deadline = std::chrono::steady_clock::now() + std::chrono::seconds(seconds);
        const HANDLE waits[] = {process.value, ready.value};
        Check(client->Start());
        while (std::chrono::steady_clock::now() < deadline)
        {
            DWORD wait = WaitForMultipleObjects(2, waits, FALSE, 50);
            if (wait == WAIT_OBJECT_0) break;
            if (wait == WAIT_FAILED) Check(HRESULT_FROM_WIN32(GetLastError()));
            UINT32 packetFrames;
            Check(capture->GetNextPacketSize(&packetFrames));
            while (packetFrames > 0)
            {
                BYTE* data;
                UINT32 frames;
                DWORD flags;
                UINT64 devicePosition, qpc;
                Check(capture->GetBuffer(&data, &frames, &flags, &devicePosition, &qpc));
                clock << bytes / format.nBlockAlign << ',' << frames << ',' << devicePosition << ','
                      << qpc << ',' << flags << '\n';
                uint32_t packetBytes = frames * format.nBlockAlign;
                if (flags & AUDCLNT_BUFFERFLAGS_SILENT)
                {
                    for (uint32_t remaining = packetBytes; remaining > 0;)
                    {
                        const auto size = (std::min)(remaining, static_cast<uint32_t>(silence.size()));
                        wav.write(silence.data(), size);
                        remaining -= size;
                    }
                }
                else wav.write(reinterpret_cast<char*>(data), packetBytes);
                bytes += packetBytes;
                Check(capture->ReleaseBuffer(frames));
                Check(capture->GetNextPacketSize(&packetFrames));
            }
        }
        Check(client->Stop());
        WriteHeader(wav, format, bytes);
        if (bytes == 0) throw std::runtime_error("WASAPI returned no samples");
    }
}

int wmain(int argc, wchar_t** argv)
{
    if (argc != 4)
    {
        std::cerr << "Usage: TrailerProcessLoopback PID seconds take-directory\n";
        return 2;
    }
    HRESULT initialized = CoInitializeEx(nullptr, COINIT_MULTITHREADED);
    int exitCode = 0;
    try
    {
        Check(initialized);
        unsigned long pid = std::stoul(argv[1]);
        int seconds = std::stoi(argv[2]);
        if (pid == 0 || seconds < 1 || seconds > 120) throw std::runtime_error("Invalid PID or duration");
        Record(pid, seconds, argv[3]);
    }
    catch (HRESULT result)
    {
        std::cerr << "WASAPI error 0x" << std::hex << static_cast<uint32_t>(result) << '\n';
        exitCode = 1;
    }
    catch (const std::exception& error)
    {
        std::cerr << error.what() << '\n';
        exitCode = 1;
    }
    if (SUCCEEDED(initialized)) CoUninitialize();
    return exitCode;
}
