---
epic: EP-0055-navigation-commands
story: EP-0055-US-0004-pass
ticket: EP-0055-US-0004-TK-0002-legacy-pass
title: "Завершать engine.orbit один раз без торможения"
stage: implemented
layer: engine
test_project: DeepSpaceSaga.Engine.Tests
depends_on: [EP-0055-US-0004-TK-0001-passage]
files_touched: 5
serves: [AC-1, AC-2, AC-3, AC-4]
created: 2026-12-14T16:13:12Z
previous_approval: workflow
revision: 4
approval: workflow
updated: 2026-12-17T08:47:24Z
---

# Завершать engine.orbit один раз без торможения

## Why

[US-0004](../EP-0055-US-0004-pass.md) · [EP-0055](../../Documentation.md) · Входные тикеты — [EP-0055/US-0004/TK-0001](../EP-0055-US-0004-TK-0001-passage/EP-0055-US-0004-TK-0001-passage.md).

Как капитан, я выбираю Fly Through («Пролететь через точку») через Ctrl+ЛКМ. Я вижу траекторию на карте, включая предварительный отход для разворота. При выборе новой точки корабль перестраивает маршрут с текущей позиции. Такой же пролёт доступен через меню точки.

Сопоставить старый engine.orbit с PassThrough. Не переводить его в сопровождение по кругу.

## Decisions

Историческое утверждение US-0004 от 2026-12-14T15:37:49Z — «утверждаю».

[Поручение D-4](../../Documentation.md#сокращение-команд) — сократить и оптимизировать команды.

2026-12-16T07:35:30Z · «Создай все без моего утверждения и дай мне результат как саммари сторис с пояснением того что в них». Поручение относится к подготовке полного плана. Индивидуального согласования содержания не было.

2026-12-17T08:47:24Z · D-5. «Давай переделаем эпик 55 по твоим рекомендациям. Обнови все сторисы и тикеты и проверь, что нужно изменить в эпике 56 с учетом новых команд.»

## Assumptions

Граница текущей истории. Fly Through — вариант завершения единого «Маршрута». Ctrl+ЛКМ отправляет один пролёт. Старый engine.orbit обслуживать через тот же расчёт участка, сохраняя прежние записи.

A-1. Применять подтверждённую позу на времени движения и передавать причину через состояние приказа или штатную квитанцию. Схема данных приведена в [US-0001/TK-0001](../../EP-0055-US-0001-orders/EP-0055-US-0001-TK-0001-flight-dto/EP-0055-US-0001-TK-0001-flight-dto.md).

## Code context

Пути от корня DSS. Исходные ориентиры сверены по рабочему дереву при HEAD `cb376a7fd`. Новые файлы зависимостей должны появиться к началу тикета.

| File | Current state | Allowed change |
|---|---|---|
| `tests/DeepSpaceSaga.Engine.Tests/EngineCommandTests.cs` | Расширение при исполнении | AC-2 меняет момент завершения с прогнозируемого пересечения на фактический вход. Проверить 250, 474 и 475 мс при 4 км/с и цели в 2 км. |
| `src/DeepSpaceSaga.Engine/SimulationEngine.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.cs:4056` · Переход к координатам | В ApplyNavigationStep применить первый вход на фактической траектории |
| `src/DeepSpaceSaga.Engine/SimulationEngine.FlightOrders.cs` | Запланирован в `EP-0055-US-0001-TK-0003-orders` | Сопоставлять engine.orbit режиму пролёта и сохранять этап отхода |
| `src/DeepSpaceSaga.Engine/SimulationEngine.FlightSave.cs` | Запланирован в `EP-0055-US-0001-TK-0004-persist` | Перенести из старой записи координаты и фазу |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0055Us0004Tk0002Tests.cs` | Новый файл в этом тикете | Именованные тесты результата |

## Public API after the change

No API change. Изменения ограничены внутренней реализацией и тестами.

## Implementation steps

1. `SimulationEngine.cs` — В ApplyNavigationStep применить первый вход на фактической траектории. Завершить цикл однократно. Ретаргетировать новый приказ с текущей позы без старого участка отхода.
2. `SimulationEngine.FlightOrders.cs` — Сопоставлять engine.orbit режиму пролёта и сохранять этап отхода. При нулевой скорости сообщить о необходимости разгона.
3. `SimulationEngine.FlightSave.cs` — Перенести из старой записи координаты и фазу. Сравнить путь после загрузки на участке отхода и вблизи входа.
4. `Ep0055Us0004Tk0002Tests.cs` — Добавить проверки `OrbitPassesOnce`, `RedirectFromPose`, `RestoreLegacyOrbit`.
5. В пределах перечисленных файлов выполнить проверку D-5. Сопоставить старый engine.orbit с PassThrough. Не переводить его в сопровождение по кругу. В Ep0055Us0004Tk0002Tests.cs добавить отдельный [Fact] PassEntryParityEngine.

## Out of scope

Не менять ID старого Orbit, не добавлять торможение. Не изменять файлы других слоёв и нормативные документы.

## Invariants

Движок проверяет владельца, цель, модуль и ресурсы. Повторная доставка не повторяет эффект. Источник — `DB/Documentation/01-Requirements/EngineRequirements.md:50–66`.

Существующий идентификатор engine.orbit остаётся совместимым. Он не превращается в новый облёт объекта.

## Tests

Целевые критерии истории для проверки своей части результата

- **AC-1.** Проверить прямой курс, точку сбоку и близкую точку за кормой. Сохраняются ограничения поворота и текущая скорость, включая участок предварительного отхода.
- **AC-2.** Пересечение допуска 100 м между двумя обновлениями засчитывается один раз. После прохода корабль продолжает движение без возврата и торможения.
- **AC-3.** Старый сохранённый приказ и курс из журнала Aurora продолжают вести к координатам. На нулевой скорости интерфейс явно сообщает, что нужен разгон, либо предлагает Go To.

Добавить отдельные методы [Fact] без параметров в `DeepSpaceSaga.Engine.Tests.Ep0055Us0004Tk0002Tests`. Сравнить паузу, ×1 и ×100 в один момент движения. Сверить непрерывный проход с сохранением и продолжением. Проверить отсутствие двойного расхода, повторной доставки эффекта и новых управляющих импульсов отменённого приказа. Сохранить движение по инерции. Ориентир для тестовой среды — `tests/DeepSpaceSaga.Engine.Tests/EngineCommandTests.cs:197–244`.

- **AC-4.** `PassEntryParityEngine` — Сопоставить старый engine.orbit с PassThrough. Не переводить его в сопровождение по кругу.

**Общий сценарий.** Ctrl+ЛКМ и «Пролететь» в меню точки дают одинаковый проход. Открытие меню не меняет курс. После пролёта нет скрытой остановки или перехода в облёт.

Будущая проверка из корня DSS. Предел дерева процесса 300000 мс.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0055-us0004-tk0002/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:ArtifactsPath = "$run/build"
$env:UseArtifactsOutput = "true"
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj -c Release --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
dotnet format src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Engine/SimulationEngine.cs src/DeepSpaceSaga.Engine/SimulationEngine.FlightOrders.cs src/DeepSpaceSaga.Engine/SimulationEngine.FlightSave.cs --report "$run/format-0"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
dotnet format tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Engine.Tests/Ep0055Us0004Tk0002Tests.cs --report "$run/format-1"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
$dll = "$run/build/bin/DeepSpaceSaga.Engine.Tests/release/DeepSpaceSaga.Engine.Tests.dll"
$filter = 'FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0004Tk0002Tests.OrbitPassesOnce|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0004Tk0002Tests.RedirectFromPose|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0004Tk0002Tests.RestoreLegacyOrbit|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0004Tk0002Tests.PassEntryParityEngine'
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

engine.orbit завершается на первом фактическом входе. Промежуточные циклы больше не подтверждают выполнение. Старая запись восстанавливается из модуля, фазы отхода остаются в его цикле. Повтор той же точки сохраняет ID.

Release DeepSpaceSaga.Engine.Tests, dotnet format whitespace --folder --include (изменённые C#), git diff --check — PASS. Тесты NOT RUN до общего прогона US-0004. Игра — оператор.

Проверка истории на a09370bbea19104021b57240b45b866d24270190 — PASS для 4 именованных методов. См. [реестр](../../Tickets.md). Игровая проверка открыта.
