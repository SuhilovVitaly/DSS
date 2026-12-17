---
epic: EP-0056-maneuver-physics
story: EP-0056-US-0007-intercept
ticket: EP-0056-US-0007-TK-0002-meeting-order
title: "Засчитать первый реальный перехват и отпустить управление"
stage: approved
layer: engine
test_project: DeepSpaceSaga.Engine.Tests
depends_on: [EP-0056-US-0007-TK-0001-meeting]
files_touched: 4
serves: [AC-1, AC-2, AC-3, AC-4]
created: 2026-12-16T07:35:30Z
approval: workflow
revision: 2
updated: 2026-12-17T08:47:24Z
---

# Засчитать первый реальный перехват и отпустить управление

## Why

[US-0007](../EP-0056-US-0007-intercept.md) · [EP-0056](../../Documentation.md) · Входные тикеты — [EP-0056/US-0007/TK-0001](../EP-0056-US-0007-TK-0001-meeting/EP-0056-US-0007-TK-0001-meeting.md).

Как капитан, я вижу точку и время встречи, достижимые с моим разгоном и радиусом. Если цель меняет движение, прогноз обновляется от фактического положения корабля.

Дать обязательной встрече приоритет перед успехом быстрого режима.

## Decisions

2026-12-16T07:35:30Z · «Создай все без моего утверждения и дай мне результат как саммари сторис с пояснением того что в них». Поручение относится к подготовке полного плана. Индивидуального согласования содержания не было.

2026-12-17T08:47:24Z · D-5. «Давай переделаем эпик 55 по твоим рекомендациям. Обнови все сторисы и тикеты и проверь, что нужно изменить в эпике 56 с учетом новых команд.»

## Assumptions

Ограничение поиска 600 с движения. Быстрый перехват определяет относительное положение на общей временной оси, допуск 100 м. После быстрого перехвата нет автоматического торможения.

## Code context

Пути от корня DSS при `3d8df5d06`. Ссылки на задачи обозначают ожидаемую базу после зависимостей. Границы слоя — engine.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.Intercept.cs` | Запланировано в [EP-0055-US-0009-TK-0002-execute-intercept](../../../EP-0055-navigation-commands/EP-0055-US-0009-intercept/EP-0055-US-0009-TK-0002-execute-intercept/EP-0055-US-0009-TK-0002-execute-intercept.md) | Проверять ожидаемую и реальную позицию цели в один момент, завершить приказ в первом допуске без конечного торможения |
| `src/DeepSpaceSaga.Engine/SimulationEngine.FlightOrders.cs` | Запланировано в [EP-0055-US-0001-TK-0003-orders](../../../EP-0055-navigation-commands/EP-0055-US-0001-orders/EP-0055-US-0001-TK-0003-orders/EP-0055-US-0001-TK-0003-orders.md) | При изменении наблюдения обновлять только оставшийся план |
| `src/DeepSpaceSaga.Engine/SimulationEngine.FlightSave.cs` | Запланировано в [EP-0055-US-0001-TK-0004-persist](../../../EP-0055-navigation-commands/EP-0055-US-0001-orders/EP-0055-US-0001-TK-0004-persist/EP-0055-US-0001-TK-0004-persist.md) | Продолжить поиск со времени сохранения, не увеличивать сохранённый остаток горизонта на загрузке |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0056Us0007Tk0002Tests.cs` | Новый файл проверок | Проверки ниже для слоя engine |

## Public API after the change

No API change. Сохранить публичные сигнатуры и формат входных команд.

## Implementation steps

1. `SimulationEngine.Intercept.cs` — Проверять ожидаемую и реальную позицию цели в один момент, завершить приказ в первом допуске без конечного торможения. На остатке тика двигаться по инерции.
2. `SimulationEngine.FlightOrders.cs` — При изменении наблюдения обновлять только оставшийся план. После потери цели завершать с причиной без самопроизвольного возобновления.
3. `SimulationEngine.FlightSave.cs` — Продолжить поиск со времени сохранения, не увеличивать сохранённый остаток горизонта на загрузке.
4. В `Ep0056Us0007Tk0002Tests.cs` добавить указанные ниже методы [Fact] без параметров. Для каждого отдельный начальный снимок и проверка наблюдаемого результата этого слоя.
5. В пределах перечисленных файлов выполнить проверку D-5. Дать обязательной встрече приоритет перед успехом быстрого режима. В Ep0056Us0007Tk0002Tests.cs добавить отдельный [Fact] FastContactEngine.

## Out of scope

Не изменять другие слои, управление в тактическом бою, экономику и состав команд EP-0055. Не добавлять моделирование здоровья пилота.

## Invariants

Время в секундах движения, координаты карты × 100 дают метры, км/с × 1000 дают м/с. Общий предел a = min(ускорение двигателя, 9,81 × G × K). Сумма квадратов продольной и боковой компонент ≤ a². Для v > 0 кривизна по модулю ≤ min(1/Rmin, ωmax/v), боковая компонента равна v² × кривизна. При v = 0 сохранять курс. Для переходов ограничить изменение каждой компоненты в осях движения величиной a за время нарастания с одновременной проверкой суммарного предела.

Engine отвечает за принятый приказ, дедупликацию, наблюдаемость и фактический расход. Запрос не подтверждает выполнение. Не менять тактическое движение и торговые правила. Основания — `DB/Documentation/00-Process/CLAUDE.md:12–25`, `DB/Documentation/01-Requirements/EngineRequirements.md:29–65` и [правила EP-0056](../../Documentation.md#общие-проверки).

## Tests

В `DeepSpaceSaga.Engine.Tests.Ep0056Us0007Tk0002Tests` проверить вклад своего слоя в критерии истории. Для соседних слоёв брать детерминированные входные и ожидаемые данные по контракту. Проверки не заменяют итоговую демонстрацию истории.

- **AC-1.** `CrossingWithinTickOnce` — Из покоя и на встречных курсах сравнить время входа обоих объектов в допуск 100 м. Засчитывать первое одновременное сближение и сохранять скорость на выходе.
- **AC-2.** `ReplanDoesNotResetThrust` — Для цели за кормой учесть время торможения и обхода. При изменении скорости цели пересчитать встречу без скачка собственного ускорения и без возврата к старому началу пути.
- **AC-3.** `NoRetryAfterLostTarget` — Различить доказанную невозможность встречи, исчерпание горизонта 600 с и потерю наблюдения. Запрещено подменять встречу достижением прошлой позиции.

- **AC-4.** `FastContactEngine` — Дать обязательной встрече приоритет перед успехом быстрого режима.

**Общий сценарий.** Для быстрого режима сравнить первый вход и ненулевую относительную скорость с согласованной встречей на тех же исходных данных. Не объявлять успех при более раннем захвате.

Будущая проверка из корня DSS. Предел дерева процесса 300000 мс.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0056-us0007-tk0002/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:ArtifactsPath = "$run/build"
$env:UseArtifactsOutput = "true"
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj -c Release --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
dotnet format src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Engine/SimulationEngine.Intercept.cs src/DeepSpaceSaga.Engine/SimulationEngine.FlightOrders.cs src/DeepSpaceSaga.Engine/SimulationEngine.FlightSave.cs --report "$run/format-0"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
dotnet format tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Engine.Tests/Ep0056Us0007Tk0002Tests.cs --report "$run/format-1"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
$dll = "$run/build/bin/DeepSpaceSaga.Engine.Tests/release/DeepSpaceSaga.Engine.Tests.dll"
$filter = 'FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0056Us0007Tk0002Tests.CrossingWithinTickOnce|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0056Us0007Tk0002Tests.ReplanDoesNotResetThrust|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0056Us0007Tk0002Tests.NoRetryAfterLostTarget|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0056Us0007Tk0002Tests.FastContactEngine'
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
