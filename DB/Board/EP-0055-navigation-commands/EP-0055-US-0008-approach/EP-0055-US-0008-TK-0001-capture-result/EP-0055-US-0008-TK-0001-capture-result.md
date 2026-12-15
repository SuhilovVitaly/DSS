---
epic: EP-0055-navigation-commands
story: EP-0055-US-0008-approach
ticket: EP-0055-US-0008-TK-0001-capture-result
title: "Различить выход на кормовую позицию и запасную точку"
stage: approved
layer: motion
test_project: DeepSpaceSaga.Motion.Tests
depends_on: [EP-0055-US-0004-TK-0004-pass-input, EP-0055-US-0006-TK-0004-show-alignto]
files_touched: 2
serves: [AC-1, AC-2]
created: 2026-12-14T16:13:12Z
approval: workflow
revision: 1
---

# Различить выход на кормовую позицию и запасную точку

## Why

[История US-0008](../EP-0055-US-0008-approach.md) · [Эпик EP-0055](../../Documentation.md) · Требуются [US-0004/TK-0004](../../EP-0055-US-0004-pass/EP-0055-US-0004-TK-0004-pass-input/EP-0055-US-0004-TK-0004-pass-input.md), [US-0006/TK-0004](../../EP-0055-US-0006-align/EP-0055-US-0006-TK-0004-show-alignto/EP-0055-US-0006-TK-0004-show-alignto.md).

Как пилот, я выбираю Approach для однократного выхода за цель на её курс с сохранением собственной скорости. Если догнать цель невозможно, я заранее вижу, к какой запасной точке лечу и чего достигну.

Проверять геометрию и расчёт движения на чистых входных данных. Выделенная часть критерия относится к слою `motion`.

## Decisions

Утверждение US-0008 от 2026-12-14T15:41:48Z — «утверждаю».

## Assumptions

A-1. Сохранять детерминированность при одинаковых входах. Пределы брать из входного состояния, не из констант конкретного корабля. Схема данных приведена в [US-0001/TK-0001](../../EP-0055-US-0001-orders/EP-0055-US-0001-TK-0001-flight-dto/EP-0055-US-0001-TK-0001-flight-dto.md).

## Code context

Пути от корня DSS. Исходные ориентиры сверены по рабочему дереву при HEAD `cb376a7fd`. Новые файлы зависимостей должны появиться к началу тикета.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Motion/ApproachLineCaptureMath.cs` | `src/DeepSpaceSaga.Motion/ApproachLineCaptureMath.cs:16` · Построение выхода за цель | Сохранить пригодные пути Plan |
| `tests/DeepSpaceSaga.Motion.Tests/Ep0055Us0008Tk0001Tests.cs` | Новый файл в этом тикете | Именованные тесты результата |

## Public API after the change

Добавить public static (ApproachRoute? Route, bool IsFallback) ApproachLineCaptureMath.PlanWithOutcome(ObjectMotionSnapshot ship, ObjectMotionSnapshot target, double trailDistanceKm). Сохранить прежний Plan.

## Implementation steps

1. `ApproachLineCaptureMath.cs` — Сохранить пригодные пути Plan. Сравнить длину и конечную позу с эталонами `tests/DeepSpaceSaga.Motion.Tests/ApproachLineCaptureTests.cs:45–90,201–281`. Для стоящей, встречной, попутной и почти равной цели различать достижимый выход в 1 км сзади и зафиксированную запасную точку. Не менять скорость корабля.
2. `Ep0055Us0008Tk0001Tests.cs` — Добавить проверки `ReachTrailingKilometre`, `NearEqualAndHeadOn`, `FasterRecedingFallback`.

## Out of scope

Не превращать однократный заход в погоню или Follow. Не изменять файлы других слоёв и нормативные документы.

## Invariants

Время шага измеряется по движению. Одна единица карты равна 100 м, скорость задана в км/с, угол растёт по часовой стрелке от направления вверх. Источник — `DB/Documentation/01-Requirements/EngineRequirements.md:36–48`.

Сохранить существующие проверенные маршруты и ограниченный радиус поворота. Автоматический разгон и постоянное следование в Approach не добавляются.

Проверить оптимальность маршрута на эталонных траекториях, совпадение прогноза с фактическим движением и продолжение манёвра после загрузки.

## Tests

Целевые критерии истории для проверки своей части результата

- **AC-1.** Проверить неподвижную цель, более медленную попутную, более быструю встречную и почти равные скорости. При доступной встрече выход в штатную позицию в 1 км позади цели с её направлением сохраняет собственную скорость.
- **AC-2.** Если цель удаляется быстрее и догнать её невозможно, до начала манёвра показать предупреждение и предложить запасной путь к зафиксированной точке. При неизменном движении цели достижение запасной точки завершает манёвр без повторной погони. Выход на линию позади цели не обозначается как удержание дистанции или успешный перехват.

Добавить отдельные методы [Fact] без параметров в `DeepSpaceSaga.Motion.Tests.Ep0055Us0008Tk0001Tests`. Сравнить один длинный интервал и его разбиение при одинаковом времени. Нулевой шаг не продвигает позу. Ограничить ошибку по критериям истории. Ориентир для тестовой среды — `tests/DeepSpaceSaga.Motion.Tests/NavigationWaypointMathTests.cs:3–12`.

Будущая проверка в отдельной сессии PowerShell 7 из корня DSS. При планировании не запускалась.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0055-us0008-tk0001/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:ArtifactsPath = "$run/build"
$env:UseArtifactsOutput = "true"
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Motion.Tests/DeepSpaceSaga.Motion.Tests.csproj -c Release --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
dotnet format src/DeepSpaceSaga.Motion/DeepSpaceSaga.Motion.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Motion/ApproachLineCaptureMath.cs --report "$run/format-0"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
dotnet format tests/DeepSpaceSaga.Motion.Tests/DeepSpaceSaga.Motion.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Motion.Tests/Ep0055Us0008Tk0001Tests.cs --report "$run/format-1"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
$dll = "$run/build/bin/DeepSpaceSaga.Motion.Tests/release/DeepSpaceSaga.Motion.Tests.dll"
$filter = 'FullyQualifiedName=DeepSpaceSaga.Motion.Tests.Ep0055Us0008Tk0001Tests.ReachTrailingKilometre|FullyQualifiedName=DeepSpaceSaga.Motion.Tests.Ep0055Us0008Tk0001Tests.NearEqualAndHeadOn|FullyQualifiedName=DeepSpaceSaga.Motion.Tests.Ep0055Us0008Tk0001Tests.FasterRecedingFallback'
$proc = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test',$dll,'--filter',$filter,'--results-directory',$run,'--logger','trx;LogFileName=focused.trx')
if (-not $proc.WaitForExit(300000)) { $proc.Kill($true); $proc.WaitForExit(); throw 'Timeout 300000 ms' }
if ($proc.ExitCode -ne 0) { throw 'Tests failed' }
$trx = [xml](Get-Content -Raw -LiteralPath "$run/focused.trx")
if ([int]$trx.TestRun.ResultSummary.Counters.passed -ne 3) { throw 'Missing or skipped test' }
```

## Definition of Done

- Изменения ограничены файлами из Code context. Выполнены все шаги, сохранены границы API и инварианты.
- Для AC-1, AC-2 в пределах motion зафиксированы ожидаемый и фактический результаты. Все именованные тесты обнаружены и прошли без пропусков.
- Сборка и проверка форматирования проходят. Исходные сбои воспроизведены и описаны отдельно, если они есть.
- Нет скрытых правок или открытых блокирующих решений. Приложены diff и путь к TRX. Проверка в игре оформляется отдельно владельцем.

## Self-containment check

Цель, исходные точки кода, разрешённые файлы, границы изменений и команды проверки перечислены выше. Входы предыдущих тикетов перечислены в зависимостях. При несовпадении базы сверить указанные символы и зафиксировать расхождение в Board.
