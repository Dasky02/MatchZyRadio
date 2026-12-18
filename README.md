# AstraSkins pro MatchZy • test společného startu

**Kosmetické moduly jsou vypnuté. Tato konfigurace nenasazuje skiny.** Slouží k ověření, že vedle sebe pluginy nastartují se SQLite. Neobsahuje PRACC ani dalšího správce zápasu.

[Stáhnout ZIP s instalátorem](https://github.com/Dasky02/MatchZyRadio/archive/refs/heads/astra-sqlite.zip)

## Instalace na Linux VPS

1. Použij nejdřív kopii serveru s Metamodem, CounterStrikeSharp s .NET 10 a MatchZy. MatchZyRadio je volitelné. Ponech v core.json zapnuté FollowCS2ServerGuidelines. Zálohuj addons a zastav CS2.
2. Jako uživatel hry rozbal ZIP a ve složce s install.sh spusť příkaz s vlastní cestou k game/csgo. Potřebuješ curl, unzip a sha256sum.

```bash
bash install.sh /home/cs2/server/game/csgo
```

3. Skript stáhne [oficiální vydání v1.2.10](https://github.com/Ayrton09/AstraSkins/releases/tag/v1.2.10), ověří SHA-256 a nainstaluje DLL, závislosti, data a konfiguraci. Při existující instalaci skončí bez přepisu. MySQL ani web nepotřebuješ.
4. Spusť CS2. V serverové konzoli zadej `css_plugins list`. V logu ověř `DatabaseMode=sqlite` a `modules switched off`. S rádiem zkontroluj také `mzradio_status`.

## Co prošlo na testovacím serveru

- CSS 1.0.381 současně načetl MatchZy 0.9.3, MatchZyRadio 0.1.2 a Astra Skins 1.2.10. SQLite se inicializovalo.
- Po přepnutí Practice → Match a znovunačtení de_mirage zůstaly všechny tři pluginy načtené. Rádio hlásilo faults=0.
- Registrovaly se příkazy !ws, !skins a !wsknife. AstraSkins si nepřebírá !knife. Rádio nemá přidanou položku Skins.
- Neověřeno s lidským hráčem, v plném zápase ani při dlouhé zátěži. Registrace příkazů nezaručuje dostupnost menu při vypnutých modulech. Konfigurace platí ve všech režimech. Z testované konfigurace je vynechaná nepoužívaná sekce MySQL.

[Autor pluginu](https://github.com/Ayrton09/AstraSkins/tree/v1.2.10) uvádí, že při zapnuté ochraně nelze aplikovat skiny. [Valve](https://blog.counter-strike.net/index.php/server_guidelines/) uvádí riziko trvalého zablokování GSLT při falšování inventáře. Instalátor nemění core.json ani VAC.

## Odinstalace

Zastav CS2. Z addons/counterstrikesharp přesuň mimo server složky plugins/AstraSkins a configs/plugins/AstraSkins a soubor gamedata/astra_skins.json. Uchovej databázi plugins/AstraSkins/data/astra_skins.sqlite. Spusť CS2 a ověř seznam pluginů.

AstraSkins © 2026 Ayrton, [MIT](LICENSE-AstraSkins).
