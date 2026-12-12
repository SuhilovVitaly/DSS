---
epic: EP-0051-scenario-debug-points
story: EP-0051-US-0001-point-list
ticket: EP-0051-US-0001-TK-0003-list-transport
title: "Доставка списка в локальной сессии"
stage: implemented
approval_kind: delegated-planning
current_review: complete
layer: local-client
depends_on: [EP-0051-US-0001-TK-0002-point-progress]
files_touched: 3
serves: [AC-01, AC-02, AC-03]
created: 2026-12-12T08:43:58Z
revision: 1
---

# Доставка списка в локальной сессии

## Why

Список, номера и отметка фактического положения нужны автору для переходов через DebugConsole. Результат тикета — доставка списка в локальной сессии. [История](../EP-0051-US-0001-point-list.md) · [Правила и таблица состояний](../../Documentation.md).

## Decisions

- «первый бой. я не хочу каждый раз его проходить. в сценарии должна быть команда некст для консоли которая доводит сценарий до новой точки. в нашем случае первый некст - все дроны врага уничтожены доступен 1 пленный. Эти точки сценария нужно продумать и хранить в сценарии»
- «бой да диалог нет»

Время записи в Board — 2026-12-12T08:43:58Z, UTC. Исходные решения и контекст ответов сохранены в журнале эпика.

## Assumptions

Список читает один срез состояния без ускорения часов, описывает прогресс с начала текущего мира и не зависит от истории ввода консоли. Все имена новых типов и методов ниже предложены для реализации. Предшествующие задачи — EP-0051-US-0001-TK-0002-point-progress.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.ScenarioPoints.cs` | Новый файл | Передавать запрос в Engine без открытия файлов сохранения, проверять lifetime и доступность отладки. |
| `src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.cs` | `src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.cs:41` | При построении сессии установить неизменяемые разрешение отладки и уникальную эпоху соединения. По умолчанию доступ закрыт. |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0051Us0001Tk0003Tests.cs` | Новый тест в DeepSpaceSaga.Engine.Tests | Проверить ListOnlySession для AC-01, AC-02, AC-03. |

## Public API after the change

Реализовать `ListScenarioPointsAsync` и добавить необязательный `bool enableScenarioDebug = false` в фабрики создания и загрузки. Подмена режима командой из консоли запрещена.

## Implementation steps

1. **LocalGameSessionConnection.ScenarioPoints.cs** — Передавать запрос в Engine без открытия файлов сохранения, проверять lifetime и доступность отладки.
2. **LocalGameSessionConnection.cs** — При построении сессии установить неизменяемые разрешение отладки и уникальную эпоху соединения. По умолчанию доступ закрыт.
3. Добавить `Ep0051Us0001Tk0003Tests.ListOnlySession` в `tests/DeepSpaceSaga.Engine.Tests/Ep0051Us0001Tk0003Tests.cs` и проверить границу этого слоя согласно сценарию ниже.

## Out of scope

Без выполнения переходов, создания слотов и игровых кнопок. Не расширять изменения на другие слои и не менять штатное поведение прежнего Demo.

## Invariants

Чтение не двигает мир и не открывает пользовательские данные другого сценария. Повтор команды безопасен. Правила владения и повторов — `DB/Documentation/01-Requirements/EngineRequirements.md:13–19,44–51`. Условия сохранения — `DB/Documentation/01-Requirements/EngineRequirements.md:148–152`.

## Tests

Проект `DeepSpaceSaga.Engine.Tests`. Именованная проверка `Ep0051Us0001Tk0003Tests.ListOnlySession`. Сравнить две сессии с разными эпохами, отмену и закрытое соединение. Без разрешения ожидать отказ. Временный профиль без Saves остаётся без записей.

Связанные критерии истории проверяются в части результата этого слоя. Полная проверка выполняется на собранной истории.

- **AC-01** До старта, точно на рубеже, между двумя рубежами, в открытом диалоге и после финала положение совпадает с подтверждённой фазой Engine. До первой точки указан номер 1 как следующий, после последней следующего номера нет.
- **AC-02** В рабочей сборке help и поиск находят next. Команда next list выдаёт номера, названия и описания на выбранном языке, положение и ближайший следующий номер либо причину отсутствия списка.
- **AC-03** Повторный запрос в диалоге или при смене мира не меняет время, RNG и сохранения. Запоздалый ответ другой сессии не показывает чужой список. В публичной сборке нет регистрации или выполнения команды.

План запуска из корня DSS после реализации истории. Изолировать профиль и данные теста в каталоге запуска. Лимит дерева процесса 300000 мс. Окно игры не запускать.

```powershell
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0051/0001-0003-' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
dotnet build src/DeepSpaceSaga.Engine.LocalClient/DeepSpaceSaga.Engine.LocalClient.csproj -c Release -m:1 -nr:false
if ($LASTEXITCODE) { throw 'Build failed' }
dotnet format tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj --verify-no-changes --include tests/DeepSpaceSaga.Engine.Tests/Ep0051Us0001Tk0003Tests.cs
if ($LASTEXITCODE) { throw 'Test format failed' }
dotnet format src/DeepSpaceSaga.Engine.LocalClient/DeepSpaceSaga.Engine.LocalClient.csproj --verify-no-changes --include src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.ScenarioPoints.cs src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.cs
if ($LASTEXITCODE) { throw 'Format failed' }
foreach ($profile in @('false')) {
    $dir = Join-Path $run $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $test = Start-Process -FilePath dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj','-c','Release','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0051Us0001Tk0003Tests.ListOnlySession','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx')
    if (-not $test.WaitForExit(300000)) { $test.Kill($true); throw 'Timeout' }
    if ($test.ExitCode) { throw 'Tests failed' }
    [xml]$trx = Get-Content -LiteralPath (Join-Path $dir 'focused.trx') -Raw
    if ([int]$trx.TestRun.ResultSummary.Counters.passed -lt 1) { throw 'Missing focused evidence' }
}
git diff --check HEAD -- src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.ScenarioPoints.cs src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.cs tests/DeepSpaceSaga.Engine.Tests/Ep0051Us0001Tk0003Tests.cs
```

## Definition of Done

- Результат шагов воспроизводим в указанных файлах. Все AC-01, AC-02, AC-03 имеют именованную проверку в границах этого слоя.
- Проходят профильные тесты, сборка, форматирование и проверка diff. Исходные сбои при наличии зафиксированы отдельно с командами и результатами.
- Соблюдены контракт, зависимости и границы. Нет скрытого объёма или незаписанных допущений. Игровая приёмка владельцем учитывается отдельно.

## Self-containment check

Вход — EP-0051-US-0001-TK-0002-point-progress и условия выше. Разрешено 3 файлов, один слой `local-client`. Ожидаемое поведение и способ проверки записаны в Tests. Изменения других слоёв распределены в карте истории.

## Реализация

Разрешение устанавливается на создании адаптера, по умолчанию закрыто. Отмена и чтение не создают файлы.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0001 по разделу Tests. [Реестр](../../Execution.md).
