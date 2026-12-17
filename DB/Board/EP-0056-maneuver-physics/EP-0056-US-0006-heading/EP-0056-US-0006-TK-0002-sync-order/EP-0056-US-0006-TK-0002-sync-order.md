---
epic: EP-0056-maneuver-physics
story: EP-0056-US-0006-heading
ticket: EP-0056-US-0006-TK-0002-sync-order
title: "Выполнять полную и частичную синхронизацию без обхода пределов"
stage: approved
layer: engine
test_project: DeepSpaceSaga.Engine.Tests
depends_on: [EP-0056-US-0006-TK-0001-vectors]
files_touched: 5
serves: [AC-1, AC-2, AC-3, AC-4]
created: 2026-12-16T07:35:30Z
approval: workflow
revision: 2
updated: 2026-12-17T08:47:24Z
---

# Выполнять полную и частичную синхронизацию без обхода пределов

## Why

[US-0006](../EP-0056-US-0006-heading.md) · [EP-0056](../../Documentation.md) · Входные тикеты — [EP-0056/US-0006/TK-0001](../EP-0056-US-0006-TK-0001-vectors/EP-0056-US-0006-TK-0001-vectors.md).

Как пилот, я могу направить корабль на объект или согласовать с ним движение. Для синхронизации выбираю скорость, направление или оба параметра. На карте вижу оставшуюся разницу скоростей.

Не вращать корабль на месте даже при отдельной команде направления.

## Decisions

2026-12-16T07:35:30Z · «Создай все без моего утверждения и дай мне результат как саммари сторис с пояснением того что в них». Поручение относится к подготовке полного плана. Индивидуального согласования содержания не было.

2026-12-17T08:47:24Z · D-5. «Давай переделаем эпик 55 по твоим рекомендациям. Обнови все сторисы и тикеты и проверь, что нужно изменить в эпике 56 с учетом новых команд.»

## Assumptions

Синхронизация курса сохраняет скорость, синхронизация скорости сохраняет курс. При отсутствии движения направить на повторный заход или предложить начать движение. Вращение на стоянке запрещено.

## Code context

Пути от корня DSS при `3d8df5d06`. Ссылки на задачи обозначают ожидаемую базу после зависимостей. Границы слоя — engine.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.AlignTo.cs` | Запланировано в [EP-0055-US-0006-TK-0002-execute-alignto](../../../EP-0055-navigation-commands/EP-0055-US-0006-align/EP-0055-US-0006-TK-0002-execute-alignto/EP-0055-US-0006-TK-0002-execute-alignto.md) | Завершать один раз при достижении допустимого угла и снятом повороте |
| `src/DeepSpaceSaga.Engine/SimulationEngine.MatchVelocity.cs` | Запланировано в [EP-0055-US-0007-TK-0002-execute-matchvelocity](../../../EP-0055-navigation-commands/EP-0055-US-0007-match/EP-0055-US-0007-TK-0002-execute-matchvelocity/EP-0055-US-0007-TK-0002-execute-matchvelocity.md) | Проверять фактическую относительную скорость и допуск курса по актуальному снимку |
| `src/DeepSpaceSaga.Engine/SimulationEngine.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.cs:890,1157,3583,4202` | Для SpeedSynchronization и DirectionSynchronization убрать прямую установку конечного скаляра при наличии профиля |
| `src/DeepSpaceSaga.Engine/SimulationEngine.FlightOrders.cs` | Запланировано в [EP-0055-US-0001-TK-0003-orders](../../../EP-0055-navigation-commands/EP-0055-US-0001-orders/EP-0055-US-0001-TK-0003-orders/EP-0055-US-0001-TK-0003-orders.md) | На превышение возможностей, потерю наблюдения и смену курса выдать разные исходы |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0056Us0006Tk0002Tests.cs` | Новый файл проверок | Проверки ниже для слоя engine |

## Public API after the change

No API change. Сохранить публичные сигнатуры и формат входных команд.

## Implementation steps

1. `SimulationEngine.AlignTo.cs` — Завершать один раз при достижении допустимого угла и снятом повороте. Сохранять прежний приказ при неопределённой цели.
2. `SimulationEngine.MatchVelocity.cs` — Проверять фактическую относительную скорость и допуск курса по актуальному снимку. У неподвижной станции учесть требование порта к курсу. Не запрашивать Dock.
3. `SimulationEngine.cs` — Для SpeedSynchronization и DirectionSynchronization убрать прямую установку конечного скаляра при наличии профиля. Учитывать движущуюся орбитальную цель на одном времени.
4. `SimulationEngine.FlightOrders.cs` — На превышение возможностей, потерю наблюдения и смену курса выдать разные исходы. Не завершать синхронизацию по одному таймеру.
5. В `Ep0056Us0006Tk0002Tests.cs` добавить указанные ниже методы [Fact] без параметров. Для каждого отдельный начальный снимок и проверка наблюдаемого результата этого слоя.
6. В пределах перечисленных файлов выполнить проверку D-5. Не вращать корабль на месте даже при отдельной команде направления. В Ep0056Us0006Tk0002Tests.cs добавить отдельный [Fact] HeadingBeforeStopEngine.

## Out of scope

Не изменять другие слои, управление в тактическом бою, экономику и состав команд EP-0055. Не добавлять моделирование здоровья пилота.

## Invariants

Время в секундах движения, координаты карты × 100 дают метры, км/с × 1000 дают м/с. Общий предел a = min(ускорение двигателя, 9,81 × G × K). Сумма квадратов продольной и боковой компонент ≤ a². Для v > 0 кривизна по модулю ≤ min(1/Rmin, ωmax/v), боковая компонента равна v² × кривизна. При v = 0 сохранять курс. Для переходов ограничить изменение каждой компоненты в осях движения величиной a за время нарастания с одновременной проверкой суммарного предела.

Engine отвечает за принятый приказ, дедупликацию, наблюдаемость и фактический расход. Запрос не подтверждает выполнение. Не менять тактическое движение и торговые правила. Основания — `DB/Documentation/00-Process/CLAUDE.md:12–25`, `DB/Documentation/01-Requirements/EngineRequirements.md:29–65` и [правила EP-0056](../../Documentation.md#общие-проверки).

## Tests

В `DeepSpaceSaga.Engine.Tests.Ep0056Us0006Tk0002Tests` проверить вклад своего слоя в критерии истории. Для соседних слоёв брать детерминированные входные и ожидаемые данные по контракту. Проверки не заменяют итоговую демонстрацию истории.

- **AC-1.** `AlignIsOneShot` — Для цели справа, летящей вверх, отдельно проверить наведение на её положение и согласование направления. Пройти 359° → 1° кратчайшей допустимой дугой. При 180° одинаковые входы дают одну сторону поворота.
- **AC-2.** `LegacySyncUsesPhysicalLimits` — Синхронизация одной величины сохраняет вторую в пределах физических возможностей. Невыполнимый поворот из покоя требует начала движения. Комбинированный режим с неподвижной станцией завершает выравнивание до полной остановки.
- **AC-3.** `MovingPortNoFalseSuccess` — На движущейся станции проверить разность векторов в один момент. При превышении предельной скорости, исчезновении цели и перемене курса исключить ложное совпадение, мгновенную коррекцию и автоматический Dock.

- **AC-4.** `HeadingBeforeStopEngine` — Не вращать корабль на месте даже при отдельной команде направления.

**Общий сценарий.** Ручной курс 270° и наведение на запад при одинаковом входе дают одинаковую дугу. На нуле предложить начать движение. Перед остановкой у неподвижного порта сначала согласовать курс.

Будущая проверка из корня DSS. Предел дерева процесса 300000 мс.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0056-us0006-tk0002/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:ArtifactsPath = "$run/build"
$env:UseArtifactsOutput = "true"
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj -c Release --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
dotnet format src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Engine/SimulationEngine.AlignTo.cs src/DeepSpaceSaga.Engine/SimulationEngine.MatchVelocity.cs src/DeepSpaceSaga.Engine/SimulationEngine.cs src/DeepSpaceSaga.Engine/SimulationEngine.FlightOrders.cs --report "$run/format-0"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
dotnet format tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Engine.Tests/Ep0056Us0006Tk0002Tests.cs --report "$run/format-1"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
$dll = "$run/build/bin/DeepSpaceSaga.Engine.Tests/release/DeepSpaceSaga.Engine.Tests.dll"
$filter = 'FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0056Us0006Tk0002Tests.AlignIsOneShot|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0056Us0006Tk0002Tests.LegacySyncUsesPhysicalLimits|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0056Us0006Tk0002Tests.MovingPortNoFalseSuccess|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0056Us0006Tk0002Tests.HeadingBeforeStopEngine'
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
