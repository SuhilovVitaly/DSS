---
epic: EP-0049-aurora-sabotage
story: EP-0049-US-0005-ambush-defeat
ticket: EP-0049-US-0005-TK-0003-loss-node
title: "Описать завершение сценария"
stage: implemented
approval_kind: delegated-planning
layer: content-data
depends_on: [EP-0049-US-0005-TK-0002-loss-checkpoint]
files_touched: 4
serves: [AC-01]
created: 2026-12-12T08:43:25Z
revision: 1
---

# Описать завершение сценария

## Why

Закрыть прежний путь к межстанционной кампании после неудачи в засаде. [История](../EP-0049-US-0005-ambush-defeat.md).

## Decisions

- D-6 · «Закончить прохождение с возможностью загрузки или новой игры.» Записано при ревью 2026-12-12T08:43:25Z.

## Assumptions

A-5 · Неуспешная команда входа в бой, закрытие программы и отсутствие завершённого результата не считаются проигрышем. Предбоевой checkpoint сохраняется до новой кампании или загрузки игроком.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/Scenarios/Aurora/Story/opening.json` | план EP-0048 для начала истории | На ambushLost исполнить endAmbush и остановить ветку без связи с rescued. |
| `src/DeepSpaceSaga.Client/Scenarios/Aurora/Locale/Russian.json` | локаль по схеме EP-0050 | Добавить нейтральную причину завершения Aurora.Defeat без утверждения гибели уцелевшего корабля. |
| `src/DeepSpaceSaga.Client/Scenarios/Aurora/Locale/English.json` | локаль по схеме EP-0050 | Сохранить смысл причины и доступных действий. |
| `tests/DeepSpaceSaga.Client.Tests/Aurora/Ep0049Us0005Tk0003Tests.cs` | Новый тест в DeepSpaceSaga.Client.Tests | `Ep0049Us0005Tk0003Tests.LossBranch` — Для обеих локалей выбрать ветку непобеды. Из неё недостижимы допрос, серия кадров и получение шаттла. |

## Public API after the change

Предлагаемый контракт или граница изменения. JSON TK-0001. Текст Aurora.Defeat в локалях сценария.

## Implementation steps

1. На ambushLost исполнить endAmbush и остановить ветку без связи с rescued.
2. Добавить нейтральную причину завершения Aurora.Defeat без утверждения гибели уцелевшего корабля.
3. Сохранить смысл причины и доступных действий.
4. Проверить `Ep0049Us0005Tk0003Tests.LossBranch` по случаям ниже.

## Out of scope

Изменение правил победы, поражения других сценариев и создание отладочных исходов. Изменения вне указанного слоя и таблицы исключены.

## Invariants

Ограничить новые правила сценарием aurora в рабочей сборке. Хранить состояние в Engine, не применять эффект повторно при доставке команды или загрузке. Проверять кандидата до замены мира (`DB/Documentation/01-Requirements/EngineRequirements.md:13–19,43–51,150–152`).

## Tests

План для `DeepSpaceSaga.Client.Tests` из корня DSS. Новый тест `Ep0049Us0005Tk0003Tests.LossBranch` — Для обеих локалей выбрать ветку непобеды. Из неё недостижимы допрос, серия кадров и получение шаттла.

Запускать по завершении истории с внешним ограничением дерева каждого тестового процесса 300000 мс. При таймауте остановить дерево, записать ошибку. Проверить формат затронутых файлов C# в соответствующем проекте. Тесты и сборка при планировании не выполнялись.

```powershell
$r = 'D:/DeepSpaceSaga/artifacts/validation/ep-0049/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $r -ErrorAction Stop | Out-Null
$env:TEMP = $env:TMP = $env:DSS_VALIDATION_ROOT = $r
dotnet build tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -m:1 -nr:false
if ($LASTEXITCODE) { throw 'build' }
dotnet format whitespace tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Client.Tests/Aurora/Ep0049Us0005Tk0003Tests.cs
if ($LASTEXITCODE) { throw 'format' }
foreach ($profile in @('false')) {
    $dir = Join-Path $r $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $p = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0049Us0005Tk0003Tests.LossBranch','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx') -RedirectStandardOutput "$dir/test.log" -RedirectStandardError "$dir/test.err"
    if (!$p.WaitForExit(300000)) { $p.Kill($true); throw 'timeout' }
    if ($p.ExitCode) { throw 'test' }
    [xml]$trx = Get-Content -LiteralPath "$dir/focused.trx" -Raw
    if ([int]$trx.TestRun.ResultSummary.Counters.passed -lt 1) { throw 'No passing tests' }
}
git diff --check
```

## Definition of Done

- **AC-01** Зафиксированный исход без победы при целых и при уничтоженных корпусах приводит к терминальному экрану. Недоступны старый доклад диспетчера, добыча для победителя, движение и спасение.

- Вклад тикета проверен указанным тестом. Для совместных критериев целое проверяется по карте истории.
- Все шаги, границы файлов, контракт и инварианты соблюдены. Сборка и проверка формата прошли либо исходное падение выделено отдельно. Проверки, фактический diff и допущения отражены в Board.

## Self-containment check

Входы — `EP-0049-US-0005-TK-0002-loss-checkpoint`. Состав работы задан таблицей файлов, проверяемый результат — `Ep0049Us0005Tk0003Tests.LossBranch`. При расхождении поставленного контракта и плана сначала синхронизировать карточку с фактическим владельцем.

## Реализация

Терминальный обработчик внешнего события не имеет выходов. Причина на двух языках применима к обоим состояниям корпуса.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0005 по разделу Tests. [Реестр](../../Execution.md).
