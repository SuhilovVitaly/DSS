---
epic: EP-0051-scenario-debug-points
story: EP-0051-US-0007-debug-isolation
ticket: EP-0051-US-0007-TK-0001-branch-storage
title: "Разделение корней и проверка владельца слота"
stage: implemented
approval_kind: delegated-planning
current_review: complete
layer: local-client
depends_on: [EP-0051-US-0001-TK-0004-console-list, EP-0049-US-0006-TK-0005-retry-menu, EP-0032-US-0005-TK-0003-localized-feedback]
files_touched: 8
serves: [AC-01, AC-02, AC-03]
created: 2026-12-12T08:43:58Z
revision: 1
---

# Разделение корней и проверка владельца слота

## Why

Дать продолжить отладочную кампанию отдельно и защитить обычную точку «После спасения». Результат тикета — разделение корней и проверка владельца слота. [История](../EP-0051-US-0007-debug-isolation.md) · [Правила и таблица состояний](../../Documentation.md).

## Decisions

- «При передаче шаттла сохранить отдельную точку «После спасения». По выбору игрока повторить полёт с неё.»
- «Пока только в рабочей сборке. Публичное демо сохранить без изменений.»

Время записи в Board — 2026-12-12T08:43:58Z, UTC. Исходные решения и контекст ответов сохранены в журнале эпика.

## Assumptions

Корень отладки отдельный для каждого scenarioId. Принимается один активный набор автоматических точек на сценарий. Ручные debug-слоты сохраняются до явного удаления. Все имена новых типов и методов ниже предложены для реализации. Предшествующие задачи — EP-0051-US-0001-TK-0004-console-list, EP-0049-US-0006-TK-0005-retry-menu, EP-0032-US-0005-TK-0003-localized-feedback.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine.LocalClient/DebugBranchStorage.cs` | Новый файл | Разделить обычный корень и DebugSaves/<scenarioId> по доверенному каталогу, исключить выход из корня и смешение campaignRunId. |
| `src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.cs` | `src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.cs:463` | Связать каждое соединение с веткой при создании. Проверить принадлежность при загрузке и перед записью под общими воротами checkpoint/save. |
| `src/DeepSpaceSaga.Engine.LocalClient/SaveSlotRepository.cs` | `src/DeepSpaceSaga.Engine.LocalClient/SaveSlotRepository.cs:13` | Оставить обычные ListSlots, HasAnySlot и GetLatestValidSlot в обычном корне. Добавить отдельное перечисление debug-слотов по проверенному каталогу. |
| `src/DeepSpaceSaga.Engine.LocalClient/SaveSlotNaming.cs` | `src/DeepSpaceSaga.Engine.LocalClient/SaveSlotNaming.cs:20` | Развести ручные и служебные ключи до и после санитарной обработки, отвергать ручные коллизии с continuation и campaign-rescue. |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0051Us0007Tk0001Tests.cs` | Новый тест в DeepSpaceSaga.Engine.Tests | Проверить TwoIndependentRoots для AC-01, AC-02, AC-03. |
| `src/DeepSpaceSaga.Engine/SimulationEngine.ScenarioPoints.cs` | Существующий файл | Для привязки эпохи хранения и защиты повторного открытия нужен владелец, сериализованная ссылка и текущая точка спасения |
| `src/DeepSpaceSaga.Engine/Scenario/ScenarioContext.cs` | Существующий файл | Для привязки эпохи хранения и защиты повторного открытия нужен владелец, сериализованная ссылка и текущая точка спасения |
| `src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.Rescue.cs` | Существующий файл | Для привязки эпохи хранения и защиты повторного открытия нужен владелец, сериализованная ссылка и текущая точка спасения |

Расширение до реализации. Для привязки эпохи хранения и защиты повторного открытия нужен владелец, сериализованная ссылка и текущая точка спасения.

## Public API after the change

`DebugBranchStorage` адресует `(scenarioId, campaignRunId, branchKind, slotId)` по `GameStateData.ScenarioContext`. `normal` по умолчанию у старых слотов. Логические файлы debug — `campaign-continuation.json`, `Checkpoints/<campaignRunId>/campaign-rescue.json`, ручные и быстрые слоты в корне debug. Групповая публикация US-0002 использует поколения. Снаружи не принимаются произвольные пути.

## Implementation steps

1. **DebugBranchStorage.cs** — Разделить обычный корень и DebugSaves/<scenarioId> по доверенному каталогу, исключить выход из корня и смешение campaignRunId.
2. **LocalGameSessionConnection.cs** — Связать каждое соединение с веткой при создании. Проверить принадлежность при загрузке и перед записью под общими воротами checkpoint/save.
3. **SaveSlotRepository.cs** — Оставить обычные ListSlots, HasAnySlot и GetLatestValidSlot в обычном корне. Добавить отдельное перечисление debug-слотов по проверенному каталогу.
4. **SaveSlotNaming.cs** — Развести ручные и служебные ключи до и после санитарной обработки, отвергать ручные коллизии с continuation и campaign-rescue.
5. Добавить `Ep0051Us0007Tk0001Tests.TwoIndependentRoots` в `tests/DeepSpaceSaga.Engine.Tests/Ep0051Us0007Tk0001Tests.cs` и проверить границу этого слоя согласно сценарию ниже.

## Out of scope

Без новых экранов, переноса старых слотов или автоматического выбора отладки. Не расширять изменения на другие слои и не менять штатное поведение прежнего Demo.

## Invariants

Обычные слоты никогда не используются как резервная цель записи отладки. Повтор полёта остаётся внутри соответствующего запуска и ветки. Правила владения и повторов — `DB/Documentation/01-Requirements/EngineRequirements.md:13–19,44–51`. Условия сохранения — `DB/Documentation/01-Requirements/EngineRequirements.md:148–152`.

## Tests

Проект `DeepSpaceSaga.Engine.Tests`. Именованная проверка `Ep0051Us0007Tk0001Tests.TwoIndependentRoots`. При одинаковом slotId и campaignRunId в двух ветках записать ручной, быстрый и checkpoint, испортить свежий обычный, подменить branchKind, затем удалить debug-слот. Сверить содержимое и mtime обычного и rescue.

Связанные критерии истории проверяются в части результата этого слоя. Полная проверка выполняется на собранной истории.

- **AC-01** Тестовая debug-ветка и обычная кампания с одинаковым именем слота хранятся раздельно. F5/F9, ручное сохранение, перезапись, удаление, checkpoint, повтор и аварийная запись обеих веток не меняют соседнюю ветку.
- **AC-02** После перезапуска в списке загрузки видна явно подписанная отладочная запись. Более свежая debug-запись не участвует в обычном «Продолжить», включая случай отсутствующего или повреждённого обычного слота. В публичной сборке debug-слоты скрыты и не открываются.
- **AC-03** Повтор полёта проверяет campaignRunId и branchKind. При совпадающем ID запуска нельзя открыть контрольную точку другой ветки. Ошибочно перемещённый файл и подмена ключа отклоняются до передачи управления.

План запуска из корня DSS после реализации истории. Изолировать профиль и данные теста в каталоге запуска. Лимит дерева процесса 300000 мс. Окно игры не запускать.

```powershell
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0051/0007-0001-' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
dotnet build src/DeepSpaceSaga.Engine.LocalClient/DeepSpaceSaga.Engine.LocalClient.csproj -c Release -m:1 -nr:false
if ($LASTEXITCODE) { throw 'Build failed' }
dotnet format tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj --verify-no-changes --include tests/DeepSpaceSaga.Engine.Tests/Ep0051Us0007Tk0001Tests.cs
if ($LASTEXITCODE) { throw 'Test format failed' }
dotnet format src/DeepSpaceSaga.Engine.LocalClient/DeepSpaceSaga.Engine.LocalClient.csproj --verify-no-changes --include src/DeepSpaceSaga.Engine.LocalClient/DebugBranchStorage.cs src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.cs src/DeepSpaceSaga.Engine.LocalClient/SaveSlotRepository.cs src/DeepSpaceSaga.Engine.LocalClient/SaveSlotNaming.cs
if ($LASTEXITCODE) { throw 'Format failed' }
foreach ($profile in @('false')) {
    $dir = Join-Path $run $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $test = Start-Process -FilePath dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj','-c','Release','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0051Us0007Tk0001Tests.TwoIndependentRoots','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx')
    if (-not $test.WaitForExit(300000)) { $test.Kill($true); throw 'Timeout' }
    if ($test.ExitCode) { throw 'Tests failed' }
    [xml]$trx = Get-Content -LiteralPath (Join-Path $dir 'focused.trx') -Raw
    if ([int]$trx.TestRun.ResultSummary.Counters.passed -lt 1) { throw 'Missing focused evidence' }
}
git diff --check HEAD -- src/DeepSpaceSaga.Engine.LocalClient/DebugBranchStorage.cs src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.cs src/DeepSpaceSaga.Engine.LocalClient/SaveSlotRepository.cs src/DeepSpaceSaga.Engine.LocalClient/SaveSlotNaming.cs tests/DeepSpaceSaga.Engine.Tests/Ep0051Us0007Tk0001Tests.cs
```

## Definition of Done

- Результат шагов воспроизводим в указанных файлах. Все AC-01, AC-02, AC-03 имеют именованную проверку в границах этого слоя.
- Проходят профильные тесты, сборка, форматирование и проверка diff. Исходные сбои при наличии зафиксированы отдельно с командами и результатами.
- Соблюдены контракт, зависимости и границы. Нет скрытого объёма или незаписанных допущений. Игровая приёмка владельцем учитывается отдельно.

## Self-containment check

Вход — EP-0051-US-0001-TK-0004-console-list, EP-0049-US-0006-TK-0005-retry-menu, EP-0032-US-0005-TK-0003-localized-feedback и условия выше. Разрешено 5 файлов, один слой `local-client`. Ожидаемое поведение и способ проверки записаны в Tests. Изменения других слоёв распределены в карте истории.

## Реализация

Путь слота определяется контекстом и поколением. Для совместимости точный служебный ID continuation доступен внутренним вызовам, ручные коллизии запрещает интерфейс, очищенные алиасы блокирует адаптер.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0007 по разделу Tests. [Реестр](../../Execution.md).
