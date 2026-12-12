---
epic: EP-0050-scenario-content
story: EP-0050-US-0006-event-flow
ticket: EP-0050-US-0006-TK-0002-dispatch
title: "Атомарная обработка событий"
stage: implemented
approval_kind: delegated-planning
layer: engine
depends_on: [EP-0050-US-0006-TK-0001-flow-schema]
files_touched: 5
serves: [AC-01, AC-03]
created: 2026-12-12T08:43:42Z
revision: 1
---

# Атомарная обработка событий

## Why

[Переходы между сценами из данных](../EP-0050-US-0006-event-flow.md). Автор меняет порядок и условия истории в своём каталоге.

## Decisions

D. «Все диалоги и сценарные скрипты нужно перенести в папку сценария». По уникальным ресурсам — «да переносим. если они уникальные. подумай некоторые возможно можно будет переиспользовать». Время записи см. в [журнале эпика](../../Documentation.md).

## Assumptions

A. Граф реагирует на подтверждённые события. Узел с ожиданием допустим в цикле, автоматическая цепочка без ожидания обязана завершаться. Действия выбираются из закрытого реестра.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.StoryFlow.cs` | Предлагаемый файл, создать к этому шагу или расширить результат предшественника | Диспетчер и проверка применённых событий с отпечатками |
| `src/DeepSpaceSaga.Engine/SimulationEngine.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.cs:556` · `if (!startOpening) ValidateSavedOpening(restoredDemoCampaign, gs);` | Сохранение и старт |
| `src/DeepSpaceSaga.Engine/Dialogue/SimulationEngine.Dialogue.cs` | `src/DeepSpaceSaga.Engine/Dialogue/SimulationEngine.Dialogue.cs:112` · `private string? PrepareChoice(DialogueState active, DialogueChoice choice, long time, out Dialo` | Момент принятия ответа |
| `src/DeepSpaceSaga.Engine/Scenario/ScenarioContext.cs` | Предлагаемый файл, создать к этому шагу или расширить результат предшественника | Хранение идентичности и курсора |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0050Us0006Tk0002DispatchTests.cs` | Новый набор DeepSpaceSaga.Engine.Tests | повтор после загрузки, конфликт payload и недоступный второй эффект не меняют журнал и RNG. Смена next действует при новом запуске. |

## Public API after the change

Проектируемый контракт — internal DispatchStory(string eventId,string when,long expectedRevision) → applied, duplicate, rejected или waiting. Базовые when: start, choice, battleResolved, resultsClosed, tick, immediate. Действия: dialogue, objective, pause, finish.

## Implementation steps

1. Связать guard с подтверждёнными фактами мира. Сначала вычислить кандидат всех действий, проверить готовность, затем применить одним переходом вместе с новым курсором и идентификатором события.
2. Обрабатывать повтор до проверки устаревшей ревизии. Повтор с другим payload отклонить. Восстановление не запускает start повторно. Проверить соответствие курсора зарегистрированному узлу.

## Out of scope

Произвольное исполнение кода, редактор, изменение общих правил симуляции и конкретные эффекты диверсии.

## Invariants

Активен ровно один сценарный контекст. Невалидный кандидат не меняет мир, язык, кэши или слоты. Без приватных зависимостей между сценариями. Engine применяет эффекты. Требования к авторитету состояния, валидации до замены сессии и повторам команд заданы в `DB/Documentation/01-Requirements/EngineRequirements.md:13–19,44–51`.

## Tests

Проект `DeepSpaceSaga.Engine.Tests`, новый набор `Ep0050Us0006Tk0002DispatchTests`. Проверка `Ep0050Us0006Tk0002DispatchTests.VerifyDispatch` — повтор после загрузки, конфликт payload и недоступный второй эффект не меняют журнал и RNG. Смена next действует при новом запуске.

План после реализации истории из корня DSS. Для долгих наборов запускать по одному методу, лимит процесса 300000 мс с остановкой дерева. Проверить состав TRX и охват всех заявленных случаев.

```powershell
$r = 'D:/DeepSpaceSaga/artifacts/validation/ep-0050/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $r -ErrorAction Stop | Out-Null
$env:TEMP = $env:TMP = $env:DSS_VALIDATION_ROOT = $r
dotnet build tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj -m:1 -nr:false
if ($LASTEXITCODE) { throw 'build' }
dotnet format whitespace src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Engine/SimulationEngine.StoryFlow.cs src/DeepSpaceSaga.Engine/SimulationEngine.cs src/DeepSpaceSaga.Engine/Dialogue/SimulationEngine.Dialogue.cs src/DeepSpaceSaga.Engine/Scenario/ScenarioContext.cs
if ($LASTEXITCODE) { throw 'format' }
dotnet format whitespace tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Engine.Tests/Ep0050Us0006Tk0002DispatchTests.cs
if ($LASTEXITCODE) { throw 'format' }
foreach ($profile in @('false')) {
    $dir = Join-Path $r $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $p = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0050Us0006Tk0002DispatchTests.','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx') -RedirectStandardOutput "$dir/test.log" -RedirectStandardError "$dir/test.err"
    if (!$p.WaitForExit(300000)) { $p.Kill($true); throw 'timeout' }
    if ($p.ExitCode) { throw 'test' }
    [xml]$trx = Get-Content -LiteralPath "$dir/focused.trx" -Raw
    if ([int]$trx.TestRun.ResultSummary.Counters.passed -lt 1) { throw 'No passing tests' }
}
git diff --check
```

## Definition of Done

- **AC-01.** Для A после закрытия сцены открывается доклад, для B карта на паузе. Поменять next в A и повторить без пересборки. Отрицательный guard выбирает указанную альтернативу без частичного эффекта.
- **AC-03.** Один и тот же идентификатор события до и после Save/Load меняет состояние один раз. При ошибке второго действия первое не публикуется и курсор не сдвигается.

- Наблюдаемый вклад тикета подтверждён именованной проверкой выше. Смежные части тех же критериев сверены по карте истории при интеграции.
- Все шаги выполнены в пределах таблицы. Сборка, формат, целевой тест и diff проверены, исходные сбои выделены отдельно. Границы API и инварианты соблюдены, новых скрытых зависимостей нет.

## Self-containment check

Вход — EP-0050-US-0006-TK-0001-flow-schema. Результат — атомарная обработка событий. В таблице перечислены все разрешённые файлы, ожидаемый эффект указан в Tests. Статус относится только к плану.

## Реализация

Движок подготавливает переход с цепочкой immediate до изменения мира, проверяет доступность участника, условий, задания и единственного диалога. Подтверждённый переход сохраняет ID, SHA256 параметров, ревизию и курсор, повтор сверяется до проверки ревизии. Встроены старт и закрытие сцены.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0006 по разделу Tests. [Реестр](../../Execution.md).
