---
epic: EP-0056-maneuver-physics
story: EP-0056-US-0008-formation
ticket: EP-0056-US-0008-TK-0003-tracking-view
title: "Объяснять поправки курса и потерю строя"
stage: approved
layer: client
test_project: DeepSpaceSaga.Client.Tests
depends_on: [EP-0056-US-0008-TK-0002-tracking-order]
files_touched: 4
serves: [AC-1, AC-2, AC-3, AC-4]
created: 2026-12-16T07:35:30Z
approval: workflow
revision: 2
updated: 2026-12-17T08:47:24Z
---

# Объяснять поправки курса и потерю строя

## Why

[US-0008](../EP-0056-US-0008-formation.md) · [EP-0056](../../Documentation.md) · Входные тикеты — [EP-0056/US-0008/TK-0002](../EP-0056-US-0008-TK-0002-tracking-order/EP-0056-US-0008-TK-0002-tracking-order.md).

Как пилот, я выбираю удержание дальности с любой стороны или конкретного места за ведущим. Корабль плавно исправляет отставание и не меняет тягу на противоположную при каждой малой ошибке.

В одном меню указывать причину и ошибку выбранного положения.

## Decisions

2026-12-16T07:35:30Z · «Создай все без моего утверждения и дай мне результат как саммари сторис с пояснением того что в них». Поручение относится к подготовке полного плана. Индивидуального согласования содержания не было.

2026-12-17T08:47:24Z · D-5. «Давай переделаем эпик 55 по твоим рекомендациям. Обнови все сторисы и тикеты и проверь, что нужно изменить в эпике 56 с учетом новых команд.»

## Assumptions

Допуск max(100 м, 5% задания), снятие коррекции дальности при половине допуска. Не путать ошибку скалярной дальности и ошибку положения за кормой.

## Code context

Пути от корня DSS при `3d8df5d06`. Ссылки на задачи обозначают ожидаемую базу после зависимостей. Границы слоя — client.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.KeepDistance.cs` | Запланировано в [EP-0055-US-0011-TK-0004-show-keepdistance](../../../EP-0055-navigation-commands/EP-0055-US-0011-distance/EP-0055-US-0011-TK-0004-show-keepdistance/EP-0055-US-0011-TK-0004-show-keepdistance.md) | Показать кольцо допуска и фазу коррекции или удержания |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.Follow.cs` | Запланировано в [EP-0055-US-0012-TK-0004-show-follow](../../../EP-0055-navigation-commands/EP-0055-US-0012-follow/EP-0055-US-0012-TK-0004-show-follow/EP-0055-US-0012-TK-0004-show-follow.md) | Показать кормовой маркер, ошибку позиции и предупреждение о недостижимости |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/NavigationTrajectoryProjector.cs` | `src/DeepSpaceSaga.Client/UI/Screens/GameSession/NavigationTrajectoryProjector.cs:16–21` | Ограничивать длину прогноза сроком наблюдения цели и очищать устаревшие маркеры |
| `tests/DeepSpaceSaga.Client.Tests/Ep0056Us0008Tk0003Tests.cs` | Новый файл проверок | Проверки ниже для слоя client |

## Public API after the change

No API change. Сохранить публичные сигнатуры и формат входных команд.

## Implementation steps

1. `GameSessionScreen.KeepDistance.cs` — Показать кольцо допуска и фазу коррекции или удержания. Не предлагать снятый разовый отход.
2. `GameSessionScreen.Follow.cs` — Показать кормовой маркер, ошибку позиции и предупреждение о недостижимости. Смена на удержание дальности возможна только после действия игрока.
3. `NavigationTrajectoryProjector.cs` — Ограничивать длину прогноза сроком наблюдения цели и очищать устаревшие маркеры.
4. В `Ep0056Us0008Tk0003Tests.cs` добавить указанные ниже методы [Fact] без параметров. Для каждого отдельный начальный снимок и проверка наблюдаемого результата этого слоя.
5. В пределах перечисленных файлов выполнить проверку D-5. В одном меню указывать причину и ошибку выбранного положения. В Ep0056Us0008Tk0003Tests.cs добавить отдельный [Fact] FormationCapView.

## Out of scope

Не изменять другие слои, управление в тактическом бою, экономику и состав команд EP-0055. Не добавлять моделирование здоровья пилота.

## Invariants

Время в секундах движения, координаты карты × 100 дают метры, км/с × 1000 дают м/с. Общий предел a = min(ускорение двигателя, 9,81 × G × K). Сумма квадратов продольной и боковой компонент ≤ a². Для v > 0 кривизна по модулю ≤ min(1/Rmin, ωmax/v), боковая компонента равна v² × кривизна. При v = 0 сохранять курс. Для переходов ограничить изменение каждой компоненты в осях движения величиной a за время нарастания с одновременной проверкой суммарного предела.

Использовать только принятые данные и общую геометрию Motion. Отрисовка не отправляет команд, не раскрывает скрытые планы и не вызывает Engine напрямую. Основания — `DB/Documentation/00-Process/CLAUDE.md:12–25`, `DB/Documentation/01-Requirements/EngineRequirements.md:29–65` и [правила EP-0056](../../Documentation.md#общие-проверки).

## Tests

В `DeepSpaceSaga.Client.Tests.Ep0056Us0008Tk0003Tests` проверить вклад своего слоя в критерии истории. Для соседних слоёв брать детерминированные входные и ожидаемые данные по контракту. Проверки не заменяют итоговую демонстрацию истории.

- **AC-1.** `RangeRingAndCorrection` — Для неподвижной и движущейся цели выйти в допуск с обеих сторон. В режиме дальности начать коррекцию за пределом допуска и снять при половине допуска с учётом плавного прекращения тяги.
- **AC-2.** `AftErrorNotScalarRange` — В течение 60 с после установления на прямом участке удерживать ошибку в пределах большего из 100 м и 5% задания. Для следования измерять расстояние до заданной точки за кормой. Позиция сбоку проходит только проверку дальности.
- **AC-3.** `LostFormationWarning` — После резкого манёвра ведущего показать восстановление позиции или потерю достижимости без телепортации и превышения нагрузки. При потере цели снять управление без самопроизвольного возврата.

- **AC-4.** `FormationCapView` — В одном меню указывать причину и ошибку выбранного положения.

**Общий сценарий.** Сменить «Свободное» на «За кормой» при лимите ниже скорости ведущего. Отклонить невозможное устойчивое следование с причиной, сохранив допустимый предыдущий приказ.

Будущая проверка из корня DSS. Предел дерева процесса 300000 мс.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0056-us0008-tk0003/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:ArtifactsPath = "$run/build"
$env:UseArtifactsOutput = "true"
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -c Release --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
dotnet format src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.KeepDistance.cs src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.Follow.cs src/DeepSpaceSaga.Client/UI/Screens/GameSession/NavigationTrajectoryProjector.cs --report "$run/format-0"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
dotnet format tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Client.Tests/Ep0056Us0008Tk0003Tests.cs --report "$run/format-1"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
$dll = "$run/build/bin/DeepSpaceSaga.Client.Tests/release/DeepSpaceSaga.Client.Tests.dll"
$filter = 'FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0056Us0008Tk0003Tests.RangeRingAndCorrection|FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0056Us0008Tk0003Tests.AftErrorNotScalarRange|FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0056Us0008Tk0003Tests.LostFormationWarning|FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0056Us0008Tk0003Tests.FormationCapView'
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
