---
epic: EP-0050-scenario-content
story: EP-0050-US-0007-common-events
ticket: EP-0050-US-0007-TK-0001-shared-import
title: "Проверка явных общих импортов"
stage: implemented
approval_kind: delegated-planning
layer: engine
depends_on: [EP-0050-US-0009-TK-0004-ending-fixtures]
files_touched: 5
serves: [AC-01, AC-02]
created: 2026-12-12T08:52:17Z
revision: 1
---

# Проверка явных общих импортов

## Why

[Стыковка и радиоконтакт в подключивших их мирах](../EP-0050-US-0007-common-events.md). Диалоги общих механик должны иметь владельца, включая сценарии без кампании.

## Decisions

D. «Все диалоги и сценарные скрипты нужно перенести в папку сценария». По уникальным ресурсам — «да переносим. если они уникальные. подумай некоторые возможно можно будет переиспользовать». Время записи см. в [журнале эпика](../../Documentation.md).

## Assumptions

A. Общие определения лежат в Scenarios/_Shared без scenario.json, только через явный импорт shared:. Для сценария без манифеста сохраняется минимальный профиль стыковки при наличии станции с диспетчером. Для явных пустых списков нет импорта.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/Content/ScenarioContent.cs` | Предлагаемый файл, создать к этому шагу или расширить результат предшественника | Резолвер общих событий |
| `src/DeepSpaceSaga.Engine/Content/EngineContentLoader.cs` | `src/DeepSpaceSaga.Engine/Content/EngineContentLoader.cs:206` · `var dialogues = settings.TypeData.Dialogues is null ? null : DialogueContentLoader.Load(Resolve` | Определения вне кампании |
| `src/DeepSpaceSaga.Engine/SimulationEngine.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.cs:2739` · `var error = StartDialogue("dialogue.station-docking", target.InitialMotion.ObjectId,` | Вызов общего события |
| `src/DeepSpaceSaga.Engine/SimulationEngine.SensorContactReports.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.SensorContactReports.cs:9` · `private const string SensorReportDialogueId = "dialogue.sensor-pirate-contact";` | Отсутствие чужого контакта |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0050Us0007Tk0001SharedImportTests.cs` | Новый набор DeepSpaceSaga.Engine.Tests | пустой список, сценарий с диспетчером, общий импорт и попытка чтения ../Demo. Последний отвергается. |

## Public API after the change

Проектируемый контракт — shared:Dialogues/<имя>.json и shared:Quests/<имя>.json разрешаются только в Scenarios/_Shared.

## Implementation steps

1. Разрешить префикс только для общих определений. Запретить вложенные импорты, обход корня и переопределение ID в одном реестре.
2. До US-0008 совместить импорты Demo с оставшимися приватными файлами из старых настроек. Для прежних сценариев определить минимальные правила стыковки и подать общие определения при доступной механике.

## Out of scope

Дублирование общих материалов и публикация библиотеки как игровой карты.

## Invariants

Активен ровно один сценарный контекст. Невалидный кандидат не меняет мир, язык, кэши или слоты. Без приватных зависимостей между сценариями. Engine применяет эффекты. Требования к авторитету состояния, валидации до замены сессии и повторам команд заданы в `DB/Documentation/01-Requirements/EngineRequirements.md:13–19,44–51`.

## Tests

Проект `DeepSpaceSaga.Engine.Tests`, новый набор `Ep0050Us0007Tk0001SharedImportTests`. Проверка `Ep0050Us0007Tk0001SharedImportTests.VerifySharedImport` — пустой список, сценарий с диспетчером, общий импорт и попытка чтения ../Demo. Последний отвергается.

План после реализации истории из корня DSS. Для долгих наборов запускать по одному методу, лимит процесса 300000 мс с остановкой дерева. Проверить состав TRX и охват всех заявленных случаев.

```powershell
$r = 'D:/DeepSpaceSaga/artifacts/validation/ep-0050/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $r -ErrorAction Stop | Out-Null
$env:TEMP = $env:TMP = $env:DSS_VALIDATION_ROOT = $r
dotnet build tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj -m:1 -nr:false
if ($LASTEXITCODE) { throw 'build' }
dotnet format whitespace src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Engine/Content/ScenarioContent.cs src/DeepSpaceSaga.Engine/Content/EngineContentLoader.cs src/DeepSpaceSaga.Engine/SimulationEngine.cs src/DeepSpaceSaga.Engine/SimulationEngine.SensorContactReports.cs
if ($LASTEXITCODE) { throw 'format' }
dotnet format whitespace tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Engine.Tests/Ep0050Us0007Tk0001SharedImportTests.cs
if ($LASTEXITCODE) { throw 'format' }
foreach ($profile in @('false')) {
    $dir = Join-Path $r $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $p = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0050Us0007Tk0001SharedImportTests.','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx') -RedirectStandardOutput "$dir/test.log" -RedirectStandardError "$dir/test.err"
    if (!$p.WaitForExit(300000)) { $p.Kill($true); throw 'timeout' }
    if ($p.ExitCode) { throw 'test' }
    [xml]$trx = Get-Content -LiteralPath "$dir/focused.trx" -Raw
    if ([int]$trx.TestRun.ResultSummary.Counters.passed -lt 1) { throw 'No passing tests' }
}
git diff --check
```

## Definition of Done

- **AC-01.** Диспетчер открывается только там, где задано право стыковки. После загрузки видны прежний участник и этап. Радиоконтакт доступен только владельцам соответствующего события.
- **AC-02.** В каталоге без диалогов нет целей демо, _Shared отсутствует в меню. Попытка обратиться к приватному содержимому соседнего мира отклоняется.

- Наблюдаемый вклад тикета подтверждён именованной проверкой выше. Смежные части тех же критериев сверены по карте истории при интеграции.
- Все шаги выполнены в пределах таблицы. Сборка, формат, целевой тест и diff проверены, исходные сбои выделены отдельно. Границы API и инварианты соблюдены, новых скрытых зависимостей нет.

## Self-containment check

Вход — EP-0050-US-0009-TK-0004-ending-fixtures. Результат — проверка явных общих импортов. В таблице перечислены все разрешённые файлы, ожидаемый эффект указан в Tests. Статус относится только к плану.

## Реализация

Разрешены только shared:Dialogues и shared:Quests с проверкой корня и конфликтов ID. Явный пустой пакет изолирован. Для прежнего мира стыковка зависит от диспетчера. Временное чтение старых путей будет удалено в US-0008.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0007 по разделу Tests. [Реестр](../../Execution.md).
