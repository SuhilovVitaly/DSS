---
epic: EP-0050-scenario-content
story: EP-0050-US-0005-scenario-save
ticket: EP-0050-US-0005-TK-0001-scope-view
title: "Привязка снимка к принятой сессии"
stage: implemented
approval_kind: delegated-planning
layer: contracts
depends_on: [EP-0050-US-0001-TK-0004-output]
files_touched: 3
serves: [AC-01]
created: 2026-12-12T08:52:16Z
revision: 1
---

# Привязка снимка к принятой сессии

## Why

[Возврат в исходный сценарий из слота](../EP-0050-US-0005-scenario-save.md). При продолжении выбранный по умолчанию сценарий мог измениться.

## Decisions

D. «Все диалоги и сценарные скрипты нужно перенести в папку сценария». По уникальным ресурсам — «да переносим. если они уникальные. подумай некоторые возможно можно будет переиспользовать». Время записи см. в [журнале эпика](../../Documentation.md).

## Assumptions

A. Добавочное поле в Save22. Версия сюжета целая положительная. Для прежнего демо без контекста сверять известный отпечаток кластера и прежние признаки, не выбирать сценарий по текущему меню.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Contracts/AuthoritativeSnapshot.cs` | `src/DeepSpaceSaga.Contracts/AuthoritativeSnapshot.cs:11` · `public sealed record AuthoritativeSnapshot(` | Опциональное свойство |
| `src/DeepSpaceSaga.Contracts/ScenarioView.cs` | Предлагаемый файл, создать к этому шагу или расширить результат предшественника | Определение привязки |
| `tests/DeepSpaceSaga.Contracts.Tests/Ep0050Us0005Tk0001ScopeViewTests.cs` | Новый набор DeepSpaceSaga.Contracts.Tests | round-trip снимка с aurora и без блока, отсутствие приватного пути и сценарного графа. |

## Public API after the change

Проектируемый контракт — AuthoritativeSnapshot.Scenario → ScenarioView? (string ScenarioId, int StoryVersion, string CampaignRunId).

## Implementation steps

1. Ввести неизменяемую необязательную привязку снимка и отсутствие для старых производителей.
2. Исключить пути на диске, будущие этапы и содержимое отладочных точек.

## Out of scope

Номер формата сохранения не повышать без доказанного нарушения совместимости. Ветки повтора и отладки подключают EP-0049 и EP-0051.

## Invariants

Активен ровно один сценарный контекст. Невалидный кандидат не меняет мир, язык, кэши или слоты. Без приватных зависимостей между сценариями. Engine применяет эффекты. Требования к авторитету состояния, валидации до замены сессии и повторам команд заданы в `DB/Documentation/01-Requirements/EngineRequirements.md:13–19,44–51`.

## Tests

Проект `DeepSpaceSaga.Contracts.Tests`, новый набор `Ep0050Us0005Tk0001ScopeViewTests`. Проверка `Ep0050Us0005Tk0001ScopeViewTests.VerifyScopeView` — round-trip снимка с aurora и без блока, отсутствие приватного пути и сценарного графа.

План после реализации истории из корня DSS. Для долгих наборов запускать по одному методу, лимит процесса 300000 мс с остановкой дерева. Проверить состав TRX и охват всех заявленных случаев.

```powershell
$r = 'D:/DeepSpaceSaga/artifacts/validation/ep-0050/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $r -ErrorAction Stop | Out-Null
$env:TEMP = $env:TMP = $env:DSS_VALIDATION_ROOT = $r
dotnet build tests/DeepSpaceSaga.Contracts.Tests/DeepSpaceSaga.Contracts.Tests.csproj -m:1 -nr:false
if ($LASTEXITCODE) { throw 'build' }
dotnet format whitespace src/DeepSpaceSaga.Contracts/DeepSpaceSaga.Contracts.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Contracts/AuthoritativeSnapshot.cs src/DeepSpaceSaga.Contracts/ScenarioView.cs
if ($LASTEXITCODE) { throw 'format' }
dotnet format whitespace tests/DeepSpaceSaga.Contracts.Tests/DeepSpaceSaga.Contracts.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Contracts.Tests/Ep0050Us0005Tk0001ScopeViewTests.cs
if ($LASTEXITCODE) { throw 'format' }
foreach ($profile in @('false')) {
    $dir = Join-Path $r $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $p = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Contracts.Tests/DeepSpaceSaga.Contracts.Tests.csproj','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0050Us0005Tk0001ScopeViewTests.','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx') -RedirectStandardOutput "$dir/test.log" -RedirectStandardError "$dir/test.err"
    if (!$p.WaitForExit(300000)) { $p.Kill($true); throw 'timeout' }
    if ($p.ExitCode) { throw 'test' }
    [xml]$trx = Get-Content -LiteralPath "$dir/focused.trx" -Raw
    if ([int]$trx.TestRun.ResultSummary.Counters.passed -lt 1) { throw 'No passing tests' }
}
git diff --check
```

## Definition of Done

- **AC-01.** После загрузки A из B совпадают идентификаторы кампании, этап, участник, выбранная реплика, цели и RNG. Повтор команды не применяет эффект дважды.

- Наблюдаемый вклад тикета подтверждён именованной проверкой выше. Смежные части тех же критериев сверены по карте истории при интеграции.
- Все шаги выполнены в пределах таблицы. Сборка, формат, целевой тест и diff проверены, исходные сбои выделены отдельно. Границы API и инварианты соблюдены, новых скрытых зависимостей нет.

## Self-containment check

Вход — EP-0050-US-0001-TK-0004-output. Результат — привязка снимка к принятой сессии. В таблице перечислены все разрешённые файлы, ожидаемый эффект указан в Tests. Статус относится только к плану.

## Реализация

Необязательный ScenarioView содержит только scenarioId, storyVersion и campaignRunId. Снимок без значения сохраняет прежнюю форму JSON.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0005 по разделу Tests. [Реестр](../../Execution.md).
