---
epic: EP-0049-aurora-sabotage
story: EP-0049-US-0002-navigator-report
ticket: EP-0049-US-0002-TK-0001-opening-view
title: "Отдельная проекция состояния вступления"
stage: implemented
approval_kind: delegated-planning
layer: contracts
depends_on: [EP-0049-US-0001-TK-0003-captive-view]
files_touched: 2
serves: [AC-02, AC-03]
created: 2026-12-12T08:43:25Z
revision: 1
---

# Отдельная проекция состояния вступления

## Why

Заменить в Aurora рекомендацию о покупке топлива обязательным докладом штурмана и единственной активной целью. [История](../EP-0049-US-0002-navigator-report.md).

## Decisions

- D-7 · «Сохранить допрос и координаты. Штурман сменит инженера в следующей реплике, а поиски продолжатся позже.» Исходный журнал EP-0049, повторно зафиксировано 2026-12-12T08:43:25Z.

## Assumptions

A-2 · Имя станции берётся из локализованного профиля EP-0048, должность Астрид меняется только в реплике. Информация о сроке диверсии скрыта до сцены.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Contracts/DemoCampaign.cs` | `src/DeepSpaceSaga.Contracts/DemoCampaign.cs:28` проекция Opening | Добавить необязательное свойство Aurora у DemoCampaignSnapshot, именованные фазы без изменения прежних enum. Не передавать скрытый таймер, секреты сцены или данные о будущем. |
| `tests/DeepSpaceSaga.Contracts.Tests/Aurora/Ep0049Us0002Tk0001Tests.cs` | Новый тест в DeepSpaceSaga.Contracts.Tests | `Ep0049Us0002Tk0001Tests.OpeningRoundtrip` — Прочитать старый JSON без Aurora и сериализовать report и course. Проверить null для скрытых полей и сохранность прежних числовых кодов. |

## Public API after the change

Предлагаемый контракт или граница изменения. Предлагается AuroraOpeningSnapshot(string Phase, string? StationId, string? CaptiveId, double? OutpostX, double? OutpostY, string? FrameId, bool Terminal) и AuroraOpeningSnapshot? DemoCampaignSnapshot.Aurora { get; init; }. Фазы captive, report, course, sabotage, rescued, defeated.

## Implementation steps

1. Добавить необязательное свойство Aurora у DemoCampaignSnapshot, именованные фазы без изменения прежних enum. Не передавать скрытый таймер, секреты сцены или данные о будущем.
2. Проверить `Ep0049Us0002Tk0001Tests.OpeningRoundtrip` по случаям ниже.

## Out of scope

Новые аварийные индикаторы, повреждение двигателя и продолжение поисков. Изменения вне указанного слоя и таблицы исключены.

## Invariants

Ограничить новые правила сценарием aurora в рабочей сборке. Хранить состояние в Engine, не применять эффект повторно при доставке команды или загрузке. Проверять кандидата до замены мира (`DB/Documentation/01-Requirements/EngineRequirements.md:13–19,43–51,150–152`).

## Tests

План для `DeepSpaceSaga.Contracts.Tests` из корня DSS. Новый тест `Ep0049Us0002Tk0001Tests.OpeningRoundtrip` — Прочитать старый JSON без Aurora и сериализовать report и course. Проверить null для скрытых полей и сохранность прежних числовых кодов.

Запускать по завершении истории с внешним ограничением дерева каждого тестового процесса 300000 мс. При таймауте остановить дерево, записать ошибку. Проверить формат затронутых файлов C# в соответствующем проекте. Тесты и сборка при планировании не выполнялись.

```powershell
$r = 'D:/DeepSpaceSaga/artifacts/validation/ep-0049/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $r -ErrorAction Stop | Out-Null
$env:TEMP = $env:TMP = $env:DSS_VALIDATION_ROOT = $r
dotnet build tests/DeepSpaceSaga.Contracts.Tests/DeepSpaceSaga.Contracts.Tests.csproj -m:1 -nr:false
if ($LASTEXITCODE) { throw 'build' }
dotnet format whitespace src/DeepSpaceSaga.Contracts/DeepSpaceSaga.Contracts.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Contracts/DemoCampaign.cs
if ($LASTEXITCODE) { throw 'format' }
dotnet format whitespace tests/DeepSpaceSaga.Contracts.Tests/DeepSpaceSaga.Contracts.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Contracts.Tests/Aurora/Ep0049Us0002Tk0001Tests.cs
if ($LASTEXITCODE) { throw 'format' }
foreach ($profile in @('false')) {
    $dir = Join-Path $r $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $p = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Contracts.Tests/DeepSpaceSaga.Contracts.Tests.csproj','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0049Us0002Tk0001Tests.OpeningRoundtrip','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx') -RedirectStandardOutput "$dir/test.log" -RedirectStandardError "$dir/test.err"
    if (!$p.WaitForExit(300000)) { $p.Kill($true); throw 'timeout' }
    if ($p.ExitCode) { throw 'test' }
    [xml]$trx = Get-Content -LiteralPath "$dir/focused.trx" -Raw
    if ([int]$trx.TestRun.ResultSummary.Counters.passed -lt 1) { throw 'No passing tests' }
}
git diff --check
```

## Definition of Done

- **AC-02** Закрытие доклада ставит карту на паузу с нулевым счётчиком. Единственная первоочередная цель и указатель ведут к станции SPC-0002. Координаты не создают нового объекта, рейса или призыва заправиться.
- **AC-03** Загрузка в докладе восстанавливает реплику, после закрытия сохраняет курс и цель без нового доклада. Старое Demo сохраняет собственную проверку доступности заправки.

- Вклад тикета проверен указанным тестом. Для совместных критериев целое проверяется по карте истории.
- Все шаги, границы файлов, контракт и инварианты соблюдены. Сборка и проверка формата прошли либо исходное падение выделено отдельно. Проверки, фактический diff и допущения отражены в Board.

## Self-containment check

Входы — `EP-0049-US-0001-TK-0003-captive-view`. Состав работы задан таблицей файлов, проверяемый результат — `Ep0049Us0002Tk0001Tests.OpeningRoundtrip`. При расхождении поставленного контракта и плана сначала синхронизировать карточку с фактическим владельцем.

## Реализация

Добавлено необязательное поле Aurora. Старые перечисления не менялись. Служебный таймер не публикуется.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0002 по разделу Tests. [Реестр](../../Execution.md).
