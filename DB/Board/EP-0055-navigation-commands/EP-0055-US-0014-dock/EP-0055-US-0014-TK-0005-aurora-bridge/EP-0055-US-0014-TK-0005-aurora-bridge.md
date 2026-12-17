---
epic: EP-0055-navigation-commands
story: EP-0055-US-0014-dock
title: "Перевести действующий автодок «Авроры» на общий подход"
stage: implemented
created: 2026-12-17T08:47:24Z
revision: 1
approval: workflow
ticket: EP-0055-US-0014-TK-0005-aurora-bridge
layer: engine
test_project: DeepSpaceSaga.Engine.Tests
files_touched: 5
depends_on: [EP-0055-US-0014-TK-0004-show-autodock]
serves: [AC-1, AC-2, AC-3, AC-4]
---

# Перевести действующий автодок «Авроры» на общий подход

## Why

[US-0014](../EP-0055-US-0014-dock.md) · [EP-0055](../../Documentation.md) · Входные тикеты — [EP-0055/US-0014/TK-0004](../EP-0055-US-0014-TK-0004-show-autodock/EP-0055-US-0014-TK-0004-show-autodock.md).

Как капитан, я выбираю Auto Dock у известной станции. Корабль проверяет доступность станции, рассчитывает траекторию, самостоятельно разгоняется с места, корректирует курс и заранее тормозит. После Match Velocity он отправляет один обычный запрос Dock. Я решаю, принимать ли условия порта. При готовности станции я могу сразу перейти к запросу.

Перевести действующий автодок «Авроры» на общий подход.

## Decisions

2026-12-17T08:47:24Z · D-5. «Давай переделаем эпик 55 по твоим рекомендациям. Обнови все сторисы и тикеты и проверь, что нужно изменить в эпике 56 с учетом новых команд.»

## Assumptions

Автоматизация останавливается на обязательном диалоге. В обучении Aurora первую стыковку игрок выполняет вручную. Auto Dock открывается после её успешного завершения. Вход в зону станции или отказ оператора команду не открывает.

Проект общих данных — [FlightRequest, FlightState и FlightFrame](../../EP-0055-US-0001-orders/EP-0055-US-0001-TK-0001-flight-dto/EP-0055-US-0001-TK-0001-flight-dto.md). Длина в км, скорость ввода в м/с, состояние движения в км/с, интервалы в мс.

## Code context

Пути от DSS при b871688b5. Зависимости обозначают планируемые изменения.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.cs` | Расширение при исполнении | Миграция старого автоподхода вызывается в точке загрузки после восстановления времени и объектов. |
| `src/DeepSpaceSaga.Engine/SimulationEngine.AuroraDock.cs` | src/DeepSpaceSaga.Engine/SimulationEngine.AuroraDock.cs:80 | Заменить внутренний выбор Approach в BeginAutoDock передачей в AutoDock. Восстановить старое ожидание оператора без повторной отправки и не держать вторую очередь. |
| `src/DeepSpaceSaga.Engine/SimulationEngine.AutoDock.cs` | План — [EP-0055-US-0014-TK-0002-execute-autodock](../EP-0055-US-0014-TK-0002-execute-autodock/EP-0055-US-0014-TK-0002-execute-autodock.md) | Свести сценарный и обычный старт к одному исполнителю. Проверить FirstDocked и повторную проверку готовности в зоне. |
| `src/DeepSpaceSaga.Engine/SimulationEngine.FlightSave.cs` | План — [EP-0055-US-0001-TK-0004-persist](../../EP-0055-US-0001-orders/EP-0055-US-0001-TK-0004-persist/EP-0055-US-0001-TK-0004-persist.md) | Дочитать прежнюю фазу автодока один раз и сохранить единственного владельца запроса. |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0055Us0014Tk0005Tests.cs` | Новый файл в этом тикете | Добавить [Fact] без параметров для своего слоя — BoundaryReady, LegacyAutoDockOnce, PermitAfterLoad, FirstManualThenAuto. |

## Public API after the change

No API change. Изменения остаются внутри слоя.

## Implementation steps

1. `SimulationEngine.AuroraDock.cs` — Заменить внутренний выбор Approach в BeginAutoDock передачей в AutoDock. Восстановить старое ожидание оператора без повторной отправки и не держать вторую очередь.
2. `SimulationEngine.AutoDock.cs` — Свести сценарный и обычный старт к одному исполнителю. Проверить FirstDocked и повторную проверку готовности в зоне.
3. `SimulationEngine.FlightSave.cs` — Дочитать прежнюю фазу автодока один раз и сохранить единственного владельца запроса.
4. `Ep0055Us0014Tk0005Tests.cs` — Добавить [Fact] без параметров для своего слоя — BoundaryReady, LegacyAutoDockOnce, PermitAfterLoad, FirstManualThenAuto.

## Out of scope

Не принимать условия порта за капитана и не менять тарифы. Не менять другие слои и файлы вне таблицы.

## Invariants

Engine проверяет состояние мира и повторную доставку. Прогноз не меняет состояние и не раскрывает планы NPC. См. DB/Documentation/01-Requirements/EngineRequirements.md:18–34,51–66.

## Tests

Для DeepSpaceSaga.Engine.Tests.Ep0055Us0014Tk0005Tests использовать изолированные входы. Проверять только результат своего слоя. Для локализации проверить пары ключей и подстановок, для интерфейса — показанное состояние и число отправок, для вычислений — результат при одинаковом времени движения.

- **AC-1.** `BoundaryReady` — Проверить неподвижную и орбитальную станции. Запрос возможен только после проверки фактической дальности и синхронизации в один момент. На границе 200 км штатная проверка доступна, за ней запрос преждевременен.
- **AC-2.** `LegacyAutoDockOnce` — Внутри зоны пропустить лишний заход. Если движение уже синхронизировано, сразу запросить стыковку. При запрете доступа, неверной станции рейса, базе ИИ, отказе оператора или отмене нет повторного запроса, оплаты и обхода ограничений. При отказе станции уведомить игрока. Нехватка топлива прерывает манёвр с предупреждением, ручное вмешательство отменяет автоматическое управление.
- **AC-3.** `PermitAfterLoad` — Обычные Dock и Undock остаются доступны по правилам сценария. После согласия выполняется одна стыковка. Отстыковка сохраняет движение станции и резервирует топливо только по правилам текущего рейса.
- **AC-4.** `FirstManualThenAuto` — Открыть станцию из карты и через финиш маршрута. Первый визит требует ручных действий. После разблокировки предложить автоподход, при готовности запрос, после согласия отстыковку. Оба пути используют один запрос, в том числе при загрузке.

Будущая проверка из корня DSS. Предел дерева процесса 300000 мс.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0055-us0014-tk0005/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:ArtifactsPath = "$run/build"
$env:UseArtifactsOutput = "true"
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj -c Release --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
dotnet format src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Engine/SimulationEngine.AuroraDock.cs src/DeepSpaceSaga.Engine/SimulationEngine.AutoDock.cs src/DeepSpaceSaga.Engine/SimulationEngine.FlightSave.cs --report "$run/format-0"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
dotnet format tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Engine.Tests/Ep0055Us0014Tk0005Tests.cs --report "$run/format-1"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
$dll = "$run/build/bin/DeepSpaceSaga.Engine.Tests/release/DeepSpaceSaga.Engine.Tests.dll"
$filter = 'FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0014Tk0005Tests.BoundaryReady|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0014Tk0005Tests.LegacyAutoDockOnce|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0014Tk0005Tests.PermitAfterLoad|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0014Tk0005Tests.FirstManualThenAuto'
$proc = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test',$dll,'--filter',$filter,'--results-directory',$run,'--logger','trx;LogFileName=focused.trx')
if (-not $proc.WaitForExit(300000)) { $proc.Kill($true); $proc.WaitForExit(); throw 'Timeout 300000 ms' }
if ($proc.ExitCode -ne 0) { throw 'Tests failed' }
$trx = [xml](Get-Content -Raw -LiteralPath "$run/focused.trx")
if ([int]$trx.TestRun.ResultSummary.Counters.passed -ne 4) { throw 'Missing or skipped test' }
```

## Definition of Done

Завершены все шаги в разрешённых файлах. Для AC-1, AC-2, AC-3, AC-4 сопоставлены ожидаемый и наблюдаемый результаты. Все именованные проверки обнаружены и пройдены. Приложить diff, путь к TRX, результат сборки и форматирования. Отдельно указать исходные сбои и открытые ограничения. Нативная приёмка отдельно.

## Self-containment check

Входы, единицы, границы файлов, проверки и зависимости указаны выше. При отличии базы зафиксировать расхождение в Board до расширения границ.

## Исполнение

Сценарный повторный заход использует единый режим. Старое сохранение с AutoDock переводится в один приказ с текущей позой. Первый Dock и решение в диалоге остаются ручными.

Release DeepSpaceSaga.Engine.Tests, dotnet format whitespace --folder --include (изменённые C#), git diff --check — PASS. Тесты NOT RUN до общего прогона US-0014. Игра — оператор.

Проверка истории на 33ca26a6635b2f3859eaac0a054f143cdddb4f8a — PASS для 4 именованных методов. См. [реестр](../../Tickets.md). Игровая проверка открыта.
