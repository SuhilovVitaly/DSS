---
epic: EP-0048-aurora-system
story: EP-0048-US-0002-scenario-continuity
ticket: EP-0048-US-0002-TK-0003-alternate
title: "Последовательная загрузка двух миров"
stage: implemented
approval_kind: delegated-planning
layer: local-client
depends_on: [EP-0048-US-0002-TK-0002-journal]
files_touched: 3
serves: [AC-01, AC-02, AC-03]
created: 2026-12-12T08:48:31Z
revision: 1
---

# Последовательная загрузка двух миров

## Why

[Свои цели и сохранения для каждого сценария](../EP-0048-US-0002-scenario-continuity.md). Сохранить старое демо и исключить цели к отсутствующим станциям.

## Decisions

D. «Сделать отдельный одностанционный сценарий по умолчанию, прежний оставить доступным для выбора.» Уточнение — «Пока только в рабочей сборке. Публичное демо сохранить без изменений.» Замер — «100×, максимальная скорость времени на карте.» Время записи решений см. в [журнале эпика](../../Documentation.md).

## Assumptions

A. Продолжить выбирает самый свежий обычный совместимый слот независимо от текущей настройки старта. В отсутствие межстанционной экономики показывать пустые списки.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.cs` | `src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.cs:60` · `public static LocalGameSessionConnection CreateFromSaveFile(` | Путь принятия файла |
| `src/DeepSpaceSaga.Engine.LocalClient/SaveSlotRepository.cs` | `src/DeepSpaceSaga.Engine.LocalClient/SaveSlotRepository.cs:13` · `public static SaveSlotInfo? GetLatestValidSlot(string saveDirectory, string? settingsPath = nul` | Пропуск несовместимого кандидата |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0048Us0002Tk0003AlternateTests.cs` | Новый набор DeepSpaceSaga.Engine.Tests | проверить ID, цели и число станций после каждого шага. Старый контракт и баланс сохраняются. |

## Public API after the change

No API change.

## Implementation steps

1. Создать слоты с разными владельцами, добавить старый и повреждённый слот.
2. Проверить выбор продолжения при изменении default, отказ без подмены и неизменность исходных файлов.

## Out of scope

Посадка, развитие компании и экономика после вступления.

## Invariants

Только профиль aurora рабочей сборки использует мир с единственной станцией и вступление без межстанционной экономики. Demo сохраняет прежние правила и пять станций. Требования к авторитету состояния, валидации до замены сессии и повторам команд заданы в `DB/Documentation/01-Requirements/EngineRequirements.md:13–19,44–51`.

## Tests

Проект `DeepSpaceSaga.Engine.Tests`, новый набор `Ep0048Us0002Tk0003AlternateTests`. Проверка `Ep0048Us0002Tk0003AlternateTests.VerifyAlternate` — проверить ID, цели и число станций после каждого шага. Старый контракт и баланс сохраняются.

План после реализации истории из корня DSS. Для долгих наборов запускать по одному методу, лимит процесса 300000 мс с остановкой дерева. Проверить состав TRX и охват всех заявленных случаев.

```powershell
$r = 'D:/DeepSpaceSaga/artifacts/validation/ep-0048/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $r -ErrorAction Stop | Out-Null
$env:TEMP = $env:TMP = $env:DSS_VALIDATION_ROOT = $r
dotnet build tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj -m:1 -nr:false
if ($LASTEXITCODE) { throw 'build' }
dotnet format whitespace src/DeepSpaceSaga.Engine.LocalClient/DeepSpaceSaga.Engine.LocalClient.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.cs src/DeepSpaceSaga.Engine.LocalClient/SaveSlotRepository.cs
if ($LASTEXITCODE) { throw 'format' }
dotnet format whitespace tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Engine.Tests/Ep0048Us0002Tk0003AlternateTests.cs
if ($LASTEXITCODE) { throw 'format' }
foreach ($profile in @('false')) {
    $dir = Join-Path $r $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $p = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0048Us0002Tk0003AlternateTests.','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx') -RedirectStandardOutput "$dir/test.log" -RedirectStandardError "$dir/test.err"
    if (!$p.WaitForExit(300000)) { $p.Kill($true); throw 'timeout' }
    if ($p.ExitCode) { throw 'test' }
    [xml]$trx = Get-Content -LiteralPath "$dir/focused.trx" -Raw
    if ([int]$trx.TestRun.ResultSummary.Counters.passed -lt 1) { throw 'No passing tests' }
}
git diff --check
```

## Definition of Done

- **AC-01.** A → B → A без перезапуска восстанавливает свои цели, станции, участников и ресурсы. Загрузка прежнего Save22 Demo сохраняет принятый заказ.
- **AC-02.** У «Авроры» нет рейсов, указателей к исключённым станциям, старого совета о заправке, рассылки и случайных засад. Аванпост не превращается в станцию.
- **AC-03.** Продолжить при повреждении свежего обычного слота выбирает предыдущий валидный. При отказе явной загрузки открытый мир остаётся доступным.

- Наблюдаемый вклад тикета подтверждён именованной проверкой выше. Смежные части тех же критериев сверены по карте истории при интеграции.
- Все шаги выполнены в пределах таблицы. Сборка, формат, целевой тест и diff проверены, исходные сбои выделены отдельно. Границы API и инварианты соблюдены, новых скрытых зависимостей нет.

## Self-containment check

Вход — EP-0048-US-0002-TK-0002-journal. Результат — последовательная загрузка двух миров. В таблице перечислены все разрешённые файлы, ожидаемый эффект указан в Tests. Статус относится только к плану.

## Реализация

Тест создаёт Save22 с пассажиром, обратные настройки старта и повреждённый новый слот. Существующий выбор проверяет кандидата целиком до применения.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0002 по разделу Tests. [Реестр](../../Execution.md).
