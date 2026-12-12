---
epic: EP-0047-rescue-shuttle
story: EP-0047-US-0005-shuttle-controls
ticket: EP-0047-US-0005-TK-0002-commands
title: "Скрытие команд старого корабля"
stage: implemented
approval_kind: delegated-planning
layer: client
depends_on: [EP-0047-US-0005-TK-0001-guard]
files_touched: 4
serves: [AC-02]
created: 2026-12-12T08:41:28Z
revision: 1
---

# Скрытие команд старого корабля

## Why

[Управление без команд носителя и проверка полного полёта](../EP-0047-US-0005-shuttle-controls.md) · **AC-02**. После пересадки нет кнопки и подсказки боевого вылета, F8 не открывает бой, экран корабля не предлагает управление крылом, оператором или найм. Для обычного носителя действия остаются.

## Decisions

«Достаточно внешнего вида на карте и характеристик в интерфейсе корабля.» (запись UTC 2026-12-12T08:41:28Z).

## Assumptions

A-5. Контрольный полёт начинается на паузе с 125 кг топлива, 12 пайками и капитаном. Цель на севере в 1200 км, курс 0°, скорость 1 км/с, первый вход в радиус 200 км. Для проверки самого корабля не нужна сборка сценария «Аврора».

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.MapView.cs` | `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.MapView.cs:18` `private bool CanOpenTacticalBattle => _handle is { Failure: null } && (!PublicDemoProfile.Enabled &#124;&#124;` | Учитывать класс активного корабля в доступности кнопки, подсказки и горячей клавиши. |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.cs` | `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.cs:650` `if (!PublicDemoProfile.Enabled && CanOpenTacticalBattle && _tacticalBattleInputs.ShortcutAvailable && key == _tacticalBattleInputs.TacticalBattle)` | Применить единое условие к пути ввода и отключить остаточные области нажатия. |
| `src/DeepSpaceSaga.Client/UI/Screens/Ship/ShipScreen.cs` | `src/DeepSpaceSaga.Client/UI/Screens/Ship/ShipScreen.cs:63` `public ShipScreen(ShipViewModel model, int torpedoStock,` | Исключить обработку скрытых действий и выбор ранее открытого дрона. |
| `tests/DeepSpaceSaga.Client.Tests/Ep0047Us0005Tk0002Tests.cs` | Новый тест | `HidesCarrierActions` |

## Public API after the change

No API change

## Implementation steps

1. `UI/Screens/GameSession/GameSessionScreen.MapView.cs` — Учитывать класс активного корабля в доступности кнопки, подсказки и горячей клавиши. Не полагаться на один флаг профиля сборки.
2. `UI/Screens/GameSession/GameSessionScreen.cs` — Применить единое условие к пути ввода и отключить остаточные области нажатия.
3. `UI/Screens/Ship/ShipScreen.cs` — Исключить обработку скрытых действий и выбор ранее открытого дрона. Оставить просмотр и возврат на карту.

## Out of scope

Реальная география и замер от аварии принадлежат EP-0048 и EP-0049. Без стыковки и выдачи заказа. Изменения за пределами таблицы исключены.

## Invariants

Смена корпуса не выдаёт крыло, снаряжение, деньги или людей. Старый носитель в собственном сценарии сохраняет свои возможности. Сохранить правила движка [DB/Documentation/01-Requirements/EngineRequirements.md:13–19, 148–152](../../../../Documentation/01-Requirements/EngineRequirements.md).

## Tests

План · `DeepSpaceSaga.Client.Tests` · `Ep0047Us0005Tk0002Tests.HidesCarrierActions`. В headless-проверке подменить подтверждённый снимок носителя на шаттл и обратно. Сравнить действия мыши и клавиатуры, число отправленных боевых запросов на шаттле ноль.

Из корня DSS. Каждый тестовый процесс ограничить 300000 мс с остановкой дерева. Сборка и форматирование относятся к указанному проекту и его зависимостям. Выполнять при реализации в рамках проверок истории.

```powershell
$r = 'D:/DeepSpaceSaga/artifacts/validation/ep-0047/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $r -ErrorAction Stop | Out-Null
$env:TEMP = $env:TMP = $env:DSS_VALIDATION_ROOT = $r
dotnet build tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -m:1 -nr:false
if ($LASTEXITCODE) { throw 'build' }
dotnet format whitespace src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.MapView.cs src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.cs src/DeepSpaceSaga.Client/UI/Screens/Ship/ShipScreen.cs
if ($LASTEXITCODE) { throw 'format' }
dotnet format whitespace tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Client.Tests/Ep0047Us0005Tk0002Tests.cs
if ($LASTEXITCODE) { throw 'format' }
foreach ($profile in @('false')) {
    $dir = Join-Path $r $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $p = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0047Us0005Tk0002Tests.HidesCarrierActions','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx') -RedirectStandardOutput "$dir/test.log" -RedirectStandardError "$dir/test.err"
    if (!$p.WaitForExit(300000)) { $p.Kill($true); throw 'timeout' }
    if ($p.ExitCode) { throw 'test' }
    [xml]$trx = Get-Content -LiteralPath "$dir/focused.trx" -Raw
    if ([int]$trx.TestRun.ResultSummary.Counters.passed -lt 1) { throw 'No passing tests' }
}
git diff --check
```

## Definition of Done

- Выполнены шаги только в пределах Code context. Соблюдены ограничения и заявленная граница API.
- AC-02 подтверждён указанным тестом с ненулевым числом проверок. Сборка и проверка формата проходят либо исходная ошибка записана отдельно.
- Для результата приложены фактические команды и наблюдения. Нет незаписанных допущений и скрытой работы.

## Self-containment check

Входом служит результат `EP-0047-US-0005-TK-0001-guard`. Граница изменения, ожидаемый результат и способ проверки приведены выше. Статус относится к плану. Реализация и приёмка не проводились.

## Реализация

Клавиша и мышь проверяют активный класс до обработки даже между кадрами. Скрытые вкладки и выбор пилота сброшены. Тест использует только поверхность в памяти и отключённое создание нативного окна.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0005 по разделу Tests. [Реестр](../../Execution.md).
