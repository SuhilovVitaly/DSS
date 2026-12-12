---
epic: EP-0049-aurora-sabotage
story: EP-0049-US-0005-ambush-defeat
ticket: EP-0049-US-0005-TK-0001-terminal-state
title: "Зафиксировать терминальный исход Aurora"
stage: implemented
approval_kind: delegated-planning
layer: engine
depends_on: [EP-0049-US-0001-TK-0003-captive-view, EP-0049-US-0002-TK-0004-map-goal]
files_touched: 10
serves: [AC-01, AC-02]
created: 2026-12-12T08:43:25Z
revision: 1
---

# Зафиксировать терминальный исход Aurora

## Why

Закрыть прежний путь к межстанционной кампании после неудачи в засаде. [История](../EP-0049-US-0005-ambush-defeat.md).

## Decisions

- D-6 · «Закончить прохождение с возможностью загрузки или новой игры.» Записано при ревью 2026-12-12T08:43:25Z.

## Assumptions

A-5 · Неуспешная команда входа в бой, закрытие программы и отсутствие завершённого результата не считаются проигрышем. Предбоевой checkpoint сохраняется до новой кампании или загрузки игроком.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.BattleResults.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.BattleResults.cs:85` обрабатывается исход засады без добычи | Для завершённой засады без победы сформировать ambushLost, сохранить единственный settlement и отказать в добыче. Не выставлять SurvivedOpeningLoss для Aurora. |
| `src/DeepSpaceSaga.Engine/SimulationEngine.CaptainFinale.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.CaptainFinale.cs:12` CampaignEnded определяется FinaleResult | Расширить CampaignEnded терминальной фазой Aurora. Разрешить штатное подтверждение результата, блокировать последующие игровые команды. |
| `src/DeepSpaceSaga.Engine/SimulationEngine.AuroraOpening.cs` | Планируемый файл или результат предшествующего тикета | Зарегистрировать endAmbush, сохранить фазу в контексте сценария, проецировать Terminal=true без цели, проверять идентичность боя при загрузке. |
| `src/DeepSpaceSaga.Engine/SimulationEngine.CampaignIntro.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.CampaignIntro.cs:27` последствия SurvivedOpeningLoss | Исключить путь диспетчера старого демо из терминального состояния Aurora. |
| `tests/DeepSpaceSaga.Engine.Tests/Aurora/Ep0049Us0005Tk0001Tests.cs` | Новый тест в DeepSpaceSaga.Engine.Tests | `Ep0049Us0005Tk0001Tests.TerminalLoss` — Применить непобеду с целым и разрушенным носителем дважды, проверить отсутствие новых выдач и отказ ускорения. Повторить прежний проход Demo с уцелевшим кораблём. |
| `src/DeepSpaceSaga.Engine/Content/StoryGraph.cs` | Существующий файл | Общий граф, проверка терминальной квитанции и тестовое завершение боя обеспечивают восстановление обоих исходов. |
| `src/DeepSpaceSaga.Engine/SimulationEngine.StoryFlow.cs` | Существующий файл | Общий граф, проверка терминальной квитанции и тестовое завершение боя обеспечивают восстановление обоих исходов. |
| `src/DeepSpaceSaga.Engine/Scenario/ScenarioContext.cs` | Существующий файл | Общий граф, проверка терминальной квитанции и тестовое завершение боя обеспечивают восстановление обоих исходов. |
| `src/DeepSpaceSaga.Engine/SimulationEngine.OpeningInvestigation.cs` | Существующий файл | Общий граф, проверка терминальной квитанции и тестовое завершение боя обеспечивают восстановление обоих исходов. |
| `tests/DeepSpaceSaga.Engine.Tests/Aurora/AuroraFlow.cs` | Существующий файл | Общий граф, проверка терминальной квитанции и тестовое завершение боя обеспечивают восстановление обоих исходов. |

Расширение до реализации. Общий граф, проверка терминальной квитанции и тестовое завершение боя обеспечивают восстановление обоих исходов..

## Public API after the change

Предлагаемый контракт или граница изменения. EP-0050, when=ambushLost → type=endAmbush args={}. Aurora.Phase=defeated, Terminal=true. Активный бой без результата сохраняет текущую политику восстановления.

## Implementation steps

1. Для завершённой засады без победы сформировать ambushLost, сохранить единственный settlement и отказать в добыче. Не выставлять SurvivedOpeningLoss для Aurora.
2. Расширить CampaignEnded терминальной фазой Aurora. Разрешить штатное подтверждение результата, блокировать последующие игровые команды.
3. Зарегистрировать endAmbush, сохранить фазу в контексте сценария, проецировать Terminal=true без цели, проверять идентичность боя при загрузке.
4. Исключить путь диспетчера старого демо из терминального состояния Aurora.
5. Проверить `Ep0049Us0005Tk0001Tests.TerminalLoss` по случаям ниже.

## Out of scope

Изменение правил победы, поражения других сценариев и создание отладочных исходов. Изменения вне указанного слоя и таблицы исключены.

## Invariants

Ограничить новые правила сценарием aurora в рабочей сборке. Хранить состояние в Engine, не применять эффект повторно при доставке команды или загрузке. Проверять кандидата до замены мира (`DB/Documentation/01-Requirements/EngineRequirements.md:13–19,43–51,150–152`).

## Tests

План для `DeepSpaceSaga.Engine.Tests` из корня DSS. Новый тест `Ep0049Us0005Tk0001Tests.TerminalLoss` — Применить непобеду с целым и разрушенным носителем дважды, проверить отсутствие новых выдач и отказ ускорения. Повторить прежний проход Demo с уцелевшим кораблём.

Запускать по завершении истории с внешним ограничением дерева каждого тестового процесса 300000 мс. При таймауте остановить дерево, записать ошибку. Проверить формат затронутых файлов C# в соответствующем проекте. Тесты и сборка при планировании не выполнялись.

```powershell
$r = 'D:/DeepSpaceSaga/artifacts/validation/ep-0049/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $r -ErrorAction Stop | Out-Null
$env:TEMP = $env:TMP = $env:DSS_VALIDATION_ROOT = $r
dotnet build tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj -m:1 -nr:false
if ($LASTEXITCODE) { throw 'build' }
dotnet format whitespace src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Engine/SimulationEngine.BattleResults.cs src/DeepSpaceSaga.Engine/SimulationEngine.CaptainFinale.cs src/DeepSpaceSaga.Engine/SimulationEngine.AuroraOpening.cs src/DeepSpaceSaga.Engine/SimulationEngine.CampaignIntro.cs
if ($LASTEXITCODE) { throw 'format' }
dotnet format whitespace tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Engine.Tests/Aurora/Ep0049Us0005Tk0001Tests.cs
if ($LASTEXITCODE) { throw 'format' }
foreach ($profile in @('false')) {
    $dir = Join-Path $r $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $p = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0049Us0005Tk0001Tests.TerminalLoss','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx') -RedirectStandardOutput "$dir/test.log" -RedirectStandardError "$dir/test.err"
    if (!$p.WaitForExit(300000)) { $p.Kill($true); throw 'timeout' }
    if ($p.ExitCode) { throw 'test' }
    [xml]$trx = Get-Content -LiteralPath "$dir/focused.trx" -Raw
    if ([int]$trx.TestRun.ResultSummary.Counters.passed -lt 1) { throw 'No passing tests' }
}
git diff --check
```

## Definition of Done

- **AC-01** Зафиксированный исход без победы при целых и при уничтоженных корпусах приводит к терминальному экрану. Недоступны старый доклад диспетчера, добыча для победителя, движение и спасение.
- **AC-02** Загрузка валидного предбоевого слота или новая игра начинают соответствующую сессию. Ошибка загрузки сохраняет экран. Повтор обработки исхода и перезапуск не дают свободного полёта.

- Вклад тикета проверен указанным тестом. Для совместных критериев целое проверяется по карте истории.
- Все шаги, границы файлов, контракт и инварианты соблюдены. Сборка и проверка формата прошли либо исходное падение выделено отдельно. Проверки, фактический diff и допущения отражены в Board.

## Self-containment check

Входы — `EP-0049-US-0001-TK-0003-captive-view`, `EP-0049-US-0002-TK-0004-map-goal`. Состав работы задан таблицей файлов, проверяемый результат — `Ep0049Us0005Tk0001Tests.TerminalLoss`. При расхождении поставленного контракта и плана сначала синхронизировать карточку с фактическим владельцем.

## Реализация

Терминальная квитанция ambushLost фиксирует конкретную засаду в контексте Aurora. Открытие и подтверждение итогов сохраняются. Demo использует прежнюю ветвь.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0005 по разделу Tests. [Реестр](../../Execution.md).
