---
epic: EP-0051-scenario-debug-points
story: EP-0051-US-0001-point-list
ticket: EP-0051-US-0001-TK-0001-point-query
title: "Неизменяемый запрос списка и текущего положения"
stage: implemented
approval_kind: delegated-planning
current_review: complete
layer: contracts
depends_on: [EP-0051-US-0006-TK-0002-load-points, EP-0030-US-0001-TK-0003-overlay-integration, EP-0030-US-0004-TK-0002-list-units, EP-0050-US-0001-TK-0004-output]
files_touched: 3
serves: [AC-01, AC-02, AC-03]
created: 2026-12-12T08:43:58Z
revision: 1
---

# Неизменяемый запрос списка и текущего положения

## Why

Список, номера и отметка фактического положения нужны автору для переходов через DebugConsole. Результат тикета — неизменяемый запрос списка и текущего положения. [История](../EP-0051-US-0001-point-list.md) · [Правила и таблица состояний](../../Documentation.md).

## Decisions

- «первый бой. я не хочу каждый раз его проходить. в сценарии должна быть команда некст для консоли которая доводит сценарий до новой точки. в нашем случае первый некст - все дроны врага уничтожены доступен 1 пленный. Эти точки сценария нужно продумать и хранить в сценарии»
- «бой да диалог нет»

Время записи в Board — 2026-12-12T08:43:58Z, UTC. Исходные решения и контекст ответов сохранены в журнале эпика.

## Assumptions

Список читает один срез состояния без ускорения часов, описывает прогресс с начала текущего мира и не зависит от истории ввода консоли. Все имена новых типов и методов ниже предложены для реализации. Предшествующие задачи — EP-0051-US-0006-TK-0002-load-points, EP-0030-US-0001-TK-0003-overlay-integration, EP-0030-US-0004-TK-0002-list-units, EP-0050-US-0001-TK-0004-output.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Contracts/ScenarioPointContracts.cs` | Новый файл | Добавить неизменяемые записи каталога, отметки прогресса, причин недоступности и контекста запроса. |
| `src/DeepSpaceSaga.Contracts/IGameSessionConnection.cs` | `src/DeepSpaceSaga.Contracts/IGameSessionConnection.cs:11` | Дать асинхронный метод чтения с безопасным ответом Unsupported у старых транспортов. |
| `tests/DeepSpaceSaga.Contracts.Tests/Ep0051Us0001Tk0001Tests.cs` | Новый тест в DeepSpaceSaga.Contracts.Tests | Проверить ImmutableListContract для AC-01, AC-02, AC-03. |

## Public API after the change

`ValueTask<ScenarioPointList> ListScenarioPointsAsync(CancellationToken token = default)`. Ответ `(ScenarioId, StoryVersion, SessionEpoch, Revision, Position, LastReached?, Next?, Entries, Error?)`, запись `(Number, TitleKey, DescriptionKey)`. Position ∈ Before, At, Between, After, Unavailable. Не передавать рецепты или скрытое состояние NPC.

## Implementation steps

1. **ScenarioPointContracts.cs** — Добавить неизменяемые записи каталога, отметки прогресса, причин недоступности и контекста запроса.
2. **IGameSessionConnection.cs** — Дать асинхронный метод чтения с безопасным ответом Unsupported у старых транспортов.
3. Добавить `Ep0051Us0001Tk0001Tests.ImmutableListContract` в `tests/DeepSpaceSaga.Contracts.Tests/Ep0051Us0001Tk0001Tests.cs` и проверить границу этого слоя согласно сценарию ниже.

## Out of scope

Без выполнения переходов, создания слотов и игровых кнопок. Не расширять изменения на другие слои и не менять штатное поведение прежнего Demo.

## Invariants

Чтение не двигает мир и не открывает пользовательские данные другого сценария. Повтор команды безопасен. Правила владения и повторов — `DB/Documentation/01-Requirements/EngineRequirements.md:13–19,44–51`. Условия сохранения — `DB/Documentation/01-Requirements/EngineRequirements.md:148–152`.

## Tests

Проект `DeepSpaceSaga.Contracts.Tests`. Именованная проверка `Ep0051Us0001Tk0001Tests.ImmutableListContract`. Проверить пустую ветку, обязательные поля, неизменяемость коллекции, отмену запроса и неподдерживаемый транспорт.

Связанные критерии истории проверяются в части результата этого слоя. Полная проверка выполняется на собранной истории.

- **AC-01** До старта, точно на рубеже, между двумя рубежами, в открытом диалоге и после финала положение совпадает с подтверждённой фазой Engine. До первой точки указан номер 1 как следующий, после последней следующего номера нет.
- **AC-02** В рабочей сборке help и поиск находят next. Команда next list выдаёт номера, названия и описания на выбранном языке, положение и ближайший следующий номер либо причину отсутствия списка.
- **AC-03** Повторный запрос в диалоге или при смене мира не меняет время, RNG и сохранения. Запоздалый ответ другой сессии не показывает чужой список. В публичной сборке нет регистрации или выполнения команды.

План запуска из корня DSS после реализации истории. Изолировать профиль и данные теста в каталоге запуска. Лимит дерева процесса 300000 мс. Окно игры не запускать.

```powershell
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0051/0001-0001-' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
dotnet build src/DeepSpaceSaga.Contracts/DeepSpaceSaga.Contracts.csproj -c Release -m:1 -nr:false
if ($LASTEXITCODE) { throw 'Build failed' }
dotnet format tests/DeepSpaceSaga.Contracts.Tests/DeepSpaceSaga.Contracts.Tests.csproj --verify-no-changes --include tests/DeepSpaceSaga.Contracts.Tests/Ep0051Us0001Tk0001Tests.cs
if ($LASTEXITCODE) { throw 'Test format failed' }
dotnet format src/DeepSpaceSaga.Contracts/DeepSpaceSaga.Contracts.csproj --verify-no-changes --include src/DeepSpaceSaga.Contracts/ScenarioPointContracts.cs src/DeepSpaceSaga.Contracts/IGameSessionConnection.cs
if ($LASTEXITCODE) { throw 'Format failed' }
foreach ($profile in @('false')) {
    $dir = Join-Path $run $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $test = Start-Process -FilePath dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Contracts.Tests/DeepSpaceSaga.Contracts.Tests.csproj','-c','Release','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0051Us0001Tk0001Tests.ImmutableListContract','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx')
    if (-not $test.WaitForExit(300000)) { $test.Kill($true); throw 'Timeout' }
    if ($test.ExitCode) { throw 'Tests failed' }
    [xml]$trx = Get-Content -LiteralPath (Join-Path $dir 'focused.trx') -Raw
    if ([int]$trx.TestRun.ResultSummary.Counters.passed -lt 1) { throw 'Missing focused evidence' }
}
git diff --check HEAD -- src/DeepSpaceSaga.Contracts/ScenarioPointContracts.cs src/DeepSpaceSaga.Contracts/IGameSessionConnection.cs tests/DeepSpaceSaga.Contracts.Tests/Ep0051Us0001Tk0001Tests.cs
```

## Definition of Done

- Результат шагов воспроизводим в указанных файлах. Все AC-01, AC-02, AC-03 имеют именованную проверку в границах этого слоя.
- Проходят профильные тесты, сборка, форматирование и проверка diff. Исходные сбои при наличии зафиксированы отдельно с командами и результатами.
- Соблюдены контракт, зависимости и границы. Нет скрытого объёма или незаписанных допущений. Игровая приёмка владельцем учитывается отдельно.

## Self-containment check

Вход — EP-0051-US-0006-TK-0002-load-points, EP-0030-US-0001-TK-0003-overlay-integration, EP-0030-US-0004-TK-0002-list-units, EP-0050-US-0001-TK-0004-output и условия выше. Разрешено 3 файлов, один слой `contracts`. Ожидаемое поведение и способ проверки записаны в Tests. Изменения других слоёв распределены в карте истории.

## Реализация

Выдача содержит только ключи локализации и позицию, идентификатор сессии и ревизию. Неизменяемая коллекция не передаёт рецепты.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0001 по разделу Tests. [Реестр](../../Execution.md).
