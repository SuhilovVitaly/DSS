---
epic: EP-0055-navigation-commands
story: EP-0055-US-0010-away
ticket: EP-0055-US-0010-TK-0002-execute-moveaway
title: "Отсчитывать десять секунд без роста дистанции"
stage: approved
layer: engine
test_project: DeepSpaceSaga.Engine.Tests
depends_on: [EP-0055-US-0010-TK-0001-separation-plan]
files_touched: 4
serves: [AC-1, AC-2, AC-3]
created: 2026-12-14T16:13:12Z
approval: workflow
revision: 1
---

# Отсчитывать десять секунд без роста дистанции

## Why

[История US-0010](../EP-0055-US-0010-away.md) · [Эпик EP-0055](../../Documentation.md) · Требуются [US-0010/TK-0001](../../EP-0055-US-0010-away/EP-0055-US-0010-TK-0001-separation-plan/EP-0055-US-0010-TK-0001-separation-plan.md).

Как пилот, я задаю Move Away и минимальную дальность, на которую хочу отойти. Корабль поворачивает от цели и при необходимости разгоняется. Я вижу, увеличивается ли фактическая дистанция.

Проверять переходы мира и авторитетный результат команды. Выделенная часть критерия относится к слою `engine`.

## Decisions

Утверждение US-0010 от 2026-12-14T15:44:09Z — «утверждаю».

## Assumptions

A-1. Применять подтверждённую позу на времени движения и передавать причину через состояние приказа или штатную квитанцию. Схема данных приведена в [US-0001/TK-0001](../../EP-0055-US-0001-orders/EP-0055-US-0001-TK-0001-flight-dto/EP-0055-US-0001-TK-0001-flight-dto.md).

## Code context

Пути от корня DSS. Исходные ориентиры сверены по рабочему дереву при HEAD `cb376a7fd`. Новые файлы зависимостей должны появиться к началу тикета.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.FlightOrders.cs` | Запланирован в `EP-0055-US-0001-TK-0003-orders` | Подключить MoveAway к проверке, прерыванию и продвижению приказа |
| `src/DeepSpaceSaga.Engine/SimulationEngine.MoveAway.cs` | Новый файл в этом тикете | Исполнять SeparationPlan |
| `src/DeepSpaceSaga.Engine/SimulationEngine.FlightSave.cs` | Запланирован в `EP-0055-US-0001-TK-0004-persist` | Сохранить порог, предыдущую дальность и время без роста |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0055Us0010Tk0002Tests.cs` | Новый файл в этом тикете | Именованные тесты результата |

## Public API after the change

No API change. Изменения ограничены внутренней реализацией и тестами.

## Implementation steps

1. `SimulationEngine.FlightOrders.cs` — Подключить MoveAway к проверке, прерыванию и продвижению приказа. Сверять ID владельца и актуальность цели до каждого шага.
2. `SimulationEngine.MoveAway.cs` — Исполнять SeparationPlan. Начинать отсчёт только после завершения разворота на максимальной скорости. Сбросить время без роста при увеличении дальности. На 10 с движения прекратить манёвр с причиной. Отдельно обработать потерю цели.
3. `SimulationEngine.FlightSave.cs` — Сохранить порог, предыдущую дальность и время без роста. Сравнить паузу и загрузку на девятой секунде.
4. `Ep0055Us0010Tk0002Tests.cs` — Добавить проверки `ExitAtThreshold`, `NoActionOutside`, `TimeoutAfterTurnOnly`.

## Out of scope

Не продолжать удержание по достижении порога. Не изменять файлы других слоёв и нормативные документы.

## Invariants

Движок проверяет владельца, цель, модуль и ресурсы. Повторная доставка не повторяет эффект. Источник — `DB/Documentation/01-Requirements/EngineRequirements.md:50–66`.

Это однократный отход. Для удержания заданной дальности используется Keep Distance.

## Tests

Целевые критерии истории для проверки своей части результата

- **AC-1.** Начав в 2 км от неподвижной цели, задать 5 км. При первом достижении 5 км приказ снимается, корабль сохраняет достигнутую скорость.
- **AC-2.** Если корабль уже дальше указанного порога, приказ завершается без поворота и разгона. При совпадении координат нет выдуманного направления.
- **AC-3.** При движении цели в нашу сторону пересчитывать направление отхода. Если после разворота и выхода на максимальную скорость дистанция не увеличивается в течение 10 физических секунд, прекратить отход и предупредить игрока. При потере цели отменить команду.

Добавить отдельные методы [Fact] без параметров в `DeepSpaceSaga.Engine.Tests.Ep0055Us0010Tk0002Tests`. Сравнить паузу, ×1 и ×100 в один момент движения. Сверить непрерывный проход с сохранением и продолжением. Проверить отсутствие двойного расхода, повторной доставки эффекта и движения после отмены. Ориентир для тестовой среды — `tests/DeepSpaceSaga.Engine.Tests/EngineCommandTests.cs:197–244`.

Будущая проверка в отдельной сессии PowerShell 7 из корня DSS. При планировании не запускалась.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0055-us0010-tk0002/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:ArtifactsPath = "$run/build"
$env:UseArtifactsOutput = "true"
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj -c Release --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
dotnet format src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Engine/SimulationEngine.FlightOrders.cs src/DeepSpaceSaga.Engine/SimulationEngine.MoveAway.cs src/DeepSpaceSaga.Engine/SimulationEngine.FlightSave.cs --report "$run/format-0"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
dotnet format tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Engine.Tests/Ep0055Us0010Tk0002Tests.cs --report "$run/format-1"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
$dll = "$run/build/bin/DeepSpaceSaga.Engine.Tests/release/DeepSpaceSaga.Engine.Tests.dll"
$filter = 'FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0010Tk0002Tests.ExitAtThreshold|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0010Tk0002Tests.NoActionOutside|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0010Tk0002Tests.TimeoutAfterTurnOnly'
$proc = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test',$dll,'--filter',$filter,'--results-directory',$run,'--logger','trx;LogFileName=focused.trx')
if (-not $proc.WaitForExit(300000)) { $proc.Kill($true); $proc.WaitForExit(); throw 'Timeout 300000 ms' }
if ($proc.ExitCode -ne 0) { throw 'Tests failed' }
$trx = [xml](Get-Content -Raw -LiteralPath "$run/focused.trx")
if ([int]$trx.TestRun.ResultSummary.Counters.passed -ne 3) { throw 'Missing or skipped test' }
```

## Definition of Done

- Изменения ограничены файлами из Code context. Выполнены все шаги, сохранены границы API и инварианты.
- Для AC-1, AC-2, AC-3 в пределах engine зафиксированы ожидаемый и фактический результаты. Все именованные тесты обнаружены и прошли без пропусков.
- Сборка и проверка форматирования проходят. Исходные сбои воспроизведены и описаны отдельно, если они есть.
- Нет скрытых правок или открытых блокирующих решений. Приложены diff и путь к TRX. Проверка в игре оформляется отдельно владельцем.

## Self-containment check

Цель, исходные точки кода, разрешённые файлы, границы изменений и команды проверки перечислены выше. Входы предыдущих тикетов перечислены в зависимостях. При несовпадении базы сверить указанные символы и зафиксировать расхождение в Board.
