---
epic: EP-0055-navigation-commands
story: EP-0055-US-0016-panel
ticket: EP-0055-US-0016-TK-0004-locales
title: "Проверить полноту словарей навигации"
stage: approved
layer: content-data
test_project: DeepSpaceSaga.Client.Tests
depends_on: [EP-0055-US-0016-TK-0003-bilingual]
files_touched: 3
serves: [AC-1, AC-3, AC-4]
created: 2026-12-14T16:13:12Z
approval: workflow
revision: 1
---

# Проверить полноту словарей навигации

## Why

[История US-0016](../EP-0055-US-0016-panel.md) · [Эпик EP-0055](../../Documentation.md) · Требуются [US-0016/TK-0003](../../EP-0055-US-0016-panel/EP-0055-US-0016-TK-0003-bilingual/EP-0055-US-0016-TK-0003-bilingual.md).

Как капитан, я нахожу доступные команды по выбранной точке, объекту или станции. До подтверждения вижу траекторию, итоговую скорость или режим удержания, а для недоступного действия — причину. На экране можно сразу отменить приказ.

Проверять данные, подписи, идентификаторы и подстановки. Выделенная часть критерия относится к слою `content-data`.

## Decisions

Утверждение US-0016 от 2026-12-14T15:52:53Z — «утверждаю».

## Assumptions

A-1. Для каждой подписи использовать общий ключ Flight.* и совпадающие аргументы в обоих словарях. Схема данных приведена в [US-0001/TK-0001](../../EP-0055-US-0001-orders/EP-0055-US-0001-TK-0001-flight-dto/EP-0055-US-0001-TK-0001-flight-dto.md).

## Code context

Пути от корня DSS. Исходные ориентиры сверены по рабочему дереву при HEAD `cb376a7fd`. Новые файлы зависимостей должны появиться к началу тикета.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/Data/Locale/Russian.json` | `src/DeepSpaceSaga.Client/Data/Locale/Russian.json:1` · Словарь RU | Дополнить недостающие подписи трёх панелей, этапов, единиц и карточки, включая названия старых синхронизаций |
| `src/DeepSpaceSaga.Client/Data/Locale/English.json` | `src/DeepSpaceSaga.Client/Data/Locale/English.json:1` · Словарь EN | Проверить тот же набор ключей, число и тип подстановок, отсутствие служебных идентификаторов в подписях |
| `tests/DeepSpaceSaga.Client.Tests/Ep0055Us0016Tk0004Tests.cs` | Новый файл в этом тикете | Именованные тесты результата |

## Public API after the change

Только словари Flight.* в Data/Locale. Ключи, использованные в карточке, должны существовать в обеих локалях.

## Implementation steps

1. `Russian.json` — Дополнить недостающие подписи трёх панелей, этапов, единиц и карточки, включая названия старых синхронизаций. Исключить повторные ключи.
2. `English.json` — Проверить тот же набор ключей, число и тип подстановок, отсутствие служебных идентификаторов в подписях.
3. `Ep0055Us0016Tk0004Tests.cs` — Добавить проверки `AllPanelLabels`, `NoMissingReasons`, `PlaceholderParity`.

### Состав панелей

| Панель | Команды в порядке отображения |
|---|---|
| Navigation — Навигация | Fly Through, Go To, Waypoints, Approach, Intercept, Follow, Keep Distance, Move Away, Orbit Object, Auto Dock, Dock |
| Maneuver — Маневрирование | Align To, Match Velocity, Direction Synchronization, Maintain Course, Turn Left Step, Turn Right Step, Turn Left Until Cancel, Turn Right Until Cancel |
| Engine — Двигатель | Accelerate, Brake, Stop, Set Speed, Maintain Speed, Speed Synchronization |

Карточка активной команды на карте показывает название, цель и этап выполнения. Для подходящих режимов видны текущая и заданная дистанции, скорость корабля и относительная скорость. Доступны действия «Изменить» для настраиваемых параметров и «Отменить» для выполняемого приказа.

## Out of scope

Не добавлять Stations List, новые виды команд или скрытые сведения NPC. Не изменять файлы других слоёв и нормативные документы.

## Invariants

Ключи и аргументы подстановок должны совпадать в RU и EN. Не нарушать идентичность сохранённых команд. Источник — `DB/Documentation/01-Requirements/EngineRequirements.md:157–161`.

Каждая ранняя история должна предоставлять доступ к своему действию сразу. Здесь проверяется общий выбор и согласованность интерфейса. Новый экран Stations List не входит.

## Tests

Целевые критерии истории для проверки своей части результата

- **AC-1.** На свободной карте, при выборе корабля, станции и недоступной метки различаются набор и доступность действий. RU и EN при 1280×720 позволяют задать параметры, подтвердить и отменить без перекрытия основных кнопок.
- **AC-3.** Различить расчётную встречу, запасную точку Approach и непрерывное удержание. Для неизвестного срока и режима без конца не выводить ложное время прибытия. Проверить все 12 действий исходного списка.
- **AC-4.** Сверить состав панелей и карточку активного приказа с описанием выше. Для перехвата показать маркер встречи, для облёта и удержания дистанции — заданный радиус, для маршрута — нумерацию точек. Показать время прибытия, если оно известно, и причину недоступности заблокированной команды.

Добавить отдельные методы [Fact] без параметров в `DeepSpaceSaga.Client.Tests.Ep0055Us0016Tk0004Tests`. Загрузить реальные JSON как данные. Проверить уникальность ключей, совпадение аргументов RU и EN и отсутствие необработанных ключей в ожидаемых строках. Ориентир для тестовой среды — `tests/DeepSpaceSaga.Client.Tests/VoyageFuelContentTests.cs:8–13`.

Будущая проверка в отдельной сессии PowerShell 7 из корня DSS. При планировании не запускалась.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0055-us0016-tk0004/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:ArtifactsPath = "$run/build"
$env:UseArtifactsOutput = "true"
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -c Release --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
dotnet format tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Client.Tests/Ep0055Us0016Tk0004Tests.cs --report "$run/format-1"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
$dll = "$run/build/bin/DeepSpaceSaga.Client.Tests/release/DeepSpaceSaga.Client.Tests.dll"
$filter = 'FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0055Us0016Tk0004Tests.AllPanelLabels|FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0055Us0016Tk0004Tests.NoMissingReasons|FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0055Us0016Tk0004Tests.PlaceholderParity'
$proc = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test',$dll,'--filter',$filter,'--results-directory',$run,'--logger','trx;LogFileName=focused.trx')
if (-not $proc.WaitForExit(300000)) { $proc.Kill($true); $proc.WaitForExit(); throw 'Timeout 300000 ms' }
if ($proc.ExitCode -ne 0) { throw 'Tests failed' }
$trx = [xml](Get-Content -Raw -LiteralPath "$run/focused.trx")
if ([int]$trx.TestRun.ResultSummary.Counters.passed -ne 3) { throw 'Missing or skipped test' }
```

## Definition of Done

- Изменения ограничены файлами из Code context. Выполнены все шаги, сохранены границы API и инварианты.
- Для AC-1, AC-3, AC-4 в пределах content-data зафиксированы ожидаемый и фактический результаты. Все именованные тесты обнаружены и прошли без пропусков.
- Сборка и проверка форматирования проходят. Исходные сбои воспроизведены и описаны отдельно, если они есть.
- Нет скрытых правок или открытых блокирующих решений. Приложены diff и путь к TRX. Проверка в игре оформляется отдельно владельцем.

## Self-containment check

Цель, исходные точки кода, разрешённые файлы, границы изменений и команды проверки перечислены выше. Входы предыдущих тикетов перечислены в зависимостях. При несовпадении базы сверить указанные символы и зафиксировать расхождение в Board.
