---
epic: EP-0047-rescue-shuttle
story: EP-0047-US-0002-shuttle-capacity
ticket: EP-0047-US-0002-TK-0004-summary
title: "Показ кресел и заполнения трюмов"
stage: implemented
approval_kind: delegated-planning
layer: client
depends_on: [EP-0047-US-0002-TK-0003-labels]
files_touched: 3
serves: [AC-04]
created: 2026-12-12T08:41:28Z
revision: 1
---

# Показ кресел и заполнения трюмов

## Why

[Одно пассажирское место и два контейнера по 500 кг](../EP-0047-US-0002-shuttle-capacity.md) · **AC-04**. В окне корабля игрок видит капитана, свободное либо занятое место, две строки с занятостью и свободной массой каждого контейнера и отдельный бак. Обновление топлива не меняет грузовой остаток.

## Decisions

«Достаточно внешнего вида на карте и характеристик в интерфейсе корабля.» (запись UTC 2026-12-12T08:41:28Z).

## Assumptions

A-2. Кресла используют существующий счётчик мест. Готовность к посадке проверяется независимо от физической вместимости. Контейнеры rescue-a и rescue-b имеют свои ID, заправка не занимает их объём.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/SkiaWindow.cs` | `src/DeepSpaceSaga.Client/UI/SkiaWindow.cs:1768` `await PushModalAsync(new ShipScreen(ShipViewModel.From(carrier), stock, rearm,` | Передать поставщик последнего подтверждённого снимка в ShipScreen, без запроса из рендера. |
| `src/DeepSpaceSaga.Client/UI/Screens/Ship/ShipScreen.cs` | `src/DeepSpaceSaga.Client/UI/Screens/Ship/ShipScreen.cs:63` `public ShipScreen(ShipViewModel model, int torpedoStock,` | Отрисовать отдельную компактную панель по CarrierOperations и InstalledModules для ShipId игрока. |
| `tests/DeepSpaceSaga.Client.Tests/Ep0047Us0002Tk0004Tests.cs` | Новый тест | `ShipShowsTwoHolds` |

## Public API after the change

No API change

## Implementation steps

1. `UI/SkiaWindow.cs` — Передать поставщик последнего подтверждённого снимка в ShipScreen, без запроса из рендера.
2. `UI/Screens/Ship/ShipScreen.cs` — Отрисовать отдельную компактную панель по CarrierOperations и InstalledModules для ShipId игрока. Убрать пустые ячейки крыла. Для старого корабля оставить прежнее представление.

## Out of scope

Без новой торговой услуги, пассажирского задания или интерьера. Готовность по питанию уточняет US-0003. Изменения за пределами таблицы исключены.

## Invariants

Для груза два независимых лимита по 500 кг. Капитан занимает первое кресло, свободное место одно даже при пустом трюме. Сохранить правила движка [DB/Documentation/01-Requirements/EngineRequirements.md:65–73, 82–86](../../../../Documentation/01-Requirements/EngineRequirements.md).

## Tests

План · `DeepSpaceSaga.Client.Tests` · `Ep0047Us0002Tk0004Tests.ShipShowsTwoHolds`. Сверить представление пустого и загруженного судна при 400/500 и 500/500 кг, при 125 и 25 кг топлива. Проверить переключение на носитель без остаточных строк. Локализация из предыдущего тикета.

Из корня DSS. Каждый тестовый процесс ограничить 300000 мс с остановкой дерева. Сборка и форматирование относятся к указанному проекту и его зависимостям. Выполнять при реализации в рамках проверок истории.

```powershell
$r = 'D:/DeepSpaceSaga/artifacts/validation/ep-0047/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $r -ErrorAction Stop | Out-Null
$env:TEMP = $env:TMP = $env:DSS_VALIDATION_ROOT = $r
dotnet build tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -m:1 -nr:false
if ($LASTEXITCODE) { throw 'build' }
dotnet format whitespace src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Client/UI/SkiaWindow.cs src/DeepSpaceSaga.Client/UI/Screens/Ship/ShipScreen.cs
if ($LASTEXITCODE) { throw 'format' }
dotnet format whitespace tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Client.Tests/Ep0047Us0002Tk0004Tests.cs
if ($LASTEXITCODE) { throw 'format' }
foreach ($profile in @('false')) {
    $dir = Join-Path $r $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $p = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0047Us0002Tk0004Tests.ShipShowsTwoHolds','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx') -RedirectStandardOutput "$dir/test.log" -RedirectStandardError "$dir/test.err"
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

Входом служит результат `EP-0047-US-0002-TK-0003-labels`. Граница изменения, ожидаемый результат и способ проверки приведены выше. Статус относится к плану. Реализация и приёмка не проводились.

## Реализация

Панель получает последний снимок буфера, проверяет владельца и выводит оба трюма, места и бак. При смене корабля данные не кэшируются. Обработчики невидимых кнопок будут ограничены в US-0005.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0002 по разделу Tests. [Реестр](../../Execution.md).
