#!/bin/bash
set -euo pipefail
umask 077
base=$(cd "$(dirname "$0")" && pwd)
css="${1:?Zadej cestu game/csgo}/addons/counterstrikesharp"
[[ -s "$css/plugins/MatchZy/MatchZy.dll" ]] || { echo "Chybí MatchZy"; exit 1; }
[[ -s "$css/configs/core.json" ]] || { echo "Chybí core.json"; exit 1; }
if ! grep -Eq '"FollowCS2ServerGuidelines"[[:space:]]*:[[:space:]]*false' "$css/configs/core.json"; then
  echo "Pozor, při aktivních pravidlech CSS se skiny neaplikují. core.json zůstane beze změny." >&2
fi
echo "Aktivní kosmetické moduly. Přidělování nevlastněných předmětů může vést k zablokování GSLT." >&2
for f in plugins/AstraSkins configs/plugins/AstraSkins gamedata/astra_skins.json; do
  [[ ! -e "$css/$f" && ! -L "$css/$f" ]] || { echo "Existuje $f. Instalace zastavena."; exit 1; }
done
tmp=$(mktemp -d)
trap 'rm -rf -- "$tmp"' EXIT
curl -fsSL https://github.com/Ayrton09/AstraSkins/releases/download/v1.2.10/AstraSkins-v1.2.10.zip -o "$tmp/release.zip"
echo "24f8338b0033deab8ede2708941c3e313c155e9ec86c53300515e423c6d801a4  $tmp/release.zip" | sha256sum -c -
unzip -q "$tmp/release.zip" -d "$tmp"
src="$tmp/addons/counterstrikesharp"
install -Dm600 "$base/AstraSkins.json" "$css/configs/plugins/AstraSkins/AstraSkins.json"
install -Dm600 "$src/gamedata/astra_skins.json" "$css/gamedata/astra_skins.json"
cp "$base/LICENSE-AstraSkins" "$src/plugins/AstraSkins/"
cp -R "$src/plugins/AstraSkins" "$css/plugins/"
echo "Instalace dokončena. Po spuštění ověř css_plugins list."
