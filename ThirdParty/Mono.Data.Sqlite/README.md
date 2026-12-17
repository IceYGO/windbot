# Mono.Data.Sqlite

WindBot uses this SQLite provider to read the YGOPro card database. The source comes from [Mono's `mcs/class/Mono.Data.Sqlite` directory](https://github.com/mono/mono/tree/main/mcs/class/Mono.Data.Sqlite). WindBot commit `42f7f36` contains the original import.

## Build integration

- [WindBot.csproj](../../WindBot.csproj) compiles the provider directly into `WindBot.exe` with `SQLITE_STANDARD` defined and unsafe code enabled. This removes the need to distribute a separate `Mono.Data.Sqlite.dll`.
- WindBot omits Mono's Makefile, source lists and test exclusion lists. MSBuild embeds `resources/SR.resx` as `SR.resources`, so the prebuilt resource file is also omitted.
- [MonoPInvokeCallbackAttribute.cs](MonoPInvokeCallbackAttribute.cs) is included locally because Mono's build references it from [outside the provider directory](https://github.com/mono/mono/blob/main/mcs/class/System/Mono.Util/MonoPInvokeCallbackAttribute.cs).

## Local source changes

- [UnsafeNativeMethods.cs](Mono.Data.Sqlite_2.0/UnsafeNativeMethods.cs) preloads `x86/sqlite3.dll` or `x64/sqlite3.dll` from the application directory on Windows. It selects the DLL by process bitness so an Any CPU build can run in either mode. If loading fails, the exception identifies the expected path and includes the Win32 error code when available.
- [SQLiteFunction.cs](Mono.Data.Sqlite_2.0/SQLiteFunction.cs) also scans the provider's own assembly for user-defined SQL functions. This allows WindBot to discover functions compiled into the same executable as the provider.
- [SQLiteFunction.cs](Mono.Data.Sqlite_2.0/SQLiteFunction.cs) suppresses compiler warning `CS0649` only for the unassigned `CollationSequence._func` field.
- [SQLiteConnection.cs](Mono.Data.Sqlite_2.0/SQLiteConnection.cs) preserves commas inside quoted database paths while still accepting commas as connection string separators.

## License notices

[Mono's license](https://github.com/mono/mono/blob/main/LICENSE) generally covers its class libraries under the MIT License. The imported source files retain their individual notices.

- Robert Simpson released the original SQLite provider code into the public domain, as stated in the headers of [SQLiteConnection.cs](Mono.Data.Sqlite_2.0/SQLiteConnection.cs) and most other files in `Mono.Data.Sqlite_2.0`.
- [SqliteDataSourceEnumerator.cs](Mono.Data.Sqlite_2.0/SqliteDataSourceEnumerator.cs) and [MonoPInvokeCallbackAttribute.cs](MonoPInvokeCallbackAttribute.cs) contain their own MIT license notices.
