---
epic: EP-0047-rescue-shuttle
story: EP-0047-US-0005-shuttle-controls
ticket: EP-0047-US-0005-TK-0003-shuttle-check
title: "Контрольный перелёт через локальную сессию"
stage: implemented
approval_kind: delegated-planning
layer: local-client
depends_on: [EP-0047-US-0005-TK-0002-commands]
files_touched: 3
serves: [AC-03]
created: 2026-12-12T08:41:28Z
revision: 1
---

# Контрольный перелёт через локальную сессию

## Why

[Управление без команд носителя и проверка полного полёта](../EP-0047-US-0005-shuttle-controls.md) · **AC-03**. В контрольном мире за 1 000 000 мс движения на 100× капитан преодолевает 1000 км. При старте календаря с нуля после полёта в баке 25 кг, в укладке 6 пайков, оба трюма пусты, второе кресло свободно. Продолжение из файла даёт тот же результат.

## Decisions

«По пройденному пути, включая манёвры. Топлива хватает с запасом на прямой маршрут, при долгом отклонении можно остаться без тяги.» (запись UTC 2026-12-12T08:41:28Z).

## Assumptions

A-5. Контрольный полёт начинается на паузе с 125 кг топлива, 12 пайками и капитаном. Цель на севере в 1200 км, курс 0°, скорость 1 км/с, первый вход в радиус 200 км. Для проверки самого корабля не нужна сборка сценария «Аврора».

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine.LocalClient/SnapshotMailbox.cs` | `src/DeepSpaceSaga.Engine.LocalClient/SnapshotMailbox.cs:14` `internal void Publish(AuthoritativeSnapshot snapshot)` | Проверить передачу последней проекции с ShipId при объединении событий. |
| `src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.cs` | `src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.cs:427` `public async IAsyncEnumerable<AuthoritativeSnapshot> ReadSnapshotsAsync(` | Проверить границы чтения подтверждённых снимков и записи стабильного слота. |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0047Us0005Tk0003Tests.cs` | Новый тест | `RoundTripsShuttleJourney` |

## Public API after the change

No API change

## Implementation steps

1. `SnapshotMailbox.cs` — Проверить передачу последней проекции с ShipId при объединении событий. Если снимок сохраняется целиком, production-код оставить без изменений.
2. `LocalGameSessionConnection.cs` — Проверить границы чтения подтверждённых снимков и записи стабильного слота. Допустима только правка потери полей шаттла, если воспроизведена.

## Out of scope

Реальная география и замер от аварии принадлежат EP-0048 и EP-0049. Без стыковки и выдачи заказа. Изменения за пределами таблицы исключены.

## Invariants

Смена корпуса не выдаёт крыло, снаряжение, деньги или людей. Старый носитель в собственном сценарии сохраняет свои возможности. Сохранить правила движка [DB/Documentation/01-Requirements/EngineRequirements.md:13–19, 148–152](../../../../Documentation/01-Requirements/EngineRequirements.md).

## Tests

План · `DeepSpaceSaga.Engine.Tests` · `Ep0047Us0005Tk0003Tests.RoundTripsShuttleJourney`. Через настоящую локальную сессию и файлы слотов сравнить непрерывный полёт и паузу с перезагрузкой через 502 500 физических мс. Остаток на границе 74,75 кг. Использовать управляемое время и точку на 1200 км строго впереди, контроль на расстоянии 200 км. При касании порога нет стыковки и платы. Отрезки продвигать детерминированно в Engine, в точках проверки передавать поставленный на паузу Engine в LocalGameSessionConnection, сверять реальные файлы и снимки, не измерять время через Sleep.

Из корня DSS. Каждый тестовый процесс ограничить 300000 мс с остановкой дерева. Сборка и форматирование относятся к указанному проекту и его зависимостям. Выполнять при реализации в рамках проверок истории.

```powershell
$r = 'D:/DeepSpaceSaga/artifacts/validation/ep-0047/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $r -ErrorAction Stop | Out-Null
$env:TEMP = $env:TMP = $env:DSS_VALIDATION_ROOT = $r
dotnet build tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj -m:1 -nr:false
if ($LASTEXITCODE) { throw 'build' }
dotnet format whitespace src/DeepSpaceSaga.Engine.LocalClient/DeepSpaceSaga.Engine.LocalClient.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Engine.LocalClient/SnapshotMailbox.cs src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.cs
if ($LASTEXITCODE) { throw 'format' }
dotnet format whitespace tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Engine.Tests/Ep0047Us0005Tk0003Tests.cs
if ($LASTEXITCODE) { throw 'format' }
foreach ($profile in @('false')) {
    $dir = Join-Path $r $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $p = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0047Us0005Tk0003Tests.RoundTripsShuttleJourney','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx') -RedirectStandardOutput "$dir/test.log" -RedirectStandardError "$dir/test.err"
    if (!$p.WaitForExit(300000)) { $p.Kill($true); throw 'timeout' }
    if ($p.ExitCode) { throw 'test' }
    [xml]$trx = Get-Content -LiteralPath "$dir/focused.trx" -Raw
    if ([int]$trx.TestRun.ResultSummary.Counters.passed -lt 1) { throw 'No passing tests' }
}
git diff --check
```

## Definition of Done

- Выполнены шаги только в пределах Code context. Соблюдены ограничения и заявленная граница API.
- AC-03 подтверждён указанным тестом с ненулевым числом проверок. Сборка и проверка формата проходят либо исходная ошибка записана отдельно.
- Для результата приложены фактические команды и наблюдения. Нет незаписанных допущений и скрытой работы.

## Self-containment check

Входом служит результат `EP-0047-US-0005-TK-0002-commands`. Граница изменения, ожидаемый результат и способ проверки приведены выше. Статус относится к плану. Реализация и приёмка не проводились.

## Реализация

Проверены чтение снимка через mailbox, файловый слот и восстановление управляемого времени. В обеих точках передаётся остановленный мир. Отсутствие потери полей проверяется без изменения транспорта. Станция в контрольном мире, стыковка не запрашивается.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0005 по разделу Tests. [Реестр](../../Execution.md).
