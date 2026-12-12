---
epic: EP-0050-scenario-content
story: EP-0050-US-0002-script-migration
ticket: EP-0050-US-0002-TK-0001-opening-hooks
title: "События вступления и связи с допросом"
stage: implemented
approval_kind: delegated-planning
layer: engine
depends_on: [EP-0050-US-0008-TK-0005-activate-demo]
files_touched: 7
serves: [AC-01, AC-02]
created: 2026-12-12T08:43:44Z
revision: 1
---

# События вступления и связи с допросом

## Why

[Управление прежними сюжетами из каталога сценария](../EP-0050-US-0002-script-migration.md). Перенести условия, переходы, цели и порядок прежних событий.

## Decisions

D. «Все диалоги и сценарные скрипты нужно перенести в папку сценария». По уникальным ресурсам — «да переносим. если они уникальные. подумай некоторые возможно можно будет переиспользовать». Время записи см. в [журнале эпика](../../Documentation.md).

## Assumptions

A. Правила эффектов остаются у Engine. Условия их вызова, фильтры, связи, цели и выбор следующего этапа принадлежат данным. Возможность отключить событие проверять на отдельной копии пакета.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/Dialogue/SimulationEngine.Dialogue.cs` | `src/DeepSpaceSaga.Engine/Dialogue/SimulationEngine.Dialogue.cs:12` · `private const string OpeningInterrogationDialogue = "dialogue.demo-opening-interrogation";` | Отвязать сюжетные выборы от строковых ID |
| `src/DeepSpaceSaga.Engine/SimulationEngine.DemoCampaign.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.DemoCampaign.cs:104` · `private void TickDemoCampaign(long gameTimeMs)` | Регистрация событий |
| `src/DeepSpaceSaga.Engine/SimulationEngine.OpeningInvestigation.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.OpeningInvestigation.cs:13` · `private static void ValidateSavedOpening(DemoCampaignData campaign, GameStateData world)` | Проверки по привязанному пакету |
| `src/DeepSpaceSaga.Engine/SimulationEngine.StoryFlow.cs` | Предлагаемый файл, создать к этому шагу или расширить результат предшественника | Типы обработчиков |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0050Us0002Tk0001OpeningHooksTests.cs` | Новый набор DeepSpaceSaga.Engine.Tests | альтернативный next и другой ID диалога проходят без изменения кода. Старый слот на допросе возвращает того же участника и доклад. |
| `src/DeepSpaceSaga.Engine/Content/StoryGraph.cs` | Существующий файл | Привязки вступления требуют валидации схемы и выбора позиции при создании и загрузке мира |
| `src/DeepSpaceSaga.Engine/SimulationEngine.cs` | Существующий файл | Привязки вступления требуют валидации схемы и выбора позиции при создании и загрузке мира |

Расширение до реализации. Привязки вступления требуют валидации схемы и выбора позиции при создании и загрузке мира.

## Public API after the change

Проектируемый контракт — Реестр действий enterAmbush, revealOutpost, recommendRefuel и условий openingPhase, hasCaptive. Аргументы включают ID определения, выбора, цели и участника по роли.

## Implementation steps

1. Выделить общие действия из веток идентификаторов и подключить к узлам. Перенести условия открытия в обработку событий.
2. Провал проверки доступности заправки оставляет игрока в исходной сцене прежнего Demo. Проверить старые слоты по соответствию установленным узлам.

## Out of scope

Изменение правил боя, экономики, общей проверки команд и добавление событий Авроры.

## Invariants

Активен ровно один сценарный контекст. Невалидный кандидат не меняет мир, язык, кэши или слоты. Без приватных зависимостей между сценариями. Engine применяет эффекты. Требования к авторитету состояния, валидации до замены сессии и повторам команд заданы в `DB/Documentation/01-Requirements/EngineRequirements.md:13–19,44–51`.

## Tests

Проект `DeepSpaceSaga.Engine.Tests`, новый набор `Ep0050Us0002Tk0001OpeningHooksTests`. Проверка `Ep0050Us0002Tk0001OpeningHooksTests.VerifyOpeningHooks` — альтернативный next и другой ID диалога проходят без изменения кода. Старый слот на допросе возвращает того же участника и доклад.

План после реализации истории из корня DSS. Для долгих наборов запускать по одному методу, лимит процесса 300000 мс с остановкой дерева. Проверить состав TRX и охват всех заявленных случаев.

```powershell
$r = 'D:/DeepSpaceSaga/artifacts/validation/ep-0050/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $r -ErrorAction Stop | Out-Null
$env:TEMP = $env:TMP = $env:DSS_VALIDATION_ROOT = $r
dotnet build tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj -m:1 -nr:false
if ($LASTEXITCODE) { throw 'build' }
dotnet format whitespace src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Engine/Dialogue/SimulationEngine.Dialogue.cs src/DeepSpaceSaga.Engine/SimulationEngine.DemoCampaign.cs src/DeepSpaceSaga.Engine/SimulationEngine.OpeningInvestigation.cs src/DeepSpaceSaga.Engine/SimulationEngine.StoryFlow.cs
if ($LASTEXITCODE) { throw 'format' }
dotnet format whitespace tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Engine.Tests/Ep0050Us0002Tk0001OpeningHooksTests.cs
if ($LASTEXITCODE) { throw 'format' }
foreach ($profile in @('false')) {
    $dir = Join-Path $r $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $p = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0050Us0002Tk0001OpeningHooksTests.','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx') -RedirectStandardOutput "$dir/test.log" -RedirectStandardError "$dir/test.err"
    if (!$p.WaitForExit(300000)) { $p.Kill($true); throw 'timeout' }
    if ($p.ExitCode) { throw 'test' }
    [xml]$trx = Get-Content -LiteralPath "$dir/focused.trx" -Raw
    if ([int]$trx.TestRun.ResultSummary.Counters.passed -lt 1) { throw 'No passing tests' }
}
git diff --check
```

## Definition of Done

- **AC-01.** Без изменения C# отключить один необязательный вызов и заменить следующий шаг у контрольной сцены. Эти изменения касаются только контрольного мира.
- **AC-02.** В штатном Demo подтвердить победу, резервную капсулу, допрос, заправку, работу, оба варианта вызова и развязку. Сохранение восстанавливает точную реплику и не дублирует эффект.

- Наблюдаемый вклад тикета подтверждён именованной проверкой выше. Смежные части тех же критериев сверены по карте истории при интеграции.
- Все шаги выполнены в пределах таблицы. Сборка, формат, целевой тест и diff проверены, исходные сбои выделены отдельно. Границы API и инварианты соблюдены, новых скрытых зависимостей нет.

## Self-containment check

Вход — EP-0050-US-0008-TK-0005-activate-demo. Результат — события вступления и связи с допросом. В таблице перечислены все разрешённые файлы, ожидаемый эффект указан в Tests. Статус относится только к плану.

## Реализация

Граф задаёт начальный разговор, выбор, пленного после закрытия результатов и рекомендацию станции. План до применения проверяет фазу и доступность заправки. Для слота до введения контекста позиция определяется по фазе и активной реплике. Проверены границы команды, idempotency и diff. Подключение Demo и проверка старого допроса в TK-0004/0005.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0002 по разделу Tests. [Реестр](../../Execution.md).
