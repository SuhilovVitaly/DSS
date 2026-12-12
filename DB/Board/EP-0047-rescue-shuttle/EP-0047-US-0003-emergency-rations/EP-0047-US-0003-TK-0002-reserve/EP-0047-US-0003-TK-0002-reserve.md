---
epic: EP-0047-rescue-shuttle
story: EP-0047-US-0003-emergency-rations
ticket: EP-0047-US-0003-TK-0002-reserve
title: "Питание из аварийной укладки"
stage: implemented
approval_kind: delegated-planning
layer: engine
depends_on: [EP-0047-US-0003-TK-0001-supplies]
files_touched: 5
serves: [AC-02]
created: 2026-12-12T08:41:28Z
revision: 1
---

# Питание из аварийной укладки

## Why

[Аварийное питание без потери грузового места](../EP-0047-US-0003-emergency-rations.md) · **AC-02**. Выдаётся ровно 12 пайков. Через 12 календарных часов от нулевой отметки у капитана остаётся 11, при наличии пассажира 10. Сохранение у границы и повторный снимок не вызывают второе списание.

## Decisions

«12 пайков в отдельном аварийном запасе. Оба грузовых контейнера полностью свободны, потребуется новое правило хранения.» (запись UTC 2026-12-12T08:41:28Z).

## Assumptions

A-3. Аварийную укладку расходовать до обычных пайков, чтобы не продавать и не оценивать её как торговый груз. Календарная граница 12 часов общая для мира. В рейсе проверять границы интервала (начало, конец].

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/Scenario/ScenarioData.cs` | `src/DeepSpaceSaga.Engine/Scenario/ScenarioData.cs:352` `[property: JsonPropertyName("shipClassId")] string? ShipClassId = null,` | В SpaceObjectData ввести необязательное поле emergencyRations. |
| `src/DeepSpaceSaga.Engine/SimulationEngine.RescueShuttle.cs` | Проектируется в EP-0047-US-0001-TK-0002-factory | При создании выдать 12 вне грузовых модулей. |
| `src/DeepSpaceSaga.Engine/SimulationEngine.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.cs:4190` `string? ShipClassId = null);` | Связать поле runtime с чтением, сохранением и AuthoritativeSnapshot. |
| `src/DeepSpaceSaga.Engine/SimulationEngine.EconomyTime.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.EconomyTime.cs:141` `private void ConsumeScheduledRations(long time)` | Потреблять аварийный запас раньше товарных пайков для каждого человека на борту. |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0047Us0003Tk0002Tests.cs` | Новый тест | `ConsumesReserveOnce` |

## Public API after the change

JSON SpaceObjectData.emergencyRations, int?. Создание отдельно от загрузки. Публиковать RescueShuttleSnapshot только для активного шаттла.

## Implementation steps

1. `Scenario/ScenarioData.cs` — В SpaceObjectData ввести необязательное поле emergencyRations. Для шаттла требовать целое 0…12, у других классов только отсутствие.
2. `SimulationEngine.RescueShuttle.cs` — При создании выдать 12 вне грузовых модулей. Обеспечить валидацию и подготовить проекцию US-0003-TK-0001 по классу и ShipId. До US-0004 показывать дальность по текущему целому остатку.
3. `SimulationEngine.cs` — Связать поле runtime с чтением, сохранением и AuthoritativeSnapshot. Слот без поля у старых классов оставить без изменений.
4. `SimulationEngine.EconomyTime.cs` — Потреблять аварийный запас раньше товарных пайков для каждого человека на борту. После исчерпания использовать существующий алгоритм дефицита. Не проводить аварийные пайки через торговый учёт.

## Out of scope

Без пополнения аварийной укладки, смерти от голода и изменения тарифов. Изменения за пределами таблицы исключены.

## Invariants

Запас нельзя продать, выгрузить или превратить в товар. В расчёте места и питания один человек учитывается один раз. Сохранить правила движка [DB/Documentation/01-Requirements/EngineRequirements.md:21–38, 82–86](../../../../Documentation/01-Requirements/EngineRequirements.md).

## Tests

План · `DeepSpaceSaga.Engine.Tests` · `Ep0047Us0003Tk0002Tests.ConsumesReserveOnce`. Проверить 43 199 999 и 43 200 000 календарных мс, паузу и Save/Load с обеих сторон. Через 300 000 000 мс от нуля у капитана 6, грузовой лимит 1000 кг. 13 и −1 отклонить до публикации. Проверку посадки завершает следующий тикет.

Из корня DSS. Каждый тестовый процесс ограничить 300000 мс с остановкой дерева. Сборка и форматирование относятся к указанному проекту и его зависимостям. Выполнять при реализации в рамках проверок истории.

```powershell
$r = 'D:/DeepSpaceSaga/artifacts/validation/ep-0047/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $r -ErrorAction Stop | Out-Null
$env:TEMP = $env:TMP = $env:DSS_VALIDATION_ROOT = $r
dotnet build tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj -m:1 -nr:false
if ($LASTEXITCODE) { throw 'build' }
dotnet format whitespace src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Engine/Scenario/ScenarioData.cs src/DeepSpaceSaga.Engine/SimulationEngine.RescueShuttle.cs src/DeepSpaceSaga.Engine/SimulationEngine.cs src/DeepSpaceSaga.Engine/SimulationEngine.EconomyTime.cs
if ($LASTEXITCODE) { throw 'format' }
dotnet format whitespace tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Engine.Tests/Ep0047Us0003Tk0002Tests.cs
if ($LASTEXITCODE) { throw 'format' }
foreach ($profile in @('false')) {
    $dir = Join-Path $r $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $p = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0047Us0003Tk0002Tests.ConsumesReserveOnce','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx') -RedirectStandardOutput "$dir/test.log" -RedirectStandardError "$dir/test.err"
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

Входом служит результат `EP-0047-US-0003-TK-0001-supplies`. Граница изменения, ожидаемый результат и способ проверки приведены выше. Статус относится к плану. Реализация и приёмка не проводились.

## Реализация

Запас хранится в объекте корабля и расходуется на общей границе питания до товарных пайков. В торговом балансе и вместимости не участвует. До US-0004 топливо в проекции целое.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0003 по разделу Tests. [Реестр](../../Execution.md).
