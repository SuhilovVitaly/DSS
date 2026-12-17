---
epic: EP-0055-navigation-commands
story: EP-0055-US-0013-circle
ticket: EP-0055-US-0013-TK-0005-show-orbitobject
title: "Показать радиус, сторону и автоматическое торможение"
stage: implemented
layer: client
test_project: DeepSpaceSaga.Client.Tests
depends_on: [EP-0055-US-0013-TK-0004-labels]
files_touched: 8
serves: [AC-1, AC-2, AC-3, AC-4, AC-5]
created: 2026-12-14T16:13:12Z
approval: workflow
revision: 2
updated: 2026-12-17T08:47:24Z
---

# Показать радиус, сторону и автоматическое торможение

## Why

[US-0013](../EP-0055-US-0013-circle.md) · [EP-0055](../../Documentation.md) · Входные тикеты — [EP-0055/US-0013/TK-0004](../EP-0055-US-0013-TK-0004-labels/EP-0055-US-0013-TK-0004-labels.md).

Как пилот, я выбираю «Сопровождение → Облёт», радиус и сторону облёта. Компьютер рассчитывает скорость, выводит корабль на касательную и ведёт его вокруг наблюдаемого объекта. Если корабль летит слишком быстро, компьютер автоматически тормозит до максимальной скорости, при которой можно удерживать выбранный радиус. На карте видны окружность относительно цели и прогнозируемая траектория корабля. Там же можно сменить режим сопровождения.

Показать направление и радиус только при выборе облёта. Закрытие черновика оставляет прежнее сопровождение.

## Decisions

Утверждение US-0013 от 2026-12-14T15:48:42Z — «утверждаю и добавление - если скорость корабля слишком велика для удержания орбиты ее нужно сбросить до максимально подходящей для удерживания орбиты».

2026-12-17T08:47:24Z · D-5. «Давай переделаем эпик 55 по твоим рекомендациям. Обнови все сторисы и тикеты и проверь, что нужно изменить в эпике 56 с учетом новых команд.»

## Assumptions

A-1. Регистрировать действие через общий обработчик карточки и использовать переводы Flight.*. Учитывать только принятые снимки. Схема данных приведена в [US-0001/TK-0001](../../EP-0055-US-0001-orders/EP-0055-US-0001-TK-0001-flight-dto/EP-0055-US-0001-TK-0001-flight-dto.md).

## Code context

Пути от корня DSS. Исходные ориентиры сверены по рабочему дереву при HEAD `cb376a7fd`. Новые файлы зависимостей должны появиться к началу тикета.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.KeepDistance.cs` | Расширение при исполнении | Общий выбор положения, контекст стороны, текущая дистанция и слой карты. |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.Intercept.cs` | Расширение при исполнении | Общий выбор положения, контекст стороны, текущая дистанция и слой карты. |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.cs` | Расширение при исполнении | Общий выбор положения, контекст стороны, текущая дистанция и слой карты. |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.Follow.cs` | Расширение при исполнении | Общий выбор положения, контекст стороны, текущая дистанция и слой карты. |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.FlightOrders.cs` | Запланирован в `EP-0055-US-0001-TK-0005-card` | Подключить OrbitObject к списку действий, обработке ввода и карточке |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.OrbitObject.cs` | Новый файл в этом тикете | Принимать радиус и направление |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/NavigationTrajectoryProjector.cs` | `src/DeepSpaceSaga.Client/UI/Screens/GameSession/NavigationTrajectoryProjector.cs:100` · Проекция траектории на карту | Изобразить желаемое кольцо относительно цели и отдельно траекторию в мире по OrbitPlan, включая заход |
| `tests/DeepSpaceSaga.Client.Tests/Ep0055Us0013Tk0005Tests.cs` | Новый файл в этом тикете | Именованные тесты результата |

## Public API after the change

No API change. Изменения ограничены внутренней реализацией и тестами.

## Implementation steps

1. `GameSessionScreen.FlightOrders.cs` — Подключить OrbitObject к списку действий, обработке ввода и карточке. При отмене черновика оставить активный приказ и его прогноз.
2. `GameSessionScreen.OrbitObject.cs` — Принимать радиус и направление. Показать текущую и предельно допустимую скорость, фазу снижения и причину невозможности. Доступный вход с торможением не блокировать.
3. `NavigationTrajectoryProjector.cs` — Изобразить желаемое кольцо относительно цели и отдельно траекторию в мире по OrbitPlan, включая заход. Не рисовать мгновенный переход на окружность.
4. `Ep0055Us0013Tk0005Tests.cs` — Добавить проверки `RadiusAndSide`, `BrakingBeforeEntry`, `UnavailableOrbitClears`.
5. В пределах перечисленных файлов выполнить проверку D-5. Показать направление и радиус только при выборе облёта. Закрытие черновика оставляет прежнее сопровождение. В Ep0055Us0013Tk0005Tests.cs добавить отдельный [Fact] CircleModeView.

## Out of scope

Не подключать гравитацию, не менять команды координатного пролёта. Не изменять файлы других слоёв и нормативные документы.

## Invariants

Клиент работает со снимками и командами сессии. Отрисовка не вызывает Engine и не раскрывает скрытые планы. Источник — `DB/Documentation/00-Process/CLAUDE.md:19–23`.

Облёт обеспечивается управлением двигателем. Гравитация, преобразование свободного корабля в объект заданной орбиты и изменение старого engine.orbit исключены.

Расход топлива рассчитывается по действующим правилам.

## Tests

Целевые критерии истории для проверки своей части результата

- **AC-1.** Проверить старт с места, изнутри и снаружи окружности. Облететь неподвижную цель по часовой стрелке и против неё. После выхода на круг пройти полный оборот без смены направления и продолжить облёт. Допустимое отклонение от радиуса — большее из 100 м и 5% заданного радиуса.
- **AC-2.** При равномерном движении центра проверить расстояние и направление в системе цели. Корабль соблюдает собственные пределы скорости, ускорения и поворота в мировых координатах.
- **AC-3.** При входе в манёвр и во время облёта проверять, позволяет ли скорость удерживать заданный радиус. При превышении автоматически снижать фактическую скорость до максимально допустимой для устойчивого облёта. Учитывать тормозной путь, движение центра и возможности двигателя. Сохранить радиус и сторону облёта. Избыток скорости сам по себе не повод отклонять выполнимую команду или требовать ручного торможения.
- **AC-4.** Если допустимого режима облёта нет, сообщить причину. Не перемещать корабль скачком на окружность. При потере цели или ручной отмене прекратить автоматическое управление.

Добавить отдельные методы [Fact] без параметров в `DeepSpaceSaga.Client.Tests.Ep0055Us0013Tk0005Tests`. В проверке без окна подать снимки и события ввода. Проверить показанное состояние и число отправок через подмену сессии. Отдельно проверить потерю цели и отмену. Ориентир для тестовой среды — `tests/DeepSpaceSaga.Client.Tests/GameSessionNavigationTests.cs:15–29`.

- **AC-5.** `CircleModeView` — Показать направление и радиус только при выборе облёта. Закрытие черновика оставляет прежнее сопровождение.

**Общий сценарий.** Выбрать «Сопровождение → Облёт», радиус и сторону. При смене положения силами одного приказа старые коррекции прекращаются. Нет отдельной кнопки орбиты и связи с координатным пролётом.

Будущая проверка из корня DSS. Предел дерева процесса 300000 мс.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0055-us0013-tk0005/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:ArtifactsPath = "$run/build"
$env:UseArtifactsOutput = "true"
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -c Release --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
dotnet format src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.FlightOrders.cs src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.OrbitObject.cs src/DeepSpaceSaga.Client/UI/Screens/GameSession/NavigationTrajectoryProjector.cs --report "$run/format-0"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
dotnet format tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Client.Tests/Ep0055Us0013Tk0005Tests.cs --report "$run/format-1"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
$dll = "$run/build/bin/DeepSpaceSaga.Client.Tests/release/DeepSpaceSaga.Client.Tests.dll"
$filter = 'FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0055Us0013Tk0005Tests.RadiusAndSide|FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0055Us0013Tk0005Tests.BrakingBeforeEntry|FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0055Us0013Tk0005Tests.UnavailableOrbitClears|FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0055Us0013Tk0005Tests.CircleModeView'
$proc = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test',$dll,'--filter',$filter,'--results-directory',$run,'--logger','trx;LogFileName=focused.trx')
if (-not $proc.WaitForExit(300000)) { $proc.Kill($true); $proc.WaitForExit(); throw 'Timeout 300000 ms' }
if ($proc.ExitCode -ne 0) { throw 'Tests failed' }
$trx = [xml](Get-Content -Raw -LiteralPath "$run/focused.trx")
if ([int]$trx.TestRun.ResultSummary.Counters.passed -ne 4) { throw 'Missing or skipped test' }
```

## Definition of Done

- Изменения ограничены файлами из Code context. Выполнены все шаги, сохранены границы API и инварианты.
- Для AC-1, AC-2, AC-3, AC-4, AC-5 в пределах client зафиксированы ожидаемый и фактический результаты. Все именованные тесты обнаружены и прошли без пропусков.
- Сборка и проверка форматирования проходят. Исходные сбои воспроизведены и описаны отдельно, если они есть.
- Нет скрытых правок или открытых блокирующих решений. Приложены diff и путь к TRX. Проверка в игре оформляется отдельно владельцем.

## Self-containment check

Цель, исходные точки кода, разрешённые файлы, границы изменений и команды проверки перечислены выше. Входы предыдущих тикетов перечислены в зависимостях. При несовпадении базы сверить указанные символы и зафиксировать расхождение в Board.

## Исполнение

Выбор стороны и радиуса в сопровождении. Прогноз 25 с с кешированием на снимок по общей модели, отдельно диапазон радиуса и предел скорости относительно центра.

Release DeepSpaceSaga.Client.Tests, dotnet format whitespace --folder --include (изменённые C#), git diff --check — PASS. Тесты NOT RUN до общего прогона US-0013. Игра — оператор.

Проверка истории на e96b34025c2e4e99033ff96d08aa32de76e235cb — PASS для 4 именованных методов. См. [реестр](../../Tickets.md). Игровая проверка открыта.
