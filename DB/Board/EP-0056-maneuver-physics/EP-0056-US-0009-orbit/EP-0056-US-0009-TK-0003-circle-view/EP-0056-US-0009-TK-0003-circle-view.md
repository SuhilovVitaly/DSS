---
epic: EP-0056-maneuver-physics
story: EP-0056-US-0009-orbit
ticket: EP-0056-US-0009-TK-0003-circle-view
title: "Показать радиус, скорость и пределы облёта"
stage: approved
layer: client
test_project: DeepSpaceSaga.Client.Tests
depends_on: [EP-0056-US-0009-TK-0002-circle-order]
files_touched: 3
serves: [AC-1, AC-2, AC-3, AC-4]
created: 2026-12-16T07:35:30Z
approval: workflow
revision: 2
updated: 2026-12-17T08:47:24Z
---

# Показать радиус, скорость и пределы облёта

## Why

[US-0009](../EP-0056-US-0009-orbit.md) · [EP-0056](../../Documentation.md) · Входные тикеты — [EP-0056/US-0009/TK-0002](../EP-0056-US-0009-TK-0002-circle-order/EP-0056-US-0009-TK-0002-circle-order.md).

Как штурман, я задаю радиус и сторону облёта. Корабль заранее тормозит, выходит по касательной и удерживает круг вокруг доступного центра.

Показывать положение «Облёт» и ограничивающую фазу в общей карточке.

## Decisions

2026-12-16T07:35:30Z · «Создай все без моего утверждения и дай мне результат как саммари сторис с пояснением того что в них». Поручение относится к подготовке полного плана. Индивидуального согласования содержания не было.

2026-12-17T08:47:24Z · D-5. «Давай переделаем эпик 55 по твоим рекомендациям. Обнови все сторисы и тикеты и проверь, что нужно изменить в эпике 56 с учетом новых команд.»

## Assumptions

Проверять предельные значения на полном обороте в системе карты, включая поступательное движение центра. Допуск max(100 м, 5% радиуса). Указанный радиус фиксирован.

## Code context

Пути от корня DSS при `3d8df5d06`. Ссылки на задачи обозначают ожидаемую базу после зависимостей. Границы слоя — client.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.OrbitObject.cs` | Запланировано в [EP-0055-US-0013-TK-0005-show-orbitobject](../../../EP-0055-navigation-commands/EP-0055-US-0013-circle/EP-0055-US-0013-TK-0005-show-orbitobject/EP-0055-US-0013-TK-0005-show-orbitobject.md) | Показать заданный и минимальный радиусы, сторону, скорость установившегося движения и причину отказа |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/NavigationTrajectoryProjector.cs` | `src/DeepSpaceSaga.Client/UI/Screens/GameSession/NavigationTrajectoryProjector.cs:16–21` | Отобразить торможение, касательную и один прогнозируемый оборот в системе карты |
| `tests/DeepSpaceSaga.Client.Tests/Ep0056Us0009Tk0003Tests.cs` | Новый файл проверок | Проверки ниже для слоя client |

## Public API after the change

No API change. Сохранить публичные сигнатуры и формат входных команд.

## Implementation steps

1. `GameSessionScreen.OrbitObject.cs` — Показать заданный и минимальный радиусы, сторону, скорость установившегося движения и причину отказа.
2. `NavigationTrajectoryProjector.cs` — Отобразить торможение, касательную и один прогнозируемый оборот в системе карты. При неизвестном будущем движении центра ограничить линию.
3. В `Ep0056Us0009Tk0003Tests.cs` добавить указанные ниже методы [Fact] без параметров. Для каждого отдельный начальный снимок и проверка наблюдаемого результата этого слоя.
4. В пределах перечисленных файлов выполнить проверку D-5. Показывать положение «Облёт» и ограничивающую фазу в общей карточке. В Ep0056Us0009Tk0003Tests.cs добавить отдельный [Fact] CircleCapView.

## Out of scope

Не изменять другие слои, управление в тактическом бою, экономику и состав команд EP-0055. Не добавлять моделирование здоровья пилота.

## Invariants

Время в секундах движения, координаты карты × 100 дают метры, км/с × 1000 дают м/с. Общий предел a = min(ускорение двигателя, 9,81 × G × K). Сумма квадратов продольной и боковой компонент ≤ a². Для v > 0 кривизна по модулю ≤ min(1/Rmin, ωmax/v), боковая компонента равна v² × кривизна. При v = 0 сохранять курс. Для переходов ограничить изменение каждой компоненты в осях движения величиной a за время нарастания с одновременной проверкой суммарного предела.

Использовать только принятые данные и общую геометрию Motion. Отрисовка не отправляет команд, не раскрывает скрытые планы и не вызывает Engine напрямую. Основания — `DB/Documentation/00-Process/CLAUDE.md:12–25`, `DB/Documentation/01-Requirements/EngineRequirements.md:29–65` и [правила EP-0056](../../Documentation.md#общие-проверки).

## Tests

В `DeepSpaceSaga.Client.Tests.Ep0056Us0009Tk0003Tests` проверить вклад своего слоя в критерии истории. Для соседних слоёв брать детерминированные входные и ожидаемые данные по контракту. Проверки не заменяют итоговую демонстрацию истории.

- **AC-1.** `RadiusIsNotSilentlyClamped` — Для неподвижного центра сравнить радиусы ниже, на границе и выше минимума класса. Невозможный радиус отклонить с показом причины. При избытке скорости снизить её заранее с сохранением выбранного радиуса.
- **AC-2.** `EntryJoinsCircleSmoothly` — Проверить полный оборот в обе стороны с отклонением не более большего из 100 м и 5% радиуса. Дуга входа не содержит излома на стыке с кругом.
- **AC-3.** `MovingCenterUsesWorldPath` — Для движущегося центра проверять всю мировую траекторию на оборот вперёд. При недостижимости сообщить об этом до запуска или прервать удержание при изменении движения центра.

- **AC-4.** `CircleCapView` — Показывать положение «Облёт» и ограничивающую фазу в общей карточке.

**Общий сценарий.** В «Сопровождение → Облёт» проверить движение центра и потолок мировой скорости на всём обороте. При отсутствии решения сохранить радиус и объяснить отказ.

Будущая проверка из корня DSS. Предел дерева процесса 300000 мс.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0056-us0009-tk0003/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:ArtifactsPath = "$run/build"
$env:UseArtifactsOutput = "true"
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -c Release --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
dotnet format src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.OrbitObject.cs src/DeepSpaceSaga.Client/UI/Screens/GameSession/NavigationTrajectoryProjector.cs --report "$run/format-0"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
dotnet format tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Client.Tests/Ep0056Us0009Tk0003Tests.cs --report "$run/format-1"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
$dll = "$run/build/bin/DeepSpaceSaga.Client.Tests/release/DeepSpaceSaga.Client.Tests.dll"
$filter = 'FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0056Us0009Tk0003Tests.RadiusIsNotSilentlyClamped|FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0056Us0009Tk0003Tests.EntryJoinsCircleSmoothly|FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0056Us0009Tk0003Tests.MovingCenterUsesWorldPath|FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0056Us0009Tk0003Tests.CircleCapView'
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
