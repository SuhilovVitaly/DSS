---
epic: EP-0058-alpha-first-run
story: EP-0058-US-0004-ending
ticket: EP-0058-US-0004-TK-0002-closure
title: "Показать подтверждённый итог и сохранить доступ к журналу"
stage: implemented
approval_kind: workflow
layer: client
depends_on: ["EP-0058-US-0004-TK-0001-ending"]
files_touched: 4
serves: ["AC-02"]
created: 2026-12-24T06:54:11Z
revision: 2
---

# Показать подтверждённый итог и сохранить доступ к журналу

[История](../EP-0058-US-0004-ending.md) · [Эпик](../../Documentation.md) · [Проверки](../../../AlphaChecks.md)

## Why

После скана я понимаю, что нашёл поле обломков и достиг конца альфы. Могу перечитать итог после загрузки и отличаю будущую задачу от доступного действия.

**AC-02**. Успешная запись скана открывает итог один раз за переход. Загрузка завершённой главы оставляет итог доступным без нового скана или всплытия награды.

## Decisions

D-01. «Ты работаешь сам». [Полный запрос](../../Documentation.md). Отдельного продуктового решения по этому тикету нет.

## Assumptions

A4. Сохранить управление после финала. Уточнить границу в журнале и на карте. Дополнительное исследование поля отложено.

Зависимости — [EP-0058-US-0004-TK-0001](../EP-0058-US-0004-TK-0001-ending/EP-0058-US-0004-TK-0001-ending.md).

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/Screens/Station/AuroraShopScreen.cs` | При ChapterComplete выводятся заголовок и следующая строка. `src/DeepSpaceSaga.Client/UI/Screens/Station/AuroraShopScreen.cs:40` | Переключить цель журнала на итог |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.cs` | Быстрая клавиша боя зависит от профиля. `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.cs:750` | Показать краткий итог и путь к Ctrl+J |
| `src/DeepSpaceSaga.Client/UI/SkiaWindow.cs` | Для главы журнал открывается через экран AuroraShopScreen. `src/DeepSpaceSaga.Client/UI/SkiaWindow.cs:2136` | Проверить открытие журнала после Continue |
| `tests/DeepSpaceSaga.Client.Tests/Alpha/Alpha5842.cs` | Новый файл проверок | Проверить AC-02 методами ниже |

## Public API after the change

No API change

## Implementation steps

1. Привязать финал альфы к ChapterComplete опубликованной ревизии. При ожидающей или неудачной записи оставить приоритет повтору, без сообщения об успехе.
2. На карте вывести ненавязчивую отметку и Ctrl+J. В журнале оставить свободные заказы, убрать активную цель поиска деталей. При загрузке использовать первый снимок как исходное состояние.

## Out of scope

Без новой главы, нового вознаграждения, принудительного выхода, дополнительной записи мира или запрета свободного полёта.

## Invariants

Показывать только подтверждённое состояние. Не блокировать рендер запросом мира. `DB/Documentation/01-Requirements/EngineRequirements.md:20`.

Ни подсказка, ни просмотр прогноза не подтверждают действие. Скан однократный, бой у базы добровольный. См. `DB/Documentation/01-Requirements/EngineRequirements.md:7`.

## Tests

Будущие проверки для AC-02. Проект `tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj`. Каждый метод ниже запускать отдельно. Наблюдаемый результат указан в Why.

- `DeepSpaceSaga.Client.Tests.Alpha5842.FailedWriteNotFinal`
- `DeepSpaceSaga.Client.Tests.Alpha5842.ScanShowsFinalOnce`
- `DeepSpaceSaga.Client.Tests.Alpha5842.LoadedFinalIsReadable`

Из корня DSS, после загрузки функции из [регламента проверки](../../../AlphaChecks.md). Функция задаёт абсолютный --results-directory и ограничивает дерево процесса 300000 мс.

```powershell
Invoke-DssAlphaChecks -Case 5842 -Project 'tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj' -Methods @('DeepSpaceSaga.Client.Tests.Alpha5842.FailedWriteNotFinal', 'DeepSpaceSaga.Client.Tests.Alpha5842.ScanShowsFinalOnce', 'DeepSpaceSaga.Client.Tests.Alpha5842.LoadedFinalIsReadable') -Files @('src/DeepSpaceSaga.Client/UI/Screens/Station/AuroraShopScreen.cs', 'src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.cs', 'src/DeepSpaceSaga.Client/UI/SkiaWindow.cs', 'tests/DeepSpaceSaga.Client.Tests/Alpha/Alpha5842.cs')
```

## Definition of Done

- Результат AC-02 воспроизведён, включая отрицательный случай. Проверены все перечисленные методы, приложены команды и результаты сборки и форматирования.
- Изменены только указанные файлы. Отдельно перечислены существующие падения, новые блокируют приёмку. Изменение интерфейса соответствует разделу Public API.
- Нет скрытых предположений и незакрытых зависимостей. Отметки о нативной и продуктовой проверке допустимы только при прямом наблюдении.

## Self-containment check

Граница — client, файлов с проверками — 4. Исходные условия и ожидаемый результат заданы выше. На уровне истории проверить следующий сценарий. Показать один итог до и после Continue. Спросить игрока, можно ли сейчас собрать сканер сигнатур. Верный ответ — пока нет.

## Исполнение

В альфе итог остаётся в журнале и на кнопке Ctrl+J. Только успешная команда с опубликованной ревизией даёт подтверждение записи в текущем окне. При повторном открытии и загрузке доступен текст без нового события. Сборка Release и scoped format пройдены. Журналы в каталоге 42 [реестра](../../Tickets.md). До публикации истории тесты NOT RUN. Запланированы методы Alpha5842 из раздела Tests и соседние сценарии.
