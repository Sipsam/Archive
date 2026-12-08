function Start-TrailerGdi {
    param(
        [IntPtr]$Window,
        [int]$PlayerId,
        [int]$Seconds,
        [string]$Work,
        [string]$Ffmpeg,
        [string]$Loopback,
        [string]$RecordingSignal
    )

    if (!('TrailerGdiWindow' -as [type])) {
        Add-Type -TypeDefinition @'
using System;
using System.Runtime.InteropServices;

public static class TrailerGdiWindow
{
    [StructLayout(LayoutKind.Sequential)]
    private struct Point { public int X, Y; }
    [StructLayout(LayoutKind.Sequential)]
    private struct Rect { public int Left, Top, Right, Bottom; }

    [DllImport("user32.dll")] private static extern IntPtr SetThreadDpiAwarenessContext(IntPtr value);
    [DllImport("user32.dll")] private static extern bool GetClientRect(IntPtr window, out Rect rect);
    [DllImport("user32.dll")] private static extern bool GetWindowRect(IntPtr window, out Rect rect);
    [DllImport("user32.dll")] private static extern bool ClientToScreen(IntPtr window, ref Point point);
    [DllImport("user32.dll")] private static extern bool IsWindowVisible(IntPtr window);
    [DllImport("user32.dll")] private static extern bool IsIconic(IntPtr window);
    [DllImport("user32.dll")] private static extern IntPtr WindowFromPoint(Point point);
    [DllImport("user32.dll")] private static extern IntPtr GetAncestor(IntPtr window, uint flags);
    [DllImport("user32.dll")] public static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] public static extern uint GetDpiForWindow(IntPtr window);
    [DllImport("user32.dll")] public static extern uint GetWindowThreadProcessId(IntPtr window, out int pid);
    [DllImport("kernel32.dll")] private static extern bool QueryPerformanceCounter(out long counter);
    [DllImport("kernel32.dll")] private static extern bool QueryPerformanceFrequency(out long frequency);
    [DllImport("kernel32.dll")] private static extern void GetSystemTimePreciseAsFileTime(out long time);

    public static int[] ClientBounds(IntPtr window)
    {
        var previous = SetThreadDpiAwarenessContext(new IntPtr(-4));
        if (previous == IntPtr.Zero) throw new InvalidOperationException("DPI context unavailable.");
        try
        {
            Rect client, outer;
            Point origin = new Point();
            if (!IsWindowVisible(window) || IsIconic(window) || !GetClientRect(window, out client)
                || !GetWindowRect(window, out outer) || !ClientToScreen(window, ref origin))
                throw new InvalidOperationException("The Player client is unavailable.");
            int right = origin.X + client.Right;
            int bottom = origin.Y + client.Bottom;
            if (outer.Left != origin.X || outer.Top != origin.Y || outer.Right != right || outer.Bottom != bottom)
                throw new InvalidOperationException("Use a borderless client with matching window bounds.");
            return new[] { origin.X, origin.Y, right, bottom };
        }
        finally { SetThreadDpiAwarenessContext(previous); }
    }

    public static bool ClientIsExposed(IntPtr window, int[] bounds)
    {
        var previous = SetThreadDpiAwarenessContext(new IntPtr(-4));
        if (previous == IntPtr.Zero) return false;
        try
        {
            if (GetForegroundWindow() != window) return false;
            for (int x = 1; x <= 9; x += 2)
                for (int y = 1; y <= 9; y += 2)
                {
                    var point = new Point {
                        X = bounds[0] + (bounds[2] - bounds[0]) * x / 10,
                        Y = bounds[1] + (bounds[3] - bounds[1]) * y / 10
                    };
                    if (GetAncestor(WindowFromPoint(point), 2) != window) return false;
                }
            return true;
        }
        finally { SetThreadDpiAwarenessContext(previous); }
    }

    public static long[] SampleClock()
    {
        long before, after, frequency, fileTime;
        QueryPerformanceFrequency(out frequency);
        QueryPerformanceCounter(out before);
        GetSystemTimePreciseAsFileTime(out fileTime);
        QueryPerformanceCounter(out after);
        return new[] { before, after, fileTime, frequency, GetForegroundWindow().ToInt64() };
    }
}
'@
    }

    $owner = 0
    [void][TrailerGdiWindow]::GetWindowThreadProcessId($Window, [ref]$owner)
    if ($owner -ne $PlayerId) { throw 'The capture window no longer belongs to the requested Player.' }
    $bounds = [TrailerGdiWindow]::ClientBounds($Window)
    $width = $bounds[2] - $bounds[0]
    $height = $bounds[3] - $bounds[1]
    if ("${width}x${height}" -notin '1920x1080','1600x900','1280x720') {
        throw "Unsupported live source size $width x $height."
    }
    if (![TrailerGdiWindow]::ClientIsExposed($Window, $bounds)) { throw 'Expose the Player in the Win32 foreground before recording.' }
    $signalPath = $null
    if ($RecordingSignal) {
        $signalPath = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($RecordingSignal)
        if (Test-Path -LiteralPath $signalPath) { throw 'Use a new recording signal path for each Replay.' }
        if (!(Test-Path -LiteralPath (Split-Path -Parent $signalPath) -PathType Container)) { throw 'The Replay evidence directory is unavailable.' }
    }
    [ordered]@{
        hwnd = $Window.ToInt64()
        pid = $owner
        bounds = $bounds
        dpi = [TrailerGdiWindow]::GetDpiForWindow($Window)
        fps = 30
        cursor = $false
        graphics = 'D3D11 BitBlt expected from Player launch'
        color = 'SDR sRGB / BT.709 matrix / limited YUV'
    } | ConvertTo-Json | Set-Content -LiteralPath (Join-Path $Work 'capture-window.json') -Encoding ASCII

    $ffmpegPath = (Get-Command $Ffmpeg -CommandType Application -ErrorAction Stop).Source
    $videoPath = Join-Path $Work 'sample.mkv'
    $captureArgs = @(
        '-hide_banner', '-nostdin', '-n', '-filter_threads', '1', '-loglevel', 'verbose', '-debug_ts',
        '-copyts', '-start_at_zero', '-probesize', '32', '-analyzeduration', '0',
        '-f', 'gdigrab', '-draw_mouse', '0', '-framerate', '30', '-i', "hwnd=$($Window.ToInt64())",
        '-vf', 'scale=out_color_matrix=bt709:out_range=tv,format=nv12', '-t', $Seconds,
        '-c:v', 'h264_amf', '-quality', 'speed', '-usage', 'ultralowlatency', '-async_depth', '2', '-bf', '0',
        '-colorspace', 'bt709', '-color_primaries', 'bt709', '-color_trc', 'iec61966-2-1', '-color_range', 'tv',
        '-enc_time_base', '1:1000', '-b:v', '16M', '-fps_mode', 'passthrough', ('"' + $videoPath + '"')
    )
    $clockPath = Join-Path $Work 'wall-qpc.csv'
    $clock = [IO.StreamWriter]::new($clockPath)
    $audio = $null
    $capture = $null
    try {
        $clock.WriteLine('beforeQpc,afterQpc,filetime100ns,frequency,foregroundHwnd')
        $audio = Start-Process -FilePath $Loopback -ArgumentList @($PlayerId, ($Seconds + 4), ('"' + $Work + '"')) `
            -PassThru -WindowStyle Hidden
        [void]$audio.Handle
        Start-Sleep -Milliseconds 600
        $capture = Start-Process -FilePath $ffmpegPath -ArgumentList $captureArgs -PassThru -WindowStyle Hidden `
            -RedirectStandardError (Join-Path $Work 'capture.log')
        [void]$capture.Handle
        $elapsed = [Diagnostics.Stopwatch]::StartNew()
        while (!$capture.HasExited) {
            if ($elapsed.Elapsed.TotalSeconds -gt ($Seconds + 12)) { throw 'GDI recording exceeded its deadline.' }
            $sample = [TrailerGdiWindow]::SampleClock()
            $clock.WriteLine(($sample -join ','))
            if (([TrailerGdiWindow]::ClientBounds($Window) -join ',') -ne ($bounds -join ',') -or
                ![TrailerGdiWindow]::ClientIsExposed($Window, $bounds)) {
                'Player lost foreground or a sampled point was obstructed during GDI capture.' |
                    Set-Content -LiteralPath (Join-Path $Work 'window-obstruction.txt')
                throw 'GDI capture needs privacy review. Evidence has been retained.'
            }
            if ($signalPath -and $elapsed.Elapsed.TotalSeconds -ge 2.25) {
                [IO.File]::Open($signalPath, [IO.FileMode]::CreateNew).Dispose()
                $signalPath = $null
            }
            Start-Sleep -Milliseconds 50
        }
        $capture.WaitForExit()
        if ($null -eq $capture.ExitCode -or $capture.ExitCode -ne 0) {
            throw "GDI/AMF capture exit code '$($capture.ExitCode)'. See capture.log."
        }
        if (!$audio.WaitForExit(8000) -or $audio.ExitCode -ne 0) { throw 'WASAPI capture failed.' }
    }
    finally {
        $clock.Dispose()
        foreach ($owned in @($capture, $audio)) {
            if (!$owned) { continue }
            if (!$owned.HasExited) { $owned.Kill(); [void]$owned.WaitForExit(5000) }
            $owned.Dispose()
        }
    }
}
