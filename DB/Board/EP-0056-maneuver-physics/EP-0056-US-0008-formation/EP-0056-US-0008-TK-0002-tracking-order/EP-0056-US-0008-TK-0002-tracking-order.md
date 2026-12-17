---
epic: EP-0056-maneuver-physics
story: EP-0056-US-0008-formation
ticket: EP-0056-US-0008-TK-0002-tracking-order
title: "Удерживать цель без переключения режимов и скачков"
stage: approved
layer: engine
test_project: DeepSpaceSaga.Engine.Tests
depends_on: [EP-0056-US-0008-TK-0001-tracking]
files_touched: 5
serves: [AC-1, AC-2, AC-3, AC-4]
created: 2026-12-16T07:35:30Z
approval: workflow
revision: 2
updated: 2026-12-17T08:47:24Z
---

# Удерживать цель без переключения режимов и скачков

## Why

[US-0008](../EP-0056-US-0008-formation.md) · [EP-0056](../../Documentation.md) · Входные тикеты — [EP-0056/US-0008/TK-0001](../EP-0056-US-0008-TK-0001-tracking/EP-0056-US-0008-TK-0001-tracking.md).

Как пилот, я выбираю удержание дальности с любой стороны или конкретного места за ведущим. Корабль плавно исправляет отставание и не меняет тягу на противоположную при каждой малой ошибке.

Проверять достижимость нового положения до снятия старого.

## Decisions

2026-12-16T07:35:30Z · «Создай все без моего утверждения и дай мне результат как саммари сторис с пояснением того что в них». Поручение относится к подготовке полного плана. Индивидуального согласования содержания не было.

2026-12-17T08:47:24Z · D-5. «Давай переделаем эпик 55 по твоим рекомендациям. Обнови все сторисы и тикеты и проверь, что нужно изменить в эпике 56 с учетом новых команд.»

## Assumptions

Допуск max(100 м, 5% задания), снятие коррекции дальности при половине допуска. Не путать ошибку скалярной дальности и ошибку положения за кормой.

## Code context

Пути от корня DSS при `3d8df5d06`. Ссылки на задачи обозначают ожидаемую базу после зависимостей. Границы слоя — engine.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.KeepDistance.cs` | Запланировано в [EP-0055-US-0011-TK-0002-execute-keepdistance](../../../EP-0055-navigation-commands/EP-0055-US-0011-distance/EP-0055-US-0011-TK-0002-execute-keepdistance/EP-0055-US-0011-TK-0002-execute-keepdistance.md) | Различать включённое удержание и активную коррекцию |
| `src/DeepSpaceSaga.Engine/SimulationEngine.Follow.cs` | Запланировано в [EP-0055-US-0012-TK-0002-execute-follow](../../../EP-0055-navigation-commands/EP-0055-US-0012-follow/EP-0055-US-0012-TK-0002-execute-follow/EP-0055-US-0012-TK-0002-execute-follow.md) | Проверять ошибку позиции в течение контрольных 60 с, хранить последний определённый курс |
| `src/DeepSpaceSaga.Engine/SimulationEngine.FlightOrders.cs` | Запланировано в [EP-0055-US-0001-TK-0003-orders](../../../EP-0055-navigation-commands/EP-0055-US-0001-orders/EP-0055-US-0001-TK-0003-orders/EP-0055-US-0001-TK-0003-orders.md) | Не переходить автоматически от Follow к KeepDistance |
| `src/DeepSpaceSaga.Engine/SimulationEngine.FlightSave.cs` | Запланировано в [EP-0055-US-0001-TK-0004-persist](../../../EP-0055-navigation-commands/EP-0055-US-0001-orders/EP-0055-US-0001-TK-0004-persist/EP-0055-US-0001-TK-0004-persist.md) | Восстанавливать фазу коррекции, текущую тягу и последнее доступное направление без повторного входа в строй |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0056Us0008Tk0002Tests.cs` | Новый файл проверок | Проверки ниже для слоя engine |

## Public API after the change

No API change. Сохранить публичные сигнатуры и формат входных команд.

## Implementation steps

1. `SimulationEngine.KeepDistance.cs` — Различать включённое удержание и активную коррекцию. Принимать фактическую позу после спадания тяги.
2. `SimulationEngine.Follow.cs` — Проверять ошибку позиции в течение контрольных 60 с, хранить последний определённый курс. При потере строя предупредить.
3. `SimulationEngine.FlightOrders.cs` — Не переходить автоматически от Follow к KeepDistance. При потере видимости снять управление и не восстанавливать по одному факту появления цели.
4. `SimulationEngine.FlightSave.cs` — Восстанавливать фазу коррекции, текущую тягу и последнее доступное направление без повторного входа в строй.
5. В `Ep0056Us0008Tk0002Tests.cs` добавить указанные ниже методы [Fact] без параметров. Для каждого отдельный начальный снимок и проверка наблюдаемого результата этого слоя.
6. В пределах перечисленных файлов выполнить проверку D-5. Проверять достижимость нового положения до снятия старого. В Ep0056Us0008Tk0002Tests.cs добавить отдельный [Fact] FormationCapEngine.

## Out of scope

Не изменять другие слои, управление в тактическом бою, экономику и состав команд EP-0055. Не добавлять моделирование здоровья пилота.

## Invariants

Время в секундах движения, координаты карты × 100 дают метры, км/с × 1000 дают м/с. Общий предел a = min(ускорение двигателя, 9,81 × G × K). Сумма квадратов продольной и боковой компонент ≤ a². Для v > 0 кривизна по модулю ≤ min(1/Rmin, ωmax/v), боковая компонента равна v² × кривизна. При v = 0 сохранять курс. Для переходов ограничить изменение каждой компоненты в осях движения величиной a за время нарастания с одновременной проверкой суммарного предела.

Engine отвечает за принятый приказ, дедупликацию, наблюдаемость и фактический расход. Запрос не подтверждает выполнение. Не менять тактическое движение и торговые правила. Основания — `DB/Documentation/00-Process/CLAUDE.md:12–25`, `DB/Documentation/01-Requirements/EngineRequirements.md:29–65` и [правила EP-0056](../../Documentation.md#общие-проверки).

## Tests

В `DeepSpaceSaga.Engine.Tests.Ep0056Us0008Tk0002Tests` проверить вклад своего слоя в критерии истории. Для соседних слоёв брать детерминированные входные и ожидаемые данные по контракту. Проверки не заменяют итоговую демонстрацию истории.

- **AC-1.** `HysteresisSurvivesReload` — Для неподвижной и движущейся цели выйти в допуск с обеих сторон. В режиме дальности начать коррекцию за пределом допуска и снять при половине допуска с учётом плавного прекращения тяги.
- **AC-2.** `StableForSixtySeconds` — В течение 60 с после установления на прямом участке удерживать ошибку в пределах большего из 100 м и 5% задания. Для следования измерять расстояние до заданной точки за кормой. Позиция сбоку проходит только проверку дальности.
- **AC-3.** `LostContactEndsControl` — После резкого манёвра ведущего показать восстановление позиции или потерю достижимости без телепортации и превышения нагрузки. При потере цели снять управление без самопроизвольного возврата.

- **AC-4.** `FormationCapEngine` — Проверять достижимость нового положения до снятия старого.

**Общий сценарий.** Сменить «Свободное» на «За кормой» при лимите ниже скорости ведущего. Отклонить невозможное устойчивое следование с причиной, сохранив допустимый предыдущий приказ.

Будущая проверка из корня DSS. Предел дерева процесса 300000 мс.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0056-us0008-tk0002/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:ArtifactsPath = "$run/build"
$env:UseArtifactsOutput = "true"
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj -c Release --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
dotnet format src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Engine/SimulationEngine.KeepDistance.cs src/DeepSpaceSaga.Engine/SimulationEngine.Follow.cs src/DeepSpaceSaga.Engine/SimulationEngine.FlightOrders.cs src/DeepSpaceSaga.Engine/SimulationEngine.FlightSave.cs --report "$run/format-0"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
dotnet format tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Engine.Tests/Ep0056Us0008Tk0002Tests.cs --report "$run/format-1"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
$dll = "$run/build/bin/DeepSpaceSaga.Engine.Tests/release/DeepSpaceSaga.Engine.Tests.dll"
$filter = 'FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0056Us0008Tk0002Tests.HysteresisSurvivesReload|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0056Us0008Tk0002Tests.StableForSixtySeconds|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0056Us0008Tk0002Tests.LostContactEndsControl|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0056Us0008Tk0002Tests.FormationCapEngine'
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
