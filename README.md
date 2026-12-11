# Todo.Core

Учебная библиотека для управления списком задач (`TodoItem`, `TodoList`) на .NET 8.0 с поддержкой JSON-персистенции и автоматической публикацией NuGet-пакета в GitHub Packages через GitHub Actions.

## Возможности

- Добавление, удаление (по `Guid`) и поиск задач по подстроке без учёта регистра.
- Управление состоянием задачи (`MarkDone`, `MarkUndone`, `Rename` с валидацией аргументов).
- Сохранение и загрузка списка задач в/из JSON-файла (`Save` / `Load`).
- Набор unit-тестов на `xUnit`.

## Подключение пакета из GitHub Packages

### 1. Создание Personal Access Token (PAT)

Для скачивания пакетов из GitHub Packages (особенно из приватного репозитория) потребуется PAT:

1. Откройте на GitHub: **Settings → Developer settings → Personal access tokens → Tokens (classic)**.
2. Нажмите **Generate new token (classic)**.
3. Выберите срок действия и отметьте scope `read:packages` (для чтения/установки пакета).
4. Скопируйте сгенерированный токен — он используется в качестве пароля (`password`).

### 2. Добавление источника NuGet

#### Вариант A: Через .NET CLI

Выполните команду (замените `<PAT>` на созданный токен):

```bash
dotnet nuget add source "https://nuget.pkg.github.com/steffanxx/index.json" \
  --name github \
  --username steffanxx \
  --password <PAT> \
  --store-password-in-clear-text
```

#### Вариант B: Через Visual Studio 2022

1. Откройте **Tools → Options → NuGet Package Manager → Package Sources**.
2. Нажмите **+** и добавьте источник:
   - **Name**: `GitHubPackages`
   - **Source**: `https://nuget.pkg.github.com/steffanxx/index.json`
3. При первой установке пакета NuGet запросит учётные данные:
   - **Username**: `steffanxx`
   - **Password**: ваш PAT (Personal Access Token)

> Для публичных пакетов в Visual Studio аутентификация может не требоваться, однако GitHub Packages для NuGet часто требует авторизацию даже для публичных пакетов при работе через `dotnet` CLI.

### 3. Установка пакета в проект

Через .NET CLI:

```bash
dotnet add package Todo.Core --version 0.1.0 --source github
```

Или через **NuGet Package Manager → Browse** в Visual Studio: выберите источник `GitHubPackages`, найдите `Todo.Core` и нажмите **Install**.

## Пример использования

```csharp
using Todo.Core;

var list = new TodoList();
var task = list.Add("Подготовить отчёт");
task.MarkDone();

list.Save("tasks.json");

var restoredList = new TodoList();
restoredList.Load("tasks.json");
```
