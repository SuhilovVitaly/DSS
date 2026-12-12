---
epic: EP-0050-scenario-content
story: EP-0050-US-0007-common-events
ticket: EP-0050-US-0007-TK-0002-port-dialogue
title: "Перенос пары стыковка и цель"
stage: implemented
approval_kind: delegated-planning
layer: content-data
depends_on: [EP-0050-US-0007-TK-0001-shared-import]
files_touched: 5
serves: [AC-01, AC-03]
created: 2026-12-12T08:52:17Z
revision: 1
---

# Перенос пары стыковка и цель

## Why

[Стыковка и радиоконтакт в подключивших их мирах](../EP-0050-US-0007-common-events.md). Диалоги общих механик должны иметь владельца, включая сценарии без кампании.

## Decisions

D. «Все диалоги и сценарные скрипты нужно перенести в папку сценария». По уникальным ресурсам — «да переносим. если они уникальные. подумай некоторые возможно можно будет переиспользовать». Время записи см. в [журнале эпика](../../Documentation.md).

## Assumptions

A. Общие определения лежат в Scenarios/_Shared без scenario.json, только через явный импорт shared:. Для сценария без манифеста сохраняется минимальный профиль стыковки при наличии станции с диспетчером. Для явных пустых списков нет импорта.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/Data/Dialogues/station-docking.json` | `src/DeepSpaceSaga.Client/Data/Dialogues/station-docking.json:2` · `"dialogues": [` | Убрать после переноса |
| `src/DeepSpaceSaga.Client/Data/Quests/station-arrival.json` | `src/DeepSpaceSaga.Client/Data/Quests/station-arrival.json:1` · `{ "quests": [{ "questId": "quest.station-arrival", "objectives": ["reach_station_legally"] }] }` | Убрать после переноса |
| `src/DeepSpaceSaga.Client/Scenarios/_Shared/Dialogues/station-docking.json` | Предлагаемый файл, создать к этому шагу или расширить результат предшественника | Общий разговор |
| `src/DeepSpaceSaga.Client/Scenarios/_Shared/Quests/station-arrival.json` | Предлагаемый файл, создать к этому шагу или расширить результат предшественника | Общая цель |
| `tests/DeepSpaceSaga.Client.Tests/Ep0050Us0007Tk0002PortDialogueTests.cs` | Новый набор DeepSpaceSaga.Client.Tests | состав ID, узлов, вариантов выбора и целей до и после совпадает, исходные пути отсутствуют. |

## Public API after the change

Проектируемый контракт — shared:Dialogues/station-docking.json и shared:Quests/station-arrival.json с прежними ID.

## Implementation steps

1. Переместить оба определения без изменения идентичности узлов и эффектов.
2. Сверить ссылки на objective и условия отказа.

## Out of scope

Дублирование общих материалов и публикация библиотеки как игровой карты.

## Invariants

Активен ровно один сценарный контекст. Невалидный кандидат не меняет мир, язык, кэши или слоты. Без приватных зависимостей между сценариями. Engine применяет эффекты. Требования к авторитету состояния, валидации до замены сессии и повторам команд заданы в `DB/Documentation/01-Requirements/EngineRequirements.md:13–19,44–51`.

## Tests

Проект `DeepSpaceSaga.Client.Tests`, новый набор `Ep0050Us0007Tk0002PortDialogueTests`. Проверка `Ep0050Us0007Tk0002PortDialogueTests.VerifyPortDialogue` — состав ID, узлов, вариантов выбора и целей до и после совпадает, исходные пути отсутствуют.

План после реализации истории из корня DSS. Для долгих наборов запускать по одному методу, лимит процесса 300000 мс с остановкой дерева. Проверить состав TRX и охват всех заявленных случаев.

```powershell
$r = 'D:/DeepSpaceSaga/artifacts/validation/ep-0050/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $r -ErrorAction Stop | Out-Null
$env:TEMP = $env:TMP = $env:DSS_VALIDATION_ROOT = $r
dotnet build tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -m:1 -nr:false
if ($LASTEXITCODE) { throw 'build' }
dotnet format whitespace tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Client.Tests/Ep0050Us0007Tk0002PortDialogueTests.cs
if ($LASTEXITCODE) { throw 'format' }
foreach ($profile in @('false')) {
    $dir = Join-Path $r $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $p = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0050Us0007Tk0002PortDialogueTests.','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx') -RedirectStandardOutput "$dir/test.log" -RedirectStandardError "$dir/test.err"
    if (!$p.WaitForExit(300000)) { $p.Kill($true); throw 'timeout' }
    if ($p.ExitCode) { throw 'test' }
    [xml]$trx = Get-Content -LiteralPath "$dir/focused.trx" -Raw
    if ([int]$trx.TestRun.ResultSummary.Counters.passed -lt 1) { throw 'No passing tests' }
}
git diff --check
```

## Definition of Done

- **AC-01.** Диспетчер открывается только там, где задано право стыковки. После загрузки видны прежний участник и этап. Радиоконтакт доступен только владельцам соответствующего события.
- **AC-03.** После удаления прежних общих файлов два поддерживаемых мира используют один оригинал каждого общего диалога, включая связанную цель прибытия.

- Наблюдаемый вклад тикета подтверждён именованной проверкой выше. Смежные части тех же критериев сверены по карте истории при интеграции.
- Все шаги выполнены в пределах таблицы. Сборка, формат, целевой тест и diff проверены, исходные сбои выделены отдельно. Границы API и инварианты соблюдены, новых скрытых зависимостей нет.

## Self-containment check

Вход — EP-0050-US-0007-TK-0001-shared-import. Результат — перенос пары стыковка и цель. В таблице перечислены все разрешённые файлы, ожидаемый эффект указан в Tests. Статус относится только к плану.

## Реализация

Общий разговор и цель прибытия перенесены в _Shared. SHA256 каждого файла совпал до и после перемещения. Проверены имена узлов и вариантов выбора.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0007 по разделу Tests. [Реестр](../../Execution.md).
