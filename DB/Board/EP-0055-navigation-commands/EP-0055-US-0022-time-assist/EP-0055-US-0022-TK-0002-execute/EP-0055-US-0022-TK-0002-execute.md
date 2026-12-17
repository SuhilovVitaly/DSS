---
epic: EP-0055-navigation-commands
story: EP-0055-US-0022-time-assist
title: "Применить темп и паузу на границе события"
stage: implemented
created: 2026-12-17T08:47:24Z
revision: 1
approval: workflow
ticket: EP-0055-US-0022-TK-0002-execute
layer: engine
test_project: DeepSpaceSaga.Engine.Tests
files_touched: 8
depends_on: [EP-0055-US-0022-TK-0001-plan]
serves: [AC-1, AC-2, AC-3]
---

# Применить темп и паузу на границе события

## Why

[US-0022](../EP-0055-US-0022-time-assist.md) · [EP-0055](../../Documentation.md) · Входные тикеты — [EP-0055/US-0022/TK-0001](../EP-0055-US-0022-TK-0001-plan/EP-0055-US-0022-TK-0001-plan.md).

Как капитан, я отдельно включаю снижение темпа перед прибытием и паузу при входе в зону. Если на ускорении пропадает цель или манёвр становится невозможен, я вижу причину и получаю время принять решение.

Применить темп и паузу на границе события.

## Decisions

2026-12-17T08:47:24Z · D-5. «Давай переделаем эпик 55 по твоим рекомендациям. Обнови все сторисы и тикеты и проверь, что нужно изменить в эпике 56 с учетом новых команд.»

## Assumptions

Обе настройки по умолчанию выключены, 5 с — пробный порог. Приоритет у штатных событий мира. Обязательная защита при потере автоматического управления не отключается. Возврат высокого темпа только вручную.

Проект общих данных — [FlightRequest, FlightState и FlightFrame](../../EP-0055-US-0001-orders/EP-0055-US-0001-TK-0001-flight-dto/EP-0055-US-0001-TK-0001-flight-dto.md). Длина в км, скорость ввода в м/с, состояние движения в км/с, интервалы в мс.

## Code context

Пути от DSS при b871688b5. Зависимости обозначают планируемые изменения.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.EconomyTime.cs` | Расширение при исполнении | Передать темп фактического шага, остановить экономику на той же границе и сохранить флаги для разового пролёта. |
| `src/DeepSpaceSaga.Engine/SimulationEngine.AuroraMotion.cs` | Расширение при исполнении | Передать темп фактического шага, остановить экономику на той же границе и сохранить флаги для разового пролёта. |
| `src/DeepSpaceSaga.Engine/SimulationEngine.Waypoints.cs` | Расширение при исполнении | Передать темп фактического шага, остановить экономику на той же границе и сохранить флаги для разового пролёта. |
| `src/DeepSpaceSaga.Engine/SimulationEngine.ArrivalEvents.cs` | Новый файл в этом тикете | Сопоставить результат ArrivalEventPlan с обязательными остановками. Для включённой помощи перейти на ×1 перед финишем, на паузу в зоне. Сохранить отметки по приказу и фазе. При отказе активного режима объяснить паузу. |
| `src/DeepSpaceSaga.Engine/SimulationEngine.FlightOrders.cs` | План — [EP-0055-US-0001-TK-0003-orders](../../EP-0055-US-0001-orders/EP-0055-US-0001-TK-0003-orders/EP-0055-US-0001-TK-0003-orders.md) | Проверить владельца, модуль, ресурсы и параметры до замены. Применить темп и паузу на границе события. Обрабатывать отказ и повтор доставки по ID. |
| `src/DeepSpaceSaga.Engine/SimulationEngine.FlightSave.cs` | План — [EP-0055-US-0001-TK-0004-persist](../../EP-0055-US-0001-orders/EP-0055-US-0001-TK-0004-persist/EP-0055-US-0001-TK-0004-persist.md) | Сохранить параметры, текущую фазу и признаки однократных действий. Сверить продолжение с непрерывным проходом. |
| `src/DeepSpaceSaga.Engine/SimulationEngine.cs` | src/DeepSpaceSaga.Engine/SimulationEngine.cs:173 | Согласовать разбиение игрового шага и TrySetSpeed с блокировками мира. Не снимать Speed0 и не менять вектор корабля. |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0055Us0022Tk0002Tests.cs` | Новый файл в этом тикете | Добавить [Fact] без параметров для своего слоя — SlowdownOnce, PauseInsideStep, MandatoryEventFirst. |

## Public API after the change

No API change. Изменения остаются внутри слоя.

## Implementation steps

1. `SimulationEngine.ArrivalEvents.cs` — Сопоставить результат ArrivalEventPlan с обязательными остановками. Для включённой помощи перейти на ×1 перед финишем, на паузу в зоне. Сохранить отметки по приказу и фазе. При отказе активного режима объяснить паузу.
2. `SimulationEngine.FlightOrders.cs` — Проверить владельца, модуль, ресурсы и параметры до замены. Применить темп и паузу на границе события. Обрабатывать отказ и повтор доставки по ID.
3. `SimulationEngine.FlightSave.cs` — Сохранить параметры, текущую фазу и признаки однократных действий. Сверить продолжение с непрерывным проходом.
4. `SimulationEngine.cs` — Согласовать разбиение игрового шага и TrySetSpeed с блокировками мира. Не снимать Speed0 и не менять вектор корабля.
5. `Ep0055Us0022Tk0002Tests.cs` — Добавить [Fact] без параметров для своего слоя — SlowdownOnce, PauseInsideStep, MandatoryEventFirst.

Если одновременно наступают подсказка, вход в зону и обязательное событие, выполнить одно обязательное событие и отметить заявленные границы обработанными. При остатке длинного шага пересчитать неиспользованное реальное время с новым темпом. В паузе остаток не продвигает мир.

## Out of scope

Изменения экономики, правил боя, ролей экипажа и орбитальной модели исключены. Не менять другие слои и файлы вне таблицы.

## Invariants

Engine проверяет состояние мира и повторную доставку. Прогноз не меняет состояние и не раскрывает планы NPC. См. DB/Documentation/01-Requirements/EngineRequirements.md:18–34,51–66.

## Tests

Для DeepSpaceSaga.Engine.Tests.Ep0055Us0022Tk0002Tests использовать изолированные входы. Проверять только результат своего слоя. Для локализации проверить пары ключей и подстановок, для интерфейса — показанное состояние и число отправок, для вычислений — результат при одинаковом времени движения.

- **AC-1.** `SlowdownOnce` — Сравнить выключенную и включённую помощь при ×100. При достоверном прогнозе за 5 секунд движения до конечного события перейти на ×1 один раз. При более коротком пути сделать это сразу после старта движения. Не снимать ручную паузу.
- **AC-2.** `PauseInsideStep` — При включённой паузе остановить часы на первом входе в конечную зону, даже внутри длинного шага. Сохранить фактическую скорость и фазу. С возобновлением и загрузкой не повторять тот же сигнал. Не тормозить корабль командой Стоп.
- **AC-3.** `MandatoryEventFirst` — При потере необходимой цели или невыполнимости принятого автоматического приказа остановить часы с причиной. Предупредить при прогнозируемом дефиците топлива. Обязательные диалог, доклад и захват имеют приоритет, не дублировать паузу. Отклонение черновика не останавливает время.

Будущая проверка из корня DSS. Предел дерева процесса 300000 мс.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0055-us0022-tk0002/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:ArtifactsPath = "$run/build"
$env:UseArtifactsOutput = "true"
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj -c Release --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
dotnet format src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Engine/SimulationEngine.ArrivalEvents.cs src/DeepSpaceSaga.Engine/SimulationEngine.FlightOrders.cs src/DeepSpaceSaga.Engine/SimulationEngine.FlightSave.cs src/DeepSpaceSaga.Engine/SimulationEngine.cs --report "$run/format-0"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
dotnet format tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Engine.Tests/Ep0055Us0022Tk0002Tests.cs --report "$run/format-1"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
$dll = "$run/build/bin/DeepSpaceSaga.Engine.Tests/release/DeepSpaceSaga.Engine.Tests.dll"
$filter = 'FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0022Tk0002Tests.SlowdownOnce|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0022Tk0002Tests.PauseInsideStep|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0022Tk0002Tests.MandatoryEventFirst'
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

Границы темпа учитываются до продвижения экономики. На входе в зону сохраняется фактическое движение. Обязательные события имеют приоритет, при потере управления срабатывает защитная пауза.

Release DeepSpaceSaga.Engine.Tests, dotnet format whitespace --folder --include (изменённые C#), git diff --check — PASS. Тесты NOT RUN до общего прогона US-0022. Игра — оператор.

Проверка истории на 6986f883d93dbc142f9541eea7e1f480503ab37d — PASS для 3 именованных методов. См. [реестр](../../Tickets.md). Игровая проверка открыта.

Проверка истории на 2cc530065b4c774cb73d305f584265b7c16c2699 — PASS для 3 именованных методов. См. [реестр](../../Tickets.md). Игровая проверка открыта.
