---
epic: EP-0055-navigation-commands
story: EP-0055-US-0014-dock
ticket: EP-0055-US-0014-TK-0001-dock-plan
title: "Рассчитать вход в зону движущейся станции"
stage: implemented
layer: motion
test_project: DeepSpaceSaga.Motion.Tests
depends_on: [EP-0055-US-0005-TK-0004-show-goto, EP-0055-US-0007-TK-0004-show-matchvelocity, EP-0055-US-0023-TK-0004-view]
files_touched: 2
serves: [AC-1, AC-2, AC-4]
created: 2026-12-14T16:13:12Z
previous_approval: workflow
revision: 4
approval: workflow
updated: 2026-12-17T08:47:24Z
---

# Рассчитать вход в зону движущейся станции

## Why

[US-0014](../EP-0055-US-0014-dock.md) · [EP-0055](../../Documentation.md) · Входные тикеты — [EP-0055/US-0005/TK-0004](../../EP-0055-US-0005-goto/EP-0055-US-0005-TK-0004-show-goto/EP-0055-US-0005-TK-0004-show-goto.md), [EP-0055/US-0007/TK-0004](../../EP-0055-US-0007-match/EP-0055-US-0007-TK-0004-show-matchvelocity/EP-0055-US-0007-TK-0004-show-matchvelocity.md), [EP-0055/US-0023/TK-0004](../../EP-0055-US-0023-cruise-limit/EP-0055-US-0023-TK-0004-view/EP-0055-US-0023-TK-0004-view.md).

Как капитан, я выбираю Auto Dock у известной станции. Корабль проверяет доступность станции, рассчитывает траекторию, самостоятельно разгоняется с места, корректирует курс и заранее тормозит. После Match Velocity он отправляет один обычный запрос Dock. Я решаю, принимать ли условия порта. При готовности станции я могу сразу перейти к запросу.

Подготовить одну точку перехода к проверке допуска из самостоятельного подхода и конечного участка.

## Decisions

Историческое утверждение US-0014 от 2026-12-14T15:50:16Z — «утверждаю».

[Поручение D-4](../../Documentation.md#сокращение-команд) — сократить и оптимизировать команды.

2026-12-16T07:35:30Z · «Создай все без моего утверждения и дай мне результат как саммари сторис с пояснением того что в них». Поручение относится к подготовке полного плана. Индивидуального согласования содержания не было.

2026-12-17T08:47:24Z · D-5. «Давай переделаем эпик 55 по твоим рекомендациям. Обнови все сторисы и тикеты и проверь, что нужно изменить в эпике 56 с учетом новых команд.»

## Assumptions

Граница текущей истории. В единой «Стыковке» сохранить ручной запрос и автоматический подход после урока. Обобщать действующий сценарий «Авроры» без второй очереди запросов и запуска старого выхода за кормой.

A-1. Сохранять детерминированность при одинаковых входах. Пределы брать из входного состояния, не из констант конкретного корабля. Схема данных приведена в [US-0001/TK-0001](../../EP-0055-US-0001-orders/EP-0055-US-0001-TK-0001-flight-dto/EP-0055-US-0001-TK-0001-flight-dto.md).

## Code context

Пути от корня DSS. Исходные ориентиры сверены по рабочему дереву при HEAD `cb376a7fd`. Новые файлы зависимостей должны появиться к началу тикета.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Motion/DockPlan.cs` | Новый файл в этом тикете | Использовать прогноз положения станции на время подхода, фазы разгона и торможения ArrivalPlan, затем VelocityPlan для уравнивания движения |
| `tests/DeepSpaceSaga.Motion.Tests/Ep0055Us0014Tk0001Tests.cs` | Новый файл в этом тикете | Именованные тесты результата |

## Public API after the change

Новый метод `public static FlightStep DockPlan.Step(FlightFrame frame)`. Вход и результат определены в US-0001/TK-0001. Без чтения часов и глобального состояния.

## Implementation steps

1. `DockPlan.cs` — Использовать прогноз положения станции на время подхода, фазы разгона и торможения ArrivalPlan, затем VelocityPlan для уравнивания движения. При нахождении внутри зоны сразу переходить к проверке синхронизации. В расчёте не выдавать разрешение на стыковку. Радиус брать из действующего определения Dock. Передавать радиус как часть входного FlightState, в км.
2. `Ep0055Us0014Tk0001Tests.cs` — Добавить проверки `DepartFromRest`, `InsideZoneSkipApproach`, `OrbitalArrival`.
3. В пределах перечисленных файлов выполнить проверку D-5. Подготовить одну точку перехода к проверке допуска из самостоятельного подхода и конечного участка. В Ep0055Us0014Tk0001Tests.cs добавить отдельный [Fact] OnePortRequestMotion.

## Out of scope

Не принимать условия порта за капитана и не менять тарифы. Не изменять файлы других слоёв и нормативные документы.

## Invariants

Время шага измеряется по движению. Одна единица карты равна 100 м, скорость задана в км/с, угол растёт по часовой стрелке от направления вверх. Источник — `DB/Documentation/01-Requirements/EngineRequirements.md:36–48`.

Автоматизация останавливается на обязательном диалоге. В обучении Aurora первую стыковку игрок выполняет вручную. Auto Dock открывается после её успешного завершения. Вход в зону станции или отказ оператора команду не открывает.

## Tests

Целевые критерии истории для проверки своей части результата

- **AC-1.** Проверить неподвижную и орбитальную станции. Запрос возможен только после проверки фактической дальности и синхронизации в один момент. На границе 200 км штатная проверка доступна, за ней запрос преждевременен.
- **AC-2.** Внутри зоны пропустить лишний заход. Если движение уже синхронизировано, сразу запросить стыковку. При запрете доступа, неверной станции рейса, базе ИИ, отказе оператора или отмене нет повторного запроса, оплаты и обхода ограничений. При отказе станции уведомить игрока. Нехватка топлива прерывает манёвр с предупреждением, ручное вмешательство отменяет автоматическое управление.

Добавить отдельные методы [Fact] без параметров в `DeepSpaceSaga.Motion.Tests.Ep0055Us0014Tk0001Tests`. Сравнить один длинный интервал и его разбиение при одинаковом времени. Нулевой шаг не продвигает позу. Ограничить ошибку по критериям истории. Ориентир для тестовой среды — `tests/DeepSpaceSaga.Motion.Tests/NavigationWaypointMathTests.cs:3–12`.

- **AC-4.** `OnePortRequestMotion` — Подготовить одну точку перехода к проверке допуска из самостоятельного подхода и конечного участка.

**Общий сценарий.** Открыть станцию из карты и через финиш маршрута. Первый визит требует ручных действий. После разблокировки предложить автоподход, при готовности запрос, после согласия отстыковку. Оба пути используют один запрос, в том числе при загрузке.

Будущая проверка из корня DSS. Предел дерева процесса 300000 мс.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0055-us0014-tk0001/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:ArtifactsPath = "$run/build"
$env:UseArtifactsOutput = "true"
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Motion.Tests/DeepSpaceSaga.Motion.Tests.csproj -c Release --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
dotnet format src/DeepSpaceSaga.Motion/DeepSpaceSaga.Motion.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Motion/DockPlan.cs --report "$run/format-0"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
dotnet format tests/DeepSpaceSaga.Motion.Tests/DeepSpaceSaga.Motion.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Motion.Tests/Ep0055Us0014Tk0001Tests.cs --report "$run/format-1"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
$dll = "$run/build/bin/DeepSpaceSaga.Motion.Tests/release/DeepSpaceSaga.Motion.Tests.dll"
$filter = 'FullyQualifiedName=DeepSpaceSaga.Motion.Tests.Ep0055Us0014Tk0001Tests.DepartFromRest|FullyQualifiedName=DeepSpaceSaga.Motion.Tests.Ep0055Us0014Tk0001Tests.InsideZoneSkipApproach|FullyQualifiedName=DeepSpaceSaga.Motion.Tests.Ep0055Us0014Tk0001Tests.OrbitalArrival|FullyQualifiedName=DeepSpaceSaga.Motion.Tests.Ep0055Us0014Tk0001Tests.OnePortRequestMotion'
$proc = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test',$dll,'--filter',$filter,'--results-directory',$run,'--logger','trx;LogFileName=focused.trx')
if (-not $proc.WaitForExit(300000)) { $proc.Kill($true); $proc.WaitForExit(); throw 'Timeout 300000 ms' }
if ($proc.ExitCode -ne 0) { throw 'Tests failed' }
$trx = [xml](Get-Content -Raw -LiteralPath "$run/focused.trx")
if ([int]$trx.TestRun.ResultSummary.Counters.passed -ne 4) { throw 'Missing or skipped test' }
```

## Definition of Done

- Изменения ограничены файлами из Code context. Выполнены все шаги, сохранены границы API и инварианты.
- Для AC-1, AC-2, AC-4 в пределах motion зафиксированы ожидаемый и фактический результаты. Все именованные тесты обнаружены и прошли без пропусков.
- Сборка и проверка форматирования проходят. Исходные сбои воспроизведены и описаны отдельно, если они есть.
- Нет скрытых правок или открытых блокирующих решений. Приложены diff и путь к TRX. Проверка в игре оформляется отдельно владельцем.

## Self-containment check

Цель, исходные точки кода, разрешённые файлы, границы изменений и команды проверки перечислены выше. Входы предыдущих тикетов перечислены в зависимостях. При несовпадении базы сверить указанные символы и зафиксировать расхождение в Board.

## Исполнение

Вне зоны фиксируется точка упреждения, внутри запускается согласование. План возвращает время проверки готовности без разрешения порта.

Release DeepSpaceSaga.Motion.Tests, dotnet format whitespace --folder --include (изменённые C#), git diff --check — PASS. Тесты NOT RUN до общего прогона US-0014. Игра — оператор.

Проверка истории на 33ca26a6635b2f3859eaac0a054f143cdddb4f8a — PASS для 4 именованных методов. См. [реестр](../../Tickets.md). Игровая проверка открыта.
