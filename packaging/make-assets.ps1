# Renders packaging/icon.svg (icon-small.svg at 24 px and below) into the app icon, the in-app logo,
# the MSIX tile images and the Store images. Needs Microsoft Edge. Run once after changing the design:
#   powershell -File packaging/make-assets.ps1
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing
$root = Split-Path $PSScriptRoot -Parent
$appAssets = Join-Path $root 'src/SC2Optimizer/Assets'
$pkgAssets = Join-Path $PSScriptRoot 'Assets'
New-Item -ItemType Directory -Force $appAssets, $pkgAssets | Out-Null
$edge = @("${env:ProgramFiles(x86)}\Microsoft\Edge\Application\msedge.exe", "$env:ProgramFiles\Microsoft\Edge\Application\msedge.exe") |
    Where-Object { Test-Path $_ } | Select-Object -First 1
if (-not $edge) { throw 'Microsoft Edge not found.' }

# SVG -> 1024 px bitmap with a transparent background
function Import-Svg([string]$name) {
    $tmp = Join-Path ([IO.Path]::GetTempPath()) ("icon-" + [guid]::NewGuid()); New-Item -ItemType Directory $tmp | Out-Null
    try {
        $svg = [IO.File]::ReadAllText((Join-Path $PSScriptRoot $name))
        [IO.File]::WriteAllText("$tmp\i.html", "<style>body{margin:0}svg{display:block;width:1024px;height:1024px}</style>$svg")
        $uri = ([Uri]"$tmp\i.html").AbsoluteUri
        Start-Process $edge -Wait -WindowStyle Hidden -ArgumentList '--headless=new', '--disable-gpu', '--no-first-run', '--force-device-scale-factor=1',
            '--default-background-color=00000000', '--window-size=1024,1024', "--user-data-dir=`"$tmp\p`"", "--screenshot=`"$tmp\i.png`"", "`"$uri`""
        $ms = New-Object IO.MemoryStream(, [IO.File]::ReadAllBytes("$tmp\i.png"))
        return New-Object System.Drawing.Bitmap($ms)
    }
    finally { Remove-Item $tmp -Recurse -Force -ErrorAction SilentlyContinue }
}
$large = Import-Svg 'icon.svg'
$small = Import-Svg 'icon-small.svg'

function Save-Png([int]$w, [int]$h, [string]$path, [double]$scale = 1.0, [string]$back, [switch]$simple) {
    $bmp = New-Object System.Drawing.Bitmap($w, $h, [System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
    $g = [System.Drawing.Graphics]::FromImage($bmp)
    $g.InterpolationMode = 'HighQualityBicubic'; $g.PixelOffsetMode = 'HighQuality'; $g.CompositingQuality = 'HighQuality'
    if ($back) { $g.Clear([System.Drawing.ColorTranslator]::FromHtml($back)) }
    $s = [int][Math]::Round([Math]::Min($w, $h) * $scale)
    $g.DrawImage($(if ($simple -or $s -le 24) { $small } else { $large }), [int](($w - $s) / 2), [int](($h - $s) / 2), $s, $s)
    $g.Dispose(); $bmp.Save($path, [System.Drawing.Imaging.ImageFormat]::Png); $bmp.Dispose()
}

# ---- app.ico (256 px as PNG; the rest as classic 32-bit bitmaps, because .NET misreads small PNG entries)
function Get-IconEntry([int]$sz) {
    $tmp = [IO.Path]::GetTempFileName()
    try { Save-Png $sz $sz $tmp; $png = [IO.File]::ReadAllBytes($tmp) } finally { Remove-Item $tmp }
    if ($sz -ge 256) { return , $png }
    $bmp = New-Object System.Drawing.Bitmap((New-Object IO.MemoryStream(, $png)))
    $m = New-Object IO.MemoryStream; $w = New-Object IO.BinaryWriter($m)
    $maskRow = [int][Math]::Ceiling($sz / 32) * 4
    $w.Write([int]40); $w.Write([int]$sz); $w.Write([int]($sz * 2)); $w.Write([int16]1); $w.Write([int16]32)
    $w.Write([int]0); $w.Write([int]($sz * $sz * 4 + $maskRow * $sz)); foreach ($n in 1..4) { $w.Write([int]0) }
    for ($y = $sz - 1; $y -ge 0; $y--) { for ($x = 0; $x -lt $sz; $x++) { $w.Write([int]$bmp.GetPixel($x, $y).ToArgb()) } }
    for ($y = $sz - 1; $y -ge 0; $y--) {   # 1-bit mask: set where fully transparent
        $row = New-Object byte[] $maskRow
        for ($x = 0; $x -lt $sz; $x++) { if ($bmp.GetPixel($x, $y).A -eq 0) { $row[$x -shr 3] = $row[$x -shr 3] -bor (0x80 -shr ($x -band 7)) } }
        $w.Write($row)
    }
    $bmp.Dispose(); return , $m.ToArray()
}
$sizes = 16, 20, 24, 32, 40, 48, 64, 256
$entries = foreach ($sz in $sizes) { , (Get-IconEntry $sz) }
$ms = New-Object IO.MemoryStream; $bw = New-Object IO.BinaryWriter($ms)
$bw.Write([uint16]0); $bw.Write([uint16]1); $bw.Write([uint16]$sizes.Count)
$offset = 6 + 16 * $sizes.Count
for ($i = 0; $i -lt $sizes.Count; $i++) {
    $sz = $sizes[$i]; $len = $entries[$i].Length
    $bw.Write([byte]($(if ($sz -ge 256) { 0 } else { $sz }))); $bw.Write([byte]($(if ($sz -ge 256) { 0 } else { $sz })))
    $bw.Write([byte]0); $bw.Write([byte]0); $bw.Write([uint16]1); $bw.Write([uint16]32)
    $bw.Write([uint32]$len); $bw.Write([uint32]$offset); $offset += $len
}
foreach ($p in $entries) { $bw.Write($p) }
[IO.File]::WriteAllBytes((Join-Path $appAssets 'app.ico'), $ms.ToArray())

# ---- MSIX images. build-msix.ps1 indexes the scale-/targetsize- names into resources.pri.
Get-ChildItem $pkgAssets -Filter *.png | Remove-Item
foreach ($k in 100, 200, 400) {
    $f = $k / 100
    Save-Png (50 * $f) (50 * $f) "$pkgAssets\StoreLogo.scale-$k.png"
    Save-Png (44 * $f) (44 * $f) "$pkgAssets\Square44x44Logo.scale-$k.png"
    Save-Png (150 * $f) (150 * $f) "$pkgAssets\Square150x150Logo.scale-$k.png" 0.6
    Save-Png (310 * $f) (150 * $f) "$pkgAssets\Wide310x150Logo.scale-$k.png" 0.6
}
# Taskbar, Start and Explorer pick the exact size; "unplated" stops Windows drawing a square behind the icon.
foreach ($t in 16, 20, 24, 30, 32, 36, 40, 48, 60, 64, 72, 80, 96, 256) {
    foreach ($form in '', '_altform-unplated', '_altform-lightunplated') { Save-Png $t $t "$pkgAssets\Square44x44Logo.targetsize-$t$form.png" }
}

# ---- in-app logo (shown at 18 px) + README and Store images
Save-Png 72 72 (Join-Path $appAssets 'logo.png') -simple
Save-Png 256 256 (Join-Path $root 'docs/logo.png')
Save-Png 300 300 (Join-Path $root 'store/StoreIcon-300.png')
Save-Png 1080 1080 (Join-Path $root 'store/BoxArt-1080.png') 0.6 '#0B131B'
Write-Host "Assets written."
