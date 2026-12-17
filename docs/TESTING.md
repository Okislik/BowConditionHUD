# Проверка на Windows / Windows test plan

Запишите версию Survival, версию MelonLoader, разрешение, язык и другие моды. Сначала используйте отдельное тестовое сохранение и только этот мод. Сравните с запуском без мода в тех же условиях.

Record game and loader versions, display resolution, language and other mods. Start with a separate test save and only this mod. Compare to a run without it under the same conditions.

| Проверка / Test | Ожидается / Expected |
|---|---|
| Главное меню, загрузка, пустые руки / Main menu, loading, empty hands | HUD скрыт / Hidden |
| Взять лук, сравнить с инвентарём / Equip a bow, compare inventory | Реальное значение, возможна разница в 1 п. п. при округлении / Same value subject to rounding |
| Выстрел, отмена натяжения / Fire, cancel draw | Значение следует данным предмета без фиксированного списания / Follows actual item condition |
| Сменить два разных лука, затем убрать / Swap two bows, then stow | Показания меняются, затем исчезают / Updates then hides |
| Взять другой предмет / Equip another item | Скрыт / Hidden |
| 29%, 30%, 69%, 70%, 100% | Красный, жёлтый, жёлтый, зелёный, зелёный / Red, yellow, yellow, green, green |
| Пауза, карта, инвентарь, настройки, радиальное меню / Pause, map, inventory, options, radial | Скрыт, возвращается после закрытия / Hides and returns |
| Вход в помещение, выход, повторная загрузка, смерть / Interior, exterior, reload, death | Нет старого значения и дубликатов / No stale or duplicate UI |
| ru, en, Scale, X, Y, Opacity, 720p и 4K / Settings and resolutions | Читаемый текст, нет обрезки, при Opacity 0 скрыт / Legible, within bounds, zero hides |
| 15 минут игры и 10 переходов / 15 minutes and 10 transitions | Сравнить FPS и память, проверить Latest.log / Compare FPS and memory, check for recurring errors |
| Удаление DLL с закрытой игрой / Remove DLL while closed | Сохранение загружается, HUD отсутствует / Save loads without overlay |

При сбое укажите шаги и обезличенные строки BowConditionHUD из лога. Не прикладывайте сохранения, токены, полные логи или библиотеки игры.

Report reproduction steps and redacted BowConditionHUD log lines only. Keep saves, credentials, full logs and game assemblies private.
