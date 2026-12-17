---
epic: EP-0055-navigation-commands
story: EP-0055-US-0015-waypoints
ticket: EP-0055-US-0015-TK-0001-route-plan
title: "Обработать точки в порядке прохождения за один шаг"
stage: implemented
layer: motion
test_project: DeepSpaceSaga.Motion.Tests
depends_on: [EP-0055-US-0004-TK-0004-pass-input, EP-0055-US-0005-TK-0004-show-goto, EP-0055-US-0019-TK-0004-view, EP-0055-US-0014-TK-0005-aurora-bridge, EP-0055-US-0012-TK-0004-show-follow]
files_touched: 2
serves: [AC-1, AC-2, AC-4]
created: 2026-12-14T16:13:12Z
previous_approval: workflow
revision: 4
approval: workflow
updated: 2026-12-17T08:47:24Z
---

# Обработать точки в порядке прохождения за один шаг

## Why

[US-0015](../EP-0055-US-0015-waypoints.md) · [EP-0055](../../Documentation.md) · Входные тикеты — [EP-0055/US-0004/TK-0004](../../EP-0055-US-0004-pass/EP-0055-US-0004-TK-0004-pass-input/EP-0055-US-0004-TK-0004-pass-input.md), [EP-0055/US-0005/TK-0004](../../EP-0055-US-0005-goto/EP-0055-US-0005-TK-0004-show-goto/EP-0055-US-0005-TK-0004-show-goto.md), [EP-0055/US-0019/TK-0004](../../EP-0055-US-0019-rendezvous/EP-0055-US-0019-TK-0004-view/EP-0055-US-0019-TK-0004-view.md), [EP-0055/US-0014/TK-0005](../../EP-0055-US-0014-dock/EP-0055-US-0014-TK-0005-aurora-bridge/EP-0055-US-0014-TK-0005-aurora-bridge.md), [EP-0055/US-0012/TK-0004](../../EP-0055-US-0012-follow/EP-0055-US-0012-TK-0004-show-follow/EP-0055-US-0012-TK-0004-show-follow.md).

Как капитан, я размещаю на карте несколько точек, меняю порядок и выбираю действие на последнем участке. До отправки вижу весь маршрут. Редактирование не меняет выполняемый приказ без подтверждения. Я могу подойти к объекту, состыковаться или перейти к следованию.

В последнем слоте выбрать ArrivalPlan, пролёт, RendezvousPlan, DockPlan или FormationPlan. Для движущегося объекта брать наблюдаемую позу на общем времени и считать торможение заранее.

## Decisions

Историческое утверждение US-0015 от 2026-12-14T15:51:31Z — «утверждаю».

[Поручение D-4](../../Documentation.md#сокращение-команд) — сократить и оптимизировать команды.

2026-12-16T07:35:30Z · «Создай все без моего утверждения и дай мне результат как саммари сторис с пояснением того что в них». Поручение относится к подготовке полного плана. Индивидуального согласования содержания не было.

2026-12-17T08:47:24Z · D-5. «Давай переделаем эпик 55 по твоим рекомендациям. Обнови все сторисы и тикеты и проверь, что нужно изменить в эпике 56 с учетом новых команд.»

## Assumptions

Граница текущей истории. Маршрут принимает от 1 до 16 точек. На одной точке доступны все совместимые финиши. Один путь хранит точки и индекс, используя уже проверенные правила пролёта и остановки.

A-1. Сохранять детерминированность при одинаковых входах. Пределы брать из входного состояния, не из констант конкретного корабля. Схема данных приведена в [US-0001/TK-0001](../../EP-0055-US-0001-orders/EP-0055-US-0001-TK-0001-flight-dto/EP-0055-US-0001-TK-0001-flight-dto.md).

## Code context

Пути от корня DSS. Исходные ориентиры сверены по рабочему дереву при HEAD `cb376a7fd`. Новые файлы зависимостей должны появиться к началу тикета.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Motion/RoutePlan.cs` | Новый файл в этом тикете | Проверить 1–16 слотов с координатами или объектом в последнем слоте до старта |
| `tests/DeepSpaceSaga.Motion.Tests/Ep0055Us0015Tk0001Tests.cs` | Новый файл в этом тикете | Именованные тесты результата |

## Public API after the change

Новый метод `public static FlightStep RoutePlan.Step(FlightFrame frame)`. Вход и результат определены в US-0001/TK-0001. Без чтения часов и глобального состояния.

## Implementation steps

1. `RoutePlan.cs` — Проверить 1–16 слотов с координатами или объектом в последнем слоте до старта. Применять по очереди Fly Through, на последней точке выбранный план финиша по типу назначения. Разбивать интервал на первом пересечении, расходовать остаток только для следующего участка. Ограничить число переходов оставшимися точками. Для А → Б → А проверить нумерацию и достижение второго А только после Б.
2. `Ep0055Us0015Tk0001Tests.cs` — Добавить проверки `RepeatedPointInOrder`, `FutureCrossingIgnored`, `AllFiveEndModes`.
3. В пределах перечисленных файлов выполнить проверку D-5. В последнем слоте выбрать ArrivalPlan, пролёт, RendezvousPlan, DockPlan или FormationPlan. Для движущегося объекта брать наблюдаемую позу на общем времени и считать торможение заранее. В Ep0055Us0015Tk0001Tests.cs добавить отдельный [Fact] FinalActionMotion.

## Out of scope

Не заменять назначение рейса и не редактировать торговый маршрут. Не изменять файлы других слоёв и нормативные документы.

## Invariants

Время шага измеряется по движению. Одна единица карты равна 100 м, скорость задана в км/с, угол растёт по часовой стрелке от направления вверх. Источник — `DB/Documentation/01-Requirements/EngineRequirements.md:36–48`.

Промежуточные точки фиксированы. Последний слот содержит координаты или ссылку на доступный объект. Для остановки и пролёта координаты фиксируются явно, для сопровождения и стыковки требуется объект. Личный маршрут не подменяет торговое назначение, подтверждение опасного пути и события сценария.

## Tests

Целевые критерии истории для проверки своей части результата

- **AC-1.** Проверить маршрут на 1, 2 и 16 точках со всеми пятью финишами на совместимых целях. На одной точке сверить приказ из журнала, карты и Ctrl+ЛКМ для соответствующего финиша. Проверить добавление, перетаскивание, перестановку, удаление точек и очистку черновика. Нумерация на карте и в списке совпадает. Прогноз траектории учитывает возможности двигателя и радиус поворота. Изменения вступают в силу после подтверждения. Некорректные координаты и превышение лимита не приводят к частичному запуску.
- **AC-2.** Пройти промежуточные точки в режиме Fly Through. На последней выполнить выбранное действие по прибытии, включая переход к движущейся цели. При ×100 не пропустить точек и не засчитать пересечение будущего участка раньше его очереди. Проверить повторное посещение координат на маршруте А → Б → А.

Добавить отдельные методы [Fact] без параметров в `DeepSpaceSaga.Motion.Tests.Ep0055Us0015Tk0001Tests`. Сравнить один длинный интервал и его разбиение при одинаковом времени. Нулевой шаг не продвигает позу. Ограничить ошибку по критериям истории. Ориентир для тестовой среды — `tests/DeepSpaceSaga.Motion.Tests/NavigationWaypointMathTests.cs:3–12`.

- **AC-4.** `FinalActionMotion` — В последнем слоте выбрать ArrivalPlan, пролёт, RendezvousPlan, DockPlan или FormationPlan. Для движущегося объекта брать наблюдаемую позу на общем времени и считать торможение заранее.

**Общий сценарий.** Последний элемент может ссылаться на наблюдаемый объект. Кроме остановки и пролёта проверить сближение, стыковку и переход к следованию. До последнего участка объект движется. Пересчитать подход до точки торможения, не лететь сначала в центр. Потеря контакта исключает подмену координатами.

Будущая проверка из корня DSS. Предел дерева процесса 300000 мс.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0055-us0015-tk0001/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:ArtifactsPath = "$run/build"
$env:UseArtifactsOutput = "true"
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Motion.Tests/DeepSpaceSaga.Motion.Tests.csproj -c Release --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
dotnet format src/DeepSpaceSaga.Motion/DeepSpaceSaga.Motion.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Motion/RoutePlan.cs --report "$run/format-0"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
dotnet format tests/DeepSpaceSaga.Motion.Tests/DeepSpaceSaga.Motion.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Motion.Tests/Ep0055Us0015Tk0001Tests.cs --report "$run/format-1"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
$dll = "$run/build/bin/DeepSpaceSaga.Motion.Tests/release/DeepSpaceSaga.Motion.Tests.dll"
$filter = 'FullyQualifiedName=DeepSpaceSaga.Motion.Tests.Ep0055Us0015Tk0001Tests.RepeatedPointInOrder|FullyQualifiedName=DeepSpaceSaga.Motion.Tests.Ep0055Us0015Tk0001Tests.FutureCrossingIgnored|FullyQualifiedName=DeepSpaceSaga.Motion.Tests.Ep0055Us0015Tk0001Tests.AllFiveEndModes|FullyQualifiedName=DeepSpaceSaga.Motion.Tests.Ep0055Us0015Tk0001Tests.FinalActionMotion'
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

Поочерёдное прохождение текущей точки с выделением остатка шага. Конечное действие получает текущие позы, ограничение и остаток физического времени.

Release DeepSpaceSaga.Motion.Tests, dotnet format whitespace --folder --include (изменённые C#), git diff --check — PASS. Тесты NOT RUN до общего прогона US-0015. Игра — оператор.

Проверка истории на 88d817d12d726193d740cec56423a8f106f698f4 — PASS для 4 именованных методов. См. [реестр](../../Tickets.md). Игровая проверка открыта.
