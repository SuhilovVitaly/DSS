---
epic: EP-0051-scenario-debug-points
story: EP-0051-US-0005-aurora-points
ticket: EP-0051-US-0005-TK-0002-story-replay
title: "Допрос, доклад и диверсия с выбранным пленным"
stage: implemented
approval_kind: delegated-planning
current_review: complete
layer: engine
depends_on: [EP-0051-US-0005-TK-0001-aurora-data]
files_touched: 4
serves: [AC-01, AC-02]
created: 2026-12-12T08:43:58Z
revision: 1
---

# Допрос, доклад и диверсия с выбранным пленным

## Why

Сравнить каждую из семи точек с допустимым состоянием пролога в рабочей поставке. Результат тикета — допрос, доклад и диверсия с выбранным пленным. [История](../EP-0051-US-0005-aurora-points.md) · [Правила и таблица состояний](../../Documentation.md).

## Decisions

- «Любого одного из выживших. Все пилоты в этой засаде — андроиды, сцена учитывает выбор.»
- «12 пайков в отдельном аварийном запасе. Оба грузовых контейнера полностью свободны, потребуется новое правило хранения.»
- «По пройденному пути, включая манёвры. Топлива хватает с запасом на прямой маршрут, при долгом отклонении можно остаться без тяги.»
- «При передаче шаттла сохранить отдельную точку «После спасения». По выбору игрока повторить полёт с неё.»
- «это все. выполняй. разве что измени грузоподъемность шатла на 1 тонну двумя контейнерами по 500 кг»

Время записи в Board — 2026-12-12T08:43:58Z, UTC. Исходные решения и контекст ответов сохранены в журнале эпика.

## Assumptions

Контрольный маршрут использует заранее заданный прямой курс. Сопоставление обычной победы с эталоном проверяет структуру и инварианты, без требования повторить случайный урон. Все имена новых типов и методов ниже предложены для реализации. Предшествующие задачи — EP-0051-US-0005-TK-0001-aurora-data.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/ScenarioPointReplay.cs` | Планируется в EP-0051-US-0003-TK-0001-replay-number | Реализовать операции захвата, переходов по диалогам и продвижения движения до порога через действующие механики EP-0049. Остановить внутреннее воспроизведение перед первым кадром цели. |
| `src/DeepSpaceSaga.Engine/SimulationEngine.ScenarioPoints.cs` | Планируется в EP-0051-US-0004-TK-0001-fixed-victory | При next из результатов сохранять уже захваченного андроида, подтверждённые потери и добычу. Если доступно несколько кандидатов без выбора, вернуть «Сначала арестуйте одного андроида». При единственном допустим автоматический захват. |
| `src/DeepSpaceSaga.Engine/ScenarioPointStoryActions.cs` | Новый файл | Привязать обязательные переходы к сценарным действиям, проверять положение после каждого шага, не выдавать повторно награды, координаты и шаттл. |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0051Us0005Tk0002Tests.cs` | Новый тест в DeepSpaceSaga.Engine.Tests | Проверить ChosenPrisonerAndScene для AC-01, AC-02. |

## Public API after the change

`capture {source}`, `dialogue {choiceId}`, `advanceMotion {targetMovingMs}` — разрешённые операции v1. `next` из 4 добирает только остаток до 2500 мс фактического движения. `next N` восстанавливает от начального seed и последовательности 1…N. Пропуск реплик внутри частного воспроизведения не разрешает команду из открытого диалога.

## Implementation steps

1. **ScenarioPointReplay.cs** — Реализовать операции захвата, переходов по диалогам и продвижения движения до порога через действующие механики EP-0049. Остановить внутреннее воспроизведение перед первым кадром цели.
2. **SimulationEngine.ScenarioPoints.cs** — При next из результатов сохранять уже захваченного андроида, подтверждённые потери и добычу. Если доступно несколько кандидатов без выбора, вернуть «Сначала арестуйте одного андроида». При единственном допустим автоматический захват.
3. **ScenarioPointStoryActions.cs** — Привязать обязательные переходы к сценарным действиям, проверять положение после каждого шага, не выдавать повторно награды, координаты и шаттл.
4. Добавить `Ep0051Us0005Tk0002Tests.ChosenPrisonerAndScene` в `tests/DeepSpaceSaga.Engine.Tests/Ep0051Us0005Tk0002Tests.cs` и проверить границу этого слоя согласно сценарию ниже.

## Out of scope

Без новых заданий, автоматической стыковки и отладочного контента в публичной сборке. Не расширять изменения на другие слои и не менять штатное поведение прежнего Demo.

## Invariants

Сравнивать не только видимый кадр, но и сохранённые факты, следующий допустимый приказ и отсутствие повторных эффектов. Правила владения и повторов — `DB/Documentation/01-Requirements/EngineRequirements.md:13–19,44–51`. Условия сохранения — `DB/Documentation/01-Requirements/EngineRequirements.md:148–152`.

## Tests

Проект `DeepSpaceSaga.Engine.Tests`. Именованная проверка `Ep0051Us0005Tk0002Tests.ChosenPrisonerAndScene`. Сравнить два возможных выбора при обычной победе и отказ при неоднозначности. Сверить ID и портрет в 2 и 5. Проверить 4 с ненулевым счётчиком, открытие кадра 5, переход 6 → 1 → 6. Ни старых потерь, ни повторных выплат.

Связанные критерии истории проверяются в части результата этого слоя. Полная проверка выполняется на собранной истории.

- **AC-01** В чистой рабочей сборке Aurora даёт ровно 7 точек, Demo — пустой список. Для 1…7 подтверждены состояние по таблице эпика, корректная локализация, повторная загрузка и ближайшее доступное действие.
- **AC-02** Пройти 4 → 5, дочитать сцену до 6, вернуться 6 → 1, перейти 1 → 7 и 7 → 6. Точки 2 и 3 читает игрок. Ветвь с другим пленником сохраняет его при next, next N возвращает эталон. Проверить также 6 → 1 → 6 без повторных эффектов.

План запуска из корня DSS после реализации истории. Изолировать профиль и данные теста в каталоге запуска. Лимит дерева процесса 300000 мс. Окно игры не запускать.

```powershell
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0051/0005-0002-' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
dotnet build src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj -c Release -m:1 -nr:false
if ($LASTEXITCODE) { throw 'Build failed' }
dotnet format tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj --verify-no-changes --include tests/DeepSpaceSaga.Engine.Tests/Ep0051Us0005Tk0002Tests.cs
if ($LASTEXITCODE) { throw 'Test format failed' }
dotnet format src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj --verify-no-changes --include src/DeepSpaceSaga.Engine/ScenarioPointReplay.cs src/DeepSpaceSaga.Engine/SimulationEngine.ScenarioPoints.cs src/DeepSpaceSaga.Engine/ScenarioPointStoryActions.cs
if ($LASTEXITCODE) { throw 'Format failed' }
foreach ($profile in @('false')) {
    $dir = Join-Path $run $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $test = Start-Process -FilePath dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj','-c','Release','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0051Us0005Tk0002Tests.ChosenPrisonerAndScene','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx')
    if (-not $test.WaitForExit(300000)) { $test.Kill($true); throw 'Timeout' }
    if ($test.ExitCode) { throw 'Tests failed' }
    [xml]$trx = Get-Content -LiteralPath (Join-Path $dir 'focused.trx') -Raw
    if ([int]$trx.TestRun.ResultSummary.Counters.passed -lt 1) { throw 'Missing focused evidence' }
}
git diff --check HEAD -- src/DeepSpaceSaga.Engine/ScenarioPointReplay.cs src/DeepSpaceSaga.Engine/SimulationEngine.ScenarioPoints.cs src/DeepSpaceSaga.Engine/ScenarioPointStoryActions.cs tests/DeepSpaceSaga.Engine.Tests/Ep0051Us0005Tk0002Tests.cs
```

## Definition of Done

- Результат шагов воспроизводим в указанных файлах. Все AC-01, AC-02 имеют именованную проверку в границах этого слоя.
- Проходят профильные тесты, сборка, форматирование и проверка diff. Исходные сбои при наличии зафиксированы отдельно с командами и результатами.
- Соблюдены контракт, зависимости и границы. Нет скрытого объёма или незаписанных допущений. Игровая приёмка владельцем учитывается отдельно.

## Self-containment check

Вход — EP-0051-US-0005-TK-0001-aurora-data и условия выше. Разрешено 4 файлов, один слой `engine`. Ожидаемое поведение и способ проверки записаны в Tests. Изменения других слоёв распределены в карте истории.

## Реализация

При одном кандидате штатный арест, при нескольких — ручной выбор. Закрытие результатов, реплики и остаток движения используют действующие правила сценария.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0005 по разделу Tests. [Реестр](../../Execution.md).
