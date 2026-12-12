---
epic: EP-0051-scenario-debug-points
story: EP-0051-US-0002-debug-continuation
ticket: EP-0051-US-0002-TK-0002-advance-world
title: "Следующий рубеж от фактического состояния"
stage: implemented
approval_kind: delegated-planning
current_review: complete
layer: engine
depends_on: [EP-0051-US-0002-TK-0001-transition-protocol]
files_touched: 4
serves: [AC-01, AC-02, AC-03]
created: 2026-12-12T08:43:58Z
revision: 1
---

# Следующий рубеж от фактического состояния

## Why

Перейти к следующему достижимому рубежу и гарантированно продолжить новую ветку после перезапуска. Результат тикета — следующий рубеж от фактического состояния. [История](../EP-0051-US-0002-debug-continuation.md) · [Правила и таблица состояний](../../Documentation.md).

## Decisions

- «бой да диалог нет»
- «первый бой. я не хочу каждый раз его проходить. в сценарии должна быть команда некст для консоли которая доводит сценарий до новой точки. в нашем случае первый некст - все дроны врага уничтожены доступен 1 пленный. Эти точки сценария нужно продумать и хранить в сценарии»
- «При передаче шаттла сохранить отдельную точку «После спасения». По выбору игрока повторить полёт с неё.»

Время записи в Board — 2026-12-12T08:43:58Z, UTC. Исходные решения и контекст ответов сохранены в журнале эпика.

## Assumptions

Успех публикуется только после подготовки экрана и атомарной фиксации новой версии слотов. В этом срезе используется тестовый сценарий без боя. Все имена новых типов и методов ниже предложены для реализации. Предшествующие задачи — EP-0051-US-0002-TK-0001-transition-protocol.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.ScenarioPoints.cs` | Планируется в EP-0051-US-0001-TK-0002-point-progress | Проверить фазу, ревизию, запрет открытых диалогов, активных операций, поражения и конца списка под блокировкой мира. Вычислить строго следующий номер. |
| `src/DeepSpaceSaga.Engine/ScenarioPointReplay.cs` | Новый файл | Построить отдельный мир от стабильного текущего состояния. Пройти только недостающие действия до рубежа. Несовместимый префикс отклонять, не менять действующий мир. |
| `src/DeepSpaceSaga.Engine/SimulationEngine.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.cs:234` | Использовать штатную проверку восстановления для кандидата на паузе. Сохранять campaignRunId при ответвлении, присваивать branchKind=debug. |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0051Us0002Tk0002Tests.cs` | Новый тест в DeepSpaceSaga.Engine.Tests | Проверить AdvanceFromFacts для AC-01, AC-02, AC-03. |

## Public API after the change

`PreparePoint(ScenarioPointRequest) → PointCandidate` внутри Engine. Кандидат включает изолированный мир, целевой рубеж и метку исходной ревизии. До US4 активный бой возвращает Busy. Действия применяются через штатные правила, внутреннее воспроизведение не публикует промежуточные кадры или записи. Остановить исходное продвижение на одной согласованной границе во время подготовки. Проверить исходный узел, идентификатор и ревизию повторно перед публикацией. При отказе восстановить скорость и оставшиеся доли шага без учёта времени подготовки. Не принимать номер до US3.

## Implementation steps

1. **SimulationEngine.ScenarioPoints.cs** — Проверить фазу, ревизию, запрет открытых диалогов, активных операций, поражения и конца списка под блокировкой мира. Вычислить строго следующий номер.
2. **ScenarioPointReplay.cs** — Построить отдельный мир от стабильного текущего состояния. Пройти только недостающие действия до рубежа. Несовместимый префикс отклонять, не менять действующий мир.
3. **SimulationEngine.cs** — Использовать штатную проверку восстановления для кандидата на паузе. Сохранять campaignRunId при ответвлении, присваивать branchKind=debug.
4. Добавить `Ep0051Us0002Tk0002Tests.AdvanceFromFacts` в `tests/DeepSpaceSaga.Engine.Tests/Ep0051Us0002Tk0002Tests.cs` и проверить границу этого слоя согласно сценарию ниже.

## Out of scope

Без синтетического исхода боя, прямого выбора номера и навигации по меню. Не расширять изменения на другие слои и не менять штатное поведение прежнего Demo.

## Invariants

Ни одна неуспешная подготовка не меняет опубликованный мир или сохранения. Обычные и отладочные записи не смешиваются. Правила владения и повторов — `DB/Documentation/01-Requirements/EngineRequirements.md:13–19,44–51`. Условия сохранения — `DB/Documentation/01-Requirements/EngineRequirements.md:148–152`.

## Tests

Проект `DeepSpaceSaga.Engine.Tests`. Именованная проверка `Ep0051Us0002Tk0002Tests.AdvanceFromFacts`. На тестовой цепочке проверить before → 1, достигнутая 1 → 2, между 1 и 2 → 2. При двух разных персонажах сохранить каждого. Ошибки Dialogue, Terminal, End, Stale и несовместимый префикс оставляют мир неизменным.

Связанные критерии истории проверяются в части результата этого слоя. Полная проверка выполняется на собранной истории.

- **AC-01** В контрольном сценарии next до первого рубежа, на нём и между этапами переходит на ближайший строго следующий номер. Учитываются факты исходного мира, без молчаливой подмены несовместимого состояния эталоном.
- **AC-02** Во время любого диалога, включая диверсию, при занятой сессии, после поражения, без точек либо за последней точкой нет перехода и записи. Повтор commandId не продвигает дважды. Загрузка после успеха возвращает точную фазу и ветку.
- **AC-03** При сбое построения, записи, проверки, отмене до фиксации или смене исходной сессии сохраняются старый мир и предыдущие слоты. Первый успех создаёт debug-продолжение. Поздняя автоматическая запись, завершение сцены и перезапуск сохраняют изоляцию.

План запуска из корня DSS после реализации истории. Изолировать профиль и данные теста в каталоге запуска. Лимит дерева процесса 300000 мс. Окно игры не запускать.

```powershell
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0051/0002-0002-' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
dotnet build src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj -c Release -m:1 -nr:false
if ($LASTEXITCODE) { throw 'Build failed' }
dotnet format tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj --verify-no-changes --include tests/DeepSpaceSaga.Engine.Tests/Ep0051Us0002Tk0002Tests.cs
if ($LASTEXITCODE) { throw 'Test format failed' }
dotnet format src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj --verify-no-changes --include src/DeepSpaceSaga.Engine/SimulationEngine.ScenarioPoints.cs src/DeepSpaceSaga.Engine/ScenarioPointReplay.cs src/DeepSpaceSaga.Engine/SimulationEngine.cs
if ($LASTEXITCODE) { throw 'Format failed' }
foreach ($profile in @('false')) {
    $dir = Join-Path $run $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $test = Start-Process -FilePath dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj','-c','Release','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0051Us0002Tk0002Tests.AdvanceFromFacts','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx')
    if (-not $test.WaitForExit(300000)) { $test.Kill($true); throw 'Timeout' }
    if ($test.ExitCode) { throw 'Tests failed' }
    [xml]$trx = Get-Content -LiteralPath (Join-Path $dir 'focused.trx') -Raw
    if ([int]$trx.TestRun.ResultSummary.Counters.passed -lt 1) { throw 'Missing focused evidence' }
}
git diff --check HEAD -- src/DeepSpaceSaga.Engine/SimulationEngine.ScenarioPoints.cs src/DeepSpaceSaga.Engine/ScenarioPointReplay.cs src/DeepSpaceSaga.Engine/SimulationEngine.cs tests/DeepSpaceSaga.Engine.Tests/Ep0051Us0002Tk0002Tests.cs
```

## Definition of Done

- Результат шагов воспроизводим в указанных файлах. Все AC-01, AC-02, AC-03 имеют именованную проверку в границах этого слоя.
- Проходят профильные тесты, сборка, форматирование и проверка diff. Исходные сбои при наличии зафиксированы отдельно с командами и результатами.
- Соблюдены контракт, зависимости и границы. Нет скрытого объёма или незаписанных допущений. Игровая приёмка владельцем учитывается отдельно.

## Self-containment check

Вход — EP-0051-US-0002-TK-0001-transition-protocol и условия выше. Разрешено 4 файлов, один слой `engine`. Ожидаемое поведение и способ проверки записаны в Tests. Изменения других слоёв распределены в карте истории.

## Реализация

Исходные часы не продвигаются во время подготовки. Кандидат загружается из фактического состояния, результат и исходная ревизия перепроверяются до публикации.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0002 по разделу Tests. [Реестр](../../Execution.md).
