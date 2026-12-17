---
epic: EP-0055-navigation-commands
story: EP-0055-US-0004-pass
ticket: EP-0055-US-0004-TK-0001-passage
title: "Найти первое пересечение допуска на участке"
stage: implemented
layer: motion
test_project: DeepSpaceSaga.Motion.Tests
depends_on: [EP-0055-US-0001-TK-0005-card]
files_touched: 3
serves: [AC-1, AC-2, AC-4]
created: 2026-12-14T16:13:12Z
previous_approval: workflow
revision: 4
approval: workflow
updated: 2026-12-17T08:47:24Z
---

# Найти первое пересечение допуска на участке

## Why

[US-0004](../EP-0055-US-0004-pass.md) · [EP-0055](../../Documentation.md) · Входные тикеты — [EP-0055/US-0001/TK-0005](../../EP-0055-US-0001-orders/EP-0055-US-0001-TK-0005-card/EP-0055-US-0001-TK-0005-card.md).

Как капитан, я выбираю Fly Through («Пролететь через точку») через Ctrl+ЛКМ. Я вижу траекторию на карте, включая предварительный отход для разворота. При выборе новой точки корабль перестраивает маршрут с текущей позиции. Такой же пролёт доступен через меню точки.

Проверить одинаковое пересечение для быстрого и обычного пролёта, в том числе касание между снимками.

## Decisions

Историческое утверждение US-0004 от 2026-12-14T15:37:49Z — «утверждаю».

[Поручение D-4](../../Documentation.md#сокращение-команд) — сократить и оптимизировать команды.

2026-12-16T07:35:30Z · «Создай все без моего утверждения и дай мне результат как саммари сторис с пояснением того что в них». Поручение относится к подготовке полного плана. Индивидуального согласования содержания не было.

2026-12-17T08:47:24Z · D-5. «Давай переделаем эпик 55 по твоим рекомендациям. Обнови все сторисы и тикеты и проверь, что нужно изменить в эпике 56 с учетом новых команд.»

## Assumptions

Граница текущей истории. Fly Through — вариант завершения единого «Маршрута». Ctrl+ЛКМ отправляет один пролёт. Старый engine.orbit обслуживать через тот же расчёт участка, сохраняя прежние записи.

A-1. Сохранять детерминированность при одинаковых входах. Пределы брать из входного состояния, не из констант конкретного корабля. Схема данных приведена в [US-0001/TK-0001](../../EP-0055-US-0001-orders/EP-0055-US-0001-TK-0001-flight-dto/EP-0055-US-0001-TK-0001-flight-dto.md).

## Code context

Пути от корня DSS. Исходные ориентиры сверены по рабочему дереву при HEAD `cb376a7fd`. Новые файлы зависимостей должны появиться к началу тикета.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Motion/NavigationWaypointMath.cs` | `src/DeepSpaceSaga.Motion/NavigationWaypointMath.cs:194` · Проверка отрезка | Проверить прямой и боковой заходы, предварительный отход и разворот за кормой |
| `src/DeepSpaceSaga.Motion/LinearMotionPredictor.cs` | `src/DeepSpaceSaga.Motion/LinearMotionPredictor.cs:46` · Прогноз позы | Использовать ту же разбивку StagedStep при прогнозе |
| `tests/DeepSpaceSaga.Motion.Tests/Ep0055Us0004Tk0001Tests.cs` | Новый файл в этом тикете | Именованные тесты результата |

## Public API after the change

Добавить public static double? NavigationWaypointMath.FirstEntry(double x0, double y0, double x1, double y1, double x, double y, double radius) для прямого отрезка. Результат — доля от 0 до 1 или null. Сохранить CheckSegmentArrival.

## Implementation steps

1. `NavigationWaypointMath.cs` — Проверить прямой и боковой заходы, предварительный отход и разворот за кормой. Для каждого пройденного участка найти первый вход в окружность радиусом ArrivalEpsilon, включая касание и нулевую длину. На дуге проверять фактический участок, не срезать поворот хордой.
2. `LinearMotionPredictor.cs` — Использовать ту же разбивку StagedStep при прогнозе. После первого входа продолжить оставшееся время по достигнутому курсу с сохранением скорости.
3. `Ep0055Us0004Tk0001Tests.cs` — Добавить проверки `StraightAndLateral`, `ClosePointBehind`, `TangentAndLongStep`.
4. В пределах перечисленных файлов выполнить проверку D-5. Проверить одинаковое пересечение для быстрого и обычного пролёта, в том числе касание между снимками. В Ep0055Us0004Tk0001Tests.cs добавить отдельный [Fact] PassEntryParityMotion.

## Out of scope

Не менять ID старого Orbit, не добавлять торможение. Не изменять файлы других слоёв и нормативные документы.

## Invariants

Время шага измеряется по движению. Одна единица карты равна 100 м, скорость задана в км/с, угол растёт по часовой стрелке от направления вверх. Источник — `DB/Documentation/01-Requirements/EngineRequirements.md:36–48`.

Существующий идентификатор engine.orbit остаётся совместимым. Он не превращается в новый облёт объекта.

## Tests

Целевые критерии истории для проверки своей части результата

- **AC-1.** Проверить прямой курс, точку сбоку и близкую точку за кормой. Сохраняются ограничения поворота и текущая скорость, включая участок предварительного отхода.
- **AC-2.** Пересечение допуска 100 м между двумя обновлениями засчитывается один раз. После прохода корабль продолжает движение без возврата и торможения.

Добавить отдельные методы [Fact] без параметров в `DeepSpaceSaga.Motion.Tests.Ep0055Us0004Tk0001Tests`. Сравнить один длинный интервал и его разбиение при одинаковом времени. Нулевой шаг не продвигает позу. Ограничить ошибку по критериям истории. Ориентир для тестовой среды — `tests/DeepSpaceSaga.Motion.Tests/NavigationWaypointMathTests.cs:3–12`.

- **AC-4.** `PassEntryParityMotion` — Проверить одинаковое пересечение для быстрого и обычного пролёта, в том числе касание между снимками.

**Общий сценарий.** Ctrl+ЛКМ и «Пролететь» в меню точки дают одинаковый проход. Открытие меню не меняет курс. После пролёта нет скрытой остановки или перехода в облёт.

Будущая проверка из корня DSS. Предел дерева процесса 300000 мс.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0055-us0004-tk0001/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:ArtifactsPath = "$run/build"
$env:UseArtifactsOutput = "true"
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Motion.Tests/DeepSpaceSaga.Motion.Tests.csproj -c Release --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
dotnet format src/DeepSpaceSaga.Motion/DeepSpaceSaga.Motion.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Motion/NavigationWaypointMath.cs src/DeepSpaceSaga.Motion/LinearMotionPredictor.cs --report "$run/format-0"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
dotnet format tests/DeepSpaceSaga.Motion.Tests/DeepSpaceSaga.Motion.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Motion.Tests/Ep0055Us0004Tk0001Tests.cs --report "$run/format-1"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
$dll = "$run/build/bin/DeepSpaceSaga.Motion.Tests/release/DeepSpaceSaga.Motion.Tests.dll"
$filter = 'FullyQualifiedName=DeepSpaceSaga.Motion.Tests.Ep0055Us0004Tk0001Tests.StraightAndLateral|FullyQualifiedName=DeepSpaceSaga.Motion.Tests.Ep0055Us0004Tk0001Tests.ClosePointBehind|FullyQualifiedName=DeepSpaceSaga.Motion.Tests.Ep0055Us0004Tk0001Tests.TangentAndLongStep|FullyQualifiedName=DeepSpaceSaga.Motion.Tests.Ep0055Us0004Tk0001Tests.PassEntryParityMotion'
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

Добавлены первое пересечение отрезка и ориентированной дуги, касание и вырожденный участок. Прогноз пошагового поворота прекращает наведение по факту пересечения и проходит остаток времени с прежней скоростью.

Release DeepSpaceSaga.Motion.Tests, dotnet format whitespace --folder --include (изменённые C#), git diff --check — PASS. Тесты NOT RUN до общего прогона US-0004. Игра — оператор.

Проверка истории на a09370bbea19104021b57240b45b866d24270190 — PASS для 4 именованных методов. См. [реестр](../../Tickets.md). Игровая проверка открыта.
