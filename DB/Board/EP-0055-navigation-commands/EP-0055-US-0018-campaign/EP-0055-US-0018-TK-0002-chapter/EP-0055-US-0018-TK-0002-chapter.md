---
epic: EP-0055-navigation-commands
story: EP-0055-US-0018-campaign
ticket: EP-0055-US-0018-TK-0002-chapter
title: "Проверить сквозной путь от Пирса 7 до поля обломков"
stage: implemented
layer: engine
test_project: DeepSpaceSaga.Engine.Tests
depends_on: [EP-0055-US-0018-TK-0001-lesson]
files_touched: 4
serves: [AC-2, AC-4]
created: 2026-12-14T16:13:12Z
previous_approval: workflow
revision: 4
approval: workflow
updated: 2026-12-17T08:47:24Z
---

# Проверить сквозной путь от Пирса 7 до поля обломков

## Why

[US-0018](../EP-0055-US-0018-campaign.md) · [EP-0055](../../Documentation.md) · Входные тикеты — [EP-0055/US-0018/TK-0001](../EP-0055-US-0018-TK-0001-lesson/EP-0055-US-0018-TK-0001-lesson.md).

Как игрок, я прохожу первое спасение Aurora привычным способом и могу пользоваться новыми командами после обучения. В торговом рейсе я могу временно отклониться от пути и вернуться к нему без повторной оплаты. Я могу заранее оценить расход до границы задания.

Сравнить вход в зону поручения и явное действие. Проверить работу с изменённым кораблём и лимитом.

## Decisions

Историческое утверждение US-0018 от 2026-12-14T15:59:49Z — «утверждаю».

[Поручение D-4](../../Documentation.md#сокращение-команд) — сократить и оптимизировать команды.

2026-12-16T07:35:30Z · «Создай все без моего утверждения и дай мне результат как саммари сторис с пояснением того что в них». Поручение относится к подготовке полного плана. Индивидуального согласования содержания не было.

2026-12-17T08:47:24Z · D-5. «Давай переделаем эпик 55 по твоим рекомендациям. Обнови все сторисы и тикеты и проверь, что нужно изменить в эпике 56 с учетом новых команд.»

## Assumptions

Граница текущей истории. Курс из журнала открывает тот же маршрут с одной точкой и остановкой. Сохранить явное подтверждение действий по прибытии и оба шага первой ручной стыковки.

A-1. Применять подтверждённую позу на времени движения и передавать причину через состояние приказа или штатную квитанцию. Схема данных приведена в [US-0001/TK-0001](../../EP-0055-US-0001-orders/EP-0055-US-0001-TK-0001-flight-dto/EP-0055-US-0001-TK-0001-flight-dto.md).

## Code context

Пути от корня DSS. Исходные ориентиры сверены по рабочему дереву при HEAD `cb376a7fd`. Новые файлы зависимостей должны появиться к началу тикета.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.AuroraShop.cs` | Расширение при исполнении | Владелец атомарного обмена корпуса должен очистить состояние прежнего двигателя. |
| `tests/DeepSpaceSaga.Engine.Tests/Aurora/ChapterFlow.cs` | `tests/DeepSpaceSaga.Engine.Tests/Aurora/ChapterFlow.cs:155` · Запуск сценария через Engine в тестах | Использовать ChapterFlow.Start, Accept, Pier и Deliver как образцы подготовки главы Aurora v2 |
| `src/DeepSpaceSaga.Engine/SimulationEngine.FlightOrders.cs` | Запланирован в `EP-0055-US-0001-TK-0003-orders` | При смене корабля снять старый адрес и получать ограничения установленного двигателя заново |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0055Us0018Tk0002Tests.cs` | Новый файл в этом тикете | Именованные тесты результата |

## Public API after the change

No API change. Изменения ограничены внутренней реализацией и тестами.

## Implementation steps

1. `ChapterFlow.cs` — Использовать ChapterFlow.Start, Accept, Pier и Deliver как образцы подготовки главы Aurora v2. Добавить последовательность с полётом по координатам, двумя передачами и загрузкой, не подменять фактическое прибытие установкой позиции. Сравнить пролёт у 17б с явным сканом и продолжить до поля обломков.
2. `SimulationEngine.FlightOrders.cs` — При смене корабля снять старый адрес и получать ограничения установленного двигателя заново. Не вмешиваться в выдачу наград.
3. `Ep0055Us0018Tk0002Tests.cs` — Добавить проверки `TwoSeparateDeliveries`, `ShipSwapRefreshesLimits`, `ExplicitScanOnce`.
4. В пределах перечисленных файлов выполнить проверку D-5. Сравнить вход в зону поручения и явное действие. Проверить работу с изменённым кораблём и лимитом. В Ep0055Us0018Tk0002Tests.cs добавить отдельный [Fact] CampaignLimitsEngine.

## Out of scope

Не менять экономику, задания, награды и правила встреч. Не изменять файлы других слоёв и нормативные документы.

## Invariants

Движок проверяет владельца, цель, модуль и ресурсы. Повторная доставка не повторяет эффект. Источник — `DB/Documentation/01-Requirements/EngineRequirements.md:50–66`.

Перебалансировка экономики, изменение условий миссий и правил тактического боя исключены. Новые команды не отменяют обязательные диалоги и блокировки.

## Tests

Целевые критерии истории для проверки своей части результата

- **AC-2.** После приёма двух заказов на Пирс 7 проложить курс из журнала, передать пассажира и груз отдельно и ровно по одному разу. При смене корабля пересчитать параметры манёвра по установленному двигателю. Вернуться к маяку 17б, выполнить явный скан и продолжить главу до поля обломков. Один пролёт не выдаёт награду.

Добавить отдельные методы [Fact] без параметров в `DeepSpaceSaga.Engine.Tests.Ep0055Us0018Tk0002Tests`. Сравнить паузу, ×1 и ×100 в один момент движения. Сверить непрерывный проход с сохранением и продолжением. Проверить отсутствие двойного расхода, повторной доставки эффекта и новых управляющих импульсов отменённого приказа. Сохранить движение по инерции. Ориентир для тестовой среды — `tests/DeepSpaceSaga.Engine.Tests/Aurora/ChapterFlow.cs:10`.

- **AC-4.** `CampaignLimitsEngine` — Сравнить вход в зону поручения и явное действие. Проверить работу с изменённым кораблём и лимитом.

**Общий сценарий.** Сопоставить расчёт до зоны и фактический остаток. После ручного отклонения или отхода возобновить рейс без второго резерва. Вход в 5 км у Пирса и 10 км у маяка позволяет выполнить действие вручную. Пауза и сам маршрут не сдают груз и не сканируют.

Будущая проверка из корня DSS. Предел дерева процесса 300000 мс.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0055-us0018-tk0002/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:ArtifactsPath = "$run/build"
$env:UseArtifactsOutput = "true"
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj -c Release --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
dotnet format src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Engine/SimulationEngine.FlightOrders.cs --report "$run/format-0"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
dotnet format tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Engine.Tests/Aurora/ChapterFlow.cs tests/DeepSpaceSaga.Engine.Tests/Ep0055Us0018Tk0002Tests.cs --report "$run/format-1"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
$dll = "$run/build/bin/DeepSpaceSaga.Engine.Tests/release/DeepSpaceSaga.Engine.Tests.dll"
$filter = 'FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0018Tk0002Tests.TwoSeparateDeliveries|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0018Tk0002Tests.ShipSwapRefreshesLimits|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0018Tk0002Tests.ExplicitScanOnce|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0018Tk0002Tests.CampaignLimitsEngine'
$proc = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test',$dll,'--filter',$filter,'--results-directory',$run,'--logger','trx;LogFileName=focused.trx')
if (-not $proc.WaitForExit(300000)) { $proc.Kill($true); $proc.WaitForExit(); throw 'Timeout 300000 ms' }
if ($proc.ExitCode -ne 0) { throw 'Tests failed' }
$trx = [xml](Get-Content -Raw -LiteralPath "$run/focused.trx")
if ([int]$trx.TestRun.ResultSummary.Counters.passed -ne 4) { throw 'Missing or skipped test' }
```

## Definition of Done

- Изменения ограничены файлами из Code context. Выполнены все шаги, сохранены границы API и инварианты.
- Для AC-2, AC-4 в пределах engine зафиксированы ожидаемый и фактический результаты. Все именованные тесты обнаружены и прошли без пропусков.
- Сборка и проверка форматирования проходят. Исходные сбои воспроизведены и описаны отдельно, если они есть.
- Нет скрытых правок или открытых блокирующих решений. Приложены diff и путь к TRX. Проверка в игре оформляется отдельно владельцем.

## Self-containment check

Цель, исходные точки кода, разрешённые файлы, границы изменений и команды проверки перечислены выше. Входы предыдущих тикетов перечислены в зависимостях. При несовпадении базы сверить указанные символы и зафиксировать расхождение в Board.

## Исполнение

Сквозной перелёт к Пирсу, две передачи, возврат, обмен, маяк и отдельный скан с загрузкой. При обмене сбрасывается приказ предыдущего судна. Подготовка боя и баланс средств для покупки изолированы в фикстурах.

Release DeepSpaceSaga.Engine.Tests, dotnet format whitespace --folder --include (изменённые C#), git diff --check — PASS. Тесты NOT RUN до общего прогона US-0018. Игра — оператор.

Проверка истории на bbc6e2494bbdec0ac80f1cf5d8834a141f28292e — PASS для 4 именованных методов. См. [реестр](../../Tickets.md). Игровая проверка открыта.

Проверка истории на b98ee68ccf9db9565d643039722948d5a446cf4b — PASS для 4 именованных методов. См. [реестр](../../Tickets.md). Игровая проверка открыта.
