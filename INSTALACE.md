# Instalace MatchZyRadio 0.1.2

MatchZyRadio přidá do CS2 české menu pro ovládání MatchZy. Pokud už na serveru funguje MatchZy, stačí nahrát jednu složku a server restartovat.

## 1. Ověř server

V konzoli serveru spusť `css_plugins list`. V seznamu musí být načtený **MatchZy**. Pokud příkaz nefunguje, zkontroluj instalaci [Metamod:Source](https://www.sourcemm.net/) a [CounterStrikeSharp](https://github.com/roflmuffin/CounterStrikeSharp/releases). Samotný [MatchZy](https://github.com/shobhit-pathak/MatchZy/releases/tag/0.9.3) se instaluje zvlášť.

Ověřená sestava pro načtení pluginu používá Linux x64, CounterStrikeSharp 1.0.381 a MatchZy 0.9.3. Doplněk nepotřebuje Workshop, vlastní databázi ani další plugin pro menu. Na stejném serveru nepoužívej druhý plugin registrující stejné příkazy.

## 2. Nahraj soubory

1. Stáhni a rozbal [serverový ZIP 0.1.2](https://raw.githubusercontent.com/Dasky02/MatchZyRadio/v0.1.2/dist/MatchZyRadio-0.1.2-server.zip). Nejdřív vyzkoušej instalaci a opakovaný start na kopii serveru.
2. Mezi zápasy zastav server. Při aktualizaci přesuň starou složku `MatchZyRadio` včetně konfigurace mimo `plugins`. Záložní DLL vedle pluginů může způsobit dvojí načtení.
3. Ze ZIPu nahraj **jen složku** `addons/counterstrikesharp/plugins/MatchZyRadio` do `game/csgo/addons/counterstrikesharp/plugins/`. Ponech ostatní pluginy i nastavení MatchZy beze změn.
4. Zkontroluj umístění tří provozních souborů. Serverový ZIP obsahuje ve stejné složce i návod a licenci.

```text
game/csgo/addons/counterstrikesharp/plugins/MatchZyRadio/
├── MatchZyRadio.dll
├── MatchZyRadio.deps.json
└── menu.json
```

5. Spusť server. Příkaz `css_plugins list` musí ukázat **MatchZy** a **MatchZyRadio** jako načtené.
6. Zadej do serverové konzole `mzradio_status`. Očekávej `enabled=True` a `faults=0`. Zopakuj start se stejnou složkou a ověř, že se na server dá připojit.
7. Správce spustí trénink přes `.prac`. V chatu zadej postupně `!mzmenu`, `!1` a `!2`. Zobrazí se seznam CT spawnů. Přes `!0` ho zavřeš.

### Režimy MatchZy

Rádio je dostupné jen v tréninku. Po `.match` nebo `.exitprac` se zavře i rozpracovaná volba a zruší se čekání na textový vstup. Zámek platí už při zápasové rozcvičce. Po `.prac` můžeš menu znovu otevřít. V zápase dál fungují samotné příkazy MatchZy podle jeho oprávnění. Zkratka F6 zůstane v CS2 uložená. Po puštění se čísla vrátí na výchozí sloty.

V serverové konzoli ověř stav přes `mzradio_status`. Při `mode=Practice` je rádio dostupné. Při `mode=Match` nebo `mode=Unavailable` je zamčené. Počty spawnů vypíše `mzradio_spawns`. Detekce používá správce pluginů CounterStrikeSharp a stavová pole MatchZy 0.9.3. Po aktualizaci ověř oba režimy. Pokud stav nelze přečíst, rádio zůstane vypnuté.

## 3. Ovládání

Přes `!mzmenu`, `!mzchat`, `!csmenu`, `!radio` nebo `!menu` se nabídka vypíše do tvého chatu. Uprostřed obrazovky ji otevřeš přes `!mzhud` nebo v konzoli přes `css_mzhud`. Po 30 sekundách nečinnosti výběr ve výchozím nastavení vyprší.

| Akce | Chat bez nastavování | Při držení F6 |
|---|---|---|
| Vybrat položku | `!1` až `!7` | 1–7 |
| Zpět | `!8` | 8 |
| Další stránka | `!9` | 9 |
| Zavřít | `!0` | 0 |

### Nabídka tréninku

| Číslo | Skupina | Příkazy v pořadí |
|---|---|---|
| 1 | Spawns | `.spawn`, `.ctspawn`, `.tspawn`, `.bestspawn`, `.worstspawn` |
| 2 | Bots | `.bot`, `.nobots`, `.crouchbot`, `.boost`, `.crouchboost` |
| 3 | Nades | `.loadnade`, `.savenade`, `.importnade`, `.listnades` |
| 4 | Nade Throw | `.rethrow`, `.throwindex <index>`, `.lastindex`, `.delay <number>` |
| 5 | Utility & Toggles | `.clear`, `.fastforward`, `.last`, `.back`, `.solid`, `.impacts`, `.traj` |
| 6 | Utility & Toggles | `.savepos`, `.loadpos` |
| 7 | Sides & Others | `.ct`, `.t`, `.spec`, `.fas`, `.god`, `.dryrun`, `.break`, `.exitprac` |

- U `.spawn` vybereš číslo pro svůj tým. U `.ctspawn` a `.tspawn` vybíráš z dostupných spawnů uvedené strany. Na Mirage **1 → 2 → 4** odešle `.ctspawn 4`, **1 → 3 → 9 → 1** odešle `.tspawn 8`. U `.bestspawn` a `.worstspawn` vybírá místo MatchZy automaticky.
- Při více než sedmi možnostech zvol **9** pro pokračování. **8** tě vrátí o stránku zpět nebo po první stránce do nadřazené nabídky. Poslední položka `.exitprac` je pod **7 → 9 → 1**.
- `.throwindex` a `.back` nabízí indexy 1–14, `.delay` má předvolené hodnoty v sekundách. Na poslední stránce lze zvolit vlastní hodnotu a do 60 sekund ji poslat přes `/mzarg 15`, `/mzarg 1 2` pro více indexů u `.throwindex` nebo `/mzarg 1.5` pro zpoždění. Rádio povolí nejvýše osm indexů najednou a zpoždění 0 až 60 sekund. Dostupnost indexů ověřuje MatchZy.
- Po výběru `.loadnade`, `.savenade` nebo `.importnade` pusť F6 a do 60 sekund napiš do chatu `/mzarg` následované názvem, názvem s volitelným popisem nebo kódem z MatchZy. Příklad pro uložení je `/mzarg test1 moje pozice`. Otevření nové nabídky předchozí čekání zruší.
- O oprávnění a provedení příkazu rozhoduje MatchZy. Hláška „Volba“ oznamuje vybraný příkaz.

### Číselné menu při držení F6

Hráčům stačí chat. Pro výběr klávesami bez přepnutí slotu si každý hráč může nastavit F6 v konzoli CS2.

1. Poznamenej si původní nastavení F6 a horních čísel přes `key_listboundkeys`. Změna platí i na dalších serverech.
2. Stáhni [ZIP s bindy](https://raw.githubusercontent.com/Dasky02/MatchZyRadio/v0.1.2/dist/MatchZyRadio-0.1.2-binds.zip), rozbal oba soubory na svém počítači do `game/csgo/cfg/` a do konzole hry zadej `exec mzradio`. Stejného výsledku dosáhneš vložením celého řádku níže. Zobrazíš ho také přes `!mzbinds`.

```text
alias +mzr_hold "bind 1 css_1; bind 2 css_2; bind 3 css_3; bind 4 css_4; bind 5 css_5; bind 6 css_6; bind 7 css_7; bind 8 css_8; bind 9 css_9; bind 0 css_0; css_mzhud"; alias -mzr_hold "bind 1 slot1; bind 2 slot2; bind 3 slot3; bind 4 slot4; bind 5 slot5; bind 6 slot6; bind 7 slot7; bind 8 slot8; bind 9 slot9; bind 0 slot10; css_0"; bind F6 +mzr_hold; -mzr_hold
```

3. Drž F6 po celou dobu výběru. Například stiskni 1, potom 2, pak 4 a pusť F6. Při puštění se menu zavře a čísla se vrátí na výchozí sloty. Pokud menu vyprší nebo provede akci, vrať čísla k běžné funkci puštěním F6.
4. Po restartu CS2 je potřeba znovu načíst aliasy. Pro automatické načtení můžeš řádek přidat do vlastního `game/csgo/cfg/autoexec.cfg`. Pokud máš zdrojové soubory projektu, můžeš také zkopírovat `client/mzradio.cfg` do `game/csgo/cfg/` a do autoexec přidat `exec mzradio`.

### Návrat k běžným slotům

Odeber z autoexec případný řádek pro MatchZyRadio. Příkaz `exec mzdefaults` ze ZIPu nebo řádek níže nastaví výchozí horní čísla a otevření HUD stiskem F6. Vlastní zkratky obnov podle poznámek z prvního kroku.

```text
bind 1 slot1; bind 2 slot2; bind 3 slot3; bind 4 slot4; bind 5 slot5; bind 6 slot6; bind 7 slot7; bind 8 slot8; bind 9 slot9; bind 0 slot10; bind F6 css_mzhud
```

## 4. Úprava nabídky

Volitelný `editor.html` je ve zdrojovém ZIPu. Otevři ho v prohlížeči na svém počítači. Při úpravě stávající nabídky nejdřív načti její `menu.json`. Uprav názvy, pořadí, barvy nebo příkazy a stáhni výsledek. Nahraď `menu.json` vedle DLL. V konzoli **serveru** spusť `mzradio_reload`. Při chybě zůstane v paměti poslední platná konfigurace. Chybný soubor oprav před restartem.

## Když se menu neotevře

- Pokud funguje `!mzmenu`, ale F6 nereaguje, ověř v konzoli hry přes `bind F6`, že vrátí `+mzr_hold`, a načti znovu aliasy. Na některých klávesnicích je potřeba stisknout Fn + F6.
- Pokud chybí plugin v `css_plugins list`, ověř cestu včetně velikosti písmen. Častá chyba je dvojí `addons/addons/`. Logy najdeš v `game/csgo/addons/counterstrikesharp/logs/`.
- Pokud funguje `!mzmenu`, ale nefunguje `!menu`, zkontroluj konflikt s dalším správcem menu.
- Pokud funguje `!1`, ale samotná klávesa 1 ne, zkontroluj, že držíš F6, a postupuj podle `!mzbinds`.
- Pokud se objeví hláška „Volba“ bez výsledku, zkus stejný příkaz přímo v chatu a ověř aktuální režim a oprávnění v MatchZy.

## Obnova serveru

- Pokud server po restartu nenaběhne, zastav případné automatické restarty. Ulož startovní log. Při zastaveném serveru přesuň celou složku `MatchZyRadio` mimo `plugins` a spusť server se samotným původním nastavením. Ověř načtení MatchZy i připojení hráče.
- Pokud konzole odpovídá, můžeš rádio dočasně vypnout přes `css_plugins unload MatchZyRadio`. Výsledek ověř přes `css_plugins list`. Při dalším startu se plugin ze složky znovu načte.
- Při `enabled=False` ověř `menu.json` vedle DLL. Použij platný soubor UTF-8 do 1 MiB. Spusť `mzradio_reload` a `mzradio_status`. Při růstu `faults` rádio vypni a ulož log. Hodnota `sent` počítá předání příkazů do hry, jejich provedení závisí na MatchZy.
- Pro návrat k dříve funkční verzi obnov při zastaveném serveru celou její složku včetně odpovídajícího `menu.json`. Nekombinuj soubory z různých verzí.
- Při chybě si zaznamenej verze CS2, Metamod, CounterStrikeSharp a MatchZy, čas, mapu a poslední akci. Rozliš, zda chyba nastala při vypínání, startu nebo za hry. Před sdílením logu odstraň tokeny, hesla a osobní údaje.

## Odinstalace

Zastav server a přesuň pouze složku `MatchZyRadio` mimo `plugins`. Spusť server. Hráči, kteří použili volitelné bindy, si je obnoví podle třetí části.
