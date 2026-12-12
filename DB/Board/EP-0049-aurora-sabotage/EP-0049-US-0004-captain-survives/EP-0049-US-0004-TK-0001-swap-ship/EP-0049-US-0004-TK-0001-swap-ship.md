---
epic: EP-0049-aurora-sabotage
story: EP-0049-US-0004-captain-survives
ticket: EP-0049-US-0004-TK-0001-swap-ship
title: "Подготовить смену корабля и потери"
stage: implemented
approval_kind: delegated-planning
layer: engine
depends_on: [EP-0049-US-0003-TK-0005-scene-view, EP-0047-US-0002-TK-0004-summary, EP-0047-US-0005-TK-0003-shuttle-check, EP-0048-US-0003-TK-0004-measure]
files_touched: 6
serves: [AC-01, AC-02]
created: 2026-12-12T08:43:25Z
revision: 1
---

# Подготовить смену корабля и потери

## Why

После подтверждения последней реплики передать управление шаттлом в районе катастрофы без ложного поражения. [История](../EP-0049-US-0004-captain-survives.md).

## Decisions

- D-3 · «12 пайков в отдельном аварийном запасе. Оба грузовых контейнера полностью свободны, потребуется новое правило хранения.» Записано при ревью 2026-12-12T08:43:25Z.

## Assumptions

A-4 · Движок собирает кандидат целиком до единственной публикации. События боя и катастрофы имеют разные ключи. Новое судно имеет другой ObjectId, начальный курс и скорость определяются EP-0048. Отложенная цель остаётся в журнале.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.AuroraRescue.cs` | Планируемый файл или результат предшествующего тикета | Из фактической позы и сохранившегося капитана собрать новый мир через BuildAuroraRescue. Проверить уникальный ID, отделить экипаж на момент события от ранее погибших. Обнулить деньги, убрать пленных, старые права на добычу, груз, назначения и операции. |
| `src/DeepSpaceSaga.Engine/SimulationEngine.Carrier.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.Carrier.cs:250` RestoreCarrierState сбрасывает реестры носителя перед загрузкой | Снять поверхность носителя, крыло и активные ссылки на старый корабль. Историю потерь сохранить без повторной выдачи имущества и опыта. |
| `src/DeepSpaceSaga.Engine/Scenario/DemoCampaignData.cs` | `src/DeepSpaceSaga.Engine/Scenario/DemoCampaignData.cs:147` проверка личности допрашиваемого | Добавить сохраняемый факт эвакуации с идентификаторами боя, судов и выжившего, списком впервые потерянных CrewId, временем и позой. Сохранять журнал и координаты независимо от ссылки на пленника. |
| `src/DeepSpaceSaga.Engine/SimulationEngine.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.cs:551` запуск вступления при создании мира | В одной транзакции сменить PlayerShipObjectId, объекты, фокус, цель, активный выбор и очередь. Отбрасывать запросы к старому судну. Сохранить обе шкалы времени и RNG, Speed0. |
| `tests/DeepSpaceSaga.Engine.Tests/Aurora/Ep0049Us0004Tk0001Tests.cs` | Новый тест в DeepSpaceSaga.Engine.Tests | `Ep0049Us0004Tk0001Tests.AtomicSwap` — Потерять одного пилота до спасения и перенести только живого капитана. Сверить уникальные потери, состав судна, журнал, ноль токенов. Сбой построения сохраняет escape, повтор не удваивает потери. |
| `tests/DeepSpaceSaga.Engine.Tests/Aurora/AuroraFlow.cs` | Существующий файл | Общий путь до ручного escape нужен для проверки обмена и загрузки. |

Расширение до реализации. Общий путь до ручного escape нужен для проверки обмена и загрузки..

## Public API after the change

Предлагаемый контракт или граница изменения. Проектируется AuroraRescueData(BattleId, OldShipId, NewShipId, CaptainId, LostCrewIds, MotionMs, X, Y) в DemoCampaignData. Фабрика EP-0048 BuildAuroraRescue(string shipId, ShipCrewMemberData captain, double x, double y) возвращает SpaceObjectData.

## Implementation steps

1. Из фактической позы и сохранившегося капитана собрать новый мир через BuildAuroraRescue. Проверить уникальный ID, отделить экипаж на момент события от ранее погибших. Обнулить деньги, убрать пленных, старые права на добычу, груз, назначения и операции.
2. Снять поверхность носителя, крыло и активные ссылки на старый корабль. Историю потерь сохранить без повторной выдачи имущества и опыта.
3. Добавить сохраняемый факт эвакуации с идентификаторами боя, судов и выжившего, списком впервые потерянных CrewId, временем и позой. Сохранять журнал и координаты независимо от ссылки на пленника.
4. В одной транзакции сменить PlayerShipObjectId, объекты, фокус, цель, активный выбор и очередь. Отбрасывать запросы к старому судну. Сохранить обе шкалы времени и RNG, Speed0.
5. Проверить `Ep0049Us0004Tk0001Tests.AtomicSwap` по случаям ниже.

## Out of scope

Экономика после прибытия, назначение следующего экипажа, распространение спасения на прочие бои. Изменения вне указанного слоя и таблицы исключены.

## Invariants

Ограничить новые правила сценарием aurora в рабочей сборке. Хранить состояние в Engine, не применять эффект повторно при доставке команды или загрузке. Проверять кандидата до замены мира (`DB/Documentation/01-Requirements/EngineRequirements.md:13–19,43–51,150–152`).

## Tests

План для `DeepSpaceSaga.Engine.Tests` из корня DSS. Новый тест `Ep0049Us0004Tk0001Tests.AtomicSwap` — Потерять одного пилота до спасения и перенести только живого капитана. Сверить уникальные потери, состав судна, журнал, ноль токенов. Сбой построения сохраняет escape, повтор не удваивает потери.

Запускать по завершении истории с внешним ограничением дерева каждого тестового процесса 300000 мс. При таймауте остановить дерево, записать ошибку. Проверить формат затронутых файлов C# в соответствующем проекте. Тесты и сборка при планировании не выполнялись.

```powershell
$r = 'D:/DeepSpaceSaga/artifacts/validation/ep-0049/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $r -ErrorAction Stop | Out-Null
$env:TEMP = $env:TMP = $env:DSS_VALIDATION_ROOT = $r
dotnet build tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj -m:1 -nr:false
if ($LASTEXITCODE) { throw 'build' }
dotnet format whitespace src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Engine/SimulationEngine.AuroraRescue.cs src/DeepSpaceSaga.Engine/SimulationEngine.Carrier.cs src/DeepSpaceSaga.Engine/Scenario/DemoCampaignData.cs src/DeepSpaceSaga.Engine/SimulationEngine.cs
if ($LASTEXITCODE) { throw 'format' }
dotnet format whitespace tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Engine.Tests/Aurora/Ep0049Us0004Tk0001Tests.cs
if ($LASTEXITCODE) { throw 'format' }
foreach ($profile in @('false')) {
    $dir = Join-Path $r $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $p = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0049Us0004Tk0001Tests.AtomicSwap','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx') -RedirectStandardOutput "$dir/test.log" -RedirectStandardError "$dir/test.err"
    if (!$p.WaitForExit(300000)) { $p.Kill($true); throw 'timeout' }
    if ($p.ExitCode) { throw 'test' }
    [xml]$trx = Get-Content -LiteralPath "$dir/focused.trx" -Raw
    if ([int]$trx.TestRun.ResultSummary.Counters.passed -lt 1) { throw 'No passing tests' }
}
git diff --check
```

## Definition of Done

- **AC-01** После escape ровно один новый корабль под управлением игрока в точке события, старый недоступен. Нет экрана поражения или нового доклада. Переносится прежний капитан, деньги равны нулю, остальные потери зарегистрированы однократно.
- **AC-02** Одно свободное кресло, два пустых контейнера по 500 кг, 12 отдельных пайков, 125 кг топлива. Камера и первый приказ относятся к шаттлу. Старые команды не затрагивают его. Маркер станции остаётся единственной основной целью.

- Вклад тикета проверен указанным тестом. Для совместных критериев целое проверяется по карте истории.
- Все шаги, границы файлов, контракт и инварианты соблюдены. Сборка и проверка формата прошли либо исходное падение выделено отдельно. Проверки, фактический diff и допущения отражены в Board.

## Self-containment check

Входы — EP-0049-US-0003-TK-0005-scene-view, EP-0047-US-0002-TK-0004-summary, EP-0047-US-0005-TK-0003-shuttle-check, EP-0048-US-0003-TK-0004-measure. Состав работы задан таблицей файлов, проверяемый результат — `Ep0049Us0004Tk0001Tests.AtomicSwap`. При расхождении поставленного контракта и плана сначала синхронизировать карточку с фактическим владельцем.

## Реализация

Подготовка проверяет капитана, место, модули и запас хода перед единой заменой под блокировкой мира. Отдельный ID потери сохраняет ранние боевые награды и исключает повторные записи.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0004 по разделу Tests. [Реестр](../../Execution.md).
