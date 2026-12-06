# Build SC2 Optimizer as a tiny .NET Framework 4.8 exe (about 90 KB).
# Run on Windows 11 from the repository root:
#   .\build.ps1
# Requirements: .NET SDK (any recent version; it builds the net48 target
# with reference assemblies from NuGet). No runtime install is needed on
# the target machine: .NET Framework 4.8 ships with Windows 10/11.
$ErrorActionPreference = 'Stop'

$root = Split-Path -Parent $MyInvocation.MyCommand.Path
Set-Location $root

Write-Host '--- SC2 Optimizer: topology tests ---'
dotnet run --project tests\TopologyTests\TopologyTests.csproj -c Release
if ($LASTEXITCODE -ne 0) { throw 'Topology tests failed.' }

Write-Host '--- SC2 Optimizer: build net48 Release ---'
dotnet build src\SC2Optimizer\SC2Optimizer.csproj -c Release
if ($LASTEXITCODE -ne 0) { throw 'Build failed.' }

Write-Host ''
Write-Host 'Done. Executable: src\SC2Optimizer\bin\Release\net48\SC2Optimizer.exe'
