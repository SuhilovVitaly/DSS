---
epic: EP-0047-rescue-shuttle
story: EP-0047-US-0003-emergency-rations
ticket: EP-0047-US-0003-TK-0001-supplies
title: "Показатели автономного полёта в снимке"
stage: implemented
approval_kind: delegated-planning
layer: contracts
depends_on: [EP-0047-US-0002-TK-0004-summary]
files_touched: 2
serves: [AC-01]
created: 2026-12-12T08:41:28Z
revision: 1
---

# Показатели автономного полёта в снимке

## Why

[Аварийное питание без потери грузового места](../EP-0047-US-0003-emergency-rations.md) · **AC-01**. Старый пакет без данных шаттла читается без дополнительных запасов. Новый пакет передаёт значения за один момент времени, связанные с конкретным кораблём.

## Decisions

«12 пайков в отдельном аварийном запасе. Оба грузовых контейнера полностью свободны, потребуется новое правило хранения.» (запись UTC 2026-12-12T08:41:28Z).

## Assumptions

A-3. Аварийную укладку расходовать до обычных пайков, чтобы не продавать и не оценивать её как торговый груз. Календарная граница 12 часов общая для мира. В рейсе проверять границы интервала (начало, конец].

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Contracts/AuthoritativeSnapshot.cs` | `src/DeepSpaceSaga.Contracts/AuthoritativeSnapshot.cs:11` `public sealed record AuthoritativeSnapshot(` | Добавить необязательную init-проекцию RescueShuttle и неизменяемый record в том же пространстве имён без сдвига прежних аргументов. |
| `tests/DeepSpaceSaga.Contracts.Tests/Ep0047Us0003Tk0001Tests.cs` | Новый тест | `ReadsOptionalShuttle` |

## Public API after the change

Проект — RescueShuttleSnapshot(string ShipId, int EmergencyRations, decimal FuelKg, decimal RangeKm, bool HasThrust). AuthoritativeSnapshot.RescueShuttle типа RescueShuttleSnapshot?, по умолчанию null.

## Implementation steps

1. `AuthoritativeSnapshot.cs` — Добавить необязательную init-проекцию RescueShuttle и неизменяемый record в том же пространстве имён без сдвига прежних аргументов.

## Out of scope

Без пополнения аварийной укладки, смерти от голода и изменения тарифов. Изменения за пределами таблицы исключены.

## Invariants

Запас нельзя продать, выгрузить или превратить в товар. В расчёте места и питания один человек учитывается один раз. Сохранить правила движка [DB/Documentation/01-Requirements/EngineRequirements.md:21–38, 82–86](../../../../Documentation/01-Requirements/EngineRequirements.md).

## Tests

План · `DeepSpaceSaga.Contracts.Tests` · `Ep0047Us0003Tk0001Tests.ReadsOptionalShuttle`. Проверить round-trip с 12 пайками и дробными 124,75 кг, 1247,5 км. При отсутствии поля ожидать null.

Из корня DSS. Каждый тестовый процесс ограничить 300000 мс с остановкой дерева. Сборка и форматирование относятся к указанному проекту и его зависимостям. Выполнять при реализации в рамках проверок истории.

```powershell
$r = 'D:/DeepSpaceSaga/artifacts/validation/ep-0047/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $r -ErrorAction Stop | Out-Null
$env:TEMP = $env:TMP = $env:DSS_VALIDATION_ROOT = $r
dotnet build tests/DeepSpaceSaga.Contracts.Tests/DeepSpaceSaga.Contracts.Tests.csproj -m:1 -nr:false
if ($LASTEXITCODE) { throw 'build' }
dotnet format whitespace src/DeepSpaceSaga.Contracts/DeepSpaceSaga.Contracts.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Contracts/AuthoritativeSnapshot.cs
if ($LASTEXITCODE) { throw 'format' }
dotnet format whitespace tests/DeepSpaceSaga.Contracts.Tests/DeepSpaceSaga.Contracts.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Contracts.Tests/Ep0047Us0003Tk0001Tests.cs
if ($LASTEXITCODE) { throw 'format' }
foreach ($profile in @('false')) {
    $dir = Join-Path $r $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $p = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Contracts.Tests/DeepSpaceSaga.Contracts.Tests.csproj','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0047Us0003Tk0001Tests.ReadsOptionalShuttle','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx') -RedirectStandardOutput "$dir/test.log" -RedirectStandardError "$dir/test.err"
    if (!$p.WaitForExit(300000)) { $p.Kill($true); throw 'timeout' }
    if ($p.ExitCode) { throw 'test' }
    [xml]$trx = Get-Content -LiteralPath "$dir/focused.trx" -Raw
    if ([int]$trx.TestRun.ResultSummary.Counters.passed -lt 1) { throw 'No passing tests' }
}
git diff --check
```

## Definition of Done

- Выполнены шаги только в пределах Code context. Соблюдены ограничения и заявленная граница API.
- AC-01 подтверждён указанным тестом с ненулевым числом проверок. Сборка и проверка формата проходят либо исходная ошибка записана отдельно.
- Для результата приложены фактические команды и наблюдения. Нет незаписанных допущений и скрытой работы.

## Self-containment check

Входом служит результат `EP-0047-US-0002-TK-0004-summary`. Граница изменения, ожидаемый результат и способ проверки приведены выше. Статус относится к плану. Реализация и приёмка не проводились.

## Реализация

Добавлено необязательное свойство без изменения позиционного конструктора. Тест покрывает отсутствие раздела и точные десятичные значения.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0003 по разделу Tests. [Реестр](../../Execution.md).
