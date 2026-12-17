---
epic: EP-0056-maneuver-physics
story: EP-0056-US-0014-escape-arc
title: "Показать достижимый участок отхода"
stage: approved
created: 2026-12-17T08:47:24Z
revision: 1
approval: workflow
ticket: EP-0056-US-0014-TK-0003-trajectory
layer: client
test_project: DeepSpaceSaga.Client.Tests
files_touched: 3
depends_on: [EP-0056-US-0014-TK-0002-advance]
serves: [AC-1, AC-2, AC-3]
---

# Показать достижимый участок отхода

## Why

[US-0014](../EP-0056-US-0014-escape-arc.md) · [EP-0056](../../Documentation.md) · Входные тикеты — [EP-0056/US-0014/TK-0002](../EP-0056-US-0014-TK-0002-advance/EP-0056-US-0014-TK-0002-advance.md).

Как пилот, я вижу реальную дугу ухода при погоне. Если развернуться вовремя невозможно, прогноз показывает риск сближения. Смена курса угрозы не обнуляет усилие корабля.

Показать достижимый участок отхода.

## Decisions

2026-12-17T08:47:24Z · D-5. «Давай переделаем эпик 55 по твоим рекомендациям. Обнови все сторисы и тикеты и проверь, что нужно изменить в эпике 56 с учетом новых команд.»

## Assumptions

Учитывать мировую скорость корабля и только наблюдаемую цель. Не менять сенсоры, границы захвата или ИИ. Применять ту же детерминированную оценку, что в US-0020 EP-0055.

Проект общих данных — [FlightRequest, FlightState и FlightFrame](../../../EP-0055-navigation-commands/EP-0055-US-0001-orders/EP-0055-US-0001-TK-0001-flight-dto/EP-0055-US-0001-TK-0001-flight-dto.md). Длина в км, скорость ввода в м/с, состояние движения в км/с, интервалы в мс.

## Code context

Пути от DSS при b871688b5. Зависимости обозначают планируемые изменения.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.Escape.cs` | План — [EP-0055-US-0020-TK-0004-view](../../../EP-0055-navigation-commands/EP-0055-US-0020-escape/EP-0055-US-0020-TK-0004-view/EP-0055-US-0020-TK-0004-view.md) | Различить ограничение скорости, отказ и потерю цели. Показывать фазу отхода по принятому состоянию. |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/NavigationTrajectoryProjector.cs` | src/DeepSpaceSaga.Client/UI/Screens/GameSession/NavigationTrajectoryProjector.cs:100 | Провести дугу с учётом торможения и времени перекладки до первой известной границы. Не достраивать скрытый участок. |
| `tests/DeepSpaceSaga.Client.Tests/Ep0056Us0014Tk0003Tests.cs` | Новый файл в этом тикете | Добавить [Fact] без параметров для своего слоя — MinimumOnArc, EarlierCapture, LostContact. |

## Public API after the change

No API change. Изменения остаются внутри слоя.

## Implementation steps

1. `GameSessionScreen.Escape.cs` — Различить ограничение скорости, отказ и потерю цели. Показывать фазу отхода по принятому состоянию.
2. `NavigationTrajectoryProjector.cs` — Провести дугу с учётом торможения и времени перекладки до первой известной границы. Не достраивать скрытый участок.
3. `Ep0056Us0014Tk0003Tests.cs` — Добавить [Fact] без параметров для своего слоя — MinimumOnArc, EarlierCapture, LostContact.

## Out of scope

Изменения экономики, правил боя, ролей экипажа и орбитальной модели исключены. Не менять другие слои и файлы вне таблицы.

## Invariants

Engine проверяет состояние мира и повторную доставку. Прогноз не меняет состояние и не раскрывает планы NPC. См. DB/Documentation/01-Requirements/EngineRequirements.md:18–34,51–66. Соблюдать общую тягу, плавность и минимум радиуса из A1–A4 эпика.

## Tests

Для DeepSpaceSaga.Client.Tests.Ep0056Us0014Tk0003Tests использовать изолированные входы. Проверять только результат своего слоя. Для локализации проверить пары ключей и подстановок, для интерфейса — показанное состояние и число отправок, для вычислений — результат при одинаковом времени движения.

- **AC-1.** `MinimumOnArc` — Сравнить отход на двух профилях с угрозой сбоку и позади. Оценивать минимальную дистанцию на всей дуге, включая время перекладки тяги, предел скорости и начало торможения. Отбросить физически невозможный прямой разворот.
- **AC-2.** `EarlierCapture` — При наблюдаемом изменении курса перестроить остаток с текущего ускорения. Загрузка и пауза не продлевают 60 с попытки. На границе захвата сначала выполнить обязательное событие, в безопасной зоне соблюдать действующие правила.
- **AC-3.** `LostContact` — Проверить ручную отмену в повороте и потерю наблюдения. Убрать прогноз скрытой цели, сохранить инерцию и паузу исходного маршрута. Сравнить расчёт и исполнение на ×1 и ×100.

Будущая проверка из корня DSS. Предел дерева процесса 300000 мс.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0056-us0014-tk0003/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:ArtifactsPath = "$run/build"
$env:UseArtifactsOutput = "true"
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -c Release --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
dotnet format src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.Escape.cs src/DeepSpaceSaga.Client/UI/Screens/GameSession/NavigationTrajectoryProjector.cs --report "$run/format-0"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
dotnet format tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Client.Tests/Ep0056Us0014Tk0003Tests.cs --report "$run/format-1"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
$dll = "$run/build/bin/DeepSpaceSaga.Client.Tests/release/DeepSpaceSaga.Client.Tests.dll"
$filter = 'FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0056Us0014Tk0003Tests.MinimumOnArc|FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0056Us0014Tk0003Tests.EarlierCapture|FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0056Us0014Tk0003Tests.LostContact'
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
