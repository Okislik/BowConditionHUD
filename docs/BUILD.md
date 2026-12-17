# Сборка на Mac и Windows / Build on Mac and Windows

Проект AnyCPU под net6.0 собирается с .NET SDK 8. Саму игру устанавливать на Mac не нужно. Для воспроизводимой сборки используйте [MelonLoader 0.7.2 x64](https://github.com/LavaGang/MelonLoader/releases/tag/v0.7.2). Компилятор использует только публичную сборку загрузчика. Игровые типы разрешаются при запуске через сгенерированные IL2CPP-обёртки.

Use [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) for your host architecture. The AnyCPU output targets net6.0 for the Windows loader. No game files are required at build time. Run commands from the repository root. The first restore may download the net6.0 reference packs.

## macOS ARM64

Если SDK отсутствует, установите официальный пакет macOS Arm64 или используйте команды ниже. При наличии SDK пропустите установку.

If needed, install the macOS Arm64 SDK package or use the official installer script.

```sh
curl -fsSL https://dot.net/v1/dotnet-install.sh -o /tmp/bow-dotnet-install.sh
bash /tmp/bow-dotnet-install.sh --channel 8.0 --architecture arm64 --install-dir "$HOME/.local/share/BowConditionHUD/sdk8"
```

Для локально установленного SDK выполните экспорт в каждом новом терминале. При системной установке пропустите первую строку.

For a local SDK, set PATH in each new terminal. Skip the export for a system installation.

```sh
export PATH="$HOME/.local/share/BowConditionHUD/sdk8:$PATH"
dotnet --version
mkdir -p .local
curl -fLsS https://github.com/LavaGang/MelonLoader/releases/download/v0.7.2/MelonLoader.x64.zip -o .local/ml.zip
echo "5cedb66dc5595de19fd4dd6b4c178440da293c6d7f511e14bdf0fea407c9a1f7  .local/ml.zip" | shasum -a 256 -c - && unzip -qo .local/ml.zip 'MelonLoader/net6/*' -d .local
dotnet build BowConditionHUD.csproj -c Release
dotnet run --project tests -c Release
```

## Windows PowerShell

С установленным загрузчиком замените путь на свой. Use the actual directory of the installed loader.

```powershell
dotnet build BowConditionHUD.csproj -c Release "-p:MelonDir=C:\Games\TheLongDark\MelonLoader\net6"
dotnet run --project tests -c Release
```

Результат / Output — `bin/Release/net6.0/BowConditionHUD.dll`.

## Проверка после обновления / Checking an update

1. Запишите версии Survival и MelonLoader. Запустите обновлённую игру с загрузчиком до главного меню и выйдите. После обновления игры не используйте старые обёртки.
2. Для дополнительной проверки на Mac скопируйте из `TheLongDark/MelonLoader/Il2CppAssemblies/` в игнорируемую папку `.local/interop/` только три файла из списка ниже. На Windows можно передать путь к исходной папке напрямую.
3. Проверьте имена членов. Проверка не выполняет код этих DLL. Она не доказывает совпадение сигнатур и поведения. При ошибках проверьте актуальные обёртки локально, обновите `src/GameReader.cs`, `src/HudRenderer.cs` и тесты. Пройдите [ручной сценарий](TESTING.md).
4. Для новой версии загрузчика обновите ссылку и SHA-256 в workflow и инструкции. Версия мода задаётся в `BowConditionHUD.csproj` через `Version`.

After each update, launch the game once with MelonLoader, then exit. For optional metadata checks, copy these three files from `MelonLoader/Il2CppAssemblies/` to a private `.local/interop/` folder or supply the original directory on Windows.

- `Assembly-CSharp.dll`
- `UnityEngine.CoreModule.dll`
- `UnityEngine.IMGUIModule.dll`

```sh
dotnet run --project tests -c Release -- .local/interop
```

The check reads names only. Confirm signatures locally, update bindings and tests if necessary, then test in game. Never commit or distribute game files. Update the loader URL and hash together when changing versions.

## Источники / References

- [SelectingBad](https://github.com/gizlikodlar/SelectingBad/blob/b8ea26c4e14364b9f4384b40d073a0e5c4000db4/src/SelectingBadMod.cs) — held gear, bow component and normalized condition on 2.61.
- [SmartRadialMenu](https://github.com/gizlikodlar/SmartRadialMenu/blob/ecba7bd73a9f8b5afd8db2ce890f573208fcebe0/src/RadialMod.cs) — actions radial panel on 2.61.
- [GearInfo](https://github.com/HAHAYOUDEAD/GearInfo/blob/HEAD/vs/src/InfoHarvester.cs) — normalized condition scale.
- [Status Rate HUD](https://github.com/SuzyQrious/StatusRate-Hud/blob/HEAD/StatusRateHud.cs) — HUD visibility and IMGUI usage.
- [Architect](https://github.com/HAHAYOUDEAD/Architect/blob/HEAD/vs/src/UnbreakablePatches.cs) — optional overlay flag.
- [TLD-Mods](https://github.com/TLD-Mods), [TLDModTemplate](https://github.com/Kardyne/TLDModTemplate), [TLDBuildExtensions](https://github.com/Kardyne/TLDBuildExtensions) — mod project structure and local dependency discovery.
- [MelonLoader](https://github.com/LavaGang/MelonLoader), [Il2CppInterop](https://github.com/BepInEx/Il2CppInterop), [Harmony](https://github.com/pardeike/Harmony) — runtime context. This mod uses loader callbacks and MelonPreferences. No additional Harmony patches or ModSettings dependency.
