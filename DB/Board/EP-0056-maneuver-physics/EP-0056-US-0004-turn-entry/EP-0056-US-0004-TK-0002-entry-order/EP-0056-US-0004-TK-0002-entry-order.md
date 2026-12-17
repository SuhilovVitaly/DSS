---
epic: EP-0056-maneuver-physics
story: EP-0056-US-0004-turn-entry
ticket: EP-0056-US-0004-TK-0002-entry-order
title: "Проверять выполнимость поворота до принятия приказа"
stage: approved
layer: engine
test_project: DeepSpaceSaga.Engine.Tests
depends_on: [EP-0056-US-0004-TK-0001-entry]
files_touched: 4
serves: [AC-1, AC-2, AC-3, AC-4]
created: 2026-12-16T07:35:30Z
approval: workflow
revision: 2
updated: 2026-12-17T08:47:24Z
---

# Проверять выполнимость поворота до принятия приказа

## Why

[US-0004](../EP-0056-US-0004-turn-entry.md) · [EP-0056](../../Documentation.md) · Входные тикеты — [EP-0056/US-0004/TK-0001](../EP-0056-US-0004-TK-0001-entry/EP-0056-US-0004-TK-0001-entry.md).

Как капитан, я вижу начало торможения до изгиба маршрута. Корабль плавно входит в дугу, проходит её и восстанавливает разрешённую скорость там, где достаточно места.

Перестраивать остаток при изменении лимита до дуги.

## Decisions

2026-12-16T07:35:30Z · «Создай все без моего утверждения и дай мне результат как саммари сторис с пояснением того что в них». Поручение относится к подготовке полного плана. Индивидуального согласования содержания не было.

2026-12-17T08:47:24Z · D-5. «Давай переделаем эпик 55 по твоим рекомендациям. Обнови все сторисы и тикеты и проверь, что нужно изменить в эпике 56 с учетом новых команд.»

## Assumptions

В прямолинейном эталоне при Δv ≥ aτ время T = Δv/a + τ, иначе T = 2√(Δvτ/a). Путь равен T × (vнач + vкон)/2. Здесь τ — время нарастания, Δv — модуль изменения. Формулы действуют для нулевого усилия на обоих концах. При перепланировании сначала учесть уже набранное усилие. При недостаточном запасе на смену цели показать причину либо возможный новый заход.

## Code context

Пути от корня DSS при `3d8df5d06`. Ссылки на задачи обозначают ожидаемую базу после зависимостей. Границы слоя — engine.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.FlightOrders.cs` | Запланировано в [EP-0055-US-0001-TK-0003-orders](../../../EP-0055-navigation-commands/EP-0055-US-0001-orders/EP-0055-US-0001-TK-0003-orders/EP-0055-US-0001-TK-0003-orders.md) | Учитывать запрет менять скорость, текущую фазу и предел следующего участка до смены ID |
| `src/DeepSpaceSaga.Engine/SimulationEngine.GoTo.cs` | Запланировано в [EP-0055-US-0005-TK-0002-execute-goto](../../../EP-0055-navigation-commands/EP-0055-US-0005-goto/EP-0055-US-0005-TK-0002-execute-goto/EP-0055-US-0005-TK-0002-execute-goto.md) | Доводить вход, дугу и выход с сохранением положения между фазами |
| `src/DeepSpaceSaga.Engine/SimulationEngine.FlightSave.cs` | Запланировано в [EP-0055-US-0001-TK-0004-persist](../../../EP-0055-navigation-commands/EP-0055-US-0001-orders/EP-0055-US-0001-TK-0004-persist/EP-0055-US-0001-TK-0004-persist.md) | Сохранить параметры текущего входа и восстановить их без повторной активации команды |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0056Us0004Tk0002Tests.cs` | Новый файл проверок | Проверки ниже для слоя engine |

## Public API after the change

No API change. Сохранить публичные сигнатуры и формат входных команд.

## Implementation steps

1. `SimulationEngine.FlightOrders.cs` — Учитывать запрет менять скорость, текущую фазу и предел следующего участка до смены ID. Отклонить недостижимое задание без потери прежнего.
2. `SimulationEngine.GoTo.cs` — Доводить вход, дугу и выход с сохранением положения между фазами. Передать в снимок рассчитанную скорость входа и факт повторного захода.
3. `SimulationEngine.FlightSave.cs` — Сохранить параметры текущего входа и восстановить их без повторной активации команды. Для прежней версии пересчитать допустимый остаток.
4. В `Ep0056Us0004Tk0002Tests.cs` добавить указанные ниже методы [Fact] без параметров. Для каждого отдельный начальный снимок и проверка наблюдаемого результата этого слоя.
5. В пределах перечисленных файлов выполнить проверку D-5. Перестраивать остаток при изменении лимита до дуги. В Ep0056Us0004Tk0002Tests.cs добавить отдельный [Fact] CappedTurnEngine.

## Out of scope

Не изменять другие слои, управление в тактическом бою, экономику и состав команд EP-0055. Не добавлять моделирование здоровья пилота.

## Invariants

Время в секундах движения, координаты карты × 100 дают метры, км/с × 1000 дают м/с. Общий предел a = min(ускорение двигателя, 9,81 × G × K). Сумма квадратов продольной и боковой компонент ≤ a². Для v > 0 кривизна по модулю ≤ min(1/Rmin, ωmax/v), боковая компонента равна v² × кривизна. При v = 0 сохранять курс. Для переходов ограничить изменение каждой компоненты в осях движения величиной a за время нарастания с одновременной проверкой суммарного предела.

Engine отвечает за принятый приказ, дедупликацию, наблюдаемость и фактический расход. Запрос не подтверждает выполнение. Не менять тактическое движение и торговые правила. Основания — `DB/Documentation/00-Process/CLAUDE.md:12–25`, `DB/Documentation/01-Requirements/EngineRequirements.md:29–65` и [правила EP-0056](../../Documentation.md#общие-проверки).

## Tests

В `DeepSpaceSaga.Engine.Tests.Ep0056Us0004Tk0002Tests` проверить вклад своего слоя в критерии истории. Для соседних слоёв брать детерминированные входные и ожидаемые данные по контракту. Проверки не заменяют итоговую демонстрацию истории.

- **AC-1.** `TransitionKeepsPose` — На поворотах 30°, 90° и 180° проверить непрерывность положения, курса, скорости, тяги и кривизны на обеих границах дуги. Сопоставить разгон после поворота с оставшимся тормозным путём.
- **AC-2.** `InfeasibleDoesNotReplace` — В сцене A3 сравнить скорость входа и начало торможения. При недостатке места построить допустимый более широкий заход или показать причину недостижимости до замены текущего приказа.
- **AC-3.** `NoAccelerationBeforeStop` — При запрете менять скорость сохранить её, перепланировать дугу или отказать. Если приказ требует конечной остановки, запретить лишний разгон после выхода.

- **AC-4.** `CappedTurnEngine` — Перестраивать остаток при изменении лимита до дуги.

**Общий сценарий.** Сравнить один изгиб при MAX и 50%. Восстановление скорости за поворотом ограничено потолком и следующим финишем. Если места нет, показать новый заход или отказ.

Будущая проверка из корня DSS. Предел дерева процесса 300000 мс.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0056-us0004-tk0002/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:ArtifactsPath = "$run/build"
$env:UseArtifactsOutput = "true"
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj -c Release --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
dotnet format src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Engine/SimulationEngine.FlightOrders.cs src/DeepSpaceSaga.Engine/SimulationEngine.GoTo.cs src/DeepSpaceSaga.Engine/SimulationEngine.FlightSave.cs --report "$run/format-0"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
dotnet format tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Engine.Tests/Ep0056Us0004Tk0002Tests.cs --report "$run/format-1"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
$dll = "$run/build/bin/DeepSpaceSaga.Engine.Tests/release/DeepSpaceSaga.Engine.Tests.dll"
$filter = 'FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0056Us0004Tk0002Tests.TransitionKeepsPose|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0056Us0004Tk0002Tests.InfeasibleDoesNotReplace|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0056Us0004Tk0002Tests.NoAccelerationBeforeStop|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0056Us0004Tk0002Tests.CappedTurnEngine'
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
