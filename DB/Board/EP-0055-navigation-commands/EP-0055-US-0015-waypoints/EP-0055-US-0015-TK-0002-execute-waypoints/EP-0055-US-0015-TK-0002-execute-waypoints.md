---
epic: EP-0055-navigation-commands
story: EP-0055-US-0015-waypoints
ticket: EP-0055-US-0015-TK-0002-execute-waypoints
title: "Сохранить личный маршрут и возобновить с текущей позиции"
stage: implemented
layer: engine
test_project: DeepSpaceSaga.Engine.Tests
depends_on: [EP-0055-US-0015-TK-0001-route-plan]
files_touched: 6
serves: [AC-1, AC-2, AC-3, AC-4]
created: 2026-12-14T16:13:12Z
previous_approval: workflow
revision: 4
approval: workflow
updated: 2026-12-17T08:47:24Z
---

# Сохранить личный маршрут и возобновить с текущей позиции

## Why

[US-0015](../EP-0055-US-0015-waypoints.md) · [EP-0055](../../Documentation.md) · Входные тикеты — [EP-0055/US-0015/TK-0001](../EP-0055-US-0015-TK-0001-route-plan/EP-0055-US-0015-TK-0001-route-plan.md).

Как капитан, я размещаю на карте несколько точек, меняю порядок и выбираю действие на последнем участке. До отправки вижу весь маршрут. Редактирование не меняет выполняемый приказ без подтверждения. Я могу подойти к объекту, состыковаться или перейти к следованию.

Внутри ID маршрута передать управление ровно одному финальному режиму. Повторно проверить видимость, первый Dock и тип объекта. Сохранить фазу. Follow продолжает удержание до отмены.

## Decisions

Историческое утверждение US-0015 от 2026-12-14T15:51:31Z — «утверждаю».

[Поручение D-4](../../Documentation.md#сокращение-команд) — сократить и оптимизировать команды.

2026-12-16T07:35:30Z · «Создай все без моего утверждения и дай мне результат как саммари сторис с пояснением того что в них». Поручение относится к подготовке полного плана. Индивидуального согласования содержания не было.

2026-12-17T08:47:24Z · D-5. «Давай переделаем эпик 55 по твоим рекомендациям. Обнови все сторисы и тикеты и проверь, что нужно изменить в эпике 56 с учетом новых команд.»

## Assumptions

Граница текущей истории. Маршрут принимает от 1 до 16 точек. На одной точке доступны все совместимые финиши. Один путь хранит точки и индекс, используя уже проверенные правила пролёта и остановки.

A-1. Применять подтверждённую позу на времени движения и передавать причину через состояние приказа или штатную квитанцию. Схема данных приведена в [US-0001/TK-0001](../../EP-0055-US-0001-orders/EP-0055-US-0001-TK-0001-flight-dto/EP-0055-US-0001-TK-0001-flight-dto.md).

## Code context

Пути от корня DSS. Исходные ориентиры сверены по рабочему дереву при HEAD `cb376a7fd`. Новые файлы зависимостей должны появиться к началу тикета.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.AutoDock.cs` | Расширение при исполнении | Остановить ускоренный шаг у разрешения порта и для маршрута с Dock. |
| `src/DeepSpaceSaga.Engine/SimulationEngine.FlightOrders.cs` | Запланирован в `EP-0055-US-0001-TK-0003-orders` | Расширить Route до нескольких точек с единой проверкой, прерыванием и продвижением |
| `src/DeepSpaceSaga.Engine/SimulationEngine.Waypoints.cs` | Новый файл в этом тикете | Принимать весь подтверждённый маршрут атомарно |
| `src/DeepSpaceSaga.Engine/SimulationEngine.FlightSave.cs` | Запланирован в `EP-0055-US-0001-TK-0004-persist` | Различить активный и приостановленный путь, сохранить порядок, индекс и режим финиша |
| `src/DeepSpaceSaga.Engine/SimulationEngine.ThreatRoutes.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.ThreatRoutes.cs:157` · Продвижение торгового маршрута | Разделить индекс личного пути и контрольные точки рейса |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0055Us0015Tk0002Tests.cs` | Новый файл в этом тикете | Именованные тесты результата |

## Public API after the change

No API change. Изменения ограничены внутренней реализацией и тестами.

## Implementation steps

1. `SimulationEngine.FlightOrders.cs` — Расширить Route до нескольких точек с единой проверкой, прерыванием и продвижением. Сверять ID владельца и актуальность цели до каждого шага.
2. `SimulationEngine.Waypoints.cs` — Принимать весь подтверждённый маршрут атомарно. Продвигать индекс по RoutePlan. Ручной ввод и Pause приостанавливают маршрут. Resume с актуальным ID перестраивает только остаток от текущей позы, Cancel удаляет активное задание.
3. `SimulationEngine.FlightSave.cs` — Различить активный и приостановленный путь, сохранить порядок, индекс и режим финиша. Не сохранять неподтверждённый черновик.
4. `SimulationEngine.ThreatRoutes.cs` — Разделить индекс личного пути и контрольные точки рейса. Прогресс рейса определяется реальным прохождением, обязательные остановки имеют приоритет.
5. `Ep0055Us0015Tk0002Tests.cs` — Добавить проверки `InvalidRouteAtomic`, `LongStepInOrder`, `PauseSaveResume`, `CancelClears`.
6. В пределах перечисленных файлов выполнить проверку D-5. Внутри ID маршрута передать управление ровно одному финальному режиму. Повторно проверить видимость, первый Dock и тип объекта. Сохранить фазу. Follow продолжает удержание до отмены. В Ep0055Us0015Tk0002Tests.cs добавить отдельный [Fact] FinalActionEngine.

При потере видимости связанного объекта остановить коррекции. Для несовместимого типа конечного действия отклонить весь новый маршрут до замены старого. Успешный переход в следование оставляет один активный приказ в фазе сопровождения.

## Out of scope

Не заменять назначение рейса и не редактировать торговый маршрут. Не изменять файлы других слоёв и нормативные документы.

## Invariants

Движок проверяет владельца, цель, модуль и ресурсы. Повторная доставка не повторяет эффект. Источник — `DB/Documentation/01-Requirements/EngineRequirements.md:50–66`.

Промежуточные точки фиксированы. Последний слот содержит координаты или ссылку на доступный объект. Для остановки и пролёта координаты фиксируются явно, для сопровождения и стыковки требуется объект. Личный маршрут не подменяет торговое назначение, подтверждение опасного пути и события сценария.

## Tests

Целевые критерии истории для проверки своей части результата

- **AC-1.** Проверить маршрут на 1, 2 и 16 точках со всеми пятью финишами на совместимых целях. На одной точке сверить приказ из журнала, карты и Ctrl+ЛКМ для соответствующего финиша. Проверить добавление, перетаскивание, перестановку, удаление точек и очистку черновика. Нумерация на карте и в списке совпадает. Прогноз траектории учитывает возможности двигателя и радиус поворота. Изменения вступают в силу после подтверждения. Некорректные координаты и превышение лимита не приводят к частичному запуску.
- **AC-2.** Пройти промежуточные точки в режиме Fly Through. На последней выполнить выбранное действие по прибытии, включая переход к движущейся цели. При ×100 не пропустить точек и не засчитать пересечение будущего участка раньше его очереди. Проверить повторное посещение координат на маршруте А → Б → А.
- **AC-3.** Приостановить маршрут вручную или вмешательством в управление. Сохранить и загрузить игру. Порядок точек, прогресс, режим последней точки и состояние паузы сохраняются. По команде «Продолжить» лететь от фактической позиции к первой непосещённой точке. Отмена прекращает выполнение маршрута.

Добавить отдельные методы [Fact] без параметров в `DeepSpaceSaga.Engine.Tests.Ep0055Us0015Tk0002Tests`. Сравнить паузу, ×1 и ×100 в один момент движения. Сверить непрерывный проход с сохранением и продолжением. Проверить отсутствие двойного расхода, повторной доставки эффекта и новых управляющих импульсов отменённого приказа. Сохранить движение по инерции. Ориентир для тестовой среды — `tests/DeepSpaceSaga.Engine.Tests/EngineCommandTests.cs:197–244`.

- **AC-4.** `FinalActionEngine` — Внутри ID маршрута передать управление ровно одному финальному режиму. Повторно проверить видимость, первый Dock и тип объекта. Сохранить фазу. Follow продолжает удержание до отмены.

**Общий сценарий.** Последний элемент может ссылаться на наблюдаемый объект. Кроме остановки и пролёта проверить сближение, стыковку и переход к следованию. До последнего участка объект движется. Пересчитать подход до точки торможения, не лететь сначала в центр. Потеря контакта исключает подмену координатами.

Будущая проверка из корня DSS. Предел дерева процесса 300000 мс.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0055-us0015-tk0002/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:ArtifactsPath = "$run/build"
$env:UseArtifactsOutput = "true"
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj -c Release --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
dotnet format src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Engine/SimulationEngine.FlightOrders.cs src/DeepSpaceSaga.Engine/SimulationEngine.Waypoints.cs src/DeepSpaceSaga.Engine/SimulationEngine.FlightSave.cs src/DeepSpaceSaga.Engine/SimulationEngine.ThreatRoutes.cs --report "$run/format-0"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
dotnet format tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Engine.Tests/Ep0055Us0015Tk0002Tests.cs --report "$run/format-1"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
$dll = "$run/build/bin/DeepSpaceSaga.Engine.Tests/release/DeepSpaceSaga.Engine.Tests.dll"
$filter = 'FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0015Tk0002Tests.InvalidRouteAtomic|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0015Tk0002Tests.LongStepInOrder|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0015Tk0002Tests.PauseSaveResume|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0015Tk0002Tests.CancelClears|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0015Tk0002Tests.FinalActionEngine'
$proc = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test',$dll,'--filter',$filter,'--results-directory',$run,'--logger','trx;LogFileName=focused.trx')
if (-not $proc.WaitForExit(300000)) { $proc.Kill($true); $proc.WaitForExit(); throw 'Timeout 300000 ms' }
if ($proc.ExitCode -ne 0) { throw 'Tests failed' }
$trx = [xml](Get-Content -Raw -LiteralPath "$run/focused.trx")
if ([int]$trx.TestRun.ResultSummary.Counters.passed -ne 5) { throw 'Missing or skipped test' }
```

## Definition of Done

- Изменения ограничены файлами из Code context. Выполнены все шаги, сохранены границы API и инварианты.
- Для AC-1, AC-2, AC-3, AC-4 в пределах engine зафиксированы ожидаемый и фактический результаты. Все именованные тесты обнаружены и прошли без пропусков.
- Сборка и проверка форматирования проходят. Исходные сбои воспроизведены и описаны отдельно, если они есть.
- Нет скрытых правок или открытых блокирующих решений. Приложены diff и путь к TRX. Проверка в игре оформляется отдельно владельцем.

## Self-containment check

Цель, исходные точки кода, разрешённые файлы, границы изменений и команды проверки перечислены выше. Входы предыдущих тикетов перечислены в зависимостях. При несовпадении базы сверить указанные символы и зафиксировать расхождение в Board.

## Исполнение

Проверка всех слотов до старта. Управление паузой адресовано по ID. Прогресс личного пути независим от рейса, финиш передаёт управление нужному режиму. Один пролёт сохраняет штатный цикл.

Release DeepSpaceSaga.Engine.Tests, dotnet format whitespace --folder --include (изменённые C#), git diff --check — PASS. Тесты NOT RUN до общего прогона US-0015. Игра — оператор.

Проверка истории на 88d817d12d726193d740cec56423a8f106f698f4 — PASS для 5 именованных методов. См. [реестр](../../Tickets.md). Игровая проверка открыта.
