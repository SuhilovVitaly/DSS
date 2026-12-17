---
epic: EP-0056-maneuver-physics
story: EP-0056-US-0010-station
ticket: EP-0056-US-0010-TK-0003-port-view
title: "Подсказать ручную стыковку и окончить линию на станции"
stage: approved
layer: client
test_project: DeepSpaceSaga.Client.Tests
depends_on: [EP-0056-US-0010-TK-0002-permit]
files_touched: 4
serves: [AC-1, AC-2, AC-3, AC-4]
created: 2026-12-16T07:35:30Z
approval: workflow
revision: 2
updated: 2026-12-17T08:47:24Z
---

# Подсказать ручную стыковку и окончить линию на станции

## Why

[US-0010](../EP-0056-US-0010-station.md) · [EP-0056](../../Documentation.md) · Входные тикеты — [EP-0056/US-0010/TK-0002](../EP-0056-US-0010-TK-0002-permit/EP-0056-US-0010-TK-0002-permit.md).

Как капитан, я подхожу к движущейся станции с запасом места для синхронизации. При первом визите на «Аврору» сам выполняю подсказки диспетчера. После разблокировки могу поручить подход компьютеру.

Перестроить порядок подсветки диспетчера по фактическим условиям. Не просить остановиться при неверном курсе.

## Decisions

2026-12-16T07:35:30Z · «Создай все без моего утверждения и дай мне результат как саммари сторис с пояснением того что в них». Поручение относится к подготовке полного плана. Индивидуального согласования содержания не было.

2026-12-17T08:47:24Z · D-5. «Давай переделаем эпик 55 по твоим рекомендациям. Обнови все сторисы и тикеты и проверь, что нужно изменить в эпике 56 с учетом новых команд.»

## Assumptions

200 км — граница учебной зоны. Само её пересечение не означает разрешения на Dock. Вручную или автоматически подаётся один запрос при фактическом допуске.

## Code context

Пути от корня DSS при `3d8df5d06`. Ссылки на задачи обозначают ожидаемую базу после зависимостей. Границы слоя — client.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.AuroraDock.cs` | `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.AuroraDock.cs:30` | Сохранить вывод двух частичных действий по ходу первого урока |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.AutoDock.cs` | Запланировано в [EP-0055-US-0014-TK-0004-show-autodock](../../../EP-0055-navigation-commands/EP-0055-US-0014-dock/EP-0055-US-0014-TK-0004-show-autodock/EP-0055-US-0014-TK-0004-show-autodock.md) | Показать блокировку, повторный заход, запрос и ожидание согласия |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/NavigationTrajectoryProjector.cs` | `src/DeepSpaceSaga.Client/UI/Screens/GameSession/NavigationTrajectoryProjector.cs:16–21` | Остановить геометрию у прогнозируемой позиции станции в момент передачи управления |
| `tests/DeepSpaceSaga.Client.Tests/Ep0056Us0010Tk0003Tests.cs` | Новый файл проверок | Проверки ниже для слоя client |

## Public API after the change

No API change. Сохранить публичные сигнатуры и формат входных команд.

## Implementation steps

1. `GameSessionScreen.AuroraDock.cs` — Сохранить вывод двух частичных действий по ходу первого урока. Учитывать фактическую фазу и возвращение в радиус.
2. `GameSessionScreen.AutoDock.cs` — Показать блокировку, повторный заход, запрос и ожидание согласия. Исключить повторную активацию из того же снимка.
3. `NavigationTrajectoryProjector.cs` — Остановить геометрию у прогнозируемой позиции станции в момент передачи управления. Не выводить бесконечное продолжение курса.
4. В `Ep0056Us0010Tk0003Tests.cs` добавить указанные ниже методы [Fact] без параметров. Для каждого отдельный начальный снимок и проверка наблюдаемого результата этого слоя.
5. В пределах перечисленных файлов выполнить проверку D-5. Перестроить порядок подсветки диспетчера по фактическим условиям. Не просить остановиться при неверном курсе. В Ep0056Us0010Tk0003Tests.cs добавить отдельный [Fact] OperatorSequenceView.

Для нуля с ошибкой курса использовать отдельную подсказку Aurora.Dock.Reentry. Ввести её вместе с переводами в следующем тикете, до этого выбирать штатную подсказку возврата. В учебном режиме сохранить ×1 на коррекции и отдельный запрос игрока.

## Out of scope

Не изменять другие слои, управление в тактическом бою, экономику и состав команд EP-0055. Не добавлять моделирование здоровья пилота.

## Invariants

Время в секундах движения, координаты карты × 100 дают метры, км/с × 1000 дают м/с. Общий предел a = min(ускорение двигателя, 9,81 × G × K). Сумма квадратов продольной и боковой компонент ≤ a². Для v > 0 кривизна по модулю ≤ min(1/Rmin, ωmax/v), боковая компонента равна v² × кривизна. При v = 0 сохранять курс. Для переходов ограничить изменение каждой компоненты в осях движения величиной a за время нарастания с одновременной проверкой суммарного предела.

Использовать только принятые данные и общую геометрию Motion. Отрисовка не отправляет команд, не раскрывает скрытые планы и не вызывает Engine напрямую. Основания — `DB/Documentation/00-Process/CLAUDE.md:12–25`, `DB/Documentation/01-Requirements/EngineRequirements.md:29–65` и [правила EP-0056](../../Documentation.md#общие-проверки).

## Tests

В `DeepSpaceSaga.Client.Tests.Ep0056Us0010Tk0003Tests` проверить вклад своего слоя в критерии истории. Для соседних слоёв брать детерминированные входные и ожидаемые данные по контракту. Проверки не заменяют итоговую демонстрацию истории.

- **AC-1.** `LateOrderShowsNewPass` — Начать снижение скорости до зоны 200 км, если это требуется по прогнозу. На первом пересечении границы сохранить паузу и урок. Изнутри зоны пропустить ненужный заход. При слишком позднем приказе показать новый заход или отказ.
- **AC-2.** `BothHintsBeforeUnlock` — На ручном пути проверить обе подсказки и общий момент согласования со станцией. Автоматика доступна лишь после первой ручной стыковки на «Авроре». Она подаёт ровно один запрос после фактической проверки допуска.
- **AC-3.** `StationLineHasNoTail` — Окончить линию у станции. Отказ, отмена или нехватка топлива исключают повторную подачу и оплату. После подтверждения и отстыковки сохранить движение станции без прыжка скорости и без повторного резерва.

- **AC-4.** `OperatorSequenceView` — Перестроить порядок подсветки диспетчера по фактическим условиям. Не просить остановиться при неверном курсе.

**Общий сценарий.** В ручном уроке при несовпадающем курсе диспетчер сначала предлагает направление на ходу, затем гашение скорости. Уже выполненный шаг пропускается. При нуле и неверном курсе требуется новый заход. Из маршрута и прямого автодока уходит один запрос.

Будущая проверка из корня DSS. Предел дерева процесса 300000 мс.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0056-us0010-tk0003/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:ArtifactsPath = "$run/build"
$env:UseArtifactsOutput = "true"
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -c Release --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
dotnet format src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.AuroraDock.cs src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.AutoDock.cs src/DeepSpaceSaga.Client/UI/Screens/GameSession/NavigationTrajectoryProjector.cs --report "$run/format-0"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
dotnet format tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Client.Tests/Ep0056Us0010Tk0003Tests.cs --report "$run/format-1"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
$dll = "$run/build/bin/DeepSpaceSaga.Client.Tests/release/DeepSpaceSaga.Client.Tests.dll"
$filter = 'FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0056Us0010Tk0003Tests.LateOrderShowsNewPass|FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0056Us0010Tk0003Tests.BothHintsBeforeUnlock|FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0056Us0010Tk0003Tests.StationLineHasNoTail|FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0056Us0010Tk0003Tests.OperatorSequenceView'
$proc = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test',$dll,'--filter',$filter,'--results-directory',$run,'--logger','trx;LogFileName=focused.trx')
if (-not $proc.WaitForExit(300000)) { $proc.Kill($true); $proc.WaitForExit(); throw 'Timeout 300000 ms' }
if ($proc.ExitCode -ne 0) { throw 'Tests failed' }
$trx = [xml](Get-Content -Raw -LiteralPath "$run/focused.trx")
if ([int]$trx.TestRun.ResultSummary.Counters.passed -ne 4) { throw 'Missing or skipped test' }
```

## Definition of Done

- Выполнены все шаги только в файлах из Code context. Интерфейсы и границы слоя соблюдены.
- Для AC-1, AC-2, AC-3, AC-4 зафиксированы фактический результат и путь к TRX. Обнаружены и прошли все 4 именованные проверки без пропусков.
- Проверены сборка и форматирование своего слоя. Исходное падение, если оно есть, воспроизведено отдельно.
- Нет скрытых правок или блокирующих вопросов. Нативная оценка владельцем учитывается отдельно.

## Self-containment check

Слой, разрешённые пути, ожидаемые входы и результаты заданы выше. Зависимые изменения использовать только после появления указанного контракта. При расхождении сохранить границы тикета и зафиксировать фактическую разницу в Board.
