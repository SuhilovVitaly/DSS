---
epic: EP-0055-navigation-commands
story: EP-0055-US-0019-rendezvous
title: "Завершить однократный подход без удержания"
stage: implemented
created: 2026-12-17T08:47:24Z
revision: 1
approval: workflow
ticket: EP-0055-US-0019-TK-0002-execute
layer: engine
test_project: DeepSpaceSaga.Engine.Tests
files_touched: 6
depends_on: [EP-0055-US-0019-TK-0001-plan]
serves: [AC-1, AC-2, AC-3]
---

# Завершить однократный подход без удержания

## Why

[US-0019](../EP-0055-US-0019-rendezvous.md) · [EP-0055](../../Documentation.md) · Входные тикеты — [EP-0055/US-0019/TK-0001](../EP-0055-US-0019-TK-0001-plan/EP-0055-US-0019-TK-0001-plan.md).

Как капитан, я могу выбрать «Перехват → Встреча» для транспорта или «Сблизиться» в маршруте. Я задаю расстояние вручную либо беру его из задания. По завершении мы движемся вместе без постоянного сопровождения. На этом этапе достаточно одной точки, цепочка проверяется в US-0015.

Завершить однократный подход без удержания.

## Decisions

2026-12-17T08:47:24Z · D-5. «Давай переделаем эпик 55 по твоим рекомендациям. Обнови все сторисы и тикеты и проверь, что нужно изменить в эпике 56 с учетом новых команд.»

## Assumptions

Для покоящейся координаты достаточно нулевой скорости. Для режима задания весь допуск остаётся внутри его зоны. Ручная дальность сама по себе доступ к взаимодействию не даёт. Вход на допустимой дальности не выдаёт награду.

Проект общих данных — [FlightRequest, FlightState и FlightFrame](../../EP-0055-US-0001-orders/EP-0055-US-0001-TK-0001-flight-dto/EP-0055-US-0001-TK-0001-flight-dto.md). Длина в км, скорость ввода в м/с, состояние движения в км/с, интервалы в мс.

## Code context

Пути от DSS при b871688b5. Зависимости обозначают планируемые изменения.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.Intercept.cs` | Расширение при исполнении | Исключить дальность для Fast до сохранения, разделить схемы двух режимов. |
| `src/DeepSpaceSaga.Engine/SimulationEngine.Rendezvous.cs` | Новый файл в этом тикете | Проверить ID наблюдаемой цели либо поручения и действующий радиус. Для Intercept с согласованием и финала Near использовать RendezvousPlan. После успеха отдать управление без запроса услуг. При смене контакта пересчитать остаток. |
| `src/DeepSpaceSaga.Engine/SimulationEngine.FlightOrders.cs` | План — [EP-0055-US-0001-TK-0003-orders](../../EP-0055-US-0001-orders/EP-0055-US-0001-TK-0003-orders/EP-0055-US-0001-TK-0003-orders.md) | Проверить владельца, модуль, ресурсы и параметры до замены. Завершить однократный подход без удержания. Обрабатывать отказ и повтор доставки по ID. |
| `src/DeepSpaceSaga.Engine/SimulationEngine.FlightSave.cs` | План — [EP-0055-US-0001-TK-0004-persist](../../EP-0055-US-0001-orders/EP-0055-US-0001-TK-0004-persist/EP-0055-US-0001-TK-0004-persist.md) | Сохранить параметры, текущую фазу и признаки однократных действий. Сверить продолжение с непрерывным проходом. |
| `src/DeepSpaceSaga.Engine/SimulationEngine.AuroraDelivery.cs` | src/DeepSpaceSaga.Engine/SimulationEngine.AuroraDelivery.cs:19 | Использовать ту же проверку цели и радиуса, что в InRange, без вызова передачи или изменения заказа. |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0055Us0019Tk0002Tests.cs` | Новый файл в этом тикете | Добавить [Fact] без параметров для своего слоя — ObjectiveRadius, VelocityRequired, LostContact. |

## Public API after the change

No API change. Изменения остаются внутри слоя.

## Implementation steps

1. `SimulationEngine.Rendezvous.cs` — Проверить ID наблюдаемой цели либо поручения и действующий радиус. Для Intercept с согласованием и финала Near использовать RendezvousPlan. После успеха отдать управление без запроса услуг. При смене контакта пересчитать остаток.
2. `SimulationEngine.FlightOrders.cs` — Проверить владельца, модуль, ресурсы и параметры до замены. Завершить однократный подход без удержания. Обрабатывать отказ и повтор доставки по ID.
3. `SimulationEngine.FlightSave.cs` — Сохранить параметры, текущую фазу и признаки однократных действий. Сверить продолжение с непрерывным проходом.
4. `SimulationEngine.AuroraDelivery.cs` — Использовать ту же проверку цели и радиуса, что в InRange, без вызова передачи или изменения заказа.
5. `Ep0055Us0019Tk0002Tests.cs` — Добавить [Fact] без параметров для своего слоя — ObjectiveRadius, VelocityRequired, LostContact.

Согласованное сближение из меню объекта использует Intercept/Match, из маршрута — Route/Near. Выбор Fast сохраняет правило US-0009. Для явной дистанции, заданной в км, измерять расстояние между центрами, для зоны не останавливаться за её границей.

## Out of scope

Изменения экономики, правил боя, ролей экипажа и орбитальной модели исключены. Не менять другие слои и файлы вне таблицы.

## Invariants

Engine проверяет состояние мира и повторную доставку. Прогноз не меняет состояние и не раскрывает планы NPC. См. DB/Documentation/01-Requirements/EngineRequirements.md:18–34,51–66.

## Tests

Для DeepSpaceSaga.Engine.Tests.Ep0055Us0019Tk0002Tests использовать изолированные входы. Проверять только результат своего слоя. Для локализации проверить пары ключей и подстановок, для интерфейса — показанное состояние и число отправок, для вычислений — результат при одинаковом времени движения.

- **AC-1.** `ObjectiveRadius` — У Пирса выбрать радиус задания 5 км, у маяка 10 км, отдельно ввести 8 км. Для зоны завершить внутри границы, для явного расстояния попасть в допуск max(100 м, 5%). Начало внутри зоны не требует захода в центр. Скан и передача остаются ручными.
- **AC-2.** `VelocityRequired` — На движущейся цели засчитать одновременное достижение дистанции и штатного допуска согласования движения. Для встречи без выбранной дальности использовать ≤100 м. Пересечение на большой относительной скорости не считается встречей. После успеха коррекций нет.
- **AC-3.** `LostContact` — При отказе до старта сохранить прежний приказ. При потере цели в пути снять управление с причиной. Превышение горизонта 600 с отличать от невозможности. Перестроить путь при наблюдаемой смене скорости. Не допустить автоматического Dock.

Будущая проверка из корня DSS. Предел дерева процесса 300000 мс.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0055-us0019-tk0002/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:ArtifactsPath = "$run/build"
$env:UseArtifactsOutput = "true"
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj -c Release --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
dotnet format src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Engine/SimulationEngine.Rendezvous.cs src/DeepSpaceSaga.Engine/SimulationEngine.FlightOrders.cs src/DeepSpaceSaga.Engine/SimulationEngine.FlightSave.cs src/DeepSpaceSaga.Engine/SimulationEngine.AuroraDelivery.cs --report "$run/format-0"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
dotnet format tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Engine.Tests/Ep0055Us0019Tk0002Tests.cs --report "$run/format-1"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
$dll = "$run/build/bin/DeepSpaceSaga.Engine.Tests/release/DeepSpaceSaga.Engine.Tests.dll"
$filter = 'FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0019Tk0002Tests.ObjectiveRadius|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0019Tk0002Tests.VelocityRequired|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0019Tk0002Tests.LostContact'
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

Режим Match и Near используют одну модель. Задание сверяется по ID, позиции и радиусу в движке. Контакт передачи рассчитывается по реальному пути без автоматической оплаты.

Release DeepSpaceSaga.Engine.Tests, dotnet format whitespace --folder --include (изменённые C#), git diff --check — PASS. Тесты NOT RUN до общего прогона US-0019. Игра — оператор.

Проверка истории на 16aba761017ae160785f8c1e5cbe4df60d24ab0f — PASS для 3 именованных методов. См. [реестр](../../Tickets.md). Игровая проверка открыта.
