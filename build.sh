#!/usr/bin/env bash
# Linux helper: runs the platform-independent topology tests and the
# net48 Release build. The WPF build works on Linux with the .NET SDK
# and the Microsoft.NETFramework.ReferenceAssemblies.net48 package;
# the authoritative build is still build.ps1 on Windows 11.
set -euo pipefail
cd "$(dirname "$0")"

export DOTNET_ROOT="${DOTNET_ROOT:-$HOME/.dotnet}"
export PATH="$DOTNET_ROOT:$PATH"

echo '--- SC2 Optimizer: topology tests ---'
dotnet run --project tests/TopologyTests/TopologyTests.csproj -c Release

echo '--- SC2 Optimizer: build net48 Release ---'
dotnet build src/SC2Optimizer/SC2Optimizer.csproj -c Release

echo ''
echo 'Done. Executable: src/SC2Optimizer/bin/Release/net48/SC2Optimizer.exe'
