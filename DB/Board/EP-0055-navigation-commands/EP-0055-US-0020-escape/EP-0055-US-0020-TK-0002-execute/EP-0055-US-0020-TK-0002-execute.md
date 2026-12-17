---
epic: EP-0055-navigation-commands
story: EP-0055-US-0020-escape
title: "Выполнить ограниченную попытку отхода"
stage: implemented
created: 2026-12-17T08:47:24Z
revision: 1
approval: workflow
ticket: EP-0055-US-0020-TK-0002-execute
layer: engine
test_project: DeepSpaceSaga.Engine.Tests
files_touched: 5
depends_on: [EP-0055-US-0020-TK-0001-plan]
serves: [AC-1, AC-2, AC-3]
---

# Выполнить ограниченную попытку отхода

## Why

[US-0020](../EP-0055-US-0020-escape.md) · [EP-0055](../../Documentation.md) · Входные тикеты — [EP-0055/US-0020/TK-0001](../EP-0055-US-0020-TK-0001-plan/EP-0055-US-0020-TK-0001-plan.md).

Как капитан, я выбираю «Оторваться» в меню наблюдаемой угрозы. До старта вижу направление и предупреждение, если разрыв сократить противнику легче, чем мне увеличить. После манёвра я сам решаю, продолжить ли маршрут.

Выполнить ограниченную попытку отхода.

## Decisions

2026-12-17T08:47:24Z · D-5. «Давай переделаем эпик 55 по твоим рекомендациям. Обнови все сторисы и тикеты и проверь, что нужно изменить в эпике 56 с учетом новых команд.»

## Assumptions

Пробный горизонт 60 с движения на одну попытку. Сравнивать прямой уход и допустимые обходы в обе стороны по максимальной минимальной дистанции, затем конечной дальности и меньшему повороту. При полном равенстве выбрать левый. Пересчёт не продлевает интервал. Это помощь против одной выбранной угрозы, без иммунитета и без автоматического обхода остальных.

Проект общих данных — [FlightRequest, FlightState и FlightFrame](../../EP-0055-US-0001-orders/EP-0055-US-0001-TK-0001-flight-dto/EP-0055-US-0001-TK-0001-flight-dto.md). Длина в км, скорость ввода в м/с, состояние движения в км/с, интервалы в мс.

## Code context

Пути от DSS при b871688b5. Зависимости обозначают планируемые изменения.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.Escape.cs` | Новый файл в этом тикете | Проверить наблюдение при каждом решении. Взять EscapePlan, передать паузу прежнему маршруту. При завершении или потере контакта освободить обе оси. Не объявлять победу. |
| `src/DeepSpaceSaga.Engine/SimulationEngine.FlightOrders.cs` | План — [EP-0055-US-0001-TK-0003-orders](../../EP-0055-US-0001-orders/EP-0055-US-0001-TK-0003-orders/EP-0055-US-0001-TK-0003-orders.md) | Проверить владельца, модуль, ресурсы и параметры до замены. Выполнить ограниченную попытку отхода. Обрабатывать отказ и повтор доставки по ID. |
| `src/DeepSpaceSaga.Engine/SimulationEngine.FlightSave.cs` | План — [EP-0055-US-0001-TK-0004-persist](../../EP-0055-US-0001-orders/EP-0055-US-0001-TK-0004-persist/EP-0055-US-0001-TK-0004-persist.md) | Сохранить параметры, текущую фазу и признаки однократных действий. Сверить продолжение с непрерывным проходом. |
| `src/DeepSpaceSaga.Engine/SimulationEngine.MapEvasion.cs` | src/DeepSpaceSaga.Engine/SimulationEngine.MapEvasion.cs:69 | Сопоставить момент манёвра с первой авторитетной границей захвата и безопасной зоны. Не менять правила сенсоров и ИИ. |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0055Us0020Tk0002Tests.cs` | Новый файл в этом тикете | Добавить [Fact] без параметров для своего слоя — VisibleInputsOnly, RouteSuspended, CaptureWins. |

## Public API after the change

No API change. Изменения остаются внутри слоя.

## Implementation steps

1. `SimulationEngine.Escape.cs` — Проверить наблюдение при каждом решении. Взять EscapePlan, передать паузу прежнему маршруту. При завершении или потере контакта освободить обе оси. Не объявлять победу.
2. `SimulationEngine.FlightOrders.cs` — Проверить владельца, модуль, ресурсы и параметры до замены. Выполнить ограниченную попытку отхода. Обрабатывать отказ и повтор доставки по ID.
3. `SimulationEngine.FlightSave.cs` — Сохранить параметры, текущую фазу и признаки однократных действий. Сверить продолжение с непрерывным проходом.
4. `SimulationEngine.MapEvasion.cs` — Сопоставить момент манёвра с первой авторитетной границей захвата и безопасной зоны. Не менять правила сенсоров и ИИ.
5. `Ep0055Us0020Tk0002Tests.cs` — Добавить [Fact] без параметров для своего слоя — VisibleInputsOnly, RouteSuspended, CaptureWins.

Сохранять максимум один маршрут на паузе, без вложенного стека. Вход в START и утрату контакта не подменять уничтожением противника или принудительным завершением боя.

## Out of scope

Изменения экономики, правил боя, ролей экипажа и орбитальной модели исключены. Не менять другие слои и файлы вне таблицы.

## Invariants

Engine проверяет состояние мира и повторную доставку. Прогноз не меняет состояние и не раскрывает планы NPC. См. DB/Documentation/01-Requirements/EngineRequirements.md:18–34,51–66.

## Tests

Для DeepSpaceSaga.Engine.Tests.Ep0055Us0020Tk0002Tests использовать изолированные входы. Проверять только результат своего слоя. Для локализации проверить пары ключей и подстановок, для интерфейса — показанное состояние и число отправок, для вычислений — результат при одинаковом времени движения.

- **AC-1.** `VisibleInputsOnly` — Для более медленной цели выбрать достижимый курс, увеличивающий разрыв. При более быстрой показать риск без обещания спасения. Рассматривать только известное движение и свой предел. Не читать будущий план NPC.
- **AC-2.** `RouteSuspended` — При активном маршруте сохранить первую непосещённую точку и резерв. При отмене, ручном вводе, утрате наблюдения или истечении интервала прекратить коррекции, объяснить причину и оставить маршрут на паузе. Исчезновение отметки не доказывает прекращение погони.
- **AC-3.** `CaptureWins` — Вне START при рабочем сенсоре пересечение 20 км раньше завершения манёвра передаёт управление встрече. Проверить первую границу на ×100, касание безопасной зоны и загрузку без повторного события. Не возобновлять движение автоматически.

Будущая проверка из корня DSS. Предел дерева процесса 300000 мс.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0055-us0020-tk0002/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:ArtifactsPath = "$run/build"
$env:UseArtifactsOutput = "true"
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj -c Release --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
dotnet format src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Engine/SimulationEngine.Escape.cs src/DeepSpaceSaga.Engine/SimulationEngine.FlightOrders.cs src/DeepSpaceSaga.Engine/SimulationEngine.FlightSave.cs src/DeepSpaceSaga.Engine/SimulationEngine.MapEvasion.cs --report "$run/format-0"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
dotnet format tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Engine.Tests/Ep0055Us0020Tk0002Tests.cs --report "$run/format-1"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
$dll = "$run/build/bin/DeepSpaceSaga.Engine.Tests/release/DeepSpaceSaga.Engine.Tests.dll"
$filter = 'FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0020Tk0002Tests.VisibleInputsOnly|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0020Tk0002Tests.RouteSuspended|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0020Tk0002Tests.CaptureWins'
$proc = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test',$dll,'--filter',$filter,'--results-directory',$run,'--logger','trx;LogFileName=focused.trx')
if (-not $proc.WaitForExit(300000)) { $proc.Kill($true); $proc.WaitForExit(); throw 'Timeout 300000 ms' }
if ($proc.ExitCode -ne 0) { throw 'Tests failed' }
$trx = [xml](Get-Content -Raw -LiteralPath "$run/focused.trx")
if ([int]$trx.TestRun.ResultSummary.Counters.passed -ne 3) { throw 'Missing or skipped test' }
```

## Definition of Done

Завершены все шаги в разрешённых файлах. Для AC-1, AC-2, AC-3 сопоставлены ожидаемый и наблюдаемый результаты. Все именованные проверки обнаружены и пройдены. Приложить diff, путь к TRX, результат сборки и форматирования. Отдельно указать исходные сбои и открытые ограничения. Нативная приёмка отдельно.

## Self-containment check

Входы, единицы, границы файлов, проверки и зависимости указаны выше. При отличии базы зафиксировать расхождение в Board до расширения границ.

## Исполнение

При попытке отрыва текущий маршрут приостановлен в составе сохранения. Применяется штатный поиск первой встречи с границей START и пределом скорости двигателя.

Release DeepSpaceSaga.Engine.Tests, dotnet format whitespace --folder --include (изменённые C#), git diff --check — PASS. Тесты NOT RUN до общего прогона US-0020. Игра — оператор.

Проверка истории на 69ae068f867974d309bc6de892eb66d60349d0bc — PASS для 3 именованных методов. См. [реестр](../../Tickets.md). Игровая проверка открыта.
