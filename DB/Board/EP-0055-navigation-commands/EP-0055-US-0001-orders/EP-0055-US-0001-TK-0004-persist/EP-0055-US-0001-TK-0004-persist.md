---
epic: EP-0055-navigation-commands
story: EP-0055-US-0001-orders
ticket: EP-0055-US-0001-TK-0004-persist
title: "Сохранить подтверждённую команду вместе с миром"
stage: implemented
layer: engine
test_project: DeepSpaceSaga.Engine.Tests
depends_on: [EP-0055-US-0001-TK-0003-orders]
files_touched: 5
serves: [AC-1, AC-2, AC-3, AC-4]
created: 2026-12-14T16:13:12Z
previous_approval: workflow
revision: 4
approval: workflow
updated: 2026-12-17T08:47:24Z
---

# Сохранить подтверждённую команду вместе с миром

## Why

[US-0001](../EP-0055-US-0001-orders.md) · [EP-0055](../../Documentation.md) · Входные тикеты — [EP-0055/US-0001/TK-0003](../EP-0055-US-0001-TK-0003-orders/EP-0055-US-0001-TK-0003-orders.md).

Как капитан, я получаю один и тот же приказ из карточки, карты или журнала при одинаковых параметрах. Я вижу текущую команду, её цель, состояние и ожидаемое завершение. Я могу снять автоматическое управление и продолжить полёт с фактической позиции. Если новый приказ отклонён, прежний сохраняется. Я различаю черновик и принятый приказ.

Восстанавливать вариант финиша, ID цели, потолок, режим сопровождения и остаток манёвра. У старого сообщения без расширений сохранить исходную семантику.

## Decisions

Историческое утверждение US-0001 от 2026-12-14T15:30:36Z — «подтверждаю».

[Поручение D-4](../../Documentation.md#сокращение-команд) — сократить и оптимизировать команды.

2026-12-16T07:35:30Z · «Создай все без моего утверждения и дай мне результат как саммари сторис с пояснением того что в них». Поручение относится к подготовке полного плана. Индивидуального согласования содержания не было.

2026-12-17T08:47:24Z · D-5. «Давай переделаем эпик 55 по твоим рекомендациям. Обнови все сторисы и тикеты и проверь, что нужно изменить в эпике 56 с учетом новых команд.»

## Assumptions

Граница текущей истории. У каждого игрового результата один тип приказа и один активный экземпляр. Проверить, что отказ, повтор и вызов через другой вход не порождают параллельных обработчиков. Старый Approach доступен только при загрузке ранее начатого полёта. Внутренний сценарный вызов перевести на общий автодок в US-0014 до отключения прежнего пути.

A-1. Совместимое расширение Save22 полем flight с состоянием FlightState и данными осей. Отсутствие поля означает старую запись. Схема данных приведена в [US-0001/TK-0001](../../EP-0055-US-0001-orders/EP-0055-US-0001-TK-0001-flight-dto/EP-0055-US-0001-TK-0001-flight-dto.md).

## Code context

Пути от корня DSS. Исходные ориентиры сверены по рабочему дереву при HEAD `cb376a7fd`. Новые файлы зависимостей должны появиться к началу тикета.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/Scenario/ScenarioData.cs` | `src/DeepSpaceSaga.Engine/Scenario/ScenarioData.cs:90` · Данные мира GameStateData | Добавить необязательную секцию полёта к GameStateData с подтверждённым состоянием, временем шага, курсом, идентификаторами и данными независимых осей |
| `src/DeepSpaceSaga.Engine/SimulationEngine.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.cs:3674` · Продвижение времени и границ движения | Захватить секцию после обработки ожидающих команд в CaptureSaveStateCore |
| `src/DeepSpaceSaga.Engine/SimulationEngine.FlightSave.cs` | Новый файл в этом тикете | Проверить конечность величин, допустимость фазы, адрес, индекс и согласованность времени |
| `src/DeepSpaceSaga.Engine/Scenario/ScenarioLoader.cs` | `src/DeepSpaceSaga.Engine/Scenario/ScenarioLoader.cs:362` · Проверка совместимости и данных мира | Включить проверку необязательной секции в загрузку |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0055Us0001Tk0004Tests.cs` | Новый файл в этом тикете | Именованные тесты результата |

## Public API after the change

Планируемое поле GameStateData.flight (необязательное) содержит FlightState и продолжение независимых осей. Save22 без этого поля читается прежним путём.

## Implementation steps

1. `ScenarioData.cs` — Добавить необязательную секцию полёта к GameStateData с подтверждённым состоянием, временем шага, курсом, идентификаторами и данными независимых осей. Отсутствие секции допустимо.
2. `SimulationEngine.cs` — Захватить секцию после обработки ожидающих команд в CaptureSaveStateCore. Подготовить восстановление до замены мира в LoadScenarioCore. Сопоставить старый цикл с единственным владельцем движения.
3. `SimulationEngine.FlightSave.cs` — Проверить конечность величин, допустимость фазы, адрес, индекс и согласованность времени. Не дублировать старую траекторию или проведённое списание. Клавиши не восстанавливать.
4. `ScenarioLoader.cs` — Включить проверку необязательной секции в загрузку. Не менять допустимые версии и путь миграции старых слотов.
5. `Ep0055Us0001Tk0004Tests.cs` — Добавить проверки `PendingAppliedOnce`, `SaveMidTurn`, `RejectedStateIsAtomic`.

Для нового запроса navigation.approach вернуть отказ до смены активного приказа. Старое выполнение из слота продолжает работать. Проверить обе ветви в тестовом файле тикета. Для повторной доставки по ID вернуть прежний результат.
6. В пределах перечисленных файлов выполнить проверку D-5. Восстанавливать вариант финиша, ID цели, потолок, режим сопровождения и остаток манёвра. У старого сообщения без расширений сохранить исходную семантику. В Ep0055Us0001Tk0004Tests.cs добавить отдельный [Fact] SingleIntentEngine.

## Out of scope

Не менять правила торможения, выбора целей или сюжетных блокировок. Не изменять файлы других слоёв и нормативные документы.

## Invariants

Движок проверяет владельца, цель, модуль и ресурсы. Повторная доставка не повторяет эффект. Источник — `DB/Documentation/01-Requirements/EngineRequirements.md:50–66`.

Отмена снимает автоматическое управление. Чтобы погасить скорость, капитан использует Stop.

## Tests

Целевые критерии истории для проверки своей части результата

- **AC-1.** Выбрать объект Б, пока идёт манёвр к А. Простая смена выделения не переводит корабль на Б. Отказ по Б оставляет приказ к А. Попытка запустить снятый с панели Approach также отклоняется без замены А.
- **AC-2.** Отменить действующий поворот на середине участка. Положение, скорость и курс не скачут. Нет следующего шага от отменённой команды.
- **AC-3.** Повтор доставки того же приказа не добавляет эффекта. Новый осознанный приказ получает собственный результат. Отдельно различимы ожидание, исполнение, завершение, отмена и причина отказа.

Добавить отдельные методы [Fact] без параметров в `DeepSpaceSaga.Engine.Tests.Ep0055Us0001Tk0004Tests`. Сравнить паузу, ×1 и ×100 в один момент движения. Сверить непрерывный проход с сохранением и продолжением. Проверить отсутствие двойного расхода, повторной доставки эффекта и новых управляющих импульсов отменённого приказа. Сохранить движение по инерции. Ориентир для тестовой среды — `tests/DeepSpaceSaga.Engine.Tests/EngineCommandTests.cs:197–244`.

- **AC-4.** `SingleIntentEngine` — Восстанавливать вариант финиша, ID цели, потолок, режим сопровождения и остаток манёвра. У старого сообщения без расширений сохранить исходную семантику.

**Общий сценарий.** Выбрать «Встречу» в меню корабля и в «Перехвате». При одинаковой цели и параметрах запросы эквивалентны. У одного приказа один ID даже при переходе от маршрута к финальному действию. Новая попытка с несовместимым финишем не снимает принятый приказ.

Будущая проверка из корня DSS. Предел дерева процесса 300000 мс.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0055-us0001-tk0004/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:ArtifactsPath = "$run/build"
$env:UseArtifactsOutput = "true"
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj -c Release --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
dotnet format src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Engine/Scenario/ScenarioData.cs src/DeepSpaceSaga.Engine/SimulationEngine.cs src/DeepSpaceSaga.Engine/SimulationEngine.FlightSave.cs src/DeepSpaceSaga.Engine/Scenario/ScenarioLoader.cs --report "$run/format-0"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
dotnet format tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Engine.Tests/Ep0055Us0001Tk0004Tests.cs --report "$run/format-1"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
$dll = "$run/build/bin/DeepSpaceSaga.Engine.Tests/release/DeepSpaceSaga.Engine.Tests.dll"
$filter = 'FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0001Tk0004Tests.PendingAppliedOnce|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0001Tk0004Tests.SaveMidTurn|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0001Tk0004Tests.RejectedStateIsAtomic|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0001Tk0004Tests.SingleIntentEngine'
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

Необязательная секция flight в Save22. Проверка адреса, диапазонов, типа маршрута и паузы выполняется до установки мира. Для слотов без секции состояние пусто.

Release DeepSpaceSaga.Engine.Tests, dotnet format whitespace --folder --include (изменённые C#), git diff --check — PASS. Тесты NOT RUN до общего прогона US-0001. Игра — оператор.

Проверка истории на 7f548998fa7e27719e091648dca991765016e2bf — PASS для 4 именованных методов. См. [реестр](../../Tickets.md). Игровая проверка открыта.

Проверка истории на 7e48b9578a1d1ac789d105df9eb557bdbb053323 — PASS для 4 именованных методов. См. [реестр](../../Tickets.md). Игровая проверка открыта.

Проверка истории на 59bc5f25b6c08671daa10a0e3212cf0e9a632192 — PASS для 4 именованных методов. См. [реестр](../../Tickets.md). Игровая проверка открыта.
