# AstraSkins 1.2.10 pro MatchZy • SQLite

**Všech osm modulů je zapnutých.** Zbraně, nože, rukavice, agenti, hudba, samolepky, přívěsky a úpravy předmětů. StatTrak lze zvolit ručně. Konfigurace platí i ve scrimu. Příkaz `!knife` zůstává volný pro MatchZy.

**Upozornění pro správce** — podle [autora](https://github.com/Ayrton09/AstraSkins/tree/v1.2.10) vyžaduje aplikace skinů `FollowCS2ServerGuidelines: false`. Tento přepínač ovlivňuje celý CounterStrikeSharp. Instalátor ho nemění. Při zapnutých pravidlech CSS se skiny neaplikují. [Valve](https://blog.counter-strike.net/index.php/server_guidelines/) uvádí riziko trvalého zablokování GSLT za přidělování nevlastněných předmětů. Před nasazením ověř pravidla a použij samostatný testovací server.

[Stáhnout ZIP s instalátorem](https://github.com/Dasky02/MatchZyRadio/archive/refs/heads/astra-sqlite.zip)

## Instalace na Linux VPS

1. Použij nejdřív kopii serveru s Metamodem, CounterStrikeSharp s .NET 10 a MatchZy. MatchZyRadio je volitelné. Zálohuj addons a zastav CS2.
2. Jako uživatel hry rozbal ZIP a ve složce s install.sh spusť příkaz s vlastní cestou k game/csgo. Potřebuješ curl, unzip a sha256sum.

```bash
bash install.sh /home/cs2/server/game/csgo
```

3. Skript stáhne [oficiální vydání v1.2.10](https://github.com/Ayrton09/AstraSkins/releases/tag/v1.2.10), ověří SHA-256 a nainstaluje DLL, závislosti, data a konfiguraci. Při existující instalaci skončí bez přepisu. MySQL ani web nepotřebuješ.
4. Spusť CS2. V serverové konzoli zadej `css_plugins list`. V logu ověř `DatabaseMode=sqlite` a načtení Astra Skins bez hlášky o vypnutých modulech. S rádiem zkontroluj také `mzradio_status`.

## Aktualizace původní vypnuté konfigurace z této větve

Při zastaveném serveru pro AstraSkins 1.2.10 spusť z aktualizované složky následující příkazy. Pokud máš vlastní úpravy, místo přepsání změň pouze osm hodnot `Enabled` na `true`. Databázi ponech na místě.

```bash
cfg=/home/cs2/server/game/csgo/addons/counterstrikesharp/configs/plugins/AstraSkins/AstraSkins.json
cp -p "$cfg" "$cfg.bak-$(date +%s)" && install -m 600 AstraSkins.json "$cfg"
```

## Ověření

Na CS2 1.42.0.2 s CSS 1.0.381 se zapnutými moduly naběhly MatchZy 0.9.3, MatchZyRadio 0.1.2 a AstraSkins 1.2.10 v režimu Practice. SQLite se inicializovalo. Vyzkoušej ve hře `!ws`, `!skins`, `!wsknife`, `!gloves` a `!agents`. Nasazení skinu živým hráčem a obnovení po reconnectu nebylo ověřeno. Přepnutí režimů a opětovné načtení Mirage bylo ověřeno jen s vypnutými moduly.

## Odinstalace

Zastav CS2. Z addons/counterstrikesharp přesuň mimo server složky plugins/AstraSkins a configs/plugins/AstraSkins a soubor gamedata/astra_skins.json. Uchovej databázi plugins/AstraSkins/data/astra_skins.sqlite. Spusť CS2 a ověř seznam pluginů.

AstraSkins © 2026 Ayrton, [MIT](LICENSE-AstraSkins).
