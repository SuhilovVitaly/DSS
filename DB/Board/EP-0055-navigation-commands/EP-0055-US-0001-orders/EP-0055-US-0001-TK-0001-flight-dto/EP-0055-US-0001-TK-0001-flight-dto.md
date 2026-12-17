---
epic: EP-0055-navigation-commands
story: EP-0055-US-0001-orders
ticket: EP-0055-US-0001-TK-0001-flight-dto
title: "Связать приказ, цель и наблюдаемое состояние"
stage: implemented
layer: contracts
test_project: DeepSpaceSaga.Contracts.Tests
depends_on: []
files_touched: 5
serves: [AC-1, AC-2, AC-3, AC-4]
created: 2026-12-14T16:13:12Z
previous_approval: workflow
revision: 4
approval: workflow
updated: 2026-12-17T08:47:24Z
---

# Связать приказ, цель и наблюдаемое состояние

## Why

[US-0001](../EP-0055-US-0001-orders.md) · [EP-0055](../../Documentation.md) · Входные тикеты — нет.

Как капитан, я получаю один и тот же приказ из карточки, карты или журнала при одинаковых параметрах. Я вижу текущую команду, её цель, состояние и ожидаемое завершение. Я могу снять автоматическое управление и продолжить полёт с фактической позиции. Если новый приказ отклонён, прежний сохраняется. Я различаю черновик и принятый приказ.

Развести тип приказа, режим встречи, способ задания дистанции и конечное действие. Задать совместимые значения по умолчанию для старых сообщений.

## Decisions

Историческое утверждение US-0001 от 2026-12-14T15:30:36Z — «подтверждаю».

[Поручение D-4](../../Documentation.md#сокращение-команд) — сократить и оптимизировать команды.

2026-12-16T07:35:30Z · «Создай все без моего утверждения и дай мне результат как саммари сторис с пояснением того что в них». Поручение относится к подготовке полного плана. Индивидуального согласования содержания не было.

2026-12-17T08:47:24Z · D-5. «Давай переделаем эпик 55 по твоим рекомендациям. Обнови все сторисы и тикеты и проверь, что нужно изменить в эпике 56 с учетом новых команд.»

## Assumptions

Граница текущей истории. У каждого игрового результата один тип приказа и один активный экземпляр. Проверить, что отказ, повтор и вызов через другой вход не порождают параллельных обработчиков. Старый Approach доступен только при загрузке ранее начатого полёта. Внутренний сценарный вызов перевести на общий автодок в US-0014 до отключения прежнего пути.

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

Предлагаемая схема Contracts. FlightRequest(Mode, SpeedMps?, DistanceKm?, Clockwise?, Points, FinalMode?, ExpectedId?, HeadingDeg?, InterceptKind?, RadiusSource?, ObjectiveId?, LimitMps?, LimitPercent?, SlowOnArrival?, PauseInZone?) с ImmutableArray<FlightPoint> и FlightPoint(double? X, double? Y, string? ObjectId = null) в единицах карты. Mode принимает SetSpeed, Route, AlignTo, MatchVelocity, Intercept, KeepDistance, Follow, OrbitObject, AutoDock, Escape и служебные Cancel, Pause, Resume, EditLimit. Route принимает 1–16 точек с FinalMode = StopAtEnd, PassThrough, Near, Dock или Follow. Stop — SetSpeed(0). Для частичной синхронизации и ручного Dock использовать штатные входы. Старый engine.orbit означает пролёт, navigation.approach допустим только при восстановлении. Запретить новые запросы удалённых команд до замены текущего приказа. FlightState хранит ID и адрес приказа, запрос, объект или X/Y, оси, статус, фазу, причину, остаток времени шага, индекс точки, курс ведущего, ошибку, относительную скорость, время без прогресса, признак коррекции, точку и время встречи, доступность Auto Dock с причиной, радиус допуска Dock, горизонт поиска в мс, предел скорости, прогресс траектории и ID запроса Dock. Необязательные величины допускают null. FlightFrame объединяет FlightState, ObjectMotionSnapshot Ship, необязательную Target, доступные ускорение и торможение в км/с², скорость в км/с, темп поворота в град/с, MotionTimeMs и DeltaMs. FlightStep возвращает позу, новое состояние, пройденный путь в км и использованное время в мс. Статусы Pending, Running, Paused, Completed, Cancelled, Rejected и Failed не меняют значения CommandResultStatus.

D-5. Для Intercept вариант Fast (по умолчанию) либо Match. В маршруте последний FlightPoint допускает ObjectId вместо пары X/Y. Проверять исключающее ИЛИ и обязательность координат для промежуточных точек. При Near использовать RadiusSource = Objective с проверенным ObjectiveId или Manual с DistanceKm > 0. Угловой AlignTo принимает только HeadingDeg. Предел указывается либо в м/с, либо в процентах, оба отсутствуют для MAX. Оба флага помощи по умолчанию false. EditLimit адресуется по ExpectedId. Добавить в FlightState остаток интервала отхода в мс, отметки сработавших границ, код причины смены темпа и необязательное продолжение прерванного маршрута без вложенных продолжений. Сохранить ID маршрута при смене фазы. Новые поля необязательны для чтения старых сообщений.

## Implementation steps

1. `ShipEngineCommandTypes.cs` — Добавить константу FlightOrder со значением engine.flightOrder. Сохранить Orbit и старые строки.
2. `PlayerCommand.cs` — Добавить в конец необязательный FlightRequest? Flight = null. Для Route всегда использовать Points, включая одну точку. Координатный Near допускает радиус задания с проверенным ID или ручной радиус. Для Dock и Follow требуется ObjectId на последнем слоте. Не допускать одновременного задания Points и TargetWorldX/Y. Для объектов и прежних одиночных входов оставить TargetObjectId и TargetWorldX/Y.
3. `AuthoritativeSnapshot.cs` — Добавить в конец FlightState? Flight = null. Последний отказ остаётся в CommandResults отдельно от действующего режима.
4. `FlightContracts.cs` — Определить неизменяемые записи и строковые ключи режимов. Различать отсутствие параметра и ноль. Проверить матрицу совместимости режима, назначения и действия по прибытии. Проверить пустое и заполненное множество точек в JSON, запретить нечисловые величины на границе чтения.
5. `Ep0055Us0001Tk0001Tests.cs` — Добавить проверки `RequestRoundTrip`, `MissingFieldsKeepLegacyShape`, `StateSeparatesRefusal`.
6. В пределах перечисленных файлов выполнить проверку D-5. Развести тип приказа, режим встречи, способ задания дистанции и конечное действие. Задать совместимые значения по умолчанию для старых сообщений. В Ep0055Us0001Tk0001Tests.cs добавить отдельный [Fact] SingleIntentContract.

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

- **AC-4.** `SingleIntentContract` — Развести тип приказа, режим встречи, способ задания дистанции и конечное действие. Задать совместимые значения по умолчанию для старых сообщений.

**Общий сценарий.** Выбрать «Встречу» в меню корабля и в «Перехвате». При одинаковой цели и параметрах запросы эквивалентны. У одного приказа один ID даже при переходе от маршрута к финальному действию. Новая попытка с несовместимым финишем не снимает принятый приказ.

Будущая проверка из корня DSS. Предел дерева процесса 300000 мс.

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
$filter = 'FullyQualifiedName=DeepSpaceSaga.Contracts.Tests.Ep0055Us0001Tk0001Tests.RequestRoundTrip|FullyQualifiedName=DeepSpaceSaga.Contracts.Tests.Ep0055Us0001Tk0001Tests.MissingFieldsKeepLegacyShape|FullyQualifiedName=DeepSpaceSaga.Contracts.Tests.Ep0055Us0001Tk0001Tests.StateSeparatesRefusal|FullyQualifiedName=DeepSpaceSaga.Contracts.Tests.Ep0055Us0001Tk0001Tests.SingleIntentContract'
$proc = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test',$dll,'--filter',$filter,'--results-directory',$run,'--logger','trx;LogFileName=focused.trx')
if (-not $proc.WaitForExit(300000)) { $proc.Kill($true); $proc.WaitForExit(); throw 'Timeout 300000 ms' }
if ($proc.ExitCode -ne 0) { throw 'Tests failed' }
$trx = [xml](Get-Content -Raw -LiteralPath "$run/focused.trx")
if ([int]$trx.TestRun.ResultSummary.Counters.passed -ne 4) { throw 'Missing or skipped test' }
```

## Definition of Done

- Изменения ограничены файлами из Code context. Выполнены все шаги, сохранены границы API и инварианты.
- Для AC-1, AC-2, AC-3, AC-4 в пределах contracts зафиксированы ожидаемый и фактический результаты. Все именованные тесты обнаружены и прошли без пропусков.
- Сборка и проверка форматирования проходят. Исходные сбои воспроизведены и описаны отдельно, если они есть.
- Нет скрытых правок или открытых блокирующих решений. Приложены diff и путь к TRX. Проверка в игре оформляется отдельно владельцем.

## Self-containment check

Цель, исходные точки кода, разрешённые файлы, границы изменений и команды проверки перечислены выше. Первый тикет не требует других изменений. При несовпадении базы сверить указанные символы и зафиксировать расхождение в Board.

## Исполнение

Добавлены неизменяемые запрос, состояние и общая входная модель шага. Проверка формы различает координаты и живой объект. Изменение параметров мира остаётся за Engine.

Release DeepSpaceSaga.Contracts.Tests, dotnet format whitespace --folder --include (изменённые C#), git diff --check — PASS. Тесты NOT RUN до общего прогона US-0001. Игра — оператор.

Проверка истории на 7f548998fa7e27719e091648dca991765016e2bf — PASS для 4 именованных методов. См. [реестр](../../Tickets.md). Игровая проверка открыта.

Проверка истории на 7e48b9578a1d1ac789d105df9eb557bdbb053323 — PASS для 4 именованных методов. См. [реестр](../../Tickets.md). Игровая проверка открыта.

Проверка истории на 59bc5f25b6c08671daa10a0e3212cf0e9a632192 — PASS для 4 именованных методов. См. [реестр](../../Tickets.md). Игровая проверка открыта.
