---
epic: EP-0055-navigation-commands
story: EP-0055-US-0017-resume
ticket: EP-0055-US-0017-TK-0002-compatibility
title: "Прочитать старые слоты и отклонить повреждённую запись"
stage: approved
layer: engine
test_project: DeepSpaceSaga.Engine.Tests
depends_on: [EP-0055-US-0017-TK-0001-restore-matrix]
files_touched: 4
serves: [AC-1, AC-2]
created: 2026-12-14T16:13:12Z
previous_approval: workflow
revision: 3
approval: workflow
---

# Прочитать старые слоты и отклонить повреждённую запись

## Why

[История US-0017](../EP-0055-US-0017-resume.md) · [Эпик EP-0055](../../Documentation.md) · Требуются [US-0017/TK-0001](../../EP-0055-US-0017-resume/EP-0055-US-0017-TK-0001-restore-matrix/EP-0055-US-0017-TK-0001-restore-matrix.md).

Как игрок, я сохраняю рейс в повороте, при торможении, на облёте или между точками и продолжаю его после загрузки. Ранее сохранённые команды сохраняют исходный смысл. Я не получаю повторных платежей и запросов.

Проверять переходы мира и авторитетный результат команды. Выделенная часть критерия относится к слою `engine`.

## Decisions

Историческое утверждение US-0017 от 2026-12-14T15:53:52Z — «утверждаю».

[Поручение D-4](../../Documentation.md#сокращение-команд) — сократить и оптимизировать команды.

2026-12-16T07:35:30Z · «Создай все без моего утверждения и дай мне результат как саммари сторис с пояснением того что в них». Поручение относится к подготовке полного плана. Индивидуального согласования содержания не было.

## Assumptions

Граница текущей истории. Сохранять единственный экземпляр маршрута для любой длины и целевой скорости для любого значения. Старый Approach дочитывать до завершения или явного прерывания, повторный запуск исключён.

A-1. Применять подтверждённую позу на времени движения и передавать причину через состояние приказа или штатную квитанцию. Схема данных приведена в [US-0001/TK-0001](../../EP-0055-US-0001-orders/EP-0055-US-0001-TK-0001-flight-dto/EP-0055-US-0001-TK-0001-flight-dto.md).

## Code context

Пути от корня DSS. Исходные ориентиры сверены по рабочему дереву при HEAD `cb376a7fd`. Новые файлы зависимостей должны появиться к началу тикета.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/Scenario/ScenarioLoader.cs` | `src/DeepSpaceSaga.Engine/Scenario/ScenarioLoader.cs:362` · Проверка совместимости и данных мира | Проверить поддерживаемые версии 18–22 с доступными для них старыми командами |
| `src/DeepSpaceSaga.Engine/SimulationEngine.FlightSave.cs` | Запланирован в `EP-0055-US-0001-TK-0004-persist` | Восстановить старые Orbit и Approach из собственных полей |
| `src/DeepSpaceSaga.Engine/SimulationEngine.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.cs:2607` · Маршрутизация PlayerCommand | Сопоставить результат подготовки с установленной сессией |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0055Us0017Tk0002Tests.cs` | Новый файл в этом тикете | Именованные тесты результата |

## Public API after the change

No API change. Изменения ограничены внутренней реализацией и тестами.

## Implementation steps

1. `ScenarioLoader.cs` — Проверить поддерживаемые версии 18–22 с доступными для них старыми командами. Невалидные числа, фаза или индекс должны завершать проверку до публикации.
2. `SimulationEngine.FlightSave.cs` — Восстановить старые Orbit и Approach из собственных полей. При исчезновении ранее допустимой цели снять только зависимый режим с причиной. Не раскрывать позицию утраченной цели.
3. `SimulationEngine.cs` — Сопоставить результат подготовки с установленной сессией. Если загрузка отклонена, прежние объекты, время, финансовые данные и управление должны остаться прежними.
4. `Ep0055Us0017Tk0002Tests.cs` — Добавить проверки `SupportedVersions`, `LegacyOrbitAndApproach`, `MissingTarget`, `CorruptionIsAtomic`.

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
| Маршрут | 1–16 точек, порядок, прогресс, режим завершения и пауза |

## Out of scope

Не расширять правила записи временной боевой сессии. Не изменять файлы других слоёв и нормативные документы.

## Invariants

Движок проверяет владельца, цель, модуль и ресурсы. Повторная доставка не повторяет эффект. Источник — `DB/Documentation/01-Requirements/EngineRequirements.md:50–66`.

Сохранение нового приказа проверяется уже в истории команды. Здесь проверяется сквозная совместимость. Не менять правила сохранения временного боя.

## Tests

Целевые критерии истории для проверки своей части результата

- **AC-1.** Сравнить непрерывный проход и загрузку на границе и между шагами каждого семейства команд. В одинаковый момент игрового времени совпадают координаты, скорость, направление, данные из таблицы и фактические списания. Загрузка не вызывает скачка движения, повторного расхода топлива или повторной финансовой операции.
- **AC-2.** Загрузить прежние поддерживаемые форматы с доступными для них приказами. Старый Orbit продолжает курс к координатам. Загруженный Approach завершается однократно, без предложения повторного запуска. Отсутствующая цель отменяет зависимый режим с причиной, повреждённые данные не подменяют рабочую сессию.

Добавить отдельные методы [Fact] без параметров в `DeepSpaceSaga.Engine.Tests.Ep0055Us0017Tk0002Tests`. Сравнить паузу, ×1 и ×100 в один момент движения. Сверить непрерывный проход с сохранением и продолжением. Проверить отсутствие двойного расхода, повторной доставки эффекта и новых управляющих импульсов отменённого приказа. Сохранить движение по инерции. Ориентир для тестовой среды — `tests/DeepSpaceSaga.Engine.Tests/EngineCommandTests.cs:197–244`.

Будущая проверка в отдельной сессии PowerShell 7 из корня DSS. При планировании не запускалась.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0055-us0017-tk0002/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:ArtifactsPath = "$run/build"
$env:UseArtifactsOutput = "true"
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj -c Release --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
dotnet format src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Engine/Scenario/ScenarioLoader.cs src/DeepSpaceSaga.Engine/SimulationEngine.FlightSave.cs src/DeepSpaceSaga.Engine/SimulationEngine.cs --report "$run/format-0"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
dotnet format tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Engine.Tests/Ep0055Us0017Tk0002Tests.cs --report "$run/format-1"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
$dll = "$run/build/bin/DeepSpaceSaga.Engine.Tests/release/DeepSpaceSaga.Engine.Tests.dll"
$filter = 'FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0017Tk0002Tests.SupportedVersions|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0017Tk0002Tests.LegacyOrbitAndApproach|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0017Tk0002Tests.MissingTarget|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0017Tk0002Tests.CorruptionIsAtomic'
$proc = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test',$dll,'--filter',$filter,'--results-directory',$run,'--logger','trx;LogFileName=focused.trx')
if (-not $proc.WaitForExit(300000)) { $proc.Kill($true); $proc.WaitForExit(); throw 'Timeout 300000 ms' }
if ($proc.ExitCode -ne 0) { throw 'Tests failed' }
$trx = [xml](Get-Content -Raw -LiteralPath "$run/focused.trx")
if ([int]$trx.TestRun.ResultSummary.Counters.passed -ne 4) { throw 'Missing or skipped test' }
```

## Definition of Done

- Изменения ограничены файлами из Code context. Выполнены все шаги, сохранены границы API и инварианты.
- Для AC-1, AC-2 в пределах engine зафиксированы ожидаемый и фактический результаты. Все именованные тесты обнаружены и прошли без пропусков.
- Сборка и проверка форматирования проходят. Исходные сбои воспроизведены и описаны отдельно, если они есть.
- Нет скрытых правок или открытых блокирующих решений. Приложены diff и путь к TRX. Проверка в игре оформляется отдельно владельцем.

## Self-containment check

Цель, исходные точки кода, разрешённые файлы, границы изменений и команды проверки перечислены выше. Входы предыдущих тикетов перечислены в зависимостях. При несовпадении базы сверить указанные символы и зафиксировать расхождение в Board.
