---
epic: EP-0047-rescue-shuttle
story: EP-0047-US-0001-solo-flight
ticket: EP-0047-US-0001-TK-0003-silhouette
title: "Силуэт шаттла на карте"
stage: implemented
approval_kind: delegated-planning
layer: client
depends_on: [EP-0047-US-0001-TK-0002-factory]
files_touched: 2
serves: [AC-03]
created: 2026-12-12T08:41:28Z
revision: 1
---

# Силуэт шаттла на карте

## Why

[Капитан управляет шаттлом один](../EP-0047-US-0001-solo-flight.md) · **AC-03**. Шаттл отличается от обычного маркера носителя видом сверху. Нос поворачивается вместе с курсом, масштаб и выбор цели остаются рабочими.

## Decisions

«Достаточно внешнего вида на карте и характеристик в интерфейсе корабля.» (запись UTC 2026-12-12T08:41:28Z).

## Assumptions

A-1. Профиль ship.rescue-shuttle, полный корпус 60, старт и предел 1000 м/с, поворот 12°/с, разгон 250 м/с². Настройка класса относится к балансу. Неподвижная цель строго впереди позволяет проверить Approach без разворота.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.cs` | `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.cs:1325` `DrawPlayerShipGlyph(canvas, sx, sy, state.Pose.Direction, r);` | Для текущего ShipId с ShipClassId ship.rescue-shuttle рисовать короткий корпус, парное остекление в носу и один двигатель, при малом радиусе оставить узнаваемый контур. |
| `tests/DeepSpaceSaga.Client.Tests/Ep0047Us0001Tk0003Tests.cs` | Новый тест | `GlyphTracksCourse` |

## Public API after the change

No API change

## Implementation steps

1. `UI/Screens/GameSession/GameSessionScreen.cs` — Для текущего ShipId с ShipClassId ship.rescue-shuttle рисовать короткий корпус, парное остекление в носу и один двигатель, при малом радиусе оставить узнаваемый контур. Сохранить исходные маркеры и зоны выбора других объектов.

## Out of scope

Сюжетная замена корабля и сохранение «После спасения» принадлежат EP-0049. Нового пункта старта нет. Изменения за пределами таблицы исключены.

## Invariants

Капитан и экипировка создаются до публикации мира. Один управляемый объект, капитан не дублируется, команды не требуют инженера. Сохранить правила движка [DB/Documentation/01-Requirements/EngineRequirements.md:13–19, 54–59](../../../../Documentation/01-Requirements/EngineRequirements.md).

## Tests

План · `DeepSpaceSaga.Client.Tests` · `Ep0047Us0001Tk0003Tests.GlyphTracksCourse`. Сравнить растровые кадры при 0° и 90° на двух масштабах и при повторном открытии демо. Проверить разницу масок маркеров, ориентацию носа и сохранность рамки выбора.

Из корня DSS. Каждый тестовый процесс ограничить 300000 мс с остановкой дерева. Сборка и форматирование относятся к указанному проекту и его зависимостям. Выполнять при реализации в рамках проверок истории.

```powershell
$r = 'D:/DeepSpaceSaga/artifacts/validation/ep-0047/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $r -ErrorAction Stop | Out-Null
$env:TEMP = $env:TMP = $env:DSS_VALIDATION_ROOT = $r
dotnet build tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -m:1 -nr:false
if ($LASTEXITCODE) { throw 'build' }
dotnet format whitespace src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.cs
if ($LASTEXITCODE) { throw 'format' }
dotnet format whitespace tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Client.Tests/Ep0047Us0001Tk0003Tests.cs
if ($LASTEXITCODE) { throw 'format' }
foreach ($profile in @('false')) {
    $dir = Join-Path $r $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $p = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0047Us0001Tk0003Tests.GlyphTracksCourse','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx') -RedirectStandardOutput "$dir/test.log" -RedirectStandardError "$dir/test.err"
    if (!$p.WaitForExit(300000)) { $p.Kill($true); throw 'timeout' }
    if ($p.ExitCode) { throw 'test' }
    [xml]$trx = Get-Content -LiteralPath "$dir/focused.trx" -Raw
    if ([int]$trx.TestRun.ResultSummary.Counters.passed -lt 1) { throw 'No passing tests' }
}
git diff --check
```

## Definition of Done

- Выполнены шаги только в пределах Code context. Соблюдены ограничения и заявленная граница API.
- AC-03 подтверждён указанным тестом с ненулевым числом проверок. Сборка и проверка формата проходят либо исходная ошибка записана отдельно.
- Для результата приложены фактические команды и наблюдения. Нет незаписанных допущений и скрытой работы.

## Self-containment check

Входом служит результат `EP-0047-US-0001-TK-0002-factory`. Граница изменения, ожидаемый результат и способ проверки приведены выше. Статус относится к плану. Реализация и приёмка не проводились.

## Реализация

Маркер привязан к актуальному классу и ID игрока. Отрисовка восстанавливает преобразование холста. При радиусе меньше шести пикселей остаётся контур. Проверки на поверхностях в памяти, нативная читаемость за оператором.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0001 по разделу Tests. [Реестр](../../Execution.md).
