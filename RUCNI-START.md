# MatchZyRadio 0.1.2 při potížích s restartem

Tento balíček obsahuje stejnou DLL jako serverový ZIP 0.1.2. Liší se umístěním souborů. CounterStrikeSharp 1.0.381 při spuštění prohledává složku `plugins`. Složka `manual` leží vedle ní, takže rádio se načte pouze na pokyn správce. Příčina původního výpadku není potvrzená. Samotné ruční načtení může stále vyvolat chybu.

## Instalace na testovací kopii serveru

1. Zastav testovací server. Přesuň všechny předchozí kopie rádia včetně záloh mimo `addons/counterstrikesharp/plugins/`. Odstraň jen případné příkazy pro automatické načtení MatchZyRadio ze startovní konfigurace. Nech MatchZy i ostatní pluginy beze změny.
2. Rozbal ZIP pro ruční start. Nahraj z něj pouze složku `manual/MatchZyRadio` do odpovídající cesty na serveru. Po nahrání zkontroluj, že DLL leží přesně zde.

```text
game/csgo/addons/counterstrikesharp/manual/MatchZyRadio/MatchZyRadio.dll
```

3. Spusť server. Ověř v serverové konzoli příkazem `css_plugins list`, že běží MatchZy a v seznamu není MatchZyRadio. Pokud už rádio běží, žádnou další kopii nenačítej. Ověř načtení mapy a připojení hráče.
4. Na prázdném testovacím serveru spusť ručně v **serverové konzoli** následující příkazy po jednom. Nepřidávej je do startupu ani do žádného CFG.

```text
css_plugins load manual/MatchZyRadio/MatchZyRadio.dll
css_plugins list
mzradio_status
```

5. Očekávej jedno načtené MatchZyRadio, `enabled=True` a `faults=0`. Správce spustí trénink přes `.prac`. Znovu ověř `mzradio_status` a v režimu `mode=Practice` vyzkoušej v chatu `!mzmenu`. Při `mode=Unavailable` ověř verze MatchZy a CounterStrikeSharp.
6. Pro vypnutí použij `css_plugins unload MatchZyRadio`. Po restartu ověř přes `css_plugins list`, že se načetl pouze původní seznam pluginů. Při dalším použití rádia opakuj krok 4.

## Když server přestane odpovídat

Poznamenej si, jestli se problém projevil před ručním načtením, při načtení, za hry nebo při vypínání. Ulož konzolový log a příslušnou část z `game/csgo/addons/counterstrikesharp/logs/`. Před sdílením odstraň tokeny, hesla a osobní údaje. Pokud se server po ručním načtení zastaví, znovu jej spusť bez ručního příkazu. Pro úplné odebrání přesuň při zastaveném serveru složku `manual/MatchZyRadio` mimo server.
