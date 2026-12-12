---
epic: EP-0050-scenario-content
story: EP-0050-US-0007-common-events
ticket: EP-0050-US-0007-TK-0003-contact-dialogue
title: "Радиодоклад без утечек сюжета"
stage: implemented
approval_kind: delegated-planning
layer: content-data
depends_on: [EP-0050-US-0007-TK-0002-port-dialogue]
files_touched: 12
serves: [AC-01, AC-02, AC-03]
created: 2026-12-12T08:52:17Z
revision: 1
---

# Радиодоклад без утечек сюжета

## Why

[Стыковка и радиоконтакт в подключивших их мирах](../EP-0050-US-0007-common-events.md). Диалоги общих механик должны иметь владельца, включая сценарии без кампании.

## Decisions

D. «Все диалоги и сценарные скрипты нужно перенести в папку сценария». По уникальным ресурсам — «да переносим. если они уникальные. подумай некоторые возможно можно будет переиспользовать». Время записи см. в [журнале эпика](../../Documentation.md).

## Assumptions

A. Общие определения лежат в Scenarios/_Shared без scenario.json, только через явный импорт shared:. Для сценария без манифеста сохраняется минимальный профиль стыковки при наличии станции с диспетчером. Для явных пустых списков нет импорта.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/Data/Dialogues/sensor-pirate-contact.json` | `src/DeepSpaceSaga.Client/Data/Dialogues/sensor-pirate-contact.json:2` · `"dialogues": [` | Убрать после переноса |
| `src/DeepSpaceSaga.Client/Scenarios/_Shared/Dialogues/sensor-pirate-contact.json` | Предлагаемый файл, создать к этому шагу или расширить результат предшественника | Определение контакта |
| `src/DeepSpaceSaga.Client/Scenarios/Demo/ScenarioContent.json` | Предлагаемый файл, создать к этому шагу или расширить результат предшественника | Список общих импортов |
| `tests/DeepSpaceSaga.Client.Tests/Ep0050Us0007Tk0003ContactDialogueTests.cs` | Новый набор DeepSpaceSaga.Client.Tests | общие ID уникальны, Demo получает три импорта, мир без событий не получает сюжет, библиотека не имеет scenario.json. |
| `src/DeepSpaceSaga.Client/Scenarios/Default/ScenarioContent.json` | Новый файл | Зафиксировать явные импорты всех восьми пакетов и сохранить проверку приватных определений до отключения старых настроек |
| `src/DeepSpaceSaga.Client/Scenarios/Default_500/ScenarioContent.json` | Новый файл | Зафиксировать явные импорты всех восьми пакетов и сохранить проверку приватных определений до отключения старых настроек |
| `src/DeepSpaceSaga.Client/Scenarios/Docked/ScenarioContent.json` | Новый файл | Зафиксировать явные импорты всех восьми пакетов и сохранить проверку приватных определений до отключения старых настроек |
| `src/DeepSpaceSaga.Client/Scenarios/Undocked/ScenarioContent.json` | Новый файл | Зафиксировать явные импорты всех восьми пакетов и сохранить проверку приватных определений до отключения старых настроек |
| `src/DeepSpaceSaga.Client/Scenarios/MarketProfiles/ScenarioContent.json` | Новый файл | Зафиксировать явные импорты всех восьми пакетов и сохранить проверку приватных определений до отключения старых настроек |
| `src/DeepSpaceSaga.Client/Scenarios/PlayerShipOnly/ScenarioContent.json` | Новый файл | Зафиксировать явные импорты всех восьми пакетов и сохранить проверку приватных определений до отключения старых настроек |
| `src/DeepSpaceSaga.Client/Scenarios/Tutorial/ScenarioContent.json` | Новый файл | Зафиксировать явные импорты всех восьми пакетов и сохранить проверку приватных определений до отключения старых настроек |
| `tests/DeepSpaceSaga.Client.Tests/DemoContentProbe.cs` | Существующий файл | Зафиксировать явные импорты всех восьми пакетов и сохранить проверку приватных определений до отключения старых настроек |

Расширение до реализации. Зафиксировать явные импорты всех восьми пакетов и сохранить проверку приватных определений до отключения старых настроек.

## Public API after the change

Проектируемый контракт — shared:Dialogues/sensor-pirate-contact.json, прежний dialogue.sensor-pirate-contact.

## Implementation steps

1. Перенести доклад в общий пакет. Перечислить импорты стыковки, цели и контакта в описании Demo.
2. Проверить все восемь исходных каталогов из инвентаря эпика, включая скрытый Tutorial.

## Out of scope

Дублирование общих материалов и публикация библиотеки как игровой карты.

## Invariants

Активен ровно один сценарный контекст. Невалидный кандидат не меняет мир, язык, кэши или слоты. Без приватных зависимостей между сценариями. Engine применяет эффекты. Требования к авторитету состояния, валидации до замены сессии и повторам команд заданы в `DB/Documentation/01-Requirements/EngineRequirements.md:13–19,44–51`.

## Tests

Проект `DeepSpaceSaga.Client.Tests`, новый набор `Ep0050Us0007Tk0003ContactDialogueTests`. Проверка `Ep0050Us0007Tk0003ContactDialogueTests.VerifyContactDialogue` — общие ID уникальны, Demo получает три импорта, мир без событий не получает сюжет, библиотека не имеет scenario.json.

План после реализации истории из корня DSS. Для долгих наборов запускать по одному методу, лимит процесса 300000 мс с остановкой дерева. Проверить состав TRX и охват всех заявленных случаев.

```powershell
$r = 'D:/DeepSpaceSaga/artifacts/validation/ep-0050/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $r -ErrorAction Stop | Out-Null
$env:TEMP = $env:TMP = $env:DSS_VALIDATION_ROOT = $r
dotnet build tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -m:1 -nr:false
if ($LASTEXITCODE) { throw 'build' }
dotnet format whitespace tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Client.Tests/Ep0050Us0007Tk0003ContactDialogueTests.cs
if ($LASTEXITCODE) { throw 'format' }
foreach ($profile in @('false')) {
    $dir = Join-Path $r $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $p = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0050Us0007Tk0003ContactDialogueTests.','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx') -RedirectStandardOutput "$dir/test.log" -RedirectStandardError "$dir/test.err"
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
- **AC-03.** После удаления прежних общих файлов два поддерживаемых мира используют один оригинал каждого общего диалога, включая связанную цель прибытия.

- Наблюдаемый вклад тикета подтверждён именованной проверкой выше. Смежные части тех же критериев сверены по карте истории при интеграции.
- Все шаги выполнены в пределах таблицы. Сборка, формат, целевой тест и diff проверены, исходные сбои выделены отдельно. Границы API и инварианты соблюдены, новых скрытых зависимостей нет.

## Self-containment check

Вход — EP-0050-US-0007-TK-0002-port-dialogue. Результат — радиодоклад без утечек сюжета. В таблице перечислены все разрешённые файлы, ожидаемый эффект указан в Tests. Статус относится только к плану.

## Реализация

Манифесты заданы по фактическим механикам. Demo получает три импорта, PlayerShipOnly оставлен пустым, остальные получают стыковку и цель, включая MarketProfiles со станциями. Радиосводка перенесена побайтно. Тесты до US-0008 используют приватные определения по активности прежних настроек.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0007 по разделу Tests. [Реестр](../../Execution.md).
