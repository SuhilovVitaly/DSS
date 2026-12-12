---
epic: EP-0050-scenario-content
story: EP-0050-US-0005-scenario-save
ticket: EP-0050-US-0005-TK-0002-save-owner
title: "Сохранение кампании и курсора"
stage: implemented
approval_kind: delegated-planning
layer: engine
depends_on: [EP-0050-US-0005-TK-0001-scope-view]
files_touched: 6
serves: [AC-01, AC-02]
created: 2026-12-12T08:52:16Z
revision: 1
---

# Сохранение кампании и курсора

## Why

[Возврат в исходный сценарий из слота](../EP-0050-US-0005-scenario-save.md). При продолжении выбранный по умолчанию сценарий мог измениться.

## Decisions

D. «Все диалоги и сценарные скрипты нужно перенести в папку сценария». По уникальным ресурсам — «да переносим. если они уникальные. подумай некоторые возможно можно будет переиспользовать». Время записи см. в [журнале эпика](../../Documentation.md).

## Assumptions

A. Добавочное поле в Save22. Версия сюжета целая положительная. Для прежнего демо без контекста сверять известный отпечаток кластера и прежние признаки, не выбирать сценарий по текущему меню.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/Scenario/ScenarioData.cs` | `src/DeepSpaceSaga.Engine/Scenario/ScenarioData.cs:90` · `public sealed record GameStateData(` | Добавить необязательный блок |
| `src/DeepSpaceSaga.Engine/Scenario/ScenarioContext.cs` | Предлагаемый файл, создать к этому шагу или расширить результат предшественника | Тип и проверки |
| `src/DeepSpaceSaga.Engine/SimulationEngine.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.cs:1317` · `Metadata: new ScenarioMetadata(ScenarioId: "quicksave", Name: "Quicksave"),` | Старт, снимок, захват и восстановление |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0050Us0005Tk0002SaveOwnerTests.cs` | Новый набор DeepSpaceSaga.Engine.Tests | два старта с одним seed имеют разные run ID и одинаковый RNG. Продолжение сохраняет исходный ID и подтверждённую ревизию. |
| `src/DeepSpaceSaga.Engine/Content/GameDataRegistry.cs` | Существующий файл | Передать версию пакета в Engine вместе с реестром и сохранить её при смене tuning |
| `src/DeepSpaceSaga.Engine/Content/EngineContentLoader.cs` | Существующий файл | Передать версию пакета в Engine вместе с реестром и сохранить её при смене tuning |

Расширение до реализации. Передать версию пакета в Engine вместе с реестром и сохранить её при смене tuning.

## Public API after the change

Проектируемый контракт — GameStateData.ScenarioContext? {scenarioId,storyVersion,campaignRunId,nodeId?,participantId?,revision,appliedEventIds[]}.

## Implementation steps

1. Создать отдельный идентификатор прохождения вне симуляционного RNG. Сохранять его отдельно от quicksave и выводить ScenarioView.
2. Восстановить участника, курсор и журнал применённых событий, отвергнуть отрицательные ревизии и дубли. Читать прежние версии через текущую миграцию.

## Out of scope

Номер формата сохранения не повышать без доказанного нарушения совместимости. Ветки повтора и отладки подключают EP-0049 и EP-0051.

## Invariants

Активен ровно один сценарный контекст. Невалидный кандидат не меняет мир, язык, кэши или слоты. Без приватных зависимостей между сценариями. Engine применяет эффекты. Требования к авторитету состояния, валидации до замены сессии и повторам команд заданы в `DB/Documentation/01-Requirements/EngineRequirements.md:13–19,44–51`.

## Tests

Проект `DeepSpaceSaga.Engine.Tests`, новый набор `Ep0050Us0005Tk0002SaveOwnerTests`. Проверка `Ep0050Us0005Tk0002SaveOwnerTests.VerifySaveOwner` — два старта с одним seed имеют разные run ID и одинаковый RNG. Продолжение сохраняет исходный ID и подтверждённую ревизию.

План после реализации истории из корня DSS. Для долгих наборов запускать по одному методу, лимит процесса 300000 мс с остановкой дерева. Проверить состав TRX и охват всех заявленных случаев.

```powershell
$r = 'D:/DeepSpaceSaga/artifacts/validation/ep-0050/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $r -ErrorAction Stop | Out-Null
$env:TEMP = $env:TMP = $env:DSS_VALIDATION_ROOT = $r
dotnet build tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj -m:1 -nr:false
if ($LASTEXITCODE) { throw 'build' }
dotnet format whitespace src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Engine/Scenario/ScenarioData.cs src/DeepSpaceSaga.Engine/Scenario/ScenarioContext.cs src/DeepSpaceSaga.Engine/SimulationEngine.cs
if ($LASTEXITCODE) { throw 'format' }
dotnet format whitespace tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Engine.Tests/Ep0050Us0005Tk0002SaveOwnerTests.cs
if ($LASTEXITCODE) { throw 'format' }
foreach ($profile in @('false')) {
    $dir = Join-Path $r $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $p = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0050Us0005Tk0002SaveOwnerTests.','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx') -RedirectStandardOutput "$dir/test.log" -RedirectStandardError "$dir/test.err"
    if (!$p.WaitForExit(300000)) { $p.Kill($true); throw 'timeout' }
    if ($p.ExitCode) { throw 'test' }
    [xml]$trx = Get-Content -LiteralPath "$dir/focused.trx" -Raw
    if ([int]$trx.TestRun.ResultSummary.Counters.passed -lt 1) { throw 'No passing tests' }
}
git diff --check
```

## Definition of Done

- **AC-01.** После загрузки A из B совпадают идентификаторы кампании, этап, участник, выбранная реплика, цели и RNG. Повтор команды не применяет эффект дважды.
- **AC-02.** Старый Save22 Demo без контекста открывает пять станций и старую цепочку. Поддерживаемые Save18–21 проходят прежнюю миграцию без записи в исходник. Несюжетный старый мир остаётся без чужого сюжета.

- Наблюдаемый вклад тикета подтверждён именованной проверкой выше. Смежные части тех же критериев сверены по карте истории при интеграции.
- Все шаги выполнены в пределах таблицы. Сборка, формат, целевой тест и diff проверены, исходные сбои выделены отдельно. Границы API и инварианты соблюдены, новых скрытых зависимостей нет.

## Self-containment check

Вход — EP-0050-US-0005-TK-0001-scope-view. Результат — сохранение кампании и курсора. В таблице перечислены все разрешённые файлы, ожидаемый эффект указан в Tests. Статус относится только к плану.

## Реализация

Контекст создаётся для пакета с манифестом. GUID не расходует симуляционный RNG. Новый блок Save22 сохраняет владельца, участника, курсор и журнал, проверенный до замены мира. Старый формат не получает блок без установленного пакета.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0005 по разделу Tests. [Реестр](../../Execution.md).
