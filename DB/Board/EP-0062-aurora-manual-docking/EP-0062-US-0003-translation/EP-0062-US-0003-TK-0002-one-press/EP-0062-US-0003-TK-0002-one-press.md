---
epic: EP-0062-aurora-manual-docking
story: EP-0062-US-0003-translation
ticket: EP-0062-US-0003-TK-0002-one-press
title: "Изолировать клавиши и экранные кнопки от карты"
stage: implemented
approval: workflow
layer: client
test_project: tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj
depends_on: [EP-0062-US-0002-TK-0003-ready-view, EP-0062-US-0003-TK-0001-linear-motion]
files_touched: 5
serves: [AC-01, AC-02, AC-03]
created: 2026-12-29T17:28:41Z
revision: 1
---

# Изолировать клавиши и экранные кнопки от карты

## Why

Удержание и дублирование pointer-событий не должны добавлять шаги скорости.

[История](../EP-0062-US-0003-translation.md) · [Эпик](../../Documentation.md)

## Decisions

Владелец утвердил истории одним сообщением, зарегистрированным 2026-12-29T17:21:15Z.

> утверждаю все истории. сделай для них тикеты. в автономном режиме

## Assumptions

Положительные X и Y направлены вправо и вниз. Визир использует отдельное время манёвра.

## Code context

Дополнение до реализации — src/DeepSpaceSaga.Client/UI/SkiaWindow.cs — Опрос не видит короткие нажатия и B при иной раскладке управления. Доставить события визиру напрямую, исключив двойной ввод.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DialogueScreen.cs` | Poll отслеживает ревизию и отправку, ввод на 155–240, выбор первого текста на 265, Render на 311 (`src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DialogueScreen.cs:97`) | Направлять события клавиатуры, мыши, отпускания и сброса в активный визир |
| `src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DockControls.cs` | Предлагаемый новый файл | Обрабатывать физическую клавишу, клики, перетаскивание ползунка и попадание в кнопки |
| `src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DockingView.cs` | Вводится в EP-0062-US-0002-TK-0003-ready-view | Разместить управление внизу справа и ползунок в полосе скорости |
| `tests/DeepSpaceSaga.Client.Tests/Dock32Tests.cs` | Предлагаемый новый файл | Добавить сценарий HoldingDoesNotRepeat и его граничные случаи |

Предшественники — [EP-0062-US-0002-TK-0003-ready-view](../../EP-0062-US-0002-assigned-airlock/EP-0062-US-0002-TK-0003-ready-view/EP-0062-US-0002-TK-0003-ready-view.md), [EP-0062-US-0003-TK-0001-linear-motion](../../EP-0062-US-0003-translation/EP-0062-US-0003-TK-0001-linear-motion/EP-0062-US-0003-TK-0001-linear-motion.md).

## Public API after the change

No API change

## Implementation steps

1. Использовать интерфейс IScreen, исключить repeat и повторный down до up, сбрасывать на потере фокуса и смене попытки. Независимо от раскладки сопоставить A/D, W/S, B/F, стрелки, минус и плюс. В начале пробел запускает, затем останавливает сближение.
2. Принимать один импульс на нажатие кнопки. Ползунок выдаёт set при переходе в другое деление, от −1 до +3 с шагом 0,1. Разделить stop и capture. Подавлять прокрутку карты и клавиши обычного диалога. Сохранять доступ к меню.

## Out of scope

Не переносить эту модель управления на общую карту. Не добавлять заданную скорость, инерцию или повтор при удержании. Изменения ограничены таблицей Code context.

## Invariants

Каждое отдельное нажатие даёт один шаг сразу. Отпускание не гасит набранную скорость. Основание — `D:/DeepSpaceSaga/Prototypes/AuroraDockingLab/flight.js:15-22,108-150`.

## Tests

Проект `tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj`. Новый сценарий `DeepSpaceSaga.Client.Tests.Dock32Tests.HoldingDoesNotRepeat` проверяет вклад тикета в AC-01, AC-02, AC-03. Удерживать 5 с каждую клавишу на двух раскладках, имитировать повтор и отпускание, два клика и перенос фокуса. Для ползунка сверить крайние положения и ноль. Проверить, что карта не получила команду.

Будущая проверка из корня DSS. Ограничить дерево каждого процесса 300000 мс. Использовать отдельный run и сохранить вывод проверки в нём, если нужен файл.

```powershell
$run = 'D:/DeepSpaceSaga/artifacts/validation/EP-0062-US-0003-TK-0002-one-press/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -Force | Out-Null
$env:ArtifactsPath = "$run/build"
dotnet build tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -c Debug
if ($LASTEXITCODE -ne 0) { throw "build" }
dotnet format src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj --no-restore --verify-no-changes --include src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DialogueScreen.cs src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DockControls.cs src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DockingView.cs
if ($LASTEXITCODE -ne 0) { throw "format" }
dotnet format tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --no-restore --verify-no-changes --include tests/DeepSpaceSaga.Client.Tests/Dock32Tests.cs
if ($LASTEXITCODE -ne 0) { throw "format" }
dotnet test tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -c Debug --no-build --filter "FullyQualifiedName=DeepSpaceSaga.Client.Tests.Dock32Tests.HoldingDoesNotRepeat" --results-directory "$run/results"
if ($LASTEXITCODE -ne 0) { throw "test" }
```

## Definition of Done

- [x] AC-01 · Шаги A/D и W/S сразу меняют скорость по одной оси на 0,1 м/с. После отпускания она сохраняется, встречный шаг вычитается.
- [x] AC-02 · Старт с 26 м на 1,8 м/с. B/F, −/+, ползунок, стоп, отход и 0,5 м/с управляют только продольной скоростью.
- [x] AC-03 · Получать ровно один импульс от физического нажатия или клика даже при удержании. Управление картой из визира недоступно.
- [x] Вклад в критерии проверен сценарием `HoldingDoesNotRepeat` по ожидаемому результату выше. Фильтр действительно выбрал тест.
- [x] Выполнены шаги в разрешённых файлах. Проверены diff, контракт и инварианты. Сборка и форматирование успешны либо исходная ошибка отдельно воспроизведена и отражена в отчёте.
- [x] Нет скрытых изменений в других слоях, незаписанных допущений или открытых блокеров. Результаты исполнения отделены от ручной приёмки игры.

## Self-containment check

Граница работы — client, 4 файла с учётом теста. Входные условия задают предшественники, наблюдаемый результат указан в Tests.

Используемая схема из зависимых карточек. Motion. Статические `DockMotion.Start(DockPermit permit)`, `DockMotion.Advance(DockPermit permit, DockPose pose, long toMs)`, `DockMotion.Apply(DockPermit permit, DockPose pose, DockInput input)` возвращают `DockPose`. Предлагаемая неизменяемая запись `DockPose(long AtMs, double Range, double X, double Y, int Vx10, int Vy10, int V10, double Angle, int Spin)` использует метры, десятые м/с, градусы и °/с. Начало журнала совпадает со стартом. Ключи a/d/w/s/q/e/c/b/f/stop/capture/set, только set несёт SpeedTenths.

## Исполнение

Проводить физические нажатия и кнопки визира через единый журнал без автоповтора

Debug build, scoped dotnet format whitespace, проверка diff и границ слоёв выполнены. Тесты на момент коммита NOT RUN до проверки истории по Tests. Окно проверяет оператор.

Проверено в составе истории. [Реестр](../../Tickets.md).
