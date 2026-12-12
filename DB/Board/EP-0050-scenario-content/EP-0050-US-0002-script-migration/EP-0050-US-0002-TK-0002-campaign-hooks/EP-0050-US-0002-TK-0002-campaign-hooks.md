---
epic: EP-0050-scenario-content
story: EP-0050-US-0002-script-migration
ticket: EP-0050-US-0002-TK-0002-campaign-hooks
title: "Задания, вызовы и завершение кампании"
stage: implemented
approval_kind: delegated-planning
layer: engine
depends_on: [EP-0050-US-0002-TK-0001-opening-hooks]
files_touched: 8
serves: [AC-01, AC-02, AC-03]
created: 2026-12-12T08:43:44Z
revision: 1
---

# Задания, вызовы и завершение кампании

## Why

[Управление прежними сюжетами из каталога сценария](../EP-0050-US-0002-script-migration.md). Перенести условия, переходы, цели и порядок прежних событий.

## Decisions

D. «Все диалоги и сценарные скрипты нужно перенести в папку сценария». По уникальным ресурсам — «да переносим. если они уникальные. подумай некоторые возможно можно будет переиспользовать». Время записи см. в [журнале эпика](../../Documentation.md).

## Assumptions

A. Правила эффектов остаются у Engine. Условия их вызова, фильтры, связи, цели и выбор следующего этапа принадлежат данным. Возможность отключить событие проверять на отдельной копии пакета.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.CampaignIntro.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.CampaignIntro.cs:13` · `private void TryStartCampaignBriefing()` | Переход к брифингу |
| `src/DeepSpaceSaga.Engine/SimulationEngine.OptionalStoryEvents.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.OptionalStoryEvents.cs:8` · `public sealed partial class SimulationEngine` | Условия радио |
| `src/DeepSpaceSaga.Engine/SimulationEngine.FirstStoryJob.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.FirstStoryJob.cs:8` · `public sealed partial class SimulationEngine` | Первый заказ |
| `src/DeepSpaceSaga.Engine/SimulationEngine.DangerousStoryJob.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.DangerousStoryJob.cs:6` · `public sealed partial class SimulationEngine` | Продолжение и исход |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0050Us0002Tk0002CampaignHooksTests.cs` | Новый набор DeepSpaceSaga.Engine.Tests | отключённый вызов отсутствует, принятый и отклонённый выбор сохраняется. Изменение перехода не затрагивает проверку доставки и исхода. |
| `src/DeepSpaceSaga.Engine/Content/StoryGraph.cs` | Существующий файл | Для запуска кампании и выбора по данным нужны строгие типы привязок и проверка ответа диалога |
| `src/DeepSpaceSaga.Engine/Content/CampaignHooks.cs` | Новый файл | Для запуска кампании и выбора по данным нужны строгие типы привязок и проверка ответа диалога |
| `src/DeepSpaceSaga.Engine/Dialogue/SimulationEngine.Dialogue.cs` | Существующий файл | Для запуска кампании и выбора по данным нужны строгие типы привязок и проверка ответа диалога |

Расширение до реализации. Для запуска кампании и выбора по данным нужны строгие типы привязок и проверка ответа диалога.

## Public API after the change

Проектируемый контракт — События questChanged, radio, stationVisited, encounterClosed. Аргументы перехода содержат questId, objectiveId, dialogueId и требуемый исход.

## Implementation steps

1. Читать условия брифинга и вызовов из привязки. Заменить привязанные к конкретной очередности проверки целей в обработчиках.
2. Передать подтверждённые факты выполнения и выбора, повтор не выдаёт вторую оплату и не меняет RNG.

## Out of scope

Изменение правил боя, экономики, общей проверки команд и добавление событий Авроры.

## Invariants

Активен ровно один сценарный контекст. Невалидный кандидат не меняет мир, язык, кэши или слоты. Без приватных зависимостей между сценариями. Engine применяет эффекты. Требования к авторитету состояния, валидации до замены сессии и повторам команд заданы в `DB/Documentation/01-Requirements/EngineRequirements.md:13–19,44–51`.

## Tests

Проект `DeepSpaceSaga.Engine.Tests`, новый набор `Ep0050Us0002Tk0002CampaignHooksTests`. Проверка `Ep0050Us0002Tk0002CampaignHooksTests.VerifyCampaignHooks` — отключённый вызов отсутствует, принятый и отклонённый выбор сохраняется. Изменение перехода не затрагивает проверку доставки и исхода.

План после реализации истории из корня DSS. Для долгих наборов запускать по одному методу, лимит процесса 300000 мс с остановкой дерева. Проверить состав TRX и охват всех заявленных случаев.

```powershell
$r = 'D:/DeepSpaceSaga/artifacts/validation/ep-0050/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $r -ErrorAction Stop | Out-Null
$env:TEMP = $env:TMP = $env:DSS_VALIDATION_ROOT = $r
dotnet build tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj -m:1 -nr:false
if ($LASTEXITCODE) { throw 'build' }
dotnet format whitespace src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Engine/SimulationEngine.CampaignIntro.cs src/DeepSpaceSaga.Engine/SimulationEngine.OptionalStoryEvents.cs src/DeepSpaceSaga.Engine/SimulationEngine.FirstStoryJob.cs src/DeepSpaceSaga.Engine/SimulationEngine.DangerousStoryJob.cs
if ($LASTEXITCODE) { throw 'format' }
dotnet format whitespace tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Engine.Tests/Ep0050Us0002Tk0002CampaignHooksTests.cs
if ($LASTEXITCODE) { throw 'format' }
foreach ($profile in @('false')) {
    $dir = Join-Path $r $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $p = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0050Us0002Tk0002CampaignHooksTests.','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx') -RedirectStandardOutput "$dir/test.log" -RedirectStandardError "$dir/test.err"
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
- **AC-03.** При стыковке и радиоконтакте действуют прежние ограничения. В сценарии без соответствующих узлов старые обработчики не запускают диалоги принудительно.

- Наблюдаемый вклад тикета подтверждён именованной проверкой выше. Смежные части тех же критериев сверены по карте истории при интеграции.
- Все шаги выполнены в пределах таблицы. Сборка, формат, целевой тест и diff проверены, исходные сбои выделены отдельно. Границы API и инварианты соблюдены, новых скрытых зависимостей нет.

## Self-containment check

Вход — EP-0050-US-0002-TK-0001-opening-hooks. Результат — задания, вызовы и завершение кампании. В таблице перечислены все разрешённые файлы, ожидаемый эффект указан в Tests. Статус относится только к плану.

## Реализация

Привязки кампании определяют триггеры брифинга, терминальные ответы, очерёдность заказов и разрешённые вызовы. Механика доставки, проверка продажи и оплата остались в Engine. Проверены diff и сохранение предпосылок при перестановке маршрутов. Фиксированный набор механик Demo сохраняет совместимость снимков.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0002 по разделу Tests. [Реестр](../../Execution.md).
