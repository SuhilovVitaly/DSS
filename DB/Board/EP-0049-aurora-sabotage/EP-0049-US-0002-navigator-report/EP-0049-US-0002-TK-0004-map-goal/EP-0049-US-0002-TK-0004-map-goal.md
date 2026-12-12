---
epic: EP-0049-aurora-sabotage
story: EP-0049-US-0002-navigator-report
ticket: EP-0049-US-0002-TK-0004-map-goal
title: "Карта и журнал согласованы со штурманом"
stage: implemented
approval_kind: delegated-planning
layer: client
depends_on: [EP-0049-US-0002-TK-0003-report-text]
files_touched: 5
serves: [AC-01, AC-02, AC-03]
created: 2026-12-12T08:43:25Z
revision: 1
---

# Карта и журнал согласованы со штурманом

## Why

Заменить в Aurora рекомендацию о покупке топлива обязательным докладом штурмана и единственной активной целью. [История](../EP-0049-US-0002-navigator-report.md).

## Decisions

- D-11 · «Достаточно реплики штурмана и новой цели в журнале.» Исходный журнал EP-0049, повторно зафиксировано 2026-12-12T08:43:25Z.

## Assumptions

A-2 · Имя станции берётся из локализованного профиля EP-0048, должность Астрид меняется только в реплике. Информация о сроке диверсии скрыта до сцены.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.MapView.cs` | `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.MapView.cs:493` подписи аванпоста и заправки | Из проекции Aurora рисовать ровно одну цель станции, не дублировать её среди обычных маркеров. Убрать для неё прежний текст заправки. |
| `src/DeepSpaceSaga.Client/UI/Screens/Contracts/ContractsScreen.cs` | `src/DeepSpaceSaga.Client/UI/Screens/Contracts/ContractsScreen.cs:152` вывод цели через OpeningJournal | Показать курс к станции главным, поиски пилотов отложенными, координаты доступными как сведения. Смена слота сбрасывает вид. |
| `src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DialogueScreen.cs` | `src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DialogueScreen.cs:205` AddressedPrisoner связан с прежним ID допроса | Показывать полученные имя и локальную сюжетную должность без изменения роли члена экипажа. |
| `tests/DeepSpaceSaga.Client.Tests/Aurora/Ep0049Us0002Tk0004Tests.cs` | Новый тест в DeepSpaceSaga.Client.Tests | `Ep0049Us0002Tk0004Tests.PausedMap` — Сверить экран доклада и карту вне/внутри границ видимости станции, журнал после загрузки, переключение на Demo. В обеих локалях нет прежней заправки в Aurora. |
| `src/DeepSpaceSaga.Engine/Content/ScenarioResources.cs` | Существующий файл | Сверить ключи дополнительных подписей при загрузке. |

Расширение до реализации. Сверить ключи дополнительных подписей при загрузке..

## Public API after the change

Предлагаемый контракт или граница изменения. No API change. Читать DemoCampaignSnapshot.Aurora и локальный набор Aurora.Report.*, Aurora.Goal.*.

## Implementation steps

1. Из проекции Aurora рисовать ровно одну цель станции, не дублировать её среди обычных маркеров. Убрать для неё прежний текст заправки.
2. Показать курс к станции главным, поиски пилотов отложенными, координаты доступными как сведения. Смена слота сбрасывает вид.
3. Показывать полученные имя и локальную сюжетную должность без изменения роли члена экипажа.
4. Проверить `Ep0049Us0002Tk0004Tests.PausedMap` по случаям ниже.

## Out of scope

Новые аварийные индикаторы, повреждение двигателя и продолжение поисков. Изменения вне указанного слоя и таблицы исключены.

## Invariants

Ограничить новые правила сценарием aurora в рабочей сборке. Хранить состояние в Engine, не применять эффект повторно при доставке команды или загрузке. Проверять кандидата до замены мира (`DB/Documentation/01-Requirements/EngineRequirements.md:13–19,43–51,150–152`).

## Tests

План для `DeepSpaceSaga.Client.Tests` из корня DSS. Новый тест `Ep0049Us0002Tk0004Tests.PausedMap` — Сверить экран доклада и карту вне/внутри границ видимости станции, журнал после загрузки, переключение на Demo. В обеих локалях нет прежней заправки в Aurora.

Запускать по завершении истории с внешним ограничением дерева каждого тестового процесса 300000 мс. При таймауте остановить дерево, записать ошибку. Проверить формат затронутых файлов C# в соответствующем проекте. Тесты и сборка при планировании не выполнялись.

```powershell
$r = 'D:/DeepSpaceSaga/artifacts/validation/ep-0049/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $r -ErrorAction Stop | Out-Null
$env:TEMP = $env:TMP = $env:DSS_VALIDATION_ROOT = $r
dotnet build tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -m:1 -nr:false
if ($LASTEXITCODE) { throw 'build' }
dotnet format whitespace src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.MapView.cs src/DeepSpaceSaga.Client/UI/Screens/Contracts/ContractsScreen.cs src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DialogueScreen.cs
if ($LASTEXITCODE) { throw 'format' }
dotnet format whitespace tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Client.Tests/Aurora/Ep0049Us0002Tk0004Tests.cs
if ($LASTEXITCODE) { throw 'format' }
foreach ($profile in @('false')) {
    $dir = Join-Path $r $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $p = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0049Us0002Tk0004Tests.PausedMap','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx') -RedirectStandardOutput "$dir/test.log" -RedirectStandardError "$dir/test.err"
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

Входы — `EP-0049-US-0002-TK-0003-report-text`. Состав работы задан таблицей файлов, проверяемый результат — `Ep0049Us0002Tk0004Tests.PausedMap`. При расхождении поставленного контракта и плана сначала синхронизировать карточку с фактическим владельцем.

## Реализация

Журнал ставит станцию первой и сохраняет координаты. Использованы штатная должность штурмана и маркер EP-0048. Новые ключи входят в проверку установки.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0002 по разделу Tests. [Реестр](../../Execution.md).
