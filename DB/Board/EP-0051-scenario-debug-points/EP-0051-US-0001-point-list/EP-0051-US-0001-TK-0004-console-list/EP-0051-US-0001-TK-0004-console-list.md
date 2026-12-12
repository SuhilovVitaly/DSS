---
epic: EP-0051-scenario-debug-points
story: EP-0051-US-0001-point-list
ticket: EP-0051-US-0001-TK-0004-console-list
title: "Обнаружение next и вывод списка"
stage: implemented
approval_kind: delegated-planning
current_review: complete
layer: client
depends_on: [EP-0051-US-0001-TK-0003-list-transport]
files_touched: 5
serves: [AC-02, AC-03]
created: 2026-12-12T08:43:58Z
revision: 1
---

# Обнаружение next и вывод списка

## Why

Список, номера и отметка фактического положения нужны автору для переходов через DebugConsole. Результат тикета — обнаружение next и вывод списка. [История](../EP-0051-US-0001-point-list.md) · [Правила и таблица состояний](../../Documentation.md).

## Decisions

- «первый бой. я не хочу каждый раз его проходить. в сценарии должна быть команда некст для консоли которая доводит сценарий до новой точки. в нашем случае первый некст - все дроны врага уничтожены доступен 1 пленный. Эти точки сценария нужно продумать и хранить в сценарии»
- «бой да диалог нет»

Время записи в Board — 2026-12-12T08:43:58Z, UTC. Исходные решения и контекст ответов сохранены в журнале эпика.

## Assumptions

Список читает один срез состояния без ускорения часов, описывает прогресс с начала текущего мира и не зависит от истории ввода консоли. Все имена новых типов и методов ниже предложены для реализации. Предшествующие задачи — EP-0051-US-0001-TK-0003-list-transport.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/DebugConsole/DebugCommandCatalog.cs` | `src/DeepSpaceSaga.Client/UI/DebugConsole/DebugCommandCatalog.cs:6` | Зарегистрировать next только при отключённом PublicDemoProfile. Включить синтаксис и область применения в help. |
| `src/DeepSpaceSaga.Client/UI/DebugConsole/NextDebugCommand.cs` | Новый файл | Разобрать list и локализовать описание через активную область EP-0050. Отклонить ответ при смене сеанса, не показывать ключи или устаревшие данные. |
| `src/DeepSpaceSaga.Client/GameSessionHandle.cs` | `src/DeepSpaceSaga.Client/GameSessionHandle.cs:14` | Открыть асинхронную обёртку чтения с передачей отмены. |
| `src/DeepSpaceSaga.Client/Program.cs` | `src/DeepSpaceSaga.Client/Program.cs:66` | В рабочей сборке разрешить отладку при создании, выборе и восстановлении. В публичной жёстко запретить во всех входах. |
| `tests/DeepSpaceSaga.Client.Tests/Ep0051Us0001Tk0004Tests.cs` | Новый тест в DeepSpaceSaga.Client.Tests | Проверить ListInConsole для AC-02, AC-03. |

## Public API after the change

`next list` через `IDebugCommand.ExecuteAsync`. При отсутствии сессии «Сначала откройте сценарий», без точек «У сценария нет контрольных точек». До подключения переходов другие формы возвращают подсказку синтаксиса.

## Implementation steps

1. **DebugCommandCatalog.cs** — Зарегистрировать next только при отключённом PublicDemoProfile. Включить синтаксис и область применения в help.
2. **NextDebugCommand.cs** — Разобрать list и локализовать описание через активную область EP-0050. Отклонить ответ при смене сеанса, не показывать ключи или устаревшие данные.
3. **GameSessionHandle.cs** — Открыть асинхронную обёртку чтения с передачей отмены.
4. **Program.cs** — В рабочей сборке разрешить отладку при создании, выборе и восстановлении. В публичной жёстко запретить во всех входах.
5. Добавить `Ep0051Us0001Tk0004Tests.ListInConsole` в `tests/DeepSpaceSaga.Client.Tests/Ep0051Us0001Tk0004Tests.cs` и проверить границу этого слоя согласно сценарию ниже.

## Out of scope

Без выполнения переходов, создания слотов и игровых кнопок. Не расширять изменения на другие слои и не менять штатное поведение прежнего Demo.

## Invariants

Чтение не двигает мир и не открывает пользовательские данные другого сценария. Повтор команды безопасен. Правила владения и повторов — `DB/Documentation/01-Requirements/EngineRequirements.md:13–19,44–51`. Условия сохранения — `DB/Documentation/01-Requirements/EngineRequirements.md:148–152`.

## Tests

Проект `DeepSpaceSaga.Client.Tests`. Именованная проверка `Ep0051Us0001Tk0004Tests.ListInConsole`. Проверить help, RU/EN, смену мира при ожидании, отсутствие текущего мира и пустой каталог. В варианте DssPublicDemo=true команда и её подсказка отсутствуют.

Связанные критерии истории проверяются в части результата этого слоя. Полная проверка выполняется на собранной истории.

- **AC-02** В рабочей сборке help и поиск находят next. Команда next list выдаёт номера, названия и описания на выбранном языке, положение и ближайший следующий номер либо причину отсутствия списка.
- **AC-03** Повторный запрос в диалоге или при смене мира не меняет время, RNG и сохранения. Запоздалый ответ другой сессии не показывает чужой список. В публичной сборке нет регистрации или выполнения команды.

План запуска из корня DSS после реализации истории. Изолировать профиль и данные теста в каталоге запуска. Лимит дерева процесса 300000 мс. Окно игры не запускать.

```powershell
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0051/0001-0004-' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
dotnet build src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj -c Release -m:1 -nr:false
if ($LASTEXITCODE) { throw 'Build failed' }
dotnet format tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --verify-no-changes --include tests/DeepSpaceSaga.Client.Tests/Ep0051Us0001Tk0004Tests.cs
if ($LASTEXITCODE) { throw 'Test format failed' }
dotnet format src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj --verify-no-changes --include src/DeepSpaceSaga.Client/UI/DebugConsole/DebugCommandCatalog.cs src/DeepSpaceSaga.Client/UI/DebugConsole/NextDebugCommand.cs src/DeepSpaceSaga.Client/GameSessionHandle.cs src/DeepSpaceSaga.Client/Program.cs
if ($LASTEXITCODE) { throw 'Format failed' }
foreach ($profile in @('false','true')) {
    $dir = Join-Path $run $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $test = Start-Process -FilePath dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj','-c','Release','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0051Us0001Tk0004Tests.ListInConsole','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx')
    if (-not $test.WaitForExit(300000)) { $test.Kill($true); throw 'Timeout' }
    if ($test.ExitCode) { throw 'Tests failed' }
    [xml]$trx = Get-Content -LiteralPath (Join-Path $dir 'focused.trx') -Raw
    if ([int]$trx.TestRun.ResultSummary.Counters.passed -lt 1) { throw 'Missing focused evidence' }
}
git diff --check HEAD -- src/DeepSpaceSaga.Client/UI/DebugConsole/DebugCommandCatalog.cs src/DeepSpaceSaga.Client/UI/DebugConsole/NextDebugCommand.cs src/DeepSpaceSaga.Client/GameSessionHandle.cs src/DeepSpaceSaga.Client/Program.cs tests/DeepSpaceSaga.Client.Tests/Ep0051Us0001Tk0004Tests.cs
```

## Definition of Done

- Результат шагов воспроизводим в указанных файлах. Все AC-02, AC-03 имеют именованную проверку в границах этого слоя.
- Проходят профильные тесты, сборка, форматирование и проверка diff. Исходные сбои при наличии зафиксированы отдельно с командами и результатами.
- Соблюдены контракт, зависимости и границы. Нет скрытого объёма или незаписанных допущений. Игровая приёмка владельцем учитывается отдельно.

## Self-containment check

Вход — EP-0051-US-0001-TK-0003-list-transport и условия выше. Разрешено 5 файлов, один слой `client`. Ожидаемое поведение и способ проверки записаны в Tests. Изменения других слоёв распределены в карте истории.

## Реализация

next list проверяет профиль и актуальность сессии до вывода перевода. Регистрация и разрешение фабрики закрыты в public.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0001 по разделу Tests. [Реестр](../../Execution.md).
