---
epic: EP-0062-aurora-manual-docking
story: EP-0062-US-0004-roll-match
ticket: EP-0062-US-0004-TK-0001-relative-roll
title: "Рассчитать относительный крен и положение замков"
stage: implemented
approval: workflow
layer: motion
test_project: tests/DeepSpaceSaga.Motion.Tests/DeepSpaceSaga.Motion.Tests.csproj
depends_on: [EP-0062-US-0003-TK-0001-linear-motion, EP-0062-US-0002-TK-0002-berth, EP-0062-US-0003-TK-0003-translation-hud]
files_touched: 2
serves: [AC-01, AC-02, AC-03]
created: 2026-12-29T17:28:41Z
revision: 1
---

# Рассчитать относительный крен и положение замков

## Why

Одинаковое вращение останавливает изменение угла без автоматического совмещения замков.

[История](../EP-0062-US-0004-roll-match.md) · [Эпик](../../Documentation.md)

## Decisions

Владелец утвердил истории одним сообщением, зарегистрированным 2026-12-29T17:21:15Z.

> утверждаю все истории. сделай для них тикеты. в автономном режиме

## Assumptions

Три одинаковых замка расположены через 120°. Случайные скорости допускают повторы.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Motion/DockMotion.cs` | Вводится в EP-0062-US-0003-TK-0001-linear-motion | Добавить угловую составляющую Advance и Apply, вычисление ошибки и разницы скоростей |
| `tests/DeepSpaceSaga.Motion.Tests/Dock41Tests.cs` | Предлагаемый новый файл | Добавить сценарий MatchRatePreservesOffset и его граничные случаи |

Предшественники — [EP-0062-US-0003-TK-0001-linear-motion](../../EP-0062-US-0003-translation/EP-0062-US-0003-TK-0001-linear-motion/EP-0062-US-0003-TK-0001-linear-motion.md), [EP-0062-US-0002-TK-0002-berth](../../EP-0062-US-0002-assigned-airlock/EP-0062-US-0002-TK-0002-berth/EP-0062-US-0002-TK-0002-berth.md), [EP-0062-US-0003-TK-0003-translation-hud](../../EP-0062-US-0003-translation/EP-0062-US-0003-TK-0003-translation-hud/EP-0062-US-0003-TK-0003-translation-hud.md).

## Public API after the change

`DockMotion.RollError(double angle): double` и `DockMotion.RelativeSpin(DockPermit permit, DockPose pose): int`. Остальные сигнатуры без изменений.

## Implementation steps

1. Угол начать из AngleMilliDeg / 1000. Приращение станции за интервал — (StationDegPerSec − Spin) × секунды. Нормализовать полный угол в [0,360), ошибку ближайшего замка от отрицательного угла в [−60,60) с периодом 120° и положительным остатком.
2. Q уменьшает, E увеличивает Spin на 1 в пределах ±24°/с. C задаёт скорость станции, при уже равных скоростях задаёт 0. Позицию и скорости перемещения оставить прежними. Синхронность определяется точным равенством целых скоростей.

## Out of scope

Не поворачивать корабль к нужной фазе автоматически по C. Не менять линейные скорости. Изменения ограничены таблицей Code context.

## Invariants

Разница скоростей равна нулю при синхронизации. Ошибка угла вычисляется отдельно. Основание — `D:/DeepSpaceSaga/Prototypes/AuroraDockingLab/flight.js:55-68,119-148`.

## Tests

Проект `tests/DeepSpaceSaga.Motion.Tests/DeepSpaceSaga.Motion.Tests.csproj`. Новый сценарий `DeepSpaceSaga.Motion.Tests.Dock41Tests.MatchRatePreservesOffset` проверяет вклад тикета в AC-01, AC-02, AC-03. Для всех ±1, ±2, ±3°/с проверить ручное совпадение и C. При ошибке 12° одинаковые скорости сохраняют ошибку. Проверить ±6°, 0°, 120°, 240°, 359→0 и границу ближайшего замка.

Будущая проверка из корня DSS. Ограничить дерево каждого процесса 300000 мс. Использовать отдельный run и сохранить вывод проверки в нём, если нужен файл.

```powershell
$run = 'D:/DeepSpaceSaga/artifacts/validation/EP-0062-US-0004-TK-0001-relative-roll/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -Force | Out-Null
$env:ArtifactsPath = "$run/build"
dotnet build tests/DeepSpaceSaga.Motion.Tests/DeepSpaceSaga.Motion.Tests.csproj -c Debug
if ($LASTEXITCODE -ne 0) { throw "build" }
dotnet format src/DeepSpaceSaga.Motion/DeepSpaceSaga.Motion.csproj --no-restore --verify-no-changes --include src/DeepSpaceSaga.Motion/DockMotion.cs
if ($LASTEXITCODE -ne 0) { throw "format" }
dotnet format tests/DeepSpaceSaga.Motion.Tests/DeepSpaceSaga.Motion.Tests.csproj --no-restore --verify-no-changes --include tests/DeepSpaceSaga.Motion.Tests/Dock41Tests.cs
if ($LASTEXITCODE -ne 0) { throw "format" }
dotnet test tests/DeepSpaceSaga.Motion.Tests/DeepSpaceSaga.Motion.Tests.csproj -c Debug --no-build --filter "FullyQualifiedName=DeepSpaceSaga.Motion.Tests.Dock41Tests.MatchRatePreservesOffset" --results-directory "$run/results"
if ($LASTEXITCODE -ne 0) { throw "test" }
```

## Definition of Done

- [x] AC-01 · На новой попытке получить случайный угол и одну из шести достижимых скоростей. Вращение начинается только по старту.
- [x] AC-02 · Q/E меняют скорость на 1°/с без повтора и затухания. Ручное совпадение скоростей останавливает относительный поворот.
- [x] AC-03 · C уравнивает скорости с сохранением ошибки. Повторное C останавливает вращение корабля. Проверять ближайший замок с периодом 120°.
- [x] Вклад в критерии проверен сценарием `MatchRatePreservesOffset` по ожидаемому результату выше. Фильтр действительно выбрал тест.
- [x] Выполнены шаги в разрешённых файлах. Проверены diff, контракт и инварианты. Сборка и форматирование успешны либо исходная ошибка отдельно воспроизведена и отражена в отчёте.
- [x] Нет скрытых изменений в других слоях, незаписанных допущений или открытых блокеров. Результаты исполнения отделены от ручной приёмки игры.

## Self-containment check

Граница работы — motion, 2 файла с учётом теста. Входные условия задают предшественники, наблюдаемый результат указан в Tests.

Используемая схема из зависимых карточек. Motion. Статические `DockMotion.Start(DockPermit permit)`, `DockMotion.Advance(DockPermit permit, DockPose pose, long toMs)`, `DockMotion.Apply(DockPermit permit, DockPose pose, DockInput input)` возвращают `DockPose`. Предлагаемая неизменяемая запись `DockPose(long AtMs, double Range, double X, double Y, int Vx10, int Vy10, int V10, double Angle, int Spin)` использует метры, десятые м/с, градусы и °/с. Начало журнала совпадает со стартом. Ключи a/d/w/s/q/e/c/b/f/stop/capture/set, только set несёт SpeedTenths.

## Исполнение

Считать вращение относительно корабля и ошибку ближайшего замка с периодом 120 градусов

Debug build, scoped dotnet format whitespace, проверка diff и границ слоёв выполнены. Тесты на момент коммита NOT RUN до проверки истории по Tests. Окно проверяет оператор.

Проверено в составе истории. [Реестр](../../Tickets.md).
