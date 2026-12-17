---
epic: EP-0056-maneuver-physics
story: EP-0056-US-0002-thrust
ticket: EP-0056-US-0002-TK-0002-advance
title: "Проводить команды скорости через один физический шаг"
stage: approved
layer: engine
test_project: DeepSpaceSaga.Engine.Tests
depends_on: [EP-0056-US-0002-TK-0001-ramp]
files_touched: 5
serves: [AC-1, AC-2, AC-3, AC-4]
created: 2026-12-16T07:35:30Z
approval: workflow
revision: 2
updated: 2026-12-17T08:47:24Z
---

# Проводить команды скорости через один физический шаг

## Why

[US-0002](../EP-0056-US-0002-thrust.md) · [EP-0056](../../Documentation.md) · Входные тикеты — [EP-0056/US-0002/TK-0001](../EP-0056-US-0002-TK-0001-ramp/EP-0056-US-0002-TK-0001-ramp.md).

Как пилот, я удерживаю тягу, сбрасываю её или задаю скорость. Двигатель плавно набирает усилие и заранее снижает его перед окончанием манёвра. На карте видна точка полной остановки.

Различить ручное задание скорости и изменение потолка того же приказа.

## Decisions

2026-12-16T07:35:30Z · «Создай все без моего утверждения и дай мне результат как саммари сторис с пояснением того что в них». Поручение относится к подготовке полного плана. Индивидуального согласования содержания не было.

2026-12-17T08:47:24Z · D-5. «Давай переделаем эпик 55 по твоим рекомендациям. Обнови все сторисы и тикеты и проверь, что нужно изменить в эпике 56 с учетом новых команд.»

## Assumptions

В прямолинейном эталоне при Δv ≥ aτ время T = Δv/a + τ, иначе T = 2√(Δvτ/a). Путь равен T × (vнач + vкон)/2. Здесь τ — время нарастания, Δv — модуль изменения. Формулы действуют для нулевого усилия на обоих концах. При перепланировании сначала учесть уже набранное усилие. При недостаточном запасе на смену цели показать причину либо возможный новый заход.

## Code context

Пути от корня DSS при `3d8df5d06`. Ссылки на задачи обозначают ожидаемую базу после зависимостей. Границы слоя — engine.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.FlightOrders.cs` | Запланировано в [EP-0055-US-0001-TK-0003-orders](../../../EP-0055-navigation-commands/EP-0055-US-0001-orders/EP-0055-US-0001-TK-0003-orders/EP-0055-US-0001-TK-0003-orders.md) | Передавать в план фактическое ускорение и время движения |
| `src/DeepSpaceSaga.Engine/SimulationEngine.SetSpeed.cs` | Запланировано в [EP-0055-US-0003-TK-0002-execute-setspeed](../../../EP-0055-navigation-commands/EP-0055-US-0003-speed/EP-0055-US-0003-TK-0002-execute-setspeed/EP-0055-US-0003-TK-0002-execute-setspeed.md) | Проверить цель, не завершать команду до нулевого продольного усилия |
| `src/DeepSpaceSaga.Engine/SimulationEngine.SpeedHold.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.SpeedHold.cs:7–9` | При отпускании, смене знака и потере фокуса снять запрос тяги с сохранением переходной фазы |
| `src/DeepSpaceSaga.Engine/SimulationEngine.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.cs:890,1157,3583,4202` | Для старых Accelerate, Brake и Maintain Speed делегировать изменение скорости общей модели |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0056Us0002Tk0002Tests.cs` | Новый файл проверок | Проверки ниже для слоя engine |

## Public API after the change

No API change. Сохранить публичные сигнатуры и формат входных команд.

## Implementation steps

1. `SimulationEngine.FlightOrders.cs` — Передавать в план фактическое ускорение и время движения. Принимать позу и пройденный путь один раз, исключить повторное применение цикла. Передать переходную фазу в сохраняемое состояние полёта уже в этой истории. В US-0011 дополнительно проверить миграцию и всю матрицу команд.
2. `SimulationEngine.SetSpeed.cs` — Проверить цель, не завершать команду до нулевого продольного усилия. Не обещать мгновенную смену на физически недостижимое близкое значение.
3. `SimulationEngine.SpeedHold.cs` — При отпускании, смене знака и потере фокуса снять запрос тяги с сохранением переходной фазы.
4. `SimulationEngine.cs` — Для старых Accelerate, Brake и Maintain Speed делегировать изменение скорости общей модели. При физическом отказе прервать тягу и отражать инерционное движение.
5. В `Ep0056Us0002Tk0002Tests.cs` добавить указанные ниже методы [Fact] без параметров. Для каждого отдельный начальный снимок и проверка наблюдаемого результата этого слоя.
6. В пределах перечисленных файлов выполнить проверку D-5. Различить ручное задание скорости и изменение потолка того же приказа. В Ep0056Us0002Tk0002Tests.cs добавить отдельный [Fact] CeilingRampEngine.

## Out of scope

Не изменять другие слои, управление в тактическом бою, экономику и состав команд EP-0055. Не добавлять моделирование здоровья пилота.

## Invariants

Время в секундах движения, координаты карты × 100 дают метры, км/с × 1000 дают м/с. Общий предел a = min(ускорение двигателя, 9,81 × G × K). Сумма квадратов продольной и боковой компонент ≤ a². Для v > 0 кривизна по модулю ≤ min(1/Rmin, ωmax/v), боковая компонента равна v² × кривизна. При v = 0 сохранять курс. Для переходов ограничить изменение каждой компоненты в осях движения величиной a за время нарастания с одновременной проверкой суммарного предела.

Engine отвечает за принятый приказ, дедупликацию, наблюдаемость и фактический расход. Запрос не подтверждает выполнение. Не менять тактическое движение и торговые правила. Основания — `DB/Documentation/00-Process/CLAUDE.md:12–25`, `DB/Documentation/01-Requirements/EngineRequirements.md:29–65` и [правила EP-0056](../../Documentation.md#общие-проверки).

## Tests

В `DeepSpaceSaga.Engine.Tests.Ep0056Us0002Tk0002Tests` проверить вклад своего слоя в критерии истории. Для соседних слоёв брать детерминированные входные и ожидаемые данные по контракту. Проверки не заменяют итоговую демонстрацию истории.

- **AC-1.** `OneIntegratorForSetSpeedAndBrake` — Из покоя задать 600 м/с, затем 200 м/с и ноль. На коротком изменении скорости профиль успевает сменить нарастание спадом до предельной тяги. Цель достигается без перескока и обратного хода.
- **AC-2.** `ReleaseKeepsResidualImpulse` — При отпускании ручной тяги ускорение плавно возвращается к нулю. Учитывать остаточное изменение скорости в прогнозе. При смене знака проходить через ноль, повторный ввод не обнуляет ускорение.
- **AC-3.** `NoFreeStopOnPowerLoss` — Сверить контрольную остановку A3, повтор на стоянке, нехватку топлива и отказ двигателя. При физическом отказе тяга пропадает, сохраняется движение по инерции.

- **AC-4.** `CeilingRampEngine` — Различить ручное задание скорости и изменение потолка того же приказа.

**Общий сценарий.** Стоп и 0%, MAX и 100% попарно совпадают на одинаковом входе. Понижение потолка на ходу даёт плавное торможение, без мгновенной обрезки скорости.

Будущая проверка из корня DSS. Предел дерева процесса 300000 мс.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0056-us0002-tk0002/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:ArtifactsPath = "$run/build"
$env:UseArtifactsOutput = "true"
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj -c Release --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
dotnet format src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Engine/SimulationEngine.FlightOrders.cs src/DeepSpaceSaga.Engine/SimulationEngine.SetSpeed.cs src/DeepSpaceSaga.Engine/SimulationEngine.SpeedHold.cs src/DeepSpaceSaga.Engine/SimulationEngine.cs --report "$run/format-0"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
dotnet format tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Engine.Tests/Ep0056Us0002Tk0002Tests.cs --report "$run/format-1"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
$dll = "$run/build/bin/DeepSpaceSaga.Engine.Tests/release/DeepSpaceSaga.Engine.Tests.dll"
$filter = 'FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0056Us0002Tk0002Tests.OneIntegratorForSetSpeedAndBrake|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0056Us0002Tk0002Tests.ReleaseKeepsResidualImpulse|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0056Us0002Tk0002Tests.NoFreeStopOnPowerLoss|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0056Us0002Tk0002Tests.CeilingRampEngine'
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
