---
epic: EP-0055-navigation-commands
story: EP-0055-US-0012-follow
ticket: EP-0055-US-0012-TK-0002-execute-follow
title: "Восстановить строй при изменении движения ведущего"
stage: implemented
layer: engine
test_project: DeepSpaceSaga.Engine.Tests
depends_on: [EP-0055-US-0012-TK-0001-formation-plan]
files_touched: 4
serves: [AC-1, AC-2, AC-3, AC-4]
created: 2026-12-14T16:13:12Z
previous_approval: workflow
revision: 4
approval: workflow
updated: 2026-12-17T08:47:24Z
---

# Восстановить строй при изменении движения ведущего

## Why

[US-0012](../EP-0055-US-0012-follow.md) · [EP-0055](../../Documentation.md) · Входные тикеты — [EP-0055/US-0012/TK-0001](../EP-0055-US-0012-TK-0001-formation-plan/EP-0055-US-0012-TK-0001-formation-plan.md).

Как капитан, я выбираю «Сопровождение → За кормой» и дистанцию за кормой ведущего. Корабль самостоятельно занимает место и поддерживает его на поворотах, при разгоне и торможении ведущего. Я вижу текущий разрыв и состояние удержания. В том же меню можно сменить положение.

Атомарно заменить свободное положение на следование. Не удваивать коррекцию и не включать старый Approach.

## Decisions

Историческое утверждение US-0012 от 2026-12-14T15:46:57Z — «утверждаю».

[Поручение D-4](../../Documentation.md#сокращение-команд) — сократить и оптимизировать команды.

2026-12-16T07:35:30Z · «Создай все без моего утверждения и дай мне результат как саммари сторис с пояснением того что в них». Поручение относится к подготовке полного плана. Индивидуального согласования содержания не было.

2026-12-17T08:47:24Z · D-5. «Давай переделаем эпик 55 по твоим рекомендациям. Обнови все сторисы и тикеты и проверь, что нужно изменить в эпике 56 с учетом новых команд.»

## Assumptions

Граница текущей истории. При следовании корабль сразу занимает позицию за целью и удерживает её. Достижение позиции не завершает приказ. Разового режима выхода за цель нет.

A-1. Применять подтверждённую позу на времени движения и передавать причину через состояние приказа или штатную квитанцию. Схема данных приведена в [US-0001/TK-0001](../../EP-0055-US-0001-orders/EP-0055-US-0001-TK-0001-flight-dto/EP-0055-US-0001-TK-0001-flight-dto.md).

## Code context

Пути от корня DSS. Исходные ориентиры сверены по рабочему дереву при HEAD `cb376a7fd`. Новые файлы зависимостей должны появиться к началу тикета.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.FlightOrders.cs` | Запланирован в `EP-0055-US-0001-TK-0003-orders` | Подключить Follow к проверке, прерыванию и продвижению приказа |
| `src/DeepSpaceSaga.Engine/SimulationEngine.Follow.cs` | Новый файл в этом тикете | Исполнять FormationPlan без завершения при достижении позиции |
| `src/DeepSpaceSaga.Engine/SimulationEngine.FlightSave.cs` | Запланирован в `EP-0055-US-0001-TK-0004-persist` | Сохранить последний определённый курс и отступ |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0055Us0012Tk0002Tests.cs` | Новый файл в этом тикете | Именованные тесты результата |

## Public API after the change

No API change. Изменения ограничены внутренней реализацией и тестами.

## Implementation steps

1. `SimulationEngine.FlightOrders.cs` — Подключить Follow к проверке, прерыванию и продвижению приказа. Сверять ID владельца и актуальность цели до каждого шага.
2. `SimulationEngine.Follow.cs` — Исполнять FormationPlan без завершения при достижении позиции. Учитывать изменение курса, скорости и остановку. При неизвестном курсе вернуть объяснение, при недостижимости предупредить, при потере контакта или ручном вводе прекратить. Запретить автоматический Dock.
3. `SimulationEngine.FlightSave.cs` — Сохранить последний определённый курс и отступ. Сравнить продолжение после загрузки во время стоянки ведущего.
4. `Ep0055Us0012Tk0002Tests.cs` — Добавить проверки `LeaderChangesSpeed`, `MissingHeading`, `UnreachableAndManualCancel`.
5. В пределах перечисленных файлов выполнить проверку D-5. Атомарно заменить свободное положение на следование. Не удваивать коррекцию и не включать старый Approach. В Ep0055Us0012Tk0002Tests.cs добавить отдельный [Fact] AsternSwitchEngine.

## Out of scope

Не менять управление ведущим и не начинать стыковку. Не изменять файлы других слоёв и нормативные документы.

## Invariants

Движок проверяет владельца, цель, модуль и ресурсы. Повторная доставка не повторяет эффект. Источник — `DB/Documentation/01-Requirements/EngineRequirements.md:50–66`.

Follow регулирует обе оси и продолжается после выхода на позицию. Для объекта без определимого курса предложить Keep Distance.

Сохраняются ограничения двигателя и действующие правила расхода топлива.

## Tests

Целевые критерии истории для проверки своей части результата

- **AC-1.** С места занять заданную позицию за кормой более медленного ведущего. На прямом контрольном участке удерживать её минимум 60 физических секунд. Допустимое расстояние от корабля до заданной позиции — большее из 100 м и 5% дистанции следования.
- **AC-2.** После плавного поворота, разгона или торможения достижимой цели восстановить строй. При остановке ведущего затормозить в заданной позиции, используя его последний определённый курс. Когда ведущий снова тронется, продолжить следование.
- **AC-3.** Если ведущий становится недостижимым, предупредить игрока. При потере наблюдения завершить приказ с объяснением. При ручном вмешательстве отменить следование без автоматического возобновления. Запрос стыковки не отправлять.

Добавить отдельные методы [Fact] без параметров в `DeepSpaceSaga.Engine.Tests.Ep0055Us0012Tk0002Tests`. Сравнить паузу, ×1 и ×100 в один момент движения. Сверить непрерывный проход с сохранением и продолжением. Проверить отсутствие двойного расхода, повторной доставки эффекта и новых управляющих импульсов отменённого приказа. Сохранить движение по инерции. Ориентир для тестовой среды — `tests/DeepSpaceSaga.Engine.Tests/EngineCommandTests.cs:197–244`.

- **AC-4.** `AsternSwitchEngine` — Атомарно заменить свободное положение на следование. Не удваивать коррекцию и не включать старый Approach.

**Общий сценарий.** Режим «За кормой» выбирается внутри сопровождения. После подтверждённой смены со свободной позиции остаётся один ведущий, а ошибка измеряется до позиции за ним. Отказ не сбрасывает прежний режим.

Будущая проверка из корня DSS. Предел дерева процесса 300000 мс.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0055-us0012-tk0002/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:ArtifactsPath = "$run/build"
$env:UseArtifactsOutput = "true"
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj -c Release --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
dotnet format src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Engine/SimulationEngine.FlightOrders.cs src/DeepSpaceSaga.Engine/SimulationEngine.Follow.cs src/DeepSpaceSaga.Engine/SimulationEngine.FlightSave.cs --report "$run/format-0"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
dotnet format tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Engine.Tests/Ep0055Us0012Tk0002Tests.cs --report "$run/format-1"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
$dll = "$run/build/bin/DeepSpaceSaga.Engine.Tests/release/DeepSpaceSaga.Engine.Tests.dll"
$filter = 'FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0012Tk0002Tests.LeaderChangesSpeed|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0012Tk0002Tests.MissingHeading|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0012Tk0002Tests.UnreachableAndManualCancel|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0012Tk0002Tests.AsternSwitchEngine'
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

Новый приказ проверяет доступность и скорость ведущего до замены. Без наблюдавшегося движения курс неизвестен. При остановке и загрузке продолжается прежнее следование.

Release DeepSpaceSaga.Engine.Tests, dotnet format whitespace --folder --include (изменённые C#), git diff --check — PASS. Тесты NOT RUN до общего прогона US-0012. Игра — оператор.

Проверка истории на 87dc4fef45041a550c726d7764c8902854f022c6 — PASS для 4 именованных методов. См. [реестр](../../Tickets.md). Игровая проверка открыта.
