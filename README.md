# BowConditionHUD

[English](#english) · [Сборка / Build](docs/BUILD.md) · [Тестирование / QA](docs/TESTING.md) · [GitHub Releases](docs/RELEASE.md)

## Русский

Мод для The Long Dark на Windows x64. Когда в руках лук, на HUD появляются **ЛУК  82%** и тонкая полоска. Значение берётся из игрового метода `GetNormalizedCondition()` до 20 раз в секунду. Полоска показывает полученную долю, текст отбрасывает дробную часть процента. Нет подсчёта выстрелов, записи в сохранения или правок механики игры.

**Экспериментальная версия 0.1.0.** [Объявление Steam](https://steamcommunity.com/app/305620/announcements/) указывает Survival 2.61 (191146). В [каталоге модов](https://tldmods.net/) пока указаны 2.60 и MelonLoader 0.7.2. Компиляция также проверена с [0.7.3](https://github.com/LavaGang/MelonLoader/releases/tag/v0.7.3). Работа в игре пока не подтверждена. Версию своей игры сверьте в главном меню.

### Установка и удаление

1. Установите [MelonLoader для Windows x64](https://github.com/LavaGang/MelonLoader/releases/tag/v0.7.2) по [инструкции сообщества](https://tldmods.net/). Один раз запустите игру и закройте её после появления главного меню.
2. Скопируйте только `BowConditionHUD.dll` из Release или локальной сборки в папку `Mods` рядом с `tld.exe`. При обновлении замените старую DLL с закрытой игрой.
3. Загрузите сохранение и возьмите лук. При проблемах найдите BowConditionHUD в `MelonLoader/Latest.log`. Отсутствие нужного API отключает HUD до перезапуска.
4. Для удаления закройте игру и уберите DLL. При желании удалите только секцию `[BowConditionHUD]` из настроек, сохранив параметры других модов.

### Настройки

После первого штатного выхода из игры отредактируйте существующую секцию в `UserData/MelonPreferences.cfg`. Настройки читаются при запуске. Отдельный мод меню не требуется.

```toml
[BowConditionHUD]
Scale = 1.0
X = 0.9
Y = 0.8
Opacity = 0.9
Language = "ru"
```

| Ключ / Key | Значение | Meaning |
|---|---|---|
| Scale | Масштаб 0.5–3 | Size multiplier 0.5–3 |
| X | 0 слева, 1 справа | 0 left, 1 right |
| Y | 0 сверху, 1 снизу | 0 top, 1 bottom |
| Opacity | 0 скрыто, 1 непрозрачно | 0 hidden, 1 opaque |
| Language | ru — ЛУК, en — BOW | ru for Russian, en for English |

Зелёный от 70%, жёлтый от 30% до 69% включительно, красный ниже 30%. При смене предмета, открытии меню или отсутствии персонажа индикатор должен исчезнуть. Внешний вид использует шрифт Unity, тень и приглушённые цвета. Ресурсы игры в мод не включены.

## English

BowConditionHUD adds a small **BOW  82%** label and a slim bar to The Long Dark on Windows x64. It reads the held bow's `GetNormalizedCondition()` up to 20 times per second. The bar uses the raw fraction. Text shows whole percentages rounded down. Green starts at 70%, yellow at 30%, and red covers lower values. The overlay should hide in menus, when the player is unavailable or when the bow is put away. No shot counting, save edits or gameplay patches.

**Experimental 0.1.0.** [Steam](https://steamcommunity.com/app/305620/announcements/) lists Survival 2.61 (191146). [TLD Modlist](https://tldmods.net/) still lists 2.60 with MelonLoader 0.7.2. Compilation also passed with 0.7.3. Windows gameplay is unverified.

1. Install [MelonLoader x64](https://github.com/LavaGang/MelonLoader/releases/tag/v0.7.2), launch once to the main menu and exit.
2. Copy only `BowConditionHUD.dll` from a release or [local build](docs/BUILD.md) into `Mods` next to `tld.exe`. Replace the previous DLL with the game closed.
3. Load a save and equip a bow. Look for BowConditionHUD in `MelonLoader/Latest.log` if it is missing. Incompatible bindings disable the overlay until restart.
4. After a clean exit, edit the existing section in `UserData/MelonPreferences.cfg` using the table above. Set `Language = "en"` for English. Restart to apply. No extra settings mod required.
5. To uninstall, close the game and remove the DLL. Optionally remove only its preferences section.

See [build and update instructions](docs/BUILD.md), [Windows checklist](docs/TESTING.md) and [release guide](docs/RELEASE.md).

[MIT](LICENSE) · Unofficial community project. The Long Dark belongs to Hinterland Studio.
