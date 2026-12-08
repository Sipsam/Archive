$ErrorActionPreference = 'Stop'

function Read-EditJson($Path) {
    Get-Content -LiteralPath $Path -Raw -Encoding UTF8 | ConvertFrom-Json
}

function Write-EditJson($Path, $Value) {
    ConvertTo-Json -InputObject $Value -Depth 24 | Set-Content -LiteralPath $Path -Encoding UTF8
}

function Get-EditHash($Path) {
    (Get-FileHash -LiteralPath $Path -Algorithm SHA256).Hash
}

function Invoke-EditTool($Exe, [string[]]$Arguments) {
    & $Exe @Arguments
    if ($LASTEXITCODE -ne 0) { throw "$Exe exited with $LASTEXITCODE" }
}

function Get-EditProbe([string[]]$Arguments) {
    Invoke-EditTool $Ffprobe (@('-v','error','-of','json') + $Arguments) | Out-String | ConvertFrom-Json
}

function Format-EditNumber([double]$Value) {
    $Value.ToString('0.#########', [Globalization.CultureInfo]::InvariantCulture)
}

function Get-EditLog([string[]]$Arguments, $Log) {
    $previous = $env:FFREPORT
    try {
        # The Windows drive colon must be escaped for FFmpeg's report options.
        $report = [IO.Path]::GetFullPath($Log).Replace('\','/').Replace(':','\:').Replace("'","\'").Replace('%','%%')
        $env:FFREPORT = "file=${report}:level=32"
        Invoke-EditTool $Ffmpeg (@('-nostdin','-hide_banner','-nostats','-loglevel','error') + $Arguments)
    } finally {
        $env:FFREPORT = $previous
    }
    Get-Content -LiteralPath $Log -Raw
}

function Write-EditText($Path, $Value) {
    [IO.File]::WriteAllText([IO.Path]::GetFullPath($Path), $Value, [Text.UTF8Encoding]::new($false))
}

function Join-EditMedia($Files, $ListPath) {
    $lines = foreach ($file in $Files) {
        $path = [IO.Path]::GetFullPath($file).Replace('\','/').Replace("'", "'\''")
        "file '$path'"
    }
    Write-EditText $ListPath ($lines -join "`n")
}

function Confirm-EditVideo($Path, [int]$Frames) {
    $v = (Get-EditProbe @('-select_streams','v:0','-count_frames','-show_streams',$Path)).streams[0]
    if ($v.nb_read_frames -ne $Frames -or $v.width -ne 1920 -or $v.height -ne 1080 -or
        $v.r_frame_rate -ne '30/1' -or $v.sample_aspect_ratio -ne '1:1' -or
        $v.color_range -ne 'tv' -or $v.color_space -ne 'bt709' -or
        $v.color_primaries -ne 'bt709' -or $v.color_transfer -ne 'bt709' -or $v.pix_fmt -ne 'yuv420p') {
        throw "Video contract failed for $Path"
    }
    $v
}
