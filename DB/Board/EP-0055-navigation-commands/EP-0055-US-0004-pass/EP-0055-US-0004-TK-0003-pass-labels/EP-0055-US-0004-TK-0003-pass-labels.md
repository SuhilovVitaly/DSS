---
epic: EP-0055-navigation-commands
story: EP-0055-US-0004-pass
ticket: EP-0055-US-0004-TK-0003-pass-labels
title: "Согласовать названия пролёта в каталоге и переводах"
stage: implemented
layer: content-data
test_project: DeepSpaceSaga.Client.Tests
depends_on: [EP-0055-US-0004-TK-0002-legacy-pass]
files_touched: 4
serves: [AC-1, AC-3, AC-4]
created: 2026-12-14T16:13:12Z
previous_approval: workflow
revision: 4
approval: workflow
updated: 2026-12-17T08:47:24Z
---

# Согласовать названия пролёта в каталоге и переводах

## Why

[US-0004](../EP-0055-US-0004-pass.md) · [EP-0055](../../Documentation.md) · Входные тикеты — [EP-0055/US-0004/TK-0002](../EP-0055-US-0004-TK-0002-legacy-pass/EP-0055-US-0004-TK-0002-legacy-pass.md).

Как капитан, я выбираю Fly Through («Пролететь через точку») через Ctrl+ЛКМ. Я вижу траекторию на карте, включая предварительный отход для разворота. При выборе новой точки корабль перестраивает маршрут с текущей позиции. Такой же пролёт доступен через меню точки.

Развести пролёт через координату и «Облёт» на двух языках, подсказку Ctrl+ЛКМ оставить у пролёта.

## Decisions

Историческое утверждение US-0004 от 2026-12-14T15:37:49Z — «утверждаю».

[Поручение D-4](../../Documentation.md#сокращение-команд) — сократить и оптимизировать команды.

2026-12-16T07:35:30Z · «Создай все без моего утверждения и дай мне результат как саммари сторис с пояснением того что в них». Поручение относится к подготовке полного плана. Индивидуального согласования содержания не было.

2026-12-17T08:47:24Z · D-5. «Давай переделаем эпик 55 по твоим рекомендациям. Обнови все сторисы и тикеты и проверь, что нужно изменить в эпике 56 с учетом новых команд.»

## Assumptions

Граница текущей истории. Fly Through — вариант завершения единого «Маршрута». Ctrl+ЛКМ отправляет один пролёт. Старый engine.orbit обслуживать через тот же расчёт участка, сохраняя прежние записи.

A-1. Для каждой подписи использовать общий ключ Flight.* и совпадающие аргументы в обоих словарях. Схема данных приведена в [US-0001/TK-0001](../../EP-0055-US-0001-orders/EP-0055-US-0001-TK-0001-flight-dto/EP-0055-US-0001-TK-0001-flight-dto.md).

## Code context

Пути от корня DSS. Исходные ориентиры сверены по рабочему дереву при HEAD `cb376a7fd`. Новые файлы зависимостей должны появиться к началу тикета.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/Data/Commands/Engine/commands.json` | `src/DeepSpaceSaga.Client/Data/Commands/Engine/commands.json:94` · Определения команд двигателя и Orbit | Изменить только displayName записи engine.orbit на Fly Through |
| `src/DeepSpaceSaga.Client/Data/Locale/Russian.json` | `src/DeepSpaceSaga.Client/Data/Locale/Russian.json:1` · Словарь RU | Добавить Flight.FlyThrough и подсказку о необходимости разгона |
| `src/DeepSpaceSaga.Client/Data/Locale/English.json` | `src/DeepSpaceSaga.Client/Data/Locale/English.json:1` · Словарь EN | Добавить эквивалентные подписи Fly Through и подсказку |
| `tests/DeepSpaceSaga.Client.Tests/Ep0055Us0004Tk0003Tests.cs` | Новый файл в этом тикете | Именованные тесты результата |

## Public API after the change

Стабильный тип engine.orbit, изменяется только подпись и набор ключей Flight.*.

## Implementation steps

1. `commands.json` — Изменить только displayName записи engine.orbit на Fly Through. Не менять идентификатор, target и параметры двигателя.
2. `Russian.json` — Добавить Flight.FlyThrough и подсказку о необходимости разгона.
3. `English.json` — Добавить эквивалентные подписи Fly Through и подсказку.
4. `Ep0055Us0004Tk0003Tests.cs` — Добавить проверки `LegacyOrbitIdStable`, `PassLabelsDistinct`.
5. В пределах перечисленных файлов выполнить проверку D-5. Развести пролёт через координату и «Облёт» на двух языках, подсказку Ctrl+ЛКМ оставить у пролёта. В Ep0055Us0004Tk0003Tests.cs добавить отдельный [Fact] PassEntryParityLabels.

## Out of scope

Не менять ID старого Orbit, не добавлять торможение. Не изменять файлы других слоёв и нормативные документы.

## Invariants

Ключи и аргументы подстановок должны совпадать в RU и EN. Не нарушать идентичность сохранённых команд. Источник — `DB/Documentation/01-Requirements/EngineRequirements.md:157–161`.

Существующий идентификатор engine.orbit остаётся совместимым. Он не превращается в новый облёт объекта.

## Tests

Целевые критерии истории для проверки своей части результата

- **AC-1.** Проверить прямой курс, точку сбоку и близкую точку за кормой. Сохраняются ограничения поворота и текущая скорость, включая участок предварительного отхода.
- **AC-3.** Старый сохранённый приказ и курс из журнала Aurora продолжают вести к координатам. На нулевой скорости интерфейс явно сообщает, что нужен разгон, либо предлагает Go To.

Добавить отдельные методы [Fact] без параметров в `DeepSpaceSaga.Client.Tests.Ep0055Us0004Tk0003Tests`. Загрузить реальные JSON как данные. Проверить уникальность ключей, совпадение аргументов RU и EN и отсутствие необработанных ключей в ожидаемых строках. Ориентир для тестовой среды — `tests/DeepSpaceSaga.Client.Tests/VoyageFuelContentTests.cs:8–13`.

- **AC-4.** `PassEntryParityLabels` — Развести пролёт через координату и «Облёт» на двух языках, подсказку Ctrl+ЛКМ оставить у пролёта.

**Общий сценарий.** Ctrl+ЛКМ и «Пролететь» в меню точки дают одинаковый проход. Открытие меню не меняет курс. После пролёта нет скрытой остановки или перехода в облёт.

Будущая проверка из корня DSS. Предел дерева процесса 300000 мс.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0055-us0004-tk0003/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:ArtifactsPath = "$run/build"
$env:UseArtifactsOutput = "true"
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -c Release --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
Get-Content -Raw -LiteralPath 'src/DeepSpaceSaga.Client/Data/Commands/Engine/commands.json' | ConvertFrom-Json -ErrorAction Stop | Out-Null
Get-Content -Raw -LiteralPath 'src/DeepSpaceSaga.Client/Data/Locale/Russian.json' | ConvertFrom-Json -ErrorAction Stop | Out-Null
Get-Content -Raw -LiteralPath 'src/DeepSpaceSaga.Client/Data/Locale/English.json' | ConvertFrom-Json -ErrorAction Stop | Out-Null
dotnet format tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Client.Tests/Ep0055Us0004Tk0003Tests.cs --report "$run/format-1"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
$dll = "$run/build/bin/DeepSpaceSaga.Client.Tests/release/DeepSpaceSaga.Client.Tests.dll"
$filter = 'FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0055Us0004Tk0003Tests.LegacyOrbitIdStable|FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0055Us0004Tk0003Tests.PassLabelsDistinct|FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0055Us0004Tk0003Tests.PassEntryParityLabels'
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

## Исполнение

Название Fly Through отделено от облёта объекта без смены ключа engine.orbit и его параметров. Подсказки указывают Ctrl+ЛКМ и требование ненулевой скорости.

Release DeepSpaceSaga.Client.Tests, dotnet format whitespace --folder --include (изменённые C#), git diff --check — PASS. Тесты NOT RUN до общего прогона US-0004. Игра — оператор.

Проверка истории на a09370bbea19104021b57240b45b866d24270190 — PASS для 3 именованных методов. См. [реестр](../../Tickets.md). Игровая проверка открыта.
