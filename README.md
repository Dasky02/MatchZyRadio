# MatchZyRadio

Číslované rádio pro trénink v MatchZy. Otevři `!mzhud` pro nabídku na obrazovce nebo `!mzmenu` pro nabídku v chatu. Po `.match` nebo `.exitprac` se rádio zavře a zůstane vypnuté až do nového tréninku. Oprávnění příkazů řídí MatchZy.

**[Stáhnout ZIP 0.1.2 pro server](dist/MatchZyRadio-0.1.2-server.zip?raw=true)** · **[F6 bez držení](dist/MatchZyRadio-0.1.2-toggle.zip?raw=true)** · **[F6 s držením](dist/MatchZyRadio-0.1.2-binds.zip?raw=true)** · **[Instalace krok za krokem](INSTALACE.md)**

**Pokud server po restartu nenaběhl**, ponech rádio mimo automatické načítání. Pro test na kopii serveru použij [ZIP pro ruční start](dist/MatchZyRadio-0.1.2-manual.zip?raw=true) a [návod k ručnímu načtení](RUCNI-START.md). Tento balíček se používá samostatně. Nekombinuj ho s běžnou instalací.

## Rychlá instalace

Pokud už máš na serveru CounterStrikeSharp a MatchZy, nemusíš nic kompilovat.

1. Zastav server a rozbal ZIP. V rozbaleném projektu otevři `addons/counterstrikesharp/plugins/`.
2. Nahraj **pouze složku `MatchZyRadio`** do `game/csgo/addons/counterstrikesharp/plugins/` na serveru. Před aktualizací přesuň starou složku mimo `plugins`. Použij celý nový balíček včetně `menu.json`.
3. Spusť server. Ověř v serverové konzoli přes `css_plugins list`, že se načetly MatchZy a MatchZyRadio.
4. Spusť trénink přes `.prac`. Zadej do chatu postupně `!mzmenu`, `!1` a `!2` pro nabídku CT spawnů.

## Ovládání

| 1–7 | 8 | 9 | 0 |
|---|---|---|---|
| Vybrat položku | Zpět | Další stránka | Zavřít |

Pro chat hráči nic nestahují. Bez nastavení použij `!mzmenu` a potom `!1` až `!9` nebo `!0` v chatu.

Přes `!mzhud` otevřeš menu uprostřed obrazovky. Pro volbu klávesami si nejdřív ulož původní nastavení příkazem `key_listboundkeys`. Obě varianty přepíšou F6 a horní řadu čísel i na jiných serverech.

### F6 bez držení

1. Stáhni [ZIP pro přepínání F6](dist/MatchZyRadio-0.1.2-toggle.zip?raw=true) a rozbal soubory na svém PC do `game/csgo/cfg/`.
2. V konzoli CS2 spusť `exec mztoggle`. Pro trvalé nastavení v `autoexec.cfg` nahraď starý řádek `exec mzradio` nebo původní bind s `+mzr_hold` řádkem `exec mztoggle`.
3. Stiskni a pusť **F6**, pak vybírej čísly. Třeba **F6 → 1 → 1 → 1** vybere první spawn tvého týmu. Po posledním čísle se automaticky obnoví běžné sloty 1–0 a další **F6** rovnou otevře nové menu. Kdykoliv můžeš výběr zrušit pomocí **0** nebo **F6**.

Pokud už máš starší CFG, přepiš `mztoggle.cfg` novým souborem a spusť znovu `exec mztoggle`. Restart serveru není potřeba. Mimo menu má příkaz `bind 1` vrátit `slot1` a `bind F6` má vrátit `mzr_on`.

**Kdy použít 0 ručně** — CFG sleduje volby klávesami podle výchozího menu 0.1.2. Když nabídka vyprší, server ji odmítne nebo ji dokončíš přes chat, klient o tom nedostane zprávu. V takovém případě vrať sloty pomocí **0** nebo `exec mztoggle`. U spawnů vybírej pouze zobrazená čísla a stránky. Pro vlastní rozložení příkazů zvol variantu s držením F6.

### Původní ovládání držením F6

Příkaz `exec mzradio` a nápověda `!mzbinds` používají držení F6. Po puštění se obnoví výchozí sloty. Podrobnosti najdeš v [návodu](INSTALACE.md#3-ovládání).

| Číslo | Skupina | Příkazy v pořadí |
|---|---|---|
| 1 | Spawns | `.spawn`, `.ctspawn`, `.tspawn`, `.bestspawn`, `.worstspawn` |
| 2 | Bots | `.bot`, `.nobots`, `.crouchbot`, `.boost`, `.crouchboost` |
| 3 | Nades | `.loadnade`, `.savenade`, `.importnade`, `.listnades` |
| 4 | Nade Throw | `.rethrow`, `.throwindex <index>`, `.lastindex`, `.delay <number>` |
| 5 | Utility & Toggles | `.clear`, `.fastforward`, `.last`, `.back`, `.solid`, `.impacts`, `.traj` |
| 6 | Utility & Toggles | `.savepos`, `.loadpos` |
| 7 | Sides & Others | `.ct`, `.t`, `.spec`, `.fas`, `.god`, `.dryrun`, `.break`, `.exitprac` |

## Změna nabídky

Ze složky projektu otevři [editor.html](editor.html) v prohlížeči. Menu si můžeš vyzkoušet i bez serveru. Klikni do náhledu nebo mimo textová pole stiskni 1, 2 a 4. Náhled ukáže příkaz pro CT spawn 4. Uprav text, barvy a pořadí položek. Stáhni `menu.json` a nahraj ho vedle DLL. V konzoli serveru spusť `mzradio_reload`.

## Verze a ověření

Na Linuxu x64 s CounterStrikeSharp 1.0.381 a MatchZy 0.9.3 prošlo pět startů včetně chybějícího a poškozeného menu. Chyba 139 při vypínání přes `quit` se na testovací sestavě objevila i se samotným CounterStrikeSharp. Před nasazením vyzkoušej restart na kopii serveru. Podrobnosti najdeš v [testech stability](STABILITA.md) a [postupu obnovy](INSTALACE.md#obnova-serveru).

## Pro vývojáře

S .NET 8 SDK spusť v Bash `bash build.sh`. Skript sestaví DLL ze složky `src`, spustí kontroly v `checks` a připraví `artifacts/addons`. Pro aktualizaci distribuované složky `addons` a všech čtyř ZIPů v `dist` spusť `bash build.sh --package` s Pythonem 3. Seznam povolených příkazů upravuj v `src/Radio.cs` i v `editor.html`.

[Licence MIT](LICENSE) se vztahuje na tento doplněk. MatchZy, Metamod a CounterStrikeSharp se instalují zvlášť.
