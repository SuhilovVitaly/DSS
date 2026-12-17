---
epic: EP-0055-navigation-commands
story: EP-0055-US-0005-goto
ticket: EP-0055-US-0005-TK-0001-arrival-plan
title: "Рассчитать заход с остановкой в пределах 100 м"
stage: implemented
layer: motion
test_project: DeepSpaceSaga.Motion.Tests
depends_on: [EP-0055-US-0003-TK-0004-show-setspeed, EP-0055-US-0004-TK-0004-pass-input]
files_touched: 2
serves: [AC-1, AC-2, AC-3, AC-4]
created: 2026-12-14T16:13:12Z
previous_approval: workflow
revision: 4
approval: workflow
updated: 2026-12-17T08:47:24Z
---

# Рассчитать заход с остановкой в пределах 100 м

## Why

[US-0005](../EP-0055-US-0005-goto.md) · [EP-0055](../../Documentation.md) · Входные тикеты — [EP-0055/US-0003/TK-0004](../../EP-0055-US-0003-speed/EP-0055-US-0003-TK-0004-show-setspeed/EP-0055-US-0003-TK-0004-show-setspeed.md), [EP-0055/US-0004/TK-0004](../../EP-0055-US-0004-pass/EP-0055-US-0004-TK-0004-pass-input/EP-0055-US-0004-TK-0004-pass-input.md).

Как капитан, я выбираю точку и режим Go To. Компьютер трогается с места, выходит на курс и начинает торможение с учётом оставшегося пути. По прибытии корабль остаётся в выбранной точке. Для одной точки мне не нужно открывать список.

Для StopAtEnd проверять расстояние до самой координаты и нулевую скорость одновременно.

## Decisions

Историческое утверждение US-0005 от 2026-12-14T15:38:40Z — «утверждаю».

[Поручение D-4](../../Documentation.md#сокращение-команд) — сократить и оптимизировать команды.

2026-12-16T07:35:30Z · «Создай все без моего утверждения и дай мне результат как саммари сторис с пояснением того что в них». Поручение относится к подготовке полного плана. Индивидуального согласования содержания не было.

2026-12-17T08:47:24Z · D-5. «Давай переделаем эпик 55 по твоим рекомендациям. Обнови все сторисы и тикеты и проверь, что нужно изменить в эпике 56 с учетом новых команд.»

## Assumptions

Граница текущей истории. Go To — один участок «Маршрута» с остановкой. Повторно использовать этот же финиш на последней точке длинного пути и для назначения из журнала. Самостоятельную команду GoTo не регистрировать.

A-1. Сохранять детерминированность при одинаковых входах. Пределы брать из входного состояния, не из констант конкретного корабля. Схема данных приведена в [US-0001/TK-0001](../../EP-0055-US-0001-orders/EP-0055-US-0001-TK-0001-flight-dto/EP-0055-US-0001-TK-0001-flight-dto.md).

## Code context

Пути от корня DSS. Исходные ориентиры сверены по рабочему дереву при HEAD `cb376a7fd`. Новые файлы зависимостей должны появиться к началу тикета.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Motion/ArrivalPlan.cs` | Новый файл в этом тикете | Совместить этапы NavigationWaypointMath со SpeedPlan |
| `tests/DeepSpaceSaga.Motion.Tests/Ep0055Us0005Tk0001Tests.cs` | Новый файл в этом тикете | Именованные тесты результата |

## Public API after the change

Новый метод `public static FlightStep ArrivalPlan.Step(FlightFrame frame)`. Вход и результат определены в US-0001/TK-0001. Без чтения часов и глобального состояния.

## Implementation steps

1. `ArrivalPlan.cs` — Совместить этапы NavigationWaypointMath со SpeedPlan. Рассчитать оставшуюся длину пути с дугами и момент торможения с учётом текущей скорости. Найти достижимый повторный заход либо вернуть отказ до старта. Проверить ноль скорости и ошибку ≤1 единицы карты без коррекции координат.
2. `Ep0055Us0005Tk0001Tests.cs` — Добавить проверки `StartAtRest`, `StopInsideTolerance`, `TooShortForBraking`.
3. В пределах перечисленных файлов выполнить проверку D-5. Для StopAtEnd проверять расстояние до самой координаты и нулевую скорость одновременно. В Ep0055Us0005Tk0001Tests.cs добавить отдельный [Fact] ExplicitCentreMotion.

## Out of scope

Не сопровождать объект после фиксации координат. Не изменять файлы других слоёв и нормативные документы.

## Invariants

Время шага измеряется по движению. Одна единица карты равна 100 м, скорость задана в км/с, угол растёт по часовой стрелке от направления вверх. Источник — `DB/Documentation/01-Requirements/EngineRequirements.md:36–48`.

Цель фиксирована в мировых координатах. Щелчок по движущемуся объекту в этом режиме фиксирует показанную точку с явной пометкой.

При ручном вмешательстве управление возвращается пилоту, маршрут сохраняется на паузе.

## Tests

Целевые критерии истории для проверки своей части результата

- **AC-1.** Из покоя и с хода достичь точки в пределах 100 м с нулевой скоростью. Спустя ещё минуту движения корабль остаётся там. Позицию нельзя исправлять переносом в конце.
- **AC-2.** Если прямой тормозной путь слишком длинный, до подтверждения показать допустимый повторный заход или явный отказ. Пролёт с ненулевой скоростью не засчитывается.
- **AC-3.** Сравнить результат на базовом двигателе и шаттле. При исчерпании топлива действует штатное прерывание, приказ не получает ложный успех.

Добавить отдельные методы [Fact] без параметров в `DeepSpaceSaga.Motion.Tests.Ep0055Us0005Tk0001Tests`. Сравнить один длинный интервал и его разбиение при одинаковом времени. Нулевой шаг не продвигает позу. Ограничить ошибку по критериям истории. Ориентир для тестовой среды — `tests/DeepSpaceSaga.Motion.Tests/NavigationWaypointMathTests.cs:3–12`.

- **AC-4.** `ExplicitCentreMotion` — Для StopAtEnd проверять расстояние до самой координаты и нулевую скорость одновременно.

**Общий сценарий.** На пустой карте «Лететь сюда» сразу создаёт одноточечный черновик с остановкой без открытия списка точек. Для явного центра нет подмены радиусом взаимодействия.

Будущая проверка из корня DSS. Предел дерева процесса 300000 мс.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0055-us0005-tk0001/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:ArtifactsPath = "$run/build"
$env:UseArtifactsOutput = "true"
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Motion.Tests/DeepSpaceSaga.Motion.Tests.csproj -c Release --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
dotnet format src/DeepSpaceSaga.Motion/DeepSpaceSaga.Motion.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Motion/ArrivalPlan.cs --report "$run/format-0"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
dotnet format tests/DeepSpaceSaga.Motion.Tests/DeepSpaceSaga.Motion.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Motion.Tests/Ep0055Us0005Tk0001Tests.cs --report "$run/format-1"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
$dll = "$run/build/bin/DeepSpaceSaga.Motion.Tests/release/DeepSpaceSaga.Motion.Tests.dll"
$filter = 'FullyQualifiedName=DeepSpaceSaga.Motion.Tests.Ep0055Us0005Tk0001Tests.StartAtRest|FullyQualifiedName=DeepSpaceSaga.Motion.Tests.Ep0055Us0005Tk0001Tests.StopInsideTolerance|FullyQualifiedName=DeepSpaceSaga.Motion.Tests.Ep0055Us0005Tk0001Tests.TooShortForBraking|FullyQualifiedName=DeepSpaceSaga.Motion.Tests.Ep0055Us0005Tk0001Tests.ExplicitCentreMotion'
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

Заход состоит из ограниченного поворота на нулевой скорости, разгона до вычисленного пика, крейсерского участка и торможения. При промахе план тормозит по фактическому курсу и возвращается. Координаты не корректируются переносом.

Release DeepSpaceSaga.Motion.Tests, dotnet format whitespace --folder --include (изменённые C#), git diff --check — PASS. Тесты NOT RUN до общего прогона US-0005. Игра — оператор.

Проверка истории на 01aa7f28d586d65e90bf47dc83ff97b4b856ce0e — PASS для 4 именованных методов. См. [реестр](../../Tickets.md). Игровая проверка открыта.
