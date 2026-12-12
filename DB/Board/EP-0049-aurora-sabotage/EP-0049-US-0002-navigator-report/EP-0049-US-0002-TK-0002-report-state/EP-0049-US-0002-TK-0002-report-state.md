---
epic: EP-0049-aurora-sabotage
story: EP-0049-US-0002-navigator-report
ticket: EP-0049-US-0002-TK-0002-report-state
title: "Доклад без проверки доступности заправки"
stage: implemented
approval_kind: delegated-planning
layer: engine
depends_on: [EP-0049-US-0002-TK-0001-opening-view]
files_touched: 7
serves: [AC-01, AC-02, AC-03]
created: 2026-12-12T08:43:25Z
revision: 1
---

# Доклад без проверки доступности заправки

## Why

Заменить в Aurora рекомендацию о покупке топлива обязательным докладом штурмана и единственной активной целью. [История](../EP-0049-US-0002-navigator-report.md).

## Decisions

- D-11 · «Достаточно реплики штурмана и новой цели в журнале.» Исходный журнал EP-0049, повторно зафиксировано 2026-12-12T08:43:25Z.

## Assumptions

A-2 · Имя станции берётся из локализованного профиля EP-0048, должность Астрид меняется только в реплике. Информация о сроке диверсии скрыта до сцены.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/Dialogue/SimulationEngine.Dialogue.cs` | `src/DeepSpaceSaga.Engine/Dialogue/SimulationEngine.Dialogue.cs:115` доступ к раскрытию аванпоста зависит от BuildOpeningInvestigation | При reveal-outpost текущего собеседника обрабатывать событие сценария Aurora без BuildOpeningInvestigation и экономической проверки. До закрытия доклада оставить паузу. |
| `src/DeepSpaceSaga.Engine/SimulationEngine.OpeningInvestigation.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.OpeningInvestigation.cs:13` проверка фазы, координат и участника при загрузке | Развести валидацию по сценарию. Проверить конечные координаты EP-0048, существующий адрес станции, фактическую Астрид и одну активную фазу. Обязательность заправки оставить Demo. |
| `src/DeepSpaceSaga.Engine/SimulationEngine.DemoCampaign.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.DemoCampaign.cs:107` TickDemoCampaign открывает диалоги | Проецировать Aurora, исполнить сценарную привязку доклада к CHR-PLAYER-ENGINEER, поставить цель и открыть фазу course ровно один раз. |
| `src/DeepSpaceSaga.Engine/SimulationEngine.AuroraOpening.cs` | Планируемый файл или результат предшествующего тикета | Зарегистрировать типы переходов EP-0050 при загрузке сценария и применять их в транзакции движка. Валидировать узел и revision до действий. |
| `tests/DeepSpaceSaga.Engine.Tests/Aurora/Ep0049Us0002Tk0002Tests.cs` | Новый тест в DeepSpaceSaga.Engine.Tests | `Ep0049Us0002Tk0002Tests.ReportWithoutRefuel` — С пустым запасом станции завершить допрос, повторить последнюю команду, закрыть реплику и загрузить оба состояния. Проекция course одна, бак неизменен, время остановлено. У Demo сохраняется прежняя ошибка. |
| `src/DeepSpaceSaga.Engine/Content/StoryGraph.cs` | Существующий файл | Зарегистрировать переходы в общем валидаторе и планировщике EP-0050. |
| `src/DeepSpaceSaga.Engine/SimulationEngine.StoryFlow.cs` | Существующий файл | Зарегистрировать переходы в общем валидаторе и планировщике EP-0050. |

Расширение до реализации. Зарегистрировать переходы в общем валидаторе и планировщике EP-0050..

## Public API after the change

Предлагаемый контракт или граница изменения. EP-0050, when=outpostRevealed → type=reportDamage args={speakerId,stationId,dialogueId}, when=reportClosed → type=setRescueCourse args={stationId}. Состояние хранится в ScenarioContext по узлу, участнику и ревизии, проекция AuroraOpeningSnapshot.

## Implementation steps

1. При reveal-outpost текущего собеседника обрабатывать событие сценария Aurora без BuildOpeningInvestigation и экономической проверки. До закрытия доклада оставить паузу.
2. Развести валидацию по сценарию. Проверить конечные координаты EP-0048, существующий адрес станции, фактическую Астрид и одну активную фазу. Обязательность заправки оставить Demo.
3. Проецировать Aurora, исполнить сценарную привязку доклада к CHR-PLAYER-ENGINEER, поставить цель и открыть фазу course ровно один раз.
4. Зарегистрировать типы переходов EP-0050 при загрузке сценария и применять их в транзакции движка. Валидировать узел и revision до действий.
5. Проверить `Ep0049Us0002Tk0002Tests.ReportWithoutRefuel` по случаям ниже.

## Out of scope

Новые аварийные индикаторы, повреждение двигателя и продолжение поисков. Изменения вне указанного слоя и таблицы исключены.

## Invariants

Ограничить новые правила сценарием aurora в рабочей сборке. Хранить состояние в Engine, не применять эффект повторно при доставке команды или загрузке. Проверять кандидата до замены мира (`DB/Documentation/01-Requirements/EngineRequirements.md:13–19,43–51,150–152`).

## Tests

План для `DeepSpaceSaga.Engine.Tests` из корня DSS. Новый тест `Ep0049Us0002Tk0002Tests.ReportWithoutRefuel` — С пустым запасом станции завершить допрос, повторить последнюю команду, закрыть реплику и загрузить оба состояния. Проекция course одна, бак неизменен, время остановлено. У Demo сохраняется прежняя ошибка.

Запускать по завершении истории с внешним ограничением дерева каждого тестового процесса 300000 мс. При таймауте остановить дерево, записать ошибку. Проверить формат затронутых файлов C# в соответствующем проекте. Тесты и сборка при планировании не выполнялись.

```powershell
$r = 'D:/DeepSpaceSaga/artifacts/validation/ep-0049/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $r -ErrorAction Stop | Out-Null
$env:TEMP = $env:TMP = $env:DSS_VALIDATION_ROOT = $r
dotnet build tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj -m:1 -nr:false
if ($LASTEXITCODE) { throw 'build' }
dotnet format whitespace src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Engine/Dialogue/SimulationEngine.Dialogue.cs src/DeepSpaceSaga.Engine/SimulationEngine.OpeningInvestigation.cs src/DeepSpaceSaga.Engine/SimulationEngine.DemoCampaign.cs src/DeepSpaceSaga.Engine/SimulationEngine.AuroraOpening.cs
if ($LASTEXITCODE) { throw 'format' }
dotnet format whitespace tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Engine.Tests/Aurora/Ep0049Us0002Tk0002Tests.cs
if ($LASTEXITCODE) { throw 'format' }
foreach ($profile in @('false')) {
    $dir = Join-Path $r $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $p = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0049Us0002Tk0002Tests.ReportWithoutRefuel','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx') -RedirectStandardOutput "$dir/test.log" -RedirectStandardError "$dir/test.err"
    if (!$p.WaitForExit(300000)) { $p.Kill($true); throw 'timeout' }
    if ($p.ExitCode) { throw 'test' }
    [xml]$trx = Get-Content -LiteralPath "$dir/focused.trx" -Raw
    if ([int]$trx.TestRun.ResultSummary.Counters.passed -lt 1) { throw 'No passing tests' }
}
git diff --check
```

## Definition of Done

- **AC-01** При нулевой цене или отсутствии товара, нулевых деньгах и недоступной платной заправке допрос всё равно заканчивается докладом Астрид. Нет новой утечки, расхода или отказа модуля.
- **AC-02** Закрытие доклада ставит карту на паузу с нулевым счётчиком. Единственная первоочередная цель и указатель ведут к станции SPC-0002. Координаты не создают нового объекта, рейса или призыва заправиться.
- **AC-03** Загрузка в докладе восстанавливает реплику, после закрытия сохраняет курс и цель без нового доклада. Старое Demo сохраняет собственную проверку доступности заправки.

- Вклад тикета проверен указанным тестом. Для совместных критериев целое проверяется по карте истории.
- Все шаги, границы файлов, контракт и инварианты соблюдены. Сборка и проверка формата прошли либо исходное падение выделено отдельно. Проверки, фактический diff и допущения отражены в Board.

## Self-containment check

Входы — `EP-0049-US-0002-TK-0001-opening-view`. Состав работы задан таблицей файлов, проверяемый результат — `Ep0049Us0002Tk0002Tests.ReportWithoutRefuel`. При расхождении поставленного контракта и плана сначала синхронизировать карточку с фактическим владельцем.

## Реализация

Узел отчёта использует подтверждённую обязанность и ID штурмана. Для Aurora адрес берётся из статического мира без обращения к топливному рынку. Проекция выводится из состояния открытия.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0002 по разделу Tests. [Реестр](../../Execution.md).
