---
epic: EP-0049-aurora-sabotage
story: EP-0049-US-0006-rescue-retry
ticket: EP-0049-US-0006-TK-0002-run-identity
title: "Связать точку с конкретным прохождением"
stage: implemented
approval_kind: delegated-planning
layer: engine
depends_on: [EP-0049-US-0006-TK-0001-retry-api]
files_touched: 3
serves: [AC-01, AC-03]
created: 2026-12-12T08:43:25Z
revision: 1
---

# Связать точку с конкретным прохождением

## Why

Позволить повторить путь после исчерпания топлива без нового боя и допроса. [История](../EP-0049-US-0006-rescue-retry.md).

## Decisions

- D-5 · «При передаче шаттла сохранить отдельную точку «После спасения». По выбору игрока повторить полёт с неё.» Записано при ревью 2026-12-12T08:43:25Z.

## Assumptions

A-6 · Имя campaign-rescue, путь Checkpoints/<campaignRunId>/campaign-rescue.json внутри корня сохранений ветки. Открытие доступно из текущего спасённого мира, в том числе продолженного после перезапуска. EP-0051 маршрутизирует debug в DebugSaves/<scenarioId>/. Запись после спасения остаётся отдельной от штатной автозаписи закрытия сцены.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/Scenario/ScenarioContext.cs` | Проектируемый тип из EP-0050-US-0005-TK-0002-save-owner | Для GameStateData.ScenarioContext EP-0050 добавить принадлежность ветке. Сохранить campaignRunId при загрузке, не допускать некорректных идентификаторов и лишних режимов. |
| `src/DeepSpaceSaga.Engine/SimulationEngine.AuroraRescue.cs` | Планируемый файл или результат предшествующего тикета | При подготовке точки проверить фазу rescued и начальную позу, часы, состав, запасы, отсутствие активной сцены и связанный факт эвакуации. Сверить run, сценарий, версию и ветку. |
| `tests/DeepSpaceSaga.Engine.Tests/Aurora/Ep0049Us0006Tk0002Tests.cs` | Новый тест в DeepSpaceSaga.Engine.Tests | `Ep0049Us0006Tk0002Tests.RunMismatch` — Загрузить запись другого запуска, другой ветки и запись после расхода топлива. Каждая не подходит в качестве точки. Старый Demo продолжает загружаться обычным путём. |

## Public API after the change

Предлагаемый контракт или граница изменения. ScenarioContext.branchKind ∈ {normal,debug}, отсутствие у старых записей трактуется как normal. Предлагается public bool MatchesRescueOrigin(string scenarioId, string campaignRunId, string branchKind, int storyVersion) в SimulationEngine.

## Implementation steps

1. Для GameStateData.ScenarioContext EP-0050 добавить принадлежность ветке. Сохранить campaignRunId при загрузке, не допускать некорректных идентификаторов и лишних режимов.
2. При подготовке точки проверить фазу rescued и начальную позу, часы, состав, запасы, отсутствие активной сцены и связанный факт эвакуации. Сверить run, сценарий, версию и ветку.
3. Проверить `Ep0049Us0006Tk0002Tests.RunMismatch` по случаям ниже.

## Out of scope

Кнопки перехода к отладочным точкам, автоматический откат, новая выдача топлива в текущем мире. Изменения вне указанного слоя и таблицы исключены.

## Invariants

Ограничить новые правила сценарием aurora в рабочей сборке. Хранить состояние в Engine, не применять эффект повторно при доставке команды или загрузке. Проверять кандидата до замены мира (`DB/Documentation/01-Requirements/EngineRequirements.md:13–19,43–51,150–152`).

## Tests

План для `DeepSpaceSaga.Engine.Tests` из корня DSS. Новый тест `Ep0049Us0006Tk0002Tests.RunMismatch` — Загрузить запись другого запуска, другой ветки и запись после расхода топлива. Каждая не подходит в качестве точки. Старый Demo продолжает загружаться обычным путём.

Запускать по завершении истории с внешним ограничением дерева каждого тестового процесса 300000 мс. При таймауте остановить дерево, записать ошибку. Проверить формат затронутых файлов C# в соответствующем проекте. Тесты и сборка при планировании не выполнялись.

```powershell
$r = 'D:/DeepSpaceSaga/artifacts/validation/ep-0049/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $r -ErrorAction Stop | Out-Null
$env:TEMP = $env:TMP = $env:DSS_VALIDATION_ROOT = $r
dotnet build tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj -m:1 -nr:false
if ($LASTEXITCODE) { throw 'build' }
dotnet format whitespace src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Engine/Scenario/ScenarioContext.cs src/DeepSpaceSaga.Engine/SimulationEngine.AuroraRescue.cs
if ($LASTEXITCODE) { throw 'format' }
dotnet format whitespace tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Engine.Tests/Aurora/Ep0049Us0006Tk0002Tests.cs
if ($LASTEXITCODE) { throw 'format' }
foreach ($profile in @('false')) {
    $dir = Join-Path $r $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $p = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0049Us0006Tk0002Tests.RunMismatch','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx') -RedirectStandardOutput "$dir/test.log" -RedirectStandardError "$dir/test.err"
    if (!$p.WaitForExit(300000)) { $p.Kill($true); throw 'timeout' }
    if ($p.ExitCode) { throw 'test' }
    [xml]$trx = Get-Content -LiteralPath "$dir/focused.trx" -Raw
    if ([int]$trx.TestRun.ResultSummary.Counters.passed -lt 1) { throw 'No passing tests' }
}
git diff --check
```

## Definition of Done

- **AC-01** До первого приказа доступна проверенная запись на паузе с точным состоянием передачи. Ручной слот, быстрое сохранение и обычное «Продолжить» используют прежний механизм. Последующий полёт и повторная загрузка не меняют точку.
- **AC-03** При сбое записи видны ошибка и повтор без повторной катастрофы. Повреждённый файл и чужая кампания не меняют мир. Отладка не читает и не перезаписывает обычную точку.

- Вклад тикета проверен указанным тестом. Для совместных критериев целое проверяется по карте истории.
- Все шаги, границы файлов, контракт и инварианты соблюдены. Сборка и проверка формата прошли либо исходное падение выделено отдельно. Проверки, фактический diff и допущения отражены в Board.

## Self-containment check

Входы — `EP-0049-US-0006-TK-0001-retry-api`. Состав работы задан таблицей файлов, проверяемый результат — `Ep0049Us0006Tk0002Tests.RunMismatch`. При расхождении поставленного контракта и плана сначала синхронизировать карточку с фактическим владельцем.

## Реализация

Старый контекст получает normal. Сверяются владелец, часы, поза и курс, живой капитан, фактические запасы, груз и отсутствие операций. Обычный сейв в полёте не становится точкой.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0006 по разделу Tests. [Реестр](../../Execution.md).
