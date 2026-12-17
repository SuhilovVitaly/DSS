---
epic: EP-0056-maneuver-physics
story: EP-0056-US-0005-route
ticket: EP-0056-US-0005-TK-0003-route-view
title: "Объяснить ограничение скорости на конкретном участке"
stage: approved
layer: client
test_project: DeepSpaceSaga.Client.Tests
depends_on: [EP-0056-US-0005-TK-0002-route-order]
files_touched: 4
serves: [AC-1, AC-2, AC-3, AC-4]
created: 2026-12-16T07:35:30Z
approval: workflow
revision: 2
updated: 2026-12-17T08:47:24Z
---

# Объяснить ограничение скорости на конкретном участке

## Why

[US-0005](../EP-0056-US-0005-route.md) · [EP-0056](../../Documentation.md) · Входные тикеты — [EP-0056/US-0005/TK-0002](../EP-0056-US-0005-TK-0002-route-order/EP-0056-US-0005-TK-0002-route-order.md).

Как штурман, я прокладываю путь через одну или несколько точек. Предварительный просмотр показывает, где потребуется сбросить скорость и можно ли пройти соседние повороты без остановки.

Показать прогноз до входа в позицию и обозначить продолжение удержания.

## Decisions

2026-12-16T07:35:30Z · «Создай все без моего утверждения и дай мне результат как саммари сторис с пояснением того что в них». Поручение относится к подготовке полного плана. Индивидуального согласования содержания не было.

2026-12-17T08:47:24Z · D-5. «Давай переделаем эпик 55 по твоим рекомендациям. Обнови все сторисы и тикеты и проверь, что нужно изменить в эпике 56 с учетом новых команд.»

## Assumptions

Один маршрут на 1–16 точек. При одиночном фиксированном пролёте сохранить скорость. В многошаговом плане пролёт промежуточной точки требует продолжения движения без остановки, скорость разрешено выбрать заранее.

## Code context

Пути от корня DSS при `3d8df5d06`. Ссылки на задачи обозначают ожидаемую базу после зависимостей. Границы слоя — client.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.RouteEditor.cs` | Запланировано в [EP-0055-US-0015-TK-0003-route](../../../EP-0055-navigation-commands/EP-0055-US-0015-waypoints/EP-0055-US-0015-TK-0003-route/EP-0055-US-0015-TK-0003-route.md) | При изменении точек подсветить первый недостижимый участок |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/NavigationTrajectoryProjector.cs` | `src/DeepSpaceSaga.Client/UI/Screens/GameSession/NavigationTrajectoryProjector.cs:16–21` | Применять прогноз всего маршрута, отмечать торможение между дугами и прекращать линию в точке полной остановки |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.GoTo.cs` | Запланировано в [EP-0055-US-0005-TK-0004-show-goto](../../../EP-0055-navigation-commands/EP-0055-US-0005-goto/EP-0055-US-0005-TK-0004-show-goto/EP-0055-US-0005-TK-0004-show-goto.md) | Для одной точки использовать общую проверку двух финишей и объяснить необходимость разгона перед фиксированным пролётом |
| `tests/DeepSpaceSaga.Client.Tests/Ep0056Us0005Tk0003Tests.cs` | Новый файл проверок | Проверки ниже для слоя client |

## Public API after the change

No API change. Сохранить публичные сигнатуры и формат входных команд.

## Implementation steps

1. `GameSessionScreen.RouteEditor.cs` — При изменении точек подсветить первый недостижимый участок. Нумерацию привязать к индексу, а не равенству координат.
2. `NavigationTrajectoryProjector.cs` — Применять прогноз всего маршрута, отмечать торможение между дугами и прекращать линию в точке полной остановки.
3. `GameSessionScreen.GoTo.cs` — Для одной точки использовать общую проверку двух финишей и объяснить необходимость разгона перед фиксированным пролётом.
4. В `Ep0056Us0005Tk0003Tests.cs` добавить указанные ниже методы [Fact] без параметров. Для каждого отдельный начальный снимок и проверка наблюдаемого результата этого слоя.
5. В пределах перечисленных файлов выполнить проверку D-5. Показать прогноз до входа в позицию и обозначить продолжение удержания. В Ep0056Us0005Tk0003Tests.cs добавить отдельный [Fact] TerminalArcView.

## Out of scope

Не изменять другие слои, управление в тактическом бою, экономику и состав команд EP-0055. Не добавлять моделирование здоровья пилота.

## Invariants

Время в секундах движения, координаты карты × 100 дают метры, км/с × 1000 дают м/с. Общий предел a = min(ускорение двигателя, 9,81 × G × K). Сумма квадратов продольной и боковой компонент ≤ a². Для v > 0 кривизна по модулю ≤ min(1/Rmin, ωmax/v), боковая компонента равна v² × кривизна. При v = 0 сохранять курс. Для переходов ограничить изменение каждой компоненты в осях движения величиной a за время нарастания с одновременной проверкой суммарного предела.

Использовать только принятые данные и общую геометрию Motion. Отрисовка не отправляет команд, не раскрывает скрытые планы и не вызывает Engine напрямую. Основания — `DB/Documentation/00-Process/CLAUDE.md:12–25`, `DB/Documentation/01-Requirements/EngineRequirements.md:29–65` и [правила EP-0056](../../Documentation.md#общие-проверки).

## Tests

В `DeepSpaceSaga.Client.Tests.Ep0056Us0005Tk0003Tests` проверить вклад своего слоя в критерии истории. Для соседних слоёв брать детерминированные входные и ожидаемые данные по контракту. Проверки не заменяют итоговую демонстрацию истории.

- **AC-1.** `SinglePassOrStop` — Проверить одну точку перед кораблём, сбоку и позади него. При остановке попасть в допуск 100 м с нулевой скоростью. При одиночном пролёте с фиксированной скоростью пересечь допуск без торможения, даже если нужен дополнительный заход.
- **AC-2.** `TwoBendsShareSpeedLimit` — На маршруте из 16 точек с двумя близкими поворотами не разгоняться между ними сверх допустимого для второй дуги. Проход промежуточной точки не требует остановки. При возврате А → Б → А учитывать только текущую точку и порядок пересечений.
- **AC-3.** `FirstBadLegIsVisible` — В режиме остановки из покоя выполнить разгон. Для пролёта с нулевой скоростью сообщить о необходимости разгона. При невозможности пройти все точки указать первый проблемный участок без пропуска цели.

- **AC-4.** `TerminalArcView` — Показать прогноз до входа в позицию и обозначить продолжение удержания.

**Общий сценарий.** Проверить передачу управления каждому из пяти финишей на заданных граничных условиях. Сквозную физику сближения проверить в US-0013 и общей матрице US-0012. Рассчитывать последний изгиб с учётом требуемых дальности и относительной скорости. Для следования, сближения и стыковки нет лишней остановки в центре.

Будущая проверка из корня DSS. Предел дерева процесса 300000 мс.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0056-us0005-tk0003/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:ArtifactsPath = "$run/build"
$env:UseArtifactsOutput = "true"
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -c Release --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
dotnet format src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.RouteEditor.cs src/DeepSpaceSaga.Client/UI/Screens/GameSession/NavigationTrajectoryProjector.cs src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.GoTo.cs --report "$run/format-0"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
dotnet format tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Client.Tests/Ep0056Us0005Tk0003Tests.cs --report "$run/format-1"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
$dll = "$run/build/bin/DeepSpaceSaga.Client.Tests/release/DeepSpaceSaga.Client.Tests.dll"
$filter = 'FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0056Us0005Tk0003Tests.SinglePassOrStop|FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0056Us0005Tk0003Tests.TwoBendsShareSpeedLimit|FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0056Us0005Tk0003Tests.FirstBadLegIsVisible|FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0056Us0005Tk0003Tests.TerminalArcView'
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
