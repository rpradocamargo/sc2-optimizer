# Draws the app icon, the in-app logo and the MSIX tile images from one vector design.
# Run once after changing the design:  powershell -File packaging/make-assets.ps1
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing
$root = Split-Path $PSScriptRoot -Parent
$appAssets = Join-Path $root 'src/SC2Optimizer/Assets'
$pkgAssets = Join-Path $PSScriptRoot 'Assets'
New-Item -ItemType Directory -Force $appAssets, $pkgAssets | Out-Null

function New-RoundRect([float]$x, [float]$y, [float]$w, [float]$h, [float]$r) {
    $p = New-Object System.Drawing.Drawing2D.GraphicsPath
    $d = $r * 2
    $p.AddArc($x, $y, $d, $d, 180, 90); $p.AddArc($x + $w - $d, $y, $d, $d, 270, 90)
    $p.AddArc($x + $w - $d, $y + $h - $d, $d, $d, 0, 90); $p.AddArc($x, $y + $h - $d, $d, $d, 90, 90)
    $p.CloseFigure(); return $p
}

# Draws the mark into a square of side $s at ($ox,$oy). $tile = blue rounded tile behind the chip.
function Draw-Mark($g, [float]$ox, [float]$oy, [float]$s, [bool]$tile) {
    $g.SmoothingMode = 'AntiAlias'; $g.PixelOffsetMode = 'HighQuality'
    if ($tile) {
        $bg = New-RoundRect $ox $oy $s $s ($s * 0.22)
        $br = New-Object System.Drawing.Drawing2D.LinearGradientBrush((New-Object System.Drawing.PointF($ox, $oy)), (New-Object System.Drawing.PointF(($ox + $s), ($oy + $s))),
            [System.Drawing.Color]::FromArgb(255, 0x5A, 0xCB, 0xFF), [System.Drawing.Color]::FromArgb(255, 0x00, 0x5F, 0xB8))
        $g.FillPath($br, $bg)
    }
    $white = [System.Drawing.Color]::White
    $u = $s / 32.0
    # chip body
    $cx = $ox + 9 * $u; $cy = $oy + 9 * $u; $cw = 14 * $u
    $pen = New-Object System.Drawing.Pen($white, [Math]::Max(1.0, 2.0 * $u))
    $pen.LineJoin = 'Round'
    $g.DrawPath($pen, (New-RoundRect $cx $cy $cw $cw (2.5 * $u)))
    # pins: 3 per side
    $pin = New-Object System.Drawing.Pen($white, [Math]::Max(1.0, 1.8 * $u)); $pin.StartCap = 'Round'; $pin.EndCap = 'Round'
    foreach ($k in 0..2) {
        $t = $ox + (12.5 + $k * 3.5) * $u
        $g.DrawLine($pin, $t, $oy + 5 * $u, $t, $oy + 8 * $u)
        $g.DrawLine($pin, $t, $oy + 24 * $u, $t, $oy + 27 * $u)
        $t2 = $oy + (12.5 + $k * 3.5) * $u
        $g.DrawLine($pin, $ox + 5 * $u, $t2, $ox + 8 * $u, $t2)
        $g.DrawLine($pin, $ox + 24 * $u, $t2, $ox + 27 * $u, $t2)
    }
    # lightning bolt
    $bolt = [System.Drawing.PointF[]]@(
        (New-Object System.Drawing.PointF(($ox + 17.2 * $u), ($oy + 11.2 * $u))),
        (New-Object System.Drawing.PointF(($ox + 12.6 * $u), ($oy + 17.0 * $u))),
        (New-Object System.Drawing.PointF(($ox + 15.6 * $u), ($oy + 17.0 * $u))),
        (New-Object System.Drawing.PointF(($ox + 14.6 * $u), ($oy + 20.8 * $u))),
        (New-Object System.Drawing.PointF(($ox + 19.4 * $u), ($oy + 15.0 * $u))),
        (New-Object System.Drawing.PointF(($ox + 16.4 * $u), ($oy + 15.0 * $u))))
    $g.FillPolygon((New-Object System.Drawing.SolidBrush($white)), $bolt)
}

function Save-Png([int]$w, [int]$h, [string]$path, [float]$markScale = 1.0) {
    $bmp = New-Object System.Drawing.Bitmap($w, $h, [System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
    $g = [System.Drawing.Graphics]::FromImage($bmp); $g.Clear([System.Drawing.Color]::Transparent)
    $s = [Math]::Min($w, $h) * $markScale
    Draw-Mark $g (($w - $s) / 2) (($h - $s) / 2) $s $true
    $g.Dispose(); $bmp.Save($path, [System.Drawing.Imaging.ImageFormat]::Png); $bmp.Dispose()
}

# ---- app.ico (PNG-compressed entries, Vista+)
$sizes = 16, 20, 24, 32, 40, 48, 64, 256
$pngs = foreach ($sz in $sizes) {
    $tmp = [IO.Path]::GetTempFileName(); Save-Png $sz $sz $tmp; $b = [IO.File]::ReadAllBytes($tmp); Remove-Item $tmp; , $b
}
$ms = New-Object IO.MemoryStream; $bw = New-Object IO.BinaryWriter($ms)
$bw.Write([uint16]0); $bw.Write([uint16]1); $bw.Write([uint16]$sizes.Count)
$offset = 6 + 16 * $sizes.Count
for ($i = 0; $i -lt $sizes.Count; $i++) {
    $sz = $sizes[$i]; $len = $pngs[$i].Length
    $bw.Write([byte]($(if ($sz -ge 256) { 0 } else { $sz }))); $bw.Write([byte]($(if ($sz -ge 256) { 0 } else { $sz })))
    $bw.Write([byte]0); $bw.Write([byte]0); $bw.Write([uint16]1); $bw.Write([uint16]32)
    $bw.Write([uint32]$len); $bw.Write([uint32]$offset); $offset += $len
}
foreach ($p in $pngs) { $bw.Write($p) }
[IO.File]::WriteAllBytes((Join-Path $appAssets 'app.ico'), $ms.ToArray())

# ---- in-app logo + store/tile images
Save-Png 64 64 (Join-Path $appAssets 'logo.png')
Save-Png 256 256 (Join-Path $root 'docs/logo.png')
Save-Png 50 50 (Join-Path $pkgAssets 'StoreLogo.png')
Save-Png 44 44 (Join-Path $pkgAssets 'Square44x44Logo.png')
Save-Png 150 150 (Join-Path $pkgAssets 'Square150x150Logo.png') 0.62
Save-Png 310 150 (Join-Path $pkgAssets 'Wide310x150Logo.png') 0.62
Save-Png 300 300 (Join-Path $root 'store/StoreIcon-300.png')
Save-Png 1080 1080 (Join-Path $root 'store/BoxArt-1080.png')
Write-Host "Assets written."
