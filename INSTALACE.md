# Instalace MatchZyRadio 0.1.1

MatchZyRadio přidá do CS2 české menu pro ovládání MatchZy. Pokud už na serveru funguje MatchZy, stačí nahrát jednu složku a server restartovat.

## 1. Ověř server

V konzoli serveru spusť `css_plugins list`. V seznamu musí být načtený **MatchZy**. Pokud příkaz nefunguje, zkontroluj instalaci [Metamod:Source](https://www.sourcemm.net/) a [CounterStrikeSharp](https://github.com/roflmuffin/CounterStrikeSharp/releases). Samotný [MatchZy](https://github.com/shobhit-pathak/MatchZy/releases/tag/0.9.3) se instaluje zvlášť.

Ověřená sestava pro načtení pluginu používá Linux x64, CounterStrikeSharp 1.0.381 a MatchZy 0.9.3. Doplněk nepotřebuje Workshop, vlastní databázi ani další plugin pro menu. Na stejném serveru nepoužívej druhý plugin registrující stejné příkazy.

## 2. Nahraj soubory

1. Rozbal instalační ZIP. Pokud máš ZIP z GitHubu, otevři v něm složku projektu.
2. Mezi zápasy zastav server. Při aktualizaci si nejdřív ulož kopii svého `menu.json`.
3. Přes správce souborů hostingu nebo SFTP nahraj složku `addons` do `game/csgo/`. **Sluč obsah s existující složkou `addons`**. Pokud hosting nabízí jen přepsání celé složky, nahraj přímo složku `MatchZyRadio` do `game/csgo/addons/counterstrikesharp/plugins/`.
4. Zkontroluj umístění tří provozních souborů. Serverový ZIP obsahuje ve stejné složce i návod a licenci.

```text
game/csgo/addons/counterstrikesharp/plugins/MatchZyRadio/
├── MatchZyRadio.dll
├── MatchZyRadio.deps.json
└── menu.json
```

5. Spusť server. Příkaz `css_plugins list` musí ukázat **MatchZy** a **MatchZyRadio** jako načtené.
6. Připoj se do hry a napiš do chatu `!mzmenu`. Pro rychlou kontrolu zadej postupně `!7` a `!1`. Ve výchozím menu tím zavoláš nápovědu MatchZy. Každou volbu odešli zvlášť.

## 3. Ovládání

Menu otevřeš přes `!mzmenu`, `!radio` nebo `!menu`. V herní konzoli použij `css_mzmenu`.

| Akce | Chat bez nastavování | Horní řada po nastavení |
|---|---|---|
| Vybrat položku | `!1` až `!7` | 1–7 |
| Zpět | `!8` | 8 |
| Další stránka | `!9` | 9 |
| Zavřít | `!0` | 0 |

Například ve výchozím menu volba **6 → 1** označí hráče jako připraveného v rozcvičce. V tréninku **5 → 4** zapne nebo zastaví osobní stopky. Dostupnost každé akce a oprávnění kontroluje MatchZy. Hláška „Volba“ potvrzuje výběr v menu. Příkaz závislý na jiném režimu může MatchZy ignorovat.

### Otevření menu přes F6

Hráči nemusí nic instalovat ani stahovat. Menu jde ovládat přes chat s výchozím nastavením CS2. Pokud chceš klávesovou zkratku, nastav si ji jednou v konzoli **vlastní hry**. Nastavení platí i na jiných serverech. Server hráčům klávesy nemění.

1. Zadej `bind F6` a poznamenej si původní funkci.
2. Vlož následující řádek a potvrď ho Enterem.

```text
bind "F6" "css_mzmenu"
```

3. Zavři konzoli a na serveru s MatchZyRadio stiskni F6. Čísla se tím nemění.
4. Pokud byla F6 původně volná, zkratku odebereš přes `unbind F6`. Jinak vrať původní funkci pomocí `bind "F6" "původní příkaz"`.

### Volitelná horní řada čísel bez stahování

1. V konzoli CS2 si přes `key_listboundkeys` vypiš a ulož vlastní nastavení čísel. Následující změna přepíše horních deset čísel i pro ostatní servery.
2. Do chatu napiš `!mzbinds` nebo v konzoli zadej `css_mzbinds`. Příkaz jen vypíše nápovědu do konzole. Vyber si řádek pro čísla, zkopíruj ho celý do vstupu konzole a potvrď.
3. Čísla 1 až 0 pak vybírají položky a zároveň přepínají běžné herní sloty. Při sledování může hra používat vlastní klávesy. Numpad zůstává beze změny.
4. Pro návrat na standardní sloty použij poslední řádek z výpisu `!mzbinds`. Předchozí vlastní bindy obnov podle poznámek z prvního kroku.

## 4. Úprava nabídky

Volitelný `editor.html` je ve zdrojovém ZIPu. Otevři ho v prohlížeči na svém počítači. Při úpravě stávající nabídky nejdřív načti její `menu.json`. Uprav názvy, pořadí, barvy nebo příkazy a stáhni výsledek. Nahraď `menu.json` vedle DLL. V konzoli **serveru** spusť `mzradio_reload`. Při chybě zůstane v paměti poslední platná konfigurace. Chybný soubor oprav před restartem.

## Když se menu neotevře

- Pokud funguje `!mzmenu`, ale F6 nereaguje, ověř v konzoli hry přes `bind F6`, že vrátí `css_mzmenu`. Na některých klávesnicích je potřeba stisknout Fn + F6.
- Pokud chybí plugin v `css_plugins list`, ověř cestu včetně velikosti písmen. Častá chyba je dvojí `addons/addons/`. Logy najdeš v `game/csgo/addons/counterstrikesharp/logs/`.
- Pokud funguje `!mzmenu`, ale nefunguje `!menu`, zkontroluj konflikt s dalším správcem menu.
- Pokud funguje `!1`, ale samotná klávesa 1 ne, zkontroluj `bind 1` a postupuj podle `!mzbinds`.
- Pokud se objeví hláška „Volba“ bez výsledku, zkus stejný příkaz přímo v chatu a ověř aktuální režim a oprávnění v MatchZy.

## Odinstalace

Zastav server a přesuň pouze složku `MatchZyRadio` mimo `plugins`. Spusť server. Hráči, kteří použili volitelné bindy, si je obnoví podle třetí části.
