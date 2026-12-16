# Ověření MatchZyRadio 0.1.2

Na testovacím serveru se nepodařilo zopakovat stav, kdy po restartu nešlo spustit CS2 až do odstranění rádia. Příčina tohoto výpadku zůstává neznámá. Před nasazením na ostrý server použij kopii stejné instalace včetně dalších pluginů a ověř připojení po druhém startu. Pro případ potíží je připravený [postup obnovy](INSTALACE.md#obnova-serveru).

## Start a vypnutí

Samostatné instance CS2 na Linuxu x64 načetly mapu `de_mirage` a odpovídaly v konzoli. Test používal CounterStrikeSharp 1.0.381 a MatchZy 0.9.3. Výsledek vypnutí udává návratový kód procesu po zadání `quit`.

| Sestava | Start a odezva | Vypnutí |
|---|---|---|
| CS2 | ano | 0 |
| CS2 s Metamodem | ano | 0 |
| Metamod s CounterStrikeSharp bez pluginů | ano | 139 |
| Předchozí sestava s MatchZy | ano | 139 |
| MatchZy s MatchZyRadio 0.1.1 | ano | 139 |
| MatchZy s MatchZyRadio 0.1.2 | ano | 139 |

V testovacím prostředí proces skončil chybou segmentace po `Source2Shutdown` i bez rádia a bez MatchZy. Tato chyba při ukončování zůstává otevřená. Závěr o příčině chyby na jiném hostingu z ní udělat nelze.

## Jak zopakovat test serverového ZIPu

Na stejné instalaci proběhlo pět startů. Po každém startu jsme zkontrolovali `css_plugins list` a `mzradio_status`. Všech pět startů prošlo bez výjimky v logu před vypnutím.

1. S výchozím menu ověř přechody `css_prac`, `css_match`, `css_prac` a `css_exitprac`. Stav se postupně mění na Practice, Match, Practice a Match. Na Mirage hlásí `mzradio_spawns` pět CT a deset T spawnů. Neplatný JSON při ručním `mzradio_reload` ponechal poslední funkční menu.
2. Po restartu spusť `changelevel de_mirage` a po načtení znovu ověř stav.
3. Na testovací kopii si ulož platný `menu.json`. Spusť server s neúplným JSON. Rádio ohlásí `enabled=False`. Obnov původní soubor a zadej `mzradio_reload`. Očekávej `enabled=True`.
4. Stejnou kontrolu zopakuj po startu bez souboru `menu.json`.
5. S platným souborem třikrát spusť `css_plugins reload MatchZyRadio`, potom `css_plugins unload MatchZyRadio` a `css_plugins load MatchZyRadio`. Po každém kroku ověř seznam pluginů.

## Pojistky a rozsah testů

- Rádio nepoužívá zámky, blokující čekání na úlohy ani opakované pokusy o provedení příkazu. Konfiguraci čte při načtení a ruční obnově. Velikost souboru omezuje na 1 MiB.
- Výběr se nejdřív odebere z fronty. Další příkaz nelze do fronty přidat během předávání MatchZy. Maximum je jedna volba na hráče a čtyři předání za jeden tick. Po sekundě volba propadne.
- Před předáním se kontroluje instance MatchZy, trénink, připojení a totožnost hráče. Při ukončení mapy a odpojení se zruší čekající volby bez zápisu do HUD odpojeného hráče. Výjimka při zpracování ticku vypne rádio a zvýší `faults`.
- `bash build.sh` provedl 802 kontrol. Zahrnují všech 35 výchozích položek, hodnoty parametrů, rychlé opakování vstupů, 100 000 pokusů o zařazení voleb do 64 slotů a zákaz opakovaného vstupu do fronty. Editor prošel deseti cestami v prohlížeči.
- V oddělené simulaci s náhradou rozhraní hry jsme ověřili odpojení, výměnu hráče na stejném slotu, změnu režimu, opětovné načtení MatchZy a zavření 64 nabídek. Na skutečném serveru proběhly konzolové testy bez hráčů. Ovládání F6 bylo hráčem ověřeno na předchozí testovací sestavě. U této verze ještě zbývá zkouška s hráči a dalšími pluginy konkrétního hostingu.

## Aktualizace a ruční načtení

Při přechodu z 0.1.1 na 0.1.2 naběhl server s původním menu i po výměně celé složky. Při testu se zálohou uloženou v `plugins/backup/MatchZyRadio/` načetl CounterStrikeSharp také záložní DLL. Při dvou kopiích 0.1.2 se odpověď na `mzradio_status` vypsala dvakrát. Úplný výpadek jsme v tomto testu nepozorovali. Zálohy proto ukládej mimo strom `plugins`.

Při potížích s automatickým startem lze zkusit [ruční načtení](RUCNI-START.md). Balíček obsahuje stejné provozní soubory jako 0.1.2, umístěné mimo strom automaticky načítaných pluginů.

Na zkušebním serveru s ručním balíčkem proběhly tři starty. Při každém z nich se automaticky načetl pouze MatchZy. Při prvních dvou bězích jsme po načtení mapy zapnuli rádio ručně a ověřili přechod do tréninku. Při druhém běhu jsme ho také za provozu vypnuli. Na lokální dotaz A2S_INFO server odpověděl před zapnutím, po zapnutí i po vypnutí rádia. Síťový dotaz ověřuje dostupnost serveru pro výpis informací. Připojení hráče přes hosting je třeba ověřit zvlášť. Při ukončení procesu přes `quit` přetrvává výše popsaná chyba 139.
