---
epic: EP-0050-scenario-content
story: EP-0050-US-0006-event-flow
ticket: EP-0050-US-0006-TK-0001-flow-schema
title: "Схема узлов и статические проверки"
stage: implemented
approval_kind: delegated-planning
layer: engine
depends_on: [EP-0050-US-0005-TK-0004-continue-owner]
files_touched: 4
serves: [AC-01, AC-02]
created: 2026-12-12T08:43:42Z
revision: 1
---

# Схема узлов и статические проверки

## Why

[Переходы между сценами из данных](../EP-0050-US-0006-event-flow.md). Автор меняет порядок и условия истории в своём каталоге.

## Decisions

D. «Все диалоги и сценарные скрипты нужно перенести в папку сценария». По уникальным ресурсам — «да переносим. если они уникальные. подумай некоторые возможно можно будет переиспользовать». Время записи см. в [журнале эпика](../../Documentation.md).

## Assumptions

A. Граф реагирует на подтверждённые события. Узел с ожиданием допустим в цикле, автоматическая цепочка без ожидания обязана завершаться. Действия выбираются из закрытого реестра.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/Content/StoryGraph.cs` | Предлагаемый файл, создать к этому шагу или расширить результат предшественника | Схема и статическая проверка |
| `src/DeepSpaceSaga.Engine/Content/ScenarioContent.cs` | Предлагаемый файл, создать к этому шагу или расширить результат предшественника | Читать и связывать story |
| `src/DeepSpaceSaga.Engine/Content/EngineContentLoader.cs` | `src/DeepSpaceSaga.Engine/Content/EngineContentLoader.cs:14` · `new DebugTuningState(LoadRegistryFromSettingsFile(settingsPath, out _, out _)).Snapshot;` | Вызвать проверку до старта |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0050Us0006Tk0001FlowSchemaTests.cs` | Новый набор DeepSpaceSaga.Engine.Tests | два варианта перехода, неверный guard, кольцо immediate, отсутствующая цель, недостижимый узел, ожидание выбора в цикле. |

## Public API after the change

Проектируемый контракт — Story/*.json {entry,nodes:[{id,when,guard?:{type,args},actions:[{type,args}],next?,onFailure?,optional?}]}. when — имя события. Ссылки next/onFailure ведут на id.

## Implementation steps

1. Проверить вход, уникальность и связи с локальным каталогом. Валидировать аргументы по реестру, запретить скрытую загрузку кода.
2. Обходом от входа проверить обязательные узлы, отвергнуть циклы из одних immediate, разрешить ожидание внешнего события.

## Out of scope

Произвольное исполнение кода, редактор, изменение общих правил симуляции и конкретные эффекты диверсии.

## Invariants

Активен ровно один сценарный контекст. Невалидный кандидат не меняет мир, язык, кэши или слоты. Без приватных зависимостей между сценариями. Engine применяет эффекты. Требования к авторитету состояния, валидации до замены сессии и повторам команд заданы в `DB/Documentation/01-Requirements/EngineRequirements.md:13–19,44–51`.

## Tests

Проект `DeepSpaceSaga.Engine.Tests`, новый набор `Ep0050Us0006Tk0001FlowSchemaTests`. Проверка `Ep0050Us0006Tk0001FlowSchemaTests.VerifyFlowSchema` — два варианта перехода, неверный guard, кольцо immediate, отсутствующая цель, недостижимый узел, ожидание выбора в цикле.

План после реализации истории из корня DSS. Для долгих наборов запускать по одному методу, лимит процесса 300000 мс с остановкой дерева. Проверить состав TRX и охват всех заявленных случаев.

```powershell
$r = 'D:/DeepSpaceSaga/artifacts/validation/ep-0050/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $r -ErrorAction Stop | Out-Null
$env:TEMP = $env:TMP = $env:DSS_VALIDATION_ROOT = $r
dotnet build tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj -m:1 -nr:false
if ($LASTEXITCODE) { throw 'build' }
dotnet format whitespace src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Engine/Content/StoryGraph.cs src/DeepSpaceSaga.Engine/Content/ScenarioContent.cs src/DeepSpaceSaga.Engine/Content/EngineContentLoader.cs
if ($LASTEXITCODE) { throw 'format' }
dotnet format whitespace tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Engine.Tests/Ep0050Us0006Tk0001FlowSchemaTests.cs
if ($LASTEXITCODE) { throw 'format' }
foreach ($profile in @('false')) {
    $dir = Join-Path $r $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $p = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0050Us0006Tk0001FlowSchemaTests.','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx') -RedirectStandardOutput "$dir/test.log" -RedirectStandardError "$dir/test.err"
    if (!$p.WaitForExit(300000)) { $p.Kill($true); throw 'timeout' }
    if ($p.ExitCode) { throw 'test' }
    [xml]$trx = Get-Content -LiteralPath "$dir/focused.trx" -Raw
    if ([int]$trx.TestRun.ResultSummary.Counters.passed -lt 1) { throw 'No passing tests' }
}
git diff --check
```

## Definition of Done

- **AC-01.** Для A после закрытия сцены открывается доклад, для B карта на паузе. Поменять next в A и повторить без пересборки. Отрицательный guard выбирает указанную альтернативу без частичного эффекта.
- **AC-02.** Отсутствующие ссылки, неизвестный тип, повтор ID, недостижимый обязательный узел и бесконечный автоматический цикл отвергаются с указанием файла и узла.

- Наблюдаемый вклад тикета подтверждён именованной проверкой выше. Смежные части тех же критериев сверены по карте истории при интеграции.
- Все шаги выполнены в пределах таблицы. Сборка, формат, целевой тест и diff проверены, исходные сбои выделены отдельно. Границы API и инварианты соблюдены, новых скрытых зависимостей нет.

## Self-containment check

Вход — EP-0050-US-0005-TK-0004-continue-owner. Результат — схема узлов и статические проверки. В таблице перечислены все разрешённые файлы, ожидаемый эффект указан в Tests. Статус относится только к плану.

## Реализация

Загрузчик валидирует Story до создания сессии. Типы и аргументы закрыты, ссылки проверяются по пакету. Обход проверяет достижимость, топологическая сортировка запрещает автоматические циклы. Ограничение размера графа принято в 4096 узлов.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0006 по разделу Tests. [Реестр](../../Execution.md).
