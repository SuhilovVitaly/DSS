---
epic: EP-0049-aurora-sabotage
story: EP-0049-US-0001-android-captive
ticket: EP-0049-US-0001-TK-0002-interrogation
title: "Сценарный допрос выбранного андроида"
stage: implemented
approval_kind: delegated-planning
layer: content-data
depends_on: [EP-0049-US-0001-TK-0001-one-captive]
files_touched: 5
serves: [AC-01, AC-03]
created: 2026-12-12T08:43:25Z
revision: 1
---

# Сценарный допрос выбранного андроида

## Why

Гарантировать осмысленный выбор одного собеседника и обязательную передачу разведданных после победы. [История](../EP-0049-US-0001-android-captive.md).

## Decisions

- D-1 · «Любого одного из выживших. Все пилоты в этой засаде — андроиды, сцена учитывает выбор.» Записано при ревью 2026-12-12T08:43:25Z.

## Assumptions

A-1 · Тип «андроид» присваивается всей вражеской стороне только в этой засаде. Источник внешности — фактический пилот, у капсулы — донор из того же боя. Базовый путь раскрытия координат предоставляет EP-0048, окончательную цель задаёт US-0002.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/Scenarios/Aurora/Story/opening.json` | план EP-0048 для начала истории | На подтверждении закрытия победных результатов передать в допрос участника из OpeningPrisonerId. Использовать штатную привязку пленника EP-0050. Сохранить продолжение EP-0048 после раскрытия. |
| `src/DeepSpaceSaga.Client/Scenarios/Aurora/Dialogues/interrogation.json` | Планируемый файл или результат предшествующего тикета | Описать четыре хода про маяк, приманку, пилотов и координаты. Обновить локальную запись EP-0048 под уже зарегистрированным путём и ID, ручной запуск и отмену закрыть. |
| `src/DeepSpaceSaga.Client/Scenarios/Aurora/Locale/Russian.json` | локаль по схеме EP-0050 | Добавить подписи для вражеских пилотов как андроидов, лимита и четырёх реплик на русском. |
| `src/DeepSpaceSaga.Client/Scenarios/Aurora/Locale/English.json` | локаль по схеме EP-0050 | Сопоставить все ключи с английскими эквивалентами и тем же составом подстановок. |
| `tests/DeepSpaceSaga.Client.Tests/Aurora/Ep0049Us0001Tk0002Tests.cs` | Новый тест в DeepSpaceSaga.Client.Tests | `Ep0049Us0001Tk0002Tests.InterrogationContent` — Открыть каталог Aurora из рабочей поставки. Проверить достижимость reveal-outpost, обе локали и отсутствие обращения к соседнему сценарию. |

## Public API after the change

Предлагаемый контракт или граница изменения. Локальный JSON EP-0050, dialogues[].nodes[].speakerRole = Captain либо Prisoner, терминальный выбор reveal-outpost. Ключи Aurora.Captive.*.

## Implementation steps

1. На подтверждении закрытия победных результатов передать в допрос участника из OpeningPrisonerId. Использовать штатную привязку пленника EP-0050. Сохранить продолжение EP-0048 после раскрытия.
2. Описать четыре хода про маяк, приманку, пилотов и координаты. Обновить локальную запись EP-0048 под уже зарегистрированным путём и ID, ручной запуск и отмену закрыть.
3. Добавить подписи для вражеских пилотов как андроидов, лимита и четырёх реплик на русском.
4. Сопоставить все ключи с английскими эквивалентами и тем же составом подстановок.
5. Проверить `Ep0049Us0001Tk0002Tests.InterrogationContent` по случаям ниже.

## Out of scope

Баланс противника, другие бои, режим отладки и новое снаряжение. Изменения вне указанного слоя и таблицы исключены.

## Invariants

Ограничить новые правила сценарием aurora в рабочей сборке. Хранить состояние в Engine, не применять эффект повторно при доставке команды или загрузке. Проверять кандидата до замены мира (`DB/Documentation/01-Requirements/EngineRequirements.md:13–19,43–51,150–152`).

## Tests

План для `DeepSpaceSaga.Client.Tests` из корня DSS. Новый тест `Ep0049Us0001Tk0002Tests.InterrogationContent` — Открыть каталог Aurora из рабочей поставки. Проверить достижимость reveal-outpost, обе локали и отсутствие обращения к соседнему сценарию.

Запускать по завершении истории с внешним ограничением дерева каждого тестового процесса 300000 мс. При таймауте остановить дерево, записать ошибку. Проверить формат затронутых файлов C# в соответствующем проекте. Тесты и сборка при планировании не выполнялись.

```powershell
$r = 'D:/DeepSpaceSaga/artifacts/validation/ep-0049/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $r -ErrorAction Stop | Out-Null
$env:TEMP = $env:TMP = $env:DSS_VALIDATION_ROOT = $r
dotnet build tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -m:1 -nr:false
if ($LASTEXITCODE) { throw 'build' }
dotnet format whitespace tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Client.Tests/Aurora/Ep0049Us0001Tk0002Tests.cs
if ($LASTEXITCODE) { throw 'format' }
foreach ($profile in @('false')) {
    $dir = Join-Path $r $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $p = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0049Us0001Tk0002Tests.InterrogationContent','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx') -RedirectStandardOutput "$dir/test.log" -RedirectStandardError "$dir/test.err"
    if (!$p.WaitForExit(300000)) { $p.Kill($true); throw 'timeout' }
    if ($p.ExitCode) { throw 'test' }
    [xml]$trx = Get-Content -LiteralPath "$dir/focused.trx" -Raw
    if ([int]$trx.TestRun.ResultSummary.Counters.passed -lt 1) { throw 'No passing tests' }
}
git diff --check
```

## Definition of Done

- **AC-01** После победы при двух кандидатах доступны оба. При отсутствии отключённых дронов с пилотом доступна одна капсула. Поражение не создаёт кандидатов для допроса.
- **AC-03** В результатах и допросе совпадают имя, портрет и ID выбранного пилота. После последней реплики сохраняются конечные координаты аванпоста. Возобновление восстанавливает текущего собеседника и реплику.

- Вклад тикета проверен указанным тестом. Для совместных критериев целое проверяется по карте истории.
- Все шаги, границы файлов, контракт и инварианты соблюдены. Сборка и проверка формата прошли либо исходное падение выделено отдельно. Проверки, фактический diff и допущения отражены в Board.

## Self-containment check

Входы — `EP-0049-US-0001-TK-0001-one-captive`. Состав работы задан таблицей файлов, проверяемый результат — `Ep0049Us0001Tk0002Tests.InterrogationContent`. При расхождении поставленного контракта и плана сначала синхронизировать карточку с фактическим владельцем.

## Реализация

Сохранены исходные четыре шага и участник из графа EP-0048. Все тексты допроса и ограничения принадлежат Aurora.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0001 по разделу Tests. [Реестр](../../Execution.md).
