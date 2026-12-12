---
epic: EP-0047-rescue-shuttle
story: EP-0047-US-0004-flight-fuel
ticket: EP-0047-US-0004-TK-0002-fuel-ledger
title: "Точный остаток горючего после загрузки"
stage: implemented
approval_kind: delegated-planning
layer: engine
depends_on: [EP-0047-US-0004-TK-0001-distance]
files_touched: 4
serves: [AC-02]
created: 2026-12-12T08:41:28Z
revision: 1
---

# Точный остаток горючего после загрузки

## Why

[Расход топлива в свободном полёте и потеря тяги](../EP-0047-US-0004-flight-fuel.md) · **AC-02**. После 2,5 км из 125 кг остаётся 124,75 кг и 1247,5 км дальности. После загрузки и ещё 7,5 км остаётся 124 кг.

## Decisions

«По пройденному пути, включая манёвры. Топлива хватает с запасом на прямой маршрут, при долгом отклонении можно остаться без тяги.» (запись UTC 2026-12-12T08:41:28Z).

## Assumptions

A-4. Шаттл с баком 150 кг имеет эффективность 10 км/кг. Отдельно хранится дробная израсходованная часть килограмма. При нулевом остатке корабль продолжает прямолинейный дрейф без тяги. Условие повтора полёта относится к EP-0049.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/Scenario/ScenarioData.cs` | `src/DeepSpaceSaga.Engine/Scenario/ScenarioData.cs:352` `[property: JsonPropertyName("shipClassId")] string? ShipClassId = null,` | Добавить для шаттла дробную использованную часть кг, при создании 0. |
| `src/DeepSpaceSaga.Engine/SimulationEngine.RescueShuttle.cs` | Проектируется в EP-0047-US-0001-TK-0002-factory | Организовать расчёт по реальной длине пути из Motion. |
| `src/DeepSpaceSaga.Engine/SimulationEngine.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.cs:1347` `FuelAmountKg: moduleType.FuelCapacityKg is > 0 ? module.FuelAmountKg : null,` | Загрузить и записать остаток вместе с количеством топлива. |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0047Us0004Tk0002Tests.cs` | Новый тест | `PreservesSubKilogramFuel` |

## Public API after the change

Проект — SpaceObjectData.rescueFuelUsedFraction, decimal?, [0,1), при пустом баке только 0. В snapshot FuelKg = FuelAmountKg − fraction, RangeKm = FuelKg × FuelEfficiencyKmPerKg. При дробном остатке целочисленное поле модуля округлено вверх.

## Implementation steps

1. `Scenario/ScenarioData.cs` — Добавить для шаттла дробную использованную часть кг, при создании 0. Для старых классов поле отсутствует.
2. `SimulationEngine.RescueShuttle.cs` — Организовать расчёт по реальной длине пути из Motion. Делить км на эффективность. Списывать только полные килограммы из модуля, сохранять дробную часть. В снимке выдавать точную разность и дальность.
3. `SimulationEngine.cs` — Загрузить и записать остаток вместе с количеством топлива. Для шаттла требовать явно заданный fuelAmountKg при загрузке, не заполнять отсутствующий бак автоматически. Подключить списание для линейного движения между подтверждёнными границами времени, исключить активный зарезервированный рейс и повтор на том же времени.

## Out of scope

Свободный полёт шаттла. Межстанционные резервы, автоматическое спасение и сценарный повтор полёта исключены. Изменения за пределами таблицы исключены.

## Invariants

Одинаковый путь даёт одинаковый остаток при разных скоростях времени, числе снимков и загрузках. Стоянка не расходует топливо. Сохранить правила движка [DB/Documentation/01-Requirements/EngineRequirements.md:21–38, 65–73](../../../../Documentation/01-Requirements/EngineRequirements.md).

## Tests

План · `DeepSpaceSaga.Engine.Tests` · `Ep0047Us0004Tk0002Tests.PreservesSubKilogramFuel`. Сравнить 10 км одним отрезком и 4×2,5 с записью и чтением между шагами. Проверить дробь 1, дробь при нуле, пропущенный fuelAmountKg шаттла, повтор снимка и обычный межстанционный резерв.

Из корня DSS. Каждый тестовый процесс ограничить 300000 мс с остановкой дерева. Сборка и форматирование относятся к указанному проекту и его зависимостям. Выполнять при реализации в рамках проверок истории.

```powershell
$r = 'D:/DeepSpaceSaga/artifacts/validation/ep-0047/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $r -ErrorAction Stop | Out-Null
$env:TEMP = $env:TMP = $env:DSS_VALIDATION_ROOT = $r
dotnet build tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj -m:1 -nr:false
if ($LASTEXITCODE) { throw 'build' }
dotnet format whitespace src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Engine/Scenario/ScenarioData.cs src/DeepSpaceSaga.Engine/SimulationEngine.RescueShuttle.cs src/DeepSpaceSaga.Engine/SimulationEngine.cs
if ($LASTEXITCODE) { throw 'format' }
dotnet format whitespace tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Engine.Tests/Ep0047Us0004Tk0002Tests.cs
if ($LASTEXITCODE) { throw 'format' }
foreach ($profile in @('false')) {
    $dir = Join-Path $r $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $p = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0047Us0004Tk0002Tests.PreservesSubKilogramFuel','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx') -RedirectStandardOutput "$dir/test.log" -RedirectStandardError "$dir/test.err"
    if (!$p.WaitForExit(300000)) { $p.Kill($true); throw 'timeout' }
    if ($p.ExitCode) { throw 'test' }
    [xml]$trx = Get-Content -LiteralPath "$dir/focused.trx" -Raw
    if ([int]$trx.TestRun.ResultSummary.Counters.passed -lt 1) { throw 'No passing tests' }
}
git diff --check
```

## Definition of Done

- Выполнены шаги только в пределах Code context. Соблюдены ограничения и заявленная граница API.
- AC-02 подтверждён указанным тестом с ненулевым числом проверок. Сборка и проверка формата проходят либо исходная ошибка записана отдельно.
- Для результата приложены фактические команды и наблюдения. Нет незаписанных допущений и скрытой работы.

## Self-containment check

Входом служит результат `EP-0047-US-0004-TK-0001-distance`. Граница изменения, ожидаемый результат и способ проверки приведены выше. Статус относится к плану. Реализация и приёмка не проводились.

## Реализация

Длина считается разностью интегралов от опорной позы, до применения следующего цикла. Учтены повторная отметка времени, дробная часть и исключение уже резервируемого рейса. Автоматическое отключение тяги добавляется отдельно.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0004 по разделу Tests. [Реестр](../../Execution.md).
