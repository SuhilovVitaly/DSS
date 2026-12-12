---
epic: EP-0047-rescue-shuttle
story: EP-0047-US-0003-emergency-rations
ticket: EP-0047-US-0003-TK-0003-readiness
title: "Готовность кресла по запасу провизии"
stage: implemented
approval_kind: delegated-planning
layer: engine
depends_on: [EP-0047-US-0003-TK-0002-reserve]
files_touched: 4
serves: [AC-03]
created: 2026-12-12T08:41:28Z
revision: 1
---

# Готовность кресла по запасу провизии

## Why

[Аварийное питание без потери грузового места](../EP-0047-US-0003-emergency-rations.md) · **AC-03**. При двух исправных местах, одном капитане и четырёх пайках питание допускает посадку. При трёх пайках место остаётся свободным с причиной отказа.

## Decisions

«12 пайков в отдельном аварийном запасе. Оба грузовых контейнера полностью свободны, потребуется новое правило хранения.» (запись UTC 2026-12-12T08:41:28Z).

## Assumptions

A-3. Аварийную укладку расходовать до обычных пайков, чтобы не продавать и не оценивать её как торговый груз. Календарная граница 12 часов общая для мира. В рейсе проверять границы интервала (начало, конец].

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.PassengerCapacity.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.PassengerCapacity.cs:76` `private long RationsAboard(SpaceObjectRuntime ship)` | Суммировать остаток укладки шаттла и съедобные товарные пайки при проверке готовности. |
| `src/DeepSpaceSaga.Engine/SimulationEngine.RescueShuttle.cs` | Проектируется в EP-0047-US-0001-TK-0002-factory | Связать проверку готовности в автономной конфигурации с тем же расчётом при отсутствии доски заказов. |
| `src/DeepSpaceSaga.Engine/SimulationEngine.StationJobs.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.StationJobs.cs:224` `var capacity = BuildPassengerCapacityProjection(_demoCampaign with { StationJobs = state })` | Оставить единый путь проверки в StationJobBlocker до принятия обязательства, без второго расчёта резерва. |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0047Us0003Tk0003Tests.cs` | Новый тест | `ChecksReserveBeforeBoarding` |

## Public API after the change

No API change

## Implementation steps

1. `SimulationEngine.PassengerCapacity.cs` — Суммировать остаток укладки шаттла и съедобные товарные пайки при проверке готовности. Применить тот же порог к проекции и фактической проверке без расхода при запросе.
2. `SimulationEngine.RescueShuttle.cs` — Связать проверку готовности в автономной конфигурации с тем же расчётом при отсутствии доски заказов. Не менять число свободных кресел из-за дефицита.
3. `SimulationEngine.StationJobs.cs` — Оставить единый путь проверки в StationJobBlocker до принятия обязательства, без второго расчёта резерва. Для теста использовать контрольное обязательство, сохраняя условия прежних пассажирских контрактов.

## Out of scope

Без пополнения аварийной укладки, смерти от голода и изменения тарифов. Изменения за пределами таблицы исключены.

## Invariants

Запас нельзя продать, выгрузить или превратить в товар. В расчёте места и питания один человек учитывается один раз. Сохранить правила движка [DB/Documentation/01-Requirements/EngineRequirements.md:21–38, 82–86](../../../../Documentation/01-Requirements/EngineRequirements.md).

## Tests

План · `DeepSpaceSaga.Engine.Tests` · `Ep0047Us0003Tk0003Tests.ChecksReserveBeforeBoarding`. Проверить 4+0, 3+1 и 3+0 аварийных и товарных пайков. Для носителя без укладки сохранить существующее правило.

Из корня DSS. Каждый тестовый процесс ограничить 300000 мс с остановкой дерева. Сборка и форматирование относятся к указанному проекту и его зависимостям. Выполнять при реализации в рамках проверок истории.

```powershell
$r = 'D:/DeepSpaceSaga/artifacts/validation/ep-0047/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $r -ErrorAction Stop | Out-Null
$env:TEMP = $env:TMP = $env:DSS_VALIDATION_ROOT = $r
dotnet build tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj -m:1 -nr:false
if ($LASTEXITCODE) { throw 'build' }
dotnet format whitespace src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Engine/SimulationEngine.PassengerCapacity.cs src/DeepSpaceSaga.Engine/SimulationEngine.RescueShuttle.cs src/DeepSpaceSaga.Engine/SimulationEngine.StationJobs.cs
if ($LASTEXITCODE) { throw 'format' }
dotnet format whitespace tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Engine.Tests/Ep0047Us0003Tk0003Tests.cs
if ($LASTEXITCODE) { throw 'format' }
foreach ($profile in @('false')) {
    $dir = Join-Path $r $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $p = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0047Us0003Tk0003Tests.ChecksReserveBeforeBoarding','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx') -RedirectStandardOutput "$dir/test.log" -RedirectStandardError "$dir/test.err"
    if (!$p.WaitForExit(300000)) { $p.Kill($true); throw 'timeout' }
    if ($p.ExitCode) { throw 'test' }
    [xml]$trx = Get-Content -LiteralPath "$dir/focused.trx" -Raw
    if ([int]$trx.TestRun.ResultSummary.Counters.passed -lt 1) { throw 'No passing tests' }
}
git diff --check
```

## Definition of Done

- Выполнены шаги только в пределах Code context. Соблюдены ограничения и заявленная граница API.
- AC-03 подтверждён указанным тестом с ненулевым числом проверок. Сборка и проверка формата проходят либо исходная ошибка записана отдельно.
- Для результата приложены фактические команды и наблюдения. Нет незаписанных допущений и скрытой работы.

## Self-containment check

Входом служит результат `EP-0047-US-0003-TK-0002-reserve`. Граница изменения, ожидаемый результат и способ проверки приведены выше. Статус относится к плану. Реализация и приёмка не проводились.

## Реализация

Штатный StationJobBlocker использует ту же проекцию, что и автономный шаттл. Для проверки реального предложения доступен внутри сборки. Запрос не списывает запас, физические места считаются отдельно.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0003 по разделу Tests. [Реестр](../../Execution.md).
