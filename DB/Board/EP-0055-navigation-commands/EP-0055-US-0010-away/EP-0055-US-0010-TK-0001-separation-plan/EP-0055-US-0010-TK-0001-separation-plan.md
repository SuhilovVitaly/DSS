---
epic: EP-0055-navigation-commands
story: EP-0055-US-0010-away
ticket: EP-0055-US-0010-TK-0001-separation-plan
title: "Найти первое достижение минимальной дальности"
stage: approved
layer: motion
test_project: DeepSpaceSaga.Motion.Tests
depends_on: [EP-0055-US-0003-TK-0004-show-setspeed, EP-0055-US-0006-TK-0004-show-alignto]
files_touched: 2
serves: [AC-1, AC-2, AC-3]
created: 2026-12-14T16:13:12Z
approval: workflow
revision: 1
---

# Найти первое достижение минимальной дальности

## Why

[История US-0010](../EP-0055-US-0010-away.md) · [Эпик EP-0055](../../Documentation.md) · Требуются [US-0003/TK-0004](../../EP-0055-US-0003-speed/EP-0055-US-0003-TK-0004-show-setspeed/EP-0055-US-0003-TK-0004-show-setspeed.md), [US-0006/TK-0004](../../EP-0055-US-0006-align/EP-0055-US-0006-TK-0004-show-alignto/EP-0055-US-0006-TK-0004-show-alignto.md).

Как пилот, я задаю Move Away и минимальную дальность, на которую хочу отойти. Корабль поворачивает от цели и при необходимости разгоняется. Я вижу, увеличивается ли фактическая дистанция.

Проверять геометрию и расчёт движения на чистых входных данных. Выделенная часть критерия относится к слою `motion`.

## Decisions

Утверждение US-0010 от 2026-12-14T15:44:09Z — «утверждаю».

## Assumptions

A-1. Сохранять детерминированность при одинаковых входах. Пределы брать из входного состояния, не из констант конкретного корабля. Схема данных приведена в [US-0001/TK-0001](../../EP-0055-US-0001-orders/EP-0055-US-0001-TK-0001-flight-dto/EP-0055-US-0001-TK-0001-flight-dto.md).

## Code context

Пути от корня DSS. Исходные ориентиры сверены по рабочему дереву при HEAD `cb376a7fd`. Новые файлы зависимостей должны появиться к началу тикета.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Motion/SeparationPlan.cs` | Новый файл в этом тикете | До расчёта курса проверить фактическую дальность |
| `tests/DeepSpaceSaga.Motion.Tests/Ep0055Us0010Tk0001Tests.cs` | Новый файл в этом тикете | Именованные тесты результата |

## Public API after the change

Новый метод `public static FlightStep SeparationPlan.Step(FlightFrame frame)`. Вход и результат определены в US-0001/TK-0001. Без чтения часов и глобального состояния.

## Implementation steps

1. `SeparationPlan.cs` — До расчёта курса проверить фактическую дальность. При равенстве порогу и выше завершить без тяги. На совпадающих координатах вернуть неопределённость. Поворачивать от текущего центра и разгоняться с ограничениями. Локализовать первый выход на порог в относительном движении, не тормозить.
2. `Ep0055Us0010Tk0001Tests.cs` — Добавить проверки `FromTwoToFive`, `AlreadyOutside`, `CoincidentCenters`, `ClosingTarget`.

## Out of scope

Не продолжать удержание по достижении порога. Не изменять файлы других слоёв и нормативные документы.

## Invariants

Время шага измеряется по движению. Одна единица карты равна 100 м, скорость задана в км/с, угол растёт по часовой стрелке от направления вверх. Источник — `DB/Documentation/01-Requirements/EngineRequirements.md:36–48`.

Это однократный отход. Для удержания заданной дальности используется Keep Distance.

## Tests

Целевые критерии истории для проверки своей части результата

- **AC-1.** Начав в 2 км от неподвижной цели, задать 5 км. При первом достижении 5 км приказ снимается, корабль сохраняет достигнутую скорость.
- **AC-2.** Если корабль уже дальше указанного порога, приказ завершается без поворота и разгона. При совпадении координат нет выдуманного направления.
- **AC-3.** При движении цели в нашу сторону пересчитывать направление отхода. Если после разворота и выхода на максимальную скорость дистанция не увеличивается в течение 10 физических секунд, прекратить отход и предупредить игрока. При потере цели отменить команду.

Добавить отдельные методы [Fact] без параметров в `DeepSpaceSaga.Motion.Tests.Ep0055Us0010Tk0001Tests`. Сравнить один длинный интервал и его разбиение при одинаковом времени. Нулевой шаг не продвигает позу. Ограничить ошибку по критериям истории. Ориентир для тестовой среды — `tests/DeepSpaceSaga.Motion.Tests/NavigationWaypointMathTests.cs:3–12`.

Будущая проверка в отдельной сессии PowerShell 7 из корня DSS. При планировании не запускалась.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0055-us0010-tk0001/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:ArtifactsPath = "$run/build"
$env:UseArtifactsOutput = "true"
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Motion.Tests/DeepSpaceSaga.Motion.Tests.csproj -c Release --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
dotnet format src/DeepSpaceSaga.Motion/DeepSpaceSaga.Motion.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Motion/SeparationPlan.cs --report "$run/format-0"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
dotnet format tests/DeepSpaceSaga.Motion.Tests/DeepSpaceSaga.Motion.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Motion.Tests/Ep0055Us0010Tk0001Tests.cs --report "$run/format-1"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
$dll = "$run/build/bin/DeepSpaceSaga.Motion.Tests/release/DeepSpaceSaga.Motion.Tests.dll"
$filter = 'FullyQualifiedName=DeepSpaceSaga.Motion.Tests.Ep0055Us0010Tk0001Tests.FromTwoToFive|FullyQualifiedName=DeepSpaceSaga.Motion.Tests.Ep0055Us0010Tk0001Tests.AlreadyOutside|FullyQualifiedName=DeepSpaceSaga.Motion.Tests.Ep0055Us0010Tk0001Tests.CoincidentCenters|FullyQualifiedName=DeepSpaceSaga.Motion.Tests.Ep0055Us0010Tk0001Tests.ClosingTarget'
$proc = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test',$dll,'--filter',$filter,'--results-directory',$run,'--logger','trx;LogFileName=focused.trx')
if (-not $proc.WaitForExit(300000)) { $proc.Kill($true); $proc.WaitForExit(); throw 'Timeout 300000 ms' }
if ($proc.ExitCode -ne 0) { throw 'Tests failed' }
$trx = [xml](Get-Content -Raw -LiteralPath "$run/focused.trx")
if ([int]$trx.TestRun.ResultSummary.Counters.passed -ne 4) { throw 'Missing or skipped test' }
```

## Definition of Done

- Изменения ограничены файлами из Code context. Выполнены все шаги, сохранены границы API и инварианты.
- Для AC-1, AC-2, AC-3 в пределах motion зафиксированы ожидаемый и фактический результаты. Все именованные тесты обнаружены и прошли без пропусков.
- Сборка и проверка форматирования проходят. Исходные сбои воспроизведены и описаны отдельно, если они есть.
- Нет скрытых правок или открытых блокирующих решений. Приложены diff и путь к TRX. Проверка в игре оформляется отдельно владельцем.

## Self-containment check

Цель, исходные точки кода, разрешённые файлы, границы изменений и команды проверки перечислены выше. Входы предыдущих тикетов перечислены в зависимостях. При несовпадении базы сверить указанные символы и зафиксировать расхождение в Board.
