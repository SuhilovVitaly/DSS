---
epic: EP-0055-navigation-commands
story: EP-0055-US-0009-intercept
ticket: EP-0055-US-0009-TK-0004-show-intercept
title: "Показать точку встречи, время и предел предсказания"
stage: implemented
layer: client
test_project: DeepSpaceSaga.Client.Tests
depends_on: [EP-0055-US-0009-TK-0003-labels]
files_touched: 7
serves: [AC-1, AC-2, AC-3, AC-4]
created: 2026-12-14T16:13:12Z
previous_approval: workflow
revision: 4
approval: workflow
updated: 2026-12-17T08:47:24Z
---

# Показать точку встречи, время и предел предсказания

## Why

[US-0009](../EP-0055-US-0009-intercept.md) · [EP-0055](../../Documentation.md) · Входные тикеты — [EP-0055/US-0009/TK-0003](../EP-0055-US-0009-TK-0003-labels/EP-0055-US-0009-TK-0003-labels.md).

Как капитан, я выбираю быстрый перехват и вижу, где и когда наши пути совпадут. Компьютер учитывает движение цели, собственный разгон и доступный поворот. После быстрого перехвата управление возвращается мне. Я вижу риск более раннего захвата.

В карточке быстрого режима показывать маркер, время и выход на скорости. Отдельно пометить возможный контакт до маркера только по публичным данным.

## Decisions

Историческое утверждение US-0009 от 2026-12-14T15:42:59Z — «утверждаю».

[Поручение D-4](../../Documentation.md#сокращение-команд) — сократить и оптимизировать команды.

2026-12-16T07:35:30Z · «Создай все без моего утверждения и дай мне результат как саммари сторис с пояснением того что в них». Поручение относится к подготовке полного плана. Индивидуального согласования содержания не было.

2026-12-17T08:47:24Z · D-5. «Давай переделаем эпик 55 по твоим рекомендациям. Обнови все сторисы и тикеты и проверь, что нужно изменить в эпике 56 с учетом новых команд.»

## Assumptions

Граница текущей истории. Перехват рассчитывает реальную встречу по наблюдаемой траектории. Убранная команда выхода за кормой ему не требуется.

A-1. Регистрировать действие через общий обработчик карточки и использовать переводы Flight.*. Учитывать только принятые снимки. Схема данных приведена в [US-0001/TK-0001](../../EP-0055-US-0001-orders/EP-0055-US-0001-TK-0001-flight-dto/EP-0055-US-0001-TK-0001-flight-dto.md).

## Code context

Пути от корня DSS. Исходные ориентиры сверены по рабочему дереву при HEAD `cb376a7fd`. Новые файлы зависимостей должны появиться к началу тикета.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.cs` | Расширение при исполнении | Выбор обнаруженной группы на карте, общий список действий контакта и правильное направление на наблюдаемую цель. |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.MatchVelocity.cs` | Расширение при исполнении | Выбор обнаруженной группы на карте, общий список действий контакта и правильное направление на наблюдаемую цель. |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.AlignTo.cs` | Расширение при исполнении | Выбор обнаруженной группы на карте, общий список действий контакта и правильное направление на наблюдаемую цель. |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.FlightOrders.cs` | Запланирован в `EP-0055-US-0001-TK-0005-card` | Подключить Intercept к списку действий, обработке ввода и карточке |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.Intercept.cs` | Новый файл в этом тикете | Показать точку и оставшееся время лишь при наличии решения |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/NavigationTrajectoryProjector.cs` | `src/DeepSpaceSaga.Client/UI/Screens/GameSession/NavigationTrajectoryProjector.cs:100` · Проекция траектории на карту | Получать время и позицию из MeetingPlan по наблюдаемому движению |
| `tests/DeepSpaceSaga.Client.Tests/Ep0055Us0009Tk0004Tests.cs` | Новый файл в этом тикете | Именованные тесты результата |

## Public API after the change

No API change. Изменения ограничены внутренней реализацией и тестами.

## Implementation steps

1. `GameSessionScreen.FlightOrders.cs` — Подключить Intercept к списку действий, обработке ввода и карточке. При отмене черновика оставить активный приказ и его прогноз.
2. `GameSessionScreen.Intercept.cs` — Показать точку и оставшееся время лишь при наличии решения. Убрать их после быстрого перехвата или потери цели. При неопределённости назвать предел расчёта отдельно от недостижимости.
3. `NavigationTrajectoryProjector.cs` — Получать время и позицию из MeetingPlan по наблюдаемому движению. Не использовать кормовую точку Approach.
4. `Ep0055Us0009Tk0004Tests.cs` — Добавить проверки `MarkerChangesOnTurn`, `HorizonReason`, `ContactLossClearsMarker`.
5. В пределах перечисленных файлов выполнить проверку D-5. В карточке быстрого режима показывать маркер, время и выход на скорости. Отдельно пометить возможный контакт до маркера только по публичным данным. В Ep0055Us0009Tk0004Tests.cs добавить отдельный [Fact] EarlierContactView.

## Out of scope

Не менять правила событий встречи и не включать конечное торможение в быстром режиме. Не изменять файлы других слоёв и нормативные документы.

## Invariants

Клиент работает со снимками и командами сессии. Отрисовка не вызывает Engine и не раскрывает скрытые планы. Источник — `DB/Documentation/00-Process/CLAUDE.md:19–23`.

Речь о навигационной встрече на карте. Правила возникновения боевой встречи остаются прежними.

## Tests

Целевые критерии истории для проверки своей части результата

- **AC-1.** На пересекающихся курсах карта показывает будущую точку встречи и оставшееся время. Из покоя корабль самостоятельно начинает разгон. Достижение старой позиции цели или позиции за её кормой не считается перехватом.
- **AC-2.** При первом сближении до 100 м включительно команда завершается один раз, даже если корабли успели сблизиться и разойтись между обновлениями симуляции. Корабль продолжает движение по достигнутому курсу без автоматического торможения, перехода в Follow или запроса Dock.
- **AC-3.** При смене наблюдаемого курса или скорости цели пересчитать маршрут и прогноз. Если за доступный горизонт встреча не найдена, сообщить об этом отдельно от доказанной невозможности перехвата и прекратить попытку. При потере наблюдения отменить приказ и убрать прогноз цели.

Добавить отдельные методы [Fact] без параметров в `DeepSpaceSaga.Client.Tests.Ep0055Us0009Tk0004Tests`. В проверке без окна подать снимки и события ввода. Проверить показанное состояние и число отправок через подмену сессии. Отдельно проверить потерю цели и отмену. Ориентир для тестовой среды — `tests/DeepSpaceSaga.Client.Tests/GameSessionNavigationTests.cs:15–29`.

- **AC-4.** `EarlierContactView` — В карточке быстрого режима показывать маркер, время и выход на скорости. Отдельно пометить возможный контакт до маркера только по публичным данным.

**Общий сценарий.** Быстрый перехват завершается на первом входе в 100 м без торможения. При угрозе захвата показать более раннюю возможную границу контакта по открытым данным. Подтверждённая встреча с пиратами прерывает приказ до фиксации успеха.

Будущая проверка из корня DSS. Предел дерева процесса 300000 мс.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0055-us0009-tk0004/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:ArtifactsPath = "$run/build"
$env:UseArtifactsOutput = "true"
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -c Release --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
dotnet format src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.FlightOrders.cs src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.Intercept.cs src/DeepSpaceSaga.Client/UI/Screens/GameSession/NavigationTrajectoryProjector.cs --report "$run/format-0"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
dotnet format tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Client.Tests/Ep0055Us0009Tk0004Tests.cs --report "$run/format-1"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
$dll = "$run/build/bin/DeepSpaceSaga.Client.Tests/release/DeepSpaceSaga.Client.Tests.dll"
$filter = 'FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0055Us0009Tk0004Tests.MarkerChangesOnTurn|FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0055Us0009Tk0004Tests.HorizonReason|FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0055Us0009Tk0004Tests.ContactLossClearsMarker|FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0055Us0009Tk0004Tests.EarlierContactView'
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

ПКМ по наблюдаемому контакту открывает действие быстрого перехвата. Клиент рисует принятую точку и время до прохода, отличает ранний риск захвата по наблюдаемым данным. Завершение и утрата контакта скрывают прогноз.

Release DeepSpaceSaga.Client.Tests, dotnet format whitespace --folder --include (изменённые C#), git diff --check — PASS. Тесты NOT RUN до общего прогона US-0009. Игра — оператор.

Проверка истории на a81b790b68c60e5cfad2d440fff413f48e9c046f — PASS для 4 именованных методов. См. [реестр](../../Tickets.md). Игровая проверка открыта.
