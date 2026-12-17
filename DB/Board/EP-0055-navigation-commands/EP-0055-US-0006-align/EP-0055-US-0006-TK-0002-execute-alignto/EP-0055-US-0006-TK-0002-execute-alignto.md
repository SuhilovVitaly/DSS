---
epic: EP-0055-navigation-commands
story: EP-0055-US-0006-align
ticket: EP-0055-US-0006-TK-0002-execute-alignto
title: "Снять поворот при первом выравнивании"
stage: implemented
layer: engine
test_project: DeepSpaceSaga.Engine.Tests
depends_on: [EP-0055-US-0006-TK-0001-bearing-plan]
files_touched: 4
serves: [AC-1, AC-2, AC-3, AC-4]
created: 2026-12-14T16:13:12Z
previous_approval: workflow
revision: 4
approval: workflow
updated: 2026-12-17T08:47:24Z
---

# Снять поворот при первом выравнивании

## Why

[US-0006](../EP-0055-US-0006-align.md) · [EP-0055](../../Documentation.md) · Входные тикеты — [EP-0055/US-0006/TK-0001](../EP-0055-US-0006-TK-0001-bearing-plan/EP-0055-US-0006-TK-0001-bearing-plan.md).

Как пилот, я использую Align To, чтобы направить корабль на выбранный объект или точку. Если хочу лететь параллельно другому кораблю, выбираю Direction Synchronization. Оба действия сохраняют величину скорости. Я могу задать угол через индикатор курса.

Принимать ровно один источник направления из угла, координаты и наблюдаемой цели. Не требовать контакта для угла.

## Decisions

Историческое утверждение US-0006 от 2026-12-14T15:39:43Z — «утверждаю».

[Поручение D-4](../../Documentation.md#сокращение-команд) — сократить и оптимизировать команды.

2026-12-16T07:35:30Z · «Создай все без моего утверждения и дай мне результат как саммари сторис с пояснением того что в них». Поручение относится к подготовке полного плана. Индивидуального согласования содержания не было.

2026-12-17T08:47:24Z · D-5. «Давай переделаем эпик 55 по твоим рекомендациям. Обнови все сторисы и тикеты и проверь, что нужно изменить в эпике 56 с учетом новых команд.»

## Assumptions

Граница текущей истории. Различать разовое наведение на положение и копирование чужого направления. Последнее доступно только внутри «Синхронизации», кроме прямой подсказки урока.

A-1. Применять подтверждённую позу на времени движения и передавать причину через состояние приказа или штатную квитанцию. Схема данных приведена в [US-0001/TK-0001](../../EP-0055-US-0001-orders/EP-0055-US-0001-TK-0001-flight-dto/EP-0055-US-0001-TK-0001-flight-dto.md).

## Code context

Пути от корня DSS. Исходные ориентиры сверены по рабочему дереву при HEAD `cb376a7fd`. Новые файлы зависимостей должны появиться к началу тикета.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.FlightOrders.cs` | Запланирован в `EP-0055-US-0001-TK-0003-orders` | Подключить AlignTo к проверке, прерыванию и продвижению приказа |
| `src/DeepSpaceSaga.Engine/SimulationEngine.AlignTo.cs` | Новый файл в этом тикете | Принимать ровно точку или доступный объект |
| `src/DeepSpaceSaga.Engine/SimulationEngine.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.cs:3674` · Продвижение времени и границ движения | Подключить шаг поворота на фактическом времени движения, включая стоянку |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0055Us0006Tk0002Tests.cs` | Новый файл в этом тикете | Именованные тесты результата |

## Public API after the change

No API change. Изменения ограничены внутренней реализацией и тестами.

## Implementation steps

1. `SimulationEngine.FlightOrders.cs` — Подключить AlignTo к проверке, прерыванию и продвижению приказа. Сверять ID владельца и актуальность цели до каждого шага.
2. `SimulationEngine.AlignTo.cs` — Принимать ровно точку или доступный объект. Выполнять BearingPlan с ограничением текущего двигателя и сохранением скорости. При утрате объекта снять режим. После первого выравнивания не продолжать наведение.
3. `SimulationEngine.cs` — Подключить шаг поворота на фактическом времени движения, включая стоянку. Сохранить путь Direction Synchronization и совместимую ось тяги. Если в US-0003 уже подключён общий шаг, использовать его без второго продвижения.
4. `Ep0055Us0006Tk0002Tests.cs` — Добавить проверки `AlignWithoutThrust`, `TargetMovesDuringTurn`, `LostOrCoincidentTarget`.
5. В пределах перечисленных файлов выполнить проверку D-5. Принимать ровно один источник направления из угла, координаты и наблюдаемой цели. Не требовать контакта для угла. В Ep0055Us0006Tk0002Tests.cs добавить отдельный [Fact] AngleInputEngine.

## Out of scope

Не вводить независимый поворот корпуса или постоянное сопровождение. Не изменять файлы других слоёв и нормативные документы.

## Invariants

Движок проверяет владельца, цель, модуль и ресурсы. Повторная доставка не повторяет эффект. Источник — `DB/Documentation/01-Requirements/EngineRequirements.md:50–66`.

В действующей модели поворот на ходу меняет направление движения. Отдельной ориентации корпуса в эпике нет.

## Tests

Целевые критерии истории для проверки своей части результата

- **AC-1.** Цель находится справа и движется вверх. Align To направляет вправо на текущее положение, Direction Synchronization — вверх по курсу цели.
- **AC-2.** На стоянке поворот не меняет координаты. Align To выбирает кратчайший угол, соблюдает предельный темп поворота и сохраняет скорость. Во время разворота направление на движущуюся цель уточняется. При первом совпадении с точностью до одного шага поворота команда завершается. Корабль сохраняет достигнутый курс без дальнейшей коррекции.
- **AC-3.** Проверить переход через 359°/0°, разворот на 180° и совпадение координат. Неопределённое направление даёт отказ без изменения прежнего курса. При потере цели во время разворота команда отменяется.

Добавить отдельные методы [Fact] без параметров в `DeepSpaceSaga.Engine.Tests.Ep0055Us0006Tk0002Tests`. Сравнить паузу, ×1 и ×100 в один момент движения. Сверить непрерывный проход с сохранением и продолжением. Проверить отсутствие двойного расхода, повторной доставки эффекта и новых управляющих импульсов отменённого приказа. Сохранить движение по инерции. Ориентир для тестовой среды — `tests/DeepSpaceSaga.Engine.Tests/EngineCommandTests.cs:197–244`.

- **AC-4.** `AngleInputEngine` — Принимать ровно один источник направления из угла, координаты и наблюдаемой цели. Не требовать контакта для угла.

**Общий сценарий.** Вызвать «Взять курс» из меню точки и объекта. Через индикатор курса задать 90° и 270° без цели. Нормализовать 360° в 0°, отклонить значения вне 0…360° и нечисловой ввод. Отдельной постоянной кнопки нет.

Будущая проверка из корня DSS. Предел дерева процесса 300000 мс.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0055-us0006-tk0002/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:ArtifactsPath = "$run/build"
$env:UseArtifactsOutput = "true"
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj -c Release --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
dotnet format src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Engine/SimulationEngine.FlightOrders.cs src/DeepSpaceSaga.Engine/SimulationEngine.AlignTo.cs src/DeepSpaceSaga.Engine/SimulationEngine.cs --report "$run/format-0"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
dotnet format tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Engine.Tests/Ep0055Us0006Tk0002Tests.cs --report "$run/format-1"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
$dll = "$run/build/bin/DeepSpaceSaga.Engine.Tests/release/DeepSpaceSaga.Engine.Tests.dll"
$filter = 'FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0006Tk0002Tests.AlignWithoutThrust|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0006Tk0002Tests.TargetMovesDuringTurn|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0006Tk0002Tests.LostOrCoincidentTarget|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0006Tk0002Tests.AngleInputEngine'
$proc = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test',$dll,'--filter',$filter,'--results-directory',$run,'--logger','trx;LogFileName=focused.trx')
if (-not $proc.WaitForExit(300000)) { $proc.Kill($true); $proc.WaitForExit(); throw 'Timeout 300000 ms' }
if ($proc.ExitCode -ne 0) { throw 'Tests failed' }
$trx = [xml](Get-Content -Raw -LiteralPath "$run/focused.trx")
if ([int]$trx.TestRun.ResultSummary.Counters.passed -ne 4) { throw 'Missing or skipped test' }
```

## Definition of Done

- Изменения ограничены файлами из Code context. Выполнены все шаги, сохранены границы API и инварианты.
- Для AC-1, AC-2, AC-3, AC-4 в пределах engine зафиксированы ожидаемый и фактический результаты. Все именованные тесты обнаружены и прошли без пропусков.
- Сборка и проверка форматирования проходят. Исходные сбои воспроизведены и описаны отдельно, если они есть.
- Нет скрытых правок или открытых блокирующих решений. Приложены diff и путь к TRX. Проверка в игре оформляется отдельно владельцем.

## Self-containment check

Цель, исходные точки кода, разрешённые файлы, границы изменений и команды проверки перечислены выше. Входы предыдущих тикетов перечислены в зависимостях. При несовпадении базы сверить указанные символы и зафиксировать расхождение в Board.

## Исполнение

AlignTo принимает один угол, одну точку или один известный объект. Поворот запускается в общей шкале движения, при пропаже цели прекращается. Продольная тяга сохраняется.

Release DeepSpaceSaga.Engine.Tests, dotnet format whitespace --folder --include (изменённые C#), git diff --check — PASS. Тесты NOT RUN до общего прогона US-0006. Игра — оператор.

Проверка истории на bfe72a686af1f63251bc00a0b52eae8272fe2974 — PASS для 4 именованных методов. См. [реестр](../../Tickets.md). Игровая проверка открыта.
