---
epic: EP-0050-scenario-content
story: EP-0050-US-0008-demo-package
ticket: EP-0050-US-0008-TK-0001-move-intro
title: "Вступление"
stage: implemented
approval_kind: delegated-planning
layer: content-data
depends_on: [EP-0050-US-0007-TK-0003-contact-dialogue]
files_touched: 8
serves: [AC-01, AC-02]
created: 2026-12-12T08:43:43Z
revision: 1
---

# Вступление

## Why

[Полный каталог истории прежнего демо](../EP-0050-US-0008-demo-package.md). Перенести весь набор повествования Demo с сохранением идентификаторов.

## Decisions

D. «Все диалоги и сценарные скрипты нужно перенести в папку сценария». По уникальным ресурсам — «да переносим. если они уникальные. подумай некоторые возможно можно будет переиспользовать». Время записи см. в [журнале эпика](../../Documentation.md).

## Assumptions

A. Допустима группировка определений в массивы прежней формы. Перенос файлов и подключение манифеста проверяются вместе в конце истории. Временные ссылки в ходе переноса не являются готовой поставкой.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/Data/Dialogues/demo-opening-ambush.json` | `src/DeepSpaceSaga.Client/Data/Dialogues/demo-opening-ambush.json:2` · `"dialogues": [` | Удалить после эквивалентного переноса |
| `src/DeepSpaceSaga.Client/Data/Dialogues/demo-opening-interrogation.json` | `src/DeepSpaceSaga.Client/Data/Dialogues/demo-opening-interrogation.json:2` · `"dialogues": [` | Удалить после эквивалентного переноса |
| `src/DeepSpaceSaga.Client/Data/Dialogues/demo-opening-refuel.json` | `src/DeepSpaceSaga.Client/Data/Dialogues/demo-opening-refuel.json:2` · `"dialogues": [` | Удалить после эквивалентного переноса |
| `src/DeepSpaceSaga.Client/Scenarios/Demo/Dialogues/opening.json` | Предлагаемый файл, создать к этому шагу или расширить результат предшественника | Объединённый набор Dialogues |
| `tests/DeepSpaceSaga.Client.Tests/Ep0050Us0008Tk0001MoveIntroTests.cs` | Новый набор DeepSpaceSaga.Client.Tests | включая выбор на мостике, допрос и доклад. Сравнить нормализованные определения по ID, повтор и потеря записи запрещены. |
| `src/DeepSpaceSaga.Client/Scenarios/Demo/ScenarioContent.json` | Существующий файл | Подключить перемещённые определения в том же коммите и сохранить запуск Demo при поэтапном переносе |
| `src/DeepSpaceSaga.Engine/Content/EngineContentLoader.cs` | Существующий файл | Подключить перемещённые определения в том же коммите и сохранить запуск Demo при поэтапном переносе |
| `tests/DeepSpaceSaga.Client.Tests/DemoContentProbe.cs` | Существующий файл | Подключить перемещённые определения в том же коммите и сохранить запуск Demo при поэтапном переносе |

Расширение до реализации. Подключить перемещённые определения в том же коммите и сохранить запуск Demo при поэтапном переносе.

## Public API after the change

Проектируемый контракт — Scenarios/Demo/Dialogues/opening.json, массив dialogues без смены ID.

## Implementation steps

1. Перенести demo-opening-ambush, demo-opening-interrogation, demo-opening-refuel в Dialogues/opening.json, сохранив порядок внутри узлов.
2. Сопоставить набор ID с инвентарём и прежним содержимым из базового коммита, убрать старые копии.

## Out of scope

Изменение состава заказов, баланса, локализации и графики.

## Invariants

Активен ровно один сценарный контекст. Невалидный кандидат не меняет мир, язык, кэши или слоты. Без приватных зависимостей между сценариями. Engine применяет эффекты. Требования к авторитету состояния, валидации до замены сессии и повторам команд заданы в `DB/Documentation/01-Requirements/EngineRequirements.md:13–19,44–51`.

## Tests

Проект `DeepSpaceSaga.Client.Tests`, новый набор `Ep0050Us0008Tk0001MoveIntroTests`. Проверка `Ep0050Us0008Tk0001MoveIntroTests.VerifyMoveIntro` — включая выбор на мостике, допрос и доклад. Сравнить нормализованные определения по ID, повтор и потеря записи запрещены.

План после реализации истории из корня DSS. Для долгих наборов запускать по одному методу, лимит процесса 300000 мс с остановкой дерева. Проверить состав TRX и охват всех заявленных случаев.

```powershell
$r = 'D:/DeepSpaceSaga/artifacts/validation/ep-0050/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $r -ErrorAction Stop | Out-Null
$env:TEMP = $env:TMP = $env:DSS_VALIDATION_ROOT = $r
dotnet build tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -m:1 -nr:false
if ($LASTEXITCODE) { throw 'build' }
dotnet format whitespace tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Client.Tests/Ep0050Us0008Tk0001MoveIntroTests.cs
if ($LASTEXITCODE) { throw 'format' }
foreach ($profile in @('false')) {
    $dir = Join-Path $r $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $p = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0050Us0008Tk0001MoveIntroTests.','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx') -RedirectStandardOutput "$dir/test.log" -RedirectStandardError "$dir/test.err"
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

- Наблюдаемый вклад тикета подтверждён именованной проверкой выше. Смежные части тех же критериев сверены по карте истории при интеграции.
- Все шаги выполнены в пределах таблицы. Сборка, формат, целевой тест и diff проверены, исходные сбои выделены отдельно. Границы API и инварианты соблюдены, новых скрытых зависимостей нет.

## Self-containment check

Вход — EP-0050-US-0007-TK-0003-contact-dialogue. Результат — вступление. В таблице перечислены все разрешённые файлы, ожидаемый эффект указан в Tests. Статус относится только к плану.

## Реализация

Сведены определения opening-ambush, opening-interrogation, opening-refuel в Dialogues/opening.json. Нормализованный JSON каждого определения совпал с 9a5fba89. Манифест обновлён синхронно.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0008 по разделу Tests. [Реестр](../../Execution.md).
