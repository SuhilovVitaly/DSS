---
epic: EP-0056-maneuver-physics
story: EP-0056-US-0007-intercept
ticket: EP-0056-US-0007-TK-0001-meeting
title: "Найти встречу, учитывая разгон и дугу подхода"
stage: approved
layer: motion
test_project: DeepSpaceSaga.Motion.Tests
depends_on: [EP-0056-US-0005-TK-0003-route-view, EP-0056-US-0006-TK-0003-sync-view]
files_touched: 3
serves: [AC-1, AC-2, AC-3, AC-4]
created: 2026-12-16T07:35:30Z
approval: workflow
revision: 2
updated: 2026-12-17T08:47:24Z
---

# Найти встречу, учитывая разгон и дугу подхода

## Why

[US-0007](../EP-0056-US-0007-intercept.md) · [EP-0056](../../Documentation.md) · Входные тикеты — [EP-0056/US-0005/TK-0003](../../EP-0056-US-0005-route/EP-0056-US-0005-TK-0003-route-view/EP-0056-US-0005-TK-0003-route-view.md), [EP-0056/US-0006/TK-0003](../../EP-0056-US-0006-heading/EP-0056-US-0006-TK-0003-sync-view/EP-0056-US-0006-TK-0003-sync-view.md).

Как капитан, я вижу точку и время встречи, достижимые с моим разгоном и радиусом. Если цель меняет движение, прогноз обновляется от фактического положения корабля.

Передать точку пересечения как кандидата, не считать её доказательством возможности торможения.

## Decisions

2026-12-16T07:35:30Z · «Создай все без моего утверждения и дай мне результат как саммари сторис с пояснением того что в них». Поручение относится к подготовке полного плана. Индивидуального согласования содержания не было.

2026-12-17T08:47:24Z · D-5. «Давай переделаем эпик 55 по твоим рекомендациям. Обнови все сторисы и тикеты и проверь, что нужно изменить в эпике 56 с учетом новых команд.»

## Assumptions

Ограничение поиска 600 с движения. Быстрый перехват определяет относительное положение на общей временной оси, допуск 100 м. После быстрого перехвата нет автоматического торможения.

## Code context

Пути от корня DSS при `3d8df5d06`. Ссылки на задачи обозначают ожидаемую базу после зависимостей. Границы слоя — motion.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Motion/MeetingPlan.cs` | Запланировано в [EP-0055-US-0009-TK-0001-meeting-plan](../../../EP-0055-navigation-commands/EP-0055-US-0009-intercept/EP-0055-US-0009-TK-0001-meeting-plan/EP-0055-US-0009-TK-0001-meeting-plan.md) | В пределах 600 с движения сравнить прогноз цели и время достижимого пути через TurnEntryPlan |
| `src/DeepSpaceSaga.Motion/TurnEntryPlan.cs` | Запланировано в [EP-0056-US-0004-TK-0001-entry](../../EP-0056-US-0004-turn-entry/EP-0056-US-0004-TK-0001-entry/EP-0056-US-0004-TK-0001-entry.md) | При смене наблюдаемой цели пересчитывать оставшийся путь от текущей кривизны и ускорения |
| `tests/DeepSpaceSaga.Motion.Tests/Ep0056Us0007Tk0001Tests.cs` | Новый файл проверок | Проверки ниже для слоя motion |

## Public API after the change

No API change. Сохранить публичные сигнатуры и формат входных команд.

## Implementation steps

1. `MeetingPlan.cs` — В пределах 600 с движения сравнить прогноз цели и время достижимого пути через TurnEntryPlan. Найти первое одновременное сближение до 100 м внутри шага. Сохранить конечную скорость. Различить превышение горизонта, отсутствие данных и доказанную недостижимость.
2. `TurnEntryPlan.cs` — При смене наблюдаемой цели пересчитывать оставшийся путь от текущей кривизны и ускорения. Не использовать запасную точку старого Approach.
3. В `Ep0056Us0007Tk0001Tests.cs` добавить указанные ниже методы [Fact] без параметров. Для каждого отдельный начальный снимок и проверка наблюдаемого результата этого слоя.
4. В пределах перечисленных файлов выполнить проверку D-5. Передать точку пересечения как кандидата, не считать её доказательством возможности торможения. В Ep0056Us0007Tk0001Tests.cs добавить отдельный [Fact] FastContactMotion.

## Out of scope

Не изменять другие слои, управление в тактическом бою, экономику и состав команд EP-0055. Не добавлять моделирование здоровья пилота.

## Invariants

Время в секундах движения, координаты карты × 100 дают метры, км/с × 1000 дают м/с. Общий предел a = min(ускорение двигателя, 9,81 × G × K). Сумма квадратов продольной и боковой компонент ≤ a². Для v > 0 кривизна по модулю ≤ min(1/Rmin, ωmax/v), боковая компонента равна v² × кривизна. При v = 0 сохранять курс. Для переходов ограничить изменение каждой компоненты в осях движения величиной a за время нарастания с одновременной проверкой суммарного предела.

Чистый расчёт от входного состояния. Без часов, RNG, доступа к Engine и скрытым планам. Сравнить один интервал с тем же временем дробными шагами. Основания — `DB/Documentation/00-Process/CLAUDE.md:12–25`, `DB/Documentation/01-Requirements/EngineRequirements.md:29–65` и [правила EP-0056](../../Documentation.md#общие-проверки).

## Tests

В `DeepSpaceSaga.Motion.Tests.Ep0056Us0007Tk0001Tests` проверить вклад своего слоя в критерии истории. Для соседних слоёв брать детерминированные входные и ожидаемые данные по контракту. Проверки не заменяют итоговую демонстрацию истории.

- **AC-1.** `FirstSimultaneousEntry` — Из покоя и на встречных курсах сравнить время входа обоих объектов в допуск 100 м. Засчитывать первое одновременное сближение и сохранять скорость на выходе.
- **AC-2.** `ReplanFromCurvedPose` — Для цели за кормой учесть время торможения и обхода. При изменении скорости цели пересчитать встречу без скачка собственного ускорения и без возврата к старому началу пути.
- **AC-3.** `HorizonIsNotImpossibility` — Различить доказанную невозможность встречи, исчерпание горизонта 600 с и потерю наблюдения. Запрещено подменять встречу достижением прошлой позиции.

- **AC-4.** `FastContactMotion` — Передать точку пересечения как кандидата, не считать её доказательством возможности торможения.

**Общий сценарий.** Для быстрого режима сравнить первый вход и ненулевую относительную скорость с согласованной встречей на тех же исходных данных. Не объявлять успех при более раннем захвате.

Будущая проверка из корня DSS. Предел дерева процесса 300000 мс.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0056-us0007-tk0001/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:ArtifactsPath = "$run/build"
$env:UseArtifactsOutput = "true"
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Motion.Tests/DeepSpaceSaga.Motion.Tests.csproj -c Release --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
dotnet format src/DeepSpaceSaga.Motion/DeepSpaceSaga.Motion.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Motion/MeetingPlan.cs src/DeepSpaceSaga.Motion/TurnEntryPlan.cs --report "$run/format-0"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
dotnet format tests/DeepSpaceSaga.Motion.Tests/DeepSpaceSaga.Motion.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Motion.Tests/Ep0056Us0007Tk0001Tests.cs --report "$run/format-1"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
$dll = "$run/build/bin/DeepSpaceSaga.Motion.Tests/release/DeepSpaceSaga.Motion.Tests.dll"
$filter = 'FullyQualifiedName=DeepSpaceSaga.Motion.Tests.Ep0056Us0007Tk0001Tests.FirstSimultaneousEntry|FullyQualifiedName=DeepSpaceSaga.Motion.Tests.Ep0056Us0007Tk0001Tests.ReplanFromCurvedPose|FullyQualifiedName=DeepSpaceSaga.Motion.Tests.Ep0056Us0007Tk0001Tests.HorizonIsNotImpossibility|FullyQualifiedName=DeepSpaceSaga.Motion.Tests.Ep0056Us0007Tk0001Tests.FastContactMotion'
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
