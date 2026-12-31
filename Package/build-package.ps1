# Builds the zip to upload to Thunderstore: dist\Quvano-ReplicatorStock-<version>.zip
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot
$project = Join-Path $root 'DspReplicatorStockMod\DspReplicatorStockMod.csproj'
$version = (Get-Content -Raw "$PSScriptRoot\manifest.json" | ConvertFrom-Json).version_number

$projectVersion = "$(([xml](Get-Content -Raw $project)).Project.PropertyGroup.Version)".Trim()
if ($projectVersion -ne $version) { throw "Version mismatch: project $projectVersion, manifest $version" }

dotnet build $project -c Release --no-incremental -p:Deploy=false
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }

$dist = Join-Path $root 'dist'
New-Item -ItemType Directory -Force $dist | Out-Null
$zip = Join-Path $dist "Quvano-ReplicatorStock-$version.zip"
$files = 'manifest.json', 'README.md', 'CHANGELOG.md', 'icon.png', '..\LICENSE' | ForEach-Object { Join-Path $PSScriptRoot $_ }
$files += Join-Path $root 'DspReplicatorStockMod\bin\Release\netstandard2.1\ReplicatorStock.dll'
Compress-Archive -Path $files -DestinationPath $zip -Force
Write-Output "Created $zip"
