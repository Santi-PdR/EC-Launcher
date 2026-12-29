Add-Type -AssemblyName System.Drawing
$names = @('portada-siege','portada-ghouls','portada-jobs','portada-eternal','cuenta','temporada-winter','temporada-yearend')
foreach ($name in $names) {
  $source = [System.Drawing.Image]::FromFile((Join-Path (Get-Location) "artifacts/screenshots/$name.png"))
  $width = 1100
  $height = [int]($source.Height * $width / $source.Width)
  $bitmap = New-Object System.Drawing.Bitmap($width, $height)
  $graphics = [System.Drawing.Graphics]::FromImage($bitmap)
  $graphics.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
  $graphics.DrawImage($source, 0, 0, $width, $height)
  $stream = New-Object System.IO.MemoryStream
  $bitmap.Save($stream, [System.Drawing.Imaging.ImageFormat]::Jpeg)
  $encoded = [Convert]::ToBase64String($stream.ToArray())
  for ($i = 0; $i -lt $encoded.Length; $i += 120) {
    $length = [Math]::Min(120, $encoded.Length - $i)
    Write-Output ("EC_PREVIEW|" + $name + "|" + $encoded.Substring($i, $length))
  }
  $stream.Dispose()
  $graphics.Dispose()
  $bitmap.Dispose()
  $source.Dispose()
}
