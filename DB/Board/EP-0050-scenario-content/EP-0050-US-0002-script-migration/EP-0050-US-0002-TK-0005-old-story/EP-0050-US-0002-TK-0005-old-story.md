---
epic: EP-0050-scenario-content
story: EP-0050-US-0002-script-migration
ticket: EP-0050-US-0002-TK-0005-old-story
title: "Прохождение прежнего демо через сессию"
stage: implemented
approval_kind: delegated-planning
layer: local-client
depends_on: [EP-0050-US-0002-TK-0004-demo-graph]
files_touched: 2
serves: [AC-01, AC-02, AC-03]
created: 2026-12-12T08:43:44Z
revision: 1
---

# Прохождение прежнего демо через сессию

## Why

[Управление прежними сюжетами из каталога сценария](../EP-0050-US-0002-script-migration.md). Перенести условия, переходы, цели и порядок прежних событий.

## Decisions

D. «Все диалоги и сценарные скрипты нужно перенести в папку сценария». По уникальным ресурсам — «да переносим. если они уникальные. подумай некоторые возможно можно будет переиспользовать». Время записи см. в [журнале эпика](../../Documentation.md).

## Assumptions

A. Правила эффектов остаются у Engine. Условия их вызова, фильтры, связи, цели и выбор следующего этапа принадлежат данным. Возможность отключить событие проверять на отдельной копии пакета.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.cs` | `src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.cs:76` · `public static LocalGameSessionConnection CreateFromScenarioFile(` | Проверяемая граница запуска, только передача контекста при необходимости |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0050Us0002Tk0005OldStoryTests.cs` | Новый набор DeepSpaceSaga.Engine.Tests | победа и капсула, отказ без топлива, обе радиоветви, финал и повтор Restore сохраняют владельца события и одно применение эффекта. |

## Public API after the change

No API change.

## Implementation steps

1. На чистом пакете открыть прежнее демо и пройти цепочку штатными командами до начала работы, продолжить на контрольных состояниях заказа и финала.
2. Сопоставить снимки и перезагрузить слот каждого контрольного разговора. Проверить стыковку и контакт там, где они объявлены.

## Out of scope

Изменение правил боя, экономики, общей проверки команд и добавление событий Авроры.

## Invariants

Активен ровно один сценарный контекст. Невалидный кандидат не меняет мир, язык, кэши или слоты. Без приватных зависимостей между сценариями. Engine применяет эффекты. Требования к авторитету состояния, валидации до замены сессии и повторам команд заданы в `DB/Documentation/01-Requirements/EngineRequirements.md:13–19,44–51`.

## Tests

Проект `DeepSpaceSaga.Engine.Tests`, новый набор `Ep0050Us0002Tk0005OldStoryTests`. Проверка `Ep0050Us0002Tk0005OldStoryTests.VerifyOldStory` — победа и капсула, отказ без топлива, обе радиоветви, финал и повтор Restore сохраняют владельца события и одно применение эффекта.

План после реализации истории из корня DSS. Для долгих наборов запускать по одному методу, лимит процесса 300000 мс с остановкой дерева. Проверить состав TRX и охват всех заявленных случаев.

```powershell
$r = 'D:/DeepSpaceSaga/artifacts/validation/ep-0050/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $r -ErrorAction Stop | Out-Null
$env:TEMP = $env:TMP = $env:DSS_VALIDATION_ROOT = $r
dotnet build tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj -m:1 -nr:false
if ($LASTEXITCODE) { throw 'build' }
dotnet format whitespace src/DeepSpaceSaga.Engine.LocalClient/DeepSpaceSaga.Engine.LocalClient.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.cs
if ($LASTEXITCODE) { throw 'format' }
dotnet format whitespace tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Engine.Tests/Ep0050Us0002Tk0005OldStoryTests.cs
if ($LASTEXITCODE) { throw 'format' }
foreach ($profile in @('false')) {
    $dir = Join-Path $r $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $p = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0050Us0002Tk0005OldStoryTests.','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx') -RedirectStandardOutput "$dir/test.log" -RedirectStandardError "$dir/test.err"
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

Вход — EP-0050-US-0002-TK-0004-demo-graph. Результат — прохождение прежнего демо через сессию. В таблице перечислены все разрешённые файлы, ожидаемый эффект указан в Tests. Статус относится только к плану.

## Реализация

Добавлена проверка реального файлового слота с контекстом и без него, сохранённого участника и реплики, отказа при нулевом балансе, защиты от повтора после загрузки. Маршрут до работы, капсула, оба решения каждого вызова и исходы входят в тематический прогон DemoEp0043 и DemoEp0039. Отдельных изменений соединения не потребовалось.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0002 по разделу Tests. [Реестр](../../Execution.md).
