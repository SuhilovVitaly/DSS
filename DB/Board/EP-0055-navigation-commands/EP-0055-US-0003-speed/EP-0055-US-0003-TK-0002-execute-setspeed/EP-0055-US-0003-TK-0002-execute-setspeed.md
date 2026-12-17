---
epic: EP-0055-navigation-commands
story: EP-0055-US-0003-speed
ticket: EP-0055-US-0003-TK-0002-execute-setspeed
title: "Исполнять Set Speed и Stop на границах движения"
stage: implemented
layer: engine
test_project: DeepSpaceSaga.Engine.Tests
depends_on: [EP-0055-US-0003-TK-0001-speed-plan]
files_touched: 7
serves: [AC-1, AC-2, AC-3, AC-4]
created: 2026-12-14T16:13:12Z
previous_approval: workflow
revision: 4
approval: workflow
updated: 2026-12-17T08:47:24Z
---

# Исполнять Set Speed и Stop на границах движения

## Why

[US-0003](../EP-0055-US-0003-speed.md) · [EP-0055](../../Documentation.md) · Входные тикеты — [EP-0055/US-0003/TK-0001](../EP-0055-US-0003-TK-0001-speed-plan/EP-0055-US-0003-TK-0001-speed-plan.md).

Как пилот, я задаю нужную скорость в м/с или выбираю нулевую отметку Stop. Корабль плавно достигает значения в пределах возможностей установленного двигателя. Я вижу остаток до остановки. Стоп и MAX доступны прямо на регуляторе.

Принять единое числовое задание, проверить максимум установленного двигателя. Ручной стоп приостанавливает маршрут и начинает торможение.

## Decisions

Историческое утверждение US-0003 от 2026-12-14T15:36:41Z — «Утверждаю».

[Поручение D-4](../../Documentation.md#сокращение-команд) — сократить и оптимизировать команды.

2026-12-16T07:35:30Z · «Создай все без моего утверждения и дай мне результат как саммари сторис с пояснением того что в них». Поручение относится к подготовке полного плана. Индивидуального согласования содержания не было.

2026-12-17T08:47:24Z · D-5. «Давай переделаем эпик 55 по твоим рекомендациям. Обнови все сторисы и тикеты и проверь, что нужно изменить в эпике 56 с учетом новых команд.»

## Assumptions

Граница текущей истории. «Остановиться» — быстрое действие и отметка 0 в регуляторе скорости. Слово Stop обозначает это задание во всех проверках. Не регистрировать отдельный приказ, состояние, кнопку верхнего уровня или собственный расчёт торможения.

A-1. Применять подтверждённую позу на времени движения и передавать причину через состояние приказа или штатную квитанцию. Схема данных приведена в [US-0001/TK-0001](../../EP-0055-US-0001-orders/EP-0055-US-0001-TK-0001-flight-dto/EP-0055-US-0001-TK-0001-flight-dto.md).

## Code context

Пути от корня DSS. Исходные ориентиры сверены по рабочему дереву при HEAD `cb376a7fd`. Новые файлы зависимостей должны появиться к началу тикета.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.RescueShuttle.cs` | Расширение при исполнении | Расход до границы топлива и восстановление цели скорости должны использовать тот же расчёт, что движение. |
| `src/DeepSpaceSaga.Engine/SimulationEngine.FlightSave.cs` | Расширение при исполнении | Расход до границы топлива и восстановление цели скорости должны использовать тот же расчёт, что движение. |
| `src/DeepSpaceSaga.Engine/SimulationEngine.FlightOrders.cs` | Запланирован в `EP-0055-US-0001-TK-0003-orders` | Подключить SetSpeed к проверке, прерыванию и продвижению приказа |
| `src/DeepSpaceSaga.Engine/SimulationEngine.SetSpeed.cs` | Новый файл в этом тикете | Передать в SpeedPlan реальные характеристики двигателя |
| `src/DeepSpaceSaga.Engine/SimulationEngine.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.cs:3674` · Продвижение времени и границ движения | Уточнить границы смены скорости активного FlightOrder в AdvanceMotionTo, включая быстрый путь без событий |
| `src/DeepSpaceSaga.Engine/RuntimeMotion.cs` | `src/DeepSpaceSaga.Engine/RuntimeMotion.cs:12` · Выбор ветви вычисления позы | Обеспечить единую позу на промежуточном времени по тем же участкам |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0055Us0003Tk0002Tests.cs` | Новый файл в этом тикете | Именованные тесты результата |

## Public API after the change

No API change. Изменения ограничены внутренней реализацией и тестами.

## Implementation steps

1. `SimulationEngine.FlightOrders.cs` — Подключить SetSpeed к проверке, прерыванию и продвижению приказа. Сверять ID владельца и актуальность цели до каждого шага.
2. `SimulationEngine.SetSpeed.cs` — Передать в SpeedPlan реальные характеристики двигателя. Проверить конечность и предел до запуска, сохранить управление курсом. При нулевой скорости и нулевом задании завершить сразу. Снятие питания завершает режим с причиной.
3. `SimulationEngine.cs` — Уточнить границы смены скорости активного FlightOrder в AdvanceMotionTo, включая быстрый путь без событий. Разделять шаг по ближайшему событию и возвращать остаток времени. Дать топливу и обязательным остановкам прервать участок до фиксации успеха.
4. `RuntimeMotion.cs` — Обеспечить единую позу на промежуточном времени по тем же участкам. Исключить двойное движение со старым циклом.
5. `Ep0055Us0003Tk0002Tests.cs` — Добавить проверки `StopAtRestIsFree`, `SpeedKeepsTurn`, `PowerLossInterrupts`.
6. В пределах перечисленных файлов выполнить проверку D-5. Принять единое числовое задание, проверить максимум установленного двигателя. Ручной стоп приостанавливает маршрут и начинает торможение. В Ep0055Us0003Tk0002Tests.cs добавить отдельный [Fact] StopMaxParityEngine.

## Out of scope

Не уравнивать движение со станцией и не менять доступную мощность. Не изменять файлы других слоёв и нормативные документы.

## Invariants

Движок проверяет владельца, цель, модуль и ресурсы. Повторная доставка не повторяет эффект. Источник — `DB/Documentation/01-Requirements/EngineRequirements.md:50–66`.

Stop означает ноль скорости на карте. Для остановки относительно движущейся цели предназначена Match Velocity.

## Tests

Целевые критерии истории для проверки своей части результата

- **AC-1.** Из покоя задать 600 м/с, затем 200 м/с. В обоих случаях скорость достигается без перескока и остаётся заданной после завершения. Текущий ручной поворот сохраняется.
- **AC-2.** Нулевая отметка Stop и ввод 0 дают один SetSpeed(0) и одинаковое торможение до нуля. Повтор на стоянке не включает тягу, не меняет позицию и не расходует топливо. Brake остаётся доступным.
- **AC-3.** Отрицательное, неконечное и превышающее предел значение отклоняется с понятной причиной. При выключении двигателя приказ прерывается без фиктивной остановки.

Добавить отдельные методы [Fact] без параметров в `DeepSpaceSaga.Engine.Tests.Ep0055Us0003Tk0002Tests`. Сравнить паузу, ×1 и ×100 в один момент движения. Сверить непрерывный проход с сохранением и продолжением. Проверить отсутствие двойного расхода, повторной доставки эффекта и новых управляющих импульсов отменённого приказа. Сохранить движение по инерции. Ориентир для тестовой среды — `tests/DeepSpaceSaga.Engine.Tests/EngineCommandTests.cs:197–244`.

- **AC-4.** `StopMaxParityEngine` — Принять единое числовое задание, проверить максимум установленного двигателя. Ручной стоп приостанавливает маршрут и начинает торможение.

**Общий сценарий.** На одном регуляторе доступны ввод м/с, 0/25/50/75/100%, «Стоп» и MAX. MAX и 100% дают один и тот же действующий максимум, «Стоп» и 0% запускают одно торможение. Изменение темпа мира не меняет задание.

Будущая проверка из корня DSS. Предел дерева процесса 300000 мс.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0055-us0003-tk0002/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:ArtifactsPath = "$run/build"
$env:UseArtifactsOutput = "true"
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj -c Release --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
dotnet format src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Engine/SimulationEngine.FlightOrders.cs src/DeepSpaceSaga.Engine/SimulationEngine.SetSpeed.cs src/DeepSpaceSaga.Engine/SimulationEngine.cs src/DeepSpaceSaga.Engine/RuntimeMotion.cs --report "$run/format-0"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
dotnet format tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Engine.Tests/Ep0055Us0003Tk0002Tests.cs --report "$run/format-1"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
$dll = "$run/build/bin/DeepSpaceSaga.Engine.Tests/release/DeepSpaceSaga.Engine.Tests.dll"
$filter = 'FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0003Tk0002Tests.StopAtRestIsFree|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0003Tk0002Tests.SpeedKeepsTurn|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0003Tk0002Tests.PowerLossInterrupts|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0003Tk0002Tests.StopMaxParityEngine'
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

SetSpeed проходит валидацию до замены и сохраняет ручной поворот. Прогноз, фактическая поза и расход топлива на границе остановки используют один расчёт. При потере питания корабль сохраняет достигнутую скорость.

Release DeepSpaceSaga.Engine.Tests, dotnet format whitespace --folder --include (изменённые C#), git diff --check — PASS. Тесты NOT RUN до общего прогона US-0003. Игра — оператор.

Проверка истории на 4578a43598c0fde14e3095d13b868395ee6c2f34 — PASS для 4 именованных методов. См. [реестр](../../Tickets.md). Игровая проверка открыта.
