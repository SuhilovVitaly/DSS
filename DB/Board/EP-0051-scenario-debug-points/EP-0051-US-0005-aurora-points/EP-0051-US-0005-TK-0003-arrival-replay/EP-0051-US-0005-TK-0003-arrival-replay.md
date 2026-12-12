---
epic: EP-0051-scenario-debug-points
story: EP-0051-US-0005-aurora-points
ticket: EP-0051-US-0005-TK-0003-arrival-replay
title: "Вход в зону по фактическому пути"
stage: implemented
approval_kind: delegated-planning
current_review: complete
layer: engine
depends_on: [EP-0051-US-0005-TK-0002-story-replay]
files_touched: 3
serves: [AC-01, AC-03]
created: 2026-12-12T08:43:58Z
revision: 1
---

# Вход в зону по фактическому пути

## Why

Сравнить каждую из семи точек с допустимым состоянием пролога в рабочей поставке. Результат тикета — вход в зону по фактическому пути. [История](../EP-0051-US-0005-aurora-points.md) · [Правила и таблица состояний](../../Documentation.md).

## Decisions

- «Любого одного из выживших. Все пилоты в этой засаде — андроиды, сцена учитывает выбор.»
- «12 пайков в отдельном аварийном запасе. Оба грузовых контейнера полностью свободны, потребуется новое правило хранения.»
- «По пройденному пути, включая манёвры. Топлива хватает с запасом на прямой маршрут, при долгом отклонении можно остаться без тяги.»
- «При передаче шаттла сохранить отдельную точку «После спасения». По выбору игрока повторить полёт с неё.»
- «это все. выполняй. разве что измени грузоподъемность шатла на 1 тонну двумя контейнерами по 500 кг»

Время записи в Board — 2026-12-12T08:43:58Z, UTC. Исходные решения и контекст ответов сохранены в журнале эпика.

## Assumptions

Контрольный маршрут использует заранее заданный прямой курс. Сопоставление обычной победы с эталоном проверяет структуру и инварианты, без требования повторить случайный урон. Все имена новых типов и методов ниже предложены для реализации. Предшествующие задачи — EP-0051-US-0005-TK-0002-story-replay.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/ScenarioPointStoryActions.cs` | Планируется в EP-0051-US-0005-TK-0002-story-replay | Построить 6 на передаче управления, снять стабильную копию для повтора. К 7 пройти штатный подход по расчёту EP-0048, включая время, питание и действительный расход топлива. |
| `src/DeepSpaceSaga.Engine/ScenarioPointReplay.cs` | Планируется в EP-0051-US-0005-TK-0002-story-replay | При next сохранить текущее положение, направление, топливо и дробные остатки. Остановить у первого входа либо отклонить недостижимую цель без публикации. При next 7 воспроизвести эталон без отклонений. |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0051Us0005Tk0003Tests.cs` | Новый тест в DeepSpaceSaga.Engine.Tests | Проверить FuelFoodAndArrival для AC-01, AC-03. |

## Public API after the change

`approach {targetId, until}` с целью SPC-0002 и условием первого входа в разрешённый радиус. Для 7 в кандидате есть отдельный снимок входа в 6 для повтора. После игрового движения от прежней точки 6 не заменять её снимком истощённого шаттла. Использовать подтверждённый факт первого достижения в EP-0048. Откат к эталону 6 создаёт кандидата без этого факта, повтор 7 не выполняет ещё один полёт в уже достигшем зону мире.

## Implementation steps

1. **ScenarioPointStoryActions.cs** — Построить 6 на передаче управления, снять стабильную копию для повтора. К 7 пройти штатный подход по расчёту EP-0048, включая время, питание и действительный расход топлива.
2. **ScenarioPointReplay.cs** — При next сохранить текущее положение, направление, топливо и дробные остатки. Остановить у первого входа либо отклонить недостижимую цель без публикации. При next 7 воспроизвести эталон без отклонений.
3. Добавить `Ep0051Us0005Tk0003Tests.FuelFoodAndArrival` в `tests/DeepSpaceSaga.Engine.Tests/Ep0051Us0005Tk0003Tests.cs` и проверить границу этого слоя согласно сценарию ниже.

## Out of scope

Без новых заданий, автоматической стыковки и отладочного контента в публичной сборке. Не расширять изменения на другие слои и не менять штатное поведение прежнего Demo.

## Invariants

Сравнивать не только видимый кадр, но и сохранённые факты, следующий допустимый приказ и отсутствие повторных эффектов. Правила владения и повторов — `DB/Documentation/01-Requirements/EngineRequirements.md:13–19,44–51`. Условия сохранения — `DB/Documentation/01-Requirements/EngineRequirements.md:148–152`.

## Tests

Проект `DeepSpaceSaga.Engine.Tests`. Именованная проверка `Ep0051Us0005Tk0003Tests.FuelFoodAndArrival`. При 125 кг, 12 пайках и дистанции 1200 км проверить 25 кг, 6 пайков и 200 км до станции на первом входе. Сопоставить с реальным подходом на 100×. При detour сверить фактический путь, при нулевой тяге отказ без выдачи топлива.

Связанные критерии истории проверяются в части результата этого слоя. Полная проверка выполняется на собранной истории.

- **AC-01** В чистой рабочей сборке Aurora даёт ровно 7 точек, Demo — пустой список. Для 1…7 подтверждены состояние по таблице эпика, корректная локализация, повторная загрузка и ближайшее доступное действие.
- **AC-03** При полёте 6 → 7 состояние совпадает с контрольным маршрутом. Вход в зону не открывает стыковку. Маршрут после отклонения учитывает реальный расход, при невозможности достичь цели next не создаёт топливо. Ни один переход не меняет обычное продолжение и точку повтора.

План запуска из корня DSS после реализации истории. Изолировать профиль и данные теста в каталоге запуска. Лимит дерева процесса 300000 мс. Окно игры не запускать.

```powershell
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0051/0005-0003-' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
dotnet build src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj -c Release -m:1 -nr:false
if ($LASTEXITCODE) { throw 'Build failed' }
dotnet format tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj --verify-no-changes --include tests/DeepSpaceSaga.Engine.Tests/Ep0051Us0005Tk0003Tests.cs
if ($LASTEXITCODE) { throw 'Test format failed' }
dotnet format src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj --verify-no-changes --include src/DeepSpaceSaga.Engine/ScenarioPointStoryActions.cs src/DeepSpaceSaga.Engine/ScenarioPointReplay.cs
if ($LASTEXITCODE) { throw 'Format failed' }
foreach ($profile in @('false')) {
    $dir = Join-Path $run $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $test = Start-Process -FilePath dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj','-c','Release','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0051Us0005Tk0003Tests.FuelFoodAndArrival','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx')
    if (-not $test.WaitForExit(300000)) { $test.Kill($true); throw 'Timeout' }
    if ($test.ExitCode) { throw 'Tests failed' }
    [xml]$trx = Get-Content -LiteralPath (Join-Path $dir 'focused.trx') -Raw
    if ([int]$trx.TestRun.ResultSummary.Counters.passed -lt 1) { throw 'Missing focused evidence' }
}
git diff --check HEAD -- src/DeepSpaceSaga.Engine/ScenarioPointStoryActions.cs src/DeepSpaceSaga.Engine/ScenarioPointReplay.cs tests/DeepSpaceSaga.Engine.Tests/Ep0051Us0005Tk0003Tests.cs
```

## Definition of Done

- Результат шагов воспроизводим в указанных файлах. Все AC-01, AC-03 имеют именованную проверку в границах этого слоя.
- Проходят профильные тесты, сборка, форматирование и проверка diff. Исходные сбои при наличии зафиксированы отдельно с командами и результатами.
- Соблюдены контракт, зависимости и границы. Нет скрытого объёма или незаписанных допущений. Игровая приёмка владельцем учитывается отдельно.

## Self-containment check

Вход — EP-0051-US-0005-TK-0002-story-replay и условия выше. Разрешено 3 файлов, один слой `engine`. Ожидаемое поведение и способ проверки записаны в Tests. Изменения других слоёв распределены в карте истории.

## Реализация

Точка 6 снимается на передаче управления. Подлёт использует штатную команду, поиск первого входа на частном мире и пересчёт до него от фактического вылета. При нехватке топлива исходная ветка не меняется.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0005 по разделу Tests. [Реестр](../../Execution.md).
