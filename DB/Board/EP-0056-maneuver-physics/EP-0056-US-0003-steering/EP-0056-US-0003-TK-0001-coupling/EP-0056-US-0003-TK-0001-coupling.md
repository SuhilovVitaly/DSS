---
epic: EP-0056-maneuver-physics
story: EP-0056-US-0003-steering
ticket: EP-0056-US-0003-TK-0001-coupling
title: "Ограничить совместное действие руля и тяги"
stage: approved
layer: motion
test_project: DeepSpaceSaga.Motion.Tests
depends_on: [EP-0056-US-0002-TK-0003-speed-view]
files_touched: 5
serves: [AC-1, AC-2, AC-3, AC-4]
created: 2026-12-16T07:35:30Z
approval: workflow
revision: 2
updated: 2026-12-17T08:47:24Z
---

# Ограничить совместное действие руля и тяги

## Why

[US-0003](../EP-0056-US-0003-steering.md) · [EP-0056](../../Documentation.md) · Входные тикеты — [EP-0056/US-0002/TK-0003](../../EP-0056-US-0002-thrust/EP-0056-US-0002-TK-0003-speed-view/EP-0056-US-0002-TK-0003-speed-view.md).

Как пилот, я поворачиваю в обе стороны шагом или удержанием. При одновременном разгоне либо торможении вижу, как меняется доступная кривизна пути. На малой скорости корабль сохраняет широкую дугу.

Начать ручную дугу с прежнего бокового усилия.

## Decisions

2026-12-16T07:35:30Z · «Создай все без моего утверждения и дай мне результат как саммари сторис с пояснением того что в них». Поручение относится к подготовке полного плана. Индивидуального согласования содержания не было.

2026-12-17T08:47:24Z · D-5. «Давай переделаем эпик 55 по твоим рекомендациям. Обнови все сторисы и тикеты и проверь, что нужно изменить в эпике 56 с учетом новых команд.»

## Assumptions

Приоритет у допустимого поворота в пределах достижимого изменения тяги. Начинать снижение продольного усилия до роста бокового. Физический отказ тяги имеет приоритет над плавностью.

## Code context

Пути от корня DSS при `3d8df5d06`. Ссылки на задачи обозначают ожидаемую базу после зависимостей. Границы слоя — motion.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Motion/ManeuverLimits.cs` | Запланировано в [EP-0056-US-0001-TK-0002-envelope](../../EP-0056-US-0001-ship-profile/EP-0056-US-0001-TK-0002-envelope/EP-0056-US-0001-TK-0002-envelope.md) | Рассчитать доступную кривизну и остаток продольного усилия при текущем боковом |
| `src/DeepSpaceSaga.Motion/SteeringCurve.cs` | Новый файл в этом тикете | Интегрировать непрерывный курс вдоль пути с плавным нарастанием и снятием кривизны |
| `src/DeepSpaceSaga.Motion/HoldMotion.cs` | `src/DeepSpaceSaga.Motion/HoldMotion.cs:8–37` | Применять совместный шаг для четырёх знаковых комбинаций поворота и тяги |
| `src/DeepSpaceSaga.Motion/CurrentManeuverForecast.cs` | `src/DeepSpaceSaga.Motion/CurrentManeuverForecast.cs:23–71` | Выбирать ту же позу для ручного шага, удержания и отпускания вместо поворота на границе цикла |
| `tests/DeepSpaceSaga.Motion.Tests/Ep0056Us0003Tk0001Tests.cs` | Новый файл проверок | Проверки ниже для слоя motion |

## Public API after the change

Добавить public static FlightStep SteeringCurve.Step(FlightFrame frame, double signedTurnRadS, double? remainingRad, double requestedMps2). Знак в системе карты. null у remainingRad означает непрерывное удержание.

## Implementation steps

1. `ManeuverLimits.cs` — Рассчитать доступную кривизну и остаток продольного усилия при текущем боковом. Ограничить команду по A2 до интегрирования, включая переходный процесс.
2. `SteeringCurve.cs` — Интегрировать непрерывный курс вдоль пути с плавным нарастанием и снятием кривизны. Шаг угла завершать с нулевой кривизной, реверс проводить через ноль.
3. `HoldMotion.cs` — Применять совместный шаг для четырёх знаковых комбинаций поворота и тяги. При нулевой скорости сохранять направление.
4. `CurrentManeuverForecast.cs` — Выбирать ту же позу для ручного шага, удержания и отпускания вместо поворота на границе цикла.
5. В `Ep0056Us0003Tk0001Tests.cs` добавить указанные ниже методы [Fact] без параметров. Для каждого отдельный начальный снимок и проверка наблюдаемого результата этого слоя.
6. В пределах перечисленных файлов выполнить проверку D-5. Начать ручную дугу с прежнего бокового усилия. В Ep0056Us0003Tk0001Tests.cs добавить отдельный [Fact] ManualHandoffMotion.

## Out of scope

Не изменять другие слои, управление в тактическом бою, экономику и состав команд EP-0055. Не добавлять моделирование здоровья пилота.

## Invariants

Время в секундах движения, координаты карты × 100 дают метры, км/с × 1000 дают м/с. Общий предел a = min(ускорение двигателя, 9,81 × G × K). Сумма квадратов продольной и боковой компонент ≤ a². Для v > 0 кривизна по модулю ≤ min(1/Rmin, ωmax/v), боковая компонента равна v² × кривизна. При v = 0 сохранять курс. Для переходов ограничить изменение каждой компоненты в осях движения величиной a за время нарастания с одновременной проверкой суммарного предела.

Чистый расчёт от входного состояния. Без часов, RNG, доступа к Engine и скрытым планам. Сравнить один интервал с тем же временем дробными шагами. Основания — `DB/Documentation/00-Process/CLAUDE.md:12–25`, `DB/Documentation/01-Requirements/EngineRequirements.md:29–65` и [правила EP-0056](../../Documentation.md#общие-проверки).

## Tests

В `DeepSpaceSaga.Motion.Tests.Ep0056Us0003Tk0001Tests` проверить вклад своего слоя в критерии истории. Для соседних слоёв брать детерминированные входные и ожидаемые данные по контракту. Проверки не заменяют итоговую демонстрацию истории.

- **AC-1.** `EightyPercentLeavesSixty` — Сравнить четыре сочетания поворота влево и вправо с разгоном и торможением. В каждой точке соблюдены общий предел ускорения, темп двигателя и минимальный радиус. На установившемся вираже при 80% боковой нагрузки остаётся до 60% продольной.
- **AC-2.** `NoPivotAtRestOrLowSpeed` — На скорости 100 м/с и при старте из покоя исключить разворот на месте. Удержание до остановки сохраняет последний курс. Повторный старт идёт по нему с плавным входом в дугу.
- **AC-3.** `StepAndReverseCrossZero` — Короткий шаг заканчивается в пределах заданного угла. При реверсе руля кривизна проходит через ноль. Отпускание одной оси или запоздалое событие старой команды не сбрасывает вторую.

- **AC-4.** `ManualHandoffMotion` — Начать ручную дугу с прежнего бокового усилия.

**Общий сценарий.** При уходе от угрозы вручную повернуть и дать тягу. Оба действия делят доступное ускорение с первого шага, прежнее автоматическое управление не возвращается.

Будущая проверка из корня DSS. Предел дерева процесса 300000 мс.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0056-us0003-tk0001/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:ArtifactsPath = "$run/build"
$env:UseArtifactsOutput = "true"
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Motion.Tests/DeepSpaceSaga.Motion.Tests.csproj -c Release --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
dotnet format src/DeepSpaceSaga.Motion/DeepSpaceSaga.Motion.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Motion/ManeuverLimits.cs src/DeepSpaceSaga.Motion/SteeringCurve.cs src/DeepSpaceSaga.Motion/HoldMotion.cs src/DeepSpaceSaga.Motion/CurrentManeuverForecast.cs --report "$run/format-0"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
dotnet format tests/DeepSpaceSaga.Motion.Tests/DeepSpaceSaga.Motion.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Motion.Tests/Ep0056Us0003Tk0001Tests.cs --report "$run/format-1"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
$dll = "$run/build/bin/DeepSpaceSaga.Motion.Tests/release/DeepSpaceSaga.Motion.Tests.dll"
$filter = 'FullyQualifiedName=DeepSpaceSaga.Motion.Tests.Ep0056Us0003Tk0001Tests.EightyPercentLeavesSixty|FullyQualifiedName=DeepSpaceSaga.Motion.Tests.Ep0056Us0003Tk0001Tests.NoPivotAtRestOrLowSpeed|FullyQualifiedName=DeepSpaceSaga.Motion.Tests.Ep0056Us0003Tk0001Tests.StepAndReverseCrossZero|FullyQualifiedName=DeepSpaceSaga.Motion.Tests.Ep0056Us0003Tk0001Tests.ManualHandoffMotion'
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
