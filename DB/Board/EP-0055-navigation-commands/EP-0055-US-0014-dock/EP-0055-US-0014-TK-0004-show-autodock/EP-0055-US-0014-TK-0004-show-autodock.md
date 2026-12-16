---
epic: EP-0055-navigation-commands
story: EP-0055-US-0014-dock
ticket: EP-0055-US-0014-TK-0004-show-autodock
title: "Передать решение об условиях порта игроку"
stage: approved
layer: client
test_project: DeepSpaceSaga.Client.Tests
depends_on: [EP-0055-US-0014-TK-0003-labels]
files_touched: 4
serves: [AC-1, AC-2, AC-3]
created: 2026-12-14T16:13:12Z
previous_approval: workflow
revision: 4
approval: workflow
---

# Передать решение об условиях порта игроку

## Why

[История US-0014](../EP-0055-US-0014-dock.md) · [Эпик EP-0055](../../Documentation.md) · Требуются [US-0014/TK-0003](../../EP-0055-US-0014-dock/EP-0055-US-0014-TK-0003-labels/EP-0055-US-0014-TK-0003-labels.md).

Как капитан, я выбираю Auto Dock у известной станции. Корабль проверяет доступность станции, рассчитывает траекторию, самостоятельно разгоняется с места, корректирует курс и заранее тормозит. После Match Velocity он отправляет один обычный запрос Dock. Я решаю, принимать ли условия порта.

Проверять ввод, видимое состояние и отправляемые параметры. Выделенная часть критерия относится к слою `client`.

## Decisions

Историческое утверждение US-0014 от 2026-12-14T15:50:16Z — «утверждаю».

По уточнению D-4 эпика использовать [раскладку US-0016](../../EP-0055-US-0016-panel/EP-0055-US-0016-panel.md#состав-панелей).

[Поручение D-4](../../Documentation.md#сокращение-команд) — сократить и оптимизировать команды.

2026-12-16T07:35:30Z · «Создай все без моего утверждения и дай мне результат как саммари сторис с пояснением того что в них». Поручение относится к подготовке полного плана. Индивидуального согласования содержания не было.

## Assumptions

Граница текущей истории. В единой «Стыковке» сохранить ручной запрос и автоматический подход после урока. Обобщать действующий сценарий «Авроры» без второй очереди запросов и запуска старого выхода за кормой.

A-1. Регистрировать действие через общий обработчик карточки и использовать переводы Flight.*. Учитывать только принятые снимки. Схема данных приведена в [US-0001/TK-0001](../../EP-0055-US-0001-orders/EP-0055-US-0001-TK-0001-flight-dto/EP-0055-US-0001-TK-0001-flight-dto.md).

## Code context

Пути от корня DSS. Исходные ориентиры сверены по рабочему дереву при HEAD `cb376a7fd`. Новые файлы зависимостей должны появиться к началу тикета.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.FlightOrders.cs` | Запланирован в `EP-0055-US-0001-TK-0005-card` | Подключить AutoDock как автоматический режим «Стыковки» с сохранением ручного Dock. Связать ввод и карточку с выбранным действием |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.AutoDock.cs` | Новый файл в этом тикете | Различать сближение, синхронизацию, ожидание ответа и решение капитана |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/NavigationTrajectoryProjector.cs` | `src/DeepSpaceSaga.Client/UI/Screens/GameSession/NavigationTrajectoryProjector.cs:100` · Проекция траектории на карту | Показать подход и точку начала синхронизации по DockPlan, убрать прогноз в диалоге |
| `tests/DeepSpaceSaga.Client.Tests/Ep0055Us0014Tk0004Tests.cs` | Новый файл в этом тикете | Именованные тесты результата |

## Public API after the change

No API change. Изменения ограничены внутренней реализацией и тестами.

## Implementation steps

1. `GameSessionScreen.FlightOrders.cs` — Подключить AutoDock как автоматический режим «Стыковки» с сохранением ручного Dock. Связать ввод и карточку с выбранным действием. При отмене черновика оставить активный приказ и его прогноз.
2. `GameSessionScreen.AutoDock.cs` — Различать сближение, синхронизацию, ожидание ответа и решение капитана. До первого успешного ручного Dock в Aurora показывать причину блокировки. Не подтверждать диалог от имени игрока и не повторять после отказа.
3. `NavigationTrajectoryProjector.cs` — Показать подход и точку начала синхронизации по DockPlan, убрать прогноз в диалоге.
4. `Ep0055Us0014Tk0004Tests.cs` — Добавить проверки `ManualFirstDock`, `OperatorDeclines`, `OneRequestOnly`.

## Out of scope

Не принимать условия порта за капитана и не менять тарифы. Не изменять файлы других слоёв и нормативные документы.

## Invariants

Клиент работает со снимками и командами сессии. Отрисовка не вызывает Engine и не раскрывает скрытые планы. Источник — `DB/Documentation/00-Process/CLAUDE.md:19–23`.

Автоматизация останавливается на обязательном диалоге. В обучении Aurora первую стыковку игрок выполняет вручную. Auto Dock открывается после её успешного завершения. Вход в зону станции или отказ оператора команду не открывает.

## Tests

Целевые критерии истории для проверки своей части результата

- **AC-1.** Проверить неподвижную и орбитальную станции. Запрос возможен только после проверки фактической дальности и синхронизации в один момент. На границе 200 км штатная проверка доступна, за ней запрос преждевременен.
- **AC-2.** Внутри зоны пропустить лишний заход. Если движение уже синхронизировано, сразу запросить стыковку. При запрете доступа, неверной станции рейса, базе ИИ, отказе оператора или отмене нет повторного запроса, оплаты и обхода ограничений. При отказе станции уведомить игрока. Нехватка топлива прерывает манёвр с предупреждением, ручное вмешательство отменяет автоматическое управление.
- **AC-3.** Обычные Dock и Undock остаются доступны по правилам сценария. После согласия выполняется одна стыковка. Отстыковка сохраняет движение станции и резервирует топливо только по правилам текущего рейса.

Добавить отдельные методы [Fact] без параметров в `DeepSpaceSaga.Client.Tests.Ep0055Us0014Tk0004Tests`. В проверке без окна подать снимки и события ввода. Проверить показанное состояние и число отправок через подмену сессии. Отдельно проверить потерю цели и отмену. Ориентир для тестовой среды — `tests/DeepSpaceSaga.Client.Tests/GameSessionNavigationTests.cs:15–29`.

Будущая проверка в отдельной сессии PowerShell 7 из корня DSS. При планировании не запускалась.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0055-us0014-tk0004/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:ArtifactsPath = "$run/build"
$env:UseArtifactsOutput = "true"
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -c Release --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
dotnet format src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.FlightOrders.cs src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.AutoDock.cs src/DeepSpaceSaga.Client/UI/Screens/GameSession/NavigationTrajectoryProjector.cs --report "$run/format-0"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
dotnet format tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Client.Tests/Ep0055Us0014Tk0004Tests.cs --report "$run/format-1"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
$dll = "$run/build/bin/DeepSpaceSaga.Client.Tests/release/DeepSpaceSaga.Client.Tests.dll"
$filter = 'FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0055Us0014Tk0004Tests.ManualFirstDock|FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0055Us0014Tk0004Tests.OperatorDeclines|FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0055Us0014Tk0004Tests.OneRequestOnly'
$proc = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test',$dll,'--filter',$filter,'--results-directory',$run,'--logger','trx;LogFileName=focused.trx')
if (-not $proc.WaitForExit(300000)) { $proc.Kill($true); $proc.WaitForExit(); throw 'Timeout 300000 ms' }
if ($proc.ExitCode -ne 0) { throw 'Tests failed' }
$trx = [xml](Get-Content -Raw -LiteralPath "$run/focused.trx")
if ([int]$trx.TestRun.ResultSummary.Counters.passed -ne 3) { throw 'Missing or skipped test' }
```

## Definition of Done

- Изменения ограничены файлами из Code context. Выполнены все шаги, сохранены границы API и инварианты.
- Для AC-1, AC-2, AC-3 в пределах client зафиксированы ожидаемый и фактический результаты. Все именованные тесты обнаружены и прошли без пропусков.
- Сборка и проверка форматирования проходят. Исходные сбои воспроизведены и описаны отдельно, если они есть.
- Нет скрытых правок или открытых блокирующих решений. Приложены diff и путь к TRX. Проверка в игре оформляется отдельно владельцем.

## Self-containment check

Цель, исходные точки кода, разрешённые файлы, границы изменений и команды проверки перечислены выше. Входы предыдущих тикетов перечислены в зависимостях. При несовпадении базы сверить указанные символы и зафиксировать расхождение в Board.
