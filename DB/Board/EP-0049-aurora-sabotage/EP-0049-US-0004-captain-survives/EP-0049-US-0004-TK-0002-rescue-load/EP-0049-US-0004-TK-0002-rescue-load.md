---
epic: EP-0049-aurora-sabotage
story: EP-0049-US-0004-captain-survives
ticket: EP-0049-US-0004-TK-0002-rescue-load
title: "Восстановить состояние без живого пленника"
stage: implemented
approval_kind: delegated-planning
layer: engine
depends_on: [EP-0049-US-0004-TK-0001-swap-ship]
files_touched: 9
serves: [AC-01, AC-02, AC-03]
created: 2026-12-12T08:43:25Z
revision: 1
---

# Восстановить состояние без живого пленника

## Why

После подтверждения последней реплики передать управление шаттлом в районе катастрофы без ложного поражения. [История](../EP-0049-US-0004-captain-survives.md).

## Decisions

- D-12 · «Сразу после взрыва. Капитан получает управление шаттлом и цель долететь до базы.» Исходный журнал EP-0049, повторно зафиксировано 2026-12-12T08:43:25Z.

## Assumptions

A-4 · Движок собирает кандидат целиком до единственной публикации. События боя и катастрофы имеют разные ключи. Новое судно имеет другой ObjectId, начальный курс и скорость определяются EP-0048. Отложенная цель остаётся в журнале.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.OpeningInvestigation.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.OpeningInvestigation.cs:13` проверка фазы, координат и участника при загрузке | Для rescued требовать согласованный факт катастрофы, новый корабль и разведданные без живого собеседника. Проверять только стартовые значения при передаче, разрешать последующий расход и перемещение. |
| `src/DeepSpaceSaga.Engine/SimulationEngine.BattleLootLifecycle.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.BattleLootLifecycle.cs:32` OpeningPrisoner выбирает первого пленного боя | Отделить закрытую запись старого боя от активной добычи. Не требовать действующего старого судна для исторического факта, сохранить строгую проверку до эвакуации. |
| `src/DeepSpaceSaga.Engine/SimulationEngine.AuroraOpening.cs` | Планируемый файл или результат предшествующего тикета | После escape выполнить handOverShuttle ровно один раз по scenarioId, campaignRunId, BattleId, revision. Перенести цель, завершить диалог и выдать rescued. |
| `src/DeepSpaceSaga.Engine/SimulationEngine.DemoCampaign.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.DemoCampaign.cs:107` TickDemoCampaign открывает диалоги | Не запускать старые задания, выдачи и допрос после спасения. Не проецировать устаревшие активные результаты. |
| `tests/DeepSpaceSaga.Engine.Tests/Aurora/Ep0049Us0004Tk0002Tests.cs` | Новый тест в DeepSpaceSaga.Engine.Tests | `Ep0049Us0004Tk0002Tests.LoadAfterTransfer` — Загрузить на первом и последнем кадре, сразу после передачи и в полёте с расходом. Повтор команды не перезаполняет бак. Несовместимый объект, второй капитан или незакрытая добыча отклоняются до замены. |
| `src/DeepSpaceSaga.Engine/Content/StoryGraph.cs` | Существующий файл | Схема и исполнение нового действия принадлежат графу. Измерители EP-0048 должны начинаться с подтверждённой передачи. |
| `src/DeepSpaceSaga.Engine/SimulationEngine.StoryFlow.cs` | Существующий файл | Схема и исполнение нового действия принадлежат графу. Измерители EP-0048 должны начинаться с подтверждённой передачи. |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0048Us0003Tk0003FlightClockTests.cs` | Существующий файл | Схема и исполнение нового действия принадлежат графу. Измерители EP-0048 должны начинаться с подтверждённой передачи. |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0048Us0003Tk0004MeasureTests.cs` | Существующий файл | Схема и исполнение нового действия принадлежат графу. Измерители EP-0048 должны начинаться с подтверждённой передачи. |

Расширение до реализации. Схема и исполнение нового действия принадлежат графу. Измерители EP-0048 должны начинаться с подтверждённой передачи..

## Public API after the change

Предлагаемый контракт или граница изменения. EP-0050, when=evacuationConfirmed → type=handOverShuttle args={stationId:"SPC-0002"}. Aurora.Phase=rescued, Terminal=false, CaptiveId=null, FrameId=null.

## Implementation steps

1. Для rescued требовать согласованный факт катастрофы, новый корабль и разведданные без живого собеседника. Проверять только стартовые значения при передаче, разрешать последующий расход и перемещение.
2. Отделить закрытую запись старого боя от активной добычи. Не требовать действующего старого судна для исторического факта, сохранить строгую проверку до эвакуации.
3. После escape выполнить handOverShuttle ровно один раз по scenarioId, campaignRunId, BattleId, revision. Перенести цель, завершить диалог и выдать rescued.
4. Не запускать старые задания, выдачи и допрос после спасения. Не проецировать устаревшие активные результаты.
5. Проверить `Ep0049Us0004Tk0002Tests.LoadAfterTransfer` по случаям ниже.

## Out of scope

Экономика после прибытия, назначение следующего экипажа, распространение спасения на прочие бои. Изменения вне указанного слоя и таблицы исключены.

## Invariants

Ограничить новые правила сценарием aurora в рабочей сборке. Хранить состояние в Engine, не применять эффект повторно при доставке команды или загрузке. Проверять кандидата до замены мира (`DB/Documentation/01-Requirements/EngineRequirements.md:13–19,43–51,150–152`).

## Tests

План для `DeepSpaceSaga.Engine.Tests` из корня DSS. Новый тест `Ep0049Us0004Tk0002Tests.LoadAfterTransfer` — Загрузить на первом и последнем кадре, сразу после передачи и в полёте с расходом. Повтор команды не перезаполняет бак. Несовместимый объект, второй капитан или незакрытая добыча отклоняются до замены.

Запускать по завершении истории с внешним ограничением дерева каждого тестового процесса 300000 мс. При таймауте остановить дерево, записать ошибку. Проверить формат затронутых файлов C# в соответствующем проекте. Тесты и сборка при планировании не выполнялись.

```powershell
$r = 'D:/DeepSpaceSaga/artifacts/validation/ep-0049/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $r -ErrorAction Stop | Out-Null
$env:TEMP = $env:TMP = $env:DSS_VALIDATION_ROOT = $r
dotnet build tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj -m:1 -nr:false
if ($LASTEXITCODE) { throw 'build' }
dotnet format whitespace src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Engine/SimulationEngine.OpeningInvestigation.cs src/DeepSpaceSaga.Engine/SimulationEngine.BattleLootLifecycle.cs src/DeepSpaceSaga.Engine/SimulationEngine.AuroraOpening.cs src/DeepSpaceSaga.Engine/SimulationEngine.DemoCampaign.cs
if ($LASTEXITCODE) { throw 'format' }
dotnet format whitespace tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Engine.Tests/Aurora/Ep0049Us0004Tk0002Tests.cs
if ($LASTEXITCODE) { throw 'format' }
foreach ($profile in @('false')) {
    $dir = Join-Path $r $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $p = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0049Us0004Tk0002Tests.LoadAfterTransfer','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx') -RedirectStandardOutput "$dir/test.log" -RedirectStandardError "$dir/test.err"
    if (!$p.WaitForExit(300000)) { $p.Kill($true); throw 'timeout' }
    if ($p.ExitCode) { throw 'test' }
    [xml]$trx = Get-Content -LiteralPath "$dir/focused.trx" -Raw
    if ([int]$trx.TestRun.ResultSummary.Counters.passed -lt 1) { throw 'No passing tests' }
}
git diff --check
```

## Definition of Done

- **AC-01** После escape ровно один новый корабль под управлением игрока в точке события, старый недоступен. Нет экрана поражения или нового доклада. Переносится прежний капитан, деньги равны нулю, остальные потери зарегистрированы однократно.
- **AC-02** Одно свободное кресло, два пустых контейнера по 500 кг, 12 отдельных пайков, 125 кг топлива. Камера и первый приказ относятся к шаттлу. Старые команды не затрагивают его. Маркер станции остаётся единственной основной целью.
- **AC-03** Загрузка перед финальным выбором, после него и повтор команды не дублируют потери, запасы или корабль. Обычная гибель носителя не открывает спасение. В штатном контрольном полёте первый вход в зону наступает за 40 с на 100×, при отклонении носителя сохраняется достижимость.

- Вклад тикета проверен указанным тестом. Для совместных критериев целое проверяется по карте истории.
- Все шаги, границы файлов, контракт и инварианты соблюдены. Сборка и проверка формата прошли либо исходное падение выделено отдельно. Проверки, фактический diff и допущения отражены в Board.

## Self-containment check

Входы — `EP-0049-US-0004-TK-0001-swap-ship`. Состав работы задан таблицей файлов, проверяемый результат — `Ep0049Us0004Tk0002Tests.LoadAfterTransfer`. При расхождении поставленного контракта и плана сначала синхронизировать карточку с фактическим владельцем.

## Реализация

Действие handOverShuttle замыкает граф. Проверяем происхождение по истории победы, run, ревизии, экипажу и цели. Старые тесты длительности теперь используют штатную передачу.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0004 по разделу Tests. [Реестр](../../Execution.md).
