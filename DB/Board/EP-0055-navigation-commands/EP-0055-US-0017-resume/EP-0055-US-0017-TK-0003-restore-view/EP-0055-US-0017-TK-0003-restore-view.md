---
epic: EP-0055-navigation-commands
story: EP-0055-US-0017-resume
ticket: EP-0055-US-0017-TK-0003-restore-view
title: "Перестроить карту после смены сессии"
stage: implemented
layer: client
test_project: DeepSpaceSaga.Client.Tests
depends_on: [EP-0055-US-0017-TK-0002-compatibility]
files_touched: 10
serves: [AC-1, AC-2, AC-3, AC-4]
created: 2026-12-14T16:13:12Z
previous_approval: workflow
revision: 4
approval: workflow
updated: 2026-12-17T08:47:24Z
---

# Перестроить карту после смены сессии

## Why

[US-0017](../EP-0055-US-0017-resume.md) · [EP-0055](../../Documentation.md) · Входные тикеты — [EP-0055/US-0017/TK-0002](../EP-0055-US-0017-TK-0002-compatibility/EP-0055-US-0017-TK-0002-compatibility.md).

Как игрок, я сохраняю рейс в повороте, при торможении, на облёте или между точками и продолжаю его после загрузки. Ранее сохранённые команды сохраняют исходный смысл. Я не получаю повторных платежей и запросов. Прерванное задание ждёт моего решения.

Восстановить карточку паузы с назначением, пройденными точками и действиями продолжения и отмены. Перестроить прогноз из принятого снимка.

## Decisions

Историческое утверждение US-0017 от 2026-12-14T15:53:52Z — «утверждаю».

[Поручение D-4](../../Documentation.md#сокращение-команд) — сократить и оптимизировать команды.

2026-12-16T07:35:30Z · «Создай все без моего утверждения и дай мне результат как саммари сторис с пояснением того что в них». Поручение относится к подготовке полного плана. Индивидуального согласования содержания не было.

2026-12-17T08:47:24Z · D-5. «Давай переделаем эпик 55 по твоим рекомендациям. Обнови все сторисы и тикеты и проверь, что нужно изменить в эпике 56 с учетом новых команд.»

## Assumptions

Граница текущей истории. Сохранять единственный экземпляр маршрута для любой длины и целевой скорости для любого значения. Старый Approach дочитывать до завершения или явного прерывания, повторный запуск исключён.

A-1. Регистрировать действие через общий обработчик карточки и использовать переводы Flight.*. Учитывать только принятые снимки. Схема данных приведена в [US-0001/TK-0001](../../EP-0055-US-0001-orders/EP-0055-US-0001-TK-0001-flight-dto/EP-0055-US-0001-TK-0001-flight-dto.md).

## Code context

Пути от корня DSS. Исходные ориентиры сверены по рабочему дереву при HEAD `cb376a7fd`. Новые файлы зависимостей должны появиться к началу тикета.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.MapView.cs` | Расширение при исполнении | Для смены слота с тем же seed и более поздним временем нужен счётчик установки мира в снимке. Локализация прежнего Approach для чтения. |
| `src/DeepSpaceSaga.Contracts/AuthoritativeSnapshot.cs` | Расширение при исполнении | Для смены слота с тем же seed и более поздним временем нужен счётчик установки мира в снимке. Локализация прежнего Approach для чтения. |
| `src/DeepSpaceSaga.Engine/SimulationEngine.cs` | Расширение при исполнении | Для смены слота с тем же seed и более поздним временем нужен счётчик установки мира в снимке. Локализация прежнего Approach для чтения. |
| `src/DeepSpaceSaga.Client/Data/Locale/Russian.json` | Расширение при исполнении | Для смены слота с тем же seed и более поздним временем нужен счётчик установки мира в снимке. Локализация прежнего Approach для чтения. |
| `src/DeepSpaceSaga.Client/Data/Locale/English.json` | Расширение при исполнении | Для смены слота с тем же seed и более поздним временем нужен счётчик установки мира в снимке. Локализация прежнего Approach для чтения. |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.cs` | `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.cs:812` · Доступность и адресация действий | На первой публикации нового мира заменить источник карточки и маршрута, убрать старые указатели и ожидания |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.ManualAxes.cs` | `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.ManualAxes.cs:14` · Разбор клавиш и состояний осей | Очистить локальные клавиши и защёлку Shift без отправки отпусканий предыдущей сессии |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.FlightOrders.cs` | Запланирован в `EP-0055-US-0001-TK-0005-card` | Создать отображение из снимка |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/NavigationTrajectoryProjector.cs` | `src/DeepSpaceSaga.Client/UI/Screens/GameSession/NavigationTrajectoryProjector.cs:100` · Проекция траектории на карту | Сбросить кэш маршрута и восстановить прогноз только для доступных объектов и режимов |
| `tests/DeepSpaceSaga.Client.Tests/Ep0055Us0017Tk0003Tests.cs` | Новый файл в этом тикете | Именованные тесты результата |

## Public API after the change

No API change. Изменения ограничены внутренней реализацией и тестами.

## Implementation steps

1. `GameSessionScreen.cs` — На первой публикации нового мира заменить источник карточки и маршрута, убрать старые указатели и ожидания. Не обновлять работающую карту при отказе загрузки.
2. `GameSessionScreen.ManualAxes.cs` — Очистить локальные клавиши и защёлку Shift без отправки отпусканий предыдущей сессии.
3. `GameSessionScreen.FlightOrders.cs` — Создать отображение из снимка. Сохранить паузу и ожидание решения Dock, не инициировать ни один приказ автоматически. Для старого Orbit вывести Fly Through.
4. `NavigationTrajectoryProjector.cs` — Сбросить кэш маршрута и восстановить прогноз только для доступных объектов и режимов.
5. `Ep0055Us0017Tk0003Tests.cs` — Добавить проверки `NoHeldInputAfterLoad`, `PausedRouteWaits`, `PendingDialogNotSentAgain`.
6. В пределах перечисленных файлов выполнить проверку D-5. Восстановить карточку паузы с назначением, пройденными точками и действиями продолжения и отмены. Перестроить прогноз из принятого снимка. В Ep0055Us0017Tk0003Tests.cs добавить отдельный [Fact] RestoreOrderView.

### Состояние, восстанавливаемое после загрузки

| Команда | Что сохраняется |
|---|---|
| Set Speed | Текущая и заданная скорость, этап разгона или торможения |
| Align To | Цель и состояние разворота |
| Синхронизация | Цель, выбранные составляющие и состояние согласования |
| Старый Approach | Только восстановление прежнего маршрута, цели и прогресса. После завершения убрать из карточки |
| Intercept | Цель и параметры перехвата |
| Keep Distance | Цель, дистанция и состояние удержания |
| Follow | Ведущий, дистанция и состояние следования |
| Orbit Object | Центр, радиус, скорость и направление облёта |
| Auto Dock | Станция, этап сближения и состояние запроса |
| Маршрут | 1–16 слотов, ID объекта финиша, способ задания дальности, порядок, прогресс, фаза и пауза |
| Встреча или сближение | Цель, допуск, источник радиуса, остаток поиска, стадия согласования |
| Отход | Наблюдаемый противник, остаток попытки, сохранённая пауза маршрута |
| Общие параметры | Угол, вид и значение потолка, настройки темпа и уже обработанные события. Прогноз пересчитать |

## Out of scope

Не расширять правила записи временной боевой сессии. Не изменять файлы других слоёв и нормативные документы.

## Invariants

Клиент работает со снимками и командами сессии. Отрисовка не вызывает Engine и не раскрывает скрытые планы. Источник — `DB/Documentation/00-Process/CLAUDE.md:19–23`.

Сохранение нового приказа проверяется уже в истории команды. Здесь проверяется сквозная совместимость. Не менять правила сохранения временного боя.

## Tests

Целевые критерии истории для проверки своей части результата

- **AC-1.** Сравнить непрерывный проход и загрузку на границе и между шагами каждого семейства команд. В одинаковый момент игрового времени совпадают координаты, скорость, направление, данные из таблицы и фактические списания. Загрузка не вызывает скачка движения, повторного расхода топлива или повторной финансовой операции.
- **AC-2.** Загрузить прежние поддерживаемые форматы с доступными для них приказами. Старый Orbit продолжает курс к координатам. Загруженный Approach завершается однократно, без предложения повторного запуска. Отсутствующая цель отменяет зависимый режим с причиной, повреждённые данные не подменяют рабочую сессию.
- **AC-3.** При загрузке Auto Dock в ожидании решения сохранить текущий запрос без повторной отправки. Приостановленный маршрут остаётся на паузе до команды игрока. Проверить полёт после ручного вмешательства. Удержание клавиш и разгон по Shift не восстанавливаются.

Добавить отдельные методы [Fact] без параметров в `DeepSpaceSaga.Client.Tests.Ep0055Us0017Tk0003Tests`. В проверке без окна подать снимки и события ввода. Проверить показанное состояние и число отправок через подмену сессии. Отдельно проверить потерю цели и отмену. Ориентир для тестовой среды — `tests/DeepSpaceSaga.Client.Tests/GameSessionNavigationTests.cs:15–29`.

- **AC-4.** `RestoreOrderView` — Восстановить карточку паузы с назначением, пройденными точками и действиями продолжения и отмены. Перестроить прогноз из принятого снимка.

**Общий сценарий.** Сохранить игру в одноразовом сближении, отходе и перед передачей финальному действию. Восстановить способ задания радиуса, лимит, остаток горизонта и настройку паузы. Не повторять вход в зону, резерв, предупреждение или запрос.

Будущая проверка из корня DSS. Предел дерева процесса 300000 мс.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0055-us0017-tk0003/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:ArtifactsPath = "$run/build"
$env:UseArtifactsOutput = "true"
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -c Release --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
dotnet format src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.cs src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.ManualAxes.cs src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.FlightOrders.cs src/DeepSpaceSaga.Client/UI/Screens/GameSession/NavigationTrajectoryProjector.cs --report "$run/format-0"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
dotnet format tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Client.Tests/Ep0055Us0017Tk0003Tests.cs --report "$run/format-1"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
$dll = "$run/build/bin/DeepSpaceSaga.Client.Tests/release/DeepSpaceSaga.Client.Tests.dll"
$filter = 'FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0055Us0017Tk0003Tests.NoHeldInputAfterLoad|FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0055Us0017Tk0003Tests.PausedRouteWaits|FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0055Us0017Tk0003Tests.PendingDialogNotSentAgain|FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0055Us0017Tk0003Tests.RestoreOrderView'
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

Смена мира сбрасывает ввод и кэши даже при том же seed и более позднем времени. Карточка берёт из снимка паузу, ожидание порта или прежнее сближение без отправки команд.

Release DeepSpaceSaga.Client.Tests, dotnet format whitespace --folder --include (изменённые C#), git diff --check — PASS. Тесты NOT RUN до общего прогона US-0017. Игра — оператор.

Проверка истории на 225b1a1b6e30d68bb3369e60a2996a5963b6a115 — PASS для 4 именованных методов. См. [реестр](../../Tickets.md). Игровая проверка открыта.
