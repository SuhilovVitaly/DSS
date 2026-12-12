---
epic: EP-0048-aurora-system
story: EP-0048-US-0004-single-station
ticket: EP-0048-US-0004-TK-0005-opening-only
title: "Вступление без фоновых заданий"
stage: implemented
approval_kind: delegated-planning
layer: engine
depends_on: [EP-0048-US-0004-TK-0004-static-profile]
files_touched: 5
serves: [AC-02, AC-03]
created: 2026-12-12T08:48:29Z
revision: 1
---

# Вступление без фоновых заданий

## Why

[Одностанционный мир с доступной засадой](../EP-0048-US-0004-single-station.md). Для новой кампании оставить только «Аврору Х» и сохранить знакомый старт на носителе.

## Decisions

D. «Сделать отдельный одностанционный сценарий по умолчанию, прежний оставить доступным для выбора.» Уточнение — «Пока только в рабочей сборке. Публичное демо сохранить без изменений.» Замер — «100×, максимальная скорость времени на карте.» Время записи решений см. в [журнале эпика](../../Documentation.md).

## Assumptions

A. Отдельный профиль статической стартовой сцены без tradingMapGeneration и процедурной дорисовки. Для независимого прогона после победы оставить исходный захват и допрос, затем нейтральную реплику штурмана на паузе. Финальные правила подменяет EP-0049.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.DemoCampaign.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.DemoCampaign.cs:104` · `private void TickDemoCampaign(long gameTimeMs)` | Профиль событий |
| `src/DeepSpaceSaga.Engine/SimulationEngine.OpeningInvestigation.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.OpeningInvestigation.cs:56` · `private OpeningInvestigationSnapshot? BuildOpeningInvestigation()` | Путь без покупки |
| `src/DeepSpaceSaga.Engine/SimulationEngine.PirateWorldStep.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.PirateWorldStep.cs:5` · `public sealed partial class SimulationEngine` | Отсутствие случайных встреч |
| `src/DeepSpaceSaga.Engine/Dialogue/SimulationEngine.Dialogue.cs` | `src/DeepSpaceSaga.Engine/Dialogue/SimulationEngine.Dialogue.cs:116` · `BuildOpeningInvestigation() is null) return "opening_refuel_unavailable";` | Условие только для заправки |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0048Us0004Tk0005OpeningOnlyTests.cs` | Новый набор DeepSpaceSaga.Engine.Tests | полный проход до паузы при нулевых запасах рынка, повтор после загрузки. Длительный шаг не порождает задания и столкновения. |

## Public API after the change

Проектируемый контракт — Профиль opening без межстанционных служб. Обработчик прямой цели использует существующую SPC-0002 по ID.

## Implementation steps

1. Включить вступление независимо от наличия кластера. Выполнять только допустимые обработчики, блокировать посторонние столкновения и фоновую кампанию.
2. На развилке допроса отвязать локальные координаты аванпоста от покупки топлива. Сохранить исходные проверки Demo.

## Out of scope

Финальная диверсия, исправление старых миров, новые тарифы, экономика и развязка после прибытия.

## Invariants

Только профиль aurora рабочей сборки использует мир с единственной станцией и вступление без межстанционной экономики. Demo сохраняет прежние правила и пять станций. Требования к авторитету состояния, валидации до замены сессии и повторам команд заданы в `DB/Documentation/01-Requirements/EngineRequirements.md:13–19,44–51`.

## Tests

Проект `DeepSpaceSaga.Engine.Tests`, новый набор `Ep0048Us0004Tk0005OpeningOnlyTests`. Проверка `Ep0048Us0004Tk0005OpeningOnlyTests.VerifyOpeningOnly` — полный проход до паузы при нулевых запасах рынка, повтор после загрузки. Длительный шаг не порождает задания и столкновения.

План после реализации истории из корня DSS. Для долгих наборов запускать по одному методу, лимит процесса 300000 мс с остановкой дерева. Проверить состав TRX и охват всех заявленных случаев.

```powershell
$r = 'D:/DeepSpaceSaga/artifacts/validation/ep-0048/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $r -ErrorAction Stop | Out-Null
$env:TEMP = $env:TMP = $env:DSS_VALIDATION_ROOT = $r
dotnet build tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj -m:1 -nr:false
if ($LASTEXITCODE) { throw 'build' }
dotnet format whitespace src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Engine/SimulationEngine.DemoCampaign.cs src/DeepSpaceSaga.Engine/SimulationEngine.OpeningInvestigation.cs src/DeepSpaceSaga.Engine/SimulationEngine.PirateWorldStep.cs src/DeepSpaceSaga.Engine/Dialogue/SimulationEngine.Dialogue.cs
if ($LASTEXITCODE) { throw 'format' }
dotnet format whitespace tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Engine.Tests/Ep0048Us0004Tk0005OpeningOnlyTests.cs
if ($LASTEXITCODE) { throw 'format' }
foreach ($profile in @('false')) {
    $dir = Join-Path $r $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $p = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0048Us0004Tk0005OpeningOnlyTests.','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx') -RedirectStandardOutput "$dir/test.log" -RedirectStandardError "$dir/test.err"
    if (!$p.WaitForExit(300000)) { $p.Kill($true); throw 'timeout' }
    if ($p.ExitCode) { throw 'test' }
    [xml]$trx = Get-Content -LiteralPath "$dir/focused.trx" -Raw
    if ([int]$trx.TestRun.ResultSummary.Counters.passed -lt 1) { throw 'No passing tests' }
}
git diff --check
```

## Definition of Done

- **AC-02.** Видны «Тетрарх», семь человек, четыре пилота с дронами, доступен штатный старт засады с сохранением до боя. Пройти до результатов, допроса и управляемой карты на паузе.
- **AC-03.** Перемещение времени и загрузка не добавляют станций, направлений, радиособытий, старой кампании или случайной встречи. Зарегистрированные обязательные сцены проходят без требования приобрести топливо.

- Наблюдаемый вклад тикета подтверждён именованной проверкой выше. Смежные части тех же критериев сверены по карте истории при интеграции.
- Все шаги выполнены в пределах таблицы. Сборка, формат, целевой тест и diff проверены, исходные сбои выделены отдельно. Границы API и инварианты соблюдены, новых скрытых зависимостей нет.

## Self-containment check

Вход — EP-0048-US-0004-TK-0004-static-profile. Результат — вступление без фоновых заданий. В таблице перечислены все разрешённые файлы, ожидаемый эффект указан в Tests. Статус относится только к плану.

## Реализация

Отдельный профиль оставляет вступление, результаты и добычу. Штурман выбран по обязанности, разведданные не зависят от рынка. Проверены ограничения команд и автономного шага.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0004 по разделу Tests. [Реестр](../../Execution.md).
