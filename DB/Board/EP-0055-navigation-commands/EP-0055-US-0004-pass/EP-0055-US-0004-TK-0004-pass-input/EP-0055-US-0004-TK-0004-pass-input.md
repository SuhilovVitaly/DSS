---
epic: EP-0055-navigation-commands
story: EP-0055-US-0004-pass
ticket: EP-0055-US-0004-TK-0004-pass-input
title: "Показать Fly Through на карте и сохранить Ctrl+ЛКМ"
stage: implemented
layer: client
test_project: DeepSpaceSaga.Client.Tests
depends_on: [EP-0055-US-0004-TK-0003-pass-labels]
files_touched: 6
serves: [AC-1, AC-2, AC-3, AC-4]
created: 2026-12-14T16:13:12Z
previous_approval: workflow
revision: 5
approval: workflow
updated: 2026-12-17T08:47:24Z
---

# Показать Fly Through на карте и сохранить Ctrl+ЛКМ

## Why

[US-0004](../EP-0055-US-0004-pass.md) · [EP-0055](../../Documentation.md) · Входные тикеты — [EP-0055/US-0004/TK-0003](../EP-0055-US-0004-TK-0003-pass-labels/EP-0055-US-0004-TK-0003-pass-labels.md).

Как капитан, я выбираю Fly Through («Пролететь через точку») через Ctrl+ЛКМ. Я вижу траекторию на карте, включая предварительный отход для разворота. При выборе новой точки корабль перестраивает маршрут с текущей позиции. Такой же пролёт доступен через меню точки.

Переиспользовать обработчик пролёта для меню точки и Ctrl+ЛКМ. Журнал с координатами по умолчанию выбирает остановку.

## Decisions

Историческое утверждение US-0004 от 2026-12-14T15:37:49Z — «утверждаю».

В редакции D-5 использовать [раскладку US-0016](../../EP-0055-US-0016-panel/EP-0055-US-0016-panel.md#состав-панелей).

[Поручение D-4](../../Documentation.md#сокращение-команд) — сократить и оптимизировать команды.

2026-12-16T07:35:30Z · «Создай все без моего утверждения и дай мне результат как саммари сторис с пояснением того что в них». Поручение относится к подготовке полного плана. Индивидуального согласования содержания не было.

2026-12-17T08:47:24Z · D-5. «Давай переделаем эпик 55 по твоим рекомендациям. Обнови все сторисы и тикеты и проверь, что нужно изменить в эпике 56 с учетом новых команд.»

## Assumptions

Граница текущей истории. Fly Through — вариант завершения единого «Маршрута». Ctrl+ЛКМ отправляет один пролёт. Старый engine.orbit обслуживать через тот же расчёт участка, сохраняя прежние записи.

A-1. Регистрировать действие через общий обработчик карточки и использовать переводы Flight.*. Учитывать только принятые снимки. Схема данных приведена в [US-0001/TK-0001](../../EP-0055-US-0001-orders/EP-0055-US-0001-TK-0001-flight-dto/EP-0055-US-0001-TK-0001-flight-dto.md).

## Code context

Пути от корня DSS. Исходные ориентиры сверены по рабочему дереву при HEAD `cb376a7fd`. Новые файлы зависимостей должны появиться к началу тикета.

| File | Current state | Allowed change |
|---|---|---|
| `tests/DeepSpaceSaga.Client.Tests/GameSessionNavigationTests.cs` | Расширение при исполнении | Переиспользовать изолированную сессию навигации с начальной скоростью 0 для проверки отказа до отправки. |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.cs` | `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.cs:812` · Доступность и адресация действий | Сохранить Ctrl+ЛКМ и тот же адрес engine.orbit для свободной карты |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/NavigationTrajectoryProjector.cs` | `src/DeepSpaceSaga.Client/UI/Screens/GameSession/NavigationTrajectoryProjector.cs:100` · Проекция траектории на карту | Показать предварительный отход и ограниченный поворот |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.FlightOrders.cs` | Запланирован в `EP-0055-US-0001-TK-0005-card` | В «Маршруте» дать старому ID подпись Fly Through через ключ Flight.FlyThrough и подсказку о разгоне при нулевой скорости |
| `src/DeepSpaceSaga.Client/UI/Screens/Station/AuroraShopScreen.cs` | `src/DeepSpaceSaga.Client/UI/Screens/Station/AuroraShopScreen.cs:135` · Назначение курса в Aurora | Сохранить передачу мировых координат из журнала главы |
| `tests/DeepSpaceSaga.Client.Tests/Ep0055Us0004Tk0004Tests.cs` | Новый файл в этом тикете | Именованные тесты результата |

## Public API after the change

No API change. Изменения ограничены внутренней реализацией и тестами.

## Implementation steps

1. `GameSessionScreen.cs` — Сохранить Ctrl+ЛКМ и тот же адрес engine.orbit для свободной карты. Не посылать второй запрос при клике по панели.
2. `NavigationTrajectoryProjector.cs` — Показать предварительный отход и ограниченный поворот. Обрезать прогноз приказа у первого входа без ложного возврата.
3. `GameSessionScreen.FlightOrders.cs` — В «Маршруте» дать старому ID подпись Fly Through через ключ Flight.FlyThrough и подсказку о разгоне при нулевой скорости. При смене точки заменить прогноз.
4. `AuroraShopScreen.cs` — Сохранить передачу мировых координат из журнала главы. Использовать ту же индикацию курса через точку.
5. `Ep0055Us0004Tk0004Tests.cs` — Добавить проверки `CtrlClickSendsOrbit`, `RestNeedsSpeed`, `JournalUsesWorldPoint`.
6. В пределах перечисленных файлов выполнить проверку D-5. Переиспользовать обработчик пролёта для меню точки и Ctrl+ЛКМ. Журнал с координатами по умолчанию выбирает остановку. В Ep0055Us0004Tk0004Tests.cs добавить отдельный [Fact] PassEntryParityView.

## Out of scope

Не менять ID старого Orbit, не добавлять торможение. Не изменять файлы других слоёв и нормативные документы.

## Invariants

Клиент работает со снимками и командами сессии. Отрисовка не вызывает Engine и не раскрывает скрытые планы. Источник — `DB/Documentation/00-Process/CLAUDE.md:19–23`.

Существующий идентификатор engine.orbit остаётся совместимым. Он не превращается в новый облёт объекта.

## Tests

Целевые критерии истории для проверки своей части результата

- **AC-1.** Проверить прямой курс, точку сбоку и близкую точку за кормой. Сохраняются ограничения поворота и текущая скорость, включая участок предварительного отхода.
- **AC-2.** Пересечение допуска 100 м между двумя обновлениями засчитывается один раз. После прохода корабль продолжает движение без возврата и торможения.
- **AC-3.** Старый сохранённый приказ и курс из журнала Aurora продолжают вести к координатам. На нулевой скорости интерфейс явно сообщает, что нужен разгон, либо предлагает Go To.

Добавить отдельные методы [Fact] без параметров в `DeepSpaceSaga.Client.Tests.Ep0055Us0004Tk0004Tests`. В проверке без окна подать снимки и события ввода. Проверить показанное состояние и число отправок через подмену сессии. Отдельно проверить потерю цели и отмену. Ориентир для тестовой среды — `tests/DeepSpaceSaga.Client.Tests/GameSessionNavigationTests.cs:15–29`.

- **AC-4.** `PassEntryParityView` — Переиспользовать обработчик пролёта для меню точки и Ctrl+ЛКМ. Журнал с координатами по умолчанию выбирает остановку.

**Общий сценарий.** Ctrl+ЛКМ и «Пролететь» в меню точки дают одинаковый проход. Открытие меню не меняет курс. После пролёта нет скрытой остановки или перехода в облёт.

Будущая проверка из корня DSS. Предел дерева процесса 300000 мс.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0055-us0004-tk0004/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:ArtifactsPath = "$run/build"
$env:UseArtifactsOutput = "true"
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -c Release --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
dotnet format src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.cs src/DeepSpaceSaga.Client/UI/Screens/GameSession/NavigationTrajectoryProjector.cs src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.FlightOrders.cs src/DeepSpaceSaga.Client/UI/Screens/Station/AuroraShopScreen.cs --report "$run/format-0"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
dotnet format tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Client.Tests/Ep0055Us0004Tk0004Tests.cs --report "$run/format-1"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
$dll = "$run/build/bin/DeepSpaceSaga.Client.Tests/release/DeepSpaceSaga.Client.Tests.dll"
$filter = 'FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0055Us0004Tk0004Tests.CtrlClickSendsOrbit|FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0055Us0004Tk0004Tests.RestNeedsSpeed|FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0055Us0004Tk0004Tests.JournalUsesWorldPoint|FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0055Us0004Tk0004Tests.PassEntryParityView'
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

Пролёт из меню ПКМ и Ctrl+ЛКМ передаёт мировую координату через один обработчик. Прогноз заканчивается на входе. В журнале по D-5 формируется Route со StopAtEnd, поддержка этого режима движком следует в US-0005.

Release DeepSpaceSaga.Client.Tests, dotnet format whitespace --folder --include (изменённые C#), git diff --check — PASS. Тесты NOT RUN до общего прогона US-0004. Игра — оператор.

Проверка истории на a09370bbea19104021b57240b45b866d24270190 — PASS для 4 именованных методов. См. [реестр](../../Tickets.md). Игровая проверка открыта.
