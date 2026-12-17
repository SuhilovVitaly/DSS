---
epic: EP-0056-maneuver-physics
story: EP-0056-US-0002-thrust
ticket: EP-0056-US-0002-TK-0003-speed-view
title: "Отразить выбег после отпускания и реальную точку остановки"
stage: approved
layer: client
test_project: DeepSpaceSaga.Client.Tests
depends_on: [EP-0056-US-0002-TK-0002-advance]
files_touched: 4
serves: [AC-1, AC-2, AC-3, AC-4]
created: 2026-12-16T07:35:30Z
approval: workflow
revision: 2
updated: 2026-12-17T08:47:24Z
---

# Отразить выбег после отпускания и реальную точку остановки

## Why

[US-0002](../EP-0056-US-0002-thrust.md) · [EP-0056](../../Documentation.md) · Входные тикеты — [EP-0056/US-0002/TK-0002](../EP-0056-US-0002-TK-0002-advance/EP-0056-US-0002-TK-0002-advance.md).

Как пилот, я удерживаю тягу, сбрасываю её или задаю скорость. Двигатель плавно набирает усилие и заранее снижает его перед окончанием манёвра. На карте видна точка полной остановки.

Показать заданный предел отдельно от текущей скорости и длины торможения.

## Decisions

2026-12-16T07:35:30Z · «Создай все без моего утверждения и дай мне результат как саммари сторис с пояснением того что в них». Поручение относится к подготовке полного плана. Индивидуального согласования содержания не было.

2026-12-17T08:47:24Z · D-5. «Давай переделаем эпик 55 по твоим рекомендациям. Обнови все сторисы и тикеты и проверь, что нужно изменить в эпике 56 с учетом новых команд.»

## Assumptions

В прямолинейном эталоне при Δv ≥ aτ время T = Δv/a + τ, иначе T = 2√(Δvτ/a). Путь равен T × (vнач + vкон)/2. Здесь τ — время нарастания, Δv — модуль изменения. Формулы действуют для нулевого усилия на обоих концах. При перепланировании сначала учесть уже набранное усилие. При недостаточном запасе на смену цели показать причину либо возможный новый заход.

## Code context

Пути от корня DSS при `3d8df5d06`. Ссылки на задачи обозначают ожидаемую базу после зависимостей. Границы слоя — client.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.SetSpeed.cs` | Запланировано в [EP-0055-US-0003-TK-0004-show-setspeed](../../../EP-0055-navigation-commands/EP-0055-US-0003-speed/EP-0055-US-0003-TK-0004-show-setspeed/EP-0055-US-0003-TK-0004-show-setspeed.md) | Разделить заданную и фактическую скорость |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.ManualAxes.cs` | `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.ManualAxes.cs:8–15` | Снимать только активное удержание |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/NavigationTrajectoryProjector.cs` | `src/DeepSpaceSaga.Client/UI/Screens/GameSession/NavigationTrajectoryProjector.cs:16–21` | Отметить конец торможения только при достижимости нуля |
| `tests/DeepSpaceSaga.Client.Tests/Ep0056Us0002Tk0003Tests.cs` | Новый файл проверок | Проверки ниже для слоя client |

## Public API after the change

No API change. Сохранить публичные сигнатуры и формат входных команд.

## Implementation steps

1. `GameSessionScreen.SetSpeed.cs` — Разделить заданную и фактическую скорость. Числовой ноль и отметка Stop задают один запрос. Использовать прогноз от текущего усилия.
2. `GameSessionScreen.ManualAxes.cs` — Снимать только активное удержание. Исключить повтор при автоповторе клавиши и потере фокуса.
3. `NavigationTrajectoryProjector.cs` — Отметить конец торможения только при достижимости нуля. Обновлять при смене знака тяги и состояния двигателя.
4. В `Ep0056Us0002Tk0003Tests.cs` добавить указанные ниже методы [Fact] без параметров. Для каждого отдельный начальный снимок и проверка наблюдаемого результата этого слоя.
5. В пределах перечисленных файлов выполнить проверку D-5. Показать заданный предел отдельно от текущей скорости и длины торможения. В Ep0056Us0002Tk0003Tests.cs добавить отдельный [Fact] CeilingRampView.

## Out of scope

Не изменять другие слои, управление в тактическом бою, экономику и состав команд EP-0055. Не добавлять моделирование здоровья пилота.

## Invariants

Время в секундах движения, координаты карты × 100 дают метры, км/с × 1000 дают м/с. Общий предел a = min(ускорение двигателя, 9,81 × G × K). Сумма квадратов продольной и боковой компонент ≤ a². Для v > 0 кривизна по модулю ≤ min(1/Rmin, ωmax/v), боковая компонента равна v² × кривизна. При v = 0 сохранять курс. Для переходов ограничить изменение каждой компоненты в осях движения величиной a за время нарастания с одновременной проверкой суммарного предела.

Использовать только принятые данные и общую геометрию Motion. Отрисовка не отправляет команд, не раскрывает скрытые планы и не вызывает Engine напрямую. Основания — `DB/Documentation/00-Process/CLAUDE.md:12–25`, `DB/Documentation/01-Requirements/EngineRequirements.md:29–65` и [правила EP-0056](../../Documentation.md#общие-проверки).

## Tests

В `DeepSpaceSaga.Client.Tests.Ep0056Us0002Tk0003Tests` проверить вклад своего слоя в критерии истории. Для соседних слоёв брать детерминированные входные и ожидаемые данные по контракту. Проверки не заменяют итоговую демонстрацию истории.

- **AC-1.** `TargetAndActualStayDistinct` — Из покоя задать 600 м/с, затем 200 м/с и ноль. На коротком изменении скорости профиль успевает сменить нарастание спадом до предельной тяги. Цель достигается без перескока и обратного хода.
- **AC-2.** `ReleaseShowsCoastDistance` — При отпускании ручной тяги ускорение плавно возвращается к нулю. Учитывать остаточное изменение скорости в прогнозе. При смене знака проходить через ноль, повторный ввод не обнуляет ускорение.
- **AC-3.** `NoMarkerWhenThrustLost` — Сверить контрольную остановку A3, повтор на стоянке, нехватку топлива и отказ двигателя. При физическом отказе тяга пропадает, сохраняется движение по инерции.

- **AC-4.** `CeilingRampView` — Показать заданный предел отдельно от текущей скорости и длины торможения.

**Общий сценарий.** Стоп и 0%, MAX и 100% попарно совпадают на одинаковом входе. Понижение потолка на ходу даёт плавное торможение, без мгновенной обрезки скорости.

Будущая проверка из корня DSS. Предел дерева процесса 300000 мс.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0056-us0002-tk0003/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:ArtifactsPath = "$run/build"
$env:UseArtifactsOutput = "true"
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -c Release --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
dotnet format src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.SetSpeed.cs src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.ManualAxes.cs src/DeepSpaceSaga.Client/UI/Screens/GameSession/NavigationTrajectoryProjector.cs --report "$run/format-0"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
dotnet format tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Client.Tests/Ep0056Us0002Tk0003Tests.cs --report "$run/format-1"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
$dll = "$run/build/bin/DeepSpaceSaga.Client.Tests/release/DeepSpaceSaga.Client.Tests.dll"
$filter = 'FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0056Us0002Tk0003Tests.TargetAndActualStayDistinct|FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0056Us0002Tk0003Tests.ReleaseShowsCoastDistance|FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0056Us0002Tk0003Tests.NoMarkerWhenThrustLost|FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0056Us0002Tk0003Tests.CeilingRampView'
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
