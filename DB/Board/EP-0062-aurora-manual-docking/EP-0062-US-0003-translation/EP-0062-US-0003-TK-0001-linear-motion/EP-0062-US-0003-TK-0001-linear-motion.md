---
epic: EP-0062-aurora-manual-docking
story: EP-0062-US-0003-translation
ticket: EP-0062-US-0003-TK-0001-linear-motion
title: "Рассчитать мгновенные импульсы и свободное движение"
stage: implemented
approval: workflow
layer: motion
test_project: tests/DeepSpaceSaga.Motion.Tests/DeepSpaceSaga.Motion.Tests.csproj
depends_on: [EP-0062-US-0002-TK-0001-permit-contract, EP-0062-US-0002-TK-0002-berth, EP-0062-US-0002-TK-0003-ready-view]
files_touched: 2
serves: [AC-01, AC-02]
created: 2026-12-29T17:28:41Z
revision: 1
---

# Рассчитать мгновенные импульсы и свободное движение

## Why

Команды задают изменение скорости. Отклик не зависит от массы или частоты кадров.

[История](../EP-0062-US-0003-translation.md) · [Эпик](../../Documentation.md)

## Decisions

Владелец утвердил истории одним сообщением, зарегистрированным 2026-12-29T17:21:15Z.

> утверждаю все истории. сделай для них тикеты. в автономном режиме

## Assumptions

Положительные X и Y направлены вправо и вниз. Визир использует отдельное время манёвра.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Motion/DockMotion.cs` | Предлагаемый новый файл | Реализовать чистую линейную кинематику и состояния полёта |
| `tests/DeepSpaceSaga.Motion.Tests/Dock31Tests.cs` | Предлагаемый новый файл | Добавить сценарий OppositePulseReducesDrift и его граничные случаи |

Предшественники — [EP-0062-US-0002-TK-0001-permit-contract](../../EP-0062-US-0002-assigned-airlock/EP-0062-US-0002-TK-0001-permit-contract/EP-0062-US-0002-TK-0001-permit-contract.md), [EP-0062-US-0002-TK-0002-berth](../../EP-0062-US-0002-assigned-airlock/EP-0062-US-0002-TK-0002-berth/EP-0062-US-0002-TK-0002-berth.md), [EP-0062-US-0002-TK-0003-ready-view](../../EP-0062-US-0002-assigned-airlock/EP-0062-US-0002-TK-0003-ready-view/EP-0062-US-0002-TK-0003-ready-view.md).

## Public API after the change

Motion. Статические `DockMotion.Start(DockPermit permit)`, `DockMotion.Advance(DockPermit permit, DockPose pose, long toMs)`, `DockMotion.Apply(DockPermit permit, DockPose pose, DockInput input)` возвращают `DockPose`. Предлагаемая неизменяемая запись `DockPose(long AtMs, double Range, double X, double Y, int Vx10, int Vy10, int V10, double Angle, int Spin)` использует метры, десятые м/с, градусы и °/с. Начало журнала совпадает со стартом. Ключи a/d/w/s/q/e/c/b/f/stop/capture/set, только set несёт SpeedTenths.

## Implementation steps

1. Инициализировать дальность 26, X = −2,4 × знак, Y = 1,6 × знак, V10 = 18, поперечные скорости и Spin равны нулю. Координаты изменяются по текущей скорости за разность времён, положительные X и Y направлены вправо и вниз. Положительное сближение уменьшает дальность.
2. Перед вводом довести состояние до его времени. Применять один шаг ±1 в десятых, пределы X/Y ±25, сближение от −10 до 30. B уменьшает, F увеличивает, stop обнуляет только V10, capture ставит 5, set принимает целые деления. Не допускать продвижения назад во времени, учитывать равные временные метки.
3. До добавления поворота сохранять начальный угол, недоступные команды не игнорировать молча.

## Out of scope

Не переносить эту модель управления на общую карту. Не добавлять заданную скорость, инерцию или повтор при удержании. Изменения ограничены таблицей Code context.

## Invariants

Каждое отдельное нажатие даёт один шаг сразу. Отпускание не гасит набранную скорость. Основание — `D:/DeepSpaceSaga/Prototypes/AuroraDockingLab/flight.js:15-22,108-150`.

## Tests

Проект `tests/DeepSpaceSaga.Motion.Tests/DeepSpaceSaga.Motion.Tests.csproj`. Новый сценарий `DeepSpaceSaga.Motion.Tests.Dock31Tests.OppositePulseReducesDrift` проверяет вклад тикета в AC-01, AC-02. DDD затем A даёт +0,2 м/с. Через две секунды сдвиг +0,4 м. Проверить W/S, 0,5 → B → 0,4 → F → 0,5, переход через ноль, обратный ход, ограничения по осям и равенство целого и дроблёного интервала.

Будущая проверка из корня DSS. Ограничить дерево каждого процесса 300000 мс. Использовать отдельный run и сохранить вывод проверки в нём, если нужен файл.

```powershell
$run = 'D:/DeepSpaceSaga/artifacts/validation/EP-0062-US-0003-TK-0001-linear-motion/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -Force | Out-Null
$env:ArtifactsPath = "$run/build"
dotnet build tests/DeepSpaceSaga.Motion.Tests/DeepSpaceSaga.Motion.Tests.csproj -c Debug
if ($LASTEXITCODE -ne 0) { throw "build" }
dotnet format src/DeepSpaceSaga.Motion/DeepSpaceSaga.Motion.csproj --no-restore --verify-no-changes --include src/DeepSpaceSaga.Motion/DockMotion.cs
if ($LASTEXITCODE -ne 0) { throw "format" }
dotnet format tests/DeepSpaceSaga.Motion.Tests/DeepSpaceSaga.Motion.Tests.csproj --no-restore --verify-no-changes --include tests/DeepSpaceSaga.Motion.Tests/Dock31Tests.cs
if ($LASTEXITCODE -ne 0) { throw "format" }
dotnet test tests/DeepSpaceSaga.Motion.Tests/DeepSpaceSaga.Motion.Tests.csproj -c Debug --no-build --filter "FullyQualifiedName=DeepSpaceSaga.Motion.Tests.Dock31Tests.OppositePulseReducesDrift" --results-directory "$run/results"
if ($LASTEXITCODE -ne 0) { throw "test" }
```

## Definition of Done

- [x] AC-01 · Шаги A/D и W/S сразу меняют скорость по одной оси на 0,1 м/с. После отпускания она сохраняется, встречный шаг вычитается.
- [x] AC-02 · Старт с 26 м на 1,8 м/с. B/F, −/+, ползунок, стоп, отход и 0,5 м/с управляют только продольной скоростью.
- [x] Вклад в критерии проверен сценарием `OppositePulseReducesDrift` по ожидаемому результату выше. Фильтр действительно выбрал тест.
- [x] Выполнены шаги в разрешённых файлах. Проверены diff, контракт и инварианты. Сборка и форматирование успешны либо исходная ошибка отдельно воспроизведена и отражена в отчёте.
- [x] Нет скрытых изменений в других слоях, незаписанных допущений или открытых блокеров. Результаты исполнения отделены от ручной приёмки игры.

## Self-containment check

Граница работы — motion, 2 файла с учётом теста. Входные условия задают предшественники, наблюдаемый результат указан в Tests.

## Исполнение

Интегрировать поступательные импульсы по времени события с точностью 0,1 мм

Debug build, scoped dotnet format whitespace, проверка diff и границ слоёв выполнены. Тесты на момент коммита NOT RUN до проверки истории по Tests. Окно проверяет оператор.

Проверено в составе истории. [Реестр](../../Tickets.md).
