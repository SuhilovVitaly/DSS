---
epic: EP-0055-navigation-commands
story: EP-0055-US-0006-align
ticket: EP-0055-US-0006-TK-0004-show-alignto
title: "Развести поворот на объект и синхронизацию направления"
stage: implemented
layer: client
test_project: DeepSpaceSaga.Client.Tests
depends_on: [EP-0055-US-0006-TK-0003-labels]
files_touched: 4
serves: [AC-1, AC-2, AC-3, AC-4]
created: 2026-12-14T16:13:12Z
previous_approval: workflow
revision: 5
approval: workflow
updated: 2026-12-17T08:47:24Z
---

# Развести поворот на объект и синхронизацию направления

## Why

[US-0006](../EP-0055-US-0006-align.md) · [EP-0055](../../Documentation.md) · Входные тикеты — [EP-0055/US-0006/TK-0003](../EP-0055-US-0006-TK-0003-labels/EP-0055-US-0006-TK-0003-labels.md).

Как пилот, я использую Align To, чтобы направить корабль на выбранный объект или точку. Если хочу лететь параллельно другому кораблю, выбираю Direction Synchronization. Оба действия сохраняют величину скорости. Я могу задать угол через индикатор курса.

Поместить команду в меню объекта и точки, числовой ввод в индикатор направления. Не занимать место в основных блоках.

## Decisions

Историческое утверждение US-0006 от 2026-12-14T15:39:43Z — «утверждаю».

В редакции D-5 использовать [раскладку US-0016](../../EP-0055-US-0016-panel/EP-0055-US-0016-panel.md#состав-панелей).

[Поручение D-4](../../Documentation.md#сокращение-команд) — сократить и оптимизировать команды.

2026-12-16T07:35:30Z · «Создай все без моего утверждения и дай мне результат как саммари сторис с пояснением того что в них». Поручение относится к подготовке полного плана. Индивидуального согласования содержания не было.

2026-12-17T08:47:24Z · D-5. «Давай переделаем эпик 55 по твоим рекомендациям. Обнови все сторисы и тикеты и проверь, что нужно изменить в эпике 56 с учетом новых команд.»

## Assumptions

Граница текущей истории. Различать разовое наведение на положение и копирование чужого направления. Последнее доступно только внутри «Синхронизации», кроме прямой подсказки урока.

A-1. Регистрировать действие через общий обработчик карточки и использовать переводы Flight.*. Учитывать только принятые снимки. Схема данных приведена в [US-0001/TK-0001](../../EP-0055-US-0001-orders/EP-0055-US-0001-TK-0001-flight-dto/EP-0055-US-0001-TK-0001-flight-dto.md).

## Code context

Пути от корня DSS. Исходные ориентиры сверены по рабочему дереву при HEAD `cb376a7fd`. Новые файлы зависимостей должны появиться к началу тикета.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.cs` | Расширение при исполнении | Индикатор курса получает щелчки и клавиши до регулятора скорости, при сбросе фокуса ввод отменяется. |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.FlightOrders.cs` | Запланирован в `EP-0055-US-0001-TK-0005-card` | Подключить AlignTo к списку действий, обработке ввода и карточке |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.AlignTo.cs` | Новый файл в этом тикете | Показывать стрелку к объекту или точке отдельно от направления движения объекта |
| `tests/DeepSpaceSaga.Client.Tests/Ep0055Us0006Tk0004Tests.cs` | Новый файл в этом тикете | Именованные тесты результата |

## Public API after the change

No API change. Изменения ограничены внутренней реализацией и тестами.

## Implementation steps

1. `GameSessionScreen.FlightOrders.cs` — Подключить AlignTo к списку действий, обработке ввода и карточке. При отмене черновика оставить активный приказ и его прогноз.
2. `GameSessionScreen.AlignTo.cs` — Показывать стрелку к объекту или точке отдельно от направления движения объекта. Сохранить Direction Synchronization в «Синхронизации» с прямым доступом во время первого урока стыковки. После завершения убрать автоматическое наведение и очистить прогноз при потере контакта.
3. `Ep0055Us0006Tk0004Tests.cs` — Добавить проверки `BearingAndHeadingHaveDifferentArrows`, `UndefinedTargetReason`.
4. В пределах перечисленных файлов выполнить проверку D-5. Поместить команду в меню объекта и точки, числовой ввод в индикатор направления. Не занимать место в основных блоках. В Ep0055Us0006Tk0004Tests.cs добавить отдельный [Fact] AngleInputView.

## Out of scope

Не вводить независимый поворот корпуса или постоянное сопровождение. Не изменять файлы других слоёв и нормативные документы.

## Invariants

Клиент работает со снимками и командами сессии. Отрисовка не вызывает Engine и не раскрывает скрытые планы. Источник — `DB/Documentation/00-Process/CLAUDE.md:19–23`.

В действующей модели поворот на ходу меняет направление движения. Отдельной ориентации корпуса в эпике нет.

## Tests

Целевые критерии истории для проверки своей части результата

- **AC-1.** Цель находится справа и движется вверх. Align To направляет вправо на текущее положение, Direction Synchronization — вверх по курсу цели.
- **AC-2.** На стоянке поворот не меняет координаты. Align To выбирает кратчайший угол, соблюдает предельный темп поворота и сохраняет скорость. Во время разворота направление на движущуюся цель уточняется. При первом совпадении с точностью до одного шага поворота команда завершается. Корабль сохраняет достигнутый курс без дальнейшей коррекции.
- **AC-3.** Проверить переход через 359°/0°, разворот на 180° и совпадение координат. Неопределённое направление даёт отказ без изменения прежнего курса. При потере цели во время разворота команда отменяется.

Добавить отдельные методы [Fact] без параметров в `DeepSpaceSaga.Client.Tests.Ep0055Us0006Tk0004Tests`. В проверке без окна подать снимки и события ввода. Проверить показанное состояние и число отправок через подмену сессии. Отдельно проверить потерю цели и отмену. Ориентир для тестовой среды — `tests/DeepSpaceSaga.Client.Tests/GameSessionNavigationTests.cs:15–29`.

- **AC-4.** `AngleInputView` — Поместить команду в меню объекта и точки, числовой ввод в индикатор направления. Не занимать место в основных блоках.

**Общий сценарий.** Вызвать «Взять курс» из меню точки и объекта. Через индикатор курса задать 90° и 270° без цели. Нормализовать 360° в 0°, отклонить значения вне 0…360° и нечисловой ввод. Отдельной постоянной кнопки нет.

Будущая проверка из корня DSS. Предел дерева процесса 300000 мс.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0055-us0006-tk0004/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:ArtifactsPath = "$run/build"
$env:UseArtifactsOutput = "true"
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -c Release --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
dotnet format src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.FlightOrders.cs src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.AlignTo.cs --report "$run/format-0"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
dotnet format tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Client.Tests/Ep0055Us0006Tk0004Tests.cs --report "$run/format-1"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
$dll = "$run/build/bin/DeepSpaceSaga.Client.Tests/release/DeepSpaceSaga.Client.Tests.dll"
$filter = 'FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0055Us0006Tk0004Tests.BearingAndHeadingHaveDifferentArrows|FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0055Us0006Tk0004Tests.UndefinedTargetReason|FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0055Us0006Tk0004Tests.AngleInputView'
$proc = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test',$dll,'--filter',$filter,'--results-directory',$run,'--logger','trx;LogFileName=focused.trx')
if (-not $proc.WaitForExit(300000)) { $proc.Kill($true); $proc.WaitForExit(); throw 'Timeout 300000 ms' }
if ($proc.ExitCode -ne 0) { throw 'Tests failed' }
$trx = [xml](Get-Content -Raw -LiteralPath "$run/focused.trx")
if ([int]$trx.TestRun.ResultSummary.Counters.passed -ne 3) { throw 'Missing or skipped test' }
```

## Definition of Done

- Изменения ограничены файлами из Code context. Выполнены все шаги, сохранены границы API и инварианты.
- Для AC-1, AC-2, AC-3, AC-4 в пределах client зафиксированы ожидаемый и фактический результаты. Все именованные тесты обнаружены и прошли без пропусков.
- Сборка и проверка форматирования проходят. Исходные сбои воспроизведены и описаны отдельно, если они есть.
- Нет скрытых правок или открытых блокирующих решений. Приложены diff и путь к TRX. Проверка в игре оформляется отдельно владельцем.

## Self-containment check

Цель, исходные точки кода, разрешённые файлы, границы изменений и команды проверки перечислены выше. Входы предыдущих тикетов перечислены в зависимостях. При несовпадении базы сверить указанные символы и зафиксировать расхождение в Board.

## Исполнение

Контекстное действие принимает объект или точку. Индикатор направления позволяет ввести градусы с клавиатуры. В меню разведены стрелки на объект и по его курсу, отказ при отсутствии пеленга показан отдельно.

Release DeepSpaceSaga.Client.Tests, dotnet format whitespace --folder --include (изменённые C#), git diff --check — PASS. Тесты NOT RUN до общего прогона US-0006. Игра — оператор.

Проверка истории на bfe72a686af1f63251bc00a0b52eae8272fe2974 — PASS для 3 именованных методов. См. [реестр](../../Tickets.md). Игровая проверка открыта.
