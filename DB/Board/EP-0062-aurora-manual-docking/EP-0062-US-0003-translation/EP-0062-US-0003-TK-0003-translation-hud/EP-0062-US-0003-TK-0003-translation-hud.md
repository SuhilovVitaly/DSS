---
epic: EP-0062-aurora-manual-docking
story: EP-0062-US-0003-translation
ticket: EP-0062-US-0003-TK-0003-translation-hud
title: "Показать движение корабля относительно оси шлюза"
stage: implemented
approval: workflow
layer: client
test_project: tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj
depends_on: [EP-0062-US-0003-TK-0002-one-press, EP-0062-US-0002-TK-0002-berth]
files_touched: 6
serves: [AC-01, AC-02, AC-03, AC-04]
created: 2026-12-29T17:28:41Z
revision: 1
---

# Показать движение корабля относительно оси шлюза

## Why

Пилот должен управлять по визиру без сверки с отдельной таблицей.

[История](../EP-0062-US-0003-translation.md) · [Эпик](../../Documentation.md)

## Decisions

Владелец утвердил истории одним сообщением, зарегистрированным 2026-12-29T17:21:15Z.

> утверждаю все истории. сделай для них тикеты. в автономном режиме

## Assumptions

Положительные X и Y направлены вправо и вниз. Визир использует отдельное время манёвра.

## Code context

Дополнение до реализации — src/DeepSpaceSaga.Client/UI/SkiaWindow.cs — Сигнал возврата фокуса и выхода из консоли нужен часам визира.

Дополнение до реализации — src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DialogueScreen.cs — Render вызывается и под меню, возобновление только при активации.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DockingView.cs` | Вводится в EP-0062-US-0002-TK-0003-ready-view | Запускать монотонный отсчёт и хранить последовательность импульсов только для текущей попытки |
| `src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DockStation.cs` | Вводится в EP-0062-US-0002-TK-0003-ready-view | Сместить изображение станции относительно центра прицела |
| `src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DockInstruments.cs` | Предлагаемый новый файл | Нарисовать текущие скорость, дистанцию, X и Y со стрелками |
| `tests/DeepSpaceSaga.Client.Tests/Dock33Tests.cs` | Предлагаемый новый файл | Добавить сценарий AxisReadoutsMatchPilotMotion и его граничные случаи |

Предшественники — [EP-0062-US-0003-TK-0002-one-press](../../EP-0062-US-0003-translation/EP-0062-US-0003-TK-0002-one-press/EP-0062-US-0003-TK-0002-one-press.md), [EP-0062-US-0002-TK-0002-berth](../../EP-0062-US-0002-assigned-airlock/EP-0062-US-0002-TK-0002-berth/EP-0062-US-0002-TK-0002-berth.md).

## Public API after the change

No API change

## Implementation steps

1. На старте создать DockPose и пустой журнал. По времени события применять DockMotion.Apply, каждый кадр прогнозировать от последнего импульса через Advance. Повтор снимка той же попытки не обнуляет часы. При блокировке экрана не учитывать время отсутствия игрока.
2. Передавать −X и −Y смещение проекции станции в осях пилота. Метры выводить над м/с, направление по знаку скорости корабля, при нуле точка. Дальность и текущая скорость рядом с креном. Оставить место для статуса фиксации. Не показывать заданные значения.

## Out of scope

Не переносить эту модель управления на общую карту. Не добавлять заданную скорость, инерцию или повтор при удержании. Изменения ограничены таблицей Code context.

## Invariants

Каждое отдельное нажатие даёт один шаг сразу. Отпускание не гасит набранную скорость. Основание — `D:/DeepSpaceSaga/Prototypes/AuroraDockingLab/flight.js:15-22,108-150`.

## Tests

Проект `tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj`. Новый сценарий `DeepSpaceSaga.Client.Tests.Dock33Tests.AxisReadoutsMatchPilotMotion` проверяет вклад тикета в AC-01, AC-02, AC-03, AC-04. При D и W указатели направлены вправо и вверх, цель смещается в противоположную сторону. Выполнить обратные импульсы до точки. Сверить одинаковый ввод при 30 и 120 кадрах/с и после обновления того же снимка.

Будущая проверка из корня DSS. Ограничить дерево каждого процесса 300000 мс. Использовать отдельный run и сохранить вывод проверки в нём, если нужен файл.

```powershell
$run = 'D:/DeepSpaceSaga/artifacts/validation/EP-0062-US-0003-TK-0003-translation-hud/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -Force | Out-Null
$env:ArtifactsPath = "$run/build"
dotnet build tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -c Debug
if ($LASTEXITCODE -ne 0) { throw "build" }
dotnet format src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj --no-restore --verify-no-changes --include src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DockingView.cs src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DockStation.cs src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DockInstruments.cs
if ($LASTEXITCODE -ne 0) { throw "format" }
dotnet format tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --no-restore --verify-no-changes --include tests/DeepSpaceSaga.Client.Tests/Dock33Tests.cs
if ($LASTEXITCODE -ne 0) { throw "format" }
dotnet test tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -c Debug --no-build --filter "FullyQualifiedName=DeepSpaceSaga.Client.Tests.Dock33Tests.AxisReadoutsMatchPilotMotion" --results-directory "$run/results"
if ($LASTEXITCODE -ne 0) { throw "test" }
```

## Definition of Done

- [x] AC-01 · Шаги A/D и W/S сразу меняют скорость по одной оси на 0,1 м/с. После отпускания она сохраняется, встречный шаг вычитается.
- [x] AC-02 · Старт с 26 м на 1,8 м/с. B/F, −/+, ползунок, стоп, отход и 0,5 м/с управляют только продольной скоростью.
- [x] AC-03 · Получать ровно один импульс от физического нажатия или клика даже при удержании. Управление картой из визира недоступно.
- [x] AC-04 · Видеть у X и Y расстояние и скорость со стрелками направления корабля. При нуле показана точка.
- [x] Вклад в критерии проверен сценарием `AxisReadoutsMatchPilotMotion` по ожидаемому результату выше. Фильтр действительно выбрал тест.
- [x] Выполнены шаги в разрешённых файлах. Проверены diff, контракт и инварианты. Сборка и форматирование успешны либо исходная ошибка отдельно воспроизведена и отражена в отчёте.
- [x] Нет скрытых изменений в других слоях, незаписанных допущений или открытых блокеров. Результаты исполнения отделены от ручной приёмки игры.

## Self-containment check

Граница работы — client, 4 файла с учётом теста. Входные условия задают предшественники, наблюдаемый результат указан в Tests.

Используемая схема из зависимых карточек. Motion. Статические `DockMotion.Start(DockPermit permit)`, `DockMotion.Advance(DockPermit permit, DockPose pose, long toMs)`, `DockMotion.Apply(DockPermit permit, DockPose pose, DockInput input)` возвращают `DockPose`. Предлагаемая неизменяемая запись `DockPose(long AtMs, double Range, double X, double Y, int Vx10, int Vy10, int V10, double Angle, int Spin)` использует метры, десятые м/с, градусы и °/с. Начало журнала совпадает со стартом. Ключи a/d/w/s/q/e/c/b/f/stop/capture/set, только set несёт SpeedTenths.

## Исполнение

Отображать снос и прогноз позиции в осях пилота на активном времени

Debug build, scoped dotnet format whitespace, проверка diff и границ слоёв выполнены. Тесты на момент коммита NOT RUN до проверки истории по Tests. Окно проверяет оператор.

Проверено в составе истории. [Реестр](../../Tickets.md).
