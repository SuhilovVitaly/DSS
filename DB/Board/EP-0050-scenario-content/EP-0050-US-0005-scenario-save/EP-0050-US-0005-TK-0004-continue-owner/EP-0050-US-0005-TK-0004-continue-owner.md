---
epic: EP-0050-scenario-content
story: EP-0050-US-0005-scenario-save
ticket: EP-0050-US-0005-TK-0004-continue-owner
title: "Проверка чередования слотов A и B"
stage: implemented
approval_kind: delegated-planning
layer: local-client
depends_on: [EP-0050-US-0005-TK-0003-resolve-save]
files_touched: 3
serves: [AC-01, AC-02, AC-03]
created: 2026-12-12T08:52:16Z
revision: 1
---

# Проверка чередования слотов A и B

## Why

[Возврат в исходный сценарий из слота](../EP-0050-US-0005-scenario-save.md). При продолжении выбранный по умолчанию сценарий мог измениться.

## Decisions

D. «Все диалоги и сценарные скрипты нужно перенести в папку сценария». По уникальным ресурсам — «да переносим. если они уникальные. подумай некоторые возможно можно будет переиспользовать». Время записи см. в [журнале эпика](../../Documentation.md).

## Assumptions

A. Добавочное поле в Save22. Версия сюжета целая положительная. Для прежнего демо без контекста сверять известный отпечаток кластера и прежние признаки, не выбирать сценарий по текущему меню.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine.LocalClient/SaveSlotRepository.cs` | `src/DeepSpaceSaga.Engine.LocalClient/SaveSlotRepository.cs:13` · `public static SaveSlotInfo? GetLatestValidSlot(string saveDirectory, string? settingsPath = nul` | Проверка кандидатов |
| `src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.cs` | `src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.cs:60` · `public static LocalGameSessionConnection CreateFromSaveFile(` | Согласовать путь загрузки |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0050Us0005Tk0004ContinueOwnerTests.cs` | Новый набор DeepSpaceSaga.Engine.Tests | новейший B с несовместимой версией пропускается, A возвращает тот же активный узел и те же цели. После восстановления B он снова доступен. |

## Public API after the change

No API change.

## Implementation steps

1. Проверить файловые слоты через штатные фабрики LocalClient с путём настройки.
2. Убедиться, что проверка Continue использует тот же резолвер, что и фактическая загрузка.

## Out of scope

Номер формата сохранения не повышать без доказанного нарушения совместимости. Ветки повтора и отладки подключают EP-0049 и EP-0051.

## Invariants

Активен ровно один сценарный контекст. Невалидный кандидат не меняет мир, язык, кэши или слоты. Без приватных зависимостей между сценариями. Engine применяет эффекты. Требования к авторитету состояния, валидации до замены сессии и повторам команд заданы в `DB/Documentation/01-Requirements/EngineRequirements.md:13–19,44–51`.

## Tests

Проект `DeepSpaceSaga.Engine.Tests`, новый набор `Ep0050Us0005Tk0004ContinueOwnerTests`. Проверка `Ep0050Us0005Tk0004ContinueOwnerTests.VerifyContinueOwner` — новейший B с несовместимой версией пропускается, A возвращает тот же активный узел и те же цели. После восстановления B он снова доступен.

План после реализации истории из корня DSS. Для долгих наборов запускать по одному методу, лимит процесса 300000 мс с остановкой дерева. Проверить состав TRX и охват всех заявленных случаев.

```powershell
$r = 'D:/DeepSpaceSaga/artifacts/validation/ep-0050/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $r -ErrorAction Stop | Out-Null
$env:TEMP = $env:TMP = $env:DSS_VALIDATION_ROOT = $r
dotnet build tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj -m:1 -nr:false
if ($LASTEXITCODE) { throw 'build' }
dotnet format whitespace src/DeepSpaceSaga.Engine.LocalClient/DeepSpaceSaga.Engine.LocalClient.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Engine.LocalClient/SaveSlotRepository.cs src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.cs
if ($LASTEXITCODE) { throw 'format' }
dotnet format whitespace tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Engine.Tests/Ep0050Us0005Tk0004ContinueOwnerTests.cs
if ($LASTEXITCODE) { throw 'format' }
foreach ($profile in @('false')) {
    $dir = Join-Path $r $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $p = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0050Us0005Tk0004ContinueOwnerTests.','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx') -RedirectStandardOutput "$dir/test.log" -RedirectStandardError "$dir/test.err"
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
- **AC-03.** Неизвестный, неоднозначный, несовместимый или повреждённый каталог отклоняется до публикации. Продолжить пропускает повреждённый новый слот и открывает предыдущий валидный.

- Наблюдаемый вклад тикета подтверждён именованной проверкой выше. Смежные части тех же критериев сверены по карте истории при интеграции.
- Все шаги выполнены в пределах таблицы. Сборка, формат, целевой тест и diff проверены, исходные сбои выделены отдельно. Границы API и инварианты соблюдены, новых скрытых зависимостей нет.

## Self-containment check

Вход — EP-0050-US-0005-TK-0003-resolve-save. Результат — проверка чередования слотов a и b. В таблице перечислены все разрешённые файлы, ожидаемый эффект указан в Tests. Статус относится только к плану.

## Реализация

GetLatestValidSlot с путём Settings уже вызывает проверяющую фабрику. Проверка файловых слотов A/B сохраняет разные прохождения, меняет версию B, проверяет выбор A и восстановление B, узел, участника, цели и повтор команды.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0005 по разделу Tests. [Реестр](../../Execution.md).
