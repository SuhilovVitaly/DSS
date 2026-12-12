---
epic: EP-0050-scenario-content
story: EP-0050-US-0002-script-migration
ticket: EP-0050-US-0002-TK-0004-demo-graph
title: "Граф исходной кампании"
stage: implemented
approval_kind: delegated-planning
layer: content-data
depends_on: [EP-0050-US-0002-TK-0003-world-hooks]
files_touched: 4
serves: [AC-01, AC-02, AC-03]
created: 2026-12-12T08:43:44Z
revision: 1
---

# Граф исходной кампании

## Why

[Управление прежними сюжетами из каталога сценария](../EP-0050-US-0002-script-migration.md). Перенести условия, переходы, цели и порядок прежних событий.

## Decisions

D. «Все диалоги и сценарные скрипты нужно перенести в папку сценария». По уникальным ресурсам — «да переносим. если они уникальные. подумай некоторые возможно можно будет переиспользовать». Время записи см. в [журнале эпика](../../Documentation.md).

## Assumptions

A. Правила эффектов остаются у Engine. Условия их вызова, фильтры, связи, цели и выбор следующего этапа принадлежат данным. Возможность отключить событие проверять на отдельной копии пакета.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/Scenarios/Demo/Story/opening.json` | Предлагаемый файл, создать к этому шагу или расширить результат предшественника | Описание графа |
| `src/DeepSpaceSaga.Client/Scenarios/Demo/ScenarioContent.json` | Предлагаемый файл, создать к этому шагу или расширить результат предшественника | Вход и версия |
| `src/DeepSpaceSaga.Client/Scenarios/Demo/Quests/jobs.json` | Предлагаемый файл, создать к этому шагу или расширить результат предшественника | Согласование привязок |
| `tests/DeepSpaceSaga.Client.Tests/Ep0050Us0002Tk0004DemoGraphTests.cs` | Новый набор DeepSpaceSaga.Client.Tests | достижимость всех обязательных этапов, отсутствие ссылок на соседний каталог. Сравнить цепочки с EP-0043 и EP-0039. |

## Public API after the change

Проектируемый контракт — Demo/Story/opening.json — узлы от маяка до финала. Подключение story в ScenarioContent.json.

## Implementation steps

1. Задать реальные ID реплик, выборов и эффектов. Описать победу и прежнее поражение с уцелевшим носителем разными ветвями, сохранить основания старта, условия заправки, контрактов и вызовов.
2. Сопоставить каждое событие с источником из инвентаря, включая финал, диспетчера и контакт.

## Out of scope

Изменение правил боя, экономики, общей проверки команд и добавление событий Авроры.

## Invariants

Активен ровно один сценарный контекст. Невалидный кандидат не меняет мир, язык, кэши или слоты. Без приватных зависимостей между сценариями. Engine применяет эффекты. Требования к авторитету состояния, валидации до замены сессии и повторам команд заданы в `DB/Documentation/01-Requirements/EngineRequirements.md:13–19,44–51`.

## Tests

Проект `DeepSpaceSaga.Client.Tests`, новый набор `Ep0050Us0002Tk0004DemoGraphTests`. Проверка `Ep0050Us0002Tk0004DemoGraphTests.VerifyDemoGraph` — достижимость всех обязательных этапов, отсутствие ссылок на соседний каталог. Сравнить цепочки с EP-0043 и EP-0039.

План после реализации истории из корня DSS. Для долгих наборов запускать по одному методу, лимит процесса 300000 мс с остановкой дерева. Проверить состав TRX и охват всех заявленных случаев.

```powershell
$r = 'D:/DeepSpaceSaga/artifacts/validation/ep-0050/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $r -ErrorAction Stop | Out-Null
$env:TEMP = $env:TMP = $env:DSS_VALIDATION_ROOT = $r
dotnet build tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -m:1 -nr:false
if ($LASTEXITCODE) { throw 'build' }
dotnet format whitespace tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Client.Tests/Ep0050Us0002Tk0004DemoGraphTests.cs
if ($LASTEXITCODE) { throw 'format' }
foreach ($profile in @('false')) {
    $dir = Join-Path $r $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $p = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0050Us0002Tk0004DemoGraphTests.','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx') -RedirectStandardOutput "$dir/test.log" -RedirectStandardError "$dir/test.err"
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

Вход — EP-0050-US-0002-TK-0003-world-hooks. Результат — граф исходной кампании. В таблице перечислены все разрешённые файлы, ожидаемый эффект указан в Tests. Статус относится только к плану.

## Реализация

Подключены семь узлов вступления, развилка по фактическому пленному и флагу сохранённого носителя, диспетчер и контакт. Брифинг, очередь целей, вызовы и финальная реплика заданы в campaign. Сверены ссылки и существующие маршруты jobs.json, менять цены и маршруты не потребовалось.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0002 по разделу Tests. [Реестр](../../Execution.md).
