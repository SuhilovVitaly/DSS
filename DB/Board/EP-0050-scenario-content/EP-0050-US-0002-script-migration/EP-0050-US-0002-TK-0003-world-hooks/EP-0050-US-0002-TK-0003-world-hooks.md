---
epic: EP-0050-scenario-content
story: EP-0050-US-0002-script-migration
ticket: EP-0050-US-0002-TK-0003-world-hooks
title: "Вызов общих сцен из событий мира"
stage: implemented
approval_kind: delegated-planning
layer: engine
depends_on: [EP-0050-US-0002-TK-0002-campaign-hooks]
files_touched: 15
serves: [AC-02, AC-03]
created: 2026-12-12T08:43:44Z
revision: 1
---

# Вызов общих сцен из событий мира

## Why

[Управление прежними сюжетами из каталога сценария](../EP-0050-US-0002-script-migration.md). Перенести условия, переходы, цели и порядок прежних событий.

## Decisions

D. «Все диалоги и сценарные скрипты нужно перенести в папку сценария». По уникальным ресурсам — «да переносим. если они уникальные. подумай некоторые возможно можно будет переиспользовать». Время записи см. в [журнале эпика](../../Documentation.md).

## Assumptions

A. Правила эффектов остаются у Engine. Условия их вызова, фильтры, связи, цели и выбор следующего этапа принадлежат данным. Возможность отключить событие проверять на отдельной копии пакета.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.cs:2739` · `var error = StartDialogue("dialogue.station-docking", target.InitialMotion.ObjectId,` | Вызов по привязке |
| `src/DeepSpaceSaga.Engine/SimulationEngine.SensorContactReports.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.SensorContactReports.cs:9` · `private const string SensorReportDialogueId = "dialogue.sensor-pirate-contact";` | Радиособытие |
| `src/DeepSpaceSaga.Engine/SimulationEngine.CaptainFinale.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.CaptainFinale.cs:9` · `public sealed partial class SimulationEngine` | Выбор развязки |
| `src/DeepSpaceSaga.Engine/SimulationEngine.Voyage.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.Voyage.cs:78` · `dialogue.DialogueDefinitionId != "dialogue.station-docking" &#124;&#124;` | Валидация сохранённого разговора |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0050Us0002Tk0003WorldHooksTests.cs` | Новый набор DeepSpaceSaga.Engine.Tests | два мира с разными привязками, попытка обхода стыковки и повтор контакта. Права не расширены. |
| `src/DeepSpaceSaga.Engine/Content/ScenarioContent.cs` | Существующий файл | Привязки общей стыковки нужны также мирам без графа, выбор исходов и запрет ручного запуска проверяются при загрузке и обработке команды |
| `src/DeepSpaceSaga.Engine/Content/CampaignHooks.cs` | Существующий файл | Привязки общей стыковки нужны также мирам без графа, выбор исходов и запрет ручного запуска проверяются при загрузке и обработке команды |
| `src/DeepSpaceSaga.Engine/Dialogue/SimulationEngine.Dialogue.cs` | Существующий файл | Привязки общей стыковки нужны также мирам без графа, выбор исходов и запрет ручного запуска проверяются при загрузке и обработке команды |
| `src/DeepSpaceSaga.Client/Scenarios/Default/ScenarioContent.json` | Существующий файл | Привязки общей стыковки нужны также мирам без графа, выбор исходов и запрет ручного запуска проверяются при загрузке и обработке команды |
| `src/DeepSpaceSaga.Client/Scenarios/Default_500/ScenarioContent.json` | Существующий файл | Привязки общей стыковки нужны также мирам без графа, выбор исходов и запрет ручного запуска проверяются при загрузке и обработке команды |
| `src/DeepSpaceSaga.Client/Scenarios/Docked/ScenarioContent.json` | Существующий файл | Привязки общей стыковки нужны также мирам без графа, выбор исходов и запрет ручного запуска проверяются при загрузке и обработке команды |
| `src/DeepSpaceSaga.Client/Scenarios/MarketProfiles/ScenarioContent.json` | Существующий файл | Привязки общей стыковки нужны также мирам без графа, выбор исходов и запрет ручного запуска проверяются при загрузке и обработке команды |
| `src/DeepSpaceSaga.Client/Scenarios/Tutorial/ScenarioContent.json` | Существующий файл | Привязки общей стыковки нужны также мирам без графа, выбор исходов и запрет ручного запуска проверяются при загрузке и обработке команды |
| `src/DeepSpaceSaga.Client/Scenarios/Undocked/ScenarioContent.json` | Существующий файл | Привязки общей стыковки нужны также мирам без графа, выбор исходов и запрет ручного запуска проверяются при загрузке и обработке команды |

Расширение до реализации. Привязки общей стыковки нужны также мирам без графа, выбор исходов и запрет ручного запуска проверяются при загрузке и обработке команды.
| `src/DeepSpaceSaga.Engine/SimulationEngine.DemoCampaign.cs` | Существующий файл | Команда подтверждения доклада также сравнивает переменный ID сенсора, обнаружено при сборке CS9135 |

Расширение до реализации. Команда подтверждения доклада также сравнивает переменный ID сенсора, обнаружено при сборке CS9135.

## Public API after the change

Проектируемый контракт — События dockRequested, sensorContact и outcome. Обязательные действия core.dock, core.contact, core.outcome вызываются только после штатных проверок.

## Implementation steps

1. Разрешать ID события по подключённым определениям стыковки и контакта. Перенести выбор финальной сцены и условий в привязку.
2. При отсутствии привязки не открывать чужую сцену. Оставить проверку доступа, комиссии и синхронизации в Engine.

## Out of scope

Изменение правил боя, экономики, общей проверки команд и добавление событий Авроры.

## Invariants

Активен ровно один сценарный контекст. Невалидный кандидат не меняет мир, язык, кэши или слоты. Без приватных зависимостей между сценариями. Engine применяет эффекты. Требования к авторитету состояния, валидации до замены сессии и повторам команд заданы в `DB/Documentation/01-Requirements/EngineRequirements.md:13–19,44–51`.

## Tests

Проект `DeepSpaceSaga.Engine.Tests`, новый набор `Ep0050Us0002Tk0003WorldHooksTests`. Проверка `Ep0050Us0002Tk0003WorldHooksTests.VerifyWorldHooks` — два мира с разными привязками, попытка обхода стыковки и повтор контакта. Права не расширены.

План после реализации истории из корня DSS. Для долгих наборов запускать по одному методу, лимит процесса 300000 мс с остановкой дерева. Проверить состав TRX и охват всех заявленных случаев.

```powershell
$r = 'D:/DeepSpaceSaga/artifacts/validation/ep-0050/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $r -ErrorAction Stop | Out-Null
$env:TEMP = $env:TMP = $env:DSS_VALIDATION_ROOT = $r
dotnet build tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj -m:1 -nr:false
if ($LASTEXITCODE) { throw 'build' }
dotnet format whitespace src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Engine/SimulationEngine.cs src/DeepSpaceSaga.Engine/SimulationEngine.SensorContactReports.cs src/DeepSpaceSaga.Engine/SimulationEngine.CaptainFinale.cs src/DeepSpaceSaga.Engine/SimulationEngine.Voyage.cs
if ($LASTEXITCODE) { throw 'format' }
dotnet format whitespace tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Engine.Tests/Ep0050Us0002Tk0003WorldHooksTests.cs
if ($LASTEXITCODE) { throw 'format' }
foreach ($profile in @('false')) {
    $dir = Join-Path $r $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $p = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0050Us0002Tk0003WorldHooksTests.','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx') -RedirectStandardOutput "$dir/test.log" -RedirectStandardError "$dir/test.err"
    if (!$p.WaitForExit(300000)) { $p.Kill($true); throw 'timeout' }
    if ($p.ExitCode) { throw 'test' }
    [xml]$trx = Get-Content -LiteralPath "$dir/focused.trx" -Raw
    if ([int]$trx.TestRun.ResultSummary.Counters.passed -lt 1) { throw 'No passing tests' }
}
git diff --check
```

## Definition of Done

- **AC-02.** В штатном Demo подтвердить победу, резервную капсулу, допрос, заправку, работу, оба варианта вызова и развязку. Сохранение восстанавливает точную реплику и не дублирует эффект.
- **AC-03.** При стыковке и радиоконтакте действуют прежние ограничения. В сценарии без соответствующих узлов старые обработчики не запускают диалоги принудительно.

- Наблюдаемый вклад тикета подтверждён именованной проверкой выше. Смежные части тех же критериев сверены по карте истории при интеграции.
- Все шаги выполнены в пределах таблицы. Сборка, формат, целевой тест и diff проверены, исходные сбои выделены отдельно. Границы API и инварианты соблюдены, новых скрытых зависимостей нет.

## Self-containment check

Вход — EP-0050-US-0002-TK-0002-campaign-hooks. Результат — вызов общих сцен из событий мира. В таблице перечислены все разрешённые файлы, ожидаемый эффект указан в Tests. Статус относится только к плану.

## Реализация

Стыковка и контакт используют явные роли манифеста. Явно проверены источник команды, обязательная комиссия и повторная проверка синхронизации. Профилям без манифеста оставлен прежний диспетчер. Подпись развязки выбирает граф по подтверждённому результату, при загрузке сверяется тем же правилом. Оба проекта собраны.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0002 по разделу Tests. [Реестр](../../Execution.md).
