---
epic: EP-0055-navigation-commands
story: EP-0055-US-0017-resume
ticket: EP-0055-US-0017-TK-0001-restore-matrix
title: "Сверить непрерывный полёт и загрузку для всех режимов"
stage: implemented
layer: engine
test_project: DeepSpaceSaga.Engine.Tests
depends_on: [EP-0055-US-0016-TK-0004-locales]
files_touched: 4
serves: [AC-1, AC-3, AC-4]
created: 2026-12-14T16:13:12Z
previous_approval: workflow
revision: 4
approval: workflow
updated: 2026-12-17T08:47:24Z
---

# Сверить непрерывный полёт и загрузку для всех режимов

## Why

[US-0017](../EP-0055-US-0017-resume.md) · [EP-0055](../../Documentation.md) · Входные тикеты — [EP-0055/US-0016/TK-0004](../../EP-0055-US-0016-panel/EP-0055-US-0016-TK-0004-locales/EP-0055-US-0016-TK-0004-locales.md).

Как игрок, я сохраняю рейс в повороте, при торможении, на облёте или между точками и продолжаю его после загрузки. Ранее сохранённые команды сохраняют исходный смысл. Я не получаю повторных платежей и запросов. Прерванное задание ждёт моего решения.

Различать активный манёвр и сохранённый приостановленный маршрут. Восстановить конечную ссылку, режим встречи, лимит и отметки событий по ID.

## Decisions

Историческое утверждение US-0017 от 2026-12-14T15:53:52Z — «утверждаю».

[Поручение D-4](../../Documentation.md#сокращение-команд) — сократить и оптимизировать команды.

2026-12-16T07:35:30Z · «Создай все без моего утверждения и дай мне результат как саммари сторис с пояснением того что в них». Поручение относится к подготовке полного плана. Индивидуального согласования содержания не было.

2026-12-17T08:47:24Z · D-5. «Давай переделаем эпик 55 по твоим рекомендациям. Обнови все сторисы и тикеты и проверь, что нужно изменить в эпике 56 с учетом новых команд.»

## Assumptions

Граница текущей истории. Сохранять единственный экземпляр маршрута для любой длины и целевой скорости для любого значения. Старый Approach дочитывать до завершения или явного прерывания, повторный запуск исключён.

A-1. Применять подтверждённую позу на времени движения и передавать причину через состояние приказа или штатную квитанцию. Схема данных приведена в [US-0001/TK-0001](../../EP-0055-US-0001-orders/EP-0055-US-0001-TK-0001-flight-dto/EP-0055-US-0001-TK-0001-flight-dto.md).

## Code context

Пути от корня DSS. Исходные ориентиры сверены по рабочему дереву при HEAD `cb376a7fd`. Новые файлы зависимостей должны появиться к началу тикета.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.FlightSave.cs` | Запланирован в `EP-0055-US-0001-TK-0004-persist` | Проверить матрицу истории по полям на границе и между шагами |
| `src/DeepSpaceSaga.Engine/SimulationEngine.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.cs:3674` · Продвижение времени и границ движения | Проверить единый момент сохранения, захват незавершённого интервала и продолжение до одного времени |
| `tests/DeepSpaceSaga.Engine.Tests/SaveLoadContinuityTests.cs` | `tests/DeepSpaceSaga.Engine.Tests/SaveLoadContinuityTests.cs:13` · Проверки непрерывности мира | Добавить общий сценарий сравнения двух проходов по позе, фазе, индексу, расходу, квитанциям и диалогу |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0055Us0017Tk0001Tests.cs` | Новый файл в этом тикете | Именованные тесты результата |

## Public API after the change

No API change. Изменения ограничены внутренней реализацией и тестами.

## Implementation steps

1. `SimulationEngine.FlightSave.cs` — Проверить матрицу истории по полям на границе и между шагами. Восстановить только подтверждённое состояние. Не повторять запрос и финансовый эффект. Исключить удержание и Shift.
2. `SimulationEngine.cs` — Проверить единый момент сохранения, захват незавершённого интервала и продолжение до одного времени. При расхождении исправить порядок установки часов и состояния полёта.
3. `SaveLoadContinuityTests.cs` — Добавить общий сценарий сравнения двух проходов по позе, фазе, индексу, расходу, квитанциям и диалогу. Прогнать каждую строку матрицы.
4. `Ep0055Us0017Tk0001Tests.cs` — Добавить проверки `AxesAndPointOrders`, `TrackingAndOrbit`, `PendingDockAndRoute`.
5. В пределах перечисленных файлов выполнить проверку D-5. Различать активный манёвр и сохранённый приостановленный маршрут. Восстановить конечную ссылку, режим встречи, лимит и отметки событий по ID. В Ep0055Us0017Tk0001Tests.cs добавить отдельный [Fact] RestoreOrderEngine.

### Состояние, восстанавливаемое после загрузки

| Команда | Что сохраняется |
|---|---|
| Set Speed | Текущая и заданная скорость, этап разгона или торможения |
| Align To | Цель и состояние разворота |
| Синхронизация | Цель, выбранные составляющие и состояние согласования |
| Старый Approach | Только восстановление прежнего маршрута, цели и прогресса. После завершения убрать из карточки |
| Intercept | Цель и параметры перехвата |
| Keep Distance | Цель, дистанция и состояние удержания |
| Follow | Ведущий, дистанция и состояние следования |
| Orbit Object | Центр, радиус, скорость и направление облёта |
| Auto Dock | Станция, этап сближения и состояние запроса |
| Маршрут | 1–16 слотов, ID объекта финиша, способ задания дальности, порядок, прогресс, фаза и пауза |
| Встреча или сближение | Цель, допуск, источник радиуса, остаток поиска, стадия согласования |
| Отход | Наблюдаемый противник, остаток попытки, сохранённая пауза маршрута |
| Общие параметры | Угол, вид и значение потолка, настройки темпа и уже обработанные события. Прогноз пересчитать |

## Out of scope

Не расширять правила записи временной боевой сессии. Не изменять файлы других слоёв и нормативные документы.

## Invariants

Движок проверяет владельца, цель, модуль и ресурсы. Повторная доставка не повторяет эффект. Источник — `DB/Documentation/01-Requirements/EngineRequirements.md:50–66`.

Сохранение нового приказа проверяется уже в истории команды. Здесь проверяется сквозная совместимость. Не менять правила сохранения временного боя.

## Tests

Целевые критерии истории для проверки своей части результата

- **AC-1.** Сравнить непрерывный проход и загрузку на границе и между шагами каждого семейства команд. В одинаковый момент игрового времени совпадают координаты, скорость, направление, данные из таблицы и фактические списания. Загрузка не вызывает скачка движения, повторного расхода топлива или повторной финансовой операции.
- **AC-3.** При загрузке Auto Dock в ожидании решения сохранить текущий запрос без повторной отправки. Приостановленный маршрут остаётся на паузе до команды игрока. Проверить полёт после ручного вмешательства. Удержание клавиш и разгон по Shift не восстанавливаются.

Добавить отдельные методы [Fact] без параметров в `DeepSpaceSaga.Engine.Tests.Ep0055Us0017Tk0001Tests`. Сравнить паузу, ×1 и ×100 в один момент движения. Сверить непрерывный проход с сохранением и продолжением. Проверить отсутствие двойного расхода, повторной доставки эффекта и новых управляющих импульсов отменённого приказа. Сохранить движение по инерции. Ориентир для тестовой среды — `tests/DeepSpaceSaga.Engine.Tests/EngineCommandTests.cs:197–244`.

- **AC-4.** `RestoreOrderEngine` — Различать активный манёвр и сохранённый приостановленный маршрут. Восстановить конечную ссылку, режим встречи, лимит и отметки событий по ID.

**Общий сценарий.** Сохранить игру в одноразовом сближении, отходе и перед передачей финальному действию. Восстановить способ задания радиуса, лимит, остаток горизонта и настройку паузы. Не повторять вход в зону, резерв, предупреждение или запрос.

Будущая проверка из корня DSS. Предел дерева процесса 300000 мс.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0055-us0017-tk0001/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:ArtifactsPath = "$run/build"
$env:UseArtifactsOutput = "true"
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj -c Release --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
dotnet format src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Engine/SimulationEngine.FlightSave.cs src/DeepSpaceSaga.Engine/SimulationEngine.cs --report "$run/format-0"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
dotnet format tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Engine.Tests/SaveLoadContinuityTests.cs tests/DeepSpaceSaga.Engine.Tests/Ep0055Us0017Tk0001Tests.cs --report "$run/format-1"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
$dll = "$run/build/bin/DeepSpaceSaga.Engine.Tests/release/DeepSpaceSaga.Engine.Tests.dll"
$filter = 'FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0017Tk0001Tests.AxesAndPointOrders|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0017Tk0001Tests.TrackingAndOrbit|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0017Tk0001Tests.PendingDockAndRoute|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0017Tk0001Tests.RestoreOrderEngine'
$proc = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test',$dll,'--filter',$filter,'--results-directory',$run,'--logger','trx;LogFileName=focused.trx')
if (-not $proc.WaitForExit(300000)) { $proc.Kill($true); $proc.WaitForExit(); throw 'Timeout 300000 ms' }
if ($proc.ExitCode -ne 0) { throw 'Tests failed' }
$trx = [xml](Get-Content -Raw -LiteralPath "$run/focused.trx")
if ([int]$trx.TestRun.ResultSummary.Counters.passed -ne 4) { throw 'Missing or skipped test' }
```

## Definition of Done

- Изменения ограничены файлами из Code context. Выполнены все шаги, сохранены границы API и инварианты.
- Для AC-1, AC-3, AC-4 в пределах engine зафиксированы ожидаемый и фактический результаты. Все именованные тесты обнаружены и прошли без пропусков.
- Сборка и проверка форматирования проходят. Исходные сбои воспроизведены и описаны отдельно, если они есть.
- Нет скрытых правок или открытых блокирующих решений. Приложены diff и путь к TRX. Проверка в игре оформляется отдельно владельцем.

## Self-containment check

Цель, исходные точки кода, разрешённые файлы, границы изменений и команды проверки перечислены выше. Входы предыдущих тикетов перечислены в зависимостях. При несовпадении базы сверить указанные символы и зафиксировать расхождение в Board.

## Исполнение

Матрица продолжения через сериализацию и новую сессию, включая границу тика и 237 мс. Разделено торможение при облёте и ограничение темпа, сброшены одношаговые часы.

Release DeepSpaceSaga.Engine.Tests, dotnet format whitespace --folder --include (изменённые C#), git diff --check — PASS. Тесты NOT RUN до общего прогона US-0017. Игра — оператор.

Проверка истории на 225b1a1b6e30d68bb3369e60a2996a5963b6a115 — PASS для 4 именованных методов. См. [реестр](../../Tickets.md). Игровая проверка открыта.
