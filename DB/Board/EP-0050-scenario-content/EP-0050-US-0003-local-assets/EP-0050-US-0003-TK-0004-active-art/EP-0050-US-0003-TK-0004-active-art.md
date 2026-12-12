---
epic: EP-0050-scenario-content
story: EP-0050-US-0003-local-assets
ticket: EP-0050-US-0003-TK-0004-active-art
title: "Изоляция текста и кэша кадров"
stage: implemented
approval_kind: delegated-planning
layer: client
depends_on: [EP-0050-US-0003-TK-0003-asset-check]
files_touched: 8
serves: [AC-01, AC-02, AC-03]
created: 2026-12-12T08:52:18Z
revision: 1
---

# Изоляция текста и кэша кадров

## Why

[Локальные иллюстрации и переводы без дублирования общего фонда](../EP-0050-US-0003-local-assets.md). Отделить уникальные ресурсы от пригодных для нескольких историй.

## Decisions

D. «Все диалоги и сценарные скрипты нужно перенести в папку сценария». По уникальным ресурсам — «да переносим. если они уникальные. подумай некоторые возможно можно будет переиспользовать». Время записи см. в [журнале эпика](../../Documentation.md).

## Assumptions

A. Сначала инвентаризация потребителей. Мостик, сканер и используемые обоими вступлениями портреты общие. Уникальные реплики и кадры приватные. Диалоговые ключи могут перекрываться, системные подписи интерфейса зарезервированы.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/Localization.cs` | `src/DeepSpaceSaga.Client/Localization.cs:20` · `internal static void ApplyLanguage(string language) =>` | Область текста |
| `src/DeepSpaceSaga.Client/UI/SkiaWindow.cs` | `src/DeepSpaceSaga.Client/UI/SkiaWindow.cs:1207` · `if (!await LoadSlotCoreAsync(DeepSpaceSaga.Engine.LocalClient.SaveSlotNaming.ContinuationSlotId` | Смена принятой сессии |
| `src/DeepSpaceSaga.Client/Portraits/Packed/ContentImages.cs` | `src/DeepSpaceSaga.Client/Portraits/Packed/ContentImages.cs:16` · `public static SKBitmap? Decode(string contentRoot, string relativeId)` | Обращение к общему фонду |
| `src/DeepSpaceSaga.Client/ScenarioResources.cs` | Предлагаемый файл, создать к этому шагу или расширить результат предшественника | Локальный каталог клиента и освобождение |
| `tests/DeepSpaceSaga.Client.Tests/Ep0050Us0003Tk0004ActiveArtTests.cs` | Новый набор DeepSpaceSaga.Client.Tests | два владельца x.png, смена RU/EN при открытом диалоге, испорченный файл не вытесняет текущий кадр и локаль. |
| `src/DeepSpaceSaga.Contracts/ScenarioResourcesView.cs` | Новый файл | Передать проверенный неизменяемый набор через контракт локальной сессии до первого снимка, без повторного разбора или ссылки из Client на Engine |
| `src/DeepSpaceSaga.Engine/SimulationEngine.StoryFlow.cs` | Существующий файл | Передать проверенный неизменяемый набор через контракт локальной сессии до первого снимка, без повторного разбора или ссылки из Client на Engine |
| `src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.cs` | Существующий файл | Передать проверенный неизменяемый набор через контракт локальной сессии до первого снимка, без повторного разбора или ссылки из Client на Engine |

Расширение до реализации. Передать проверенный неизменяемый набор через контракт локальной сессии до первого снимка, без повторного разбора или ссылки из Client на Engine.

## Public API after the change

Проектируемый контракт — Внутренний ключ ресурса (scenarioId,storyVersion,campaignRunId,locale,assetKey).

## Implementation steps

1. Собирать кандидат слоя переводов и изображений до переключения сессии. Заменять и освобождать его с принятым миром, менять язык без перезапуска.
2. Для общих портретов использовать существующий W10, декодировать локальный кадр по разрешённой ссылке.

## Out of scope

Перерисовка существующих кадров, изменение формата W10 и автогенерация переводов.

## Invariants

Активен ровно один сценарный контекст. Невалидный кандидат не меняет мир, язык, кэши или слоты. Без приватных зависимостей между сценариями. Engine применяет эффекты. Требования к авторитету состояния, валидации до замены сессии и повторам команд заданы в `DB/Documentation/01-Requirements/EngineRequirements.md:13–19,44–51`.

## Tests

Проект `DeepSpaceSaga.Client.Tests`, новый набор `Ep0050Us0003Tk0004ActiveArtTests`. Проверка `Ep0050Us0003Tk0004ActiveArtTests.VerifyActiveArt` — два владельца x.png, смена RU/EN при открытом диалоге, испорченный файл не вытесняет текущий кадр и локаль.

План после реализации истории из корня DSS. Для долгих наборов запускать по одному методу, лимит процесса 300000 мс с остановкой дерева. Проверить состав TRX и охват всех заявленных случаев.

```powershell
$r = 'D:/DeepSpaceSaga/artifacts/validation/ep-0050/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $r -ErrorAction Stop | Out-Null
$env:TEMP = $env:TMP = $env:DSS_VALIDATION_ROOT = $r
dotnet build tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -m:1 -nr:false
if ($LASTEXITCODE) { throw 'build' }
dotnet format whitespace src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Client/Localization.cs src/DeepSpaceSaga.Client/UI/SkiaWindow.cs src/DeepSpaceSaga.Client/Portraits/Packed/ContentImages.cs src/DeepSpaceSaga.Client/ScenarioResources.cs
if ($LASTEXITCODE) { throw 'format' }
dotnet format whitespace tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Client.Tests/Ep0050Us0003Tk0004ActiveArtTests.cs
if ($LASTEXITCODE) { throw 'format' }
foreach ($profile in @('false')) {
    $dir = Join-Path $r $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $p = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0050Us0003Tk0004ActiveArtTests.','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx') -RedirectStandardOutput "$dir/test.log" -RedirectStandardError "$dir/test.err"
    if (!$p.WaitForExit(300000)) { $p.Kill($true); throw 'timeout' }
    if ($p.ExitCode) { throw 'test' }
    [xml]$trx = Get-Content -LiteralPath "$dir/focused.trx" -Raw
    if ([int]$trx.TestRun.ResultSummary.Counters.passed -lt 1) { throw 'No passing tests' }
}
git diff --check
```

## Definition of Done

- **AC-01.** Для одинакового ключа в двух сценариях вывести разные тексты на RU и EN. После переключения слота и языка не остаётся текста старого мира, включая предыдущую реплику.
- **AC-02.** В обоих мирах один общий портрет W10 декодируется из пакета, локальные иллюстрации с одинаковым именем различаются. Повторный запуск освобождает предыдущие ресурсы.
- **AC-03.** Нет пары перевода, несовместимы параметры подстановки или отсутствует кадр — указать владельца и отклонить замену. Подмена приватного ресурса соседним запрещена.

- Наблюдаемый вклад тикета подтверждён именованной проверкой выше. Смежные части тех же критериев сверены по карте истории при интеграции.
- Все шаги выполнены в пределах таблицы. Сборка, формат, целевой тест и diff проверены, исходные сбои выделены отдельно. Границы API и инварианты соблюдены, новых скрытых зависимостей нет.

## Self-containment check

Вход — EP-0050-US-0003-TK-0003-asset-check. Результат — изоляция текста и кэша кадров. В таблице перечислены все разрешённые файлы, ожидаемый эффект указан в Tests. Статус относится только к плану.

## Реализация

Набор локальной сессии передаёт владельца и проверенные ресурсы через Contracts. Клиент до принятия нового мира декодирует собственные изображения и общие W10 через ContentImages. Смена языка выбирает нужный словарь без сброса мира, после замены и выхода буферы освобождаются. Проверены маршруты новой игры, обучения, загрузки и отката при ошибке. Снимки и слоты не несут изображения или абсолютные пути.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0003 по разделу Tests. [Реестр](../../Execution.md).
