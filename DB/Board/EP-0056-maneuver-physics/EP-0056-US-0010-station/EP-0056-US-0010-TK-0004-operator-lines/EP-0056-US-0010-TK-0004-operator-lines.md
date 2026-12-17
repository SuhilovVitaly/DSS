---
epic: EP-0056-maneuver-physics
story: EP-0056-US-0010-station
title: "Согласовать реплики диспетчера с порядком манёвров"
stage: approved
created: 2026-12-17T08:47:24Z
revision: 1
approval: workflow
ticket: EP-0056-US-0010-TK-0004-operator-lines
layer: content-data
test_project: DeepSpaceSaga.Client.Tests
files_touched: 3
depends_on: [EP-0056-US-0010-TK-0003-port-view]
serves: [AC-1, AC-2, AC-3, AC-4]
---

# Согласовать реплики диспетчера с порядком манёвров

## Why

[US-0010](../EP-0056-US-0010-station.md) · [EP-0056](../../Documentation.md) · Входные тикеты — [EP-0056/US-0010/TK-0003](../EP-0056-US-0010-TK-0003-port-view/EP-0056-US-0010-TK-0003-port-view.md).

Как капитан, я подхожу к движущейся станции с запасом места для синхронизации. При первом визите на «Аврору» сам выполняю подсказки диспетчера. После разблокировки могу поручить подход компьютеру.

Согласовать реплики диспетчера с порядком манёвров.

## Decisions

2026-12-17T08:47:24Z · D-5. «Давай переделаем эпик 55 по твоим рекомендациям. Обнови все сторисы и тикеты и проверь, что нужно изменить в эпике 56 с учетом новых команд.»

## Assumptions

Время в секундах движения, координаты карты × 100 дают метры, км/с × 1000 дают м/с. Общий предел a = min(ускорение двигателя, 9,81 × G × K). Сумма квадратов продольной и боковой компонент ≤ a². Для v > 0 кривизна по модулю ≤ min(1/Rmin, ωmax/v), боковая компонента равна v² × кривизна. При v = 0 сохранять курс. Для переходов ограничить изменение каждой компоненты в осях движения величиной a за время нарастания с одновременной проверкой суммарного предела.

Проект общих данных — [FlightRequest, FlightState и FlightFrame](../../../EP-0055-navigation-commands/EP-0055-US-0001-orders/EP-0055-US-0001-TK-0001-flight-dto/EP-0055-US-0001-TK-0001-flight-dto.md). Длина в км, скорость ввода в м/с, состояние движения в км/с, интервалы в мс.

## Code context

Пути от DSS при b871688b5. Зависимости обозначают планируемые изменения.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Locale/Russian.json` | src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Locale/Russian.json:76 | Сверить arrival.guide, arrival.steps, Dock.Direction, Dock.Speed и новый ключ Aurora.Dock.Reentry с условной последовательностью. Убрать указание гасить скорость до выравнивания курса, пояснить повторный заход и сохранить роль диспетчера. |
| `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Locale/English.json` | src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Locale/English.json:76 | Сверить arrival.guide, arrival.steps, Dock.Direction, Dock.Speed и новый ключ Aurora.Dock.Reentry с условной последовательностью. Убрать указание гасить скорость до выравнивания курса, пояснить повторный заход и сохранить роль диспетчера. |
| `tests/DeepSpaceSaga.Client.Tests/Ep0056Us0010Tk0004Tests.cs` | Новый файл в этом тикете | Добавить [Fact] без параметров для своего слоя — ArrivalHintsPaired, ManualOrderMatchesMotion, ReentryHasReason, CourseBeforeStop. |

## Public API after the change

No API change. Изменения остаются внутри слоя.

## Implementation steps

1. `Russian.json` — Сверить arrival.guide, arrival.steps, Dock.Direction, Dock.Speed и новый ключ Aurora.Dock.Reentry с условной последовательностью. Убрать указание гасить скорость до выравнивания курса, пояснить повторный заход и сохранить роль диспетчера.
2. `English.json` — Сверить arrival.guide, arrival.steps, Dock.Direction, Dock.Speed и новый ключ Aurora.Dock.Reentry с условной последовательностью. Убрать указание гасить скорость до выравнивания курса, пояснить повторный заход и сохранить роль диспетчера.
3. `Ep0056Us0010Tk0004Tests.cs` — Добавить [Fact] без параметров для своего слоя — ArrivalHintsPaired, ManualOrderMatchesMotion, ReentryHasReason, CourseBeforeStop.

## Out of scope

Изменения состава команд, боевых правил и экономики исключены. Не менять другие слои и файлы вне таблицы.

## Invariants

Engine проверяет состояние мира и повторную доставку. Прогноз не меняет состояние и не раскрывает планы NPC. См. DB/Documentation/01-Requirements/EngineRequirements.md:18–34,51–66. Соблюдать общую тягу, плавность и минимум радиуса из A1–A4 эпика.

## Tests

Для DeepSpaceSaga.Client.Tests.Ep0056Us0010Tk0004Tests использовать изолированные входы. Проверять только результат своего слоя. Для локализации проверить пары ключей и подстановок, для интерфейса — показанное состояние и число отправок, для вычислений — результат при одинаковом времени движения.

- **AC-1.** `ArrivalHintsPaired` — Начать снижение скорости до зоны 200 км, если это требуется по прогнозу. На первом пересечении границы сохранить паузу и урок. Изнутри зоны пропустить ненужный заход. При слишком позднем приказе показать новый заход или отказ.
- **AC-2.** `ManualOrderMatchesMotion` — На ручном пути проверить обе подсказки и общий момент согласования со станцией. Автоматика доступна лишь после первой ручной стыковки на «Авроре». Она подаёт ровно один запрос после фактической проверки допуска.
- **AC-3.** `ReentryHasReason` — Окончить линию у станции. Отказ, отмена или нехватка топлива исключают повторную подачу и оплату. После подтверждения и отстыковки сохранить движение станции без прыжка скорости и без повторного резерва.
- **AC-4.** `CourseBeforeStop` — В ручном уроке при несовпадающем курсе диспетчер сначала предлагает направление на ходу, затем гашение скорости. Уже выполненный шаг пропускается. При нуле и неверном курсе требуется новый заход. Из маршрута и прямого автодока уходит один запрос.

Будущая проверка из корня DSS. Предел дерева процесса 300000 мс.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0056-us0010-tk0004/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:ArtifactsPath = "$run/build"
$env:UseArtifactsOutput = "true"
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -c Release --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
Get-Content -Raw -LiteralPath 'src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Locale/Russian.json' | ConvertFrom-Json -ErrorAction Stop | Out-Null
Get-Content -Raw -LiteralPath 'src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Locale/English.json' | ConvertFrom-Json -ErrorAction Stop | Out-Null
dotnet format tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Client.Tests/Ep0056Us0010Tk0004Tests.cs --report "$run/format-1"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
$dll = "$run/build/bin/DeepSpaceSaga.Client.Tests/release/DeepSpaceSaga.Client.Tests.dll"
$filter = 'FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0056Us0010Tk0004Tests.ArrivalHintsPaired|FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0056Us0010Tk0004Tests.ManualOrderMatchesMotion|FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0056Us0010Tk0004Tests.ReentryHasReason|FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0056Us0010Tk0004Tests.CourseBeforeStop'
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
