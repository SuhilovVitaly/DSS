---
epic: EP-0055-navigation-commands
story: EP-0055-US-0011-distance
ticket: EP-0055-US-0011-TK-0004-show-keepdistance
title: "Показать диапазон удержания без привязки к корме"
stage: implemented
layer: client
test_project: DeepSpaceSaga.Client.Tests
depends_on: [EP-0055-US-0011-TK-0003-labels]
files_touched: 8
serves: [AC-1, AC-2, AC-3, AC-4]
created: 2026-12-14T16:13:12Z
previous_approval: workflow
revision: 5
approval: workflow
updated: 2026-12-17T08:47:24Z
---

# Показать диапазон удержания без привязки к корме

## Why

[US-0011](../EP-0055-US-0011-distance.md) · [EP-0055](../../Documentation.md) · Входные тикеты — [EP-0055/US-0011/TK-0003](../EP-0055-US-0011-TK-0003-labels/EP-0055-US-0011-TK-0003-labels.md).

Как капитан, я выбираю «Сопровождение → Свободное» и нужную дальность. Корабль сокращает или увеличивает разрыв и затем удерживает его с любой удобной стороны. Прерывать режим после первого достижения дистанции не нужно. Я выбираю свободное положение в меню сопровождения.

В карточке сопровождения выбрать свободное положение, показать кольцо и текущую ошибку без ложного времени окончания.

## Decisions

Историческое утверждение US-0011 от 2026-12-14T15:45:21Z — «утверждаю».

В редакции D-5 использовать [раскладку US-0016](../../EP-0055-US-0016-panel/EP-0055-US-0016-panel.md#состав-панелей).

[Поручение D-4](../../Documentation.md#сокращение-команд) — сократить и оптимизировать команды.

2026-12-16T07:35:30Z · «Создай все без моего утверждения и дай мне результат как саммари сторис с пояснением того что в них». Поручение относится к подготовке полного плана. Индивидуального согласования содержания не было.

2026-12-17T08:47:24Z · D-5. «Давай переделаем эпик 55 по твоим рекомендациям. Обнови все сторисы и тикеты и проверь, что нужно изменить в эпике 56 с учетом новых команд.»

## Assumptions

Граница текущей истории. Удержание интервала само устраняет и слишком малую, и слишком большую дальность. Завершение коррекции оставляет удержание включённым. Разового отхода до порога нет.

A-1. Регистрировать действие через общий обработчик карточки и использовать переводы Flight.*. Учитывать только принятые снимки. Схема данных приведена в [US-0001/TK-0001](../../EP-0055-US-0001-orders/EP-0055-US-0001-TK-0001-flight-dto/EP-0055-US-0001-TK-0001-flight-dto.md).

## Code context

Пути от корня DSS. Исходные ориентиры сверены по рабочему дереву при HEAD `cb376a7fd`. Новые файлы зависимостей должны появиться к началу тикета.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.cs` | Расширение при исполнении | Показ кольца на карте, маршрутизация подменю и дробный ввод через общий редактор числа. |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.Intercept.cs` | Расширение при исполнении | Показ кольца на карте, маршрутизация подменю и дробный ввод через общий редактор числа. |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.MatchVelocity.cs` | Расширение при исполнении | Показ кольца на карте, маршрутизация подменю и дробный ввод через общий редактор числа. |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.CruiseLimit.cs` | Расширение при исполнении | Показ кольца на карте, маршрутизация подменю и дробный ввод через общий редактор числа. |
| `src/DeepSpaceSaga.Client/UI/KeyboardEdgeTracker.cs` | Расширение при исполнении | Показ кольца на карте, маршрутизация подменю и дробный ввод через общий редактор числа. |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.FlightOrders.cs` | Запланирован в `EP-0055-US-0001-TK-0005-card` | Подключить KeepDistance как удержание интервала в «Дистанции». Связать ввод и карточку с выбранным действием |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.KeepDistance.cs` | Новый файл в этом тикете | Добавить выбор расстояния, кольцо вокруг выбранного объекта, текущую ошибку и состояние коррекции |
| `tests/DeepSpaceSaga.Client.Tests/Ep0055Us0011Tk0004Tests.cs` | Новый файл в этом тикете | Именованные тесты результата |

## Public API after the change

No API change. Изменения ограничены внутренней реализацией и тестами.

## Implementation steps

1. `GameSessionScreen.FlightOrders.cs` — Подключить KeepDistance как удержание интервала в «Дистанции». Связать ввод и карточку с выбранным действием. При отмене черновика оставить активный приказ и его прогноз.
2. `GameSessionScreen.KeepDistance.cs` — Добавить выбор расстояния, кольцо вокруг выбранного объекта, текущую ошибку и состояние коррекции. Не вращать точку назначения при повороте центра на месте. При смене выделения сохранять привязку приказа.
3. `Ep0055Us0011Tk0004Tests.cs` — Добавить проверки `RangeBand`, `ActiveAfterEntry`, `TargetLockAndError`.
4. В пределах перечисленных файлов выполнить проверку D-5. В карточке сопровождения выбрать свободное положение, показать кольцо и текущую ошибку без ложного времени окончания. В Ep0055Us0011Tk0004Tests.cs добавить отдельный [Fact] FreePositionView.

## Out of scope

Не назначать обязательную сторону или позицию за кормой. Не изменять файлы других слоёв и нормативные документы.

## Invariants

Клиент работает со снимками и командами сессии. Отрисовка не вызывает Engine и не раскрывает скрытые планы. Источник — `DB/Documentation/00-Process/CLAUDE.md:19–23`.

Дальность измеряется между центрами объектов. Сторона относительно курса цели свободна. Расход топлива подчиняется действующим правилам.

Допустимое отклонение — 5% заданной дистанции, минимум 100 м. Коррекция начинается, когда абсолютная ошибка превышает допуск, и завершается, когда ошибка уменьшается до половины допуска. Для 5 км эти пороги равны 250 и 125 м соответственно.

## Tests

Целевые критерии истории для проверки своей части результата

- **AC-1.** При заданных 5 км проверить старт в 2 и 8 км. В обоих случаях корабль входит в диапазон 4,75–5,25 км и удерживает его на контрольной траектории минимум 60 физических секунд без постоянного переключения разгона и торможения. После проверки режим продолжает работать.
- **AC-2.** При плавном смещении цели корабль корректирует курс и скорость. Выход за корму не обязателен. Разворот цели на месте не вынуждает корабль обходить её.
- **AC-3.** При невозможности удержания показаны ошибка дистанции и причина завершения. Смена выделения не меняет цель. Отмена или потеря цели немедленно прекращает дальнейшие коррекции.

Добавить отдельные методы [Fact] без параметров в `DeepSpaceSaga.Client.Tests.Ep0055Us0011Tk0004Tests`. В проверке без окна подать снимки и события ввода. Проверить показанное состояние и число отправок через подмену сессии. Отдельно проверить потерю цели и отмену. Ориентир для тестовой среды — `tests/DeepSpaceSaga.Client.Tests/GameSessionNavigationTests.cs:15–29`.

- **AC-4.** `FreePositionView` — В карточке сопровождения выбрать свободное положение, показать кольцо и текущую ошибку без ложного времени окончания.

**Общий сценарий.** В «Сопровождении» выбрать «Свободное». После выхода на дистанцию режим остаётся активным, в отличие от одноразового сближения. Поворот цели на месте не навязывает обход.

Будущая проверка из корня DSS. Предел дерева процесса 300000 мс.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0055-us0011-tk0004/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:ArtifactsPath = "$run/build"
$env:UseArtifactsOutput = "true"
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -c Release --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
dotnet format src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.FlightOrders.cs src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.KeepDistance.cs --report "$run/format-0"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
dotnet format tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Client.Tests/Ep0055Us0011Tk0004Tests.cs --report "$run/format-1"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
$dll = "$run/build/bin/DeepSpaceSaga.Client.Tests/release/DeepSpaceSaga.Client.Tests.dll"
$filter = 'FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0055Us0011Tk0004Tests.RangeBand|FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0055Us0011Tk0004Tests.ActiveAfterEntry|FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0055Us0011Tk0004Tests.TargetLockAndError|FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0055Us0011Tk0004Tests.FreePositionView'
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

Подменю сопровождения открывает ввод с десятичной точкой или запятой. Границы диапазона строятся по ID приказа, при потере цели скрываются.

Release DeepSpaceSaga.Client.Tests, dotnet format whitespace --folder --include (изменённые C#), git diff --check — PASS. Тесты NOT RUN до общего прогона US-0011. Игра — оператор.

Проверка истории на 42ea0f851b26f95fc648e9dde022975c3cf856df — PASS для 4 именованных методов. См. [реестр](../../Tickets.md). Игровая проверка открыта.
