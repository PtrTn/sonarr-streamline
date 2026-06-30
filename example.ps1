$log = "C:\Sonarr-scripts\Extract-Subtitles.log"

function Log($msg) {
    Add-Content -Path $log -Value "$(Get-Date -Format 'yyyy-MM-dd HH:mm:ss') - $msg"
}

# Read Sonarr input (new method)
$rawInput = ""
if ($Input) {
    $rawInput = $Input | Out-String
} else {
    $rawInput = [Console]::In.ReadToEnd()
}

Log "RAW INPUT: $rawInput"

# Try JSON parse
$video = $null

try {
    $json = $rawInput | ConvertFrom-Json
    $video = $json.episodeFile.path
} catch {}

# fallback to env (old Sonarr)
if (-not $video) {
    $video = $env:sonarr_episodefile_path
}

Log ("RESOLVED VIDEO: " + $video)

if (-not $video -or !(Test-Path -LiteralPath $video)) {
    Log "ERROR: No valid video path resolved"
    exit 0
}

Log "=============================="
Log ("Processing: " + $video)

if (-not (Test-Path -LiteralPath $video)) {
    Log "ERROR: Video not found"
    exit 1
}

$output = [System.IO.Path]::ChangeExtension($video, ".en.srt")

if (Test-Path -LiteralPath $output) {
    Log "SKIP: Subtitle already exists"
    exit 0
}

# Probe subtitle streams
$json = & "ffprobe.exe" `
    -v quiet `
    -print_format json `
    -show_streams `
    -select_streams s `
    "$video" | ConvertFrom-Json

if (-not $json.streams) {
    Log "No subtitle streams found"
    exit 0
}

$textCodecs = @("subrip", "ass", "ssa", "webvtt")

# Prefer English subtitle
$stream = $json.streams |
    Where-Object {
        $textCodecs -contains $_.codec_name -and $_.tags.language -eq "eng"
    } |
    Select-Object -First 1

# Fallback: first available text subtitle
if (-not $stream) {
    $stream = $json.streams |
        Where-Object { $textCodecs -contains $_.codec_name } |
        Select-Object -First 1
}

if (-not $stream) {
    Log "No compatible subtitle track found"
    exit 0
}

$index = $stream.index
Log ("Selected subtitle stream: " + $index + " (" + $stream.codec_name + ")")

# Extract subtitle
& "ffmpeg.exe" -y `
    -i "$video" `
    -map 0:$index `
    "$output"

$ffmpegExit = $LASTEXITCODE
Log ("FFmpeg exit code: " + $ffmpegExit)

Start-Sleep -Milliseconds 500

if ($ffmpegExit -ne 0) {
    Log "ERROR: FFmpeg extraction failed"
    exit 1
}

if (-not (Test-Path -LiteralPath $output)) {
    Log "ERROR: Output SRT not created"
    exit 1
}

Log "Subtitle extraction OK"

# Remove ALL subtitles from MKV
$tmp = [System.IO.Path]::ChangeExtension($video, ".tmp.mkv")

Log "Removing embedded subtitles from MKV"

& "mkvmerge.exe" `
    -o "$tmp" `
    --no-subtitles `
    "$video"

$mkvExit = $LASTEXITCODE
Log ("MKVToolNix exit code: " + $mkvExit)

if ($mkvExit -ne 0 -or -not (Test-Path -LiteralPath $tmp)) {
    Log "ERROR: MKV remux failed - keeping original file"
    Remove-Item -LiteralPath $output -ErrorAction SilentlyContinue
    exit 1
}

try {
    Remove-Item -LiteralPath $video -Force
    Rename-Item -LiteralPath $tmp -NewName ([System.IO.Path]::GetFileName($video))

    Log "SUCCESS: MKV replaced (subtitles removed)"
}
catch {
    Log ("ERROR replacing MKV: " + $_.Exception.Message)
    exit 1
}