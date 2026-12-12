---
epic: EP-0048-aurora-system
story: EP-0048-US-0002-scenario-continuity
ticket: EP-0048-US-0002-TK-0001-snapshot
title: "Ограничения профиля в снимке"
stage: implemented
approval_kind: delegated-planning
layer: engine
depends_on: [EP-0048-US-0001-TK-0004-menu]
files_touched: 5
serves: [AC-01, AC-02]
created: 2026-12-12T08:48:31Z
revision: 1
---

# Ограничения профиля в снимке

## Why

[Свои цели и сохранения для каждого сценария](../EP-0048-US-0002-scenario-continuity.md). Сохранить старое демо и исключить цели к отсутствующим станциям.

## Decisions

D. «Сделать отдельный одностанционный сценарий по умолчанию, прежний оставить доступным для выбора.» Уточнение — «Пока только в рабочей сборке. Публичное демо сохранить без изменений.» Замер — «100×, максимальная скорость времени на карте.» Время записи решений см. в [журнале эпика](../../Documentation.md).

## Assumptions

A. Продолжить выбирает самый свежий обычный совместимый слот независимо от текущей настройки старта. В отсутствие межстанционной экономики показывать пустые списки.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.DemoCampaign.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.DemoCampaign.cs:143` · `private DemoCampaignSnapshot BuildDemoCampaignProjection() => new(` | Проекции |
| `src/DeepSpaceSaga.Engine/SimulationEngine.StationJobs.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.StationJobs.cs:32` · `private void PublishStationJobs(long gameTimeMs)` | Без публикации рейсов |
| `src/DeepSpaceSaga.Engine/SimulationEngine.CampaignIntro.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.CampaignIntro.cs:13` · `private void TryStartCampaignBriefing()` | Отбор брифинга |
| `src/DeepSpaceSaga.Engine/SimulationEngine.OpeningInvestigation.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.OpeningInvestigation.cs:13` · `private static void ValidateSavedOpening(DemoCampaignData campaign, GameStateData world)` | Цель по профилю |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0048Us0002Tk0001SnapshotTests.cs` | Новый набор DeepSpaceSaga.Engine.Tests | после роста календаря, паузы и продолжения нет межстанционных данных. Demo сохраняет заказ и связи. |

## Public API after the change

Проектируемый контракт — Секции рейсов и предложений пусты в staticSingleStation. Текущая цель хранит ID и ключ Авроры.

## Implementation steps

1. Согласовать создание и восстановление кампании без кластера. Отключить межстанционные предложения и старый брифинг.
2. Проверять назначение по владельцу сценария без ослабления сверки источника Demo.

## Out of scope

Посадка, развитие компании и экономика после вступления.

## Invariants

Только профиль aurora рабочей сборки использует мир с единственной станцией и вступление без межстанционной экономики. Demo сохраняет прежние правила и пять станций. Требования к авторитету состояния, валидации до замены сессии и повторам команд заданы в `DB/Documentation/01-Requirements/EngineRequirements.md:13–19,44–51`.

## Tests

Проект `DeepSpaceSaga.Engine.Tests`, новый набор `Ep0048Us0002Tk0001SnapshotTests`. Проверка `Ep0048Us0002Tk0001SnapshotTests.VerifySnapshot` — после роста календаря, паузы и продолжения нет межстанционных данных. Demo сохраняет заказ и связи.

План после реализации истории из корня DSS. Для долгих наборов запускать по одному методу, лимит процесса 300000 мс с остановкой дерева. Проверить состав TRX и охват всех заявленных случаев.

```powershell
$r = 'D:/DeepSpaceSaga/artifacts/validation/ep-0048/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $r -ErrorAction Stop | Out-Null
$env:TEMP = $env:TMP = $env:DSS_VALIDATION_ROOT = $r
dotnet build tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj -m:1 -nr:false
if ($LASTEXITCODE) { throw 'build' }
dotnet format whitespace src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Engine/SimulationEngine.DemoCampaign.cs src/DeepSpaceSaga.Engine/SimulationEngine.StationJobs.cs src/DeepSpaceSaga.Engine/SimulationEngine.CampaignIntro.cs src/DeepSpaceSaga.Engine/SimulationEngine.OpeningInvestigation.cs
if ($LASTEXITCODE) { throw 'format' }
dotnet format whitespace tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Engine.Tests/Ep0048Us0002Tk0001SnapshotTests.cs
if ($LASTEXITCODE) { throw 'format' }
foreach ($profile in @('false')) {
    $dir = Join-Path $r $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $p = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0048Us0002Tk0001SnapshotTests.','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx') -RedirectStandardOutput "$dir/test.log" -RedirectStandardError "$dir/test.err"
    if (!$p.WaitForExit(300000)) { $p.Kill($true); throw 'timeout' }
    if ($p.ExitCode) { throw 'test' }
    [xml]$trx = Get-Content -LiteralPath "$dir/focused.trx" -Raw
    if ([int]$trx.TestRun.ResultSummary.Counters.passed -lt 1) { throw 'No passing tests' }
}
git diff --check
```

## Definition of Done

- **AC-01.** A → B → A без перезапуска восстанавливает свои цели, станции, участников и ресурсы. Загрузка прежнего Save22 Demo сохраняет принятый заказ.
- **AC-02.** У «Авроры» нет рейсов, указателей к исключённым станциям, старого совета о заправке, рассылки и случайных засад. Аванпост не превращается в станцию.

- Наблюдаемый вклад тикета подтверждён именованной проверкой выше. Смежные части тех же критериев сверены по карте истории при интеграции.
- Все шаги выполнены в пределах таблицы. Сборка, формат, целевой тест и diff проверены, исходные сбои выделены отдельно. Границы API и инварианты соблюдены, новых скрытых зависимостей нет.

## Self-containment check

Вход — EP-0048-US-0001-TK-0004-menu. Результат — ограничения профиля в снимке. В таблице перечислены все разрешённые файлы, ожидаемый эффект указан в Tests. Статус относится только к плану.

## Реализация

Для Aurora проверяются координаты разведданных, ключ цели и отсутствие разделов фоновой кампании до замены состояния. Demo сохраняет прежние условия.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0002 по разделу Tests. [Реестр](../../Execution.md).
