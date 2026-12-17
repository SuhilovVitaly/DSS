---
epic: EP-0055-navigation-commands
story: EP-0055-US-0007-match
ticket: EP-0055-US-0007-TK-0004-show-matchvelocity
title: "Показать остаточную относительную скорость"
stage: implemented
layer: client
test_project: DeepSpaceSaga.Client.Tests
depends_on: [EP-0055-US-0007-TK-0003-labels]
files_touched: 3
serves: [AC-1, AC-2, AC-3, AC-4]
created: 2026-12-14T16:13:12Z
previous_approval: workflow
revision: 5
approval: workflow
updated: 2026-12-17T08:47:24Z
---

# Показать остаточную относительную скорость

## Why

[US-0007](../EP-0055-US-0007-match.md) · [EP-0055](../../Documentation.md) · Входные тикеты — [EP-0055/US-0007/TK-0003](../EP-0055-US-0007-TK-0003-labels/EP-0055-US-0007-TK-0003-labels.md).

Как капитан, я использую Match Velocity для одновременного выравнивания скорости и направления с целью. Для частичной коррекции оставляю Speed Synchronization и Direction Synchronization. Вижу остаточную относительную скорость. Диспетчер показывает каждый шаг отдельно.

По умолчанию выбрать обе составляющие. Для урока показать две цели подсветки без раскрытия меню.

## Decisions

Историческое утверждение US-0007 от 2026-12-14T15:40:45Z — «утверждаю».

В редакции D-5 использовать [раскладку US-0016](../../EP-0055-US-0016-panel/EP-0055-US-0016-panel.md#состав-панелей).

[Поручение D-4](../../Documentation.md#сокращение-команд) — сократить и оптимизировать команды.

2026-12-16T07:35:30Z · «Создай все без моего утверждения и дай мне результат как саммари сторис с пояснением того что в них». Поручение относится к подготовке полного плана. Индивидуального согласования содержания не было.

2026-12-17T08:47:24Z · D-5. «Давай переделаем эпик 55 по твоим рекомендациям. Обнови все сторисы и тикеты и проверь, что нужно изменить в эпике 56 с учетом новых команд.»

## Assumptions

Граница текущей истории. Одна «Синхронизация» с выбором составляющих. Для двух частичных вариантов сохранить используемые уроком входы и штатную проверку результата.

A-1. Регистрировать действие через общий обработчик карточки и использовать переводы Flight.*. Учитывать только принятые снимки. Схема данных приведена в [US-0001/TK-0001](../../EP-0055-US-0001-orders/EP-0055-US-0001-TK-0001-flight-dto/EP-0055-US-0001-TK-0001-flight-dto.md).

## Code context

Пути от корня DSS. Исходные ориентиры сверены по рабочему дереву при HEAD `cb376a7fd`. Новые файлы зависимостей должны появиться к началу тикета.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.FlightOrders.cs` | Запланирован в `EP-0055-US-0001-TK-0005-card` | Подключить MatchVelocity как полный режим «Синхронизации» к обработке ввода и карточке |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.MatchVelocity.cs` | Новый файл в этом тикете | Показать три режима в «Синхронизации», разницу скоростей как модуль разности векторов и фазу доводки |
| `tests/DeepSpaceSaga.Client.Tests/Ep0055Us0007Tk0004Tests.cs` | Новый файл в этом тикете | Именованные тесты результата |

## Public API after the change

No API change. Изменения ограничены внутренней реализацией и тестами.

## Implementation steps

1. `GameSessionScreen.FlightOrders.cs` — Подключить MatchVelocity как полный режим «Синхронизации» к обработке ввода и карточке. При отмене черновика оставить активный приказ и его прогноз.
2. `GameSessionScreen.MatchVelocity.cs` — Показать три режима в «Синхронизации», разницу скоростей как модуль разности векторов и фазу доводки. После успеха убрать коррекцию. При превышении максимума показать причину, не активировать Dock.
3. `Ep0055Us0007Tk0004Tests.cs` — Добавить проверки `SingleAxisVersusBoth`, `ResidualChanges`, `NoDockOnCompletion`.
4. В пределах перечисленных файлов выполнить проверку D-5. По умолчанию выбрать обе составляющие. Для урока показать две цели подсветки без раскрытия меню. В Ep0055Us0007Tk0004Tests.cs добавить отдельный [Fact] TutorialModesView.

## Out of scope

Не ускорять старые циклы и не инициировать стыковку. Не изменять файлы других слоёв и нормативные документы.

## Invariants

Клиент работает со снимками и командами сессии. Отрисовка не вызывает Engine и не раскрывает скрытые планы. Источник — `DB/Documentation/00-Process/CLAUDE.md:19–23`.

Разовое выравнивание не удерживает строй. Новая команда учитывает ограничения двигателя. Изменения старых мгновенных синхронизаций требуют отдельного решения.

## Tests

Целевые критерии истории для проверки своей части результата

- **AC-1.** При одинаковой скорости и противоположных курсах синхронизация только скорости не убирает расхождение, синхронизация только направления не меняет величины скорости. Общая команда согласует обе составляющие.
- **AC-2.** При разгоне, торможении и повороте Match Velocity учитывает ограничения двигателя и уточняет скорость и курс цели. Игрок видит остаточную относительную скорость. В момент завершения обе составляющие движения соответствуют штатному допуску синхронизации для стыковки. У орбитальной станции проверяется движение в этот же момент, у неподвижной — полная остановка и требуемый Dock курс. Команда завершается без автоматической стыковки.
- **AC-3.** Если цель быстрее доступного максимума, полное совпадение не заявляется. Старая синхронизация скорости сохраняет ограничение максимума. Исчезновение цели не создаёт автоматической стыковки.

Добавить отдельные методы [Fact] без параметров в `DeepSpaceSaga.Client.Tests.Ep0055Us0007Tk0004Tests`. В проверке без окна подать снимки и события ввода. Проверить показанное состояние и число отправок через подмену сессии. Отдельно проверить потерю цели и отмену. Ориентир для тестовой среды — `tests/DeepSpaceSaga.Client.Tests/GameSessionNavigationTests.cs:15–29`.

- **AC-4.** `TutorialModesView` — По умолчанию выбрать обе составляющие. Для урока показать две цели подсветки без раскрытия меню.

**Общий сценарий.** Обычное нажатие согласует обе составляющие. В меню можно выбрать одну. В первом уроке видны оба частичных действия сразу, общая команда не пропускает учебные шаги.

Будущая проверка из корня DSS. Предел дерева процесса 300000 мс.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0055-us0007-tk0004/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:ArtifactsPath = "$run/build"
$env:UseArtifactsOutput = "true"
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -c Release --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
dotnet format src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.FlightOrders.cs src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.MatchVelocity.cs --report "$run/format-0"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
dotnet format tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Client.Tests/Ep0055Us0007Tk0004Tests.cs --report "$run/format-1"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
$dll = "$run/build/bin/DeepSpaceSaga.Client.Tests/release/DeepSpaceSaga.Client.Tests.dll"
$filter = 'FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0055Us0007Tk0004Tests.SingleAxisVersusBoth|FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0055Us0007Tk0004Tests.ResidualChanges|FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0055Us0007Tk0004Tests.NoDockOnCompletion|FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0055Us0007Tk0004Tests.TutorialModesView'
$proc = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test',$dll,'--filter',$filter,'--results-directory',$run,'--logger','trx;LogFileName=focused.trx')
if (-not $proc.WaitForExit(300000)) { $proc.Kill($true); $proc.WaitForExit(); throw 'Timeout 300000 ms' }
if ($proc.ExitCode -ne 0) { throw 'Tests failed' }
$trx = [xml](Get-Content -Raw -LiteralPath "$run/focused.trx")
if ([int]$trx.TestRun.ResultSummary.Counters.passed -ne 4) { throw 'Missing or skipped test' }
```

## Definition of Done

- Изменения ограничены файлами из Code context. Выполнены все шаги, сохранены границы API и инварианты.
- Для AC-1, AC-2, AC-3, AC-4 в пределах client зафиксированы ожидаемый и фактический результаты. Все именованные тесты обнаружены и прошли без пропусков.
- Сборка и проверка форматирования проходят. Исходные сбои воспроизведены и описаны отдельно, если они есть.
- Нет скрытых правок или открытых блокирующих решений. Приложены diff и путь к TRX. Проверка в игре оформляется отдельно владельцем.

## Self-containment check

Цель, исходные точки кода, разрешённые файлы, границы изменений и команды проверки перечислены выше. Входы предыдущих тикетов перечислены в зависимостях. При несовпадении базы сверить указанные символы и зафиксировать расхождение в Board.

## Исполнение

Действия контакта включают совместный режим по умолчанию и две отдельные оси. Учебный вариант оставляет два ручных шага. Остаток относительной скорости показан в м/с, автоматическая стыковка не вызывается.

Release DeepSpaceSaga.Client.Tests, dotnet format whitespace --folder --include (изменённые C#), git diff --check — PASS. Тесты NOT RUN до общего прогона US-0007. Игра — оператор.

Проверка истории на 05aa1a9dc9dee49d57e6e994db21aa63bb45b9d9 — PASS для 4 именованных методов. См. [реестр](../../Tickets.md). Игровая проверка открыта.
