---
epic: EP-0051-scenario-debug-points
story: EP-0051-US-0007-debug-isolation
ticket: EP-0051-US-0007-TK-0002-branch-picker
title: "Отдельная загрузка и быстрые действия в отладке"
stage: implemented
approval_kind: delegated-planning
current_review: complete
layer: client
depends_on: [EP-0051-US-0007-TK-0001-branch-storage]
files_touched: 6
serves: [AC-01, AC-02, AC-03]
created: 2026-12-12T08:43:58Z
revision: 1
---

# Отдельная загрузка и быстрые действия в отладке

## Why

Дать продолжить отладочную кампанию отдельно и защитить обычную точку «После спасения». Результат тикета — отдельная загрузка и быстрые действия в отладке. [История](../EP-0051-US-0007-debug-isolation.md) · [Правила и таблица состояний](../../Documentation.md).

## Decisions

- «При передаче шаттла сохранить отдельную точку «После спасения». По выбору игрока повторить полёт с неё.»
- «Пока только в рабочей сборке. Публичное демо сохранить без изменений.»

Время записи в Board — 2026-12-12T08:43:58Z, UTC. Исходные решения и контекст ответов сохранены в журнале эпика.

## Assumptions

Корень отладки отдельный для каждого scenarioId. Принимается один активный набор автоматических точек на сценарий. Ручные debug-слоты сохраняются до явного удаления. Все имена новых типов и методов ниже предложены для реализации. Предшествующие задачи — EP-0051-US-0007-TK-0001-branch-storage.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/IGameSessionFactory.cs` | `src/DeepSpaceSaga.Client/IGameSessionFactory.cs:14` | Предоставить операции перечисления, чтения и удаления по типизированному ключу ветки, без конкатенации пользовательских путей. |
| `src/DeepSpaceSaga.Client/Program.cs` | `src/DeepSpaceSaga.Client/Program.cs:89` | Отобразить debug как `[Отладка • <сценарий>]` в существующей загрузке. Обычный Continue, New Game и публичный профиль используют только обычный корень. |
| `src/DeepSpaceSaga.Client/UI/SkiaWindow.cs` | `src/DeepSpaceSaga.Client/UI/SkiaWindow.cs:1975` | Привязать Save, Load, F5/F9, перезапись, удаление и повтор спасения к выбранной ветке. В окне сохранения фильтровать только текущую ветку, переключение разрешить только явной загрузкой. |
| `src/DeepSpaceSaga.Client/GameSessionHandle.cs` | `src/DeepSpaceSaga.Client/GameSessionHandle.cs:56` | Хранить неизменяемую идентичность ветки вместе с соединением. Менять её только при успешной передаче управления. |
| `tests/DeepSpaceSaga.Client.Tests/Ep0051Us0007Tk0002Tests.cs` | Новый тест в DeepSpaceSaga.Client.Tests | Проверить ChooseDebugWithoutHijack для AC-01, AC-02, AC-03. |
| `src/DeepSpaceSaga.Client/UI/Screens/Load/LoadScreen.cs` | Существующий файл | Экран загрузки должен защищать quicksave обеих веток от удаления |

Расширение до реализации. Экран загрузки должен защищать quicksave обеих веток от удаления.

## Public API after the change

Внутренний `SlotKey(BranchKind, ScenarioId, SlotId)` либо эквивалентный непрозрачный ключ фабрики. Не извлекать признак ветки из локализованной подписи. Загрузку отладки выполнять только после явного выбора, без новой игровой кнопки.

## Implementation steps

1. **IGameSessionFactory.cs** — Предоставить операции перечисления, чтения и удаления по типизированному ключу ветки, без конкатенации пользовательских путей.
2. **Program.cs** — Отобразить debug как `[Отладка • <сценарий>]` в существующей загрузке. Обычный Continue, New Game и публичный профиль используют только обычный корень.
3. **SkiaWindow.cs** — Привязать Save, Load, F5/F9, перезапись, удаление и повтор спасения к выбранной ветке. В окне сохранения фильтровать только текущую ветку, переключение разрешить только явной загрузкой.
4. **GameSessionHandle.cs** — Хранить неизменяемую идентичность ветки вместе с соединением. Менять её только при успешной передаче управления.
5. Добавить `Ep0051Us0007Tk0002Tests.ChooseDebugWithoutHijack` в `tests/DeepSpaceSaga.Client.Tests/Ep0051Us0007Tk0002Tests.cs` и проверить границу этого слоя согласно сценарию ниже.

## Out of scope

Без новых экранов, переноса старых слотов или автоматического выбора отладки. Не расширять изменения на другие слои и не менять штатное поведение прежнего Demo.

## Invariants

Обычные слоты никогда не используются как резервная цель записи отладки. Повтор полёта остаётся внутри соответствующего запуска и ветки. Правила владения и повторов — `DB/Documentation/01-Requirements/EngineRequirements.md:13–19,44–51`. Условия сохранения — `DB/Documentation/01-Requirements/EngineRequirements.md:148–152`.

## Tests

Проект `DeepSpaceSaga.Client.Tests`. Именованная проверка `Ep0051Us0007Tk0002Tests.ChooseDebugWithoutHijack`. Проверить одноимённые записи в списках, явную загрузку debug после перезапуска, F5/F9, удаление и отказ от подмены ветки. Пустое обычное продолжение остаётся пустым, публичный профиль отвергает debug.

Связанные критерии истории проверяются в части результата этого слоя. Полная проверка выполняется на собранной истории.

- **AC-01** Тестовая debug-ветка и обычная кампания с одинаковым именем слота хранятся раздельно. F5/F9, ручное сохранение, перезапись, удаление, checkpoint, повтор и аварийная запись обеих веток не меняют соседнюю ветку.
- **AC-02** После перезапуска в списке загрузки видна явно подписанная отладочная запись. Более свежая debug-запись не участвует в обычном «Продолжить», включая случай отсутствующего или повреждённого обычного слота. В публичной сборке debug-слоты скрыты и не открываются.
- **AC-03** Повтор полёта проверяет campaignRunId и branchKind. При совпадающем ID запуска нельзя открыть контрольную точку другой ветки. Ошибочно перемещённый файл и подмена ключа отклоняются до передачи управления.

План запуска из корня DSS после реализации истории. Изолировать профиль и данные теста в каталоге запуска. Лимит дерева процесса 300000 мс. Окно игры не запускать.

```powershell
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0051/0007-0002-' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
dotnet build src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj -c Release -m:1 -nr:false
if ($LASTEXITCODE) { throw 'Build failed' }
dotnet format tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --verify-no-changes --include tests/DeepSpaceSaga.Client.Tests/Ep0051Us0007Tk0002Tests.cs
if ($LASTEXITCODE) { throw 'Test format failed' }
dotnet format src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj --verify-no-changes --include src/DeepSpaceSaga.Client/IGameSessionFactory.cs src/DeepSpaceSaga.Client/Program.cs src/DeepSpaceSaga.Client/UI/SkiaWindow.cs src/DeepSpaceSaga.Client/GameSessionHandle.cs
if ($LASTEXITCODE) { throw 'Format failed' }
foreach ($profile in @('false')) {
    $dir = Join-Path $run $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $test = Start-Process -FilePath dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj','-c','Release','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0051Us0007Tk0002Tests.ChooseDebugWithoutHijack','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx')
    if (-not $test.WaitForExit(300000)) { $test.Kill($true); throw 'Timeout' }
    if ($test.ExitCode) { throw 'Tests failed' }
    [xml]$trx = Get-Content -LiteralPath (Join-Path $dir 'focused.trx') -Raw
    if ([int]$trx.TestRun.ResultSummary.Counters.passed -lt 1) { throw 'Missing focused evidence' }
}
git diff --check HEAD -- src/DeepSpaceSaga.Client/IGameSessionFactory.cs src/DeepSpaceSaga.Client/Program.cs src/DeepSpaceSaga.Client/UI/SkiaWindow.cs src/DeepSpaceSaga.Client/GameSessionHandle.cs tests/DeepSpaceSaga.Client.Tests/Ep0051Us0007Tk0002Tests.cs
```

## Definition of Done

- Результат шагов воспроизводим в указанных файлах. Все AC-01, AC-02, AC-03 имеют именованную проверку в границах этого слоя.
- Проходят профильные тесты, сборка, форматирование и проверка diff. Исходные сбои при наличии зафиксированы отдельно с командами и результатами.
- Соблюдены контракт, зависимости и границы. Нет скрытого объёма или незаписанных допущений. Игровая приёмка владельцем учитывается отдельно.

## Self-containment check

Вход — EP-0051-US-0007-TK-0001-branch-storage и условия выше. Разрешено 5 файлов, один слой `client`. Ожидаемое поведение и способ проверки записаны в Tests. Изменения других слоёв распределены в карте истории.

## Реализация

Список загрузки передаёт непрозрачный ключ отдельно от подписи. Ручная запись, удаление, F9 и checkpoint учитывают сеанс. Continue и проверка наличия обычных слотов сохранены.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0007 по разделу Tests. [Реестр](../../Execution.md).
