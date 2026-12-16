---
epic: EP-0055-navigation-commands
story: EP-0055-US-0005-goto
ticket: EP-0055-US-0005-TK-0002-execute-goto
title: "Завершать заход только после полной остановки"
stage: approved
layer: engine
test_project: DeepSpaceSaga.Engine.Tests
depends_on: [EP-0055-US-0005-TK-0001-arrival-plan]
files_touched: 4
serves: [AC-1, AC-2, AC-3]
created: 2026-12-14T16:13:12Z
previous_approval: workflow
revision: 3
approval: workflow
---

# Завершать заход только после полной остановки

## Why

[История US-0005](../EP-0055-US-0005-goto.md) · [Эпик EP-0055](../../Documentation.md) · Требуются [US-0005/TK-0001](../../EP-0055-US-0005-goto/EP-0055-US-0005-TK-0001-arrival-plan/EP-0055-US-0005-TK-0001-arrival-plan.md).

Как капитан, я выбираю точку и режим Go To. Компьютер трогается с места, выходит на курс и начинает торможение с учётом оставшегося пути. По прибытии корабль остаётся в выбранной точке.

Проверять переходы мира и авторитетный результат команды. Выделенная часть критерия относится к слою `engine`.

## Decisions

Историческое утверждение US-0005 от 2026-12-14T15:38:40Z — «утверждаю».

[Поручение D-4](../../Documentation.md#сокращение-команд) — сократить и оптимизировать команды.

2026-12-16T07:35:30Z · «Создай все без моего утверждения и дай мне результат как саммари сторис с пояснением того что в них». Поручение относится к подготовке полного плана. Индивидуального согласования содержания не было.

## Assumptions

Граница текущей истории. Go To — один участок «Маршрута» с остановкой. Повторно использовать этот же финиш на последней точке длинного пути и для назначения из журнала. Самостоятельную команду GoTo не регистрировать.

A-1. Применять подтверждённую позу на времени движения и передавать причину через состояние приказа или штатную квитанцию. Схема данных приведена в [US-0001/TK-0001](../../EP-0055-US-0001-orders/EP-0055-US-0001-TK-0001-flight-dto/EP-0055-US-0001-TK-0001-flight-dto.md).

## Code context

Пути от корня DSS. Исходные ориентиры сверены по рабочему дереву при HEAD `cb376a7fd`. Новые файлы зависимостей должны появиться к началу тикета.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.FlightOrders.cs` | Запланирован в `EP-0055-US-0001-TK-0003-orders` | Подключить финиш Route с остановкой (GoTo) к проверке, прерыванию и продвижению приказа |
| `src/DeepSpaceSaga.Engine/SimulationEngine.GoTo.cs` | Новый файл в этом тикете | Зафиксировать X/Y без дальнейшего сопровождения объекта |
| `src/DeepSpaceSaga.Engine/SimulationEngine.FlightSave.cs` | Запланирован в `EP-0055-US-0001-TK-0004-persist` | Восстановить цель, участок захода, прогресс и фазу торможения |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0055Us0005Tk0002Tests.cs` | Новый файл в этом тикете | Именованные тесты результата |

## Public API after the change

No API change. Изменения ограничены внутренней реализацией и тестами.

## Implementation steps

1. `SimulationEngine.FlightOrders.cs` — Подключить финиш Route с остановкой (GoTo) к проверке, прерыванию и продвижению приказа. Сверять ID владельца и актуальность цели до каждого шага.
2. `SimulationEngine.GoTo.cs` — Зафиксировать X/Y без дальнейшего сопровождения объекта. На каждом участке брать профиль установленного двигателя, исполнять ArrivalPlan. Различать прерывание из-за топлива, ручное вмешательство и успешное прибытие.
3. `SimulationEngine.FlightSave.cs` — Восстановить цель, участок захода, прогресс и фазу торможения. Сравнить минуту после завершения для базового двигателя и шаттла.
4. `Ep0055Us0005Tk0002Tests.cs` — Добавить проверки `StayStoppedForMinute`, `HighSpeedPassIsNotArrival`, `ShuttleRunsDry`.

## Out of scope

Не сопровождать объект после фиксации координат. Не изменять файлы других слоёв и нормативные документы.

## Invariants

Движок проверяет владельца, цель, модуль и ресурсы. Повторная доставка не повторяет эффект. Источник — `DB/Documentation/01-Requirements/EngineRequirements.md:50–66`.

Цель фиксирована в мировых координатах. Щелчок по движущемуся объекту в этом режиме фиксирует показанную точку с явной пометкой.

При ручном вмешательстве автоматический полёт прекращается.

## Tests

Целевые критерии истории для проверки своей части результата

- **AC-1.** Из покоя и с хода достичь точки в пределах 100 м с нулевой скоростью. Спустя ещё минуту движения корабль остаётся там. Позицию нельзя исправлять переносом в конце.
- **AC-2.** Если прямой тормозной путь слишком длинный, до подтверждения показать допустимый повторный заход или явный отказ. Пролёт с ненулевой скоростью не засчитывается.
- **AC-3.** Сравнить результат на базовом двигателе и шаттле. При исчерпании топлива действует штатное прерывание, приказ не получает ложный успех.

Добавить отдельные методы [Fact] без параметров в `DeepSpaceSaga.Engine.Tests.Ep0055Us0005Tk0002Tests`. Сравнить паузу, ×1 и ×100 в один момент движения. Сверить непрерывный проход с сохранением и продолжением. Проверить отсутствие двойного расхода, повторной доставки эффекта и новых управляющих импульсов отменённого приказа. Сохранить движение по инерции. Ориентир для тестовой среды — `tests/DeepSpaceSaga.Engine.Tests/EngineCommandTests.cs:197–244`.

Будущая проверка в отдельной сессии PowerShell 7 из корня DSS. При планировании не запускалась.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0055-us0005-tk0002/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:ArtifactsPath = "$run/build"
$env:UseArtifactsOutput = "true"
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj -c Release --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
dotnet format src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Engine/SimulationEngine.FlightOrders.cs src/DeepSpaceSaga.Engine/SimulationEngine.GoTo.cs src/DeepSpaceSaga.Engine/SimulationEngine.FlightSave.cs --report "$run/format-0"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
dotnet format tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Engine.Tests/Ep0055Us0005Tk0002Tests.cs --report "$run/format-1"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
$dll = "$run/build/bin/DeepSpaceSaga.Engine.Tests/release/DeepSpaceSaga.Engine.Tests.dll"
$filter = 'FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0005Tk0002Tests.StayStoppedForMinute|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0005Tk0002Tests.HighSpeedPassIsNotArrival|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0005Tk0002Tests.ShuttleRunsDry'
$proc = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test',$dll,'--filter',$filter,'--results-directory',$run,'--logger','trx;LogFileName=focused.trx')
if (-not $proc.WaitForExit(300000)) { $proc.Kill($true); $proc.WaitForExit(); throw 'Timeout 300000 ms' }
if ($proc.ExitCode -ne 0) { throw 'Tests failed' }
$trx = [xml](Get-Content -Raw -LiteralPath "$run/focused.trx")
if ([int]$trx.TestRun.ResultSummary.Counters.passed -ne 3) { throw 'Missing or skipped test' }
```

## Definition of Done

- Изменения ограничены файлами из Code context. Выполнены все шаги, сохранены границы API и инварианты.
- Для AC-1, AC-2, AC-3 в пределах engine зафиксированы ожидаемый и фактический результаты. Все именованные тесты обнаружены и прошли без пропусков.
- Сборка и проверка форматирования проходят. Исходные сбои воспроизведены и описаны отдельно, если они есть.
- Нет скрытых правок или открытых блокирующих решений. Приложены diff и путь к TRX. Проверка в игре оформляется отдельно владельцем.

## Self-containment check

Цель, исходные точки кода, разрешённые файлы, границы изменений и команды проверки перечислены выше. Входы предыдущих тикетов перечислены в зависимостях. При несовпадении базы сверить указанные символы и зафиксировать расхождение в Board.
