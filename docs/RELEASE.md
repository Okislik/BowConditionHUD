# Публикация / Publishing

Все команды ниже выполняет владелец, когда решит опубликовать проект. Сборочный workflow не создаёт релизы. Автоматически загружается только DLL как артефакт проверки GitHub Actions.

Run these commands only when ready to publish. CI uploads DLL artifacts and has no release permissions.

1. Пройдите [проверки](TESTING.md). Обновите `Version` в csproj и CHANGELOG.md, укажите проверенные версии. Для непроверенной сборки используйте отметку Pre-release.
2. На GitHub создайте пустой публичный репозиторий BowConditionHUD без автогенерации README. Замените YOUR_LOGIN и проверьте список файлов.
3. Create an empty public GitHub repository. Replace YOUR_LOGIN and review tracked files before pushing.

```sh
git status --short
git ls-files
git remote add origin https://github.com/YOUR_LOGIN/BowConditionHUD.git
git push -u origin main
```

Для обновлений пропустите добавление origin. Зафиксируйте изменения, отправьте main и дождитесь успешной сборки. Используйте новый тег для каждой версии.

For subsequent updates, commit the changes, push main and wait for CI. Use a fresh tag matching the project version.

```sh
git tag -a v0.1.0 -m "BowConditionHUD 0.1.0"
git push origin v0.1.0
```

Откройте Releases → Draft a new release. Выберите тег, скопируйте описание версии из CHANGELOG.md, укажите версии игры и загрузчика. Прикрепите только `BowConditionHUD.dll` из проверенной сборки. Проверьте черновик перед публикацией. Не добавляйте `.local`, файлы игры или архив загрузчика.

In Releases → Draft a new release, select the tag, add release notes and tested versions, and attach only the tested DLL. Mark unverified builds as pre-releases. Review before publishing.
