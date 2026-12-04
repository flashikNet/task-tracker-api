# Task Tracker API

## Назначение

Небольшой HTTP API для управления задачами. Можно создавать, получать, обновлять и удалять задачи. Данные хранятся в памяти процесса и сбрасываются после перезапуска сервера.

## Как запустить

Нужен .NET 8 SDK. Из папки `students/ГригорьевЕС/p1` выполните:

```bash
dotnet run --project src/TaskTracker.Api.csproj
```

API слушает адрес, показанный `dotnet run` (обычно `http://localhost:5000` или `http://localhost:5xxx`). Для примеров ниже подставьте его вместо `$URL`.

## Пример ввода и вывода

Создать задачу:

```bash
curl -X POST "$URL/tasks" -H "Content-Type: application/json" -d '{"title":"Подготовить отчет","description":"До пятницы"}'
```

Ответ `201 Created`:

```json
{"id":1,"title":"Подготовить отчет","description":"До пятницы","isCompleted":false}
```

Получить список: `curl "$URL/tasks"`. Получить одну задачу: `curl "$URL/tasks/1"`.

При ошибочном вводе, например `curl -X POST "$URL/tasks" -H "Content-Type: application/json" -d '{"title":" "}'`, API вернет `400 Bad Request` с сообщением `Title is required.` Несуществующий идентификатор вернет `404 Not Found`.

Обновить задачу можно через `PUT /tasks/{id}` с JSON `{"title":"Новое название","description":"Описание","isCompleted":true}`. Удалить — `DELETE /tasks/{id}`.

## Как запустить тесты

```bash
dotnet run --project tests/TaskTracker.Tests.csproj
```

Команда завершится сообщением об успехе или ненулевым кодом при провале. Тесты проверяют CRUD, неизвестный ID и валидацию пустого названия; сеть не требуется.
