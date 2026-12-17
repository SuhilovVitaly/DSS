---
epic: EP-0055-navigation-commands
story: EP-0055-US-0013-circle
ticket: EP-0055-US-0013-TK-0001-orbit-limit
title: "Вычислить наибольшую устойчивую скорость облёта"
stage: implemented
layer: motion
test_project: DeepSpaceSaga.Motion.Tests
depends_on: [EP-0055-US-0011-TK-0004-show-keepdistance]
files_touched: 2
serves: [AC-2, AC-3, AC-5]
created: 2026-12-14T16:13:12Z
approval: workflow
revision: 2
updated: 2026-12-17T08:47:24Z
---

# Вычислить наибольшую устойчивую скорость облёта

## Why

[US-0013](../EP-0055-US-0013-circle.md) · [EP-0055](../../Documentation.md) · Входные тикеты — [EP-0055/US-0011/TK-0004](../../EP-0055-US-0011-distance/EP-0055-US-0011-TK-0004-show-keepdistance/EP-0055-US-0011-TK-0004-show-keepdistance.md).

Как пилот, я выбираю «Сопровождение → Облёт», радиус и сторону облёта. Компьютер рассчитывает скорость, выводит корабль на касательную и ведёт его вокруг наблюдаемого объекта. Если корабль летит слишком быстро, компьютер автоматически тормозит до максимальной скорости, при которой можно удерживать выбранный радиус. На карте видны окружность относительно цели и прогнозируемая траектория корабля. Там же можно сменить режим сопровождения.

Проверить достижимость полного оборота при заданной скорости центра. Сохранять радиус при снижении скорости.

## Decisions

Утверждение US-0013 от 2026-12-14T15:48:42Z — «утверждаю и добавление - если скорость корабля слишком велика для удержания орбиты ее нужно сбросить до максимально подходящей для удерживания орбиты».

2026-12-17T08:47:24Z · D-5. «Давай переделаем эпик 55 по твоим рекомендациям. Обнови все сторисы и тикеты и проверь, что нужно изменить в эпике 56 с учетом новых команд.»

## Assumptions

A-1. Для равномерного центра выбирать наибольшую устойчивую постоянную скорость относительно центра для полного оборота. Не считать мгновенный запас на одной дуге пределом для всего круга. Точность подбора проверить сходимостью при уменьшении шага и граничным тестом. Схема данных приведена в [US-0001/TK-0001](../../EP-0055-US-0001-orders/EP-0055-US-0001-TK-0001-flight-dto/EP-0055-US-0001-TK-0001-flight-dto.md).

## Code context

Пути от корня DSS. Исходные ориентиры сверены по рабочему дереву при HEAD `cb376a7fd`. Новые файлы зависимостей должны появиться к началу тикета.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Motion/OrbitSpeedLimit.cs` | Новый файл в этом тикете | Для неподвижного центра проверить ограничение скорости через радиус в км и темп поворота в рад/с |
| `tests/DeepSpaceSaga.Motion.Tests/Ep0055Us0013Tk0001Tests.cs` | Новый файл в этом тикете | Именованные тесты результата |

## Public API after the change

Новая функция public static (double RelativeKmS, double WorldKmS, double BrakeKm)? OrbitSpeedLimit.Resolve(FlightFrame frame). WorldKmS относится к текущей фазе, null означает отсутствие устойчивого режима.

## Implementation steps

1. `OrbitSpeedLimit.cs` — Для неподвижного центра проверить ограничение скорости через радиус в км и темп поворота в рад/с. Для движущегося сложить векторы центра и касательной. Проверять на всём обороте мировые скорость, изменение модуля и угла по времени. Найти верхнюю границу выполнимого режима, проверить саму границу и следующий больший кандидат. Отличить нулевую допустимую скорость от отсутствия тяги для входа. Вернуть также тормозной путь до входа. Начальная оценка для неподвижного центра — min(vMax, R·ωMax). При движении центра учитывать модуль суммы векторов и производную направления этой суммы. Проверить встречную и попутную фазу, включая близкую к нулю мировую скорость.
2. `Ep0055Us0013Tk0001Tests.cs` — Добавить проверки `StaticLimit`, `MovingCenterWorldBounds`, `NoFeasibleSpeed`.
3. В пределах перечисленных файлов выполнить проверку D-5. Проверить достижимость полного оборота при заданной скорости центра. Сохранять радиус при снижении скорости. В Ep0055Us0013Tk0001Tests.cs добавить отдельный [Fact] CircleModeMotion.

## Out of scope

Не подключать гравитацию, не менять команды координатного пролёта. Не изменять файлы других слоёв и нормативные документы.

## Invariants

Время шага измеряется по движению. Одна единица карты равна 100 м, скорость задана в км/с, угол растёт по часовой стрелке от направления вверх. Источник — `DB/Documentation/01-Requirements/EngineRequirements.md:36–48`.

Облёт обеспечивается управлением двигателем. Гравитация, преобразование свободного корабля в объект заданной орбиты и изменение старого engine.orbit исключены.

Расход топлива рассчитывается по действующим правилам.

## Tests

Целевые критерии истории для проверки своей части результата

- **AC-2.** При равномерном движении центра проверить расстояние и направление в системе цели. Корабль соблюдает собственные пределы скорости, ускорения и поворота в мировых координатах.
- **AC-3.** При входе в манёвр и во время облёта проверять, позволяет ли скорость удерживать заданный радиус. При превышении автоматически снижать фактическую скорость до максимально допустимой для устойчивого облёта. Учитывать тормозной путь, движение центра и возможности двигателя. Сохранить радиус и сторону облёта. Избыток скорости сам по себе не повод отклонять выполнимую команду или требовать ручного торможения.

Добавить отдельные методы [Fact] без параметров в `DeepSpaceSaga.Motion.Tests.Ep0055Us0013Tk0001Tests`. Сравнить один длинный интервал и его разбиение при одинаковом времени. Нулевой шаг не продвигает позу. Ограничить ошибку по критериям истории. Ориентир для тестовой среды — `tests/DeepSpaceSaga.Motion.Tests/NavigationWaypointMathTests.cs:3–12`.

- **AC-5.** `CircleModeMotion` — Проверить достижимость полного оборота при заданной скорости центра. Сохранять радиус при снижении скорости.

**Общий сценарий.** Выбрать «Сопровождение → Облёт», радиус и сторону. При смене положения силами одного приказа старые коррекции прекращаются. Нет отдельной кнопки орбиты и связи с координатным пролётом.

Будущая проверка из корня DSS. Предел дерева процесса 300000 мс.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0055-us0013-tk0001/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:ArtifactsPath = "$run/build"
$env:UseArtifactsOutput = "true"
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Motion.Tests/DeepSpaceSaga.Motion.Tests.csproj -c Release --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
dotnet format src/DeepSpaceSaga.Motion/DeepSpaceSaga.Motion.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Motion/OrbitSpeedLimit.cs --report "$run/format-0"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
dotnet format tests/DeepSpaceSaga.Motion.Tests/DeepSpaceSaga.Motion.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Motion.Tests/Ep0055Us0013Tk0001Tests.cs --report "$run/format-1"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
$dll = "$run/build/bin/DeepSpaceSaga.Motion.Tests/release/DeepSpaceSaga.Motion.Tests.dll"
$filter = 'FullyQualifiedName=DeepSpaceSaga.Motion.Tests.Ep0055Us0013Tk0001Tests.StaticLimit|FullyQualifiedName=DeepSpaceSaga.Motion.Tests.Ep0055Us0013Tk0001Tests.MovingCenterWorldBounds|FullyQualifiedName=DeepSpaceSaga.Motion.Tests.Ep0055Us0013Tk0001Tests.NoFeasibleSpeed|FullyQualifiedName=DeepSpaceSaga.Motion.Tests.Ep0055Us0013Tk0001Tests.CircleModeMotion'
$proc = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test',$dll,'--filter',$filter,'--results-directory',$run,'--logger','trx;LogFileName=focused.trx')
if (-not $proc.WaitForExit(300000)) { $proc.Kill($true); $proc.WaitForExit(); throw 'Timeout 300000 ms' }
if ($proc.ExitCode -ne 0) { throw 'Tests failed' }
$trx = [xml](Get-Content -Raw -LiteralPath "$run/focused.trx")
if ([int]$trx.TestRun.ResultSummary.Counters.passed -ne 4) { throw 'Missing or skipped test' }
```

## Definition of Done

- Изменения ограничены файлами из Code context. Выполнены все шаги, сохранены границы API и инварианты.
- Для AC-2, AC-3, AC-5 в пределах motion зафиксированы ожидаемый и фактический результаты. Все именованные тесты обнаружены и прошли без пропусков.
- Сборка и проверка форматирования проходят. Исходные сбои воспроизведены и описаны отдельно, если они есть.
- Нет скрытых правок или открытых блокирующих решений. Приложены diff и путь к TRX. Проверка в игре оформляется отдельно владельцем.

## Self-containment check

Цель, исходные точки кода, разрешённые файлы, границы изменений и команды проверки перечислены выше. Входы предыдущих тикетов перечислены в зависимостях. При несовпадении базы сверить указанные символы и зафиксировать расхождение в Board.

## Исполнение

Верхняя граница получена из экстремумов полной окружности. Обе области по разные стороны скорости центра проверяются отдельно. Рассчитан путь снижения относительной скорости.

Release DeepSpaceSaga.Motion.Tests, dotnet format whitespace --folder --include (изменённые C#), git diff --check — PASS. Тесты NOT RUN до общего прогона US-0013. Игра — оператор.

Проверка истории на e96b34025c2e4e99033ff96d08aa32de76e235cb — PASS для 4 именованных методов. См. [реестр](../../Tickets.md). Игровая проверка открыта.
