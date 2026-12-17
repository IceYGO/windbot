# SQLite for Windows

WindBot bundles the official SQLite binaries for Windows. [Mono.Data.Sqlite](../Mono.Data.Sqlite/README.md) loads the DLL that matches the WindBot process architecture.

## Current DLL version

Both the x86 and x64 DLLs currently bundled with WindBot are from [SQLite 3.53.4](https://www.sqlite.org/releaselog/3_53_4.html).

| Local file | Official SQLite archive | SHA-256 of the extracted DLL |
| --- | --- | --- |
| `x86/sqlite3.dll` | [sqlite-dll-win-x86-3530400.zip](https://www.sqlite.org/2026/sqlite-dll-win-x86-3530400.zip) | `1c2fcfa7632b6025829e3539142f1b7ebdbc5bb44d4fd6cc0f42f83715d2eb9f` |
| `x64/sqlite3.dll` | [sqlite-dll-win-x64-3530400.zip](https://www.sqlite.org/2026/sqlite-dll-win-x64-3530400.zip) | `ab57d0437795ecc757cb693f32ea224173fa9856594d95cfa6b5033e645cd1ec` |

Both DLLs contain the same `SQLITE_SOURCE_ID` published in the release notes.

```text
2026-07-24 19:02:57 bf7c7f30031888f4e796e429ab3978879485813aaca6f641c7b33e4e09459bcc
```

SQLite is in the [public domain](https://www.sqlite.org/copyright.html).
