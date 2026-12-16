---
epic: EP-0055-navigation-commands
story: EP-0055-US-0015-waypoints
ticket: EP-0055-US-0015-TK-0005-route-preview
title: "Согласовать нумерацию карты, список и прогноз финиша"
stage: approved
layer: client
test_project: DeepSpaceSaga.Client.Tests
depends_on: [EP-0055-US-0015-TK-0004-labels]
files_touched: 3
serves: [AC-1, AC-2, AC-3]
created: 2026-12-14T16:13:12Z
previous_approval: workflow
revision: 3
approval: workflow
---

# Согласовать нумерацию карты, список и прогноз финиша

## Why

[История US-0015](../EP-0055-US-0015-waypoints.md) · [Эпик EP-0055](../../Documentation.md) · Требуются [US-0015/TK-0004](../../EP-0055-US-0015-waypoints/EP-0055-US-0015-TK-0004-labels/EP-0055-US-0015-TK-0004-labels.md).

Как капитан, я размещаю на карте несколько точек, меняю порядок и выбираю, пролететь последнюю или остановиться. До отправки вижу весь маршрут. Редактирование не меняет выполняемый приказ без подтверждения.

Проверять ввод, видимое состояние и отправляемые параметры. Выделенная часть критерия относится к слою `client`.

## Decisions

Историческое утверждение US-0015 от 2026-12-14T15:51:31Z — «утверждаю».

[Поручение D-4](../../Documentation.md#сокращение-команд) — сократить и оптимизировать команды.

2026-12-16T07:35:30Z · «Создай все без моего утверждения и дай мне результат как саммари сторис с пояснением того что в них». Поручение относится к подготовке полного плана. Индивидуального согласования содержания не было.

## Assumptions

Граница текущей истории. Маршрут принимает от 1 до 16 точек. До добавления второй точки доступны оба финиша. Один путь хранит точки и индекс, используя уже проверенные правила пролёта и остановки.

A-1. Регистрировать действие через общий обработчик карточки и использовать переводы Flight.*. Учитывать только принятые снимки. Схема данных приведена в [US-0001/TK-0001](../../EP-0055-US-0001-orders/EP-0055-US-0001-TK-0001-flight-dto/EP-0055-US-0001-TK-0001-flight-dto.md).

## Code context

Пути от корня DSS. Исходные ориентиры сверены по рабочему дереву при HEAD `cb376a7fd`. Новые файлы зависимостей должны появиться к началу тикета.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.RouteEditor.cs` | Запланирован в `EP-0055-US-0015-TK-0003-route` | Связать нумерацию списка и меток с одной последовательностью |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/NavigationTrajectoryProjector.cs` | `src/DeepSpaceSaga.Client/UI/Screens/GameSession/NavigationTrajectoryProjector.cs:100` · Проекция траектории на карту | Прогнозировать весь путь через RoutePlan с фактическим радиусом поворота |
| `tests/DeepSpaceSaga.Client.Tests/Ep0055Us0015Tk0005Tests.cs` | Новый файл в этом тикете | Именованные тесты результата |

## Public API after the change

No API change. Изменения ограничены внутренней реализацией и тестами.

## Implementation steps

1. `GameSessionScreen.RouteEditor.cs` — Связать нумерацию списка и меток с одной последовательностью. Выделить текущую непосещённую точку, состояние паузы и финиш.
2. `NavigationTrajectoryProjector.cs` — Прогнозировать весь путь через RoutePlan с фактическим радиусом поворота. После ручного управления перестроить от новой позиции. Не замыкать финиш без указания.
3. `Ep0055Us0015Tk0005Tests.cs` — Добавить проверки `NumberingSurvivesReorder`, `PreviewBothEndModes`, `ResumeAtNextPoint`.

## Out of scope

Не заменять назначение рейса и не редактировать торговый маршрут. Не изменять файлы других слоёв и нормативные документы.

## Invariants

Клиент работает со снимками и командами сессии. Отрисовка не вызывает Engine и не раскрывает скрытые планы. Источник — `DB/Documentation/00-Process/CLAUDE.md:19–23`.

Первая версия оперирует фиксированными координатами. Личный маршрут не подменяет торговое назначение, подтверждение опасного пути и события сценария.

## Tests

Целевые критерии истории для проверки своей части результата

- **AC-1.** Проверить маршрут на 1, 2 и 16 точках с обоими финишами. На одной точке сверить приказ из журнала, карты и Ctrl+ЛКМ для соответствующего финиша. Проверить добавление, перетаскивание, перестановку, удаление точек и очистку черновика. Нумерация на карте и в списке совпадает. Прогноз траектории учитывает возможности двигателя и радиус поворота. Изменения вступают в силу после подтверждения. Некорректные координаты и превышение лимита не приводят к частичному запуску.
- **AC-2.** Пройти промежуточные точки в режиме Fly Through. На последней выполнить выбранный Fly Through или Go To. При ×100 не пропустить точек и не засчитать пересечение будущего участка раньше его очереди. Проверить повторное посещение координат на маршруте А → Б → А.
- **AC-3.** Приостановить маршрут вручную или вмешательством в управление. Сохранить и загрузить игру. Порядок точек, прогресс, режим последней точки и состояние паузы сохраняются. По команде «Продолжить» лететь от фактической позиции к первой непосещённой точке. Отмена прекращает выполнение маршрута.

Добавить отдельные методы [Fact] без параметров в `DeepSpaceSaga.Client.Tests.Ep0055Us0015Tk0005Tests`. В проверке без окна подать снимки и события ввода. Проверить показанное состояние и число отправок через подмену сессии. Отдельно проверить потерю цели и отмену. Ориентир для тестовой среды — `tests/DeepSpaceSaga.Client.Tests/GameSessionNavigationTests.cs:15–29`.

Будущая проверка в отдельной сессии PowerShell 7 из корня DSS. При планировании не запускалась.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0055-us0015-tk0005/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:ArtifactsPath = "$run/build"
$env:UseArtifactsOutput = "true"
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -c Release --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
dotnet format src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.RouteEditor.cs src/DeepSpaceSaga.Client/UI/Screens/GameSession/NavigationTrajectoryProjector.cs --report "$run/format-0"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
dotnet format tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Client.Tests/Ep0055Us0015Tk0005Tests.cs --report "$run/format-1"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
$dll = "$run/build/bin/DeepSpaceSaga.Client.Tests/release/DeepSpaceSaga.Client.Tests.dll"
$filter = 'FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0055Us0015Tk0005Tests.NumberingSurvivesReorder|FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0055Us0015Tk0005Tests.PreviewBothEndModes|FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0055Us0015Tk0005Tests.ResumeAtNextPoint'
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
