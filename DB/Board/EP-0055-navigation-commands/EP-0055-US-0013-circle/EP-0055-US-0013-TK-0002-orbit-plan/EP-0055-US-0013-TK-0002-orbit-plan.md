---
epic: EP-0055-navigation-commands
story: EP-0055-US-0013-circle
ticket: EP-0055-US-0013-TK-0002-orbit-plan
title: "Пройти вход на касательную и полный оборот"
stage: implemented
layer: motion
test_project: DeepSpaceSaga.Motion.Tests
depends_on: [EP-0055-US-0013-TK-0001-orbit-limit]
files_touched: 2
serves: [AC-1, AC-2, AC-3, AC-4, AC-5]
created: 2026-12-14T16:13:12Z
approval: workflow
revision: 2
updated: 2026-12-17T08:47:24Z
---

# Пройти вход на касательную и полный оборот

## Why

[US-0013](../EP-0055-US-0013-circle.md) · [EP-0055](../../Documentation.md) · Входные тикеты — [EP-0055/US-0013/TK-0001](../EP-0055-US-0013-TK-0001-orbit-limit/EP-0055-US-0013-TK-0001-orbit-limit.md).

Как пилот, я выбираю «Сопровождение → Облёт», радиус и сторону облёта. Компьютер рассчитывает скорость, выводит корабль на касательную и ведёт его вокруг наблюдаемого объекта. Если корабль летит слишком быстро, компьютер автоматически тормозит до максимальной скорости, при которой можно удерживать выбранный радиус. На карте видны окружность относительно цели и прогнозируемая траектория корабля. Там же можно сменить режим сопровождения.

Сравнить направления обхода и непрерывность входа на касательную с текущей позы.

## Decisions

Утверждение US-0013 от 2026-12-14T15:48:42Z — «утверждаю и добавление - если скорость корабля слишком велика для удержания орбиты ее нужно сбросить до максимально подходящей для удерживания орбиты».

2026-12-17T08:47:24Z · D-5. «Давай переделаем эпик 55 по твоим рекомендациям. Обнови все сторисы и тикеты и проверь, что нужно изменить в эпике 56 с учетом новых команд.»

## Assumptions

A-1. Сохранять детерминированность при одинаковых входах. Пределы брать из входного состояния, не из констант конкретного корабля. Схема данных приведена в [US-0001/TK-0001](../../EP-0055-US-0001-orders/EP-0055-US-0001-TK-0001-flight-dto/EP-0055-US-0001-TK-0001-flight-dto.md).

## Code context

Пути от корня DSS. Исходные ориентиры сверены по рабочему дереву при HEAD `cb376a7fd`. Новые файлы зависимостей должны появиться к началу тикета.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Motion/OrbitPlan.cs` | Новый файл в этом тикете | Использовать OrbitSpeedLimit при входе и на каждом участке |
| `tests/DeepSpaceSaga.Motion.Tests/Ep0055Us0013Tk0002Tests.cs` | Новый файл в этом тикете | Именованные тесты результата |

## Public API after the change

Новый метод `public static FlightStep OrbitPlan.Step(FlightFrame frame)`. Вход и результат определены в US-0001/TK-0001. Без чтения часов и глобального состояния.

## Implementation steps

1. `OrbitPlan.cs` — Использовать OrbitSpeedLimit при входе и на каждом участке. Планировать торможение до касательной с запасом пути, при необходимости сначала сделать более широкий заход. Применять реальную тягу и ограниченный поворот. Поддерживать радиус и выбранный знак углового движения в системе цели. При изменении предела пересчитать скорость, не менять задание. Проверить полный оборот для двух сторон и предел ошибки max(100 м, 5% радиуса).
2. `Ep0055Us0013Tk0002Tests.cs` — Добавить проверки `BothSidesInsideOutside`, `OverspeedEntry`, `MovingCircle`, `NoTeleport`.
3. В пределах перечисленных файлов выполнить проверку D-5. Сравнить направления обхода и непрерывность входа на касательную с текущей позы. В Ep0055Us0013Tk0002Tests.cs добавить отдельный [Fact] CircleModeMotion.

## Out of scope

Не подключать гравитацию, не менять команды координатного пролёта. Не изменять файлы других слоёв и нормативные документы.

## Invariants

Время шага измеряется по движению. Одна единица карты равна 100 м, скорость задана в км/с, угол растёт по часовой стрелке от направления вверх. Источник — `DB/Documentation/01-Requirements/EngineRequirements.md:36–48`.

Облёт обеспечивается управлением двигателем. Гравитация, преобразование свободного корабля в объект заданной орбиты и изменение старого engine.orbit исключены.

Расход топлива рассчитывается по действующим правилам.

## Tests

Целевые критерии истории для проверки своей части результата

- **AC-1.** Проверить старт с места, изнутри и снаружи окружности. Облететь неподвижную цель по часовой стрелке и против неё. После выхода на круг пройти полный оборот без смены направления и продолжить облёт. Допустимое отклонение от радиуса — большее из 100 м и 5% заданного радиуса.
- **AC-2.** При равномерном движении центра проверить расстояние и направление в системе цели. Корабль соблюдает собственные пределы скорости, ускорения и поворота в мировых координатах.
- **AC-3.** При входе в манёвр и во время облёта проверять, позволяет ли скорость удерживать заданный радиус. При превышении автоматически снижать фактическую скорость до максимально допустимой для устойчивого облёта. Учитывать тормозной путь, движение центра и возможности двигателя. Сохранить радиус и сторону облёта. Избыток скорости сам по себе не повод отклонять выполнимую команду или требовать ручного торможения.
- **AC-4.** Если допустимого режима облёта нет, сообщить причину. Не перемещать корабль скачком на окружность. При потере цели или ручной отмене прекратить автоматическое управление.

Добавить отдельные методы [Fact] без параметров в `DeepSpaceSaga.Motion.Tests.Ep0055Us0013Tk0002Tests`. Сравнить один длинный интервал и его разбиение при одинаковом времени. Нулевой шаг не продвигает позу. Ограничить ошибку по критериям истории. Ориентир для тестовой среды — `tests/DeepSpaceSaga.Motion.Tests/NavigationWaypointMathTests.cs:3–12`.

- **AC-5.** `CircleModeMotion` — Сравнить направления обхода и непрерывность входа на касательную с текущей позы.

**Общий сценарий.** Выбрать «Сопровождение → Облёт», радиус и сторону. При смене положения силами одного приказа старые коррекции прекращаются. Нет отдельной кнопки орбиты и связи с координатным пролётом.

Будущая проверка из корня DSS. Предел дерева процесса 300000 мс.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0055-us0013-tk0002/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:ArtifactsPath = "$run/build"
$env:UseArtifactsOutput = "true"
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Motion.Tests/DeepSpaceSaga.Motion.Tests.csproj -c Release --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
dotnet format src/DeepSpaceSaga.Motion/DeepSpaceSaga.Motion.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Motion/OrbitPlan.cs --report "$run/format-0"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
dotnet format tests/DeepSpaceSaga.Motion.Tests/DeepSpaceSaga.Motion.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Motion.Tests/Ep0055Us0013Tk0002Tests.cs --report "$run/format-1"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
$dll = "$run/build/bin/DeepSpaceSaga.Motion.Tests/release/DeepSpaceSaga.Motion.Tests.dll"
$filter = 'FullyQualifiedName=DeepSpaceSaga.Motion.Tests.Ep0055Us0013Tk0002Tests.BothSidesInsideOutside|FullyQualifiedName=DeepSpaceSaga.Motion.Tests.Ep0055Us0013Tk0002Tests.OverspeedEntry|FullyQualifiedName=DeepSpaceSaga.Motion.Tests.Ep0055Us0013Tk0002Tests.MovingCircle|FullyQualifiedName=DeepSpaceSaga.Motion.Tests.Ep0055Us0013Tk0002Tests.NoTeleport|FullyQualifiedName=DeepSpaceSaga.Motion.Tests.Ep0055Us0013Tk0002Tests.CircleModeMotion'
$proc = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test',$dll,'--filter',$filter,'--results-directory',$run,'--logger','trx;LogFileName=focused.trx')
if (-not $proc.WaitForExit(300000)) { $proc.Kill($true); $proc.WaitForExit(); throw 'Timeout 300000 ms' }
if ($proc.ExitCode -ne 0) { throw 'Tests failed' }
$trx = [xml](Get-Content -Raw -LiteralPath "$run/focused.trx")
if ([int]$trx.TestRun.ResultSummary.Counters.passed -ne 5) { throw 'Missing or skipped test' }
```

## Definition of Done

- Изменения ограничены файлами из Code context. Выполнены все шаги, сохранены границы API и инварианты.
- Для AC-1, AC-2, AC-3, AC-4, AC-5 в пределах motion зафиксированы ожидаемый и фактический результаты. Все именованные тесты обнаружены и прошли без пропусков.
- Сборка и проверка форматирования проходят. Исходные сбои воспроизведены и описаны отдельно, если они есть.
- Нет скрытых правок или открытых блокирующих решений. Приложены diff и путь к TRX. Проверка в игре оформляется отдельно владельцем.

## Self-containment check

Цель, исходные точки кода, разрешённые файлы, границы изменений и команды проверки перечислены выше. Входы предыдущих тикетов перечислены в зависимостях. При несовпадении базы сверить указанные символы и зафиксировать расхождение в Board.

## Исполнение

Построен непрерывный заход по полю направлений с упреждением касательной, ограничениями двигателя и торможением при избытке скорости. Круг остаётся активным.

Release DeepSpaceSaga.Motion.Tests, dotnet format whitespace --folder --include (изменённые C#), git diff --check — PASS. Тесты NOT RUN до общего прогона US-0013. Игра — оператор.

Проверка истории на e96b34025c2e4e99033ff96d08aa32de76e235cb — PASS для 5 именованных методов. См. [реестр](../../Tickets.md). Игровая проверка открыта.
