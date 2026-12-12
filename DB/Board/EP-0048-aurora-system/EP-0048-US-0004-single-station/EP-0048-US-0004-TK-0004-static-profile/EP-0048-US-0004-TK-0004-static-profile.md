---
epic: EP-0048-aurora-system
story: EP-0048-US-0004-single-station
ticket: EP-0048-US-0004-TK-0004-static-profile
title: "Проверка отдельного профиля мира"
stage: implemented
approval_kind: delegated-planning
layer: engine
depends_on: [EP-0048-US-0004-TK-0003-translations]
files_touched: 5
serves: [AC-01, AC-03]
created: 2026-12-12T08:48:29Z
revision: 1
---

# Проверка отдельного профиля мира

## Why

[Одностанционный мир с доступной засадой](../EP-0048-US-0004-single-station.md). Для новой кампании оставить только «Аврору Х» и сохранить знакомый старт на носителе.

## Decisions

D. «Сделать отдельный одностанционный сценарий по умолчанию, прежний оставить доступным для выбора.» Уточнение — «Пока только в рабочей сборке. Публичное демо сохранить без изменений.» Замер — «100×, максимальная скорость времени на карте.» Время записи решений см. в [журнале эпика](../../Documentation.md).

## Assumptions

A. Отдельный профиль статической стартовой сцены без tradingMapGeneration и процедурной дорисовки. Для независимого прогона после победы оставить исходный захват и допрос, затем нейтральную реплику штурмана на паузе. Финальные правила подменяет EP-0049.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/Content/EngineContentLoader.cs` | `src/DeepSpaceSaga.Engine/Content/EngineContentLoader.cs:28` · `ConfigureCampaignContent(engine, settingsPath);` | Выбор профиля |
| `src/DeepSpaceSaga.Engine/Content/DemoCampaignDefinitions.cs` | `src/DeepSpaceSaga.Engine/Content/DemoCampaignDefinitions.cs:269` · `internal void ValidateWorld(ScenarioFile scenario)` | Раздельные проверки |
| `src/DeepSpaceSaga.Engine/SimulationEngine.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.cs:551` · `bool startOpening = !loadingSave && scenario.Metadata.ScenarioId == "demo";` | Привязка к действительному профилю |
| `src/DeepSpaceSaga.Engine/SimulationEngine.DemoStart.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.DemoStart.cs:8` · `private DemoStartSnapshot? BuildDemoStartProjection()` | Проекция состава |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0048Us0004Tk0004StaticProfileTests.cs` | Новый набор DeepSpaceSaga.Engine.Tests | aurora 0/1/2 Station → отказ/успех/отказ. Demo 4/5 → отказ/успех. Битый кандидат сохраняет предыдущую сессию. |

## Public API after the change

Проектируемый контракт — staticSingleStation требует aurora, одну известную неподвижную SPC-0002, без кластера Demo и процедурного дополнения.

## Implementation steps

1. Создавать независимый набор определений с необходимыми для засады добычей и прогрессом, без Jobs, Encounters и генерации кластера. Не отключать пятистанционную проверку Demo.
2. На всех трёх путях создания и при загрузке проверить профиль, состав и отсутствие скрытого подключения старых служб.

## Out of scope

Финальная диверсия, исправление старых миров, новые тарифы, экономика и развязка после прибытия.

## Invariants

Только профиль aurora рабочей сборки использует мир с единственной станцией и вступление без межстанционной экономики. Demo сохраняет прежние правила и пять станций. Требования к авторитету состояния, валидации до замены сессии и повторам команд заданы в `DB/Documentation/01-Requirements/EngineRequirements.md:13–19,44–51`.

## Tests

Проект `DeepSpaceSaga.Engine.Tests`, новый набор `Ep0048Us0004Tk0004StaticProfileTests`. Проверка `Ep0048Us0004Tk0004StaticProfileTests.VerifyStaticProfile` — aurora 0/1/2 Station → отказ/успех/отказ. Demo 4/5 → отказ/успех. Битый кандидат сохраняет предыдущую сессию.

План после реализации истории из корня DSS. Для долгих наборов запускать по одному методу, лимит процесса 300000 мс с остановкой дерева. Проверить состав TRX и охват всех заявленных случаев.

```powershell
$r = 'D:/DeepSpaceSaga/artifacts/validation/ep-0048/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $r -ErrorAction Stop | Out-Null
$env:TEMP = $env:TMP = $env:DSS_VALIDATION_ROOT = $r
dotnet build tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj -m:1 -nr:false
if ($LASTEXITCODE) { throw 'build' }
dotnet format whitespace src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Engine/Content/EngineContentLoader.cs src/DeepSpaceSaga.Engine/Content/DemoCampaignDefinitions.cs src/DeepSpaceSaga.Engine/SimulationEngine.cs src/DeepSpaceSaga.Engine/SimulationEngine.DemoStart.cs
if ($LASTEXITCODE) { throw 'format' }
dotnet format whitespace tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Engine.Tests/Ep0048Us0004Tk0004StaticProfileTests.cs
if ($LASTEXITCODE) { throw 'format' }
foreach ($profile in @('false')) {
    $dir = Join-Path $r $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $p = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0048Us0004Tk0004StaticProfileTests.','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx') -RedirectStandardOutput "$dir/test.log" -RedirectStandardError "$dir/test.err"
    if (!$p.WaitForExit(300000)) { $p.Kill($true); throw 'timeout' }
    if ($p.ExitCode) { throw 'test' }
    [xml]$trx = Get-Content -LiteralPath "$dir/focused.trx" -Raw
    if ([int]$trx.TestRun.ResultSummary.Counters.passed -lt 1) { throw 'No passing tests' }
}
git diff --check
```

## Definition of Done

- **AC-01.** Старт и загрузка aurora дают ровно одну Station SPC-0002 «Аврора Х». Удаление, дублирование или подмена станции отклоняются до смены мира. Demo по-прежнему отвергает каталоги с четырьмя станциями.
- **AC-03.** Перемещение времени и загрузка не добавляют станций, направлений, радиособытий, старой кампании или случайной встречи. Зарегистрированные обязательные сцены проходят без требования приобрести топливо.

- Наблюдаемый вклад тикета подтверждён именованной проверкой выше. Смежные части тех же критериев сверены по карте истории при интеграции.
- Все шаги выполнены в пределах таблицы. Сборка, формат, целевой тест и diff проверены, исходные сбои выделены отдельно. Границы API и инварианты соблюдены, новых скрытых зависимостей нет.

## Self-containment check

Вход — EP-0048-US-0004-TK-0003-translations. Результат — проверка отдельного профиля мира. В таблице перечислены все разрешённые файлы, ожидаемый эффект указан в Tests. Статус относится только к плану.

## Реализация

Контекст загрузки выбирает отдельные прогрессию и добычу, проверяет манифест и станцию до материализации и после неё. Прежний Demo сохраняет контроль пяти станций. Другие профили не получают генератор Aurora.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0004 по разделу Tests. [Реестр](../../Execution.md).
