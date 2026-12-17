---
epic: EP-0055-navigation-commands
story: EP-0055-US-0011-distance
ticket: EP-0055-US-0011-TK-0002-execute-keepdistance
title: "Продолжать удержание после входа в диапазон"
stage: implemented
layer: engine
test_project: DeepSpaceSaga.Engine.Tests
depends_on: [EP-0055-US-0011-TK-0001-range-plan]
files_touched: 4
serves: [AC-1, AC-2, AC-3, AC-4]
created: 2026-12-14T16:13:12Z
previous_approval: workflow
revision: 4
approval: workflow
updated: 2026-12-17T08:47:24Z
---

# Продолжать удержание после входа в диапазон

## Why

[US-0011](../EP-0055-US-0011-distance.md) · [EP-0055](../../Documentation.md) · Входные тикеты — [EP-0055/US-0011/TK-0001](../EP-0055-US-0011-TK-0001-range-plan/EP-0055-US-0011-TK-0001-range-plan.md).

Как капитан, я выбираю «Сопровождение → Свободное» и нужную дальность. Корабль сокращает или увеличивает разрыв и затем удерживает его с любой удобной стороны. Прерывать режим после первого достижения дистанции не нужно. Я выбираю свободное положение в меню сопровождения.

Переход в диапазон меняет фазу на удержание, не завершает приказ и не запускает новый запрос.

## Decisions

Историческое утверждение US-0011 от 2026-12-14T15:45:21Z — «утверждаю».

[Поручение D-4](../../Documentation.md#сокращение-команд) — сократить и оптимизировать команды.

2026-12-16T07:35:30Z · «Создай все без моего утверждения и дай мне результат как саммари сторис с пояснением того что в них». Поручение относится к подготовке полного плана. Индивидуального согласования содержания не было.

2026-12-17T08:47:24Z · D-5. «Давай переделаем эпик 55 по твоим рекомендациям. Обнови все сторисы и тикеты и проверь, что нужно изменить в эпике 56 с учетом новых команд.»

## Assumptions

Граница текущей истории. Удержание интервала само устраняет и слишком малую, и слишком большую дальность. Завершение коррекции оставляет удержание включённым. Разового отхода до порога нет.

A-1. Применять подтверждённую позу на времени движения и передавать причину через состояние приказа или штатную квитанцию. Схема данных приведена в [US-0001/TK-0001](../../EP-0055-US-0001-orders/EP-0055-US-0001-TK-0001-flight-dto/EP-0055-US-0001-TK-0001-flight-dto.md).

## Code context

Пути от корня DSS. Исходные ориентиры сверены по рабочему дереву при HEAD `cb376a7fd`. Новые файлы зависимостей должны появиться к началу тикета.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.FlightOrders.cs` | Запланирован в `EP-0055-US-0001-TK-0003-orders` | Подключить KeepDistance к проверке, прерыванию и продвижению приказа |
| `src/DeepSpaceSaga.Engine/SimulationEngine.KeepDistance.cs` | Новый файл в этом тикете | Передавать в RangePlan состояние коррекции и фактическое движение центра |
| `src/DeepSpaceSaga.Engine/SimulationEngine.FlightSave.cs` | Запланирован в `EP-0055-US-0001-TK-0004-persist` | Сохранить дистанцию, фазу коррекции и состояние относительного движения |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0055Us0011Tk0002Tests.cs` | Новый файл в этом тикете | Именованные тесты результата |

## Public API after the change

No API change. Изменения ограничены внутренней реализацией и тестами.

## Implementation steps

1. `SimulationEngine.FlightOrders.cs` — Подключить KeepDistance к проверке, прерыванию и продвижению приказа. Сверять ID владельца и актуальность цели до каждого шага.
2. `SimulationEngine.KeepDistance.cs` — Передавать в RangePlan состояние коррекции и фактическое движение центра. Поддерживать режим после входа в допуск. При доказанной невозможности выдать ошибку дальности и причину. Потеря цели и отмена останавливают коррекцию до следующего шага.
3. `SimulationEngine.FlightSave.cs` — Сохранить дистанцию, фазу коррекции и состояние относительного движения. Проверить загрузку между двумя порогами.
4. `Ep0055Us0011Tk0002Tests.cs` — Добавить проверки `HoldForSixtySeconds`, `MovingCenter`, `CancelOrLoseTarget`.
5. В пределах перечисленных файлов выполнить проверку D-5. Переход в диапазон меняет фазу на удержание, не завершает приказ и не запускает новый запрос. В Ep0055Us0011Tk0002Tests.cs добавить отдельный [Fact] FreePositionEngine.

## Out of scope

Не назначать обязательную сторону или позицию за кормой. Не изменять файлы других слоёв и нормативные документы.

## Invariants

Движок проверяет владельца, цель, модуль и ресурсы. Повторная доставка не повторяет эффект. Источник — `DB/Documentation/01-Requirements/EngineRequirements.md:50–66`.

Дальность измеряется между центрами объектов. Сторона относительно курса цели свободна. Расход топлива подчиняется действующим правилам.

Допустимое отклонение — 5% заданной дистанции, минимум 100 м. Коррекция начинается, когда абсолютная ошибка превышает допуск, и завершается, когда ошибка уменьшается до половины допуска. Для 5 км эти пороги равны 250 и 125 м соответственно.

## Tests

Целевые критерии истории для проверки своей части результата

- **AC-1.** При заданных 5 км проверить старт в 2 и 8 км. В обоих случаях корабль входит в диапазон 4,75–5,25 км и удерживает его на контрольной траектории минимум 60 физических секунд без постоянного переключения разгона и торможения. После проверки режим продолжает работать.
- **AC-2.** При плавном смещении цели корабль корректирует курс и скорость. Выход за корму не обязателен. Разворот цели на месте не вынуждает корабль обходить её.
- **AC-3.** При невозможности удержания показаны ошибка дистанции и причина завершения. Смена выделения не меняет цель. Отмена или потеря цели немедленно прекращает дальнейшие коррекции.

Добавить отдельные методы [Fact] без параметров в `DeepSpaceSaga.Engine.Tests.Ep0055Us0011Tk0002Tests`. Сравнить паузу, ×1 и ×100 в один момент движения. Сверить непрерывный проход с сохранением и продолжением. Проверить отсутствие двойного расхода, повторной доставки эффекта и новых управляющих импульсов отменённого приказа. Сохранить движение по инерции. Ориентир для тестовой среды — `tests/DeepSpaceSaga.Engine.Tests/EngineCommandTests.cs:197–244`.

- **AC-4.** `FreePositionEngine` — Переход в диапазон меняет фазу на удержание, не завершает приказ и не запускает новый запрос.

**Общий сценарий.** В «Сопровождении» выбрать «Свободное». После выхода на дистанцию режим остаётся активным, в отличие от одноразового сближения. Поворот цели на месте не навязывает обход.

Будущая проверка из корня DSS. Предел дерева процесса 300000 мс.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0055-us0011-tk0002/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:ArtifactsPath = "$run/build"
$env:UseArtifactsOutput = "true"
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj -c Release --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
dotnet format src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Engine/SimulationEngine.FlightOrders.cs src/DeepSpaceSaga.Engine/SimulationEngine.KeepDistance.cs src/DeepSpaceSaga.Engine/SimulationEngine.FlightSave.cs --report "$run/format-0"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
dotnet format tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Engine.Tests/Ep0055Us0011Tk0002Tests.cs --report "$run/format-1"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
$dll = "$run/build/bin/DeepSpaceSaga.Engine.Tests/release/DeepSpaceSaga.Engine.Tests.dll"
$filter = 'FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0011Tk0002Tests.HoldForSixtySeconds|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0011Tk0002Tests.MovingCenter|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0011Tk0002Tests.CancelOrLoseTarget|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0011Tk0002Tests.FreePositionEngine'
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

Движок сохраняет цель, фазу коррекции и относительную скорость. Невыполнимый режим сообщает ошибку дистанции и причину. Отмена снимает управление.

Release DeepSpaceSaga.Engine.Tests, dotnet format whitespace --folder --include (изменённые C#), git diff --check — PASS. Тесты NOT RUN до общего прогона US-0011. Игра — оператор.

Проверка истории на 42ea0f851b26f95fc648e9dde022975c3cf856df — PASS для 4 именованных методов. См. [реестр](../../Tickets.md). Игровая проверка открыта.
