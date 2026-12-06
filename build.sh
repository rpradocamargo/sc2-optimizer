#!/usr/bin/env bash
# Linux helper: runs the platform-independent topology tests and the
# win-x64 publish. The WPF publish works on Linux with the .NET 10 SDK
# and EnableWindowsTargeting; the authoritative build is still build.ps1
# on Windows 11.
set -euo pipefail
cd "$(dirname "$0")"

export DOTNET_ROOT="${DOTNET_ROOT:-$HOME/.dotnet}"
export PATH="$DOTNET_ROOT:$PATH"

echo '--- SC2 Optimizer: topology tests ---'
dotnet run --project tests/TopologyTests/TopologyTests.csproj -c Release

echo '--- SC2 Optimizer: publish win-x64 ---'
dotnet publish src/SC2Optimizer/SC2Optimizer.csproj \
    -c Release -r win-x64 --self-contained true \
    -p:PublishSingleFile=true \
    -o publish/win-x64

echo ''
echo 'Done. Executable: publish/win-x64/SC2Optimizer.exe'
