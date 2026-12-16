#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")"
dotnet restore src/MatchZyRadio.csproj --locked-mode
dotnet build src/MatchZyRadio.csproj -c Release --no-restore -warnaserror
dotnet restore checks/Checks.csproj --locked-mode
dotnet run --project checks/Checks.csproj -c Release --no-restore
dst=artifacts/addons/counterstrikesharp/plugins/MatchZyRadio
mkdir -p "$dst"
cp src/bin/Release/net8.0/{MatchZyRadio.dll,MatchZyRadio.deps.json,menu.json} "$dst/"
if [[ ${1:-} == --package ]]; then
    python3 package.py
fi
