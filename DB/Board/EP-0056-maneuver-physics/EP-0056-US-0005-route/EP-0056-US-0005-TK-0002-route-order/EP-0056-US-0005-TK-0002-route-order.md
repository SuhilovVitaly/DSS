---
epic: EP-0056-maneuver-physics
story: EP-0056-US-0005-route
ticket: EP-0056-US-0005-TK-0002-route-order
title: "Провести одиночный и составной маршрут одним расчётом"
stage: approved
layer: engine
test_project: DeepSpaceSaga.Engine.Tests
depends_on: [EP-0056-US-0005-TK-0001-legs]
files_touched: 5
serves: [AC-1, AC-2, AC-3, AC-4]
created: 2026-12-16T07:35:30Z
approval: workflow
revision: 2
updated: 2026-12-17T08:47:24Z
---

# Провести одиночный и составной маршрут одним расчётом

## Why

[US-0005](../EP-0056-US-0005-route.md) · [EP-0056](../../Documentation.md) · Входные тикеты — [EP-0056/US-0005/TK-0001](../EP-0056-US-0005-TK-0001-legs/EP-0056-US-0005-TK-0001-legs.md).

Как штурман, я прокладываю путь через одну или несколько точек. Предварительный просмотр показывает, где потребуется сбросить скорость и можно ли пройти соседние повороты без остановки.

Сохранить фазу и остаток шага при передаче движения конечному режиму.

## Decisions

2026-12-16T07:35:30Z · «Создай все без моего утверждения и дай мне результат как саммари сторис с пояснением того что в них». Поручение относится к подготовке полного плана. Индивидуального согласования содержания не было.

2026-12-17T08:47:24Z · D-5. «Давай переделаем эпик 55 по твоим рекомендациям. Обнови все сторисы и тикеты и проверь, что нужно изменить в эпике 56 с учетом новых команд.»

## Assumptions

Один маршрут на 1–16 точек. При одиночном фиксированном пролёте сохранить скорость. В многошаговом плане пролёт промежуточной точки требует продолжения движения без остановки, скорость разрешено выбрать заранее.

## Code context

Пути от корня DSS при `3d8df5d06`. Ссылки на задачи обозначают ожидаемую базу после зависимостей. Границы слоя — engine.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.Waypoints.cs` | Запланировано в [EP-0055-US-0015-TK-0002-execute-waypoints](../../../EP-0055-navigation-commands/EP-0055-US-0015-waypoints/EP-0055-US-0015-TK-0002-execute-waypoints/EP-0055-US-0015-TK-0002-execute-waypoints.md) | Активировать только выполнимый маршрут целиком |
| `src/DeepSpaceSaga.Engine/SimulationEngine.GoTo.cs` | Запланировано в [EP-0055-US-0005-TK-0002-execute-goto](../../../EP-0055-navigation-commands/EP-0055-US-0005-goto/EP-0055-US-0005-TK-0002-execute-goto/EP-0055-US-0005-TK-0002-execute-goto.md) | Использовать тот же финиш при одной точке |
| `src/DeepSpaceSaga.Engine/SimulationEngine.FlightOrders.cs` | Запланировано в [EP-0055-US-0001-TK-0003-orders](../../../EP-0055-navigation-commands/EP-0055-US-0001-orders/EP-0055-US-0001-TK-0003-orders/EP-0055-US-0001-TK-0003-orders.md) | Направить старый engine.orbit и новый Route через единый план |
| `src/DeepSpaceSaga.Engine/SimulationEngine.FlightSave.cs` | Запланировано в [EP-0055-US-0001-TK-0004-persist](../../../EP-0055-navigation-commands/EP-0055-US-0001-orders/EP-0055-US-0001-TK-0004-persist/EP-0055-US-0001-TK-0004-persist.md) | Сохранять индекс, тип финиша, ограничения и состояние участка |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0056Us0005Tk0002Tests.cs` | Новый файл проверок | Проверки ниже для слоя engine |

## Public API after the change

No API change. Сохранить публичные сигнатуры и формат входных команд.

## Implementation steps

1. `SimulationEngine.Waypoints.cs` — Активировать только выполнимый маршрут целиком. Обновлять индекс на пересечении, включая несколько точек за тик. При Resume пересчитать остаток от реальной позы.
2. `SimulationEngine.GoTo.cs` — Использовать тот же финиш при одной точке. Согласовать выход из покоя и отказ одиночного пролёта на нулевой скорости.
3. `SimulationEngine.FlightOrders.cs` — Направить старый engine.orbit и новый Route через единый план. Исключить повторное списание и повторное завершение.
4. `SimulationEngine.FlightSave.cs` — Сохранять индекс, тип финиша, ограничения и состояние участка. Не повторять пройденную точку после загрузки.
5. В `Ep0056Us0005Tk0002Tests.cs` добавить указанные ниже методы [Fact] без параметров. Для каждого отдельный начальный снимок и проверка наблюдаемого результата этого слоя.
6. В пределах перечисленных файлов выполнить проверку D-5. Сохранить фазу и остаток шага при передаче движения конечному режиму. В Ep0056Us0005Tk0002Tests.cs добавить отдельный [Fact] TerminalArcEngine.

## Out of scope

Не изменять другие слои, управление в тактическом бою, экономику и состав команд EP-0055. Не добавлять моделирование здоровья пилота.

## Invariants

Время в секундах движения, координаты карты × 100 дают метры, км/с × 1000 дают м/с. Общий предел a = min(ускорение двигателя, 9,81 × G × K). Сумма квадратов продольной и боковой компонент ≤ a². Для v > 0 кривизна по модулю ≤ min(1/Rmin, ωmax/v), боковая компонента равна v² × кривизна. При v = 0 сохранять курс. Для переходов ограничить изменение каждой компоненты в осях движения величиной a за время нарастания с одновременной проверкой суммарного предела.

Engine отвечает за принятый приказ, дедупликацию, наблюдаемость и фактический расход. Запрос не подтверждает выполнение. Не менять тактическое движение и торговые правила. Основания — `DB/Documentation/00-Process/CLAUDE.md:12–25`, `DB/Documentation/01-Requirements/EngineRequirements.md:29–65` и [правила EP-0056](../../Documentation.md#общие-проверки).

## Tests

В `DeepSpaceSaga.Engine.Tests.Ep0056Us0005Tk0002Tests` проверить вклад своего слоя в критерии истории. Для соседних слоёв брать детерминированные входные и ожидаемые данные по контракту. Проверки не заменяют итоговую демонстрацию истории.

- **AC-1.** `OnePointSameArrival` — Проверить одну точку перед кораблём, сбоку и позади него. При остановке попасть в допуск 100 м с нулевой скоростью. При одиночном пролёте с фиксированной скоростью пересечь допуск без торможения, даже если нужен дополнительный заход.
- **AC-2.** `LongStepVisitsInOrder` — На маршруте из 16 точек с двумя близкими поворотами не разгоняться между ними сверх допустимого для второй дуги. Проход промежуточной точки не требует остановки. При возврате А → Б → А учитывать только текущую точку и порядок пересечений.
- **AC-3.** `RejectAtomicAtRest` — В режиме остановки из покоя выполнить разгон. Для пролёта с нулевой скоростью сообщить о необходимости разгона. При невозможности пройти все точки указать первый проблемный участок без пропуска цели.

- **AC-4.** `TerminalArcEngine` — Сохранить фазу и остаток шага при передаче движения конечному режиму.

**Общий сценарий.** Проверить передачу управления каждому из пяти финишей на заданных граничных условиях. Сквозную физику сближения проверить в US-0013 и общей матрице US-0012. Рассчитывать последний изгиб с учётом требуемых дальности и относительной скорости. Для следования, сближения и стыковки нет лишней остановки в центре.

Будущая проверка из корня DSS. Предел дерева процесса 300000 мс.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0056-us0005-tk0002/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:ArtifactsPath = "$run/build"
$env:UseArtifactsOutput = "true"
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj -c Release --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
dotnet format src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Engine/SimulationEngine.Waypoints.cs src/DeepSpaceSaga.Engine/SimulationEngine.GoTo.cs src/DeepSpaceSaga.Engine/SimulationEngine.FlightOrders.cs src/DeepSpaceSaga.Engine/SimulationEngine.FlightSave.cs --report "$run/format-0"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
dotnet format tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Engine.Tests/Ep0056Us0005Tk0002Tests.cs --report "$run/format-1"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
$dll = "$run/build/bin/DeepSpaceSaga.Engine.Tests/release/DeepSpaceSaga.Engine.Tests.dll"
$filter = 'FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0056Us0005Tk0002Tests.OnePointSameArrival|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0056Us0005Tk0002Tests.LongStepVisitsInOrder|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0056Us0005Tk0002Tests.RejectAtomicAtRest|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0056Us0005Tk0002Tests.TerminalArcEngine'
$proc = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test',$dll,'--filter',$filter,'--results-directory',$run,'--logger','trx;LogFileName=focused.trx')
if (-not $proc.WaitForExit(300000)) { $proc.Kill($true); $proc.WaitForExit(); throw 'Timeout 300000 ms' }
if ($proc.ExitCode -ne 0) { throw 'Tests failed' }
$trx = [xml](Get-Content -Raw -LiteralPath "$run/focused.trx")
if ([int]$trx.TestRun.ResultSummary.Counters.passed -ne 4) { throw 'Missing or skipped test' }
```

## Definition of Done

- Выполнены все шаги только в файлах из Code context. Интерфейсы и границы слоя соблюдены.
- Для AC-1, AC-2, AC-3, AC-4 зафиксированы фактический результат и путь к TRX. Обнаружены и прошли все 4 именованные проверки без пропусков.
- Проверены сборка и форматирование своего слоя. Исходное падение, если оно есть, воспроизведено отдельно.
- Нет скрытых правок или блокирующих вопросов. Нативная оценка владельцем учитывается отдельно.

## Self-containment check

Слой, разрешённые пути, ожидаемые входы и результаты заданы выше. Зависимые изменения использовать только после появления указанного контракта. При расхождении сохранить границы тикета и зафиксировать фактическую разницу в Board.
