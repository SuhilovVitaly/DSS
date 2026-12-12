---
epic: EP-0049-aurora-sabotage
story: EP-0049-US-0001-android-captive
ticket: EP-0049-US-0001-TK-0001-one-captive
title: "Единственный подтверждённый арест"
stage: implemented
approval_kind: delegated-planning
layer: engine
depends_on: [EP-0050-US-0002-TK-0005-old-story, EP-0050-US-0003-TK-0005-story-views, EP-0050-US-0004-TK-0002-check-package, EP-0048-US-0002-TK-0003-alternate, EP-0043-US-0003-TK-0005-capture-results-ui, EP-0043-US-0004-TK-0003-interrogation-text]
files_touched: 7
serves: [AC-01, AC-02]
created: 2026-12-12T08:43:25Z
revision: 1
---

# Единственный подтверждённый арест

## Why

Гарантировать осмысленный выбор одного собеседника и обязательную передачу разведданных после победы. [История](../EP-0049-US-0001-android-captive.md).

## Decisions

- D-1 · «Любого одного из выживших. Все пилоты в этой засаде — андроиды, сцена учитывает выбор.» Записано при ревью 2026-12-12T08:43:25Z.

## Assumptions

A-1 · Тип «андроид» присваивается всей вражеской стороне только в этой засаде. Источник внешности — фактический пилот, у капсулы — донор из того же боя. Базовый путь раскрытия координат предоставляет EP-0048, окончательную цель задаёт US-0002.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.Prisoners.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.Prisoners.cs:15` ArrestReason проверяет место и допустимость ареста | Для засады aurora запретить повторный арест независимо от дрона. Возвращать причину через CaptureReason также при двух одновременных командах. |
| `src/DeepSpaceSaga.Engine/SimulationEngine.BattleLootLifecycle.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.BattleLootLifecycle.cs:32` OpeningPrisoner выбирает первого пленного боя | Проверять ровно одного принятого пленного текущего боя до выхода из результатов. Сохранять проверку незавершённой добычи. |
| `src/DeepSpaceSaga.Engine/SimulationEngine.BattleLoot.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.BattleLoot.cs:74` OpeningEscapePod выбирает резервного пилота | Проецировать ограничение для оставшихся кандидатов. При нуле подходящих добавить одного детерминированного донора по существующему правилу. |
| `src/DeepSpaceSaga.Engine/Scenario/DemoCampaignData.cs` | `src/DeepSpaceSaga.Engine/Scenario/DemoCampaignData.cs:147` проверка личности допрашиваемого | Отвергать двух пленников вступительного боя Aurora и подмену источника. Оставить одиночный арест допустимым до закрытия результатов. |
| `tests/DeepSpaceSaga.Engine.Tests/Aurora/Ep0049Us0001Tk0001Tests.cs` | Новый тест в DeepSpaceSaga.Engine.Tests | `Ep0049Us0001Tk0001Tests.OneOfTwo` — А и Б доступны. Принять Б, повторить тот же CommandId, новым ID запросить А. Первый результат воспроизведён, А отклонён. Ноль подходящих пилотов даёт ровно одну капсулу. Проверить два ареста в прежнем мире по штатной вместимости. |
| `src/DeepSpaceSaga.Engine/SimulationEngine.OpeningInvestigation.cs` | Существующий файл | Проверка привязки до замены состояния и общий маршрут для тестов следующих историй. |
| `tests/DeepSpaceSaga.Engine.Tests/Aurora/AuroraFlow.cs` | Новый файл | Проверка привязки до замены состояния и общий маршрут для тестов следующих историй. |

Расширение до реализации. Проверка привязки до замены состояния и общий маршрут для тестов следующих историй..

## Public API after the change

Предлагаемый контракт или граница изменения. Существующие ArrestPilotCommand и LootPilotSnapshot.CaptureReason, новое строковое значение aurora_capture_limit. Условие — scenarioId=aurora и BattleId вступления.

## Implementation steps

1. Для засады aurora запретить повторный арест независимо от дрона. Возвращать причину через CaptureReason также при двух одновременных командах.
2. Проверять ровно одного принятого пленного текущего боя до выхода из результатов. Сохранять проверку незавершённой добычи.
3. Проецировать ограничение для оставшихся кандидатов. При нуле подходящих добавить одного детерминированного донора по существующему правилу.
4. Отвергать двух пленников вступительного боя Aurora и подмену источника. Оставить одиночный арест допустимым до закрытия результатов.
5. Проверить `Ep0049Us0001Tk0001Tests.OneOfTwo` по случаям ниже.

## Out of scope

Баланс противника, другие бои, режим отладки и новое снаряжение. Изменения вне указанного слоя и таблицы исключены.

## Invariants

Ограничить новые правила сценарием aurora в рабочей сборке. Хранить состояние в Engine, не применять эффект повторно при доставке команды или загрузке. Проверять кандидата до замены мира (`DB/Documentation/01-Requirements/EngineRequirements.md:13–19,43–51,150–152`).

## Tests

План для `DeepSpaceSaga.Engine.Tests` из корня DSS. Новый тест `Ep0049Us0001Tk0001Tests.OneOfTwo` — А и Б доступны. Принять Б, повторить тот же CommandId, новым ID запросить А. Первый результат воспроизведён, А отклонён. Ноль подходящих пилотов даёт ровно одну капсулу. Проверить два ареста в прежнем мире по штатной вместимости.

Запускать по завершении истории с внешним ограничением дерева каждого тестового процесса 300000 мс. При таймауте остановить дерево, записать ошибку. Проверить формат затронутых файлов C# в соответствующем проекте. Тесты и сборка при планировании не выполнялись.

```powershell
$r = 'D:/DeepSpaceSaga/artifacts/validation/ep-0049/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $r -ErrorAction Stop | Out-Null
$env:TEMP = $env:TMP = $env:DSS_VALIDATION_ROOT = $r
dotnet build tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj -m:1 -nr:false
if ($LASTEXITCODE) { throw 'build' }
dotnet format whitespace src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Engine/SimulationEngine.Prisoners.cs src/DeepSpaceSaga.Engine/SimulationEngine.BattleLootLifecycle.cs src/DeepSpaceSaga.Engine/SimulationEngine.BattleLoot.cs src/DeepSpaceSaga.Engine/Scenario/DemoCampaignData.cs
if ($LASTEXITCODE) { throw 'format' }
dotnet format whitespace tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Engine.Tests/Aurora/Ep0049Us0001Tk0001Tests.cs
if ($LASTEXITCODE) { throw 'format' }
foreach ($profile in @('false')) {
    $dir = Join-Path $r $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $p = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0049Us0001Tk0001Tests.OneOfTwo','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx') -RedirectStandardOutput "$dir/test.log" -RedirectStandardError "$dir/test.err"
    if (!$p.WaitForExit(300000)) { $p.Kill($true); throw 'timeout' }
    if ($p.ExitCode) { throw 'test' }
    [xml]$trx = Get-Content -LiteralPath "$dir/focused.trx" -Raw
    if ([int]$trx.TestRun.ResultSummary.Counters.passed -lt 1) { throw 'No passing tests' }
}
git diff --check
```

## Definition of Done

- **AC-01** После победы при двух кандидатах доступны оба. При отсутствии отключённых дронов с пилотом доступна одна капсула. Поражение не создаёт кандидатов для допроса.
- **AC-02** До подтверждения ареста нельзя выйти даже с отказом от добычи. При выборе второго кандидата занят ровно один слот. Повтор команды, попытка ареста первого и загрузка не дают второго пленного.

- Вклад тикета проверен указанным тестом. Для совместных критериев целое проверяется по карте истории.
- Все шаги, границы файлов, контракт и инварианты соблюдены. Сборка и проверка формата прошли либо исходное падение выделено отдельно. Проверки, фактический diff и допущения отражены в Board.

## Self-containment check

Входы — EP-0050-US-0002-TK-0005-old-story, EP-0050-US-0003-TK-0005-story-views, EP-0050-US-0004-TK-0002-check-package, EP-0048-US-0002-TK-0003-alternate, EP-0043-US-0003-TK-0005-capture-results-ui, EP-0043-US-0004-TK-0003-interrogation-text. Состав работы задан таблицей файлов, проверяемый результат — `Ep0049Us0001Tk0001Tests.OneOfTwo`. При расхождении поставленного контракта и плана сначала синхронизировать карточку с фактическим владельцем.

## Реализация

Лимит задан на авторитетной проверке и в проекции. Существующий валидатор источника сверяет личность. Пройдены ветки отключённых дронов и капсулы в тестовом сценарии.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0001 по разделу Tests. [Реестр](../../Execution.md).
