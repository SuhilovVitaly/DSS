---
epic: EP-0055-navigation-commands
story: EP-0055-US-0023-cruise-limit
title: "Сохранить назначение при смене лимита"
stage: implemented
created: 2026-12-17T08:47:24Z
revision: 1
approval: workflow
ticket: EP-0055-US-0023-TK-0002-execute
layer: engine
test_project: DeepSpaceSaga.Engine.Tests
files_touched: 4
depends_on: [EP-0055-US-0023-TK-0001-plan]
serves: [AC-1, AC-2, AC-3]
---

# Сохранить назначение при смене лимита

## Why

[US-0023](../EP-0055-US-0023-cruise-limit.md) · [EP-0055](../../Documentation.md) · Входные тикеты — [EP-0055/US-0023/TK-0001](../EP-0055-US-0023-TK-0001-plan/EP-0055-US-0023-TK-0001-plan.md).

Как пилот, я задаю автопилоту максимум двигателя, абсолютный предел в м/с или долю доступного максимума. Я могу уменьшить потолок на ходу, сохранив назначение. Текущая скорость при этом меняется постепенно.

Сохранить назначение при смене лимита.

## Decisions

2026-12-17T08:47:24Z · D-5. «Давай переделаем эпик 55 по твоим рекомендациям. Обнови все сторисы и тикеты и проверь, что нужно изменить в эпике 56 с учетом новых команд.»

## Assumptions

Для несовместимого фиксированного пролёта предложить сменить режим, не принимать конфликтующие параметры. MAX регулятора управляет скоростью вручную, MAX в карточке лишь снимает дополнительный потолок.

Проект общих данных — [FlightRequest, FlightState и FlightFrame](../../EP-0055-US-0001-orders/EP-0055-US-0001-TK-0001-flight-dto/EP-0055-US-0001-TK-0001-flight-dto.md). Длина в км, скорость ввода в м/с, состояние движения в км/с, интервалы в мс.

## Code context

Пути от DSS при b871688b5. Зависимости обозначают планируемые изменения.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.CruiseControl.cs` | Новый файл в этом тикете | Применять CruiseLimit ко всем составным режимам до планирования. Изменять ограничение по ExpectedId с проверкой достижимости. Отказ оставляет старый предел и план. |
| `src/DeepSpaceSaga.Engine/SimulationEngine.FlightOrders.cs` | План — [EP-0055-US-0001-TK-0003-orders](../../EP-0055-US-0001-orders/EP-0055-US-0001-TK-0003-orders/EP-0055-US-0001-TK-0003-orders.md) | Проверить владельца, модуль, ресурсы и параметры до замены. Сохранить назначение при смене лимита. Обрабатывать отказ и повтор доставки по ID. |
| `src/DeepSpaceSaga.Engine/SimulationEngine.FlightSave.cs` | План — [EP-0055-US-0001-TK-0004-persist](../../EP-0055-US-0001-orders/EP-0055-US-0001-TK-0004-persist/EP-0055-US-0001-TK-0004-persist.md) | Сохранить параметры, текущую фазу и признаки однократных действий. Сверить продолжение с непрерывным проходом. |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0055Us0023Tk0002Tests.cs` | Новый файл в этом тикете | Добавить [Fact] без параметров для своего слоя — ProfileChange, StaleEdit, PreservedIntent. |

## Public API after the change

No API change. Изменения остаются внутри слоя.

## Implementation steps

1. `SimulationEngine.CruiseControl.cs` — Применять CruiseLimit ко всем составным режимам до планирования. Изменять ограничение по ExpectedId с проверкой достижимости. Отказ оставляет старый предел и план.
2. `SimulationEngine.FlightOrders.cs` — Проверить владельца, модуль, ресурсы и параметры до замены. Сохранить назначение при смене лимита. Обрабатывать отказ и повтор доставки по ID.
3. `SimulationEngine.FlightSave.cs` — Сохранить параметры, текущую фазу и признаки однократных действий. Сверить продолжение с непрерывным проходом.
4. `Ep0055Us0023Tk0002Tests.cs` — Добавить [Fact] без параметров для своего слоя — ProfileChange, StaleEdit, PreservedIntent.

## Out of scope

Изменения экономики, правил боя, ролей экипажа и орбитальной модели исключены. Не менять другие слои и файлы вне таблицы.

## Invariants

Engine проверяет состояние мира и повторную доставку. Прогноз не меняет состояние и не раскрывает планы NPC. См. DB/Documentation/01-Requirements/EngineRequirements.md:18–34,51–66.

## Tests

Для DeepSpaceSaga.Engine.Tests.Ep0055Us0023Tk0002Tests использовать изолированные входы. Проверять только результат своего слоя. Для локализации проверить пары ключей и подстановок, для интерфейса — показанное состояние и число отправок, для вычислений — результат при одинаковом времени движения.

- **AC-1.** `ProfileChange` — При Vmax 1000 м/с проверить MAX, 500 м/с и 75% с результатами 1000, 500 и 750. Отклонить ноль, отрицательные, нечисловые, более 100% и несовместимые значения до смены приказа. При смене двигателя пересчитать долю, абсолютное значение ограничить возможностями двигателя.
- **AC-2.** `StaleEdit` — При снижении с 800 до 500 м/с сохранить скорость на границе команды и начать допустимое торможение. После входа в предел его не превышать. Запрос по устаревшему ID не меняет управление. Изменение не сбрасывает прогресс, резерв или горизонт.
- **AC-3.** `PreservedIntent` — Предел применяется к автоматическим участкам, включая отход и подход к порту. Если цель требует большей установившейся скорости, объяснить отказ. Ручная тяга, поворот без смены скорости и фиксированный одиночный пролёт не получают скрытого торможения.

Будущая проверка из корня DSS. Предел дерева процесса 300000 мс.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0055-us0023-tk0002/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:ArtifactsPath = "$run/build"
$env:UseArtifactsOutput = "true"
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj -c Release --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
dotnet format src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Engine/SimulationEngine.CruiseControl.cs src/DeepSpaceSaga.Engine/SimulationEngine.FlightOrders.cs src/DeepSpaceSaga.Engine/SimulationEngine.FlightSave.cs --report "$run/format-0"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
dotnet format tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Engine.Tests/Ep0055Us0023Tk0002Tests.cs --report "$run/format-1"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
$dll = "$run/build/bin/DeepSpaceSaga.Engine.Tests/release/DeepSpaceSaga.Engine.Tests.dll"
$filter = 'FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0023Tk0002Tests.ProfileChange|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0023Tk0002Tests.StaleEdit|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0023Tk0002Tests.PreservedIntent'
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

Потолок вычисляется перед планированием. Правка по ID меняет параметры скорости без смены назначения и прогресса. Неверное значение и конфликт со скоростью цели отклоняются до замены.

Release DeepSpaceSaga.Engine.Tests, dotnet format whitespace --folder --include (изменённые C#), git diff --check — PASS. Тесты NOT RUN до общего прогона US-0023. Игра — оператор.

Проверка истории на aa5364452690b7e4896d63107b0220aedef94d4b — PASS для 3 именованных методов. См. [реестр](../../Tickets.md). Игровая проверка открыта.
