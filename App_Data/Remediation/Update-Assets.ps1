$ErrorActionPreference = 'Stop'
$root = (Resolve-Path "$PSScriptRoot\..\..").Path
$stage = New-Item -ItemType Directory -Path (Join-Path $env:TEMP ([guid]::NewGuid().ToString()))
& npm.cmd install --prefix $stage.FullName --ignore-scripts --no-audit --no-fund --fetch-retries=0 pdfmake@0.2.23
if ($LASTEXITCODE) { throw 'Package retrieval failed. No assets changed.' }
$modules = Join-Path $stage.FullName 'node_modules'
$legacy = 'Content\Template\global_assets\js\plugins\tables\datatables\extensions\pdfmake'
$files = @{
 'plugins\datatables\pdfmake.min.js'='pdfmake\build\pdfmake.min.js'
 'plugins\datatables\vfs_fonts.js'='pdfmake\build\vfs_fonts.js'
 "$legacy\pdfmake.min.js"='pdfmake\build\pdfmake.min.js'
 "$legacy\vfs_fonts.min.js"='pdfmake\build\vfs_fonts.js'
}
foreach ($dest in $files.Keys) {
 $src = Join-Path $modules $files[$dest]
 if (!(Test-Path $src)) { throw "Missing $src" }
 if ($src.EndsWith('.js')) {
  & node --check $src
  if ($LASTEXITCODE) { throw "Invalid $src" }
 }
 $backup = Join-Path $stage.FullName "original\$dest"
 New-Item -ItemType Directory -Force (Split-Path $backup) | Out-Null
 Copy-Item (Join-Path $root $dest) $backup
}
Write-Output "Backup and npm lockfile in $stage"
foreach ($dest in $files.Keys) {
 Copy-Item (Join-Path $modules $files[$dest]) (Join-Path $root $dest)
}

