---
epic: EP-0055-navigation-commands
story: EP-0055-US-0001-orders
ticket: EP-0055-US-0001-TK-0001-flight-dto
title: "Связать приказ, цель и наблюдаемое состояние"
stage: approved
layer: contracts
test_project: DeepSpaceSaga.Contracts.Tests
depends_on: []
files_touched: 5
serves: [AC-1, AC-2, AC-3]
created: 2026-12-14T16:13:12Z
previous_approval: workflow
revision: 3
approval: workflow
---

# Связать приказ, цель и наблюдаемое состояние

## Why

[История US-0001](../EP-0055-US-0001-orders.md) · [Эпик EP-0055](../../Documentation.md) · Начало цепочки.

Как капитан, я вижу текущую команду, её цель, состояние и ожидаемое завершение. Я могу снять автоматическое управление и продолжить полёт с фактической позиции. Если новый приказ отклонён, прежний сохраняется.

Проверять, что запрос и снимок передают нужные поля без потерь. Выделенная часть критерия относится к слою `contracts`.

## Decisions

Историческое утверждение US-0001 от 2026-12-14T15:30:36Z — «подтверждаю».

[Поручение D-4](../../Documentation.md#сокращение-команд) — сократить и оптимизировать команды.

2026-12-16T07:35:30Z · «Создай все без моего утверждения и дай мне результат как саммари сторис с пояснением того что в них». Поручение относится к подготовке полного плана. Индивидуального согласования содержания не было.

## Assumptions

Граница текущей истории. У каждого игрового результата один тип приказа и один активный экземпляр. Проверить, что отказ, повтор и вызов через другой вход не порождают параллельных обработчиков. Старый Approach разрешён только для продолжения уже начатого полёта.

A-1. Один конверт для новых режимов позволяет отдельно проверять ID доставки и ID отменяемого приказа. Поля расчёта заполняются только для доступной игроку цели.

## Code context

Пути от корня DSS. Исходные ориентиры сверены по рабочему дереву при HEAD `cb376a7fd`. Новые файлы зависимостей должны появиться к началу тикета.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Contracts/ShipEngineCommandTypes.cs` | `src/DeepSpaceSaga.Contracts/ShipEngineCommandTypes.cs:10` · Идентификаторы команд двигателя | Добавить константу FlightOrder со значением engine.flightOrder |
| `src/DeepSpaceSaga.Contracts/PlayerCommand.cs` | `src/DeepSpaceSaga.Contracts/PlayerCommand.cs:6` · Адрес, явная цель и координаты | Добавить в конец необязательный FlightRequest? Flight = null |
| `src/DeepSpaceSaga.Contracts/AuthoritativeSnapshot.cs` | `src/DeepSpaceSaga.Contracts/AuthoritativeSnapshot.cs:11` · Снимок мира и результаты команд | Добавить в конец FlightState? Flight = null |
| `src/DeepSpaceSaga.Contracts/FlightContracts.cs` | Новый файл в этом тикете | Определить неизменяемые записи и строковые ключи режимов |
| `tests/DeepSpaceSaga.Contracts.Tests/Ep0055Us0001Tk0001Tests.cs` | Новый файл в этом тикете | Именованные тесты результата |

## Public API after the change

Предлагаемая схема Contracts. FlightRequest(Mode, SpeedMps?, DistanceKm?, Clockwise?, Points, FinalMode?, ExpectedId?) с ImmutableArray<FlightPoint> и FlightPoint(double X, double Y) в единицах карты. Mode принимает SetSpeed, Route, AlignTo, MatchVelocity, Intercept, KeepDistance, Follow, OrbitObject, AutoDock и служебные Cancel, Pause, Resume. Route принимает 1–16 точек с FinalMode = StopAtEnd или PassThrough. Stop — SetSpeed(0). Для частичной синхронизации и ручного Dock использовать штатные входы. Старый engine.orbit означает пролёт, navigation.approach допустим только при восстановлении. Запретить новые запросы удалённых команд до замены текущего приказа. FlightState хранит ID и адрес приказа, запрос, объект или X/Y, оси, статус, фазу, причину, остаток времени шага, индекс точки, курс ведущего, ошибку, относительную скорость, время без прогресса, признак коррекции, точку и время встречи, доступность Auto Dock с причиной, радиус допуска Dock, горизонт поиска в мс, предел скорости, прогресс траектории и ID запроса Dock. Необязательные величины допускают null. FlightFrame объединяет FlightState, ObjectMotionSnapshot Ship, необязательную Target, доступные ускорение и торможение в км/с², скорость в км/с, темп поворота в град/с, MotionTimeMs и DeltaMs. FlightStep возвращает позу, новое состояние, пройденный путь в км и использованное время в мс. Статусы Pending, Running, Paused, Completed, Cancelled, Rejected и Failed не меняют значения CommandResultStatus.

## Implementation steps

1. `ShipEngineCommandTypes.cs` — Добавить константу FlightOrder со значением engine.flightOrder. Сохранить Orbit и старые строки.
2. `PlayerCommand.cs` — Добавить в конец необязательный FlightRequest? Flight = null. Для Route всегда использовать Points, включая одну точку. Не допускать одновременного задания Points и TargetWorldX/Y. Для объектов и прежних одиночных входов оставить TargetObjectId и TargetWorldX/Y.
3. `AuthoritativeSnapshot.cs` — Добавить в конец FlightState? Flight = null. Последний отказ остаётся в CommandResults отдельно от действующего режима.
4. `FlightContracts.cs` — Определить неизменяемые записи и строковые ключи режимов. Различать отсутствие параметра и ноль. Проверить пустое и заполненное множество точек в JSON, запретить нечисловые величины на границе чтения.
5. `Ep0055Us0001Tk0001Tests.cs` — Добавить проверки `RequestRoundTrip`, `MissingFieldsKeepLegacyShape`, `StateSeparatesRefusal`.

## Out of scope

Не менять правила торможения, выбора целей или сюжетных блокировок. Не изменять файлы других слоёв и нормативные документы.

## Invariants

Адрес и цель передаются явно. Старый пакет без новых полей должен читаться. Источник — `src/DeepSpaceSaga.Contracts/PlayerCommand.cs:6–34`.

Отмена снимает автоматическое управление. Чтобы погасить скорость, капитан использует Stop.

## Tests

Целевые критерии истории для проверки своей части результата

- **AC-1.** Выбрать объект Б, пока идёт манёвр к А. Простая смена выделения не переводит корабль на Б. Отказ по Б оставляет приказ к А. Попытка запустить снятый с панели Approach также отклоняется без замены А.
- **AC-2.** Отменить действующий поворот на середине участка. Положение, скорость и курс не скачут. Нет следующего шага от отменённой команды.
- **AC-3.** Повтор доставки того же приказа не добавляет эффекта. Новый осознанный приказ получает собственный результат. Отдельно различимы ожидание, исполнение, завершение, отмена и причина отказа.

Добавить отдельные методы [Fact] без параметров в `DeepSpaceSaga.Contracts.Tests.Ep0055Us0001Tk0001Tests`. Проверить сериализацию в обе стороны и чтение старого DTO без нового поля. Не добавлять зависимости от игровых проектов. Ориентир для тестовой среды — `tests/DeepSpaceSaga.Contracts.Tests/SpeedHoldContractTests.cs:14–26`.

Будущая проверка в отдельной сессии PowerShell 7 из корня DSS. При планировании не запускалась.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0055-us0001-tk0001/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:ArtifactsPath = "$run/build"
$env:UseArtifactsOutput = "true"
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Contracts.Tests/DeepSpaceSaga.Contracts.Tests.csproj -c Release --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
dotnet format src/DeepSpaceSaga.Contracts/DeepSpaceSaga.Contracts.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Contracts/ShipEngineCommandTypes.cs src/DeepSpaceSaga.Contracts/PlayerCommand.cs src/DeepSpaceSaga.Contracts/AuthoritativeSnapshot.cs src/DeepSpaceSaga.Contracts/FlightContracts.cs --report "$run/format-0"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
dotnet format tests/DeepSpaceSaga.Contracts.Tests/DeepSpaceSaga.Contracts.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Contracts.Tests/Ep0055Us0001Tk0001Tests.cs --report "$run/format-1"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
$dll = "$run/build/bin/DeepSpaceSaga.Contracts.Tests/release/DeepSpaceSaga.Contracts.Tests.dll"
$filter = 'FullyQualifiedName=DeepSpaceSaga.Contracts.Tests.Ep0055Us0001Tk0001Tests.RequestRoundTrip|FullyQualifiedName=DeepSpaceSaga.Contracts.Tests.Ep0055Us0001Tk0001Tests.MissingFieldsKeepLegacyShape|FullyQualifiedName=DeepSpaceSaga.Contracts.Tests.Ep0055Us0001Tk0001Tests.StateSeparatesRefusal'
$proc = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test',$dll,'--filter',$filter,'--results-directory',$run,'--logger','trx;LogFileName=focused.trx')
if (-not $proc.WaitForExit(300000)) { $proc.Kill($true); $proc.WaitForExit(); throw 'Timeout 300000 ms' }
if ($proc.ExitCode -ne 0) { throw 'Tests failed' }
$trx = [xml](Get-Content -Raw -LiteralPath "$run/focused.trx")
if ([int]$trx.TestRun.ResultSummary.Counters.passed -ne 3) { throw 'Missing or skipped test' }
```

## Definition of Done

- Изменения ограничены файлами из Code context. Выполнены все шаги, сохранены границы API и инварианты.
- Для AC-1, AC-2, AC-3 в пределах contracts зафиксированы ожидаемый и фактический результаты. Все именованные тесты обнаружены и прошли без пропусков.
- Сборка и проверка форматирования проходят. Исходные сбои воспроизведены и описаны отдельно, если они есть.
- Нет скрытых правок или открытых блокирующих решений. Приложены diff и путь к TRX. Проверка в игре оформляется отдельно владельцем.

## Self-containment check

Цель, исходные точки кода, разрешённые файлы, границы изменений и команды проверки перечислены выше. Первый тикет не требует других изменений. При несовпадении базы сверить указанные символы и зафиксировать расхождение в Board.
