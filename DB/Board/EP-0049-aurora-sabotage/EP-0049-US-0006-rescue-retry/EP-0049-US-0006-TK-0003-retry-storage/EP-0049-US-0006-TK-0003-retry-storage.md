---
epic: EP-0049-aurora-sabotage
story: EP-0049-US-0006-rescue-retry
ticket: EP-0049-US-0006-TK-0003-retry-storage
title: "Отдельная атомарная запись и чтение"
stage: implemented
approval_kind: delegated-planning
layer: local-client
depends_on: [EP-0049-US-0006-TK-0002-run-identity]
files_touched: 5
serves: [AC-01, AC-02, AC-03]
created: 2026-12-12T08:43:25Z
revision: 1
---

# Отдельная атомарная запись и чтение

## Why

Позволить повторить путь после исчерпания топлива без нового боя и допроса. [История](../EP-0049-US-0006-rescue-retry.md).

## Decisions

- D-5 · «При передаче шаттла сохранить отдельную точку «После спасения». По выбору игрока повторить полёт с неё.» Записано при ревью 2026-12-12T08:43:25Z.

## Assumptions

A-6 · Имя campaign-rescue, путь Checkpoints/<campaignRunId>/campaign-rescue.json внутри корня сохранений ветки. Открытие доступно из текущего спасённого мира, в том числе продолженного после перезапуска. EP-0051 маршрутизирует debug в DebugSaves/<scenarioId>/. Запись после спасения остаётся отдельной от штатной автозаписи закрытия сцены.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.cs` | `src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.cs:390` закрепление диалоговой команды и публикация снимка | Включить запись точки в обработку подтверждения escape под _checkpointGate до первого ввода. При сбое оставить неизменный кандидат и действующий предшествующий слот. Сериализовать повтор без второго применения команды. |
| `src/DeepSpaceSaga.Engine.LocalClient/SaveSlotNaming.cs` | `src/DeepSpaceSaga.Engine.LocalClient/SaveSlotNaming.cs:20` резервное имя обычного слота | Зарезервировать имя campaign-rescue. Строить путь только из валидного ключа запуска внутри доверенного корня данной ветки. |
| `src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.Rescue.cs` | Планируемый файл или результат предшествующего тикета | Сохранить через временный файл и проверку кандидата перед атомарной заменой. При совпадающей уже созданной точке переиспользовать. Не принимать debug в обычном корне. Реализовать открытие через отдельное соединение, отклонить несовместимость без закрытия исходного. |
| `src/DeepSpaceSaga.Engine.LocalClient/SaveSlotRepository.cs` | `src/DeepSpaceSaga.Engine.LocalClient/SaveSlotRepository.cs:13` выбор валидного слота по времени | Исключить служебные точки из обычного списка и выбора Continue. Сохранить изоляцию при отсутствии обычных слотов. |
| `tests/DeepSpaceSaga.Engine.Tests/Aurora/Ep0049Us0006Tk0003Tests.cs` | Новый тест в DeepSpaceSaga.Engine.Tests | `Ep0049Us0006Tk0003Tests.RescueRoundtrip` — Прервать до и после атомарной замены, возобновить операцию и загрузить checkpoint до и после перезапуска. Проверить байты отдельной точки после обычного autosave, чужой run и debug. В штатном корне нет записи отладки. |

## Public API after the change

Предлагаемый контракт или граница изменения. Реализовать TK-0001. Сначала campaign-rescue, затем штатная запись закрытия сцены. При сбое второго шага повтор использует уже созданную точку. Чтение через CreateFromSaveFile и MatchesRescueOrigin.

## Implementation steps

1. Включить запись точки в обработку подтверждения escape под _checkpointGate до первого ввода. При сбое оставить неизменный кандидат и действующий предшествующий слот. Сериализовать повтор без второго применения команды.
2. Зарезервировать имя campaign-rescue. Строить путь только из валидного ключа запуска внутри доверенного корня данной ветки.
3. Сохранить через временный файл и проверку кандидата перед атомарной заменой. При совпадающей уже созданной точке переиспользовать. Не принимать debug в обычном корне. Реализовать открытие через отдельное соединение, отклонить несовместимость без закрытия исходного.
4. Исключить служебные точки из обычного списка и выбора Continue. Сохранить изоляцию при отсутствии обычных слотов.
5. Проверить `Ep0049Us0006Tk0003Tests.RescueRoundtrip` по случаям ниже.

## Out of scope

Кнопки перехода к отладочным точкам, автоматический откат, новая выдача топлива в текущем мире. Изменения вне указанного слоя и таблицы исключены.

## Invariants

Ограничить новые правила сценарием aurora в рабочей сборке. Хранить состояние в Engine, не применять эффект повторно при доставке команды или загрузке. Проверять кандидата до замены мира (`DB/Documentation/01-Requirements/EngineRequirements.md:13–19,43–51,150–152`).

## Tests

План для `DeepSpaceSaga.Engine.Tests` из корня DSS. Новый тест `Ep0049Us0006Tk0003Tests.RescueRoundtrip` — Прервать до и после атомарной замены, возобновить операцию и загрузить checkpoint до и после перезапуска. Проверить байты отдельной точки после обычного autosave, чужой run и debug. В штатном корне нет записи отладки.

Запускать по завершении истории с внешним ограничением дерева каждого тестового процесса 300000 мс. При таймауте остановить дерево, записать ошибку. Проверить формат затронутых файлов C# в соответствующем проекте. Тесты и сборка при планировании не выполнялись.

```powershell
$r = 'D:/DeepSpaceSaga/artifacts/validation/ep-0049/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $r -ErrorAction Stop | Out-Null
$env:TEMP = $env:TMP = $env:DSS_VALIDATION_ROOT = $r
dotnet build tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj -m:1 -nr:false
if ($LASTEXITCODE) { throw 'build' }
dotnet format whitespace src/DeepSpaceSaga.Engine.LocalClient/DeepSpaceSaga.Engine.LocalClient.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.cs src/DeepSpaceSaga.Engine.LocalClient/SaveSlotNaming.cs src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.Rescue.cs src/DeepSpaceSaga.Engine.LocalClient/SaveSlotRepository.cs
if ($LASTEXITCODE) { throw 'format' }
dotnet format whitespace tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Engine.Tests/Aurora/Ep0049Us0006Tk0003Tests.cs
if ($LASTEXITCODE) { throw 'format' }
foreach ($profile in @('false')) {
    $dir = Join-Path $r $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $p = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0049Us0006Tk0003Tests.RescueRoundtrip','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx') -RedirectStandardOutput "$dir/test.log" -RedirectStandardError "$dir/test.err"
    if (!$p.WaitForExit(300000)) { $p.Kill($true); throw 'timeout' }
    if ($p.ExitCode) { throw 'test' }
    [xml]$trx = Get-Content -LiteralPath "$dir/focused.trx" -Raw
    if ([int]$trx.TestRun.ResultSummary.Counters.passed -lt 1) { throw 'No passing tests' }
}
git diff --check
```

## Definition of Done

- **AC-01** До первого приказа доступна проверенная запись на паузе с точным состоянием передачи. Ручной слот, быстрое сохранение и обычное «Продолжить» используют прежний механизм. Последующий полёт и повторная загрузка не меняют точку.
- **AC-02** После исчерпания топлива нет автоматического возврата. Явный выбор возвращает тот же мир, прежний курс, время, баланс, 125 кг топлива, 12 пайков и пустые контейнеры. Нет повторной сцены, потерь или наград.
- **AC-03** При сбое записи видны ошибка и повтор без повторной катастрофы. Повреждённый файл и чужая кампания не меняют мир. Отладка не читает и не перезаписывает обычную точку.

- Вклад тикета проверен указанным тестом. Для совместных критериев целое проверяется по карте истории.
- Все шаги, границы файлов, контракт и инварианты соблюдены. Сборка и проверка формата прошли либо исходное падение выделено отдельно. Проверки, фактический diff и допущения отражены в Board.

## Self-containment check

Входы — `EP-0049-US-0006-TK-0002-run-identity`. Состав работы задан таблицей файлов, проверяемый результат — `Ep0049Us0006Tk0003Tests.RescueRoundtrip`. При расхождении поставленного контракта и плана сначала синхронизировать карточку с фактическим владельцем.

## Реализация

Под общей очередью один неизменный снимок сначала проверяется через отдельный движок и атомарно публикуется в Rescue/<run>, затем пишется продолжение. Повтор и отказ проверяются до и после первой замены. Вход debug в обычный корень исключён.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0006 по разделу Tests. [Реестр](../../Execution.md).
