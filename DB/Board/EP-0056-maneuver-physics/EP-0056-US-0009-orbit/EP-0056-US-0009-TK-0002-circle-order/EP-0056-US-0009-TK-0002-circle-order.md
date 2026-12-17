---
epic: EP-0056-maneuver-physics
story: EP-0056-US-0009-orbit
ticket: EP-0056-US-0009-TK-0002-circle-order
title: "Удерживать заданный радиус при движении центра"
stage: approved
layer: engine
test_project: DeepSpaceSaga.Engine.Tests
depends_on: [EP-0056-US-0009-TK-0001-circle]
files_touched: 4
serves: [AC-1, AC-2, AC-3, AC-4]
created: 2026-12-16T07:35:30Z
approval: workflow
revision: 2
updated: 2026-12-17T08:47:24Z
---

# Удерживать заданный радиус при движении центра

## Why

[US-0009](../EP-0056-US-0009-orbit.md) · [EP-0056](../../Documentation.md) · Входные тикеты — [EP-0056/US-0009/TK-0001](../EP-0056-US-0009-TK-0001-circle/EP-0056-US-0009-TK-0001-circle.md).

Как штурман, я задаю радиус и сторону облёта. Корабль заранее тормозит, выходит по касательной и удерживает круг вокруг доступного центра.

Пересчитать допустимую скорость при смене потолка без скачка радиуса.

## Decisions

2026-12-16T07:35:30Z · «Создай все без моего утверждения и дай мне результат как саммари сторис с пояснением того что в них». Поручение относится к подготовке полного плана. Индивидуального согласования содержания не было.

2026-12-17T08:47:24Z · D-5. «Давай переделаем эпик 55 по твоим рекомендациям. Обнови все сторисы и тикеты и проверь, что нужно изменить в эпике 56 с учетом новых команд.»

## Assumptions

Проверять предельные значения на полном обороте в системе карты, включая поступательное движение центра. Допуск max(100 м, 5% радиуса). Указанный радиус фиксирован.

## Code context

Пути от корня DSS при `3d8df5d06`. Ссылки на задачи обозначают ожидаемую базу после зависимостей. Границы слоя — engine.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.OrbitObject.cs` | Запланировано в [EP-0055-US-0013-TK-0003-execute-orbitobject](../../../EP-0055-navigation-commands/EP-0055-US-0013-circle/EP-0055-US-0013-TK-0003-execute-orbitobject/EP-0055-US-0013-TK-0003-execute-orbitobject.md) | Проверить достижимость круга перед принятием |
| `src/DeepSpaceSaga.Engine/SimulationEngine.FlightOrders.cs` | Запланировано в [EP-0055-US-0001-TK-0003-orders](../../../EP-0055-navigation-commands/EP-0055-US-0001-orders/EP-0055-US-0001-TK-0003-orders/EP-0055-US-0001-TK-0003-orders.md) | При изменении движения центра переоценить возможности от реального состояния |
| `src/DeepSpaceSaga.Engine/SimulationEngine.FlightSave.cs` | Запланировано в [EP-0055-US-0001-TK-0004-persist](../../../EP-0055-navigation-commands/EP-0055-US-0001-orders/EP-0055-US-0001-TK-0004-persist/EP-0055-US-0001-TK-0004-persist.md) | Восстановить сторону, выбранный радиус и фазу без повторного входа и скачка на окружность |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0056Us0009Tk0002Tests.cs` | Новый файл проверок | Проверки ниже для слоя engine |

## Public API after the change

No API change. Сохранить публичные сигнатуры и формат входных команд.

## Implementation steps

1. `SimulationEngine.OrbitObject.cs` — Проверить достижимость круга перед принятием. При избытке скорости начать торможение до входа и продолжить облёт после первого оборота.
2. `SimulationEngine.FlightOrders.cs` — При изменении движения центра переоценить возможности от реального состояния. При невозможности снять удержание с причиной.
3. `SimulationEngine.FlightSave.cs` — Восстановить сторону, выбранный радиус и фазу без повторного входа и скачка на окружность.
4. В `Ep0056Us0009Tk0002Tests.cs` добавить указанные ниже методы [Fact] без параметров. Для каждого отдельный начальный снимок и проверка наблюдаемого результата этого слоя.
5. В пределах перечисленных файлов выполнить проверку D-5. Пересчитать допустимую скорость при смене потолка без скачка радиуса. В Ep0056Us0009Tk0002Tests.cs добавить отдельный [Fact] CircleCapEngine.

## Out of scope

Не изменять другие слои, управление в тактическом бою, экономику и состав команд EP-0055. Не добавлять моделирование здоровья пилота.

## Invariants

Время в секундах движения, координаты карты × 100 дают метры, км/с × 1000 дают м/с. Общий предел a = min(ускорение двигателя, 9,81 × G × K). Сумма квадратов продольной и боковой компонент ≤ a². Для v > 0 кривизна по модулю ≤ min(1/Rmin, ωmax/v), боковая компонента равна v² × кривизна. При v = 0 сохранять курс. Для переходов ограничить изменение каждой компоненты в осях движения величиной a за время нарастания с одновременной проверкой суммарного предела.

Engine отвечает за принятый приказ, дедупликацию, наблюдаемость и фактический расход. Запрос не подтверждает выполнение. Не менять тактическое движение и торговые правила. Основания — `DB/Documentation/00-Process/CLAUDE.md:12–25`, `DB/Documentation/01-Requirements/EngineRequirements.md:29–65` и [правила EP-0056](../../Documentation.md#общие-проверки).

## Tests

В `DeepSpaceSaga.Engine.Tests.Ep0056Us0009Tk0002Tests` проверить вклад своего слоя в критерии истории. Для соседних слоёв брать детерминированные входные и ожидаемые данные по контракту. Проверки не заменяют итоговую демонстрацию истории.

- **AC-1.** `RejectRadiusWithoutReplacement` — Для неподвижного центра сравнить радиусы ниже, на границе и выше минимума класса. Невозможный радиус отклонить с показом причины. При избытке скорости снизить её заранее с сохранением выбранного радиуса.
- **AC-2.** `RestoreTangencyAndLap` — Проверить полный оборот в обе стороны с отклонением не более большего из 100 м и 5% радиуса. Дуга входа не содержит излома на стыке с кругом.
- **AC-3.** `CenterChangeBreaksOrbit` — Для движущегося центра проверять всю мировую траекторию на оборот вперёд. При недостижимости сообщить об этом до запуска или прервать удержание при изменении движения центра.

- **AC-4.** `CircleCapEngine` — Пересчитать допустимую скорость при смене потолка без скачка радиуса.

**Общий сценарий.** В «Сопровождение → Облёт» проверить движение центра и потолок мировой скорости на всём обороте. При отсутствии решения сохранить радиус и объяснить отказ.

Будущая проверка из корня DSS. Предел дерева процесса 300000 мс.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0056-us0009-tk0002/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:ArtifactsPath = "$run/build"
$env:UseArtifactsOutput = "true"
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj -c Release --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
dotnet format src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Engine/SimulationEngine.OrbitObject.cs src/DeepSpaceSaga.Engine/SimulationEngine.FlightOrders.cs src/DeepSpaceSaga.Engine/SimulationEngine.FlightSave.cs --report "$run/format-0"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
dotnet format tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Engine.Tests/Ep0056Us0009Tk0002Tests.cs --report "$run/format-1"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
$dll = "$run/build/bin/DeepSpaceSaga.Engine.Tests/release/DeepSpaceSaga.Engine.Tests.dll"
$filter = 'FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0056Us0009Tk0002Tests.RejectRadiusWithoutReplacement|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0056Us0009Tk0002Tests.RestoreTangencyAndLap|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0056Us0009Tk0002Tests.CenterChangeBreaksOrbit|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0056Us0009Tk0002Tests.CircleCapEngine'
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
