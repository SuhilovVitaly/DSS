---
epic: EP-0055-navigation-commands
story: EP-0055-US-0010-away
ticket: EP-0055-US-0010-TK-0004-show-moveaway
title: "Показать заданную дальность и ход отхода"
stage: approved
layer: client
test_project: DeepSpaceSaga.Client.Tests
depends_on: [EP-0055-US-0010-TK-0003-labels]
files_touched: 3
serves: [AC-1, AC-2, AC-3]
created: 2026-12-14T16:13:12Z
approval: workflow
revision: 2
---

# Показать заданную дальность и ход отхода

## Why

[История US-0010](../EP-0055-US-0010-away.md) · [Эпик EP-0055](../../Documentation.md) · Требуются [US-0010/TK-0003](../../EP-0055-US-0010-away/EP-0055-US-0010-TK-0003-labels/EP-0055-US-0010-TK-0003-labels.md).

Как пилот, я задаю Move Away и минимальную дальность, на которую хочу отойти. Корабль поворачивает от цели и при необходимости разгоняется. Я вижу, увеличивается ли фактическая дистанция.

Проверять ввод, видимое состояние и отправляемые параметры. Выделенная часть критерия относится к слою `client`.

## Decisions

Утверждение US-0010 от 2026-12-14T15:44:09Z — «утверждаю».

По решению D-3 эпика использовать [раскладку US-0016](../../EP-0055-US-0016-panel/EP-0055-US-0016-panel.md#состав-панелей).

## Assumptions

A-1. Регистрировать действие через общий обработчик карточки и использовать переводы Flight.*. Учитывать только принятые снимки. Схема данных приведена в [US-0001/TK-0001](../../EP-0055-US-0001-orders/EP-0055-US-0001-TK-0001-flight-dto/EP-0055-US-0001-TK-0001-flight-dto.md).

## Code context

Пути от корня DSS. Исходные ориентиры сверены по рабочему дереву при HEAD `cb376a7fd`. Новые файлы зависимостей должны появиться к началу тикета.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.FlightOrders.cs` | Запланирован в `EP-0055-US-0001-TK-0005-card` | Подключить MoveAway как выход за порог в «Дистанции». Связать ввод и карточку с выбранным действием |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.MoveAway.cs` | Новый файл в этом тикете | Проверить положительный конечный порог в км, показать текущую дальность и её изменение |
| `tests/DeepSpaceSaga.Client.Tests/Ep0055Us0010Tk0004Tests.cs` | Новый файл в этом тикете | Именованные тесты результата |

## Public API after the change

No API change. Изменения ограничены внутренней реализацией и тестами.

## Implementation steps

1. `GameSessionScreen.FlightOrders.cs` — Подключить MoveAway как выход за порог в «Дистанции». Связать ввод и карточку с выбранным действием. При отмене черновика оставить активный приказ и его прогноз.
2. `GameSessionScreen.MoveAway.cs` — Проверить положительный конечный порог в км, показать текущую дальность и её изменение. Отличать выполненный приказ от совпадения координат, потери цели и отсутствия роста.
3. `Ep0055Us0010Tk0004Tests.cs` — Добавить проверки `DistanceTrend`, `ThresholdAlreadyMet`, `NoGrowthWarning`.

## Out of scope

Не продолжать удержание по достижении порога. Не изменять файлы других слоёв и нормативные документы.

## Invariants

Клиент работает со снимками и командами сессии. Отрисовка не вызывает Engine и не раскрывает скрытые планы. Источник — `DB/Documentation/00-Process/CLAUDE.md:19–23`.

Это однократный отход. Для удержания заданной дальности используется Keep Distance.

## Tests

Целевые критерии истории для проверки своей части результата

- **AC-1.** Начав в 2 км от неподвижной цели, задать 5 км. При первом достижении 5 км приказ снимается, корабль сохраняет достигнутую скорость.
- **AC-2.** Если корабль уже дальше указанного порога, приказ завершается без поворота и разгона. При совпадении координат нет выдуманного направления.
- **AC-3.** При движении цели в нашу сторону пересчитывать направление отхода. Если после разворота и выхода на максимальную скорость дистанция не увеличивается в течение 10 физических секунд, прекратить отход и предупредить игрока. При потере цели отменить команду.

Добавить отдельные методы [Fact] без параметров в `DeepSpaceSaga.Client.Tests.Ep0055Us0010Tk0004Tests`. В проверке без окна подать снимки и события ввода. Проверить показанное состояние и число отправок через подмену сессии. Отдельно проверить потерю цели и отмену. Ориентир для тестовой среды — `tests/DeepSpaceSaga.Client.Tests/GameSessionNavigationTests.cs:15–29`.

Будущая проверка в отдельной сессии PowerShell 7 из корня DSS. При планировании не запускалась.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0055-us0010-tk0004/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:ArtifactsPath = "$run/build"
$env:UseArtifactsOutput = "true"
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -c Release --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
dotnet format src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.FlightOrders.cs src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.MoveAway.cs --report "$run/format-0"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
dotnet format tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Client.Tests/Ep0055Us0010Tk0004Tests.cs --report "$run/format-1"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
$dll = "$run/build/bin/DeepSpaceSaga.Client.Tests/release/DeepSpaceSaga.Client.Tests.dll"
$filter = 'FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0055Us0010Tk0004Tests.DistanceTrend|FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0055Us0010Tk0004Tests.ThresholdAlreadyMet|FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0055Us0010Tk0004Tests.NoGrowthWarning'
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
