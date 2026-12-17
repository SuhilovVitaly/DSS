---
epic: EP-0056-maneuver-physics
story: EP-0056-US-0012-forecast
ticket: EP-0056-US-0012-TK-0002-campaign
title: "Проверить главу «Авроры» и торговый рейс на общей физике"
stage: approved
layer: engine
test_project: DeepSpaceSaga.Engine.Tests
depends_on: [EP-0056-US-0012-TK-0001-parity]
files_touched: 5
serves: [AC-1, AC-2, AC-3, AC-4]
created: 2026-12-16T07:35:30Z
approval: workflow
revision: 2
updated: 2026-12-17T08:47:24Z
---

# Проверить главу «Авроры» и торговый рейс на общей физике

## Why

[US-0012](../EP-0056-US-0012-forecast.md) · [EP-0056](../../Documentation.md) · Входные тикеты — [EP-0056/US-0012/TK-0001](../EP-0056-US-0012-TK-0001-parity/EP-0056-US-0012-TK-0001-parity.md).

Как капитан, я до подтверждения вижу зоны торможения, входа, выхода и повторного разгона. В самой игре могу сравнить расчёт с пройденным путём на разных скоростях времени.

Пересчитать цену по фактической длине и сверить первое событие без повторного списания.

## Decisions

2026-12-16T07:35:30Z · «Создай все без моего утверждения и дай мне результат как саммари сторис с пояснением того что в них». Поручение относится к подготовке полного плана. Индивидуального согласования содержания не было.

2026-12-17T08:47:24Z · D-5. «Давай переделаем эпик 55 по твоим рекомендациям. Обнови все сторисы и тикеты и проверь, что нужно изменить в эпике 56 с учетом новых команд.»

## Assumptions

Проверить маршрут со всеми пятью финишами, быстрый перехват, встречу, отход, все три режима сопровождения, стыковку, взятие курса, синхронизацию, заданную скорость и четыре ручных направления. Сравнить одинаковое время движения. Для статичной контрольной цели предел расхождения прогноза и исполнения в один момент — 1 м, 0,1 м/с и 0,1°. Режимы паузы, ×1 и ×100 сравнивать по времени движения. Ориентир до 200 км — 864 с движения, 125 кг на старте. Новый расход считать по фактическому пути.

## Code context

Пути от корня DSS при `3d8df5d06`. Ссылки на задачи обозначают ожидаемую базу после зависимостей. Границы слоя — engine.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.AuroraMotion.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.AuroraMotion.cs:9–44` | Проверить события входа в зону и обязательные паузы при ×1 и ×100 |
| `src/DeepSpaceSaga.Engine/SimulationEngine.AuroraRescue.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.AuroraRescue.cs:6–14` | Проверить 125 кг на старте и фактический расход до зоны |
| `src/DeepSpaceSaga.Engine/SimulationEngine.ThreatRoutes.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.ThreatRoutes.cs:108–134` | Сопоставить фактический путь с единственным резервом рейса при отклонении, замене корабля, сохранении и возврате |
| `src/DeepSpaceSaga.Engine/SimulationEngine.FlightOrders.cs` | Запланировано в [EP-0055-US-0001-TK-0003-orders](../../../EP-0055-navigation-commands/EP-0055-US-0001-orders/EP-0055-US-0001-TK-0003-orders/EP-0055-US-0001-TK-0003-orders.md) | Сверить состояние каждого приказа и число эффектов при одинаковом времени движения |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0056Us0012Tk0002Tests.cs` | Новый файл проверок | Проверки ниже для слоя engine |

## Public API after the change

No API change. Сохранить публичные сигнатуры и формат входных команд.

## Implementation steps

1. `SimulationEngine.AuroraMotion.cs` — Проверить события входа в зону и обязательные паузы при ×1 и ×100. Сопоставить контрольный отрезок с 864 с движения. Разницу задокументировать без скрытой компенсации.
2. `SimulationEngine.AuroraRescue.cs` — Проверить 125 кг на старте и фактический расход до зоны. Сверить ручную стыковку, повторный автодок, оба заказа и скан маяка. Не менять сюжетные условия ради прохождения проверки.
3. `SimulationEngine.ThreatRoutes.cs` — Сопоставить фактический путь с единственным резервом рейса при отклонении, замене корабля, сохранении и возврате. Соблюдать приоритет захвата.
4. `SimulationEngine.FlightOrders.cs` — Сверить состояние каждого приказа и число эффектов при одинаковом времени движения. Исправления ограничить передачей времени, позы и фактического расхода.
5. В `Ep0056Us0012Tk0002Tests.cs` добавить указанные ниже методы [Fact] без параметров. Для каждого отдельный начальный снимок и проверка наблюдаемого результата этого слоя.
6. В пределах перечисленных файлов выполнить проверку D-5. Пересчитать цену по фактической длине и сверить первое событие без повторного списания. В Ep0056Us0012Tk0002Tests.cs добавить отдельный [Fact] FuelAtEventEngine.

## Out of scope

Не изменять другие слои, управление в тактическом бою, экономику и состав команд EP-0055. Не добавлять моделирование здоровья пилота.

## Invariants

Время в секундах движения, координаты карты × 100 дают метры, км/с × 1000 дают м/с. Общий предел a = min(ускорение двигателя, 9,81 × G × K). Сумма квадратов продольной и боковой компонент ≤ a². Для v > 0 кривизна по модулю ≤ min(1/Rmin, ωmax/v), боковая компонента равна v² × кривизна. При v = 0 сохранять курс. Для переходов ограничить изменение каждой компоненты в осях движения величиной a за время нарастания с одновременной проверкой суммарного предела.

Engine отвечает за принятый приказ, дедупликацию, наблюдаемость и фактический расход. Запрос не подтверждает выполнение. Не менять тактическое движение и торговые правила. Основания — `DB/Documentation/00-Process/CLAUDE.md:12–25`, `DB/Documentation/01-Requirements/EngineRequirements.md:29–65` и [правила EP-0056](../../Documentation.md#общие-проверки).

## Tests

В `DeepSpaceSaga.Engine.Tests.Ep0056Us0012Tk0002Tests` проверить вклад своего слоя в критерии истории. Для соседних слоёв брать детерминированные входные и ожидаемые данные по контракту. Проверки не заменяют итоговую демонстрацию истории.

- **AC-1.** `OrderMatrixSameMotionTime` — Для каждой строки матрицы эпика сопоставить прогноз, фактический путь и итог. Проверить пределы A2, одинаковые события на ×1, ×100 и длинном шаге. После потери наблюдения не выдавать будущие координаты.
- **AC-2.** `AuroraTwoVisitsAndBeacon` — В первой главе пройти участок от маяка до «Авроры», первый Dock, последующий автоматический подход, заказы Пирса 7 и возврат к маяку. Сверить длительность с ориентиром в три игровых дня и возможность пройти маршрут с запасом топлива. Отклонения времени и расхода показать владельцу до принятия баланса.
- **AC-3.** `DiversionKeepsOneReserve` — В торговом рейсе проверить отмену, перемену корабля и восстановление с резервом. Списание соответствует реальному пути, без дублирования резерва, сдачи груза или скана. Сравнить читаемость дуг на М100 и локальном масштабе.

- **AC-4.** `FuelAtEventEngine` — Пересчитать цену по фактической длине и сверить первое событие без повторного списания.

**Общий сценарий.** Для двух блоков, контекстных команд и пяти финишей сравнить путь, расход и остаток до первой границы. Автозамедление меняет реальное время ожидания, физика и цена на одинаковом пути совпадают.

Будущая проверка из корня DSS. Предел дерева процесса 300000 мс.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0056-us0012-tk0002/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:ArtifactsPath = "$run/build"
$env:UseArtifactsOutput = "true"
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj -c Release --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
dotnet format src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Engine/SimulationEngine.AuroraMotion.cs src/DeepSpaceSaga.Engine/SimulationEngine.AuroraRescue.cs src/DeepSpaceSaga.Engine/SimulationEngine.ThreatRoutes.cs src/DeepSpaceSaga.Engine/SimulationEngine.FlightOrders.cs --report "$run/format-0"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
dotnet format tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Engine.Tests/Ep0056Us0012Tk0002Tests.cs --report "$run/format-1"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
$dll = "$run/build/bin/DeepSpaceSaga.Engine.Tests/release/DeepSpaceSaga.Engine.Tests.dll"
$filter = 'FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0056Us0012Tk0002Tests.OrderMatrixSameMotionTime|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0056Us0012Tk0002Tests.AuroraTwoVisitsAndBeacon|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0056Us0012Tk0002Tests.DiversionKeepsOneReserve|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0056Us0012Tk0002Tests.FuelAtEventEngine'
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
