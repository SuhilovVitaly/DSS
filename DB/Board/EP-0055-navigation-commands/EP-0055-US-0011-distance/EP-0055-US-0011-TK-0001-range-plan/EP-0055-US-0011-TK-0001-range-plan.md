---
epic: EP-0055-navigation-commands
story: EP-0055-US-0011-distance
ticket: EP-0055-US-0011-TK-0001-range-plan
title: "Удержать дистанцию с разными порогами входа и выхода"
stage: implemented
layer: motion
test_project: DeepSpaceSaga.Motion.Tests
depends_on: [EP-0055-US-0007-TK-0004-show-matchvelocity, EP-0055-US-0023-TK-0004-view]
files_touched: 2
serves: [AC-1, AC-2, AC-4]
created: 2026-12-14T16:13:12Z
previous_approval: workflow
revision: 4
approval: workflow
updated: 2026-12-17T08:47:24Z
---

# Удержать дистанцию с разными порогами входа и выхода

## Why

[US-0011](../EP-0055-US-0011-distance.md) · [EP-0055](../../Documentation.md) · Входные тикеты — [EP-0055/US-0007/TK-0004](../../EP-0055-US-0007-match/EP-0055-US-0007-TK-0004-show-matchvelocity/EP-0055-US-0007-TK-0004-show-matchvelocity.md), [EP-0055/US-0023/TK-0004](../../EP-0055-US-0023-cruise-limit/EP-0055-US-0023-TK-0004-view/EP-0055-US-0023-TK-0004-view.md).

Как капитан, я выбираю «Сопровождение → Свободное» и нужную дальность. Корабль сокращает или увеличивает разрыв и затем удерживает его с любой удобной стороны. Прерывать режим после первого достижения дистанции не нужно. Я выбираю свободное положение в меню сопровождения.

Проверять скалярную ошибку, без привязки к корме и без навязанной угловой скорости.

## Decisions

Историческое утверждение US-0011 от 2026-12-14T15:45:21Z — «утверждаю».

[Поручение D-4](../../Documentation.md#сокращение-команд) — сократить и оптимизировать команды.

2026-12-16T07:35:30Z · «Создай все без моего утверждения и дай мне результат как саммари сторис с пояснением того что в них». Поручение относится к подготовке полного плана. Индивидуального согласования содержания не было.

2026-12-17T08:47:24Z · D-5. «Давай переделаем эпик 55 по твоим рекомендациям. Обнови все сторисы и тикеты и проверь, что нужно изменить в эпике 56 с учетом новых команд.»

## Assumptions

Граница текущей истории. Удержание интервала само устраняет и слишком малую, и слишком большую дальность. Завершение коррекции оставляет удержание включённым. Разового отхода до порога нет.

A-1. Сохранять детерминированность при одинаковых входах. Пределы брать из входного состояния, не из констант конкретного корабля. Схема данных приведена в [US-0001/TK-0001](../../EP-0055-US-0001-orders/EP-0055-US-0001-TK-0001-flight-dto/EP-0055-US-0001-TK-0001-flight-dto.md).

## Code context

Пути от корня DSS. Исходные ориентиры сверены по рабочему дереву при HEAD `cb376a7fd`. Новые файлы зависимостей должны появиться к началу тикета.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Motion/RangePlan.cs` | Новый файл в этом тикете | Считать ошибку между центрами без привязки к корме |
| `tests/DeepSpaceSaga.Motion.Tests/Ep0055Us0011Tk0001Tests.cs` | Новый файл в этом тикете | Именованные тесты результата |

## Public API after the change

Новый метод `public static FlightStep RangePlan.Step(FlightFrame frame)`. Вход и результат определены в US-0001/TK-0001. Без чтения часов и глобального состояния.

## Implementation steps

1. `RangePlan.cs` — Считать ошибку между центрами без привязки к корме. При модуле ошибки выше max(0,1 км, 5% задания) включить коррекцию, при половине допуска или ниже выключить. Гасить относительную радиальную скорость заранее. Для 5 км проверить 250 и 125 м, оба старта и 60 с удержания без частой смены тяги.
2. `Ep0055Us0011Tk0001Tests.cs` — Добавить проверки `FromTwoAndEight`, `HysteresisAtFive`, `HeadingOnlyChange`.
3. В пределах перечисленных файлов выполнить проверку D-5. Проверять скалярную ошибку, без привязки к корме и без навязанной угловой скорости. В Ep0055Us0011Tk0001Tests.cs добавить отдельный [Fact] FreePositionMotion.

## Out of scope

Не назначать обязательную сторону или позицию за кормой. Не изменять файлы других слоёв и нормативные документы.

## Invariants

Время шага измеряется по движению. Одна единица карты равна 100 м, скорость задана в км/с, угол растёт по часовой стрелке от направления вверх. Источник — `DB/Documentation/01-Requirements/EngineRequirements.md:36–48`.

Дальность измеряется между центрами объектов. Сторона относительно курса цели свободна. Расход топлива подчиняется действующим правилам.

Допустимое отклонение — 5% заданной дистанции, минимум 100 м. Коррекция начинается, когда абсолютная ошибка превышает допуск, и завершается, когда ошибка уменьшается до половины допуска. Для 5 км эти пороги равны 250 и 125 м соответственно.

## Tests

Целевые критерии истории для проверки своей части результата

- **AC-1.** При заданных 5 км проверить старт в 2 и 8 км. В обоих случаях корабль входит в диапазон 4,75–5,25 км и удерживает его на контрольной траектории минимум 60 физических секунд без постоянного переключения разгона и торможения. После проверки режим продолжает работать.
- **AC-2.** При плавном смещении цели корабль корректирует курс и скорость. Выход за корму не обязателен. Разворот цели на месте не вынуждает корабль обходить её.

Добавить отдельные методы [Fact] без параметров в `DeepSpaceSaga.Motion.Tests.Ep0055Us0011Tk0001Tests`. Сравнить один длинный интервал и его разбиение при одинаковом времени. Нулевой шаг не продвигает позу. Ограничить ошибку по критериям истории. Ориентир для тестовой среды — `tests/DeepSpaceSaga.Motion.Tests/NavigationWaypointMathTests.cs:3–12`.

- **AC-4.** `FreePositionMotion` — Проверять скалярную ошибку, без привязки к корме и без навязанной угловой скорости.

**Общий сценарий.** В «Сопровождении» выбрать «Свободное». После выхода на дистанцию режим остаётся активным, в отличие от одноразового сближения. Поворот цели на месте не навязывает обход.

Будущая проверка из корня DSS. Предел дерева процесса 300000 мс.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0055-us0011-tk0001/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:ArtifactsPath = "$run/build"
$env:UseArtifactsOutput = "true"
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Motion.Tests/DeepSpaceSaga.Motion.Tests.csproj -c Release --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
dotnet format src/DeepSpaceSaga.Motion/DeepSpaceSaga.Motion.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Motion/RangePlan.cs --report "$run/format-0"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
dotnet format tests/DeepSpaceSaga.Motion.Tests/DeepSpaceSaga.Motion.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Motion.Tests/Ep0055Us0011Tk0001Tests.cs --report "$run/format-1"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
$dll = "$run/build/bin/DeepSpaceSaga.Motion.Tests/release/DeepSpaceSaga.Motion.Tests.dll"
$filter = 'FullyQualifiedName=DeepSpaceSaga.Motion.Tests.Ep0055Us0011Tk0001Tests.FromTwoAndEight|FullyQualifiedName=DeepSpaceSaga.Motion.Tests.Ep0055Us0011Tk0001Tests.HysteresisAtFive|FullyQualifiedName=DeepSpaceSaga.Motion.Tests.Ep0055Us0011Tk0001Tests.HeadingOnlyChange|FullyQualifiedName=DeepSpaceSaga.Motion.Tests.Ep0055Us0011Tk0001Tests.FreePositionMotion'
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

Коррекция по радиальной ошибке с двумя порогами и торможением по оставшемуся пути. Вектор скорости центра учитывается без фиксации стороны.

Release DeepSpaceSaga.Motion.Tests, dotnet format whitespace --folder --include (изменённые C#), git diff --check — PASS. Тесты NOT RUN до общего прогона US-0011. Игра — оператор.

Проверка истории на 42ea0f851b26f95fc648e9dde022975c3cf856df — PASS для 4 именованных методов. См. [реестр](../../Tickets.md). Игровая проверка открыта.
