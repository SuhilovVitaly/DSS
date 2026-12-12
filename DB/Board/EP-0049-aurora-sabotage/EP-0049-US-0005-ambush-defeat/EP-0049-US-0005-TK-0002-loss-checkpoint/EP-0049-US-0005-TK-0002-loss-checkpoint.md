---
epic: EP-0049-aurora-sabotage
story: EP-0049-US-0005-ambush-defeat
ticket: EP-0049-US-0005-TK-0002-loss-checkpoint
title: "Оставить предбоевой снимок доступным"
stage: implemented
approval_kind: delegated-planning
layer: local-client
depends_on: [EP-0049-US-0005-TK-0001-terminal-state]
files_touched: 3
serves: [AC-02]
created: 2026-12-12T08:43:25Z
revision: 1
---

# Оставить предбоевой снимок доступным

## Why

Закрыть прежний путь к межстанционной кампании после неудачи в засаде. [История](../EP-0049-US-0005-ambush-defeat.md).

## Decisions

- D-6 · «Закончить прохождение с возможностью загрузки или новой игры.» Записано при ревью 2026-12-12T08:43:25Z.

## Assumptions

A-5 · Неуспешная команда входа в бой, закрытие программы и отсутствие завершённого результата не считаются проигрышем. Предбоевой checkpoint сохраняется до новой кампании или загрузки игроком.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.cs` | `src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.cs:390` закрепление диалоговой команды и публикация снимка | Для подтверждённой терминальной ветки не затирать предбоевую точку обычным автосохранением, включая отложенную запись. Завершить подтверждение без блокировки команды. |
| `src/DeepSpaceSaga.Engine.LocalClient/SaveSlotRepository.cs` | `src/DeepSpaceSaga.Engine.LocalClient/SaveSlotRepository.cs:13` выбор валидного слота по времени | При выборе Continue исключить терминальный исход Aurora даже с целым кораблём. Сохранить подбор предыдущего совместимого слота. |
| `tests/DeepSpaceSaga.Engine.Tests/Aurora/Ep0049Us0005Tk0002Tests.cs` | Новый тест в DeepSpaceSaga.Engine.Tests | `Ep0049Us0005Tk0002Tests.KeepPrebattle` — Запомнить байты checkpoint до боя, закончить непобедой, дождаться очереди и перезапустить. Сравнить исходную запись, загрузить до боя. При отсутствии подходящего слота вернуть отсутствие. |

## Public API after the change

Предлагаемый контракт или граница изменения. No API change. Отбор по Aurora.Terminal из проверенной сессии либо соответствующему терминальному узлу сохранения.

## Implementation steps

1. Для подтверждённой терминальной ветки не затирать предбоевую точку обычным автосохранением, включая отложенную запись. Завершить подтверждение без блокировки команды.
2. При выборе Continue исключить терминальный исход Aurora даже с целым кораблём. Сохранить подбор предыдущего совместимого слота.
3. Проверить `Ep0049Us0005Tk0002Tests.KeepPrebattle` по случаям ниже.

## Out of scope

Изменение правил победы, поражения других сценариев и создание отладочных исходов. Изменения вне указанного слоя и таблицы исключены.

## Invariants

Ограничить новые правила сценарием aurora в рабочей сборке. Хранить состояние в Engine, не применять эффект повторно при доставке команды или загрузке. Проверять кандидата до замены мира (`DB/Documentation/01-Requirements/EngineRequirements.md:13–19,43–51,150–152`).

## Tests

План для `DeepSpaceSaga.Engine.Tests` из корня DSS. Новый тест `Ep0049Us0005Tk0002Tests.KeepPrebattle` — Запомнить байты checkpoint до боя, закончить непобедой, дождаться очереди и перезапустить. Сравнить исходную запись, загрузить до боя. При отсутствии подходящего слота вернуть отсутствие.

Запускать по завершении истории с внешним ограничением дерева каждого тестового процесса 300000 мс. При таймауте остановить дерево, записать ошибку. Проверить формат затронутых файлов C# в соответствующем проекте. Тесты и сборка при планировании не выполнялись.

```powershell
$r = 'D:/DeepSpaceSaga/artifacts/validation/ep-0049/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $r -ErrorAction Stop | Out-Null
$env:TEMP = $env:TMP = $env:DSS_VALIDATION_ROOT = $r
dotnet build tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj -m:1 -nr:false
if ($LASTEXITCODE) { throw 'build' }
dotnet format whitespace src/DeepSpaceSaga.Engine.LocalClient/DeepSpaceSaga.Engine.LocalClient.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.cs src/DeepSpaceSaga.Engine.LocalClient/SaveSlotRepository.cs
if ($LASTEXITCODE) { throw 'format' }
dotnet format whitespace tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Engine.Tests/Aurora/Ep0049Us0005Tk0002Tests.cs
if ($LASTEXITCODE) { throw 'format' }
foreach ($profile in @('false')) {
    $dir = Join-Path $r $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $p = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0049Us0005Tk0002Tests.KeepPrebattle','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx') -RedirectStandardOutput "$dir/test.log" -RedirectStandardError "$dir/test.err"
    if (!$p.WaitForExit(300000)) { $p.Kill($true); throw 'timeout' }
    if ($p.ExitCode) { throw 'test' }
    [xml]$trx = Get-Content -LiteralPath "$dir/focused.trx" -Raw
    if ([int]$trx.TestRun.ResultSummary.Counters.passed -lt 1) { throw 'No passing tests' }
}
git diff --check
```

## Definition of Done

- **AC-02** Загрузка валидного предбоевого слота или новая игра начинают соответствующую сессию. Ошибка загрузки сохраняет экран. Повтор обработки исхода и перезапуск не дают свободного полёта.

- Вклад тикета проверен указанным тестом. Для совместных критериев целое проверяется по карте истории.
- Все шаги, границы файлов, контракт и инварианты соблюдены. Сборка и проверка формата прошли либо исходное падение выделено отдельно. Проверки, фактический diff и допущения отражены в Board.

## Self-containment check

Входы — `EP-0049-US-0005-TK-0001-terminal-state`. Состав работы задан таблицей файлов, проверяемый результат — `Ep0049Us0005Tk0002Tests.KeepPrebattle`. При расхождении поставленного контракта и плана сначала синхронизировать карточку с фактическим владельцем.

## Реализация

Под защитой очереди записи проверяется уже захваченный исход. Подтверждение итогов освобождает сессию, поиск Continue пропускает проигрыш при обеих схемах чтения.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0005 по разделу Tests. [Реестр](../../Execution.md).
