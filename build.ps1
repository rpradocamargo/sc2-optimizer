#Requires -Version 7.0
# Build and publish SC2 Optimizer as a self-contained single-file Windows exe.
# Run on Windows 11 from the repository root:
#   .\build.ps1
# Requirements: .NET 10 SDK (10.0.100 or later).
$ErrorActionPreference = 'Stop'

$root = Split-Path -Parent $MyInvocation.MyCommand.Path
Set-Location $root

Write-Host '--- SC2 Optimizer: topology tests ---'
dotnet run --project tests\TopologyTests\TopologyTests.csproj -c Release
if ($LASTEXITCODE -ne 0) { throw 'Topology tests failed.' }

Write-Host '--- SC2 Optimizer: publish win-x64 ---'
dotnet publish src\SC2Optimizer\SC2Optimizer.csproj `
    -c Release -r win-x64 --self-contained true `
    -p:PublishSingleFile=true `
    -o publish\win-x64

Write-Host ''
Write-Host 'Done. Executable: publish\win-x64\SC2Optimizer.exe'
