---
epic: EP-0055-navigation-commands
story: EP-0055-US-0018-campaign
ticket: EP-0055-US-0018-TK-0004-trade-trip
title: "Исключить повторный резерв и обход обязательной остановки"
stage: approved
layer: engine
test_project: DeepSpaceSaga.Engine.Tests
depends_on: [EP-0055-US-0018-TK-0003-journal-course]
files_touched: 4
serves: [AC-3]
created: 2026-12-14T16:13:12Z
previous_approval: workflow
revision: 3
approval: workflow
---

# Исключить повторный резерв и обход обязательной остановки

## Why

[История US-0018](../EP-0055-US-0018-campaign.md) · [Эпик EP-0055](../../Documentation.md) · Требуются [US-0018/TK-0003](../../EP-0055-US-0018-campaign/EP-0055-US-0018-TK-0003-journal-course/EP-0055-US-0018-TK-0003-journal-course.md).

Как игрок, я прохожу первое спасение Aurora привычным способом и могу пользоваться новыми командами после обучения. В торговом рейсе я могу временно отклониться от пути и вернуться к нему без повторной оплаты.

Проверять переходы мира и авторитетный результат команды. Выделенная часть критерия относится к слою `engine`.

## Decisions

Историческое утверждение US-0018 от 2026-12-14T15:59:49Z — «утверждаю».

[Поручение D-4](../../Documentation.md#сокращение-команд) — сократить и оптимизировать команды.

2026-12-16T07:35:30Z · «Создай все без моего утверждения и дай мне результат как саммари сторис с пояснением того что в них». Поручение относится к подготовке полного плана. Индивидуального согласования содержания не было.

## Assumptions

Граница текущей истории. Курс из журнала открывает тот же маршрут с одной точкой и остановкой. Сохранить явное подтверждение действий по прибытии и оба шага первой ручной стыковки.

A-1. Применять подтверждённую позу на времени движения и передавать причину через состояние приказа или штатную квитанцию. Схема данных приведена в [US-0001/TK-0001](../../EP-0055-US-0001-orders/EP-0055-US-0001-TK-0001-flight-dto/EP-0055-US-0001-TK-0001-flight-dto.md).

## Code context

Пути от корня DSS. Исходные ориентиры сверены по рабочему дереву при HEAD `cb376a7fd`. Новые файлы зависимостей должны появиться к началу тикета.

| File | Current state | Allowed change |
|---|---|---|
| `tests/DeepSpaceSaga.Engine.Tests/VoyageSaveLoadContinuityTests.cs` | `tests/DeepSpaceSaga.Engine.Tests/VoyageSaveLoadContinuityTests.cs:10` · Проверки сохранения рейса | Собрать торговый рейс с резервом отдельно от учебного шаттла |
| `src/DeepSpaceSaga.Engine/SimulationEngine.ThreatRoutes.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.ThreatRoutes.cs:157` · Продвижение торгового маршрута | Проверить, что смена личной команды не засчитывает непосещённые точки и не стирает подтверждённую встречу |
| `src/DeepSpaceSaga.Engine/SimulationEngine.FlightOrders.cs` | Запланирован в `EP-0055-US-0001-TK-0003-orders` | Применять действующие блокировки при смене приказа и возобновлении маршрута |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0055Us0018Tk0004Tests.cs` | Новый файл в этом тикете | Именованные тесты результата |

## Public API after the change

No API change. Изменения ограничены внутренней реализацией и тестами.

## Implementation steps

1. `VoyageSaveLoadContinuityTests.cs` — Собрать торговый рейс с резервом отдельно от учебного шаттла. Сравнить прямой путь и отклонение с возвратом, загрузкой и стыковкой по назначению и проводкам.
2. `SimulationEngine.ThreatRoutes.cs` — Проверить, что смена личной команды не засчитывает непосещённые точки и не стирает подтверждённую встречу. Исправлять только воспроизведённую потерю состояния.
3. `SimulationEngine.FlightOrders.cs` — Применять действующие блокировки при смене приказа и возобновлении маршрута. Не открывать новый резерв на личном участке и не обходить диалог.
4. `Ep0055Us0018Tk0004Tests.cs` — Добавить проверки `DetourAndResume`, `ReserveDebitedOnce`, `CaptureBlocksReplacement`.

## Out of scope

Не менять экономику, задания, награды и правила встреч. Не изменять файлы других слоёв и нормативные документы.

## Invariants

Движок проверяет владельца, цель, модуль и ресурсы. Повторная доставка не повторяет эффект. Источник — `DB/Documentation/01-Requirements/EngineRequirements.md:50–66`.

Перебалансировка экономики, изменение условий миссий и правил тактического боя исключены. Новые команды не отменяют обязательные диалоги и блокировки.

## Tests

Целевые критерии истории для проверки своей части результата

- **AC-3.** В отдельном торговом рейсе отклониться от маршрута, вернуться на него, сохранить и загрузить игру, затем состыковаться. Сохраняются назначение, прогресс и единственный резерв без повторного списания топлива. Новым приказом нельзя обойти подтверждённый захват или обязательный диалог.

Добавить отдельные методы [Fact] без параметров в `DeepSpaceSaga.Engine.Tests.Ep0055Us0018Tk0004Tests`. Сравнить паузу, ×1 и ×100 в один момент движения. Сверить непрерывный проход с сохранением и продолжением. Проверить отсутствие двойного расхода, повторной доставки эффекта и новых управляющих импульсов отменённого приказа. Сохранить движение по инерции. Ориентир для тестовой среды — `tests/DeepSpaceSaga.Engine.Tests/Aurora/ChapterFlow.cs:10`.

Будущая проверка в отдельной сессии PowerShell 7 из корня DSS. При планировании не запускалась.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0055-us0018-tk0004/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:ArtifactsPath = "$run/build"
$env:UseArtifactsOutput = "true"
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj -c Release --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
dotnet format src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Engine/SimulationEngine.ThreatRoutes.cs src/DeepSpaceSaga.Engine/SimulationEngine.FlightOrders.cs --report "$run/format-0"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
dotnet format tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Engine.Tests/VoyageSaveLoadContinuityTests.cs tests/DeepSpaceSaga.Engine.Tests/Ep0055Us0018Tk0004Tests.cs --report "$run/format-1"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
$dll = "$run/build/bin/DeepSpaceSaga.Engine.Tests/release/DeepSpaceSaga.Engine.Tests.dll"
$filter = 'FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0018Tk0004Tests.DetourAndResume|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0018Tk0004Tests.ReserveDebitedOnce|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0018Tk0004Tests.CaptureBlocksReplacement'
$proc = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test',$dll,'--filter',$filter,'--results-directory',$run,'--logger','trx;LogFileName=focused.trx')
if (-not $proc.WaitForExit(300000)) { $proc.Kill($true); $proc.WaitForExit(); throw 'Timeout 300000 ms' }
if ($proc.ExitCode -ne 0) { throw 'Tests failed' }
$trx = [xml](Get-Content -Raw -LiteralPath "$run/focused.trx")
if ([int]$trx.TestRun.ResultSummary.Counters.passed -ne 3) { throw 'Missing or skipped test' }
```

## Definition of Done

- Изменения ограничены файлами из Code context. Выполнены все шаги, сохранены границы API и инварианты.
- Для AC-3 в пределах engine зафиксированы ожидаемый и фактический результаты. Все именованные тесты обнаружены и прошли без пропусков.
- Сборка и проверка форматирования проходят. Исходные сбои воспроизведены и описаны отдельно, если они есть.
- Нет скрытых правок или открытых блокирующих решений. Приложены diff и путь к TRX. Проверка в игре оформляется отдельно владельцем.

## Self-containment check

Цель, исходные точки кода, разрешённые файлы, границы изменений и команды проверки перечислены выше. Входы предыдущих тикетов перечислены в зависимостях. При несовпадении базы сверить указанные символы и зафиксировать расхождение в Board.
