---
epic: EP-0051-scenario-debug-points
story: EP-0051-US-0002-debug-continuation
ticket: EP-0051-US-0002-TK-0003-commit-branch
title: "Атомарная запись отладочного продолжения"
stage: implemented
approval_kind: delegated-planning
current_review: complete
layer: local-client
depends_on: [EP-0051-US-0002-TK-0002-advance-world]
files_touched: 5
serves: [AC-01, AC-02, AC-03]
created: 2026-12-12T08:43:58Z
revision: 1
---

# Атомарная запись отладочного продолжения

## Why

Перейти к следующему достижимому рубежу и гарантированно продолжить новую ветку после перезапуска. Результат тикета — атомарная запись отладочного продолжения. [История](../EP-0051-US-0002-debug-continuation.md) · [Правила и таблица состояний](../../Documentation.md).

## Decisions

- «бой да диалог нет»
- «первый бой. я не хочу каждый раз его проходить. в сценарии должна быть команда некст для консоли которая доводит сценарий до новой точки. в нашем случае первый некст - все дроны врага уничтожены доступен 1 пленный. Эти точки сценария нужно продумать и хранить в сценарии»
- «При передаче шаттла сохранить отдельную точку «После спасения». По выбору игрока повторить полёт с неё.»

Время записи в Board — 2026-12-12T08:43:58Z, UTC. Исходные решения и контекст ответов сохранены в журнале эпика.

## Assumptions

Успех публикуется только после подготовки экрана и атомарной фиксации новой версии слотов. В этом срезе используется тестовый сценарий без боя. Все имена новых типов и методов ниже предложены для реализации. Предшествующие задачи — EP-0051-US-0002-TK-0002-advance-world.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.ScenarioPoints.cs` | Планируется в EP-0051-US-0001-TK-0003-list-transport | Сериализовать подготовку с checkpoint и save, проверять эпоху и commandId. Подготовить отдельное соединение без автозаписей. Перед фиксацией перепроверить источник. |
| `src/DeepSpaceSaga.Engine.LocalClient/DebugBranchStorage.cs` | Планируется в EP-0051-US-0007-TK-0001-branch-storage | Подготовить новое поколение продолжения и относящегося к нему rescue во временной папке того же тома, проверить повторной загрузкой и переключить единственный указатель атомарной заменой. |
| `src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.cs` | `src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.cs:481` | На всех путях записи отсекать устаревшие поколения, дожидаться предыдущей фиксации, не разрешать запись из закрытой ветки. |
| `src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.Autosave.cs` | `src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.Autosave.cs:31` | Учитывать поколение соединения в очереди, отбрасывать отложенные записи старого мира и активировать новую очередь только после commit. |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0051Us0002Tk0003Tests.cs` | Новый тест в DeepSpaceSaga.Engine.Tests | Проверить AtomicPointPublish для AC-01, AC-02, AC-03. |

## Public API after the change

Реализация `PrepareScenarioPointAsync`. Один активный указатель `current` в корне `DebugSaves/<scenarioId>` выбирает согласованный набор continuation и rescue. Ручные записи независимы. Сохранить последнюю принятую identity и хэш запроса вместе с поколением. Повтор идентичного запроса возвращает подтверждение без нового перехода, конфликт — отказ. После смены указателя отмена не откатывает подтверждённую публикацию. При откате в прошлое старые ручные записи остаются самостоятельными. Для ручного и быстрого сохранения после точки 6 хранить привязку к защищённой копии восстановления своего поколения. Вручную загруженный прежний слот получает своё состояние повтора. Ссылочные поколения хранить, пока есть такие слоты. Не включать служебный указатель в список загрузки.

## Implementation steps

1. **LocalGameSessionConnection.ScenarioPoints.cs** — Сериализовать подготовку с checkpoint и save, проверять эпоху и commandId. Подготовить отдельное соединение без автозаписей. Перед фиксацией перепроверить источник.
2. **DebugBranchStorage.cs** — Подготовить новое поколение продолжения и относящегося к нему rescue во временной папке того же тома, проверить повторной загрузкой и переключить единственный указатель атомарной заменой.
3. **LocalGameSessionConnection.cs** — На всех путях записи отсекать устаревшие поколения, дожидаться предыдущей фиксации, не разрешать запись из закрытой ветки.
4. **LocalGameSessionConnection.Autosave.cs** — Учитывать поколение соединения в очереди, отбрасывать отложенные записи старого мира и активировать новую очередь только после commit.
5. Добавить `Ep0051Us0002Tk0003Tests.AtomicPointPublish` в `tests/DeepSpaceSaga.Engine.Tests/Ep0051Us0002Tk0003Tests.cs` и проверить границу этого слоя согласно сценарию ниже.

## Out of scope

Без синтетического исхода боя, прямого выбора номера и навигации по меню. Не расширять изменения на другие слои и не менять штатное поведение прежнего Demo.

## Invariants

Ни одна неуспешная подготовка не меняет опубликованный мир или сохранения. Обычные и отладочные записи не смешиваются. Правила владения и повторов — `DB/Documentation/01-Requirements/EngineRequirements.md:13–19,44–51`. Условия сохранения — `DB/Documentation/01-Requirements/EngineRequirements.md:148–152`.

## Tests

Проект `DeepSpaceSaga.Engine.Tests`. Именованная проверка `Ep0051Us0002Tk0003Tests.AtomicPointPublish`. Имитировать занятый checkpoint, отмену, повреждённую запись, недоступный каталог, сбой до замены, повтор commandId и поздний autosave. После перезапуска видна старая либо новая полная пара, обычные файлы и mtime прежние.

Связанные критерии истории проверяются в части результата этого слоя. Полная проверка выполняется на собранной истории.

- **AC-01** В контрольном сценарии next до первого рубежа, на нём и между этапами переходит на ближайший строго следующий номер. Учитываются факты исходного мира, без молчаливой подмены несовместимого состояния эталоном.
- **AC-02** Во время любого диалога, включая диверсию, при занятой сессии, после поражения, без точек либо за последней точкой нет перехода и записи. Повтор commandId не продвигает дважды. Загрузка после успеха возвращает точную фазу и ветку.
- **AC-03** При сбое построения, записи, проверки, отмене до фиксации или смене исходной сессии сохраняются старый мир и предыдущие слоты. Первый успех создаёт debug-продолжение. Поздняя автоматическая запись, завершение сцены и перезапуск сохраняют изоляцию.

План запуска из корня DSS после реализации истории. Изолировать профиль и данные теста в каталоге запуска. Лимит дерева процесса 300000 мс. Окно игры не запускать.

```powershell
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0051/0002-0003-' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
dotnet build src/DeepSpaceSaga.Engine.LocalClient/DeepSpaceSaga.Engine.LocalClient.csproj -c Release -m:1 -nr:false
if ($LASTEXITCODE) { throw 'Build failed' }
dotnet format tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj --verify-no-changes --include tests/DeepSpaceSaga.Engine.Tests/Ep0051Us0002Tk0003Tests.cs
if ($LASTEXITCODE) { throw 'Test format failed' }
dotnet format src/DeepSpaceSaga.Engine.LocalClient/DeepSpaceSaga.Engine.LocalClient.csproj --verify-no-changes --include src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.ScenarioPoints.cs src/DeepSpaceSaga.Engine.LocalClient/DebugBranchStorage.cs src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.cs src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.Autosave.cs
if ($LASTEXITCODE) { throw 'Format failed' }
foreach ($profile in @('false')) {
    $dir = Join-Path $run $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $test = Start-Process -FilePath dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj','-c','Release','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0051Us0002Tk0003Tests.AtomicPointPublish','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx')
    if (-not $test.WaitForExit(300000)) { $test.Kill($true); throw 'Timeout' }
    if ($test.ExitCode) { throw 'Tests failed' }
    [xml]$trx = Get-Content -LiteralPath (Join-Path $dir 'focused.trx') -Raw
    if ([int]$trx.TestRun.ResultSummary.Counters.passed -lt 1) { throw 'Missing focused evidence' }
}
git diff --check HEAD -- src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.ScenarioPoints.cs src/DeepSpaceSaga.Engine.LocalClient/DebugBranchStorage.cs src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.cs src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.Autosave.cs tests/DeepSpaceSaga.Engine.Tests/Ep0051Us0002Tk0003Tests.cs
```

## Definition of Done

- Результат шагов воспроизводим в указанных файлах. Все AC-01, AC-02, AC-03 имеют именованную проверку в границах этого слоя.
- Проходят профильные тесты, сборка, форматирование и проверка diff. Исходные сбои при наличии зафиксированы отдельно с командами и результатами.
- Соблюдены контракт, зависимости и границы. Нет скрытого объёма или незаписанных допущений. Игровая приёмка владельцем учитывается отдельно.

## Self-containment check

Вход — EP-0051-US-0002-TK-0002-advance-world и условия выше. Разрешено 5 файлов, один слой `local-client`. Ожидаемое поведение и способ проверки записаны в Tests. Изменения других слоёв распределены в карте истории.

## Реализация

Подготовка пишет в отдельный каталог поколения, повторно загружает мир и принимает его атомарной заменой current. Отмена и ошибка до публикации освобождают кандидат. Повтор доставки проверяет полный запрос.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0002 по разделу Tests. [Реестр](../../Execution.md).
