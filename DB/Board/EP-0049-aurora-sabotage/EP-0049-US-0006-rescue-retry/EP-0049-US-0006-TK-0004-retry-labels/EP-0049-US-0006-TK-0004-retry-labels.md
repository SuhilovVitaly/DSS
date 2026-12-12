---
epic: EP-0049-aurora-sabotage
story: EP-0049-US-0006-rescue-retry
ticket: EP-0049-US-0006-TK-0004-retry-labels
title: "Переводы ручного возврата"
stage: implemented
approval_kind: delegated-planning
layer: content-data
depends_on: [EP-0049-US-0006-TK-0003-retry-storage]
files_touched: 3
serves: [AC-02, AC-03]
created: 2026-12-12T08:43:25Z
revision: 1
---

# Переводы ручного возврата

## Why

Позволить повторить путь после исчерпания топлива без нового боя и допроса. [История](../EP-0049-US-0006-rescue-retry.md).

## Decisions

- D-5 · «При передаче шаттла сохранить отдельную точку «После спасения». По выбору игрока повторить полёт с неё.» Записано при ревью 2026-12-12T08:43:25Z.

## Assumptions

A-6 · Имя campaign-rescue, путь Checkpoints/<campaignRunId>/campaign-rescue.json внутри корня сохранений ветки. Открытие доступно из текущего спасённого мира, в том числе продолженного после перезапуска. EP-0051 маршрутизирует debug в DebugSaves/<scenarioId>/. Запись после спасения остаётся отдельной от штатной автозаписи закрытия сцены.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/Scenarios/Aurora/Locale/Russian.json` | локаль по схеме EP-0050 | Добавить Aurora.Retry.* для «После спасения», предупреждения о потере текущего полёта, ошибки, подтверждения и повтора записи. |
| `src/DeepSpaceSaga.Client/Scenarios/Aurora/Locale/English.json` | локаль по схеме EP-0050 | Добавить такие же ключи и аргументы, различать повтор записи и повтор полёта. |
| `tests/DeepSpaceSaga.Client.Tests/Aurora/Ep0049Us0006Tk0004Tests.cs` | Новый тест в DeepSpaceSaga.Client.Tests | `Ep0049Us0006Tk0004Tests.RetryLocale` — Сопоставить ключи и переменные, подтвердить наличие понятного предупреждения о возврате и отдельного объяснения потери тяги. |

## Public API after the change

Предлагаемый контракт или граница изменения. Ключи Aurora.Retry.Title, Confirm, Cancel, Failed, WriteAgain, NoThrust.

## Implementation steps

1. Добавить Aurora.Retry.* для «После спасения», предупреждения о потере текущего полёта, ошибки, подтверждения и повтора записи.
2. Добавить такие же ключи и аргументы, различать повтор записи и повтор полёта.
3. Проверить `Ep0049Us0006Tk0004Tests.RetryLocale` по случаям ниже.

## Out of scope

Кнопки перехода к отладочным точкам, автоматический откат, новая выдача топлива в текущем мире. Изменения вне указанного слоя и таблицы исключены.

## Invariants

Ограничить новые правила сценарием aurora в рабочей сборке. Хранить состояние в Engine, не применять эффект повторно при доставке команды или загрузке. Проверять кандидата до замены мира (`DB/Documentation/01-Requirements/EngineRequirements.md:13–19,43–51,150–152`).

## Tests

План для `DeepSpaceSaga.Client.Tests` из корня DSS. Новый тест `Ep0049Us0006Tk0004Tests.RetryLocale` — Сопоставить ключи и переменные, подтвердить наличие понятного предупреждения о возврате и отдельного объяснения потери тяги.

Запускать по завершении истории с внешним ограничением дерева каждого тестового процесса 300000 мс. При таймауте остановить дерево, записать ошибку. Проверить формат затронутых файлов C# в соответствующем проекте. Тесты и сборка при планировании не выполнялись.

```powershell
$r = 'D:/DeepSpaceSaga/artifacts/validation/ep-0049/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $r -ErrorAction Stop | Out-Null
$env:TEMP = $env:TMP = $env:DSS_VALIDATION_ROOT = $r
dotnet build tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -m:1 -nr:false
if ($LASTEXITCODE) { throw 'build' }
dotnet format whitespace tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Client.Tests/Aurora/Ep0049Us0006Tk0004Tests.cs
if ($LASTEXITCODE) { throw 'format' }
foreach ($profile in @('false')) {
    $dir = Join-Path $r $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $p = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0049Us0006Tk0004Tests.RetryLocale','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx') -RedirectStandardOutput "$dir/test.log" -RedirectStandardError "$dir/test.err"
    if (!$p.WaitForExit(300000)) { $p.Kill($true); throw 'timeout' }
    if ($p.ExitCode) { throw 'test' }
    [xml]$trx = Get-Content -LiteralPath "$dir/focused.trx" -Raw
    if ([int]$trx.TestRun.ResultSummary.Counters.passed -lt 1) { throw 'No passing tests' }
}
git diff --check
```

## Definition of Done

- **AC-02** После исчерпания топлива нет автоматического возврата. Явный выбор возвращает тот же мир, прежний курс, время, баланс, 125 кг топлива, 12 пайков и пустые контейнеры. Нет повторной сцены, потерь или наград.
- **AC-03** При сбое записи видны ошибка и повтор без повторной катастрофы. Повреждённый файл и чужая кампания не меняют мир. Отладка не читает и не перезаписывает обычную точку.

- Вклад тикета проверен указанным тестом. Для совместных критериев целое проверяется по карте истории.
- Все шаги, границы файлов, контракт и инварианты соблюдены. Сборка и проверка формата прошли либо исходное падение выделено отдельно. Проверки, фактический diff и допущения отражены в Board.

## Self-containment check

Входы — `EP-0049-US-0006-TK-0003-retry-storage`. Состав работы задан таблицей файлов, проверяемый результат — `Ep0049Us0006Tk0004Tests.RetryLocale`. При расхождении поставленного контракта и плана сначала синхронизировать карточку с фактическим владельцем.

## Реализация

Отдельные действия повтора записи и полёта, предупреждения о потере прогресса и отсутствии тяги, недоступность и ошибка чтения доступны в обеих локалях.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0006 по разделу Tests. [Реестр](../../Execution.md).
