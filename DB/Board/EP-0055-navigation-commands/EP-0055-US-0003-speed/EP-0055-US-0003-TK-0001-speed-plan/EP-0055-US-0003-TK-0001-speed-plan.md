---
epic: EP-0055-navigation-commands
story: EP-0055-US-0003-speed
ticket: EP-0055-US-0003-TK-0001-speed-plan
title: "Ограничить разгон и торможение заданной скоростью"
stage: implemented
layer: motion
test_project: DeepSpaceSaga.Motion.Tests
depends_on: [EP-0055-US-0002-TK-0002-keys]
files_touched: 3
serves: [AC-1, AC-2, AC-3, AC-4]
created: 2026-12-14T16:13:12Z
previous_approval: workflow
revision: 4
approval: workflow
updated: 2026-12-17T08:47:24Z
---

# Ограничить разгон и торможение заданной скоростью

## Why

[US-0003](../EP-0055-US-0003-speed.md) · [EP-0055](../../Documentation.md) · Входные тикеты — [EP-0055/US-0002/TK-0002](../../EP-0055-US-0002-axes/EP-0055-US-0002-TK-0002-keys/EP-0055-US-0002-TK-0002-keys.md).

Как пилот, я задаю нужную скорость в м/с или выбираю нулевую отметку Stop. Корабль плавно достигает значения в пределах возможностей установленного двигателя. Я вижу остаток до остановки. Стоп и MAX доступны прямо на регуляторе.

Сравнить траектории от текущей скорости до нуля и до максимума при вводе одинаковых целей разными жестами.

## Decisions

Историческое утверждение US-0003 от 2026-12-14T15:36:41Z — «Утверждаю».

[Поручение D-4](../../Documentation.md#сокращение-команд) — сократить и оптимизировать команды.

2026-12-16T07:35:30Z · «Создай все без моего утверждения и дай мне результат как саммари сторис с пояснением того что в них». Поручение относится к подготовке полного плана. Индивидуального согласования содержания не было.

2026-12-17T08:47:24Z · D-5. «Давай переделаем эпик 55 по твоим рекомендациям. Обнови все сторисы и тикеты и проверь, что нужно изменить в эпике 56 с учетом новых команд.»

## Assumptions

Граница текущей истории. «Остановиться» — быстрое действие и отметка 0 в регуляторе скорости. Слово Stop обозначает это задание во всех проверках. Не регистрировать отдельный приказ, состояние, кнопку верхнего уровня или собственный расчёт торможения.

A-1. Сохранять детерминированность при одинаковых входах. Пределы брать из входного состояния, не из констант конкретного корабля. Схема данных приведена в [US-0001/TK-0001](../../EP-0055-US-0001-orders/EP-0055-US-0001-TK-0001-flight-dto/EP-0055-US-0001-TK-0001-flight-dto.md).

## Code context

Пути от корня DSS. Исходные ориентиры сверены по рабочему дереву при HEAD `cb376a7fd`. Новые файлы зависимостей должны появиться к началу тикета.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Motion/SpeedPlan.cs` | Новый файл в этом тикете | Проверить диапазон в м/с, перевести в км/с один раз |
| `src/DeepSpaceSaga.Motion/HoldMotion.cs` | `src/DeepSpaceSaga.Motion/HoldMotion.cs:8` · Движение при совмещении осей | Выделить общий расчёт участка с ограничением скорости |
| `tests/DeepSpaceSaga.Motion.Tests/Ep0055Us0003Tk0001Tests.cs` | Новый файл в этом тикете | Именованные тесты результата |

## Public API after the change

Новый метод `public static FlightStep SpeedPlan.Step(FlightFrame frame)`. Вход и результат определены в US-0001/TK-0001. Без чтения часов и глобального состояния.

## Implementation steps

1. `SpeedPlan.cs` — Проверить диапазон в м/с, перевести в км/с один раз. Вычислить момент достижения цели по доступному ускорению или торможению. Разделить шаг в этом месте, проинтегрировать путь с текущим поворотом, остаток пройти без тяги. Stop задаёт ноль. Вернуть прогноз времени и пути до остановки.
2. `HoldMotion.cs` — Выделить общий расчёт участка с ограничением скорости. Сохранить результаты Sample при отсутствии задания.
3. `Ep0055Us0003Tk0001Tests.cs` — Добавить проверки `ReachSixHundred`, `ThenTwoHundred`, `StopEqualsZero`, `RejectInvalidSpeed`.
4. В пределах перечисленных файлов выполнить проверку D-5. Сравнить траектории от текущей скорости до нуля и до максимума при вводе одинаковых целей разными жестами. В Ep0055Us0003Tk0001Tests.cs добавить отдельный [Fact] StopMaxParityMotion.

## Out of scope

Не уравнивать движение со станцией и не менять доступную мощность. Не изменять файлы других слоёв и нормативные документы.

## Invariants

Время шага измеряется по движению. Одна единица карты равна 100 м, скорость задана в км/с, угол растёт по часовой стрелке от направления вверх. Источник — `DB/Documentation/01-Requirements/EngineRequirements.md:36–48`.

Stop означает ноль скорости на карте. Для остановки относительно движущейся цели предназначена Match Velocity.

## Tests

Целевые критерии истории для проверки своей части результата

- **AC-1.** Из покоя задать 600 м/с, затем 200 м/с. В обоих случаях скорость достигается без перескока и остаётся заданной после завершения. Текущий ручной поворот сохраняется.
- **AC-2.** Нулевая отметка Stop и ввод 0 дают один SetSpeed(0) и одинаковое торможение до нуля. Повтор на стоянке не включает тягу, не меняет позицию и не расходует топливо. Brake остаётся доступным.
- **AC-3.** Отрицательное, неконечное и превышающее предел значение отклоняется с понятной причиной. При выключении двигателя приказ прерывается без фиктивной остановки.

Добавить отдельные методы [Fact] без параметров в `DeepSpaceSaga.Motion.Tests.Ep0055Us0003Tk0001Tests`. Сравнить один длинный интервал и его разбиение при одинаковом времени. Нулевой шаг не продвигает позу. Ограничить ошибку по критериям истории. Ориентир для тестовой среды — `tests/DeepSpaceSaga.Motion.Tests/NavigationWaypointMathTests.cs:3–12`.

- **AC-4.** `StopMaxParityMotion` — Сравнить траектории от текущей скорости до нуля и до максимума при вводе одинаковых целей разными жестами.

**Общий сценарий.** На одном регуляторе доступны ввод м/с, 0/25/50/75/100%, «Стоп» и MAX. MAX и 100% дают один и тот же действующий максимум, «Стоп» и 0% запускают одно торможение. Изменение темпа мира не меняет задание.

Будущая проверка из корня DSS. Предел дерева процесса 300000 мс.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0055-us0003-tk0001/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:ArtifactsPath = "$run/build"
$env:UseArtifactsOutput = "true"
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Motion.Tests/DeepSpaceSaga.Motion.Tests.csproj -c Release --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
dotnet format src/DeepSpaceSaga.Motion/DeepSpaceSaga.Motion.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Motion/SpeedPlan.cs src/DeepSpaceSaga.Motion/HoldMotion.cs --report "$run/format-0"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
dotnet format tests/DeepSpaceSaga.Motion.Tests/DeepSpaceSaga.Motion.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Motion.Tests/Ep0055Us0003Tk0001Tests.cs --report "$run/format-1"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
$dll = "$run/build/bin/DeepSpaceSaga.Motion.Tests/release/DeepSpaceSaga.Motion.Tests.dll"
$filter = 'FullyQualifiedName=DeepSpaceSaga.Motion.Tests.Ep0055Us0003Tk0001Tests.ReachSixHundred|FullyQualifiedName=DeepSpaceSaga.Motion.Tests.Ep0055Us0003Tk0001Tests.ThenTwoHundred|FullyQualifiedName=DeepSpaceSaga.Motion.Tests.Ep0055Us0003Tk0001Tests.StopEqualsZero|FullyQualifiedName=DeepSpaceSaga.Motion.Tests.Ep0055Us0003Tk0001Tests.RejectInvalidSpeed|FullyQualifiedName=DeepSpaceSaga.Motion.Tests.Ep0055Us0003Tk0001Tests.StopMaxParityMotion'
$proc = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test',$dll,'--filter',$filter,'--results-directory',$run,'--logger','trx;LogFileName=focused.trx')
if (-not $proc.WaitForExit(300000)) { $proc.Kill($true); $proc.WaitForExit(); throw 'Timeout 300000 ms' }
if ($proc.ExitCode -ne 0) { throw 'Tests failed' }
$trx = [xml](Get-Content -Raw -LiteralPath "$run/focused.trx")
if ([int]$trx.TestRun.ResultSummary.Counters.passed -ne 5) { throw 'Missing or skipped test' }
```

## Definition of Done

- Изменения ограничены файлами из Code context. Выполнены все шаги, сохранены границы API и инварианты.
- Для AC-1, AC-2, AC-3, AC-4 в пределах motion зафиксированы ожидаемый и фактический результаты. Все именованные тесты обнаружены и прошли без пропусков.
- Сборка и проверка форматирования проходят. Исходные сбои воспроизведены и описаны отдельно, если они есть.
- Нет скрытых правок или открытых блокирующих решений. Приложены diff и путь к TRX. Проверка в игре оформляется отдельно владельцем.

## Self-containment check

Цель, исходные точки кода, разрешённые файлы, границы изменений и команды проверки перечислены выше. Входы предыдущих тикетов перечислены в зависимостях. При несовпадении базы сверить указанные символы и зафиксировать расхождение в Board.

## Исполнение

SpeedPlan интегрирует тягу до точного момента достижения скорости, затем движение без тяги по прежней дуге. Отдельно возвращает физическое время и путь.

Release DeepSpaceSaga.Motion.Tests, dotnet format whitespace --folder --include (изменённые C#), git diff --check — PASS. Тесты NOT RUN до общего прогона US-0003. Игра — оператор.

Проверка истории на 4578a43598c0fde14e3095d13b868395ee6c2f34 — PASS для 5 именованных методов. См. [реестр](../../Tickets.md). Игровая проверка открыта.
