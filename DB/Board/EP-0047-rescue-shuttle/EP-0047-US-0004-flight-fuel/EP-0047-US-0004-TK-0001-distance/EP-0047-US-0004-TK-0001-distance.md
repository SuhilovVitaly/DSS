---
epic: EP-0047-rescue-shuttle
story: EP-0047-US-0004-flight-fuel
ticket: EP-0047-US-0004-TK-0001-distance
title: "Фактическая длина пути с разгоном и поворотом"
stage: implemented
approval_kind: delegated-planning
layer: motion
depends_on: [EP-0047-US-0003-TK-0004-reserve-ui]
files_touched: 3
serves: [AC-01]
created: 2026-12-12T08:41:28Z
revision: 1
---

# Фактическая длина пути с разгоном и поворотом

## Why

[Расход топлива в свободном полёте и потеря тяги](../EP-0047-US-0004-flight-fuel.md) · **AC-01**. Прямая, дуга и разворот при одинаковой постоянной скорости расходуют одинаковый путь за один интервал. При торможении путь перестаёт расти в момент остановки.

## Decisions

«По пройденному пути, включая манёвры. Топлива хватает с запасом на прямой маршрут, при долгом отклонении можно остаться без тяги.» (запись UTC 2026-12-12T08:41:28Z).

## Assumptions

A-4. Шаттл с баком 150 кг имеет эффективность 10 км/кг. Отдельно хранится дробная израсходованная часть килограмма. При нулевом остатке корабль продолжает прямолинейный дрейф без тяги. Условие повтора полёта относится к EP-0049.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Motion/FlightPathLength.cs` | Новый файл | Рассчитать интеграл неотрицательной скалярной скорости на интервале постоянного управления. |
| `src/DeepSpaceSaga.Motion/HoldMotion.cs` | `src/DeepSpaceSaga.Motion/HoldMotion.cs:16` `double capMs = acceleration > 0 ? Math.Max(0, (state.MaxSpeedKmS!.Value - state.SpeedKmS) / acceleration) * 1000 :` | Выделить общие границы ускорения без изменения прежней позы. |
| `tests/DeepSpaceSaga.Motion.Tests/Ep0047Us0004Tk0001Tests.cs` | Новый тест | `IntegratesArcsAndStops` |

## Public API after the change

Проект — public static decimal FlightPathLength.Kilometres(ObjectMotionSnapshot state, long elapsedMs) от начала участка. Результат в км. Ошибка для отрицательного интервала и неконечных параметров.

## Implementation steps

1. `FlightPathLength.cs` — Рассчитать интеграл неотрицательной скалярной скорости на интервале постоянного управления. Разрезать на достижении предела или нуля. Для постоянной скорости на дуге использовать длину дуги, для стоянки ноль.
2. `HoldMotion.cs` — Выделить общие границы ускорения без изменения прежней позы. Входные секунды для формул получать из физических миллисекунд.

## Out of scope

Свободный полёт шаттла. Межстанционные резервы, автоматическое спасение и сценарный повтор полёта исключены. Изменения за пределами таблицы исключены.

## Invariants

Одинаковый путь даёт одинаковый остаток при разных скоростях времени, числе снимков и загрузках. Стоянка не расходует топливо. Сохранить правила движка [DB/Documentation/01-Requirements/EngineRequirements.md:21–38, 65–73](../../../../Documentation/01-Requirements/EngineRequirements.md).

## Tests

План · `DeepSpaceSaga.Motion.Tests` · `Ep0047Us0004Tk0001Tests.IntegratesArcsAndStops`. Ожидать 30 км за 30 с на 1 км/с по полному кругу 12°/с. Торможение 0,25 км/с² с 1 км/с за 10 с даёт 2 км, разгон от нуля до предела 1 за 10 с даёт 8 км. Разбиение участков даёт тот же результат.

Из корня DSS. Каждый тестовый процесс ограничить 300000 мс с остановкой дерева. Сборка и форматирование относятся к указанному проекту и его зависимостям. Выполнять при реализации в рамках проверок истории.

```powershell
$r = 'D:/DeepSpaceSaga/artifacts/validation/ep-0047/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $r -ErrorAction Stop | Out-Null
$env:TEMP = $env:TMP = $env:DSS_VALIDATION_ROOT = $r
dotnet build tests/DeepSpaceSaga.Motion.Tests/DeepSpaceSaga.Motion.Tests.csproj -m:1 -nr:false
if ($LASTEXITCODE) { throw 'build' }
dotnet format whitespace src/DeepSpaceSaga.Motion/DeepSpaceSaga.Motion.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Motion/FlightPathLength.cs src/DeepSpaceSaga.Motion/HoldMotion.cs
if ($LASTEXITCODE) { throw 'format' }
dotnet format whitespace tests/DeepSpaceSaga.Motion.Tests/DeepSpaceSaga.Motion.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Motion.Tests/Ep0047Us0004Tk0001Tests.cs
if ($LASTEXITCODE) { throw 'format' }
foreach ($profile in @('false')) {
    $dir = Join-Path $r $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $p = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Motion.Tests/DeepSpaceSaga.Motion.Tests.csproj','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0047Us0004Tk0001Tests.IntegratesArcsAndStops','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx') -RedirectStandardOutput "$dir/test.log" -RedirectStandardError "$dir/test.err"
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

Входом служит результат `EP-0047-US-0003-TK-0004-reserve-ui`. Граница изменения, ожидаемый результат и способ проверки приведены выше. Статус относится к плану. Реализация и приёмка не проводились.

## Реализация

Общая граница ускорения используется при расчёте позы и интеграла. Направление не влияет на длину пути.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0004 по разделу Tests. [Реестр](../../Execution.md).
