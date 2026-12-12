---
epic: EP-0049-aurora-sabotage
story: EP-0049-US-0004-captain-survives
ticket: EP-0049-US-0004-TK-0003-rescue-node
title: "Активировать штатную передачу после сцены"
stage: implemented
approval_kind: delegated-planning
layer: content-data
depends_on: [EP-0049-US-0004-TK-0002-rescue-load]
files_touched: 3
serves: [AC-01, AC-03]
created: 2026-12-12T08:43:25Z
revision: 1
---

# Активировать штатную передачу после сцены

## Why

После подтверждения последней реплики передать управление шаттлом в районе катастрофы без ложного поражения. [История](../EP-0049-US-0004-captain-survives.md).

## Decisions

- D-12 · «Сразу после взрыва. Капитан получает управление шаттлом и цель долететь до базы.» Исходный журнал EP-0049, повторно зафиксировано 2026-12-12T08:43:25Z.

## Assumptions

A-4 · Движок собирает кандидат целиком до единственной публикации. События боя и катастрофы имеют разные ключи. Новое судно имеет другой ObjectId, начальный курс и скорость определяются EP-0048. Отложенная цель остаётся в журнале.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/Scenarios/Aurora/Story/opening.json` | план EP-0048 для начала истории | Связать evacuationConfirmed с handOverShuttle. Узел rescued оставляет цель полёта и ручное управление, без повторного запуска сцены или начислений. |
| `tests/DeepSpaceSaga.Client.Tests/Aurora/Ep0049Us0004Tk0003Tests.cs` | Новый тест в DeepSpaceSaga.Client.Tests | `Ep0049Us0004Tk0003Tests.OneExit` — Валидировать один выход после escape в rescued. Повторное событие не создаёт новый узел, из поражения переход отсутствует. |
| `tests/DeepSpaceSaga.Client.Tests/Ep0048Us0004Tk0002PrologueTests.cs` | Существующий файл | Актуализирован конец ветви победы в проверке достижимости. |

Расширение до реализации. Актуализирован конец ветви победы в проверке достижимости..

## Public API after the change

Предлагаемый контракт или граница изменения. JSON TK-0002. Действие единственное, вход только от escape при подтверждённой победе и обязательном пленнике в сцене.

## Implementation steps

1. Связать evacuationConfirmed с handOverShuttle. Узел rescued оставляет цель полёта и ручное управление, без повторного запуска сцены или начислений.
2. Проверить `Ep0049Us0004Tk0003Tests.OneExit` по случаям ниже.

## Out of scope

Экономика после прибытия, назначение следующего экипажа, распространение спасения на прочие бои. Изменения вне указанного слоя и таблицы исключены.

## Invariants

Ограничить новые правила сценарием aurora в рабочей сборке. Хранить состояние в Engine, не применять эффект повторно при доставке команды или загрузке. Проверять кандидата до замены мира (`DB/Documentation/01-Requirements/EngineRequirements.md:13–19,43–51,150–152`).

## Tests

План для `DeepSpaceSaga.Client.Tests` из корня DSS. Новый тест `Ep0049Us0004Tk0003Tests.OneExit` — Валидировать один выход после escape в rescued. Повторное событие не создаёт новый узел, из поражения переход отсутствует.

Запускать по завершении истории с внешним ограничением дерева каждого тестового процесса 300000 мс. При таймауте остановить дерево, записать ошибку. Проверить формат затронутых файлов C# в соответствующем проекте. Тесты и сборка при планировании не выполнялись.

```powershell
$r = 'D:/DeepSpaceSaga/artifacts/validation/ep-0049/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $r -ErrorAction Stop | Out-Null
$env:TEMP = $env:TMP = $env:DSS_VALIDATION_ROOT = $r
dotnet build tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -m:1 -nr:false
if ($LASTEXITCODE) { throw 'build' }
dotnet format whitespace tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Client.Tests/Aurora/Ep0049Us0004Tk0003Tests.cs
if ($LASTEXITCODE) { throw 'format' }
foreach ($profile in @('false')) {
    $dir = Join-Path $r $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $p = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0049Us0004Tk0003Tests.OneExit','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx') -RedirectStandardOutput "$dir/test.log" -RedirectStandardError "$dir/test.err"
    if (!$p.WaitForExit(300000)) { $p.Kill($true); throw 'timeout' }
    if ($p.ExitCode) { throw 'test' }
    [xml]$trx = Get-Content -LiteralPath "$dir/focused.trx" -Raw
    if ([int]$trx.TestRun.ResultSummary.Counters.passed -lt 1) { throw 'No passing tests' }
}
git diff --check
```

## Definition of Done

- **AC-01** После escape ровно один новый корабль под управлением игрока в точке события, старый недоступен. Нет экрана поражения или нового доклада. Переносится прежний капитан, деньги равны нулю, остальные потери зарегистрированы однократно.
- **AC-03** Загрузка перед финальным выбором, после него и повтор команды не дублируют потери, запасы или корабль. Обычная гибель носителя не открывает спасение. В штатном контрольном полёте первый вход в зону наступает за 40 с на 100×, при отклонении носителя сохраняется достижимость.

- Вклад тикета проверен указанным тестом. Для совместных критериев целое проверяется по карте истории.
- Все шаги, границы файлов, контракт и инварианты соблюдены. Сборка и проверка формата прошли либо исходное падение выделено отдельно. Проверки, фактический diff и допущения отражены в Board.

## Self-containment check

Входы — `EP-0049-US-0004-TK-0002-rescue-load`. Состав работы задан таблицей файлов, проверяемый результат — `Ep0049Us0004Tk0003Tests.OneExit`. При расхождении поставленного контракта и плана сначала синхронизировать карточку с фактическим владельцем.

## Реализация

Из узла сцены доступен единственный терминальный переход в свободный полёт. Ветвь поражения до него не доходит.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0004 по разделу Tests. [Реестр](../../Execution.md).
