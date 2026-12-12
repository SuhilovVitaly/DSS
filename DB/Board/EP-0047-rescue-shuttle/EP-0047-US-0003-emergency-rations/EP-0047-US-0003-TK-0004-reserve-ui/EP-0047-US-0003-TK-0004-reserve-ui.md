---
epic: EP-0047-rescue-shuttle
story: EP-0047-US-0003-emergency-rations
ticket: EP-0047-US-0003-TK-0004-reserve-ui
title: "Счётчик аварийного питания"
stage: implemented
approval_kind: delegated-planning
layer: client
depends_on: [EP-0047-US-0003-TK-0003-readiness]
files_touched: 2
serves: [AC-04]
created: 2026-12-12T08:41:28Z
revision: 1
---

# Счётчик аварийного питания

## Why

[Аварийное питание без потери грузового места](../EP-0047-US-0003-emergency-rations.md) · **AC-04**. Экран корабля показывает остаток аварийных пайков отдельно от товаров на обоих языках. После загрузки отображается фактический остаток.

## Decisions

«12 пайков в отдельном аварийном запасе. Оба грузовых контейнера полностью свободны, потребуется новое правило хранения.» (запись UTC 2026-12-12T08:41:28Z).

## Assumptions

A-3. Аварийную укладку расходовать до обычных пайков, чтобы не продавать и не оценивать её как торговый груз. Календарная граница 12 часов общая для мира. В рейсе проверять границы интервала (начало, конец].

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/Screens/Ship/ShipScreen.cs` | `src/DeepSpaceSaga.Client/UI/Screens/Ship/ShipScreen.cs:63` `public ShipScreen(ShipViewModel model, int torpedoStock,` | Читать EmergencyRations из текущей проекции, сверять ShipId, локализовать Ship.Rescue.Reserve. |
| `tests/DeepSpaceSaga.Client.Tests/Ep0047Us0003Tk0004Tests.cs` | Новый тест | `ReserveDoesNotFillCargo` |

## Public API after the change

No API change

## Implementation steps

1. `UI/Screens/Ship/ShipScreen.cs` — Читать EmergencyRations из текущей проекции, сверять ShipId, локализовать Ship.Rescue.Reserve. При наличии LifeSupportReason из PassengerCapacity отображать локализованную причину запрета посадки Ship.Rescue.FoodShortage при дефиците пайков. На обычном корабле скрывать строку.

## Out of scope

Без пополнения аварийной укладки, смерти от голода и изменения тарифов. Изменения за пределами таблицы исключены.

## Invariants

Запас нельзя продать, выгрузить или превратить в товар. В расчёте места и питания один человек учитывается один раз. Сохранить правила движка [DB/Documentation/01-Requirements/EngineRequirements.md:21–38, 82–86](../../../../Documentation/01-Requirements/EngineRequirements.md).

## Tests

План · `DeepSpaceSaga.Client.Tests` · `Ep0047Us0003Tk0004Tests.ReserveDoesNotFillCargo`. Подать через экран снимки со значениями 12, 11 и 0, другой ShipId и null. Остаток трюмов не меняется.

Из корня DSS. Каждый тестовый процесс ограничить 300000 мс с остановкой дерева. Сборка и форматирование относятся к указанному проекту и его зависимостям. Выполнять при реализации в рамках проверок истории.

```powershell
$r = 'D:/DeepSpaceSaga/artifacts/validation/ep-0047/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $r -ErrorAction Stop | Out-Null
$env:TEMP = $env:TMP = $env:DSS_VALIDATION_ROOT = $r
dotnet build tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -m:1 -nr:false
if ($LASTEXITCODE) { throw 'build' }
dotnet format whitespace src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Client/UI/Screens/Ship/ShipScreen.cs
if ($LASTEXITCODE) { throw 'format' }
dotnet format whitespace tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Client.Tests/Ep0047Us0003Tk0004Tests.cs
if ($LASTEXITCODE) { throw 'format' }
foreach ($profile in @('false')) {
    $dir = Join-Path $r $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $p = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0047Us0003Tk0004Tests.ReserveDoesNotFillCargo','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx') -RedirectStandardOutput "$dir/test.log" -RedirectStandardError "$dir/test.err"
    if (!$p.WaitForExit(300000)) { $p.Kill($true); throw 'timeout' }
    if ($p.ExitCode) { throw 'test' }
    [xml]$trx = Get-Content -LiteralPath "$dir/focused.trx" -Raw
    if ([int]$trx.TestRun.ResultSummary.Counters.passed -lt 1) { throw 'No passing tests' }
}
git diff --check
```

## Definition of Done

- Выполнены шаги только в пределах Code context. Соблюдены ограничения и заявленная граница API.
- AC-04 подтверждён указанным тестом с ненулевым числом проверок. Сборка и проверка формата проходят либо исходная ошибка записана отдельно.
- Для результата приложены фактические команды и наблюдения. Нет незаписанных допущений и скрытой работы.

## Self-containment check

Входом служит результат `EP-0047-US-0003-TK-0003-readiness`. Граница изменения, ожидаемый результат и способ проверки приведены выше. Статус относится к плану. Реализация и приёмка не проводились.

## Реализация

Панель сверяет владельца укладки и показывает причину отказа в посадке из расчёта движка. Смена снимка не меняет показания контейнеров.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0003 по разделу Tests. [Реестр](../../Execution.md).
