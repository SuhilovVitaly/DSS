---
epic: EP-0050-scenario-content
story: EP-0050-US-0003-local-assets
ticket: EP-0050-US-0003-TK-0003-asset-check
title: "Проверка локалей и изображений перед активацией"
stage: implemented
approval_kind: delegated-planning
layer: engine
depends_on: [EP-0050-US-0003-TK-0002-asset-map]
files_touched: 5
serves: [AC-02, AC-03]
created: 2026-12-12T08:52:18Z
revision: 1
---

# Проверка локалей и изображений перед активацией

## Why

[Локальные иллюстрации и переводы без дублирования общего фонда](../EP-0050-US-0003-local-assets.md). Отделить уникальные ресурсы от пригодных для нескольких историй.

## Decisions

D. «Все диалоги и сценарные скрипты нужно перенести в папку сценария». По уникальным ресурсам — «да переносим. если они уникальные. подумай некоторые возможно можно будет переиспользовать». Время записи см. в [журнале эпика](../../Documentation.md).

## Assumptions

A. Сначала инвентаризация потребителей. Мостик, сканер и используемые обоими вступлениями портреты общие. Уникальные реплики и кадры приватные. Диалоговые ключи могут перекрываться, системные подписи интерфейса зарезервированы.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/Content/ScenarioContent.cs` | Предлагаемый файл, создать к этому шагу или расширить результат предшественника | Проверки ресурса |
| `src/DeepSpaceSaga.Engine/Content/DialogueDefinition.cs` | `src/DeepSpaceSaga.Engine/Content/DialogueDefinition.cs:6` · `internal sealed record DialogueDefinition(string DialogueId, string DisplayName, string EntryNo` | Опциональная ссылка на визуальный ресурс |
| `src/DeepSpaceSaga.Engine/Content/DialogueContentLoader.cs` | `src/DeepSpaceSaga.Engine/Content/DialogueContentLoader.cs:7` · `internal static class DialogueContentLoader` | Проверить типы узлов |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0050Us0003Tk0003AssetCheckTests.cs` | Новый набор DeepSpaceSaga.Engine.Tests | валидный кадр пакета принимается, пропущенные ключ или кадр и несовместимые подстановки дают путь и ключ. |
| `src/DeepSpaceSaga.Engine/Content/ScenarioResources.cs` | Новый файл | Разделить проверку языков и разрешение упакованных кадров от чтения графа |

Расширение до реализации. Разделить проверку языков и разрешение упакованных кадров от чтения графа.

## Public API after the change

Проектируемый контракт — asset:key → запись assets, путь локальный либо shared:Images/... . Параметры RU/EN совпадают по имени.

## Implementation steps

1. Проверить синтаксис, ссылки, пары языков, отсутствие выхода из корня и существование файла или кадра пакета.
2. Проверить назначение ссылок в узлах. Без декодирования изображений в Engine.

## Out of scope

Перерисовка существующих кадров, изменение формата W10 и автогенерация переводов.

## Invariants

Активен ровно один сценарный контекст. Невалидный кандидат не меняет мир, язык, кэши или слоты. Без приватных зависимостей между сценариями. Engine применяет эффекты. Требования к авторитету состояния, валидации до замены сессии и повторам команд заданы в `DB/Documentation/01-Requirements/EngineRequirements.md:13–19,44–51`.

## Tests

Проект `DeepSpaceSaga.Engine.Tests`, новый набор `Ep0050Us0003Tk0003AssetCheckTests`. Проверка `Ep0050Us0003Tk0003AssetCheckTests.VerifyAssetCheck` — валидный кадр пакета принимается, пропущенные ключ или кадр и несовместимые подстановки дают путь и ключ.

План после реализации истории из корня DSS. Для долгих наборов запускать по одному методу, лимит процесса 300000 мс с остановкой дерева. Проверить состав TRX и охват всех заявленных случаев.

```powershell
$r = 'D:/DeepSpaceSaga/artifacts/validation/ep-0050/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $r -ErrorAction Stop | Out-Null
$env:TEMP = $env:TMP = $env:DSS_VALIDATION_ROOT = $r
dotnet build tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj -m:1 -nr:false
if ($LASTEXITCODE) { throw 'build' }
dotnet format whitespace src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Engine/Content/ScenarioContent.cs src/DeepSpaceSaga.Engine/Content/DialogueDefinition.cs src/DeepSpaceSaga.Engine/Content/DialogueContentLoader.cs
if ($LASTEXITCODE) { throw 'format' }
dotnet format whitespace tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Engine.Tests/Ep0050Us0003Tk0003AssetCheckTests.cs
if ($LASTEXITCODE) { throw 'format' }
foreach ($profile in @('false')) {
    $dir = Join-Path $r $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $p = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0050Us0003Tk0003AssetCheckTests.','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx') -RedirectStandardOutput "$dir/test.log" -RedirectStandardError "$dir/test.err"
    if (!$p.WaitForExit(300000)) { $p.Kill($true); throw 'timeout' }
    if ($p.ExitCode) { throw 'test' }
    [xml]$trx = Get-Content -LiteralPath "$dir/focused.trx" -Raw
    if ([int]$trx.TestRun.ResultSummary.Counters.passed -lt 1) { throw 'No passing tests' }
}
git diff --check
```

## Definition of Done

- **AC-02.** В обоих мирах один общий портрет W10 декодируется из пакета, локальные иллюстрации с одинаковым именем различаются. Повторный запуск освобождает предыдущие ресурсы.
- **AC-03.** Нет пары перевода, несовместимы параметры подстановки или отсутствует кадр — указать владельца и отклонить замену. Подмена приватного ресурса соседним запрещена.

- Наблюдаемый вклад тикета подтверждён именованной проверкой выше. Смежные части тех же критериев сверены по карте истории при интеграции.
- Все шаги выполнены в пределах таблицы. Сборка, формат, целевой тест и diff проверены, исходные сбои выделены отдельно. Границы API и инварианты соблюдены, новых скрытых зависимостей нет.

## Self-containment check

Вход — EP-0050-US-0003-TK-0002-asset-map. Результат — проверка локалей и изображений перед активацией. В таблице перечислены все разрешённые файлы, ожидаемый эффект указан в Tests. Статус относится только к плану.

## Реализация

Перед применением мира проверяются пары переводов и параметры, ссылки реплик, роли и пути локальных PNG, наличие записи и архива упакованного W10. Декодирование остаётся в клиенте. Проверены границы каталогов и отсутствие дубликатов в общих словарях. Пакеты без словарей могут использовать общие ключи.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0003 по разделу Tests. [Реестр](../../Execution.md).
