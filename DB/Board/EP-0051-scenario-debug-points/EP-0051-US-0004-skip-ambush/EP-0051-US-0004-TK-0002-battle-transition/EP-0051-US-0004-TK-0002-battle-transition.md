---
epic: EP-0051-scenario-debug-points
story: EP-0051-US-0004-skip-ambush
ticket: EP-0051-US-0004-TK-0002-battle-transition
title: "Переход из боя без сохранения временной сессии"
stage: implemented
approval_kind: delegated-planning
current_review: complete
layer: local-client
depends_on: [EP-0051-US-0004-TK-0001-fixed-victory]
files_touched: 3
serves: [AC-01, AC-02, AC-03]
created: 2026-12-12T08:43:58Z
revision: 1
---

# Переход из боя без сохранения временной сессии

## Why

Из любого стабильного хода первой засады попасть в одинаковые результаты и продолжить без повторного боя. Результат тикета — переход из боя без сохранения временной сессии. [История](../EP-0051-US-0004-skip-ambush.md) · [Правила и таблица состояний](../../Documentation.md).

## Decisions

- «первый бой. я не хочу каждый раз его проходить. в сценарии должна быть команда некст для консоли которая доводит сценарий до новой точки. в нашем случае первый некст - все дроны врага уничтожены доступен 1 пленный. Эти точки сценария нужно продумать и хранить в сценарии»
- «ты прав вопрос 2 ответ не 2 а 3 повреждения минимальные. Вопрос 3 - реализуй все варианты мне нравится»
- «Любого одного из выживших. Все пилоты в этой засаде — андроиды, сцена учитывает выбор.»
- «Закончить прохождение с возможностью загрузки или новой игры.»

Время записи в Board — 2026-12-12T08:43:58Z, UTC. Исходные решения и контекст ответов сохранены в журнале эпика.

## Assumptions

Сценарий задаёт урон и расход относительно стартового состава. При изменении состава валидация рецепта требует обновления эталона. Все имена новых типов и методов ниже предложены для реализации. Предшествующие задачи — EP-0051-US-0004-TK-0001-fixed-victory.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.ScenarioPoints.cs` | Планируется в EP-0051-US-0002-TK-0003-commit-branch | При активной засаде проверять привязку к текущей ревизии боя. Принимать только стабильный переход, отклонять одновременно исполняемый ход и операции с добычей. |
| `src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.cs` | `src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.cs:21` | Согласовать переход с барьером checkpoint и поздними ответами боя. Не вызывать обычный Exit или CaptureSaveState активного боя, записывать только проверенного кандидата. |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0051Us0004Tk0002Tests.cs` | Новый тест в DeepSpaceSaga.Engine.Tests | Проверить JumpFromActiveEncounter для AC-01, AC-02, AC-03. |

## Public API after the change

Тот же `PrepareScenarioPointAsync`, при активном бое источник — его идентичность и ревизия в составе токена запроса. Итог фиксируется только в новом поколении debug. Повторная доставка старой победы игнорируется. До наполнения Aurora проверить номер 1 и переход в более поздний контрольный узел на тестовом варианте с добавленной сценой через штатные операции US2 и US3.

## Implementation steps

1. **LocalGameSessionConnection.ScenarioPoints.cs** — При активной засаде проверять привязку к текущей ревизии боя. Принимать только стабильный переход, отклонять одновременно исполняемый ход и операции с добычей.
2. **LocalGameSessionConnection.cs** — Согласовать переход с барьером checkpoint и поздними ответами боя. Не вызывать обычный Exit или CaptureSaveState активного боя, записывать только проверенного кандидата.
3. Добавить `Ep0051Us0004Tk0002Tests.JumpFromActiveEncounter` в `tests/DeepSpaceSaga.Engine.Tests/Ep0051Us0004Tk0002Tests.cs` и проверить границу этого слоя согласно сценарию ниже.

## Out of scope

Без изменения kill all, обычной победы, наград и правил других сражений. Не расширять изменения на другие слои и не менять штатное поведение прежнего Demo.

## Invariants

Запрещено записывать активный тактический бой. Публикуются только стабильные результаты отдельной завершённой сессии. Правила владения и повторов — `DB/Documentation/01-Requirements/EngineRequirements.md:13–19,44–51`. Условия сохранения — `DB/Documentation/01-Requirements/EngineRequirements.md:148–152`.

## Tests

Проект `DeepSpaceSaga.Engine.Tests`. Именованная проверка `Ep0051Us0004Tk0002Tests.JumpFromActiveEncounter`. В реальном локальном соединении из двух состояний активного боя открыть 1 и поздний этап. Смоделировать позднее завершение хода, повтор результата и отказ записи. Сверить старый ход при ошибке, один settlement и отсутствие записи в обычный слот.

Связанные критерии истории проверяются в части результата этого слоя. Полная проверка выполняется на собранной истории.

- **AC-01** В начале засады и после разных потерь команды next и next 1 дают одинаковый итог. Собственный корпус потерял 1 HP, без отказов. Четыре пилота и дрона сохранены, израсходована одна единица боезапаса каждого дрона. Других своих потерь нет.
- **AC-02** Вражеские дроны уничтожены, доступен один живой андроид в капсуле. Он ещё не пленник, выход закрыт. Арест, закрытие результатов и загрузка сохраняют выбранную личность. Добыча, опыт и потери применяются единожды.
- **AC-03** Переход из активного боя в точку 1 или прямо в разрешённую более позднюю точку не сериализует бой. Ошибка сохраняет активный ход, запоздалый старый исход ничего не меняет. Завершённое поражение и посторонний бой не превращаются в победу.

План запуска из корня DSS после реализации истории. Изолировать профиль и данные теста в каталоге запуска. Лимит дерева процесса 300000 мс. Окно игры не запускать.

```powershell
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0051/0004-0002-' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
dotnet build src/DeepSpaceSaga.Engine.LocalClient/DeepSpaceSaga.Engine.LocalClient.csproj -c Release -m:1 -nr:false
if ($LASTEXITCODE) { throw 'Build failed' }
dotnet format tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj --verify-no-changes --include tests/DeepSpaceSaga.Engine.Tests/Ep0051Us0004Tk0002Tests.cs
if ($LASTEXITCODE) { throw 'Test format failed' }
dotnet format src/DeepSpaceSaga.Engine.LocalClient/DeepSpaceSaga.Engine.LocalClient.csproj --verify-no-changes --include src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.ScenarioPoints.cs src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.cs
if ($LASTEXITCODE) { throw 'Format failed' }
foreach ($profile in @('false')) {
    $dir = Join-Path $run $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $test = Start-Process -FilePath dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj','-c','Release','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0051Us0004Tk0002Tests.JumpFromActiveEncounter','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx')
    if (-not $test.WaitForExit(300000)) { $test.Kill($true); throw 'Timeout' }
    if ($test.ExitCode) { throw 'Tests failed' }
    [xml]$trx = Get-Content -LiteralPath (Join-Path $dir 'focused.trx') -Raw
    if ([int]$trx.TestRun.ResultSummary.Counters.passed -lt 1) { throw 'Missing focused evidence' }
}
git diff --check HEAD -- src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.ScenarioPoints.cs src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.cs tests/DeepSpaceSaga.Engine.Tests/Ep0051Us0004Tk0002Tests.cs
```

## Definition of Done

- Результат шагов воспроизводим в указанных файлах. Все AC-01, AC-02, AC-03 имеют именованную проверку в границах этого слоя.
- Проходят профильные тесты, сборка, форматирование и проверка diff. Исходные сбои при наличии зафиксированы отдельно с командами и результатами.
- Соблюдены контракт, зависимости и границы. Нет скрытого объёма или незаписанных допущений. Игровая приёмка владельцем учитывается отдельно.

## Self-containment check

Вход — EP-0051-US-0004-TK-0001-fixed-victory и условия выше. Разрешено 3 файлов, один слой `local-client`. Ожидаемое поведение и способ проверки записаны в Tests. Изменения других слоёв распределены в карте истории.

## Реализация

Ревизия активной засады сверяется под барьером до подготовки. Завершённое соединение блокирует поздние действия. Исходный бой не сохраняется.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0004 по разделу Tests. [Реестр](../../Execution.md).
