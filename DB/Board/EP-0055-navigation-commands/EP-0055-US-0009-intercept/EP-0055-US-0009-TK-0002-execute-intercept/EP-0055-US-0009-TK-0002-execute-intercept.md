---
epic: EP-0055-navigation-commands
story: EP-0055-US-0009-intercept
ticket: EP-0055-US-0009-TK-0002-execute-intercept
title: "Завершить встречу в момент первого входа в допуск"
stage: implemented
layer: engine
test_project: DeepSpaceSaga.Engine.Tests
depends_on: [EP-0055-US-0009-TK-0001-meeting-plan]
files_touched: 6
serves: [AC-1, AC-2, AC-3, AC-4]
created: 2026-12-14T16:13:12Z
previous_approval: workflow
revision: 4
approval: workflow
updated: 2026-12-17T08:47:24Z
---

# Завершить встречу в момент первого входа в допуск

## Why

[US-0009](../EP-0055-US-0009-intercept.md) · [EP-0055](../../Documentation.md) · Входные тикеты — [EP-0055/US-0009/TK-0001](../EP-0055-US-0009-TK-0001-meeting-plan/EP-0055-US-0009-TK-0001-meeting-plan.md).

Как капитан, я выбираю быстрый перехват и вижу, где и когда наши пути совпадут. Компьютер учитывает движение цели, собственный разгон и доступный поворот. После быстрого перехвата управление возвращается мне. Я вижу риск более раннего захвата.

Сначала разрешить обязательное событие мира. При захвате до 100 м не регистрировать успешный перехват и не тратить остаток шага повторно.

## Decisions

Историческое утверждение US-0009 от 2026-12-14T15:42:59Z — «утверждаю».

[Поручение D-4](../../Documentation.md#сокращение-команд) — сократить и оптимизировать команды.

2026-12-16T07:35:30Z · «Создай все без моего утверждения и дай мне результат как саммари сторис с пояснением того что в них». Поручение относится к подготовке полного плана. Индивидуального согласования содержания не было.

2026-12-17T08:47:24Z · D-5. «Давай переделаем эпик 55 по твоим рекомендациям. Обнови все сторисы и тикеты и проверь, что нужно изменить в эпике 56 с учетом новых команд.»

## Assumptions

Граница текущей истории. Перехват рассчитывает реальную встречу по наблюдаемой траектории. Убранная команда выхода за кормой ему не требуется.

A-1. Применять подтверждённую позу на времени движения и передавать причину через состояние приказа или штатную квитанцию. Схема данных приведена в [US-0001/TK-0001](../../EP-0055-US-0001-orders/EP-0055-US-0001-TK-0001-flight-dto/EP-0055-US-0001-TK-0001-flight-dto.md).

## Code context

Пути от корня DSS. Исходные ориентиры сверены по рабочему дереву при HEAD `cb376a7fd`. Новые файлы зависимостей должны появиться к началу тикета.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.cs` | Расширение при исполнении | На единой временной шкале использовать наблюдаемую пиратскую группу как цель и прервать приказ при захвате до публикации успеха, учитывая манёвр при дробном времени. |
| `src/DeepSpaceSaga.Engine/SimulationEngine.MapEvasion.cs` | Расширение при исполнении | На единой временной шкале использовать наблюдаемую пиратскую группу как цель и прервать приказ при захвате до публикации успеха, учитывая манёвр при дробном времени. |
| `src/DeepSpaceSaga.Engine/SimulationEngine.FlightOrders.cs` | Запланирован в `EP-0055-US-0001-TK-0003-orders` | Подключить Intercept к проверке, прерыванию и продвижению приказа |
| `src/DeepSpaceSaga.Engine/SimulationEngine.Intercept.cs` | Новый файл в этом тикете | Выполнить MeetingPlan из покоя и с хода |
| `src/DeepSpaceSaga.Engine/SimulationEngine.FlightSave.cs` | Запланирован в `EP-0055-US-0001-TK-0004-persist` | Сохранить опорное время, параметры поиска, текущую точку и прогресс |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0055Us0009Tk0002Tests.cs` | Новый файл в этом тикете | Именованные тесты результата |

## Public API after the change

No API change. Изменения ограничены внутренней реализацией и тестами.

## Implementation steps

1. `SimulationEngine.FlightOrders.cs` — Подключить Intercept к проверке, прерыванию и продвижению приказа. Сверять ID владельца и актуальность цели до каждого шага.
2. `SimulationEngine.Intercept.cs` — Выполнить MeetingPlan из покоя и с хода. Обновлять оценку только по наблюдаемым изменениям. При первом сближении до 100 м завершить один раз и пройти остаток без торможения. Запретить переходы в Dock и Follow. При утрате цели очистить координаты.
3. `SimulationEngine.FlightSave.cs` — Сохранить опорное время, параметры поиска, текущую точку и прогресс. Сверить загрузку непосредственно перед пересечением.
4. `Ep0055Us0009Tk0002Tests.cs` — Добавить проверки `CrossAndSeparate`, `ReplanOnTurn`, `LossOrHorizonStops`.
5. В пределах перечисленных файлов выполнить проверку D-5. Сначала разрешить обязательное событие мира. При захвате до 100 м не регистрировать успешный перехват и не тратить остаток шага повторно. В Ep0055Us0009Tk0002Tests.cs добавить отдельный [Fact] EarlierContactEngine.

## Out of scope

Не менять правила событий встречи и не включать конечное торможение в быстром режиме. Не изменять файлы других слоёв и нормативные документы.

## Invariants

Движок проверяет владельца, цель, модуль и ресурсы. Повторная доставка не повторяет эффект. Источник — `DB/Documentation/01-Requirements/EngineRequirements.md:50–66`.

Речь о навигационной встрече на карте. Правила возникновения боевой встречи остаются прежними.

## Tests

Целевые критерии истории для проверки своей части результата

- **AC-1.** На пересекающихся курсах карта показывает будущую точку встречи и оставшееся время. Из покоя корабль самостоятельно начинает разгон. Достижение старой позиции цели или позиции за её кормой не считается перехватом.
- **AC-2.** При первом сближении до 100 м включительно команда завершается один раз, даже если корабли успели сблизиться и разойтись между обновлениями симуляции. Корабль продолжает движение по достигнутому курсу без автоматического торможения, перехода в Follow или запроса Dock.
- **AC-3.** При смене наблюдаемого курса или скорости цели пересчитать маршрут и прогноз. Если за доступный горизонт встреча не найдена, сообщить об этом отдельно от доказанной невозможности перехвата и прекратить попытку. При потере наблюдения отменить приказ и убрать прогноз цели.

Добавить отдельные методы [Fact] без параметров в `DeepSpaceSaga.Engine.Tests.Ep0055Us0009Tk0002Tests`. Сравнить паузу, ×1 и ×100 в один момент движения. Сверить непрерывный проход с сохранением и продолжением. Проверить отсутствие двойного расхода, повторной доставки эффекта и новых управляющих импульсов отменённого приказа. Сохранить движение по инерции. Ориентир для тестовой среды — `tests/DeepSpaceSaga.Engine.Tests/EngineCommandTests.cs:197–244`.

- **AC-4.** `EarlierContactEngine` — Сначала разрешить обязательное событие мира. При захвате до 100 м не регистрировать успешный перехват и не тратить остаток шага повторно.

**Общий сценарий.** Быстрый перехват завершается на первом входе в 100 м без торможения. При угрозе захвата показать более раннюю возможную границу контакта по открытым данным. Подтверждённая встреча с пиратами прерывает приказ до фиксации успеха.

Будущая проверка из корня DSS. Предел дерева процесса 300000 мс.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0055-us0009-tk0002/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:ArtifactsPath = "$run/build"
$env:UseArtifactsOutput = "true"
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj -c Release --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
dotnet format src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Engine/SimulationEngine.FlightOrders.cs src/DeepSpaceSaga.Engine/SimulationEngine.Intercept.cs src/DeepSpaceSaga.Engine/SimulationEngine.FlightSave.cs --report "$run/format-0"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
dotnet format tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Engine.Tests/Ep0055Us0009Tk0002Tests.cs --report "$run/format-1"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
$dll = "$run/build/bin/DeepSpaceSaga.Engine.Tests/release/DeepSpaceSaga.Engine.Tests.dll"
$filter = 'FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0009Tk0002Tests.CrossAndSeparate|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0009Tk0002Tests.ReplanOnTurn|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0009Tk0002Tests.LossOrHorizonStops|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0009Tk0002Tests.EarlierContactEngine'
$proc = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test',$dll,'--filter',$filter,'--results-directory',$run,'--logger','trx;LogFileName=focused.trx')
if (-not $proc.WaitForExit(300000)) { $proc.Kill($true); $proc.WaitForExit(); throw 'Timeout 300000 ms' }
if ($proc.ExitCode -ne 0) { throw 'Tests failed' }
$trx = [xml](Get-Content -Raw -LiteralPath "$run/focused.trx")
if ([int]$trx.TestRun.ResultSummary.Counters.passed -ne 4) { throw 'Missing or skipped test' }
```

## Definition of Done

- Изменения ограничены файлами из Code context. Выполнены все шаги, сохранены границы API и инварианты.
- Для AC-1, AC-2, AC-3, AC-4 в пределах engine зафиксированы ожидаемый и фактический результаты. Все именованные тесты обнаружены и прошли без пропусков.
- Сборка и проверка форматирования проходят. Исходные сбои воспроизведены и описаны отдельно, если они есть.
- Нет скрытых правок или открытых блокирующих решений. Приложены diff и путь к TRX. Проверка в игре оформляется отдельно владельцем.

## Self-containment check

Цель, исходные точки кода, разрешённые файлы, границы изменений и команды проверки перечислены выше. Входы предыдущих тикетов перечислены в зависимостях. При несовпадении базы сверить указанные символы и зафиксировать расхождение в Board.

## Исполнение

К цели допускаются известные объекты и наблюдаемые группы в радиусе сенсора. Первое обязательное событие мира ограничивает шаг. Подтверждённый захват снимает приказ и прогноз, движение не применяется повторно. Сохранение валидирует связность маркера и времени.

Release DeepSpaceSaga.Engine.Tests, dotnet format whitespace --folder --include (изменённые C#), git diff --check — PASS. Тесты NOT RUN до общего прогона US-0009. Игра — оператор.

Проверка истории на a81b790b68c60e5cfad2d440fff413f48e9c046f — PASS для 4 именованных методов. См. [реестр](../../Tickets.md). Игровая проверка открыта.
