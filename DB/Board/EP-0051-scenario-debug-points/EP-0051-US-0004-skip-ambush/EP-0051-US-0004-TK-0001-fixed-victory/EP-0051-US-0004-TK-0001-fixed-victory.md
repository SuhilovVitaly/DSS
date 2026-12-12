---
epic: EP-0051-scenario-debug-points
story: EP-0051-US-0004-skip-ambush
ticket: EP-0051-US-0004-TK-0001-fixed-victory
title: "Фиксированная победа в изолированной засаде"
stage: implemented
approval_kind: delegated-planning
current_review: complete
layer: engine
depends_on: [EP-0051-US-0003-TK-0002-number-command, EP-0049-US-0001-TK-0003-captive-view, EP-0049-US-0005-TK-0004-loss-screen]
files_touched: 6
serves: [AC-01, AC-02]
created: 2026-12-12T08:43:58Z
revision: 1
---

# Фиксированная победа в изолированной засаде

## Why

Из любого стабильного хода первой засады попасть в одинаковые результаты и продолжить без повторного боя. Результат тикета — фиксированная победа в изолированной засаде. [История](../EP-0051-US-0004-skip-ambush.md) · [Правила и таблица состояний](../../Documentation.md).

## Decisions

- «первый бой. я не хочу каждый раз его проходить. в сценарии должна быть команда некст для консоли которая доводит сценарий до новой точки. в нашем случае первый некст - все дроны врага уничтожены доступен 1 пленный. Эти точки сценария нужно продумать и хранить в сценарии»
- «ты прав вопрос 2 ответ не 2 а 3 повреждения минимальные. Вопрос 3 - реализуй все варианты мне нравится»
- «Любого одного из выживших. Все пилоты в этой засаде — андроиды, сцена учитывает выбор.»
- «Закончить прохождение с возможностью загрузки или новой игры.»

Время записи в Board — 2026-12-12T08:43:58Z, UTC. Исходные решения и контекст ответов сохранены в журнале эпика.

## Assumptions

Сценарий задаёт урон и расход относительно стартового состава. При изменении состава валидация рецепта требует обновления эталона. Все имена новых типов и методов ниже предложены для реализации. Предшествующие задачи — EP-0051-US-0003-TK-0002-number-command, EP-0049-US-0001-TK-0003-captive-view, EP-0049-US-0005-TK-0004-loss-screen.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/TacticalBattle/TacticalBattleSession.cs` | `src/DeepSpaceSaga.Engine/TacticalBattle/TacticalBattleSession.cs:185` | Добавить отдельный способ материализовать заданный итог в чистой стартовой сессии. Применить профиль собственного урона и расхода, штатно завершить бой со всеми вражескими дронами в Destroyed. |
| `src/DeepSpaceSaga.Engine/SimulationEngine.ScenarioPoints.cs` | Планируется в EP-0051-US-0003-TK-0001-replay-number | Проверять привязку к стартовой засаде, создавать отдельную сессию из рецепта, не переносить потери из действующего боя. |
| `src/DeepSpaceSaga.Engine/SimulationEngine.BattleResults.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.BattleResults.cs:73` | Вызвать штатную фиксацию исхода в кандидате, открыть результаты с этапом Open и ровно одним settlement. |
| `src/DeepSpaceSaga.Engine/SimulationEngine.BattleLoot.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.BattleLoot.cs:74` | Проверить детерминированное происхождение капсулы и единственного кандидата через штатное правило. Не менять выпадение добычи в обычной игре. |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0051Us0004Tk0001Tests.cs` | Новый тест в DeepSpaceSaga.Engine.Tests | Проверить VictoryWithOnePod для AC-01, AC-02. |
| `src/DeepSpaceSaga.Engine/ScenarioPointReplay.cs` | Существующий файл | Подключить типизированное действие victory к общему циклу рецептов |

Расширение до реализации. Подключить типизированное действие victory к общему циклу рецептов.

## Public API after the change

Операция рецепта `victory {battleIdKey, battleSeed, hullLoss, ammoPerDrone, survivingDrones, prisonerSource}`. Для эталона initial, 1, 1, 1, 4, escapePod. Последовательность захвата следует истории EP-0049. Тестовый рецепт берётся из теста до US5. Эталон не зависит от случайного ID сессии. Использовать постоянный идентификатор боя, выведенный из сценария, версии, seed и номера, внутри изолированного мира. Разводить доставку ответов по эпохе, чтобы поздние сообщения не применялись к повторному ID.

## Implementation steps

1. **TacticalBattleSession.cs** — Добавить отдельный способ материализовать заданный итог в чистой стартовой сессии. Применить профиль собственного урона и расхода, штатно завершить бой со всеми вражескими дронами в Destroyed.
2. **SimulationEngine.ScenarioPoints.cs** — Проверять привязку к стартовой засаде, создавать отдельную сессию из рецепта, не переносить потери из действующего боя.
3. **SimulationEngine.BattleResults.cs** — Вызвать штатную фиксацию исхода в кандидате, открыть результаты с этапом Open и ровно одним settlement.
4. **SimulationEngine.BattleLoot.cs** — Проверить детерминированное происхождение капсулы и единственного кандидата через штатное правило. Не менять выпадение добычи в обычной игре.
5. Добавить `Ep0051Us0004Tk0001Tests.VictoryWithOnePod` в `tests/DeepSpaceSaga.Engine.Tests/Ep0051Us0004Tk0001Tests.cs` и проверить границу этого слоя согласно сценарию ниже.

## Out of scope

Без изменения kill all, обычной победы, наград и правил других сражений. Не расширять изменения на другие слои и не менять штатное поведение прежнего Demo.

## Invariants

Запрещено записывать активный тактический бой. Публикуются только стабильные результаты отдельной завершённой сессии. Правила владения и повторов — `DB/Documentation/01-Requirements/EngineRequirements.md:13–19,44–51`. Условия сохранения — `DB/Documentation/01-Requirements/EngineRequirements.md:148–152`.

## Tests

Проект `DeepSpaceSaga.Engine.Tests`. Именованная проверка `Ep0051Us0004Tk0001Tests.VictoryWithOnePod`. Сравнить начало и ход с потерями. Для стартового 400 HP и 12/12/6/6 получить 399 HP и 11/11/5/5, все свои живы, арест доступен только у капсулы. Пройти арест и повторную загрузку. Обычный исход не изменился.

Связанные критерии истории проверяются в части результата этого слоя. Полная проверка выполняется на собранной истории.

- **AC-01** В начале засады и после разных потерь команды next и next 1 дают одинаковый итог. Собственный корпус потерял 1 HP, без отказов. Четыре пилота и дрона сохранены, израсходована одна единица боезапаса каждого дрона. Других своих потерь нет.
- **AC-02** Вражеские дроны уничтожены, доступен один живой андроид в капсуле. Он ещё не пленник, выход закрыт. Арест, закрытие результатов и загрузка сохраняют выбранную личность. Добыча, опыт и потери применяются единожды.

План запуска из корня DSS после реализации истории. Изолировать профиль и данные теста в каталоге запуска. Лимит дерева процесса 300000 мс. Окно игры не запускать.

```powershell
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0051/0004-0001-' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
dotnet build src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj -c Release -m:1 -nr:false
if ($LASTEXITCODE) { throw 'Build failed' }
dotnet format tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj --verify-no-changes --include tests/DeepSpaceSaga.Engine.Tests/Ep0051Us0004Tk0001Tests.cs
if ($LASTEXITCODE) { throw 'Test format failed' }
dotnet format src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj --verify-no-changes --include src/DeepSpaceSaga.Engine/TacticalBattle/TacticalBattleSession.cs src/DeepSpaceSaga.Engine/SimulationEngine.ScenarioPoints.cs src/DeepSpaceSaga.Engine/SimulationEngine.BattleResults.cs src/DeepSpaceSaga.Engine/SimulationEngine.BattleLoot.cs
if ($LASTEXITCODE) { throw 'Format failed' }
foreach ($profile in @('false')) {
    $dir = Join-Path $run $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $test = Start-Process -FilePath dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj','-c','Release','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0051Us0004Tk0001Tests.VictoryWithOnePod','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx')
    if (-not $test.WaitForExit(300000)) { $test.Kill($true); throw 'Timeout' }
    if ($test.ExitCode) { throw 'Tests failed' }
    [xml]$trx = Get-Content -LiteralPath (Join-Path $dir 'focused.trx') -Raw
    if ([int]$trx.TestRun.ResultSummary.Counters.passed -lt 1) { throw 'Missing focused evidence' }
}
git diff --check HEAD -- src/DeepSpaceSaga.Engine/TacticalBattle/TacticalBattleSession.cs src/DeepSpaceSaga.Engine/SimulationEngine.ScenarioPoints.cs src/DeepSpaceSaga.Engine/SimulationEngine.BattleResults.cs src/DeepSpaceSaga.Engine/SimulationEngine.BattleLoot.cs tests/DeepSpaceSaga.Engine.Tests/Ep0051Us0004Tk0001Tests.cs
```

## Definition of Done

- Результат шагов воспроизводим в указанных файлах. Все AC-01, AC-02 имеют именованную проверку в границах этого слоя.
- Проходят профильные тесты, сборка, форматирование и проверка diff. Исходные сбои при наличии зафиксированы отдельно с командами и результатами.
- Соблюдены контракт, зависимости и границы. Нет скрытого объёма или незаписанных допущений. Игровая приёмка владельцем учитывается отдельно.

## Self-containment check

Вход — EP-0051-US-0003-TK-0002-number-command, EP-0049-US-0001-TK-0003-captive-view, EP-0049-US-0005-TK-0004-loss-screen и условия выше. Разрешено 5 файлов, один слой `engine`. Ожидаемое поведение и способ проверки записаны в Tests. Изменения других слоёв распределены в карте истории.

## Реализация

Отдельный исход только для чистой начальной засады. Штатное завершение, результат, капсула и загрузка. Активный исходный бой не сохраняется.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0004 по разделу Tests. [Реестр](../../Execution.md).
