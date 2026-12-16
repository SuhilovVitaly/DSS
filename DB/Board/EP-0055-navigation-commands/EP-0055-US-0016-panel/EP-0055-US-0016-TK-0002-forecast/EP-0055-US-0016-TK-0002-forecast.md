---
epic: EP-0055-navigation-commands
story: EP-0055-US-0016-panel
ticket: EP-0055-US-0016-TK-0002-forecast
title: "Сопоставить прогноз до и после подтверждения"
stage: draft
layer: client
test_project: DeepSpaceSaga.Client.Tests
depends_on: [EP-0055-US-0016-TK-0001-layout]
files_touched: 4
serves: [AC-2, AC-3, AC-4]
created: 2026-12-14T16:13:12Z
previous_approval: workflow
revision: 3
---

# Сопоставить прогноз до и после подтверждения

## Why

[История US-0016](../EP-0055-US-0016-panel.md) · [Эпик EP-0055](../../Documentation.md) · Требуются [US-0016/TK-0001](../../EP-0055-US-0016-panel/EP-0055-US-0016-TK-0001-layout/EP-0055-US-0016-TK-0001-layout.md).

Как капитан, я нахожу доступные команды по выбранной точке, объекту или станции. До подтверждения вижу траекторию, итоговую скорость или режим удержания, а для недоступного действия — причину. На экране можно сразу отменить приказ.

Проверять ввод, видимое состояние и отправляемые параметры. Выделенная часть критерия относится к слою `client`.

## Decisions

Утверждение US-0016 от 2026-12-14T15:52:53Z — «утверждаю».

D-2. 2026-12-16T06:55:35Z · Уточнение пользователя «сократи.» к предложению сократить 25 элементов до 15. Изменена группировка действий. Состав и порядок историй сохранены.

Утверждение выше относится к предыдущей редакции. [Поручение D-4](../../Documentation.md#сокращение-команд) — сократить и оптимизировать команды.

## Assumptions

Граница текущей истории. Только 13 постоянных элементов. Удалённые команды исключены также из контекстного меню, клавиш, карточек и вложенных режимов. Старое исполнение показывать только при восстановлении.

A-1. Регистрировать действие через общий обработчик карточки и использовать переводы Flight.*. Учитывать только принятые снимки. Схема данных приведена в [US-0001/TK-0001](../../EP-0055-US-0001-orders/EP-0055-US-0001-TK-0001-flight-dto/EP-0055-US-0001-TK-0001-flight-dto.md).

## Code context

Пути от корня DSS. Исходные ориентиры сверены по рабочему дереву при HEAD `cb376a7fd`. Новые файлы зависимостей должны появиться к началу тикета.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/NavigationTrajectoryProjector.cs` | `src/DeepSpaceSaga.Client/UI/Screens/GameSession/NavigationTrajectoryProjector.cs:100` · Проекция траектории на карту | Использовать те же функции Motion для всех участков |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.FlightOrders.cs` | Запланирован в `EP-0055-US-0001-TK-0005-card` | Развести прогноз черновика и подтверждённого приказа |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.MapView.cs` | `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.MapView.cs:14` · Состояние карты | Проецировать точку встречи, радиус и номера точек после изменения масштаба |
| `tests/DeepSpaceSaga.Client.Tests/Ep0055Us0016Tk0002Tests.cs` | Новый файл в этом тикете | Именованные тесты результата |

## Public API after the change

No API change. Изменения ограничены внутренней реализацией и тестами.

## Implementation steps

1. `NavigationTrajectoryProjector.cs` — Использовать те же функции Motion для всех участков. Сравнить опорные точки со снимками исполнения от согласованного начального состояния. Ключ пересчёта включает мир, параметры, наблюдаемое движение и фазу. Прерывать линию на последней известной позе. Эталонные точки брать из детерминированных данных проверок Engine, без прямой ссылки Client на Engine.
2. `GameSessionScreen.FlightOrders.cs` — Развести прогноз черновика и подтверждённого приказа. В PreviewEqualsExecution проверить переключения внутри «Курса на точку», «Следования» и «Дистанции» с разными условиями завершения. Показывать время только для известного конечного результата, не подставлять ноль для удержания. Удалять устаревший маркер при потере наблюдения.
3. `GameSessionScreen.MapView.cs` — Проецировать точку встречи, радиус и номера точек после изменения масштаба. Очищать данные прошлой сессии. В TargetChangeInvalidates сравнить число пересчётов и время для 1 и 16 точек. Повторить отрисовку без изменения входов, затем изменить наблюдаемое движение цели. Масштаб меняет только проекцию.
4. `Ep0055Us0016Tk0002Tests.cs` — Добавить проверки `PreviewEqualsExecution`, `TargetChangeInvalidates`, `UnknownFutureStops`.

### Состав панелей

| Панель | Основные элементы слева направо |
|---|---|
| Навигация · 6 | Маршрут · Перехват · Следование · Дистанция · Орбита · Стыковка |
| Маневрирование · 4 | Взять курс · Синхронизация · Влево · Вправо |
| Двигатель · 3 | Замедлить · Ускорить · Задать скорость |

Всего 13 основных элементов. Режимы раскрываются внутри выбранного элемента. В карточке видны конкретный результат и условия завершения выбранного режима. Переключение режима обновляет черновик и прогноз. До подтверждения текущий приказ сохраняется.

| Элемент | Режимы и действия |
|---|---|
| Маршрут | 1–16 точек. По умолчанию остановка в конце (Go To). Другой финиш — пролёт (Fly Through). Ctrl+ЛКМ сразу задаёт один пролёт. |
| Перехват | Intercept, выход в точку встречи без торможения. |
| Следование | Follow занимает и удерживает место за целью. |
| Дистанция | Keep Distance поддерживает заданный интервал с любой стороны. |
| Орбита | Orbit Object с радиусом и стороной облёта. Старый идентификатор engine.orbit остаётся у Fly Through. |
| Стыковка | Dock и Auto Dock. До первого успешного ручного Dock на «Авроре» объяснить блокировку автоматики. В дальнейшем предлагать Auto Dock и сохранять ручной выбор. Условия порта принимает игрок. |
| Взять курс | Align To направляет на объект или точку один раз. |
| Синхронизация | Полная (Match Velocity), только скорость (Speed Synchronization), только направление (Direction Synchronization). Во время первого урока «Авроры» раскрыть оба частичных действия сразу и подсвечивать их по порядку. |
| Влево и Вправо | Короткое нажатие даёт один Turn Left Step или Turn Right Step. Удержание поворачивает в выбранную сторону до отпускания. Сохранить совместимость с Turn Left Until Cancel и Turn Right Until Cancel. |
| Замедлить и Ускорить | Ручные Brake и Accelerate. Завершение ввода фиксирует достигнутую скорость. |
| Задать скорость | Один регулятор Set Speed с вводом в м/с и отметками 0, 25, 50, 75 и 100%. Отметка 0 сразу задаёт остановку. |

Maintain Course и Maintain Speed доступны при завершении соответствующего ввода и для активной оси в карточке. Освобождение одной оси сохраняет независимую команду другой. Для одного жеста исключить одновременный шаг и запуск непрерывного поворота. Сохранить клавиатурные удержания, Shift и защиту от запоздалого отпускания. Смена выделения не меняет цель выполняемого приказа. Отмена в карточке сохраняет достигнутое движение, Stop запускает торможение. Отстыковка остаётся на станции.

Карточка активной команды на карте показывает название, цель и этап выполнения. Для подходящих режимов видны текущая и заданная дистанции, скорость корабля и относительная скорость. Доступны действия «Изменить» для настраиваемых параметров и «Отменить» для выполняемого приказа.

## Out of scope

Не добавлять Stations List, новые виды команд или скрытые сведения NPC. Не изменять файлы других слоёв и нормативные документы.

## Invariants

Клиент работает со снимками и командами сессии. Отрисовка не вызывает Engine и не раскрывает скрытые планы. Источник — `DB/Documentation/00-Process/CLAUDE.md:19–23`.

Каждая ранняя история должна предоставлять доступ к своему действию сразу. Здесь проверяется общий выбор и согласованность интерфейса. Новый экран Stations List не входит.

## Tests

Целевые критерии истории для проверки своей части результата

- **AC-2.** До подтверждения видна прогнозируемая траектория, после него — траектория выполняемого приказа. После смены цели, масштаба и загрузки мира не видны старый прогноз, скрытые объекты или неизвестные манёвры NPC. При неизменных наблюдаемых условиях контрольные точки прогноза совпадают с исполнением в пределах допусков. Для 1 и 16 точек повторная отрисовка без изменения входов не запускает расчёт пути заново.
- **AC-3.** Различить расчётную встречу, удержание дальности и позицию за ведущим. Для неизвестного срока и режима без конца не выводить ложное время прибытия. Проверить все 13 элементов и вложенные режимы.
- **AC-4.** Проверить 13 основных элементов (6 + 4 + 3), доступность всех оставшихся режимов и карточку активного приказа. Во всех точках входа исключить повторный запуск Approach, отход до порога и дубли остановки и маршрута. В уроке «Авроры» обе частичные синхронизации видны без дополнительного раскрытия. Проверить ручной Dock до разблокировки и оба режима после неё. Один жест вызывает только выбранное действие. Для перехвата показать маркер встречи, для облёта и удержания дистанции — заданный радиус, для маршрута — нумерацию точек. Показать время прибытия, если оно известно, и причину недоступности заблокированной команды.

Добавить отдельные методы [Fact] без параметров в `DeepSpaceSaga.Client.Tests.Ep0055Us0016Tk0002Tests`. В проверке без окна подать снимки и события ввода. Проверить показанное состояние и число отправок через подмену сессии. Отдельно проверить потерю цели и отмену. Ориентир для тестовой среды — `tests/DeepSpaceSaga.Client.Tests/GameSessionNavigationTests.cs:15–29`.

Будущая проверка в отдельной сессии PowerShell 7 из корня DSS. При планировании не запускалась.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0055-us0016-tk0002/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:ArtifactsPath = "$run/build"
$env:UseArtifactsOutput = "true"
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -c Release --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
dotnet format src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Client/UI/Screens/GameSession/NavigationTrajectoryProjector.cs src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.FlightOrders.cs src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.MapView.cs --report "$run/format-0"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
dotnet format tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Client.Tests/Ep0055Us0016Tk0002Tests.cs --report "$run/format-1"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
$dll = "$run/build/bin/DeepSpaceSaga.Client.Tests/release/DeepSpaceSaga.Client.Tests.dll"
$filter = 'FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0055Us0016Tk0002Tests.PreviewEqualsExecution|FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0055Us0016Tk0002Tests.TargetChangeInvalidates|FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0055Us0016Tk0002Tests.UnknownFutureStops'
$proc = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test',$dll,'--filter',$filter,'--results-directory',$run,'--logger','trx;LogFileName=focused.trx')
if (-not $proc.WaitForExit(300000)) { $proc.Kill($true); $proc.WaitForExit(); throw 'Timeout 300000 ms' }
if ($proc.ExitCode -ne 0) { throw 'Tests failed' }
$trx = [xml](Get-Content -Raw -LiteralPath "$run/focused.trx")
if ([int]$trx.TestRun.ResultSummary.Counters.passed -ne 3) { throw 'Missing or skipped test' }
```

## Definition of Done

- Изменения ограничены файлами из Code context. Выполнены все шаги, сохранены границы API и инварианты.
- Для AC-2, AC-3, AC-4 в пределах client зафиксированы ожидаемый и фактический результаты. Все именованные тесты обнаружены и прошли без пропусков.
- Сборка и проверка форматирования проходят. Исходные сбои воспроизведены и описаны отдельно, если они есть.
- Нет скрытых правок или открытых блокирующих решений. Приложены diff и путь к TRX. Проверка в игре оформляется отдельно владельцем.

## Self-containment check

Цель, исходные точки кода, разрешённые файлы, границы изменений и команды проверки перечислены выше. Входы предыдущих тикетов перечислены в зависимостях. При несовпадении базы сверить указанные символы и зафиксировать расхождение в Board.
