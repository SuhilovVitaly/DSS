---
epic: EP-0055-navigation-commands
story: EP-0055-US-0007-match
ticket: EP-0055-US-0007-TK-0001-velocity-plan
title: "Сопоставить векторы скорости в один момент"
stage: implemented
layer: motion
test_project: DeepSpaceSaga.Motion.Tests
depends_on: [EP-0055-US-0003-TK-0004-show-setspeed, EP-0055-US-0006-TK-0004-show-alignto]
files_touched: 2
serves: [AC-1, AC-2, AC-3, AC-4]
created: 2026-12-14T16:13:12Z
previous_approval: workflow
revision: 4
approval: workflow
updated: 2026-12-17T08:47:24Z
---

# Сопоставить векторы скорости в один момент

## Why

[US-0007](../EP-0055-US-0007-match.md) · [EP-0055](../../Documentation.md) · Входные тикеты — [EP-0055/US-0003/TK-0004](../../EP-0055-US-0003-speed/EP-0055-US-0003-TK-0004-show-setspeed/EP-0055-US-0003-TK-0004-show-setspeed.md), [EP-0055/US-0006/TK-0004](../../EP-0055-US-0006-align/EP-0055-US-0006-TK-0004-show-alignto/EP-0055-US-0006-TK-0004-show-alignto.md).

Как капитан, я использую Match Velocity для одновременного выравнивания скорости и направления с целью. Для частичной коррекции оставляю Speed Synchronization и Direction Synchronization. Вижу остаточную относительную скорость. Диспетчер показывает каждый шаг отдельно.

Проверить полное и два частичных согласования на встречных курсах. Остаточная скорость измеряется относительно цели.

## Decisions

Историческое утверждение US-0007 от 2026-12-14T15:40:45Z — «утверждаю».

[Поручение D-4](../../Documentation.md#сокращение-команд) — сократить и оптимизировать команды.

2026-12-16T07:35:30Z · «Создай все без моего утверждения и дай мне результат как саммари сторис с пояснением того что в них». Поручение относится к подготовке полного плана. Индивидуального согласования содержания не было.

2026-12-17T08:47:24Z · D-5. «Давай переделаем эпик 55 по твоим рекомендациям. Обнови все сторисы и тикеты и проверь, что нужно изменить в эпике 56 с учетом новых команд.»

## Assumptions

Граница текущей истории. Одна «Синхронизация» с выбором составляющих. Для двух частичных вариантов сохранить используемые уроком входы и штатную проверку результата.

A-1. Сохранять детерминированность при одинаковых входах. Пределы брать из входного состояния, не из констант конкретного корабля. Схема данных приведена в [US-0001/TK-0001](../../EP-0055-US-0001-orders/EP-0055-US-0001-TK-0001-flight-dto/EP-0055-US-0001-TK-0001-flight-dto.md).

## Code context

Пути от корня DSS. Исходные ориентиры сверены по рабочему дереву при HEAD `cb376a7fd`. Новые файлы зависимостей должны появиться к началу тикета.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Motion/VelocityPlan.cs` | Новый файл в этом тикете | Разложить скорости в одних осях |
| `tests/DeepSpaceSaga.Motion.Tests/Ep0055Us0007Tk0001Tests.cs` | Новый файл в этом тикете | Именованные тесты результата |

## Public API after the change

Новый метод `public static FlightStep VelocityPlan.Step(FlightFrame frame)`. Вход и результат определены в US-0001/TK-0001. Без чтения часов и глобального состояния.

## Implementation steps

1. `VelocityPlan.cs` — Разложить скорости в одних осях. Использовать SpeedPlan и ограничение угла BearingPlan, вычислять остаточную относительную скорость после одного общего интервала. Для известной орбиты взять OrbitalMotionMath.At на конце интервала. Не объявлять совпадение при недостижимой скорости.
2. `Ep0055Us0007Tk0001Tests.cs` — Добавить проверки `OppositeVelocities`, `MovingTangent`, `StaticTarget`, `TooFast`.
3. В пределах перечисленных файлов выполнить проверку D-5. Проверить полное и два частичных согласования на встречных курсах. Остаточная скорость измеряется относительно цели. В Ep0055Us0007Tk0001Tests.cs добавить отдельный [Fact] TutorialModesMotion.

## Out of scope

Не ускорять старые циклы и не инициировать стыковку. Не изменять файлы других слоёв и нормативные документы.

## Invariants

Время шага измеряется по движению. Одна единица карты равна 100 м, скорость задана в км/с, угол растёт по часовой стрелке от направления вверх. Источник — `DB/Documentation/01-Requirements/EngineRequirements.md:36–48`.

Разовое выравнивание не удерживает строй. Новая команда учитывает ограничения двигателя. Изменения старых мгновенных синхронизаций требуют отдельного решения.

## Tests

Целевые критерии истории для проверки своей части результата

- **AC-1.** При одинаковой скорости и противоположных курсах синхронизация только скорости не убирает расхождение, синхронизация только направления не меняет величины скорости. Общая команда согласует обе составляющие.
- **AC-2.** При разгоне, торможении и повороте Match Velocity учитывает ограничения двигателя и уточняет скорость и курс цели. Игрок видит остаточную относительную скорость. В момент завершения обе составляющие движения соответствуют штатному допуску синхронизации для стыковки. У орбитальной станции проверяется движение в этот же момент, у неподвижной — полная остановка и требуемый Dock курс. Команда завершается без автоматической стыковки.
- **AC-3.** Если цель быстрее доступного максимума, полное совпадение не заявляется. Старая синхронизация скорости сохраняет ограничение максимума. Исчезновение цели не создаёт автоматической стыковки.

Добавить отдельные методы [Fact] без параметров в `DeepSpaceSaga.Motion.Tests.Ep0055Us0007Tk0001Tests`. Сравнить один длинный интервал и его разбиение при одинаковом времени. Нулевой шаг не продвигает позу. Ограничить ошибку по критериям истории. Ориентир для тестовой среды — `tests/DeepSpaceSaga.Motion.Tests/NavigationWaypointMathTests.cs:3–12`.

- **AC-4.** `TutorialModesMotion` — Проверить полное и два частичных согласования на встречных курсах. Остаточная скорость измеряется относительно цели.

**Общий сценарий.** Обычное нажатие согласует обе составляющие. В меню можно выбрать одну. В первом уроке видны оба частичных действия сразу, общая команда не пропускает учебные шаги.

Будущая проверка из корня DSS. Предел дерева процесса 300000 мс.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0055-us0007-tk0001/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:ArtifactsPath = "$run/build"
$env:UseArtifactsOutput = "true"
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Motion.Tests/DeepSpaceSaga.Motion.Tests.csproj -c Release --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
dotnet format src/DeepSpaceSaga.Motion/DeepSpaceSaga.Motion.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Motion/VelocityPlan.cs --report "$run/format-0"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
dotnet format tests/DeepSpaceSaga.Motion.Tests/DeepSpaceSaga.Motion.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Motion.Tests/Ep0055Us0007Tk0001Tests.cs --report "$run/format-1"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
$dll = "$run/build/bin/DeepSpaceSaga.Motion.Tests/release/DeepSpaceSaga.Motion.Tests.dll"
$filter = 'FullyQualifiedName=DeepSpaceSaga.Motion.Tests.Ep0055Us0007Tk0001Tests.OppositeVelocities|FullyQualifiedName=DeepSpaceSaga.Motion.Tests.Ep0055Us0007Tk0001Tests.MovingTangent|FullyQualifiedName=DeepSpaceSaga.Motion.Tests.Ep0055Us0007Tk0001Tests.StaticTarget|FullyQualifiedName=DeepSpaceSaga.Motion.Tests.Ep0055Us0007Tk0001Tests.TooFast|FullyQualifiedName=DeepSpaceSaga.Motion.Tests.Ep0055Us0007Tk0001Tests.TutorialModesMotion'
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

Проверяются скорости и направления в один момент, касательная орбиты пересчитывается на границе каждого шага. При превышении максимума режим не выдаёт совпадение. Для неподвижной станции сохраняется требование курса.

Release DeepSpaceSaga.Motion.Tests, dotnet format whitespace --folder --include (изменённые C#), git diff --check — PASS. Тесты NOT RUN до общего прогона US-0007. Игра — оператор.

Проверка истории на 05aa1a9dc9dee49d57e6e994db21aa63bb45b9d9 — PASS для 5 именованных методов. См. [реестр](../../Tickets.md). Игровая проверка открыта.
