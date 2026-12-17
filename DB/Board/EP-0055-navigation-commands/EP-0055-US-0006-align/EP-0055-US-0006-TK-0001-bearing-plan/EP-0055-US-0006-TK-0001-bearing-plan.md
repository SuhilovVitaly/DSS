---
epic: EP-0055-navigation-commands
story: EP-0055-US-0006-align
ticket: EP-0055-US-0006-TK-0001-bearing-plan
title: "Различить направление на цель и её собственный курс"
stage: implemented
layer: motion
test_project: DeepSpaceSaga.Motion.Tests
depends_on: [EP-0055-US-0002-TK-0002-keys]
files_touched: 2
serves: [AC-1, AC-2, AC-3, AC-4]
created: 2026-12-14T16:13:12Z
previous_approval: workflow
revision: 4
approval: workflow
updated: 2026-12-17T08:47:24Z
---

# Различить направление на цель и её собственный курс

## Why

[US-0006](../EP-0055-US-0006-align.md) · [EP-0055](../../Documentation.md) · Входные тикеты — [EP-0055/US-0002/TK-0002](../../EP-0055-US-0002-axes/EP-0055-US-0002-TK-0002-keys/EP-0055-US-0002-TK-0002-keys.md).

Как пилот, я использую Align To, чтобы направить корабль на выбранный объект или точку. Если хочу лететь параллельно другому кораблю, выбираю Direction Synchronization. Оба действия сохраняют величину скорости. Я могу задать угол через индикатор курса.

При заданном угле использовать кратчайшую дугу без чтения цели, хранить направление в градусах, нормализовать 360°.

## Decisions

Историческое утверждение US-0006 от 2026-12-14T15:39:43Z — «утверждаю».

[Поручение D-4](../../Documentation.md#сокращение-команд) — сократить и оптимизировать команды.

2026-12-16T07:35:30Z · «Создай все без моего утверждения и дай мне результат как саммари сторис с пояснением того что в них». Поручение относится к подготовке полного плана. Индивидуального согласования содержания не было.

2026-12-17T08:47:24Z · D-5. «Давай переделаем эпик 55 по твоим рекомендациям. Обнови все сторисы и тикеты и проверь, что нужно изменить в эпике 56 с учетом новых команд.»

## Assumptions

Граница текущей истории. Различать разовое наведение на положение и копирование чужого направления. Последнее доступно только внутри «Синхронизации», кроме прямой подсказки урока.

A-1. При равных дугах применять действующее правило поворота NavigationWaypointMath, при отсутствии правила выбирать по часовой стрелке. Схема данных приведена в [US-0001/TK-0001](../../EP-0055-US-0001-orders/EP-0055-US-0001-TK-0001-flight-dto/EP-0055-US-0001-TK-0001-flight-dto.md).

## Code context

Пути от корня DSS. Исходные ориентиры сверены по рабочему дереву при HEAD `cb376a7fd`. Новые файлы зависимостей должны появиться к началу тикета.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Motion/BearingPlan.cs` | Новый файл в этом тикете | Вычислить направление на текущую позицию в системе DSS |
| `tests/DeepSpaceSaga.Motion.Tests/Ep0055Us0006Tk0001Tests.cs` | Новый файл в этом тикете | Именованные тесты результата |

## Public API after the change

Новый метод `public static FlightStep BearingPlan.Step(FlightFrame frame)`. Вход и результат определены в US-0001/TK-0001. Без чтения часов и глобального состояния.

## Implementation steps

1. `BearingPlan.cs` — Вычислить направление на текущую позицию в системе DSS. Нормализовать разность через 0°, использовать кратчайший поворот, при 180° выбрать стабильную сторону. Обновлять пеленг движущейся цели до первого попадания за один шаг. При нулевой скорости менять только направление. Совпадение точек вернуть как отсутствие пеленга.
2. `Ep0055Us0006Tk0001Tests.cs` — Добавить проверки `RightVersusUp`, `WrapAndHalfTurn`, `NoBearingAtCoincidence`.
3. В пределах перечисленных файлов выполнить проверку D-5. При заданном угле использовать кратчайшую дугу без чтения цели, хранить направление в градусах, нормализовать 360°. В Ep0055Us0006Tk0001Tests.cs добавить отдельный [Fact] AngleInputMotion.

## Out of scope

Не вводить независимый поворот корпуса или постоянное сопровождение. Не изменять файлы других слоёв и нормативные документы.

## Invariants

Время шага измеряется по движению. Одна единица карты равна 100 м, скорость задана в км/с, угол растёт по часовой стрелке от направления вверх. Источник — `DB/Documentation/01-Requirements/EngineRequirements.md:36–48`.

В действующей модели поворот на ходу меняет направление движения. Отдельной ориентации корпуса в эпике нет.

## Tests

Целевые критерии истории для проверки своей части результата

- **AC-1.** Цель находится справа и движется вверх. Align To направляет вправо на текущее положение, Direction Synchronization — вверх по курсу цели.
- **AC-2.** На стоянке поворот не меняет координаты. Align To выбирает кратчайший угол, соблюдает предельный темп поворота и сохраняет скорость. Во время разворота направление на движущуюся цель уточняется. При первом совпадении с точностью до одного шага поворота команда завершается. Корабль сохраняет достигнутый курс без дальнейшей коррекции.
- **AC-3.** Проверить переход через 359°/0°, разворот на 180° и совпадение координат. Неопределённое направление даёт отказ без изменения прежнего курса. При потере цели во время разворота команда отменяется.

Добавить отдельные методы [Fact] без параметров в `DeepSpaceSaga.Motion.Tests.Ep0055Us0006Tk0001Tests`. Сравнить один длинный интервал и его разбиение при одинаковом времени. Нулевой шаг не продвигает позу. Ограничить ошибку по критериям истории. Ориентир для тестовой среды — `tests/DeepSpaceSaga.Motion.Tests/NavigationWaypointMathTests.cs:3–12`.

- **AC-4.** `AngleInputMotion` — При заданном угле использовать кратчайшую дугу без чтения цели, хранить направление в градусах, нормализовать 360°.

**Общий сценарий.** Вызвать «Взять курс» из меню точки и объекта. Через индикатор курса задать 90° и 270° без цели. Нормализовать 360° в 0°, отклонить значения вне 0…360° и нечисловой ввод. Отдельной постоянной кнопки нет.

Будущая проверка из корня DSS. Предел дерева процесса 300000 мс.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0055-us0006-tk0001/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:ArtifactsPath = "$run/build"
$env:UseArtifactsOutput = "true"
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Motion.Tests/DeepSpaceSaga.Motion.Tests.csproj -c Release --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
dotnet format src/DeepSpaceSaga.Motion/DeepSpaceSaga.Motion.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Motion/BearingPlan.cs --report "$run/format-0"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
dotnet format tests/DeepSpaceSaga.Motion.Tests/DeepSpaceSaga.Motion.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Motion.Tests/Ep0055Us0006Tk0001Tests.cs --report "$run/format-1"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
$dll = "$run/build/bin/DeepSpaceSaga.Motion.Tests/release/DeepSpaceSaga.Motion.Tests.dll"
$filter = 'FullyQualifiedName=DeepSpaceSaga.Motion.Tests.Ep0055Us0006Tk0001Tests.RightVersusUp|FullyQualifiedName=DeepSpaceSaga.Motion.Tests.Ep0055Us0006Tk0001Tests.WrapAndHalfTurn|FullyQualifiedName=DeepSpaceSaga.Motion.Tests.Ep0055Us0006Tk0001Tests.NoBearingAtCoincidence|FullyQualifiedName=DeepSpaceSaga.Motion.Tests.Ep0055Us0006Tk0001Tests.AngleInputMotion'
$proc = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test',$dll,'--filter',$filter,'--results-directory',$run,'--logger','trx;LogFileName=focused.trx')
if (-not $proc.WaitForExit(300000)) { $proc.Kill($true); $proc.WaitForExit(); throw 'Timeout 300000 ms' }
if ($proc.ExitCode -ne 0) { throw 'Tests failed' }
$trx = [xml](Get-Content -Raw -LiteralPath "$run/focused.trx")
if ([int]$trx.TestRun.ResultSummary.Counters.passed -ne 4) { throw 'Missing or skipped test' }
```

## Definition of Done

- Изменения ограничены файлами из Code context. Выполнены все шаги, сохранены границы API и инварианты.
- Для AC-1, AC-2, AC-3, AC-4 в пределах motion зафиксированы ожидаемый и фактический результаты. Все именованные тесты обнаружены и прошли без пропусков.
- Сборка и проверка форматирования проходят. Исходные сбои воспроизведены и описаны отдельно, если они есть.
- Нет скрытых правок или открытых блокирующих решений. Приложены diff и путь к TRX. Проверка в игре оформляется отдельно владельцем.

## Self-containment check

Цель, исходные точки кода, разрешённые файлы, границы изменений и команды проверки перечислены выше. Входы предыдущих тикетов перечислены в зависимостях. При несовпадении базы сверить указанные символы и зафиксировать расхождение в Board.

## Исполнение

Пеленг рассчитывается от положения корабля, а не от направления цели. Угол 360° приведён к нулю, разворот ровно на 180° идёт влево, после первого выравнивания остаётся инерционное движение с независимой тягой.

Release DeepSpaceSaga.Motion.Tests, dotnet format whitespace --folder --include (изменённые C#), git diff --check — PASS. Тесты NOT RUN до общего прогона US-0006. Игра — оператор.

Проверка истории на bfe72a686af1f63251bc00a0b52eae8272fe2974 — PASS для 4 именованных методов. См. [реестр](../../Tickets.md). Игровая проверка открыта.
