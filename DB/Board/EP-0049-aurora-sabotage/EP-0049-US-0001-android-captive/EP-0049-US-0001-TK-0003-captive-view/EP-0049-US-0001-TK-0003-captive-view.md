---
epic: EP-0049-aurora-sabotage
story: EP-0049-US-0001-android-captive
ticket: EP-0049-US-0001-TK-0003-captive-view
title: "Результаты и допрос показывают один выбор"
stage: implemented
approval_kind: delegated-planning
layer: client
depends_on: [EP-0049-US-0001-TK-0002-interrogation]
files_touched: 5
serves: [AC-01, AC-02, AC-03]
created: 2026-12-12T08:43:25Z
revision: 1
---

# Результаты и допрос показывают один выбор

## Why

Гарантировать осмысленный выбор одного собеседника и обязательную передачу разведданных после победы. [История](../EP-0049-US-0001-android-captive.md).

## Decisions

- D-1 · «Любого одного из выживших. Все пилоты в этой засаде — андроиды, сцена учитывает выбор.» Записано при ревью 2026-12-12T08:43:25Z.

## Assumptions

A-1 · Тип «андроид» присваивается всей вражеской стороне только в этой засаде. Источник внешности — фактический пилот, у капсулы — донор из того же боя. Базовый путь раскрытия координат предоставляет EP-0048, окончательную цель задаёт US-0002.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/BattleResultsScreen.cs` | `src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/BattleResultsScreen.cs:17` доступные пилоты в результатах | Для aurora и вступительного BattleId подписать кандидатов как андроидов. Показывать причину лимита, закрывать арест по подтверждению, сохранить доступ к остальной добыче. |
| `src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DialogueScreen.cs` | `src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DialogueScreen.cs:205` AddressedPrisoner связан с прежним ID допроса | Разрешить адресата по привязке текущего участника EP-0050. Применить один путь портрета для капсулы и отключённого дрона, очистить старую картинку при смене слота. |
| `tests/DeepSpaceSaga.Client.Tests/Aurora/Ep0049Us0001Tk0003Tests.cs` | Новый тест в DeepSpaceSaga.Client.Tests | `Ep0049Us0001Tk0003Tests.SameCaptive` — Второй пилот выбран вместо первого. Сопоставить показанные имя и asset в обоих окнах до и после загрузки на двух языках, а также случай капсулы. Прежний сценарий сохраняет свои подписи. |
| `src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/BattleResultsScreen.LootRows.cs` | Существующий файл | Отрисовка строк и освобождение портретов находятся в частях класса. |
| `src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/BattleResultsScreen.LootProgress.cs` | Существующий файл | Отрисовка строк и освобождение портретов находятся в частях класса. |

Расширение до реализации. Отрисовка строк и освобождение портретов находятся в частях класса..

## Public API after the change

Предлагаемый контракт или граница изменения. No API change. Чтение ParticipantId и LootPilotSnapshot.SourcePilotId из принятого состояния.

## Implementation steps

1. Для aurora и вступительного BattleId подписать кандидатов как андроидов. Показывать причину лимита, закрывать арест по подтверждению, сохранить доступ к остальной добыче.
2. Разрешить адресата по привязке текущего участника EP-0050. Применить один путь портрета для капсулы и отключённого дрона, очистить старую картинку при смене слота.
3. Проверить `Ep0049Us0001Tk0003Tests.SameCaptive` по случаям ниже.

## Out of scope

Баланс противника, другие бои, режим отладки и новое снаряжение. Изменения вне указанного слоя и таблицы исключены.

## Invariants

Ограничить новые правила сценарием aurora в рабочей сборке. Хранить состояние в Engine, не применять эффект повторно при доставке команды или загрузке. Проверять кандидата до замены мира (`DB/Documentation/01-Requirements/EngineRequirements.md:13–19,43–51,150–152`).

## Tests

План для `DeepSpaceSaga.Client.Tests` из корня DSS. Новый тест `Ep0049Us0001Tk0003Tests.SameCaptive` — Второй пилот выбран вместо первого. Сопоставить показанные имя и asset в обоих окнах до и после загрузки на двух языках, а также случай капсулы. Прежний сценарий сохраняет свои подписи.

Запускать по завершении истории с внешним ограничением дерева каждого тестового процесса 300000 мс. При таймауте остановить дерево, записать ошибку. Проверить формат затронутых файлов C# в соответствующем проекте. Тесты и сборка при планировании не выполнялись.

```powershell
$r = 'D:/DeepSpaceSaga/artifacts/validation/ep-0049/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $r -ErrorAction Stop | Out-Null
$env:TEMP = $env:TMP = $env:DSS_VALIDATION_ROOT = $r
dotnet build tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -m:1 -nr:false
if ($LASTEXITCODE) { throw 'build' }
dotnet format whitespace src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/BattleResultsScreen.cs src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DialogueScreen.cs
if ($LASTEXITCODE) { throw 'format' }
dotnet format whitespace tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Client.Tests/Aurora/Ep0049Us0001Tk0003Tests.cs
if ($LASTEXITCODE) { throw 'format' }
foreach ($profile in @('false')) {
    $dir = Join-Path $r $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $p = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0049Us0001Tk0003Tests.SameCaptive','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx') -RedirectStandardOutput "$dir/test.log" -RedirectStandardError "$dir/test.err"
    if (!$p.WaitForExit(300000)) { $p.Kill($true); throw 'timeout' }
    if ($p.ExitCode) { throw 'test' }
    [xml]$trx = Get-Content -LiteralPath "$dir/focused.trx" -Raw
    if ([int]$trx.TestRun.ResultSummary.Counters.passed -lt 1) { throw 'No passing tests' }
}
git diff --check
```

## Definition of Done

- **AC-01** После победы при двух кандидатах доступны оба. При отсутствии отключённых дронов с пилотом доступна одна капсула. Поражение не создаёт кандидатов для допроса.
- **AC-02** До подтверждения ареста нельзя выйти даже с отказом от добычи. При выборе второго кандидата занят ровно один слот. Повтор команды, попытка ареста первого и загрузка не дают второго пленного.
- **AC-03** В результатах и допросе совпадают имя, портрет и ID выбранного пилота. После последней реплики сохраняются конечные координаты аванпоста. Возобновление восстанавливает текущего собеседника и реплику.

- Вклад тикета проверен указанным тестом. Для совместных критериев целое проверяется по карте истории.
- Все шаги, границы файлов, контракт и инварианты соблюдены. Сборка и проверка формата прошли либо исходное падение выделено отдельно. Проверки, фактический diff и допущения отражены в Board.

## Self-containment check

Входы — `EP-0049-US-0001-TK-0002-interrogation`. Состав работы задан таблицей файлов, проверяемый результат — `Ep0049Us0001Tk0003Tests.SameCaptive`. При расхождении поставленного контракта и плана сначала синхронизировать карточку с фактическим владельцем.

## Реализация

Капсула и пилот используют PrisonerPortraits и подтверждённый источник. Кэш очищается при выходе. Причина лимита локализуется у строки.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0001 по разделу Tests. [Реестр](../../Execution.md).
