---
epic: EP-0055-navigation-commands
story: EP-0055-US-0003-speed
ticket: EP-0055-US-0003-TK-0004-show-setspeed
title: "Задать скорость в м/с и увидеть остаток торможения"
stage: approved
layer: client
test_project: DeepSpaceSaga.Client.Tests
depends_on: [EP-0055-US-0003-TK-0003-labels]
files_touched: 3
serves: [AC-1, AC-2, AC-3]
created: 2026-12-14T16:13:12Z
previous_approval: workflow
revision: 4
approval: workflow
---

# Задать скорость в м/с и увидеть остаток торможения

## Why

[История US-0003](../EP-0055-US-0003-speed.md) · [Эпик EP-0055](../../Documentation.md) · Требуются [US-0003/TK-0003](../../EP-0055-US-0003-speed/EP-0055-US-0003-TK-0003-labels/EP-0055-US-0003-TK-0003-labels.md).

Как пилот, я задаю нужную скорость в м/с или выбираю нулевую отметку Stop. Корабль плавно достигает значения в пределах возможностей установленного двигателя. Я вижу остаток до остановки.

Проверять ввод, видимое состояние и отправляемые параметры. Выделенная часть критерия относится к слою `client`.

## Decisions

Историческое утверждение US-0003 от 2026-12-14T15:36:41Z — «Утверждаю».

По уточнению D-4 эпика использовать [раскладку US-0016](../../EP-0055-US-0016-panel/EP-0055-US-0016-panel.md#состав-панелей).

[Поручение D-4](../../Documentation.md#сокращение-команд) — сократить и оптимизировать команды.

2026-12-16T07:35:30Z · «Создай все без моего утверждения и дай мне результат как саммари сторис с пояснением того что в них». Поручение относится к подготовке полного плана. Индивидуального согласования содержания не было.

## Assumptions

Граница текущей истории. «Остановиться» — отметка 0 в «Задать скорость». Слово Stop обозначает этот жест во всех проверках. Не регистрировать отдельный приказ, состояние, кнопку верхнего уровня или собственный расчёт торможения.

A-1. Регистрировать действие через общий обработчик карточки и использовать переводы Flight.*. Учитывать только принятые снимки. Схема данных приведена в [US-0001/TK-0001](../../EP-0055-US-0001-orders/EP-0055-US-0001-TK-0001-flight-dto/EP-0055-US-0001-TK-0001-flight-dto.md).

## Code context

Пути от корня DSS. Исходные ориентиры сверены по рабочему дереву при HEAD `cb376a7fd`. Новые файлы зависимостей должны появиться к началу тикета.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.FlightOrders.cs` | Запланирован в `EP-0055-US-0001-TK-0005-card` | Подключить SetSpeed как «Задать скорость» с числовым вводом и отметками 0, 25, 50, 75 и 100%. Связать ввод и карточку с выбранным действием |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.SetSpeed.cs` | Новый файл в этом тикете | Добавить числовой ввод в м/с, отметку Stop в нуле шкалы, предварительный остаток до остановки и причину отказа |
| `tests/DeepSpaceSaga.Client.Tests/Ep0055Us0003Tk0004Tests.cs` | Новый файл в этом тикете | Именованные тесты результата |

## Public API after the change

No API change. Изменения ограничены внутренней реализацией и тестами.

## Implementation steps

1. `GameSessionScreen.FlightOrders.cs` — Подключить SetSpeed как «Задать скорость» с числовым вводом и отметками 0, 25, 50, 75 и 100%. Связать ввод и карточку с выбранным действием. При отмене черновика оставить активный приказ и его прогноз.
2. `GameSessionScreen.SetSpeed.cs` — Добавить числовой ввод в м/с, отметку Stop в нуле шкалы, предварительный остаток до остановки и причину отказа. Не блокировать Brake и ручной поворот. Не выдавать нажатие за достижение нуля.
3. `Ep0055Us0003Tk0004Tests.cs` — Добавить проверки `SpeedInputBounds`, `StopSendsZero`, `BrakeStillAvailable`.

## Out of scope

Не уравнивать движение со станцией и не менять доступную мощность. Не изменять файлы других слоёв и нормативные документы.

## Invariants

Клиент работает со снимками и командами сессии. Отрисовка не вызывает Engine и не раскрывает скрытые планы. Источник — `DB/Documentation/00-Process/CLAUDE.md:19–23`.

Stop означает ноль скорости на карте. Для остановки относительно движущейся цели предназначена Match Velocity.

## Tests

Целевые критерии истории для проверки своей части результата

- **AC-1.** Из покоя задать 600 м/с, затем 200 м/с. В обоих случаях скорость достигается без перескока и остаётся заданной после завершения. Текущий ручной поворот сохраняется.
- **AC-2.** Нулевая отметка Stop и ввод 0 дают один SetSpeed(0) и одинаковое торможение до нуля. Повтор на стоянке не включает тягу, не меняет позицию и не расходует топливо. Brake остаётся доступным.
- **AC-3.** Отрицательное, неконечное и превышающее предел значение отклоняется с понятной причиной. При выключении двигателя приказ прерывается без фиктивной остановки.

Добавить отдельные методы [Fact] без параметров в `DeepSpaceSaga.Client.Tests.Ep0055Us0003Tk0004Tests`. В проверке без окна подать снимки и события ввода. Проверить показанное состояние и число отправок через подмену сессии. Отдельно проверить потерю цели и отмену. Ориентир для тестовой среды — `tests/DeepSpaceSaga.Client.Tests/GameSessionNavigationTests.cs:15–29`.

Будущая проверка в отдельной сессии PowerShell 7 из корня DSS. При планировании не запускалась.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0055-us0003-tk0004/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:ArtifactsPath = "$run/build"
$env:UseArtifactsOutput = "true"
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -c Release --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
dotnet format src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.FlightOrders.cs src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.SetSpeed.cs --report "$run/format-0"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
dotnet format tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Client.Tests/Ep0055Us0003Tk0004Tests.cs --report "$run/format-1"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
$dll = "$run/build/bin/DeepSpaceSaga.Client.Tests/release/DeepSpaceSaga.Client.Tests.dll"
$filter = 'FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0055Us0003Tk0004Tests.SpeedInputBounds|FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0055Us0003Tk0004Tests.StopSendsZero|FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0055Us0003Tk0004Tests.BrakeStillAvailable'
$proc = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test',$dll,'--filter',$filter,'--results-directory',$run,'--logger','trx;LogFileName=focused.trx')
if (-not $proc.WaitForExit(300000)) { $proc.Kill($true); $proc.WaitForExit(); throw 'Timeout 300000 ms' }
if ($proc.ExitCode -ne 0) { throw 'Tests failed' }
$trx = [xml](Get-Content -Raw -LiteralPath "$run/focused.trx")
if ([int]$trx.TestRun.ResultSummary.Counters.passed -ne 3) { throw 'Missing or skipped test' }
```

## Definition of Done

- Изменения ограничены файлами из Code context. Выполнены все шаги, сохранены границы API и инварианты.
- Для AC-1, AC-2, AC-3 в пределах client зафиксированы ожидаемый и фактический результаты. Все именованные тесты обнаружены и прошли без пропусков.
- Сборка и проверка форматирования проходят. Исходные сбои воспроизведены и описаны отдельно, если они есть.
- Нет скрытых правок или открытых блокирующих решений. Приложены diff и путь к TRX. Проверка в игре оформляется отдельно владельцем.

## Self-containment check

Цель, исходные точки кода, разрешённые файлы, границы изменений и команды проверки перечислены выше. Входы предыдущих тикетов перечислены в зависимостях. При несовпадении базы сверить указанные символы и зафиксировать расхождение в Board.
