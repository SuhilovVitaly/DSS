---
epic: EP-0049-aurora-sabotage
story: EP-0049-US-0006-rescue-retry
ticket: EP-0049-US-0006-TK-0001-retry-api
title: "Контракт безопасного повтора"
stage: implemented
approval_kind: delegated-planning
layer: contracts
depends_on: [EP-0049-US-0004-TK-0004-camera-reset]
files_touched: 2
serves: [AC-01, AC-02, AC-03]
created: 2026-12-12T08:43:25Z
revision: 1
---

# Контракт безопасного повтора

## Why

Позволить повторить путь после исчерпания топлива без нового боя и допроса. [История](../EP-0049-US-0006-rescue-retry.md).

## Decisions

- D-5 · «При передаче шаттла сохранить отдельную точку «После спасения». По выбору игрока повторить полёт с неё.» Записано при ревью 2026-12-12T08:43:25Z.

## Assumptions

A-6 · Имя campaign-rescue, путь Checkpoints/<campaignRunId>/campaign-rescue.json внутри корня сохранений ветки. Открытие доступно из текущего спасённого мира, в том числе продолженного после перезапуска. EP-0051 маршрутизирует debug в DebugSaves/<scenarioId>/. Запись после спасения остаётся отдельной от штатной автозаписи закрытия сцены.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Contracts/IGameSessionConnection.cs` | `src/DeepSpaceSaga.Contracts/IGameSessionConnection.cs:10` контракт подключения к игре | Предусмотреть явное асинхронное открытие проверенного кандидата текущего прохождения, повтор записи при ошибке и состояние доступности. Реализации без этой функции возвращают недоступность. |
| `tests/DeepSpaceSaga.Contracts.Tests/Aurora/Ep0049Us0006Tk0001Tests.cs` | Новый тест в DeepSpaceSaga.Contracts.Tests | `Ep0049Us0006Tk0001Tests.RetryContract` — Соединение без поддержки возвращает Unavailable и явный отказ. Второе соединение проверяется до замены первого, отмена не закрывает действующее. |

## Public API after the change

Предлагаемый контракт или граница изменения. Предлагаются RescueCheckpointStatus { Unavailable, Pending, Ready, Failed }, IGameSessionConnection.RescueStatus, ValueTask RetryRescueWriteAsync(CancellationToken token), ValueTask<IGameSessionConnection> OpenRescueAsync(CancellationToken token). Без передачи пути или мира от UI.

## Implementation steps

1. Предусмотреть явное асинхронное открытие проверенного кандидата текущего прохождения, повтор записи при ошибке и состояние доступности. Реализации без этой функции возвращают недоступность.
2. Проверить `Ep0049Us0006Tk0001Tests.RetryContract` по случаям ниже.

## Out of scope

Кнопки перехода к отладочным точкам, автоматический откат, новая выдача топлива в текущем мире. Изменения вне указанного слоя и таблицы исключены.

## Invariants

Ограничить новые правила сценарием aurora в рабочей сборке. Хранить состояние в Engine, не применять эффект повторно при доставке команды или загрузке. Проверять кандидата до замены мира (`DB/Documentation/01-Requirements/EngineRequirements.md:13–19,43–51,150–152`).

## Tests

План для `DeepSpaceSaga.Contracts.Tests` из корня DSS. Новый тест `Ep0049Us0006Tk0001Tests.RetryContract` — Соединение без поддержки возвращает Unavailable и явный отказ. Второе соединение проверяется до замены первого, отмена не закрывает действующее.

Запускать по завершении истории с внешним ограничением дерева каждого тестового процесса 300000 мс. При таймауте остановить дерево, записать ошибку. Проверить формат затронутых файлов C# в соответствующем проекте. Тесты и сборка при планировании не выполнялись.

```powershell
$r = 'D:/DeepSpaceSaga/artifacts/validation/ep-0049/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $r -ErrorAction Stop | Out-Null
$env:TEMP = $env:TMP = $env:DSS_VALIDATION_ROOT = $r
dotnet build tests/DeepSpaceSaga.Contracts.Tests/DeepSpaceSaga.Contracts.Tests.csproj -m:1 -nr:false
if ($LASTEXITCODE) { throw 'build' }
dotnet format whitespace src/DeepSpaceSaga.Contracts/DeepSpaceSaga.Contracts.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Contracts/IGameSessionConnection.cs
if ($LASTEXITCODE) { throw 'format' }
dotnet format whitespace tests/DeepSpaceSaga.Contracts.Tests/DeepSpaceSaga.Contracts.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Contracts.Tests/Aurora/Ep0049Us0006Tk0001Tests.cs
if ($LASTEXITCODE) { throw 'format' }
foreach ($profile in @('false')) {
    $dir = Join-Path $r $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $p = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Contracts.Tests/DeepSpaceSaga.Contracts.Tests.csproj','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0049Us0006Tk0001Tests.RetryContract','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx') -RedirectStandardOutput "$dir/test.log" -RedirectStandardError "$dir/test.err"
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

Входы — `EP-0049-US-0004-TK-0004-camera-reset`. Состав работы задан таблицей файлов, проверяемый результат — `Ep0049Us0006Tk0001Tests.RetryContract`. При расхождении поставленного контракта и плана сначала синхронизировать карточку с фактическим владельцем.

## Реализация

Контракт передаёт только состояние и новое соединение. Старая реализация явно отказывает или обрабатывает отмену, текущее соединение остаётся рабочим.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0006 по разделу Tests. [Реестр](../../Execution.md).
