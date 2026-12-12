---
epic: EP-0050-scenario-content
story: EP-0050-US-0003-local-assets
ticket: EP-0050-US-0003-TK-0002-asset-map
title: "Перечень ссылок на общий фонд и локальные ресурсы"
stage: implemented
approval_kind: delegated-planning
layer: content-data
depends_on: [EP-0050-US-0003-TK-0001-locale]
files_touched: 4
serves: [AC-01, AC-02]
created: 2026-12-12T08:52:18Z
revision: 1
---

# Перечень ссылок на общий фонд и локальные ресурсы

## Why

[Локальные иллюстрации и переводы без дублирования общего фонда](../EP-0050-US-0003-local-assets.md). Отделить уникальные ресурсы от пригодных для нескольких историй.

## Decisions

D. «Все диалоги и сценарные скрипты нужно перенести в папку сценария». По уникальным ресурсам — «да переносим. если они уникальные. подумай некоторые возможно можно будет переиспользовать». Время записи см. в [журнале эпика](../../Documentation.md).

## Assumptions

A. Сначала инвентаризация потребителей. Мостик, сканер и используемые обоими вступлениями портреты общие. Уникальные реплики и кадры приватные. Диалоговые ключи могут перекрываться, системные подписи интерфейса зарезервированы.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/Scenarios/Demo/ScenarioContent.json` | Предлагаемый файл, создать к этому шагу или расширить результат предшественника | Пары локалей и ссылки на общий фонд |
| `src/DeepSpaceSaga.Client/Scenarios/Demo/Dialogues/opening.json` | Предлагаемый файл, создать к этому шагу или расширить результат предшественника | Идентификаторы сцен в данных, без абсолютных путей |
| `tests/DeepSpaceSaga.Client.Tests/Ep0050Us0003Tk0002AssetMapTests.cs` | Новый набор DeepSpaceSaga.Client.Tests | сверить реестр с исходными путями и кадрами вступления, в Demo нет копии общей графики. |
| `src/DeepSpaceSaga.Engine/Content/DialogueDefinition.cs` | Существующий файл | Строгий загрузчик должен принять поле beacon с картой ролей раскадровки одновременно с его появлением в JSON |

Расширение до реализации. Строгий загрузчик должен принять поле beacon с картой ролей раскадровки одновременно с его появлением в JSON.

## Public API after the change

Проектируемый контракт — locales.ru/en и assets в ScenarioContent.json. Ключ asset:key в узле. Общий путь shared:Images/... от корня установки.

## Implementation steps

1. Описать используемые мостик, сканер, Астрид и Веру по фактическим путям прежней раскадровки, сослаться на оба словаря.
2. Для каждого кадра указать назначение и проверить доступность без дублирования PNG из W10.

## Out of scope

Перерисовка существующих кадров, изменение формата W10 и автогенерация переводов.

## Invariants

Активен ровно один сценарный контекст. Невалидный кандидат не меняет мир, язык, кэши или слоты. Без приватных зависимостей между сценариями. Engine применяет эффекты. Требования к авторитету состояния, валидации до замены сессии и повторам команд заданы в `DB/Documentation/01-Requirements/EngineRequirements.md:13–19,44–51`.

## Tests

Проект `DeepSpaceSaga.Client.Tests`, новый набор `Ep0050Us0003Tk0002AssetMapTests`. Проверка `Ep0050Us0003Tk0002AssetMapTests.VerifyAssetMap` — сверить реестр с исходными путями и кадрами вступления, в Demo нет копии общей графики.

План после реализации истории из корня DSS. Для долгих наборов запускать по одному методу, лимит процесса 300000 мс с остановкой дерева. Проверить состав TRX и охват всех заявленных случаев.

```powershell
$r = 'D:/DeepSpaceSaga/artifacts/validation/ep-0050/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $r -ErrorAction Stop | Out-Null
$env:TEMP = $env:TMP = $env:DSS_VALIDATION_ROOT = $r
dotnet build tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -m:1 -nr:false
if ($LASTEXITCODE) { throw 'build' }
dotnet format whitespace tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Client.Tests/Ep0050Us0003Tk0002AssetMapTests.cs
if ($LASTEXITCODE) { throw 'format' }
foreach ($profile in @('false')) {
    $dir = Join-Path $r $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $p = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0050Us0003Tk0002AssetMapTests.','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx') -RedirectStandardOutput "$dir/test.log" -RedirectStandardError "$dir/test.err"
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

- Наблюдаемый вклад тикета подтверждён именованной проверкой выше. Смежные части тех же критериев сверены по карте истории при интеграции.
- Все шаги выполнены в пределах таблицы. Сборка, формат, целевой тест и diff проверены, исходные сбои выделены отдельно. Границы API и инварианты соблюдены, новых скрытых зависимостей нет.

## Self-containment check

Вход — EP-0050-US-0003-TK-0001-locale. Результат — перечень ссылок на общий фонд и локальные ресурсы. В таблице перечислены все разрешённые файлы, ожидаемый эффект указан в Tests. Статус относится только к плану.

## Реализация

Оба словаря и четыре прежних общих изображения привязаны к пакету. Поле beacon связывает роли рисованного вступления с ключами, фон указан на каждом узле. Проверены фактические имена файлов и прежние пути W10. Копий изображений нет.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0003 по разделу Tests. [Реестр](../../Execution.md).
