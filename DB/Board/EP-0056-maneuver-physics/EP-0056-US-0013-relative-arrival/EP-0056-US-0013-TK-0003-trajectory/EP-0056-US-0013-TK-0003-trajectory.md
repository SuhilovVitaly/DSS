---
epic: EP-0056-maneuver-physics
story: EP-0056-US-0013-relative-arrival
title: "Показать достижимый участок согласованного подхода"
stage: approved
created: 2026-12-17T08:47:24Z
revision: 1
approval: workflow
ticket: EP-0056-US-0013-TK-0003-trajectory
layer: client
test_project: DeepSpaceSaga.Client.Tests
files_touched: 3
depends_on: [EP-0056-US-0013-TK-0002-advance]
serves: [AC-1, AC-2, AC-3]
---

# Показать достижимый участок согласованного подхода

## Why

[US-0013](../EP-0056-US-0013-relative-arrival.md) · [EP-0056](../../Documentation.md) · Входные тикеты — [EP-0056/US-0013/TK-0002](../EP-0056-US-0013-TK-0002-advance/EP-0056-US-0013-TK-0002-advance.md).

Как капитан, я вижу точку начала торможения для встречи с транспортом. Прогноз учитывает предел автопилота, движение цели и время снятия усилия. Я различаю быстрый пролёт и согласованный подход.

Показать достижимый участок согласованного подхода.

## Decisions

2026-12-17T08:47:24Z · D-5. «Давай переделаем эпик 55 по твоим рекомендациям. Обнови все сторисы и тикеты и проверь, что нужно изменить в эпике 56 с учетом новых команд.»

## Assumptions

Сохраняются допуски US-0019 EP-0055, штатная синхронизация и бюджет поиска. Торможение до согласования планируется заранее, контакты проверяются на общей шкале времени.

Проект общих данных — [FlightRequest, FlightState и FlightFrame](../../../EP-0055-navigation-commands/EP-0055-US-0001-orders/EP-0055-US-0001-TK-0001-flight-dto/EP-0055-US-0001-TK-0001-flight-dto.md). Длина в км, скорость ввода в м/с, состояние движения в км/с, интервалы в мс.

## Code context

Пути от DSS при b871688b5. Зависимости обозначают планируемые изменения.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.Rendezvous.cs` | План — [EP-0055-US-0019-TK-0004-view](../../../EP-0055-navigation-commands/EP-0055-US-0019-rendezvous/EP-0055-US-0019-TK-0004-view/EP-0055-US-0019-TK-0004-view.md) | Различить ограничение скорости, отказ и потерю цели. Показывать фазу согласованного подхода по принятому состоянию. |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/NavigationTrajectoryProjector.cs` | src/DeepSpaceSaga.Client/UI/Screens/GameSession/NavigationTrajectoryProjector.cs:100 | Провести дугу с учётом торможения и времени перекладки до первой известной границы. Не достраивать скрытый участок. |
| `tests/DeepSpaceSaga.Client.Tests/Ep0056Us0013Tk0003Tests.cs` | Новый файл в этом тикете | Добавить [Fact] без параметров для своего слоя — RelativeStop, ZoneTurn, ChangingLimit. |

## Public API after the change

No API change. Изменения остаются внутри слоя.

## Implementation steps

1. `GameSessionScreen.Rendezvous.cs` — Различить ограничение скорости, отказ и потерю цели. Показывать фазу согласованного подхода по принятому состоянию.
2. `NavigationTrajectoryProjector.cs` — Провести дугу с учётом торможения и времени перекладки до первой известной границы. Не достраивать скрытый участок.
3. `Ep0056Us0013Tk0003Tests.cs` — Добавить [Fact] без параметров для своего слоя — RelativeStop, ZoneTurn, ChangingLimit.

## Out of scope

Изменения экономики, правил боя, ролей экипажа и орбитальной модели исключены. Не менять другие слои и файлы вне таблицы.

## Invariants

Engine проверяет состояние мира и повторную доставку. Прогноз не меняет состояние и не раскрывает планы NPC. См. DB/Documentation/01-Requirements/EngineRequirements.md:18–34,51–66. Соблюдать общую тягу, плавность и минимум радиуса из A1–A4 эпика.

## Tests

Для DeepSpaceSaga.Client.Tests.Ep0056Us0013Tk0003Tests использовать изолированные входы. Проверять только результат своего слоя. Для локализации проверить пары ключей и подстановок, для интерфейса — показанное состояние и число отправок, для вычислений — результат при одинаковом времени движения.

- **AC-1.** `RelativeStop` — Сравнить быстрый перехват и встречу на одних пересекающихся траекториях. Для встречи попасть в допуск расстояния и движения одновременно с учётом остаточного усилия. При совпадении позиций без согласования продолжать подход либо объяснить отказ.
- **AC-2.** `ZoneTurn` — У границ 5 и 10 км проверить подход по дуге, старт внутри и недостаточный тормозной путь. Сохранить Rmin и ограничение ускорения. Не переносить в зону, не сдавать груз.
- **AC-3.** `ChangingLimit` — При смене курса цели и лимита продолжить с текущего усилия. Если лимит ниже скорости цели, не обещать синхронизацию. Сравнить паузу, длинный шаг и дробление при одинаковом времени.

Будущая проверка из корня DSS. Предел дерева процесса 300000 мс.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0056-us0013-tk0003/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:ArtifactsPath = "$run/build"
$env:UseArtifactsOutput = "true"
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -c Release --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
dotnet format src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.Rendezvous.cs src/DeepSpaceSaga.Client/UI/Screens/GameSession/NavigationTrajectoryProjector.cs --report "$run/format-0"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
dotnet format tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Client.Tests/Ep0056Us0013Tk0003Tests.cs --report "$run/format-1"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
$dll = "$run/build/bin/DeepSpaceSaga.Client.Tests/release/DeepSpaceSaga.Client.Tests.dll"
$filter = 'FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0056Us0013Tk0003Tests.RelativeStop|FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0056Us0013Tk0003Tests.ZoneTurn|FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0056Us0013Tk0003Tests.ChangingLimit'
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
