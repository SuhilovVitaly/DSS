---
epic: EP-0062-aurora-manual-docking
story: EP-0062-US-0004-roll-match
ticket: EP-0062-US-0004-TK-0002-roll-display
title: "Совместить вращающийся шлюз с тремя метками прицела"
stage: implemented
approval: workflow
layer: client
test_project: tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj
depends_on: [EP-0062-US-0004-TK-0001-relative-roll, EP-0062-US-0003-TK-0003-translation-hud]
files_touched: 5
serves: [AC-01, AC-02, AC-03, AC-04]
created: 2026-12-29T17:28:41Z
revision: 1
---

# Совместить вращающийся шлюз с тремя метками прицела

## Why

Игрок должен отличить остановившуюся относительно корабля станцию от правильно совмещённых замков.

[История](../EP-0062-US-0004-roll-match.md) · [Эпик](../../Documentation.md)

## Decisions

Владелец утвердил истории одним сообщением, зарегистрированным 2026-12-29T17:21:15Z.

> утверждаю все истории. сделай для них тикеты. в автономном режиме

## Assumptions

Три одинаковых замка расположены через 120°. Случайные скорости допускают повторы.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DockStation.cs` | Вводится в EP-0062-US-0002-TK-0003-ready-view | Повернуть станцию вокруг оси назначенного шлюза, согласовать области клика |
| `src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DockControls.cs` | Вводится в EP-0062-US-0003-TK-0002-one-press | Добавить Q/E/C и экранные аналоги по одному действию |
| `src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DockInstruments.cs` | Вводится в EP-0062-US-0003-TK-0003-translation-hud | Нарисовать три замка, крен, обе скорости, разницу и признак синхронности |
| `src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DockingView.cs` | Вводится в EP-0062-US-0002-TK-0003-ready-view | Передавать угол и скорости из общего состояния без второго таймера |
| `tests/DeepSpaceSaga.Client.Tests/Dock42Tests.cs` | Предлагаемый новый файл | Добавить сценарий FrozenStationCanRemainMisaligned и его граничные случаи |

Предшественники — [EP-0062-US-0004-TK-0001-relative-roll](../../EP-0062-US-0004-roll-match/EP-0062-US-0004-TK-0001-relative-roll/EP-0062-US-0004-TK-0001-relative-roll.md), [EP-0062-US-0003-TK-0003-translation-hud](../../EP-0062-US-0003-translation/EP-0062-US-0003-TK-0003-translation-hud/EP-0062-US-0003-TK-0003-translation-hud.md).

## Public API after the change

No API change

## Implementation steps

1. Разместить три равноудалённые пары меток. Станция следует полному углу, неподвижный индекс остаётся в системе корабля. Отображать знаки и °/с, отдельные признаки совпадения скоростей и совпадения угла.
2. До старта скрывать динамику. После старта обновлять подписи синхронно с поворотом. При попадании мышью проверять повёрнутые центры доков. Через тот же ввод и журнал обрабатывать клавиши и кнопки.

## Out of scope

Не поворачивать корабль к нужной фазе автоматически по C. Не менять линейные скорости. Изменения ограничены таблицей Code context.

## Invariants

Разница скоростей равна нулю при синхронизации. Ошибка угла вычисляется отдельно. Основание — `D:/DeepSpaceSaga/Prototypes/AuroraDockingLab/flight.js:55-68,119-148`.

## Tests

Проект `tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj`. Новый сценарий `DeepSpaceSaga.Client.Tests.Dock42Tests.FrozenStationCanRemainMisaligned` проверяет вклад тикета в AC-01, AC-02, AC-03, AC-04. Сравнить два кадра после C с ошибкой 12°, замки остаются вне допуска. Повтор C возобновляет поворот. Проверить Q/E в обоих направлениях, удержание и вызов соседнего дока после поворота.

Будущая проверка из корня DSS. Ограничить дерево каждого процесса 300000 мс. Использовать отдельный run и сохранить вывод проверки в нём, если нужен файл.

```powershell
$run = 'D:/DeepSpaceSaga/artifacts/validation/EP-0062-US-0004-TK-0002-roll-display/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -Force | Out-Null
$env:ArtifactsPath = "$run/build"
dotnet build tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -c Debug
if ($LASTEXITCODE -ne 0) { throw "build" }
dotnet format src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj --no-restore --verify-no-changes --include src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DockStation.cs src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DockControls.cs src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DockInstruments.cs src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DockingView.cs
if ($LASTEXITCODE -ne 0) { throw "format" }
dotnet format tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --no-restore --verify-no-changes --include tests/DeepSpaceSaga.Client.Tests/Dock42Tests.cs
if ($LASTEXITCODE -ne 0) { throw "format" }
dotnet test tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -c Debug --no-build --filter "FullyQualifiedName=DeepSpaceSaga.Client.Tests.Dock42Tests.FrozenStationCanRemainMisaligned" --results-directory "$run/results"
if ($LASTEXITCODE -ne 0) { throw "test" }
```

## Definition of Done

- [x] AC-01 · На новой попытке получить случайный угол и одну из шести достижимых скоростей. Вращение начинается только по старту.
- [x] AC-02 · Q/E меняют скорость на 1°/с без повтора и затухания. Ручное совпадение скоростей останавливает относительный поворот.
- [x] AC-03 · C уравнивает скорости с сохранением ошибки. Повторное C останавливает вращение корабля. Проверять ближайший замок с периодом 120°.
- [x] AC-04 · Видеть скорость станции, корабля, разницу и отклонение трёх замков, в том числе при переходе через 0°.
- [x] Вклад в критерии проверен сценарием `FrozenStationCanRemainMisaligned` по ожидаемому результату выше. Фильтр действительно выбрал тест.
- [x] Выполнены шаги в разрешённых файлах. Проверены diff, контракт и инварианты. Сборка и форматирование успешны либо исходная ошибка отдельно воспроизведена и отражена в отчёте.
- [x] Нет скрытых изменений в других слоях, незаписанных допущений или открытых блокеров. Результаты исполнения отделены от ручной приёмки игры.

## Self-containment check

Граница работы — client, 5 файлов (включая тест). Входные условия задают предшественники, наблюдаемый результат указан в Tests.

Используемая схема из зависимых карточек. Motion. Статические `DockMotion.Start(DockPermit permit)`, `DockMotion.Advance(DockPermit permit, DockPose pose, long toMs)`, `DockMotion.Apply(DockPermit permit, DockPose pose, DockInput input)` возвращают `DockPose`. Предлагаемая неизменяемая запись `DockPose(long AtMs, double Range, double X, double Y, int Vx10, int Vy10, int V10, double Angle, int Spin)` использует метры, десятые м/с, градусы и °/с. Начало журнала совпадает со стартом. Ключи a/d/w/s/q/e/c/b/f/stop/capture/set, только set несёт SpeedTenths.

## Исполнение

Повернуть ряд шлюзов, вывести три пары замков и независимые признаки синхронизации

Debug build, scoped dotnet format whitespace, проверка diff и границ слоёв выполнены. Тесты на момент коммита NOT RUN до проверки истории по Tests. Окно проверяет оператор.

Проверено в составе истории. [Реестр](../../Tickets.md).
