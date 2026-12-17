---
epic: EP-0056-maneuver-physics
story: EP-0056-US-0011-continuity
ticket: EP-0056-US-0011-TK-0004-resume-view
title: "Восстановить согласованный прогноз с первого снимка"
stage: approved
layer: client
test_project: DeepSpaceSaga.Client.Tests
depends_on: [EP-0056-US-0011-TK-0003-handoff]
files_touched: 4
serves: [AC-1, AC-2, AC-3, AC-4]
created: 2026-12-16T07:35:30Z
approval: workflow
revision: 2
updated: 2026-12-17T08:47:24Z
---

# Восстановить согласованный прогноз с первого снимка

## Why

[US-0011](../EP-0056-US-0011-continuity.md) · [EP-0056](../../Documentation.md) · Входные тикеты — [EP-0056/US-0011/TK-0003](../EP-0056-US-0011-TK-0003-handoff/EP-0056-US-0011-TK-0003-handoff.md).

Как капитан, я отменяю или заменяю приказ на ходу и могу продолжить полёт из сохранения. Корабль не теряет инерцию и не получает бесплатную остановку.

Восстановить прогноз от текущей позы и показать явное продолжение.

## Decisions

2026-12-16T07:35:30Z · «Создай все без моего утверждения и дай мне результат как саммари сторис с пояснением того что в них». Поручение относится к подготовке полного плана. Индивидуального согласования содержания не было.

2026-12-17T08:47:24Z · D-5. «Давай переделаем эпик 55 по твоим рекомендациям. Обнови все сторисы и тикеты и проверь, что нужно изменить в эпике 56 с учетом новых команд.»

## Assumptions

Сохранять прогресс, параметры задания и фактическую фазу. Пауза мира не расходует время движения. Снятие задания оставляет инерцию и переходную фазу. Удалённые приказы недоступны для нового ввода.

## Code context

Пути от корня DSS при `3d8df5d06`. Ссылки на задачи обозначают ожидаемую базу после зависимостей. Границы слоя — client.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.FlightOrders.cs` | Запланировано в [EP-0055-US-0001-TK-0005-card](../../../EP-0055-navigation-commands/EP-0055-US-0001-orders/EP-0055-US-0001-TK-0005-card/EP-0055-US-0001-TK-0005-card.md) | Сразу показывать восстановленную фазу и причину прерывания |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.ManualAxes.cs` | `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.ManualAxes.cs:8–15` | Очистить физические удержания предыдущего мира без сброса видимого выбега |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/NavigationTrajectoryProjector.cs` | `src/DeepSpaceSaga.Client/UI/Screens/GameSession/NavigationTrajectoryProjector.cs:16–21` | Сбросить прошлый прогноз и пересчитать от принятой позы, в том числе при продолжении маршрута и старого слота |
| `tests/DeepSpaceSaga.Client.Tests/Ep0056Us0011Tk0004Tests.cs` | Новый файл проверок | Проверки ниже для слоя client |

## Public API after the change

No API change. Сохранить публичные сигнатуры и формат входных команд.

## Implementation steps

1. `GameSessionScreen.FlightOrders.cs` — Сразу показывать восстановленную фазу и причину прерывания. Не предлагать повтор удалённого Approach.
2. `GameSessionScreen.ManualAxes.cs` — Очистить физические удержания предыдущего мира без сброса видимого выбега.
3. `NavigationTrajectoryProjector.cs` — Сбросить прошлый прогноз и пересчитать от принятой позы, в том числе при продолжении маршрута и старого слота.
4. В `Ep0056Us0011Tk0004Tests.cs` добавить указанные ниже методы [Fact] без параметров. Для каждого отдельный начальный снимок и проверка наблюдаемого результата этого слоя.
5. В пределах перечисленных файлов выполнить проверку D-5. Восстановить прогноз от текущей позы и показать явное продолжение. В Ep0056Us0011Tk0004Tests.cs добавить отдельный [Fact] ResumeEffortView.

## Out of scope

Не изменять другие слои, управление в тактическом бою, экономику и состав команд EP-0055. Не добавлять моделирование здоровья пилота.

## Invariants

Время в секундах движения, координаты карты × 100 дают метры, км/с × 1000 дают м/с. Общий предел a = min(ускорение двигателя, 9,81 × G × K). Сумма квадратов продольной и боковой компонент ≤ a². Для v > 0 кривизна по модулю ≤ min(1/Rmin, ωmax/v), боковая компонента равна v² × кривизна. При v = 0 сохранять курс. Для переходов ограничить изменение каждой компоненты в осях движения величиной a за время нарастания с одновременной проверкой суммарного предела.

Использовать только принятые данные и общую геометрию Motion. Отрисовка не отправляет команд, не раскрывает скрытые планы и не вызывает Engine напрямую. Основания — `DB/Documentation/00-Process/CLAUDE.md:12–25`, `DB/Documentation/01-Requirements/EngineRequirements.md:29–65` и [правила EP-0056](../../Documentation.md#общие-проверки).

## Tests

В `DeepSpaceSaga.Client.Tests.Ep0056Us0011Tk0004Tests` проверить вклад своего слоя в критерии истории. Для соседних слоёв брать детерминированные входные и ожидаемые данные по контракту. Проверки не заменяют итоговую демонстрацию истории.

- **AC-1.** `FirstFrameAfterRestore` — Во время набора тяги, входа в дугу, максимальной кривизны и торможения сравнить непрерывный полёт с сохранением и загрузкой. Восстановить вектор ускорения, фазу, ограничения, цель, прогресс, выбранную скорость и единственность событий.
- **AC-2.** `NoPhantomHeldInput` — Пауза симуляции замораживает все величины. Приостановка маршрута освобождает управление с плавным снятием усилия. Возобновление ведёт от фактической позиции к текущей точке. Отмена не вызывает торможение до нуля.
- **AC-3.** `LegacyReadOnlyCard` — Старый слот без профиля получает параметры класса и согласованное начало перехода. Для старого Approach сохранить исходную цель и критерий однократного завершения с перепланированием под лимиты, без нового доступного приказа. При невозможности сообщить причину и безопасно снять управление.

- **AC-4.** `ResumeEffortView` — Восстановить прогноз от текущей позы и показать явное продолжение.

**Общий сценарий.** Восстановить финальное сближение и отход на дуге. Тяга, профиль, предел, относительная ошибка и остаток времени сохраняются. Прерывание оставляет одну паузу маршрута.

Будущая проверка из корня DSS. Предел дерева процесса 300000 мс.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0056-us0011-tk0004/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:ArtifactsPath = "$run/build"
$env:UseArtifactsOutput = "true"
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -c Release --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
dotnet format src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.FlightOrders.cs src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.ManualAxes.cs src/DeepSpaceSaga.Client/UI/Screens/GameSession/NavigationTrajectoryProjector.cs --report "$run/format-0"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
dotnet format tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Client.Tests/Ep0056Us0011Tk0004Tests.cs --report "$run/format-1"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
$dll = "$run/build/bin/DeepSpaceSaga.Client.Tests/release/DeepSpaceSaga.Client.Tests.dll"
$filter = 'FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0056Us0011Tk0004Tests.FirstFrameAfterRestore|FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0056Us0011Tk0004Tests.NoPhantomHeldInput|FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0056Us0011Tk0004Tests.LegacyReadOnlyCard|FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0056Us0011Tk0004Tests.ResumeEffortView'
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
