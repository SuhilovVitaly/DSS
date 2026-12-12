---
epic: EP-0051-scenario-debug-points
story: EP-0051-US-0003-numbered-restore
ticket: EP-0051-US-0003-TK-0001-replay-number
title: "Воспроизводимый исходный мир по номеру"
stage: implemented
approval_kind: delegated-planning
current_review: complete
layer: engine
depends_on: [EP-0051-US-0002-TK-0004-next-console]
files_touched: 5
serves: [AC-01, AC-02, AC-03]
created: 2026-12-12T08:43:58Z
revision: 1
---

# Воспроизводимый исходный мир по номеру

## Why

Дать автору воспроизводимое начальное состояние любой заданной точки даже после последующих событий. Результат тикета — воспроизводимый исходный мир по номеру. [История](../EP-0051-US-0003-numbered-restore.md) · [Правила и таблица состояний](../../Documentation.md).

## Decisions

- «бой да диалог нет»
- «ты прав вопрос 2 ответ не 2 а 3 повреждения минимальные. Вопрос 3 - реализуй все варианты мне нравится»

Время записи в Board — 2026-12-12T08:43:58Z, UTC. Исходные решения и контекст ответов сохранены в журнале эпика.

## Assumptions

Эталон строится в изолированном мире из заданного зерна и последовательности разрешённых операций сценария. Первая реплика целевого этапа может оставаться открытой. Все имена новых типов и методов ниже предложены для реализации. Предшествующие задачи — EP-0051-US-0002-TK-0004-next-console.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/ScenarioPointReplay.cs` | Планируется в EP-0051-US-0002-TK-0002-advance-world | При Number собирать изолированный сценарий от каталога, seed и версии, применить разрешённый префикс до заданного узла включительно. Не переносить пользовательские отклонения и поздние последствия. |
| `src/DeepSpaceSaga.Engine/SimulationEngine.ScenarioPoints.cs` | Планируется в EP-0051-US-0002-TK-0002-advance-world | Проверять доступность входа до расчёта. Разрешить возврат и повтор номера новой командой. Восстановить фазу, RNG, часы, остатки таймера, историю, инвентарь и очередь событий. |
| `src/DeepSpaceSaga.Engine/Content/ScenarioPointCatalog.cs` | Планируется в EP-0051-US-0001-TK-0002-point-progress | Индексировать рецепты по проверенному номеру, применять стабильный порядок и ограничение числом шагов рецепта. Неизвестный номер или событие отклонить. |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0051Us0003Tk0001Tests.cs` | Новый тест в DeepSpaceSaga.Engine.Tests | Проверить ReplayCanonicalPoint для AC-01, AC-02, AC-03. |
| `src/DeepSpaceSaga.Engine/Content/EngineContentLoader.cs` | Существующий файл | Применить seed до начальной генерации объектов и RNG |

Расширение до реализации. Применить seed до начальной генерации объектов и RNG.

## Public API after the change

При `Number=N` операция `PreparePoint` возвращает состояние ровно на входе в N на паузе. Команда перехода из открытого диалога запрещена, но финальное состояние может открывать первый кадр. Эталонные игровые ID воспроизводимы. Для кандидата 6 и 7 сохранять исходный campaignRunId текущего запуска. Транспортные эпохи и commandId обновляются.

## Implementation steps

1. **ScenarioPointReplay.cs** — При Number собирать изолированный сценарий от каталога, seed и версии, применить разрешённый префикс до заданного узла включительно. Не переносить пользовательские отклонения и поздние последствия.
2. **SimulationEngine.ScenarioPoints.cs** — Проверять доступность входа до расчёта. Разрешить возврат и повтор номера новой командой. Восстановить фазу, RNG, часы, остатки таймера, историю, инвентарь и очередь событий.
3. **ScenarioPointCatalog.cs** — Индексировать рецепты по проверенному номеру, применять стабильный порядок и ограничение числом шагов рецепта. Неизвестный номер или событие отклонить.
4. Добавить `Ep0051Us0003Tk0001Tests.ReplayCanonicalPoint` в `tests/DeepSpaceSaga.Engine.Tests/Ep0051Us0003Tk0001Tests.cs` и проверить границу этого слоя согласно сценарию ниже.

## Out of scope

Без перемотки произвольных сохранений и редактирования исходной кампании. Не расширять изменения на другие слои и не менять штатное поведение прежнего Demo.

## Invariants

Повторная доставка commandId не создаёт новое поколение. Явный повтор номера новой командой восстанавливает эталон. Правила владения и повторов — `DB/Documentation/01-Requirements/EngineRequirements.md:13–19,44–51`. Условия сохранения — `DB/Documentation/01-Requirements/EngineRequirements.md:148–152`.

## Tests

Проект `DeepSpaceSaga.Engine.Tests`. Именованная проверка `Ep0051Us0003Tk0001Tests.ReplayCanonicalPoint`. Из двух миров с разными расходами выполнить 1 → 3 → 1 → 1 на контрольной цепочке. Сравнить все игровые поля и следующий RNG, затем повторить с неизвестным номером и открытой репликой.

Связанные критерии истории проверяются в части результата этого слоя. Полная проверка выполняется на собранной истории.

- **AC-01** Из разрешённого состояния переходы вперёд, назад и в тот же номер дают один эталон мира для номера. Совпадают персонажи, журнал, груз, часы, таймеры, результаты, RNG и доступные команды. Отсутствуют последствия более поздних этапов.
- **AC-02** В новой сессии не действуют старые команды и ответы. Сравнение эталона исключает только техническую идентичность запуска, запроса и публикации. Повтор того же запроса безопасен, новый запрос на текущий номер восстанавливает исходное состояние.
- **AC-03** Ноль, знак, дробь, переполнение, лишний аргумент, неизвестный номер и попытка смены этапа внутри диалога дают объяснение без изменений. Ошибка восстановления сохраняет предыдущий этап.

План запуска из корня DSS после реализации истории. Изолировать профиль и данные теста в каталоге запуска. Лимит дерева процесса 300000 мс. Окно игры не запускать.

```powershell
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0051/0003-0001-' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
dotnet build src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj -c Release -m:1 -nr:false
if ($LASTEXITCODE) { throw 'Build failed' }
dotnet format tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj --verify-no-changes --include tests/DeepSpaceSaga.Engine.Tests/Ep0051Us0003Tk0001Tests.cs
if ($LASTEXITCODE) { throw 'Test format failed' }
dotnet format src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj --verify-no-changes --include src/DeepSpaceSaga.Engine/ScenarioPointReplay.cs src/DeepSpaceSaga.Engine/SimulationEngine.ScenarioPoints.cs src/DeepSpaceSaga.Engine/Content/ScenarioPointCatalog.cs
if ($LASTEXITCODE) { throw 'Format failed' }
foreach ($profile in @('false')) {
    $dir = Join-Path $run $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $test = Start-Process -FilePath dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj','-c','Release','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0051Us0003Tk0001Tests.ReplayCanonicalPoint','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx')
    if (-not $test.WaitForExit(300000)) { $test.Kill($true); throw 'Timeout' }
    if ($test.ExitCode) { throw 'Tests failed' }
    [xml]$trx = Get-Content -LiteralPath (Join-Path $dir 'focused.trx') -Raw
    if ([int]$trx.TestRun.ResultSummary.Counters.passed -lt 1) { throw 'Missing focused evidence' }
}
git diff --check HEAD -- src/DeepSpaceSaga.Engine/ScenarioPointReplay.cs src/DeepSpaceSaga.Engine/SimulationEngine.ScenarioPoints.cs src/DeepSpaceSaga.Engine/Content/ScenarioPointCatalog.cs tests/DeepSpaceSaga.Engine.Tests/Ep0051Us0003Tk0001Tests.cs
```

## Definition of Done

- Результат шагов воспроизводим в указанных файлах. Все AC-01, AC-02, AC-03 имеют именованную проверку в границах этого слоя.
- Проходят профильные тесты, сборка, форматирование и проверка diff. Исходные сбои при наличии зафиксированы отдельно с командами и результатами.
- Соблюдены контракт, зависимости и границы. Нет скрытого объёма или незаписанных допущений. Игровая приёмка владельцем учитывается отдельно.

## Self-containment check

Вход — EP-0051-US-0002-TK-0004-next-console и условия выше. Разрешено 4 файлов, один слой `engine`. Ожидаемое поведение и способ проверки записаны в Tests. Изменения других слоёв распределены в карте истории.

## Реализация

Номер строится с начала и фиксированного seed. Повтор той же точки проверен сравнением полного сериализованного состояния при сохранении идентичности запуска.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0003 по разделу Tests. [Реестр](../../Execution.md).
