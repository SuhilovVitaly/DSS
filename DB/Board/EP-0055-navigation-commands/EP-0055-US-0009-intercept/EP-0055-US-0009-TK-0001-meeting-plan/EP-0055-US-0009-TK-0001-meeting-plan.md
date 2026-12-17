---
epic: EP-0055-navigation-commands
story: EP-0055-US-0009-intercept
ticket: EP-0055-US-0009-TK-0001-meeting-plan
title: "Найти одновременное сближение на встречных траекториях"
stage: implemented
layer: motion
test_project: DeepSpaceSaga.Motion.Tests
depends_on: [EP-0055-US-0005-TK-0004-show-goto, EP-0055-US-0023-TK-0004-view]
files_touched: 2
serves: [AC-1, AC-2, AC-3, AC-4]
created: 2026-12-14T16:13:12Z
previous_approval: workflow
revision: 4
approval: workflow
updated: 2026-12-17T08:47:24Z
---

# Найти одновременное сближение на встречных траекториях

## Why

[US-0009](../EP-0055-US-0009-intercept.md) · [EP-0055](../../Documentation.md) · Входные тикеты — [EP-0055/US-0005/TK-0004](../../EP-0055-US-0005-goto/EP-0055-US-0005-TK-0004-show-goto/EP-0055-US-0005-TK-0004-show-goto.md), [EP-0055/US-0023/TK-0004](../../EP-0055-US-0023-cruise-limit/EP-0055-US-0023-TK-0004-view/EP-0055-US-0023-TK-0004-view.md).

Как капитан, я выбираю быстрый перехват и вижу, где и когда наши пути совпадут. Компьютер учитывает движение цели, собственный разгон и доступный поворот. После быстрого перехвата управление возвращается мне. Я вижу риск более раннего захвата.

Возвращать ближайший вход на относительной траектории, отдельно от прогноза согласованного подхода. Проверить раннюю границу известной опасности.

## Decisions

Историческое утверждение US-0009 от 2026-12-14T15:42:59Z — «утверждаю».

[Поручение D-4](../../Documentation.md#сокращение-команд) — сократить и оптимизировать команды.

2026-12-16T07:35:30Z · «Создай все без моего утверждения и дай мне результат как саммари сторис с пояснением того что в них». Поручение относится к подготовке полного плана. Индивидуального согласования содержания не было.

2026-12-17T08:47:24Z · D-5. «Давай переделаем эпик 55 по твоим рекомендациям. Обнови все сторисы и тикеты и проверь, что нужно изменить в эпике 56 с учетом новых команд.»

## Assumptions

Граница текущей истории. Перехват рассчитывает реальную встречу по наблюдаемой траектории. Убранная команда выхода за кормой ему не требуется.

A-1. Горизонт прогноза передаётся как ограничение расчёта, исчерпание даёт отдельную причину. Для недостижимости требуется проверяемая оценка, например удаление по лучу быстрее максимума. Схема данных приведена в [US-0001/TK-0001](../../EP-0055-US-0001-orders/EP-0055-US-0001-TK-0001-flight-dto/EP-0055-US-0001-TK-0001-flight-dto.md).

## Code context

Пути от корня DSS. Исходные ориентиры сверены по рабочему дереву при HEAD `cb376a7fd`. Новые файлы зависимостей должны появиться к началу тикета.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Motion/MeetingPlan.cs` | Новый файл в этом тикете | Взять LineInterceptMath.Seconds только как начальную оценку при равномерном движении |
| `tests/DeepSpaceSaga.Motion.Tests/Ep0055Us0009Tk0001Tests.cs` | Новый файл в этом тикете | Именованные тесты результата |

## Public API after the change

Новый метод `public static FlightStep MeetingPlan.Step(FlightFrame frame)`. Вход и результат определены в US-0001/TK-0001. Без чтения часов и глобального состояния.

## Implementation steps

1. `MeetingPlan.cs` — Взять LineInterceptMath.Seconds только как начальную оценку при равномерном движении. На ограниченном горизонте уточнить время встречи с учётом разгона и радиуса поворота. На каждом общем участке решать первое пересечение окружности радиуса 1 в относительных координатах, для дуг уточнять границу по фактическим позам. Отделить отсутствие решения в интервале от доказанной недостижимости.
2. `Ep0055Us0009Tk0001Tests.cs` — Добавить проверки `CrossingFromRest`, `BetweenSamples`, `HorizonIsNotImpossible`.
3. В пределах перечисленных файлов выполнить проверку D-5. Возвращать ближайший вход на относительной траектории, отдельно от прогноза согласованного подхода. Проверить раннюю границу известной опасности. В Ep0055Us0009Tk0001Tests.cs добавить отдельный [Fact] EarlierContactMotion.

## Out of scope

Не менять правила событий встречи и не включать конечное торможение в быстром режиме. Не изменять файлы других слоёв и нормативные документы.

## Invariants

Время шага измеряется по движению. Одна единица карты равна 100 м, скорость задана в км/с, угол растёт по часовой стрелке от направления вверх. Источник — `DB/Documentation/01-Requirements/EngineRequirements.md:36–48`.

Речь о навигационной встрече на карте. Правила возникновения боевой встречи остаются прежними.

## Tests

Целевые критерии истории для проверки своей части результата

- **AC-1.** На пересекающихся курсах карта показывает будущую точку встречи и оставшееся время. Из покоя корабль самостоятельно начинает разгон. Достижение старой позиции цели или позиции за её кормой не считается перехватом.
- **AC-2.** При первом сближении до 100 м включительно команда завершается один раз, даже если корабли успели сблизиться и разойтись между обновлениями симуляции. Корабль продолжает движение по достигнутому курсу без автоматического торможения, перехода в Follow или запроса Dock.
- **AC-3.** При смене наблюдаемого курса или скорости цели пересчитать маршрут и прогноз. Если за доступный горизонт встреча не найдена, сообщить об этом отдельно от доказанной невозможности перехвата и прекратить попытку. При потере наблюдения отменить приказ и убрать прогноз цели.

Добавить отдельные методы [Fact] без параметров в `DeepSpaceSaga.Motion.Tests.Ep0055Us0009Tk0001Tests`. Сравнить один длинный интервал и его разбиение при одинаковом времени. Нулевой шаг не продвигает позу. Ограничить ошибку по критериям истории. Ориентир для тестовой среды — `tests/DeepSpaceSaga.Motion.Tests/NavigationWaypointMathTests.cs:3–12`.

- **AC-4.** `EarlierContactMotion` — Возвращать ближайший вход на относительной траектории, отдельно от прогноза согласованного подхода. Проверить раннюю границу известной опасности.

**Общий сценарий.** Быстрый перехват завершается на первом входе в 100 м без торможения. При угрозе захвата показать более раннюю возможную границу контакта по открытым данным. Подтверждённая встреча с пиратами прерывает приказ до фиксации успеха.

Будущая проверка из корня DSS. Предел дерева процесса 300000 мс.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0055-us0009-tk0001/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:ArtifactsPath = "$run/build"
$env:UseArtifactsOutput = "true"
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Motion.Tests/DeepSpaceSaga.Motion.Tests.csproj -c Release --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
dotnet format src/DeepSpaceSaga.Motion/DeepSpaceSaga.Motion.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Motion/MeetingPlan.cs --report "$run/format-0"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
dotnet format tests/DeepSpaceSaga.Motion.Tests/DeepSpaceSaga.Motion.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Motion.Tests/Ep0055Us0009Tk0001Tests.cs --report "$run/format-1"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
$dll = "$run/build/bin/DeepSpaceSaga.Motion.Tests/release/DeepSpaceSaga.Motion.Tests.dll"
$filter = 'FullyQualifiedName=DeepSpaceSaga.Motion.Tests.Ep0055Us0009Tk0001Tests.CrossingFromRest|FullyQualifiedName=DeepSpaceSaga.Motion.Tests.Ep0055Us0009Tk0001Tests.BetweenSamples|FullyQualifiedName=DeepSpaceSaga.Motion.Tests.Ep0055Us0009Tk0001Tests.HorizonIsNotImpossible|FullyQualifiedName=DeepSpaceSaga.Motion.Tests.Ep0055Us0009Tk0001Tests.EarlierContactMotion'
$proc = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test',$dll,'--filter',$filter,'--results-directory',$run,'--logger','trx;LogFileName=focused.trx')
if (-not $proc.WaitForExit(300000)) { $proc.Kill($true); $proc.WaitForExit(); throw 'Timeout 300000 ms' }
if ($proc.ExitCode -ne 0) { throw 'Tests failed' }
$trx = [xml](Get-Content -Raw -LiteralPath "$run/focused.trx")
if ([int]$trx.TestRun.ResultSummary.Counters.passed -ne 4) { throw 'Missing or skipped test' }
```

## Definition of Done

- Изменения ограничены файлами из Code context. Выполнены все шаги, сохранены границы API и инварианты.
- Для AC-1, AC-2, AC-3, AC-4 в пределах motion зафиксированы ожидаемый и фактический результаты. Все именованные тесты обнаружены и прошли без пропусков.
- Сборка и проверка форматирования проходят. Исходные сбои воспроизведены и описаны отдельно, если они есть.
- Нет скрытых правок или открытых блокирующих решений. Приложены diff и путь к TRX. Проверка в игре оформляется отдельно владельцем.

## Self-containment check

Цель, исходные точки кода, разрешённые файлы, границы изменений и команды проверки перечислены выше. Входы предыдущих тикетов перечислены в зависимостях. При несовпадении базы сверить указанные символы и зафиксировать расхождение в Board.

## Исполнение

Решение на ограниченном горизонте уточняет исходный перехват по прямой с учётом тяги и поворота. Первый контакт проверяется в относительных координатах, остаток шага — по инерции. Ранний вход в опасную область выделен отдельно.

Release DeepSpaceSaga.Motion.Tests, dotnet format whitespace --folder --include (изменённые C#), git diff --check — PASS. Тесты NOT RUN до общего прогона US-0009. Игра — оператор.

Проверка истории на a81b790b68c60e5cfad2d440fff413f48e9c046f — PASS для 4 именованных методов. См. [реестр](../../Tickets.md). Игровая проверка открыта.
