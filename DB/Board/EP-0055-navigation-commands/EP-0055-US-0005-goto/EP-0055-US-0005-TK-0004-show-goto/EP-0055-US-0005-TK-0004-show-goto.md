---
epic: EP-0055-navigation-commands
story: EP-0055-US-0005-goto
ticket: EP-0055-US-0005-TK-0004-show-goto
title: "Предупредить о повторном заходе до отправки Go To"
stage: implemented
layer: client
test_project: DeepSpaceSaga.Client.Tests
depends_on: [EP-0055-US-0005-TK-0003-labels]
files_touched: 5
serves: [AC-1, AC-2, AC-3, AC-4]
created: 2026-12-14T16:13:12Z
previous_approval: workflow
revision: 5
approval: workflow
updated: 2026-12-17T08:47:24Z
---

# Предупредить о повторном заходе до отправки Go To

## Why

[US-0005](../EP-0055-US-0005-goto.md) · [EP-0055](../../Documentation.md) · Входные тикеты — [EP-0055/US-0005/TK-0003](../EP-0055-US-0005-TK-0003-labels/EP-0055-US-0005-TK-0003-labels.md).

Как капитан, я выбираю точку и режим Go To. Компьютер трогается с места, выходит на курс и начинает торможение с учётом оставшегося пути. По прибытии корабль остаётся в выбранной точке. Для одной точки мне не нужно открывать список.

Открывать одноточечный черновик без редактора списка. Показать нулевую конечную скорость и возможный повторный заход.

## Decisions

Историческое утверждение US-0005 от 2026-12-14T15:38:40Z — «утверждаю».

В редакции D-5 использовать [раскладку US-0016](../../EP-0055-US-0016-panel/EP-0055-US-0016-panel.md#состав-панелей).

[Поручение D-4](../../Documentation.md#сокращение-команд) — сократить и оптимизировать команды.

2026-12-16T07:35:30Z · «Создай все без моего утверждения и дай мне результат как саммари сторис с пояснением того что в них». Поручение относится к подготовке полного плана. Индивидуального согласования содержания не было.

2026-12-17T08:47:24Z · D-5. «Давай переделаем эпик 55 по твоим рекомендациям. Обнови все сторисы и тикеты и проверь, что нужно изменить в эпике 56 с учетом новых команд.»

## Assumptions

Граница текущей истории. Go To — один участок «Маршрута» с остановкой. Повторно использовать этот же финиш на последней точке длинного пути и для назначения из журнала. Самостоятельную команду GoTo не регистрировать.

A-1. Регистрировать действие через общий обработчик карточки и использовать переводы Flight.*. Учитывать только принятые снимки. Схема данных приведена в [US-0001/TK-0001](../../EP-0055-US-0001-orders/EP-0055-US-0001-TK-0001-flight-dto/EP-0055-US-0001-TK-0001-flight-dto.md).

## Code context

Пути от корня DSS. Исходные ориентиры сверены по рабочему дереву при HEAD `cb376a7fd`. Новые файлы зависимостей должны появиться к началу тикета.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.cs` | Расширение при исполнении | Отрисовка траектории в координатах карты, захват показанной позы и отмена черновика клавишей Escape. |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.FlightOrders.cs` | Запланирован в `EP-0055-US-0001-TK-0005-card` | Подключить остановку в точке как основной режим «Маршрута». Связать ввод и карточку с выбранным действием |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.GoTo.cs` | Новый файл в этом тикете | Зафиксировать координаты щелчка, пометить неподвижную цель, показать нулевую конечную скорость, необходимость повторного захода или отказ |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/NavigationTrajectoryProjector.cs` | `src/DeepSpaceSaga.Client/UI/Screens/GameSession/NavigationTrajectoryProjector.cs:100` · Проекция траектории на карту | Строить предварительный и текущий заход через ArrivalPlan с одинаковыми параметрами |
| `tests/DeepSpaceSaga.Client.Tests/Ep0055Us0005Tk0004Tests.cs` | Новый файл в этом тикете | Именованные тесты результата |

## Public API after the change

No API change. Изменения ограничены внутренней реализацией и тестами.

## Implementation steps

1. `GameSessionScreen.FlightOrders.cs` — Подключить остановку в точке как основной режим «Маршрута». Связать ввод и карточку с выбранным действием. При отмене черновика оставить активный приказ и его прогноз.
2. `GameSessionScreen.GoTo.cs` — Зафиксировать координаты щелчка, пометить неподвижную цель, показать нулевую конечную скорость, необходимость повторного захода или отказ. Показывать потерю тяги отдельно от прибытия.
3. `NavigationTrajectoryProjector.cs` — Строить предварительный и текущий заход через ArrivalPlan с одинаковыми параметрами.
4. `Ep0055Us0005Tk0004Tests.cs` — Добавить проверки `ObjectPointIsFrozen`, `PreviewGoAround`, `RefusalLeavesDraft`.
5. В пределах перечисленных файлов выполнить проверку D-5. Открывать одноточечный черновик без редактора списка. Показать нулевую конечную скорость и возможный повторный заход. В Ep0055Us0005Tk0004Tests.cs добавить отдельный [Fact] ExplicitCentreView.

## Out of scope

Не сопровождать объект после фиксации координат. Не изменять файлы других слоёв и нормативные документы.

## Invariants

Клиент работает со снимками и командами сессии. Отрисовка не вызывает Engine и не раскрывает скрытые планы. Источник — `DB/Documentation/00-Process/CLAUDE.md:19–23`.

Цель фиксирована в мировых координатах. Щелчок по движущемуся объекту в этом режиме фиксирует показанную точку с явной пометкой.

При ручном вмешательстве управление возвращается пилоту, маршрут сохраняется на паузе.

## Tests

Целевые критерии истории для проверки своей части результата

- **AC-1.** Из покоя и с хода достичь точки в пределах 100 м с нулевой скоростью. Спустя ещё минуту движения корабль остаётся там. Позицию нельзя исправлять переносом в конце.
- **AC-2.** Если прямой тормозной путь слишком длинный, до подтверждения показать допустимый повторный заход или явный отказ. Пролёт с ненулевой скоростью не засчитывается.
- **AC-3.** Сравнить результат на базовом двигателе и шаттле. При исчерпании топлива действует штатное прерывание, приказ не получает ложный успех.

Добавить отдельные методы [Fact] без параметров в `DeepSpaceSaga.Client.Tests.Ep0055Us0005Tk0004Tests`. В проверке без окна подать снимки и события ввода. Проверить показанное состояние и число отправок через подмену сессии. Отдельно проверить потерю цели и отмену. Ориентир для тестовой среды — `tests/DeepSpaceSaga.Client.Tests/GameSessionNavigationTests.cs:15–29`.

- **AC-4.** `ExplicitCentreView` — Открывать одноточечный черновик без редактора списка. Показать нулевую конечную скорость и возможный повторный заход.

**Общий сценарий.** На пустой карте «Лететь сюда» сразу создаёт одноточечный черновик с остановкой без открытия списка точек. Для явного центра нет подмены радиусом взаимодействия.

Будущая проверка из корня DSS. Предел дерева процесса 300000 мс.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0055-us0005-tk0004/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:ArtifactsPath = "$run/build"
$env:UseArtifactsOutput = "true"
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -c Release --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
dotnet format src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.FlightOrders.cs src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.GoTo.cs src/DeepSpaceSaga.Client/UI/Screens/GameSession/NavigationTrajectoryProjector.cs --report "$run/format-0"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
dotnet format tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Client.Tests/Ep0055Us0005Tk0004Tests.cs --report "$run/format-1"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
$dll = "$run/build/bin/DeepSpaceSaga.Client.Tests/release/DeepSpaceSaga.Client.Tests.dll"
$filter = 'FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0055Us0005Tk0004Tests.ObjectPointIsFrozen|FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0055Us0005Tk0004Tests.PreviewGoAround|FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0055Us0005Tk0004Tests.RefusalLeavesDraft|FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0055Us0005Tk0004Tests.ExplicitCentreView'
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

Одноточечный черновик и подтверждённый заход используют ArrivalPlan. При выборе центра фиксируется показанная позиция, отмена оставляет текущий приказ, отказ оставляет черновик.

Release DeepSpaceSaga.Client.Tests, dotnet format whitespace --folder --include (изменённые C#), git diff --check — PASS. Тесты NOT RUN до общего прогона US-0005. Игра — оператор.

Проверка истории на 01aa7f28d586d65e90bf47dc83ff97b4b856ce0e — PASS для 4 именованных методов. См. [реестр](../../Tickets.md). Игровая проверка открыта.
