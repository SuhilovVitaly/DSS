---
epic: EP-0049-aurora-sabotage
story: EP-0049-US-0002-navigator-report
ticket: EP-0049-US-0002-TK-0003-report-text
title: "Два языка доклада и однозначная цель"
stage: implemented
approval_kind: delegated-planning
layer: content-data
depends_on: [EP-0049-US-0002-TK-0002-report-state]
files_touched: 6
serves: [AC-01, AC-02]
created: 2026-12-12T08:43:25Z
revision: 1
---

# Два языка доклада и однозначная цель

## Why

Заменить в Aurora рекомендацию о покупке топлива обязательным докладом штурмана и единственной активной целью. [История](../EP-0049-US-0002-navigator-report.md).

## Decisions

- D-7 · «Сохранить допрос и координаты. Штурман сменит инженера в следующей реплике, а поиски продолжатся позже.» Исходный журнал EP-0049, повторно зафиксировано 2026-12-12T08:43:25Z.

## Assumptions

A-2 · Имя станции берётся из локализованного профиля EP-0048, должность Астрид меняется только в реплике. Информация о сроке диверсии скрыта до сцены.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/Scenarios/Aurora/Story/opening.json` | план EP-0048 для начала истории | Связать outpostRevealed и reportClosed из предыдущего тикета с Астрид и SPC-0002, заменить временное продолжение EP-0048. Сохранить безопасный узел ожидания course. |
| `src/DeepSpaceSaga.Client/Scenarios/Aurora/Dialogues/navigator.json` | Планируемый файл или результат предшествующего тикета | Описать одну обязательную реплику с должностью штурмана, объяснением боевого повреждения и названием ближайшей станции. Использовать зарегистрированную запись доклада EP-0048. |
| `src/DeepSpaceSaga.Client/Scenarios/Aurora/Locale/Russian.json` | локаль по схеме EP-0050 | Заполнить Aurora.Report.*, Aurora.Goal.* и подпись отложенной записи. |
| `src/DeepSpaceSaga.Client/Scenarios/Aurora/Locale/English.json` | локаль по схеме EP-0050 | Дать английские эквиваленты, идентичные ключи и переменные. |
| `tests/DeepSpaceSaga.Client.Tests/Aurora/Ep0049Us0002Tk0003Tests.cs` | Новый тест в DeepSpaceSaga.Client.Tests | `Ep0049Us0002Tk0003Tests.ReportLocale` — В обоих каталогах открыть узел через reveal-outpost, проверить имя и должность, одну кнопку и переход к course. Неверный stationId отвергается до публикации. |
| `tests/DeepSpaceSaga.Client.Tests/Ep0048Us0004Tk0002PrologueTests.cs` | Существующий файл | Сохранить регрессию проходимости графа при замене временного перехода. |

Расширение до реализации. Сохранить регрессию проходимости графа при замене временного перехода..

## Public API after the change

Предлагаемый контракт или граница изменения. Регистрация reportDamage и setRescueCourse из TK-0002. Идентификаторы участника CHR-PLAYER-ENGINEER и цели SPC-0002, ключи Aurora.Report.* и Aurora.Goal.*.

## Implementation steps

1. Связать outpostRevealed и reportClosed из предыдущего тикета с Астрид и SPC-0002, заменить временное продолжение EP-0048. Сохранить безопасный узел ожидания course.
2. Описать одну обязательную реплику с должностью штурмана, объяснением боевого повреждения и названием ближайшей станции. Использовать зарегистрированную запись доклада EP-0048.
3. Заполнить Aurora.Report.*, Aurora.Goal.* и подпись отложенной записи.
4. Дать английские эквиваленты, идентичные ключи и переменные.
5. Проверить `Ep0049Us0002Tk0003Tests.ReportLocale` по случаям ниже.

## Out of scope

Новые аварийные индикаторы, повреждение двигателя и продолжение поисков. Изменения вне указанного слоя и таблицы исключены.

## Invariants

Ограничить новые правила сценарием aurora в рабочей сборке. Хранить состояние в Engine, не применять эффект повторно при доставке команды или загрузке. Проверять кандидата до замены мира (`DB/Documentation/01-Requirements/EngineRequirements.md:13–19,43–51,150–152`).

## Tests

План для `DeepSpaceSaga.Client.Tests` из корня DSS. Новый тест `Ep0049Us0002Tk0003Tests.ReportLocale` — В обоих каталогах открыть узел через reveal-outpost, проверить имя и должность, одну кнопку и переход к course. Неверный stationId отвергается до публикации.

Запускать по завершении истории с внешним ограничением дерева каждого тестового процесса 300000 мс. При таймауте остановить дерево, записать ошибку. Проверить формат затронутых файлов C# в соответствующем проекте. Тесты и сборка при планировании не выполнялись.

```powershell
$r = 'D:/DeepSpaceSaga/artifacts/validation/ep-0049/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $r -ErrorAction Stop | Out-Null
$env:TEMP = $env:TMP = $env:DSS_VALIDATION_ROOT = $r
dotnet build tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -m:1 -nr:false
if ($LASTEXITCODE) { throw 'build' }
dotnet format whitespace tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Client.Tests/Aurora/Ep0049Us0002Tk0003Tests.cs
if ($LASTEXITCODE) { throw 'format' }
foreach ($profile in @('false')) {
    $dir = Join-Path $r $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $p = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0049Us0002Tk0003Tests.ReportLocale','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx') -RedirectStandardOutput "$dir/test.log" -RedirectStandardError "$dir/test.err"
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

- Вклад тикета проверен указанным тестом. Для совместных критериев целое проверяется по карте истории.
- Все шаги, границы файлов, контракт и инварианты соблюдены. Сборка и проверка формата прошли либо исходное падение выделено отдельно. Проверки, фактический diff и допущения отражены в Board.

## Self-containment check

Входы — `EP-0049-US-0002-TK-0002-report-state`. Состав работы задан таблицей файлов, проверяемый результат — `Ep0049Us0002Tk0003Tests.ReportLocale`. При расхождении поставленного контракта и плана сначала синхронизировать карточку с фактическим владельцем.

## Реализация

Назначение и штурман проверяются при чтении графа. Выбор доклада переводит в ожидание движения.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0002 по разделу Tests. [Реестр](../../Execution.md).
