---
epic: EP-0051-scenario-debug-points
story: EP-0051-US-0005-aurora-points
ticket: EP-0051-US-0005-TK-0004-branch-roundtrip
title: "Интеграционная проверка семи этапов и повторов"
stage: implemented
approval_kind: delegated-planning
current_review: complete
layer: local-client
depends_on: [EP-0051-US-0005-TK-0003-arrival-replay]
files_touched: 3
serves: [AC-01, AC-02, AC-03]
created: 2026-12-12T08:43:58Z
revision: 1
---

# Интеграционная проверка семи этапов и повторов

## Why

Сравнить каждую из семи точек с допустимым состоянием пролога в рабочей поставке. Результат тикета — интеграционная проверка семи этапов и повторов. [История](../EP-0051-US-0005-aurora-points.md) · [Правила и таблица состояний](../../Documentation.md).

## Decisions

- «Любого одного из выживших. Все пилоты в этой засаде — андроиды, сцена учитывает выбор.»
- «12 пайков в отдельном аварийном запасе. Оба грузовых контейнера полностью свободны, потребуется новое правило хранения.»
- «По пройденному пути, включая манёвры. Топлива хватает с запасом на прямой маршрут, при долгом отклонении можно остаться без тяги.»
- «При передаче шаттла сохранить отдельную точку «После спасения». По выбору игрока повторить полёт с неё.»
- «это все. выполняй. разве что измени грузоподъемность шатла на 1 тонну двумя контейнерами по 500 кг»

Время записи в Board — 2026-12-12T08:43:58Z, UTC. Исходные решения и контекст ответов сохранены в журнале эпика.

## Assumptions

Контрольный маршрут использует заранее заданный прямой курс. Сопоставление обычной победы с эталоном проверяет структуру и инварианты, без требования повторить случайный урон. Все имена новых типов и методов ниже предложены для реализации. Предшествующие задачи — EP-0051-US-0005-TK-0003-arrival-replay.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.ScenarioPoints.cs` | Планируется в EP-0051-US-0004-TK-0002-battle-transition | Передать при переходах в 6 и 7 соответствующий снимок EP-0049-US-0006 в debug-хранилище. При откате за границу спасения убрать из текущего поколения лишь недоступную точку повтора. |
| `src/DeepSpaceSaga.Engine.LocalClient/DebugBranchStorage.cs` | Планируется в EP-0051-US-0002-TK-0003-commit-branch | Проверять согласованность поколения, branchKind и campaignRunId после перезапуска и ошибки диска. Не подставлять резервный normal-слот вместо недействительного debug. |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0051Us0005Tk0004Tests.cs` | Новый тест в DeepSpaceSaga.Engine.Tests | Проверить AllSevenDurable для AC-01, AC-02, AC-03. |

## Public API after the change

Формат хранения US7 и протокол US2. Автоматическая запись при обычном закрытии сцены 5 в отладке обновляет только её ветку. Для прямого next 7 атомарная группа включает состояние 6 и продолжение 7.

## Implementation steps

1. **LocalGameSessionConnection.ScenarioPoints.cs** — Передать при переходах в 6 и 7 соответствующий снимок EP-0049-US-0006 в debug-хранилище. При откате за границу спасения убрать из текущего поколения лишь недоступную точку повтора.
2. **DebugBranchStorage.cs** — Проверять согласованность поколения, branchKind и campaignRunId после перезапуска и ошибки диска. Не подставлять резервный normal-слот вместо недействительного debug.
3. Добавить `Ep0051Us0005Tk0004Tests.AllSevenDurable` в `tests/DeepSpaceSaga.Engine.Tests/Ep0051Us0005Tk0004Tests.cs` и проверить границу этого слоя согласно сценарию ниже.

## Out of scope

Без новых заданий, автоматической стыковки и отладочного контента в публичной сборке. Не расширять изменения на другие слои и не менять штатное поведение прежнего Demo.

## Invariants

Сравнивать не только видимый кадр, но и сохранённые факты, следующий допустимый приказ и отсутствие повторных эффектов. Правила владения и повторов — `DB/Documentation/01-Requirements/EngineRequirements.md:13–19,44–51`. Условия сохранения — `DB/Documentation/01-Requirements/EngineRequirements.md:148–152`.

## Tests

Проект `DeepSpaceSaga.Engine.Tests`. Именованная проверка `Ep0051Us0005Tk0004Tests.AllSevenDurable`. Сравнить реальные файлы и загрузку точек 1…7, пути 4 → 5 → ручное завершение → 6, 6 → 1 → 6, 1 → 7 → повтор 6. Проверить повторный запуск при сбое второй записи. Обычный слот и обычный rescue сохранить побайтно с mtime.

Связанные критерии истории проверяются в части результата этого слоя. Полная проверка выполняется на собранной истории.

- **AC-01** В чистой рабочей сборке Aurora даёт ровно 7 точек, Demo — пустой список. Для 1…7 подтверждены состояние по таблице эпика, корректная локализация, повторная загрузка и ближайшее доступное действие.
- **AC-02** Пройти 4 → 5, дочитать сцену до 6, вернуться 6 → 1, перейти 1 → 7 и 7 → 6. Точки 2 и 3 читает игрок. Ветвь с другим пленником сохраняет его при next, next N возвращает эталон. Проверить также 6 → 1 → 6 без повторных эффектов.
- **AC-03** При полёте 6 → 7 состояние совпадает с контрольным маршрутом. Вход в зону не открывает стыковку. Маршрут после отклонения учитывает реальный расход, при невозможности достичь цели next не создаёт топливо. Ни один переход не меняет обычное продолжение и точку повтора.

План запуска из корня DSS после реализации истории. Изолировать профиль и данные теста в каталоге запуска. Лимит дерева процесса 300000 мс. Окно игры не запускать.

```powershell
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0051/0005-0004-' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
dotnet build src/DeepSpaceSaga.Engine.LocalClient/DeepSpaceSaga.Engine.LocalClient.csproj -c Release -m:1 -nr:false
if ($LASTEXITCODE) { throw 'Build failed' }
dotnet format tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj --verify-no-changes --include tests/DeepSpaceSaga.Engine.Tests/Ep0051Us0005Tk0004Tests.cs
if ($LASTEXITCODE) { throw 'Test format failed' }
dotnet format src/DeepSpaceSaga.Engine.LocalClient/DeepSpaceSaga.Engine.LocalClient.csproj --verify-no-changes --include src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.ScenarioPoints.cs src/DeepSpaceSaga.Engine.LocalClient/DebugBranchStorage.cs
if ($LASTEXITCODE) { throw 'Format failed' }
foreach ($profile in @('false')) {
    $dir = Join-Path $run $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $test = Start-Process -FilePath dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj','-c','Release','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0051Us0005Tk0004Tests.AllSevenDurable','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx')
    if (-not $test.WaitForExit(300000)) { $test.Kill($true); throw 'Timeout' }
    if ($test.ExitCode) { throw 'Tests failed' }
    [xml]$trx = Get-Content -LiteralPath (Join-Path $dir 'focused.trx') -Raw
    if ([int]$trx.TestRun.ResultSummary.Counters.passed -lt 1) { throw 'Missing focused evidence' }
}
git diff --check HEAD -- src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.ScenarioPoints.cs src/DeepSpaceSaga.Engine.LocalClient/DebugBranchStorage.cs tests/DeepSpaceSaga.Engine.Tests/Ep0051Us0005Tk0004Tests.cs
```

## Definition of Done

- Результат шагов воспроизводим в указанных файлах. Все AC-01, AC-02, AC-03 имеют именованную проверку в границах этого слоя.
- Проходят профильные тесты, сборка, форматирование и проверка diff. Исходные сбои при наличии зафиксированы отдельно с командами и результатами.
- Соблюдены контракт, зависимости и границы. Нет скрытого объёма или незаписанных допущений. Игровая приёмка владельцем учитывается отдельно.

## Self-containment check

Вход — EP-0051-US-0005-TK-0003-arrival-replay и условия выше. Разрешено 3 файлов, один слой `local-client`. Ожидаемое поведение и способ проверки записаны в Tests. Изменения других слоёв распределены в карте истории.

## Реализация

Перед сменой указателя проверяется принадлежность повтора миру и запуску. Для полёта по фактической ветке используется исходное спасение. Все номера загружаются через явный debug-слот.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0005 по разделу Tests. [Реестр](../../Execution.md).
