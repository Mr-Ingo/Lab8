# Лабораторная работа № 8. Тестирование в CI/CD

Проект из ЛР № 2, вариант 2. Сохранены имена проектов Lab1 и Lab1.Tests.
В библиотеке реализованы BasicMath и Function.Calculate. В MSTest предусмотрены 9 модульных и 11 интеграционных проверок.

## Локальный запуск

Откройте Lab8.sln в Visual Studio с поддержкой .NET 8 и выберите «Тест → Запустить все тесты». Для запуска из папки решения с установленным .NET 8 SDK выполните команды

```powershell
dotnet restore Lab8.sln
dotnet build Lab8.sln -c Release --no-restore
dotnet test Lab8.sln -c Release --no-build --logger "trx;LogFileName=tests.trx" --results-directory TestResults
```

## GitHub Actions

Файл .github/workflows/ci.yml запускает сборку и тестирование при push, pull request и вручную через Actions → Lab 8 CI → Run workflow. После запуска откройте build-and-test для просмотра журнала. Архив mstest-results на странице запуска содержит tests.trx. Его можно открыть в Visual Studio.
