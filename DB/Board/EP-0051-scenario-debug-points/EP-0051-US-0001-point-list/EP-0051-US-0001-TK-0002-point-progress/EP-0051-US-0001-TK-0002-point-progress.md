---
epic: EP-0051-scenario-debug-points
story: EP-0051-US-0001-point-list
ticket: EP-0051-US-0001-TK-0002-point-progress
title: "Определение рубежа при обычной игре"
stage: implemented
approval_kind: delegated-planning
current_review: complete
layer: engine
depends_on: [EP-0051-US-0001-TK-0001-point-query]
files_touched: 3
serves: [AC-01, AC-03]
created: 2026-12-12T08:43:58Z
revision: 1
---

# Определение рубежа при обычной игре

## Why

Список, номера и отметка фактического положения нужны автору для переходов через DebugConsole. Результат тикета — определение рубежа при обычной игре. [История](../EP-0051-US-0001-point-list.md) · [Правила и таблица состояний](../../Documentation.md).

## Decisions

- «первый бой. я не хочу каждый раз его проходить. в сценарии должна быть команда некст для консоли которая доводит сценарий до новой точки. в нашем случае первый некст - все дроны врага уничтожены доступен 1 пленный. Эти точки сценария нужно продумать и хранить в сценарии»
- «бой да диалог нет»

Время записи в Board — 2026-12-12T08:43:58Z, UTC. Исходные решения и контекст ответов сохранены в журнале эпика.

## Assumptions

Список читает один срез состояния без ускорения часов, описывает прогресс с начала текущего мира и не зависит от истории ввода консоли. Все имена новых типов и методов ниже предложены для реализации. Предшествующие задачи — EP-0051-US-0001-TK-0001-point-query.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.ScenarioPoints.cs` | Планируется в EP-0051-US-0006-TK-0002-load-points | Под блокировкой мира сопоставить подтверждённый узел и фазу с рубежами по порядку, не вызывая продвижение мира. |
| `src/DeepSpaceSaga.Engine/Content/ScenarioPointCatalog.cs` | Планируется в EP-0051-US-0006-TK-0001-point-schema | Проверять отображение узлов и различать точное достижение, движение после рубежа и завершение. |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0051Us0001Tk0002Tests.cs` | Новый тест в DeepSpaceSaga.Engine.Tests | Проверить ProgressWithoutMutation для AC-01, AC-03. |

## Public API after the change

`ScenarioPointList SimulationEngine.ListScenarioPoints()` по контракту TK-0001. Перед победой LastReached=null и Next=1. Движение между 4 и 5 даёт 4/5. Внутри второй реплики допроса LastReached=2, Next=3, команда перехода всё ещё запрещена. Для этапов 6 и 7 читать один узел rescued и подтверждённый факт первого входа в радиус. Уход из зоны после 7 не возвращает 6. После загрузки список показывает последнее достигнутое положение. До появления реального пролога проверить на двух фазах контрольной истории.

## Implementation steps

1. **SimulationEngine.ScenarioPoints.cs** — Под блокировкой мира сопоставить подтверждённый узел и фазу с рубежами по порядку, не вызывая продвижение мира.
2. **ScenarioPointCatalog.cs** — Проверять отображение узлов и различать точное достижение, движение после рубежа и завершение.
3. Добавить `Ep0051Us0001Tk0002Tests.ProgressWithoutMutation` в `tests/DeepSpaceSaga.Engine.Tests/Ep0051Us0001Tk0002Tests.cs` и проверить границу этого слоя согласно сценарию ниже.

## Out of scope

Без выполнения переходов, создания слотов и игровых кнопок. Не расширять изменения на другие слои и не менять штатное поведение прежнего Demo.

## Invariants

Чтение не двигает мир и не открывает пользовательские данные другого сценария. Повтор команды безопасен. Правила владения и повторов — `DB/Documentation/01-Requirements/EngineRequirements.md:13–19,44–51`. Условия сохранения — `DB/Documentation/01-Requirements/EngineRequirements.md:148–152`.

## Tests

Проект `DeepSpaceSaga.Engine.Tests`. Именованная проверка `Ep0051Us0001Tk0002Tests.ProgressWithoutMutation`. Воспроизвести обычный прогресс до, на и между рубежами, в диалоге и после финала. Сравнить время, RNG, revision и инвентарь до и после двух чтений на паузе.

Связанные критерии истории проверяются в части результата этого слоя. Полная проверка выполняется на собранной истории.

- **AC-01** До старта, точно на рубеже, между двумя рубежами, в открытом диалоге и после финала положение совпадает с подтверждённой фазой Engine. До первой точки указан номер 1 как следующий, после последней следующего номера нет.
- **AC-03** Повторный запрос в диалоге или при смене мира не меняет время, RNG и сохранения. Запоздалый ответ другой сессии не показывает чужой список. В публичной сборке нет регистрации или выполнения команды.

План запуска из корня DSS после реализации истории. Изолировать профиль и данные теста в каталоге запуска. Лимит дерева процесса 300000 мс. Окно игры не запускать.

```powershell
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0051/0001-0002-' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
dotnet build src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj -c Release -m:1 -nr:false
if ($LASTEXITCODE) { throw 'Build failed' }
dotnet format tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj --verify-no-changes --include tests/DeepSpaceSaga.Engine.Tests/Ep0051Us0001Tk0002Tests.cs
if ($LASTEXITCODE) { throw 'Test format failed' }
dotnet format src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj --verify-no-changes --include src/DeepSpaceSaga.Engine/SimulationEngine.ScenarioPoints.cs src/DeepSpaceSaga.Engine/Content/ScenarioPointCatalog.cs
if ($LASTEXITCODE) { throw 'Format failed' }
foreach ($profile in @('false')) {
    $dir = Join-Path $run $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $test = Start-Process -FilePath dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj','-c','Release','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0051Us0001Tk0002Tests.ProgressWithoutMutation','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx')
    if (-not $test.WaitForExit(300000)) { $test.Kill($true); throw 'Timeout' }
    if ($test.ExitCode) { throw 'Tests failed' }
    [xml]$trx = Get-Content -LiteralPath (Join-Path $dir 'focused.trx') -Raw
    if ([int]$trx.TestRun.ResultSummary.Counters.passed -lt 1) { throw 'Missing focused evidence' }
}
git diff --check HEAD -- src/DeepSpaceSaga.Engine/SimulationEngine.ScenarioPoints.cs src/DeepSpaceSaga.Engine/Content/ScenarioPointCatalog.cs tests/DeepSpaceSaga.Engine.Tests/Ep0051Us0001Tk0002Tests.cs
```

## Definition of Done

- Результат шагов воспроизводим в указанных файлах. Все AC-01, AC-03 имеют именованную проверку в границах этого слоя.
- Проходят профильные тесты, сборка, форматирование и проверка diff. Исходные сбои при наличии зафиксированы отдельно с командами и результатами.
- Соблюдены контракт, зависимости и границы. Нет скрытого объёма или незаписанных допущений. Игровая приёмка владельцем учитывается отдельно.

## Self-containment check

Вход — EP-0051-US-0001-TK-0001-point-query и условия выше. Разрешено 3 файлов, один слой `engine`. Ожидаемое поведение и способ проверки записаны в Tests. Изменения других слоёв распределены в карте истории.

## Реализация

Проекция под блокировкой использует курсор, фазу результатов и факт прибытия. Повторное чтение сверяет сериализованный мир. Фазы Aurora проверяются с US-0005.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0001 по разделу Tests. [Реестр](../../Execution.md).
