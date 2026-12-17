---
epic: EP-0056-maneuver-physics
story: EP-0056-US-0003-steering
ticket: EP-0056-US-0003-TK-0003-steering-view
title: "Показать доступную дугу ручного поворота"
stage: approved
layer: client
test_project: DeepSpaceSaga.Client.Tests
depends_on: [EP-0056-US-0003-TK-0002-axes]
files_touched: 4
serves: [AC-1, AC-2, AC-3, AC-4]
created: 2026-12-16T07:35:30Z
approval: workflow
revision: 2
updated: 2026-12-17T08:47:24Z
---

# Показать доступную дугу ручного поворота

## Why

[US-0003](../EP-0056-US-0003-steering.md) · [EP-0056](../../Documentation.md) · Входные тикеты — [EP-0056/US-0003/TK-0002](../EP-0056-US-0003-TK-0002-axes/EP-0056-US-0003-TK-0002-axes.md).

Как пилот, я поворачиваю в обе стороны шагом или удержанием. При одновременном разгоне либо торможении вижу, как меняется доступная кривизна пути. На малой скорости корабль сохраняет широкую дугу.

Отобразить освобождение осей и прогноз ручного движения после отхода.

## Decisions

2026-12-16T07:35:30Z · «Создай все без моего утверждения и дай мне результат как саммари сторис с пояснением того что в них». Поручение относится к подготовке полного плана. Индивидуального согласования содержания не было.

2026-12-17T08:47:24Z · D-5. «Давай переделаем эпик 55 по твоим рекомендациям. Обнови все сторисы и тикеты и проверь, что нужно изменить в эпике 56 с учетом новых команд.»

## Assumptions

Приоритет у допустимого поворота в пределах достижимого изменения тяги. Начинать снижение продольного усилия до роста бокового. Физический отказ тяги имеет приоритет над плавностью.

## Code context

Пути от корня DSS при `3d8df5d06`. Ссылки на задачи обозначают ожидаемую базу после зависимостей. Границы слоя — client.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.ManualAxes.cs` | `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.ManualAxes.cs:8–15` | Различать короткий шаг и удержание |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.Maneuver.cs` | `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.Maneuver.cs:8–20` | Для нулевой скорости показать сохранённый курс и требование начать движение |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/NavigationTrajectoryProjector.cs` | `src/DeepSpaceSaga.Client/UI/Screens/GameSession/NavigationTrajectoryProjector.cs:16–21` | Строить дугу из общих выборок движения при совместном вводе и снятии руля, без излома при смене знака |
| `tests/DeepSpaceSaga.Client.Tests/Ep0056Us0003Tk0003Tests.cs` | Новый файл проверок | Проверки ниже для слоя client |

## Public API after the change

No API change. Сохранить публичные сигнатуры и формат входных команд.

## Implementation steps

1. `GameSessionScreen.ManualAxes.cs` — Различать короткий шаг и удержание. Не повторять ввод при изменении прогнозируемой дуги.
2. `GameSessionScreen.Maneuver.cs` — Для нулевой скорости показать сохранённый курс и требование начать движение. Для смешанного ввода показывать фактический предел.
3. `NavigationTrajectoryProjector.cs` — Строить дугу из общих выборок движения при совместном вводе и снятии руля, без излома при смене знака.
4. В `Ep0056Us0003Tk0003Tests.cs` добавить указанные ниже методы [Fact] без параметров. Для каждого отдельный начальный снимок и проверка наблюдаемого результата этого слоя.
5. В пределах перечисленных файлов выполнить проверку D-5. Отобразить освобождение осей и прогноз ручного движения после отхода. В Ep0056Us0003Tk0003Tests.cs добавить отдельный [Fact] ManualHandoffView.

## Out of scope

Не изменять другие слои, управление в тактическом бою, экономику и состав команд EP-0055. Не добавлять моделирование здоровья пилота.

## Invariants

Время в секундах движения, координаты карты × 100 дают метры, км/с × 1000 дают м/с. Общий предел a = min(ускорение двигателя, 9,81 × G × K). Сумма квадратов продольной и боковой компонент ≤ a². Для v > 0 кривизна по модулю ≤ min(1/Rmin, ωmax/v), боковая компонента равна v² × кривизна. При v = 0 сохранять курс. Для переходов ограничить изменение каждой компоненты в осях движения величиной a за время нарастания с одновременной проверкой суммарного предела.

Использовать только принятые данные и общую геометрию Motion. Отрисовка не отправляет команд, не раскрывает скрытые планы и не вызывает Engine напрямую. Основания — `DB/Documentation/00-Process/CLAUDE.md:12–25`, `DB/Documentation/01-Requirements/EngineRequirements.md:29–65` и [правила EP-0056](../../Documentation.md#общие-проверки).

## Tests

В `DeepSpaceSaga.Client.Tests.Ep0056Us0003Tk0003Tests` проверить вклад своего слоя в критерии истории. Для соседних слоёв брать детерминированные входные и ожидаемые данные по контракту. Проверки не заменяют итоговую демонстрацию истории.

- **AC-1.** `CombinedArcMatchesMotion` — Сравнить четыре сочетания поворота влево и вправо с разгоном и торможением. В каждой точке соблюдены общий предел ускорения, темп двигателя и минимальный радиус. На установившемся вираже при 80% боковой нагрузки остаётся до 60% продольной.
- **AC-2.** `StationaryKeepsHeading` — На скорости 100 м/с и при старте из покоя исключить разворот на месте. Удержание до остановки сохраняет последний курс. Повторный старт идёт по нему с плавным входом в дугу.
- **AC-3.** `OneGestureOneTurn` — Короткий шаг заканчивается в пределах заданного угла. При реверсе руля кривизна проходит через ноль. Отпускание одной оси или запоздалое событие старой команды не сбрасывает вторую.

- **AC-4.** `ManualHandoffView` — Отобразить освобождение осей и прогноз ручного движения после отхода.

**Общий сценарий.** При уходе от угрозы вручную повернуть и дать тягу. Оба действия делят доступное ускорение с первого шага, прежнее автоматическое управление не возвращается.

Будущая проверка из корня DSS. Предел дерева процесса 300000 мс.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0056-us0003-tk0003/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:ArtifactsPath = "$run/build"
$env:UseArtifactsOutput = "true"
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -c Release --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
dotnet format src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.ManualAxes.cs src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.Maneuver.cs src/DeepSpaceSaga.Client/UI/Screens/GameSession/NavigationTrajectoryProjector.cs --report "$run/format-0"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
dotnet format tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Client.Tests/Ep0056Us0003Tk0003Tests.cs --report "$run/format-1"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
$dll = "$run/build/bin/DeepSpaceSaga.Client.Tests/release/DeepSpaceSaga.Client.Tests.dll"
$filter = 'FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0056Us0003Tk0003Tests.CombinedArcMatchesMotion|FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0056Us0003Tk0003Tests.StationaryKeepsHeading|FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0056Us0003Tk0003Tests.OneGestureOneTurn|FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0056Us0003Tk0003Tests.ManualHandoffView'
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
