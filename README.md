# MatchZyRadio

České číslované menu pro **MatchZy** na CS2. Příkaz `!mzmenu` otevře tréninkové nástroje, připravenost, pauzy a další volby. Doplněk pošle vybraný příkaz jménem hráče, takže o oprávněních dál rozhoduje MatchZy.

**[Stáhnout instalační ZIP pro server](https://raw.githubusercontent.com/Dasky02/MatchZyRadio/main/dist/MatchZyRadio-0.1.1-server.zip)** · **[Instalace krok za krokem](INSTALACE.md)**

## Rychlá instalace

Pokud už máš na serveru CounterStrikeSharp a MatchZy, nemusíš nic kompilovat.

1. Zastav server a rozbal ZIP. V rozbaleném projektu otevři `addons/counterstrikesharp/plugins/`.
2. Nahraj **pouze složku `MatchZyRadio`** do `game/csgo/addons/counterstrikesharp/plugins/` na serveru. Při aktualizaci si zazálohuj vlastní `menu.json`.
3. Spusť server. Ověř v serverové konzoli přes `css_plugins list`, že se načetly MatchZy a MatchZyRadio.
4. Ve hře napiš do chatu `!mzmenu`. Pro nápovědu vyber `!7` a potom `!1`.

## Ovládání

| 1–7 | 8 | 9 | 0 |
|---|---|---|---|
| Vybrat položku | Zpět | Další stránka | Zavřít |

Hráči nic nestahují. Bez nastavení použij `!mzmenu` a potom `!1` až `!9` nebo `!0` v chatu.

Pro otevření přes **F6** si nejdřív poznamenej původní akci přes `bind F6`. Do konzole hry jednou vlož následující příkaz.

```text
bind "F6" "css_mzmenu"
```

Volitelné nastavení horní řady čísel vypíše `!mzbinds` do konzole hry. Zkratky platí i na dalších serverech. Čísla dál přepínají herní sloty. [Nastavení a návrat k původním klávesám](INSTALACE.md#3-ovládání).

## Změna nabídky

Stáhni [editor.html](https://github.com/Dasky02/MatchZyRadio/raw/refs/heads/main/editor.html) ze zdrojového kódu a otevři ho v prohlížeči. Menu si můžeš vyzkoušet i bez serveru. Klikni do náhledu nebo mimo textová pole stiskni 6 a pak 1. Náhled ukáže příkaz pro připravenost hráče. Uprav text, barvy a pořadí položek. Stáhni `menu.json` a nahraj ho vedle DLL. V konzoli serveru spusť `mzradio_reload`.

## Verze a ověření

Verze 0.1.1 se načetla na testovací instanci Linux x64 s CounterStrikeSharp 1.0.381 a MatchZy 0.9.3. Ověřena byla registrace příkazů, navigace a načtení konfigurace. Dřívější test s botem zachytil příkaz pod správným uživatelským číslem, ale CounterStrikeSharp odmítl SteamID bota. Vykreslení, fyzické klávesy a dokončení příkazu s přihlášeným hráčem zatím čekají na ověření. Při vypnutí přes `quit` vrací testovací server chybu 139 i se samotným MatchZy.

## Pro vývojáře

S .NET 8 SDK spusť v Bash `bash build.sh`. Skript sestaví DLL ze složky `src`, spustí kontroly v `checks` a připraví `artifacts/addons`. Do distribuované složky `addons` přenes až ověřenou sestavu. Seznam povolených příkazů upravuj v `src/Radio.cs` i v `editor.html`.

[Licence MIT](LICENSE) se vztahuje na tento doplněk. MatchZy, Metamod a CounterStrikeSharp se instalují zvlášť.
