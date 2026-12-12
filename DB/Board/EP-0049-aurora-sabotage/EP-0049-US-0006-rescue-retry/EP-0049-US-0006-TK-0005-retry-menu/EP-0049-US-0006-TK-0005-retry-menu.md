---
epic: EP-0049-aurora-sabotage
story: EP-0049-US-0006-rescue-retry
ticket: EP-0049-US-0006-TK-0005-retry-menu
title: "Повторить полёт из текущей кампании"
stage: implemented
approval_kind: delegated-planning
layer: client
depends_on: [EP-0049-US-0006-TK-0004-retry-labels]
files_touched: 5
serves: [AC-01, AC-02, AC-03]
created: 2026-12-12T08:43:25Z
revision: 1
---

# Повторить полёт из текущей кампании

## Why

Позволить повторить путь после исчерпания топлива без нового боя и допроса. [История](../EP-0049-US-0006-rescue-retry.md).

## Decisions

- D-5 · «При передаче шаттла сохранить отдельную точку «После спасения». По выбору игрока повторить полёт с неё.» Записано при ревью 2026-12-12T08:43:25Z.

## Assumptions

A-6 · Имя campaign-rescue, путь Checkpoints/<campaignRunId>/campaign-rescue.json внутри корня сохранений ветки. Открытие доступно из текущего спасённого мира, в том числе продолженного после перезапуска. EP-0051 маршрутизирует debug в DebugSaves/<scenarioId>/. Запись после спасения остаётся отдельной от штатной автозаписи закрытия сцены.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/Screens/GameMenu/GameMenuScreen.cs` | `src/DeepSpaceSaga.Client/UI/Screens/GameMenu/GameMenuScreen.cs:26` построение меню приостановленной игры | Предложить «После спасения» при доступной точке, запросить подтверждение. Показывать причину недоступности, повтор записи и состояние ожидания. |
| `src/DeepSpaceSaga.Client/UI/Screens/IScreen.cs` | `src/DeepSpaceSaga.Client/UI/Screens/IScreen.cs:41` события экранов | Добавить события подтверждения и повтора записи, исключить дубли при удержании кнопки. |
| `src/DeepSpaceSaga.Client/UI/SkiaWindow.cs` | `src/DeepSpaceSaga.Client/UI/SkiaWindow.cs:1625` выбор терминального экрана | Заблокировать отправку первого приказа в Pending/Failed, предоставить повтор. Открыть кандидата асинхронно, проверить подключение и заменить сессию один раз. При отказе вернуть управление прежней сессии. |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.cs` | `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.cs:14` экран карты | При потере тяги вывести подсказку о ручном выборе через меню, без автоматической загрузки. |
| `tests/DeepSpaceSaga.Client.Tests/Aurora/Ep0049Us0006Tk0005Tests.cs` | Новый тест в DeepSpaceSaga.Client.Tests | `Ep0049Us0006Tk0005Tests.RetryChoice` — Потерять тягу, отменить возврат, затем подтвердить. Проверить экран, полные запасы, прежнюю личность, паузу и отсутствие допроса. Испытать повреждение файла и повтор записи из Failed. |

## Public API after the change

Предлагаемый контракт или граница изменения. Читать IGameSessionConnection.RescueStatus через GameSessionHandle.Connection, вызывать OpenRescueAsync и RetryRescueWriteAsync из TK-0001. Внутренние события RetryRescueWrite и ConfirmRescueLoad.

## Implementation steps

1. Предложить «После спасения» при доступной точке, запросить подтверждение. Показывать причину недоступности, повтор записи и состояние ожидания.
2. Добавить события подтверждения и повтора записи, исключить дубли при удержании кнопки.
3. Заблокировать отправку первого приказа в Pending/Failed, предоставить повтор. Открыть кандидата асинхронно, проверить подключение и заменить сессию один раз. При отказе вернуть управление прежней сессии.
4. При потере тяги вывести подсказку о ручном выборе через меню, без автоматической загрузки.
5. Проверить `Ep0049Us0006Tk0005Tests.RetryChoice` по случаям ниже.

## Out of scope

Кнопки перехода к отладочным точкам, автоматический откат, новая выдача топлива в текущем мире. Изменения вне указанного слоя и таблицы исключены.

## Invariants

Ограничить новые правила сценарием aurora в рабочей сборке. Хранить состояние в Engine, не применять эффект повторно при доставке команды или загрузке. Проверять кандидата до замены мира (`DB/Documentation/01-Requirements/EngineRequirements.md:13–19,43–51,150–152`).

## Tests

План для `DeepSpaceSaga.Client.Tests` из корня DSS. Новый тест `Ep0049Us0006Tk0005Tests.RetryChoice` — Потерять тягу, отменить возврат, затем подтвердить. Проверить экран, полные запасы, прежнюю личность, паузу и отсутствие допроса. Испытать повреждение файла и повтор записи из Failed.

Запускать по завершении истории с внешним ограничением дерева каждого тестового процесса 300000 мс. При таймауте остановить дерево, записать ошибку. Проверить формат затронутых файлов C# в соответствующем проекте. Тесты и сборка при планировании не выполнялись.

```powershell
$r = 'D:/DeepSpaceSaga/artifacts/validation/ep-0049/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $r -ErrorAction Stop | Out-Null
$env:TEMP = $env:TMP = $env:DSS_VALIDATION_ROOT = $r
dotnet build tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -m:1 -nr:false
if ($LASTEXITCODE) { throw 'build' }
dotnet format whitespace src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Client/UI/Screens/GameMenu/GameMenuScreen.cs src/DeepSpaceSaga.Client/UI/Screens/IScreen.cs src/DeepSpaceSaga.Client/UI/SkiaWindow.cs src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.cs
if ($LASTEXITCODE) { throw 'format' }
dotnet format whitespace tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Client.Tests/Aurora/Ep0049Us0006Tk0005Tests.cs
if ($LASTEXITCODE) { throw 'format' }
foreach ($profile in @('false')) {
    $dir = Join-Path $r $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $p = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0049Us0006Tk0005Tests.RetryChoice','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx') -RedirectStandardOutput "$dir/test.log" -RedirectStandardError "$dir/test.err"
    if (!$p.WaitForExit(300000)) { $p.Kill($true); throw 'timeout' }
    if ($p.ExitCode) { throw 'test' }
    [xml]$trx = Get-Content -LiteralPath "$dir/focused.trx" -Raw
    if ([int]$trx.TestRun.ResultSummary.Counters.passed -lt 1) { throw 'No passing tests' }
}
git diff --check
```

## Definition of Done

- **AC-01** До первого приказа доступна проверенная запись на паузе с точным состоянием передачи. Ручной слот, быстрое сохранение и обычное «Продолжить» используют прежний механизм. Последующий полёт и повторная загрузка не меняют точку.
- **AC-02** После исчерпания топлива нет автоматического возврата. Явный выбор возвращает тот же мир, прежний курс, время, баланс, 125 кг топлива, 12 пайков и пустые контейнеры. Нет повторной сцены, потерь или наград.
- **AC-03** При сбое записи видны ошибка и повтор без повторной катастрофы. Повреждённый файл и чужая кампания не меняют мир. Отладка не читает и не перезаписывает обычную точку.

- Вклад тикета проверен указанным тестом. Для совместных критериев целое проверяется по карте истории.
- Все шаги, границы файлов, контракт и инварианты соблюдены. Сборка и проверка формата прошли либо исходное падение выделено отдельно. Проверки, фактический diff и допущения отражены в Board.

## Self-containment check

Входы — `EP-0049-US-0006-TK-0004-retry-labels`. Состав работы задан таблицей файлов, проверяемый результат — `Ep0049Us0006Tk0005Tests.RetryChoice`. При расхождении поставленного контракта и плана сначала синхронизировать карточку с фактическим владельцем.

## Реализация

Слот неактивных настроек в полёте Aurora отдан восстановлению. Выбор требует подтверждения, отмена не заменяет сессию. Сбой записи допускает повтор, при ошибке чтения остаётся текущий экран.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0006 по разделу Tests. [Реестр](../../Execution.md).
