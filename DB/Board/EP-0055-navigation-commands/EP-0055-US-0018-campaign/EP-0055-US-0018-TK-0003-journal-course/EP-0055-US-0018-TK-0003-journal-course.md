---
epic: EP-0055-navigation-commands
story: EP-0055-US-0018-campaign
ticket: EP-0055-US-0018-TK-0003-journal-course
title: "Проверить выбор курса из журнала Aurora"
stage: implemented
layer: client
test_project: DeepSpaceSaga.Client.Tests
depends_on: [EP-0055-US-0018-TK-0002-chapter]
files_touched: 6
serves: [AC-2, AC-4]
created: 2026-12-14T16:13:12Z
previous_approval: workflow
revision: 5
approval: workflow
updated: 2026-12-17T08:47:24Z
---

# Проверить выбор курса из журнала Aurora

## Why

[US-0018](../EP-0055-US-0018-campaign.md) · [EP-0055](../../Documentation.md) · Входные тикеты — [EP-0055/US-0018/TK-0002](../EP-0055-US-0018-TK-0002-chapter/EP-0055-US-0018-TK-0002-chapter.md).

Как игрок, я прохожу первое спасение Aurora привычным способом и могу пользоваться новыми командами после обучения. В торговом рейсе я могу временно отклониться от пути и вернуться к нему без повторной оплаты. Я могу заранее оценить расход до границы задания.

Для назначения из журнала показать радиус задания и прогноз, сохранив явный выбор центра и остановки. Не запускать сдачу автоматически.

## Decisions

Историческое утверждение US-0018 от 2026-12-14T15:59:49Z — «утверждаю».

В редакции D-5 использовать [раскладку US-0016](../../EP-0055-US-0016-panel/EP-0055-US-0016-panel.md#состав-панелей).

[Поручение D-4](../../Documentation.md#сокращение-команд) — сократить и оптимизировать команды.

2026-12-16T07:35:30Z · «Создай все без моего утверждения и дай мне результат как саммари сторис с пояснением того что в них». Поручение относится к подготовке полного плана. Индивидуального согласования содержания не было.

2026-12-17T08:47:24Z · D-5. «Давай переделаем эпик 55 по твоим рекомендациям. Обнови все сторисы и тикеты и проверь, что нужно изменить в эпике 56 с учетом новых команд.»

## Assumptions

Граница текущей истории. Курс из журнала открывает тот же маршрут с одной точкой и остановкой. Сохранить явное подтверждение действий по прибытии и оба шага первой ручной стыковки.

A-1. Регистрировать действие через общий обработчик карточки и использовать переводы Flight.*. Учитывать только принятые снимки. Схема данных приведена в [US-0001/TK-0001](../../EP-0055-US-0001-orders/EP-0055-US-0001-TK-0001-flight-dto/EP-0055-US-0001-TK-0001-flight-dto.md).

## Code context

Пути от корня DSS. Исходные ориентиры сверены по рабочему дереву при HEAD `cb376a7fd`. Новые файлы зависимостей должны появиться к началу тикета.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.RouteEditor.cs` | Расширение при исполнении | Редактор показывает радиус выбранного задания. Тесты используют сессию существующего стенда с перехватом реальных команд. |
| `tests/DeepSpaceSaga.Client.Tests/ManualManeuverInputTests.cs` | Расширение при исполнении | Редактор показывает радиус выбранного задания. Тесты используют сессию существующего стенда с перехватом реальных команд. |
| `src/DeepSpaceSaga.Client/UI/Screens/Station/AuroraShopScreen.cs` | `src/DeepSpaceSaga.Client/UI/Screens/Station/AuroraShopScreen.cs:135` · Назначение курса в Aurora | Проверить выбор «Маршрута» с Go To по умолчанию для координат выбранного заказа без автоматической передачи груза или скана |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.cs` | `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.cs:812` · Доступность и адресация действий | Выбирать модуль действующего корабля по свежему снимку |
| `src/DeepSpaceSaga.Client/GameSessionHandle.cs` | `src/DeepSpaceSaga.Client/GameSessionHandle.cs:147` · Сборка PlayerCommand и отправка | Сопоставить аргументы SendEngineCommandAsync со снимком на момент выбора заказа |
| `tests/DeepSpaceSaga.Client.Tests/Ep0055Us0018Tk0003Tests.cs` | Новый файл в этом тикете | Именованные тесты результата |

## Public API after the change

No API change. Изменения ограничены внутренней реализацией и тестами.

## Implementation steps

1. `AuroraShopScreen.cs` — Проверить выбор «Маршрута» с Go To по умолчанию для координат выбранного заказа без автоматической передачи груза или скана. Сохранить независимый выбор двух заказов.
2. `GameSessionScreen.cs` — Выбирать модуль действующего корабля по свежему снимку. Проверить отсутствие двойной отправки при возврате с экрана журнала.
3. `GameSessionHandle.cs` — Сопоставить аргументы SendEngineCommandAsync со снимком на момент выбора заказа. Проверить идентификаторы и координаты на границе отправки.
4. `Ep0055Us0018Tk0003Tests.cs` — Добавить проверки `PierSevenCoordinates`, `JournalDoesNotDeliver`, `NewShipModuleSelected`.
5. В пределах перечисленных файлов выполнить проверку D-5. Для назначения из журнала показать радиус задания и прогноз, сохранив явный выбор центра и остановки. Не запускать сдачу автоматически. В Ep0055Us0018Tk0003Tests.cs добавить отдельный [Fact] CampaignLimitsView.

## Out of scope

Не менять экономику, задания, награды и правила встреч. Не изменять файлы других слоёв и нормативные документы.

## Invariants

Клиент работает со снимками и командами сессии. Отрисовка не вызывает Engine и не раскрывает скрытые планы. Источник — `DB/Documentation/00-Process/CLAUDE.md:19–23`.

Перебалансировка экономики, изменение условий миссий и правил тактического боя исключены. Новые команды не отменяют обязательные диалоги и блокировки.

## Tests

Целевые критерии истории для проверки своей части результата

- **AC-2.** После приёма двух заказов на Пирс 7 проложить курс из журнала, передать пассажира и груз отдельно и ровно по одному разу. При смене корабля пересчитать параметры манёвра по установленному двигателю. Вернуться к маяку 17б, выполнить явный скан и продолжить главу до поля обломков. Один пролёт не выдаёт награду.

Добавить отдельные методы [Fact] без параметров в `DeepSpaceSaga.Client.Tests.Ep0055Us0018Tk0003Tests`. В проверке без окна подать снимки и события ввода. Проверить показанное состояние и число отправок через подмену сессии. Отдельно проверить потерю цели и отмену. Ориентир для тестовой среды — `tests/DeepSpaceSaga.Client.Tests/GameSessionNavigationTests.cs:15–29`.

- **AC-4.** `CampaignLimitsView` — Для назначения из журнала показать радиус задания и прогноз, сохранив явный выбор центра и остановки. Не запускать сдачу автоматически.

**Общий сценарий.** Сопоставить расчёт до зоны и фактический остаток. После ручного отклонения или отхода возобновить рейс без второго резерва. Вход в 5 км у Пирса и 10 км у маяка позволяет выполнить действие вручную. Пауза и сам маршрут не сдают груз и не сканируют.

Будущая проверка из корня DSS. Предел дерева процесса 300000 мс.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0055-us0018-tk0003/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:ArtifactsPath = "$run/build"
$env:UseArtifactsOutput = "true"
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -c Release --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
dotnet format src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Client/UI/Screens/Station/AuroraShopScreen.cs src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.cs src/DeepSpaceSaga.Client/GameSessionHandle.cs --report "$run/format-0"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
dotnet format tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Client.Tests/Ep0055Us0018Tk0003Tests.cs --report "$run/format-1"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
$dll = "$run/build/bin/DeepSpaceSaga.Client.Tests/release/DeepSpaceSaga.Client.Tests.dll"
$filter = 'FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0055Us0018Tk0003Tests.PierSevenCoordinates|FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0055Us0018Tk0003Tests.JournalDoesNotDeliver|FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0055Us0018Tk0003Tests.NewShipModuleSelected|FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0055Us0018Tk0003Tests.CampaignLimitsView'
$proc = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test',$dll,'--filter',$filter,'--results-directory',$run,'--logger','trx;LogFileName=focused.trx')
if (-not $proc.WaitForExit(300000)) { $proc.Kill($true); $proc.WaitForExit(); throw 'Timeout 300000 ms' }
if ($proc.ExitCode -ne 0) { throw 'Tests failed' }
$trx = [xml](Get-Content -Raw -LiteralPath "$run/focused.trx")
if ([int]$trx.TestRun.ResultSummary.Counters.passed -ne 4) { throw 'Missing or skipped test' }
```

## Definition of Done

- Изменения ограничены файлами из Code context. Выполнены все шаги, сохранены границы API и инварианты.
- Для AC-2, AC-4 в пределах client зафиксированы ожидаемый и фактический результаты. Все именованные тесты обнаружены и прошли без пропусков.
- Сборка и проверка форматирования проходят. Исходные сбои воспроизведены и описаны отдельно, если они есть.
- Нет скрытых правок или открытых блокирующих решений. Приложены diff и путь к TRX. Проверка в игре оформляется отдельно владельцем.

## Self-containment check

Цель, исходные точки кода, разрешённые файлы, границы изменений и команды проверки перечислены выше. Входы предыдущих тикетов перечислены в зависимостях. При несовпадении базы сверить указанные символы и зафиксировать расхождение в Board.

## Исполнение

Выбор в журнале однократно открывает черновик на карте с прогнозом, центром по умолчанию и радиусом зоны. Старое судно и другой мир исключены. Старт отдельной кнопкой.

Release DeepSpaceSaga.Client.Tests, dotnet format whitespace --folder --include (изменённые C#), git diff --check — PASS. Тесты NOT RUN до общего прогона US-0018. Игра — оператор.

Проверка истории на bbc6e2494bbdec0ac80f1cf5d8834a141f28292e — PASS для 4 именованных методов. См. [реестр](../../Tickets.md). Игровая проверка открыта.

Проверка истории на b98ee68ccf9db9565d643039722948d5a446cf4b — PASS для 4 именованных методов. См. [реестр](../../Tickets.md). Игровая проверка открыта.
