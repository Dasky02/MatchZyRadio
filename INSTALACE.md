# Instalace MatchZyRadio 0.1.0

MatchZyRadio přidá do CS2 české menu pro ovládání MatchZy. Pokud už na serveru funguje MatchZy, stačí nahrát jednu složku a server restartovat.

## 1. Ověř server

V konzoli serveru spusť `css_plugins list`. V seznamu musí být načtený **MatchZy**. Pokud příkaz nefunguje, zkontroluj instalaci [Metamod:Source](https://www.sourcemm.net/) a [CounterStrikeSharp](https://github.com/roflmuffin/CounterStrikeSharp/releases). Samotný [MatchZy](https://github.com/shobhit-pathak/MatchZy/releases/tag/0.9.3) se instaluje zvlášť.

Ověřená sestava pro načtení pluginu používá Linux x64, CounterStrikeSharp 1.0.381 a MatchZy 0.9.3. Doplněk nepotřebuje Workshop, vlastní databázi ani další plugin pro menu. Na stejném serveru nepoužívej druhý plugin registrující stejné příkazy.

## 2. Nahraj soubory

1. Rozbal instalační ZIP. Pokud máš ZIP z GitHubu, otevři v něm složku projektu.
2. Mezi zápasy zastav server. Při aktualizaci si nejdřív ulož kopii svého `menu.json`.
3. Přes správce souborů hostingu nebo SFTP nahraj složku `addons` do `game/csgo/`. **Sluč obsah s existující složkou `addons`**. Pokud hosting nabízí jen přepsání celé složky, nahraj přímo složku `MatchZyRadio` do `game/csgo/addons/counterstrikesharp/plugins/`.
4. Zkontroluj výsledné umístění tří souborů.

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

### Volitelné klávesy nad WASD

Tento krok provádí každý hráč na vlastním počítači. Ovládání v chatu funguje i bez něj.

1. V herní konzoli si vypiš `key_listboundkeys` a poznamenej si vlastní nastavení čísel. Následující krok přepíše horních deset čísel i pro jiné servery.
2. Ve Steamu otevři u CS2 správu hry a procházení místních souborů. Oba soubory z `client/` zkopíruj do `game/csgo/cfg/`.
3. V konzoli hry spusť `exec mzradio`. Stisk čísla provede volbu menu a současně přepne běžný herní slot. Numpad zůstane beze změny.
4. Výchozí herní sloty vrátíš přes `exec mzdefaults`. Vlastní předchozí bindy obnov podle poznámek z prvního kroku.

## 4. Úprava nabídky

Otevři `editor.html` v prohlížeči. Při úpravě stávající nabídky nejdřív načti její `menu.json`. Uprav názvy, pořadí, barvy nebo příkazy a stáhni výsledek. Nahraď `menu.json` vedle DLL. V konzoli **serveru** spusť `mzradio_reload`. Při chybě zůstane v paměti poslední platná konfigurace. Chybný soubor oprav před restartem.

## Když se menu neotevře

- Pokud chybí plugin v `css_plugins list`, ověř cestu včetně velikosti písmen. Častá chyba je dvojí `addons/addons/`. Logy najdeš v `game/csgo/addons/counterstrikesharp/logs/`.
- Pokud funguje `!mzmenu`, ale nefunguje `!menu`, zkontroluj konflikt s dalším správcem menu.
- Pokud funguje `!1`, ale samotná klávesa 1 ne, ověř umístění souborů na počítači hráče a spusť `exec mzradio`.
- Pokud se objeví hláška „Volba“ bez výsledku, zkus stejný příkaz přímo v chatu a ověř aktuální režim a oprávnění v MatchZy.

## Odinstalace

Zastav server a přesuň pouze složku `MatchZyRadio` mimo `plugins`. Spusť server. Hráči, kteří použili volitelné bindy, si je obnoví podle třetí části.
