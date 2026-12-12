---
epic: EP-0051-scenario-debug-points
story: EP-0051-US-0002-debug-continuation
ticket: EP-0051-US-0002-TK-0004-next-console
title: "Переключение экрана на подтверждённый этап"
stage: implemented
approval_kind: delegated-planning
current_review: complete
layer: client
depends_on: [EP-0051-US-0002-TK-0003-commit-branch]
files_touched: 5
serves: [AC-01, AC-02, AC-03]
created: 2026-12-12T08:43:58Z
revision: 1
---

# Переключение экрана на подтверждённый этап

## Why

Перейти к следующему достижимому рубежу и гарантированно продолжить новую ветку после перезапуска. Результат тикета — переключение экрана на подтверждённый этап. [История](../EP-0051-US-0002-debug-continuation.md) · [Правила и таблица состояний](../../Documentation.md).

## Decisions

- «бой да диалог нет»
- «первый бой. я не хочу каждый раз его проходить. в сценарии должна быть команда некст для консоли которая доводит сценарий до новой точки. в нашем случае первый некст - все дроны врага уничтожены доступен 1 пленный. Эти точки сценария нужно продумать и хранить в сценарии»
- «При передаче шаттла сохранить отдельную точку «После спасения». По выбору игрока повторить полёт с неё.»

Время записи в Board — 2026-12-12T08:43:58Z, UTC. Исходные решения и контекст ответов сохранены в журнале эпика.

## Assumptions

Успех публикуется только после подготовки экрана и атомарной фиксации новой версии слотов. В этом срезе используется тестовый сценарий без боя. Все имена новых типов и методов ниже предложены для реализации. Предшествующие задачи — EP-0051-US-0002-TK-0003-commit-branch.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/DebugConsole/NextDebugCommand.cs` | Планируется в EP-0051-US-0001-TK-0004-console-list | Реализовать пустой аргумент через IDebugConsoleHost, показывать точный номер успеха и причину отказа на языке консоли. |
| `src/DeepSpaceSaga.Client/UI/DebugConsole/DebugCommand.cs` | `src/DeepSpaceSaga.Client/UI/DebugConsole/DebugCommand.cs:27` | Добавить операцию перехода к захваченному сеансу. Отличать его намеренную замену от посторонней смены через ссылку на принятого преемника. |
| `src/DeepSpaceSaga.Client/GameSessionHandle.cs` | `src/DeepSpaceSaga.Client/GameSessionHandle.cs:56` | Делегировать подготовку соединению. Приостановить старый autosave и запись настроек, восстановить только на отказе. |
| `src/DeepSpaceSaga.Client/UI/SkiaWindow.cs` | `src/DeepSpaceSaga.Client/UI/SkiaWindow.cs:2330` | Под RunExclusiveAsync подготовить новый handle, карту, диалог или результаты с актуальным снимком. После успешной подготовки и commit заменить стек на UI-потоке, сбросить ввод, модальности и историю буфера. На отказе освободить кандидата. |
| `tests/DeepSpaceSaga.Client.Tests/Ep0051Us0002Tk0004Tests.cs` | Новый тест в DeepSpaceSaga.Client.Tests | Проверить NextConsoleSession для AC-01, AC-02, AC-03. |

## Public API after the change

`IDebugConsoleHost.GoToPointAsync(DebugCommandContext context, int? number, CancellationToken token)` и `next`. `DebugCommandContext.IsCurrent` признаёт только собственную подтверждённую замену. Отказ не выводит из действующего экрана. Закрытие консоли не вызывает повторную команду.

## Implementation steps

1. **NextDebugCommand.cs** — Реализовать пустой аргумент через IDebugConsoleHost, показывать точный номер успеха и причину отказа на языке консоли.
2. **DebugCommand.cs** — Добавить операцию перехода к захваченному сеансу. Отличать его намеренную замену от посторонней смены через ссылку на принятого преемника.
3. **GameSessionHandle.cs** — Делегировать подготовку соединению. Приостановить старый autosave и запись настроек, восстановить только на отказе.
4. **SkiaWindow.cs** — Под RunExclusiveAsync подготовить новый handle, карту, диалог или результаты с актуальным снимком. После успешной подготовки и commit заменить стек на UI-потоке, сбросить ввод, модальности и историю буфера. На отказе освободить кандидата.
5. Добавить `Ep0051Us0002Tk0004Tests.NextConsoleSession` в `tests/DeepSpaceSaga.Client.Tests/Ep0051Us0002Tk0004Tests.cs` и проверить границу этого слоя согласно сценарию ниже.

## Out of scope

Без синтетического исхода боя, прямого выбора номера и навигации по меню. Не расширять изменения на другие слои и не менять штатное поведение прежнего Demo.

## Invariants

Ни одна неуспешная подготовка не меняет опубликованный мир или сохранения. Обычные и отладочные записи не смешиваются. Правила владения и повторов — `DB/Documentation/01-Requirements/EngineRequirements.md:13–19,44–51`. Условия сохранения — `DB/Documentation/01-Requirements/EngineRequirements.md:148–152`.

## Tests

Проект `DeepSpaceSaga.Client.Tests`. Именованная проверка `Ep0051Us0002Tk0004Tests.NextConsoleSession`. Пройти next с карты, проверить подтверждение без сообщения об устаревшем результате. Повтор во время перехода, диалог, ошибка экрана до commit, конец и смена сессии извне оставляют подходящий экран и активную очередь.

Связанные критерии истории проверяются в части результата этого слоя. Полная проверка выполняется на собранной истории.

- **AC-01** В контрольном сценарии next до первого рубежа, на нём и между этапами переходит на ближайший строго следующий номер. Учитываются факты исходного мира, без молчаливой подмены несовместимого состояния эталоном.
- **AC-02** Во время любого диалога, включая диверсию, при занятой сессии, после поражения, без точек либо за последней точкой нет перехода и записи. Повтор commandId не продвигает дважды. Загрузка после успеха возвращает точную фазу и ветку.
- **AC-03** При сбое построения, записи, проверки, отмене до фиксации или смене исходной сессии сохраняются старый мир и предыдущие слоты. Первый успех создаёт debug-продолжение. Поздняя автоматическая запись, завершение сцены и перезапуск сохраняют изоляцию.

План запуска из корня DSS после реализации истории. Изолировать профиль и данные теста в каталоге запуска. Лимит дерева процесса 300000 мс. Окно игры не запускать.

```powershell
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0051/0002-0004-' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
dotnet build src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj -c Release -m:1 -nr:false
if ($LASTEXITCODE) { throw 'Build failed' }
dotnet format tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --verify-no-changes --include tests/DeepSpaceSaga.Client.Tests/Ep0051Us0002Tk0004Tests.cs
if ($LASTEXITCODE) { throw 'Test format failed' }
dotnet format src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj --verify-no-changes --include src/DeepSpaceSaga.Client/UI/DebugConsole/NextDebugCommand.cs src/DeepSpaceSaga.Client/UI/DebugConsole/DebugCommand.cs src/DeepSpaceSaga.Client/GameSessionHandle.cs src/DeepSpaceSaga.Client/UI/SkiaWindow.cs
if ($LASTEXITCODE) { throw 'Format failed' }
foreach ($profile in @('false')) {
    $dir = Join-Path $run $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $test = Start-Process -FilePath dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj','-c','Release','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0051Us0002Tk0004Tests.NextConsoleSession','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx')
    if (-not $test.WaitForExit(300000)) { $test.Kill($true); throw 'Timeout' }
    if ($test.ExitCode) { throw 'Tests failed' }
    [xml]$trx = Get-Content -LiteralPath (Join-Path $dir 'focused.trx') -Raw
    if ([int]$trx.TestRun.ResultSummary.Counters.passed -lt 1) { throw 'Missing focused evidence' }
}
git diff --check HEAD -- src/DeepSpaceSaga.Client/UI/DebugConsole/NextDebugCommand.cs src/DeepSpaceSaga.Client/UI/DebugConsole/DebugCommand.cs src/DeepSpaceSaga.Client/GameSessionHandle.cs src/DeepSpaceSaga.Client/UI/SkiaWindow.cs tests/DeepSpaceSaga.Client.Tests/Ep0051Us0002Tk0004Tests.cs
```

## Definition of Done

- Результат шагов воспроизводим в указанных файлах. Все AC-01, AC-02, AC-03 имеют именованную проверку в границах этого слоя.
- Проходят профильные тесты, сборка, форматирование и проверка diff. Исходные сбои при наличии зафиксированы отдельно с командами и результатами.
- Соблюдены контракт, зависимости и границы. Нет скрытого объёма или незаписанных допущений. Игровая приёмка владельцем учитывается отдельно.

## Self-containment check

Вход — EP-0051-US-0002-TK-0003-commit-branch и условия выше. Разрешено 5 файлов, один слой `client`. Ожидаемое поведение и способ проверки записаны в Tests. Изменения других слоёв распределены в карте истории.

## Реализация

Старые автозаписи приостановлены до подготовки, ресурсы, первый снимок и модальный экран готовы до commit. Контекст консоли признаёт только своего преемника.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0002 по разделу Tests. [Реестр](../../Execution.md).
