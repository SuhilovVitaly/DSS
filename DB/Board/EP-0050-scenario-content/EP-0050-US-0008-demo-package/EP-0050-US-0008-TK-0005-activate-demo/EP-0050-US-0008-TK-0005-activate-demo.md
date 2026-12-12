---
epic: EP-0050-scenario-content
story: EP-0050-US-0008-demo-package
ticket: EP-0050-US-0008-TK-0005-activate-demo
title: "Активация локальных определений"
stage: implemented
approval_kind: delegated-planning
layer: content-data
depends_on: [EP-0050-US-0008-TK-0004-move-quests]
files_touched: 6
serves: [AC-01, AC-02, AC-03]
created: 2026-12-12T08:43:43Z
revision: 1
---

# Активация локальных определений

## Why

[Полный каталог истории прежнего демо](../EP-0050-US-0008-demo-package.md). Перенести весь набор повествования Demo с сохранением идентификаторов.

## Decisions

D. «Все диалоги и сценарные скрипты нужно перенести в папку сценария». По уникальным ресурсам — «да переносим. если они уникальные. подумай некоторые возможно можно будет переиспользовать». Время записи см. в [журнале эпика](../../Documentation.md).

## Assumptions

A. Допустима группировка определений в массивы прежней формы. Перенос файлов и подключение манифеста проверяются вместе в конце истории. Временные ссылки в ходе переноса не являются готовой поставкой.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/Scenarios/Demo/ScenarioContent.json` | Предлагаемый файл, создать к этому шагу или расширить результат предшественника | Полный список |
| `src/DeepSpaceSaga.Client/Settings.json` | `src/DeepSpaceSaga.Client/Settings.json:9` · `"dialogues": "Data/Dialogues",` | Удалить старые пути |
| `tests/DeepSpaceSaga.Client.Tests/Ep0050Us0008Tk0005ActivateDemoTests.cs` | Новый набор DeepSpaceSaga.Client.Tests | 11 диалогов и три задания разрешаются из Demo и _Shared. Установка без прежних каталогов сохраняет все ссылки. |
| `src/DeepSpaceSaga.Engine/Content/EngineContentLoader.cs` | Существующий файл | Удалить переходное чтение приватных файлов из загрузчика и обеих тестовых фикстур |
| `tests/DeepSpaceSaga.Client.Tests/DemoContentProbe.cs` | Существующий файл | Удалить переходное чтение приватных файлов из загрузчика и обеих тестовых фикстур |
| `tests/DeepSpaceSaga.Engine.Tests/DialogueTests.cs` | Существующий файл | Удалить переходное чтение приватных файлов из загрузчика и обеих тестовых фикстур |

Расширение до реализации. Удалить переходное чтение приватных файлов из загрузчика и обеих тестовых фикстур.

## Public API after the change

Проектируемый контракт — Demo/ScenarioContent.json содержит локальные массивы Dialogues/opening.json, jobs.json, ending.json и Quests/jobs.json плюс три импорта.

## Implementation steps

1. Отключить переходный режим отсутствием прежних путей в настройках. Объявить все пути полностью, убрать настройки типов dialogues и quests глобального реестра.
2. Прогнать проверку всех исходных ID из инвентаря, включая ссылки Data/Demo/encounters.json, до и после удаления соседних сценариев.

## Out of scope

Изменение состава заказов, баланса, локализации и графики.

## Invariants

Активен ровно один сценарный контекст. Невалидный кандидат не меняет мир, язык, кэши или слоты. Без приватных зависимостей между сценариями. Engine применяет эффекты. Требования к авторитету состояния, валидации до замены сессии и повторам команд заданы в `DB/Documentation/01-Requirements/EngineRequirements.md:13–19,44–51`.

## Tests

Проект `DeepSpaceSaga.Client.Tests`, новый набор `Ep0050Us0008Tk0005ActivateDemoTests`. Проверка `Ep0050Us0008Tk0005ActivateDemoTests.VerifyActivateDemo` — 11 диалогов и три задания разрешаются из Demo и _Shared. Установка без прежних каталогов сохраняет все ссылки.

План после реализации истории из корня DSS. Для долгих наборов запускать по одному методу, лимит процесса 300000 мс с остановкой дерева. Проверить состав TRX и охват всех заявленных случаев.

```powershell
$r = 'D:/DeepSpaceSaga/artifacts/validation/ep-0050/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $r -ErrorAction Stop | Out-Null
$env:TEMP = $env:TMP = $env:DSS_VALIDATION_ROOT = $r
dotnet build tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -m:1 -nr:false
if ($LASTEXITCODE) { throw 'build' }
dotnet format whitespace tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Client.Tests/Ep0050Us0008Tk0005ActivateDemoTests.cs
if ($LASTEXITCODE) { throw 'format' }
foreach ($profile in @('false')) {
    $dir = Join-Path $r $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $p = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0050Us0008Tk0005ActivateDemoTests.','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx') -RedirectStandardOutput "$dir/test.log" -RedirectStandardError "$dir/test.err"
    if (!$p.WaitForExit(300000)) { $p.Kill($true); throw 'timeout' }
    if ($p.ExitCode) { throw 'test' }
    [xml]$trx = Get-Content -LiteralPath "$dir/focused.trx" -Raw
    if ([int]$trx.TestRun.ResultSummary.Counters.passed -lt 1) { throw 'No passing tests' }
}
git diff --check
```

## Definition of Done

- **AC-01.** Все девять исходных приватных диалогов и две цепочки заданий Demo имеют ровно одного владельца. ID, участники, варианты выбора, эффекты и перекрёстные ссылки сохранены.
- **AC-02.** Загрузка старых узлов вступления, заказов, вызовов и финала разрешает прежние ID без зависимости от соседнего сценария.
- **AC-03.** После переноса убрать Data/Dialogues и Data/Quests из источников настройки. В чистом каталоге доступны 11 диалогов и 3 задания Demo с общими импортами.

- Наблюдаемый вклад тикета подтверждён именованной проверкой выше. Смежные части тех же критериев сверены по карте истории при интеграции.
- Все шаги выполнены в пределах таблицы. Сборка, формат, целевой тест и diff проверены, исходные сбои выделены отдельно. Границы API и инварианты соблюдены, новых скрытых зависимостей нет.

## Self-containment check

Вход — EP-0050-US-0008-TK-0004-move-quests. Результат — активация локальных определений. В таблице перечислены все разрешённые файлы, ожидаемый эффект указан в Tests. Статус относится только к плану.

## Реализация

Манифест Demo подключает все перенесённые данные. Settings больше не указывает глобальные пути. Старые поля принимаются для совместимости с профилями, обращения к ним удалены. Клиент собран в отдельный чистый выход clean8.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0008 по разделу Tests. [Реестр](../../Execution.md).
