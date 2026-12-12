---
epic: EP-0047-rescue-shuttle
story: EP-0047-US-0001-solo-flight
ticket: EP-0047-US-0001-TK-0002-factory
title: "Сборка управляемого шаттла"
stage: implemented
approval_kind: delegated-planning
layer: engine
depends_on: [EP-0047-US-0001-TK-0001-hull]
files_touched: 3
serves: [AC-02]
created: 2026-12-12T08:41:28Z
revision: 1
---

# Сборка управляемого шаттла

## Why

[Капитан управляет шаттлом один](../EP-0047-US-0001-solo-flight.md) · **AC-02**. Контрольный старт с капитаном без помощников даёт линейное движение к цели после снятия паузы. Вторая команда изменяет курс. Повреждённый профиль отвергается до смены мира.

## Decisions

«Сразу после взрыва. Капитан получает управление шаттлом и цель долететь до базы.» (запись UTC 2026-12-12T08:41:28Z).

## Assumptions

A-1. Профиль ship.rescue-shuttle, полный корпус 60, старт и предел 1000 м/с, поворот 12°/с, разгон 250 м/с². Настройка класса относится к балансу. Неподвижная цель строго впереди позволяет проверить Approach без разворота.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.RescueShuttle.cs` | Новый файл | Создать фабрику и проверку конфигурации. |
| `src/DeepSpaceSaga.Engine/SimulationEngine.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.cs:1732` `return PlayerShipImage;` | Исключить картинку Тетрарха для класса шаттла. |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0047Us0001Tk0002Tests.cs` | Новый тест | `SoloCaptainFlies` |

## Public API after the change

Проект Engine — internal SpaceObjectData CreateRescueShuttle(string shipId, ShipCrewMemberData captain, double x, double y, double courseDegrees, long fuelKg) на SimulationEngine. Новый Permanent PlayerShip, известен, Linear, 1000 м/с, координаты мира, курс по часовой стрелке от севера. Фабрика не публикует мир и не меняет часы.

## Implementation steps

1. `SimulationEngine.RescueShuttle.cs` — Создать фабрику и проверку конфигурации. Сетка 2×3, x=0,1. Ряд y=0 мостик module.bridge.navigation.computer.basic и living.quarters.mk1 на два места. Ряд y=1 оставить под пару контейнеров US-0002. На (0,2) двигатель module.engine.rescue. Модули целые, On и Ready, без циклов, каждый занимает одну клетку.
2. `SimulationEngine.cs` — Исключить картинку Тетрарха для класса шаттла. При загрузке проверить единственность капитана, двигателя и точки владения. Не создавать крыло, сканер, оружие, сенсор или броню.

## Out of scope

Сюжетная замена корабля и сохранение «После спасения» принадлежат EP-0049. Нового пункта старта нет. Изменения за пределами таблицы исключены.

## Invariants

Капитан и экипировка создаются до публикации мира. Один управляемый объект, капитан не дублируется, команды не требуют инженера. Сохранить правила движка [DB/Documentation/01-Requirements/EngineRequirements.md:13–19, 54–59](../../../../Documentation/01-Requirements/EngineRequirements.md).

## Tests

План · `DeepSpaceSaga.Engine.Tests` · `Ep0047Us0001Tk0002Tests.SoloCaptainFlies`. В контрольном мире задать капитана с собственным CrewId, точку (0,0), 0°, 125 кг, станцию (0,−12000) и Speed0. После навигации и 1 с движения расстояние меньше на 1 км, ручной разворот меняет направление. Отклонить NaN, пустой ID, чужую роль, заправку <0 и >150.

Из корня DSS. Каждый тестовый процесс ограничить 300000 мс с остановкой дерева. Сборка и форматирование относятся к указанному проекту и его зависимостям. Выполнять при реализации в рамках проверок истории.

```powershell
$r = 'D:/DeepSpaceSaga/artifacts/validation/ep-0047/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $r -ErrorAction Stop | Out-Null
$env:TEMP = $env:TMP = $env:DSS_VALIDATION_ROOT = $r
dotnet build tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj -m:1 -nr:false
if ($LASTEXITCODE) { throw 'build' }
dotnet format whitespace src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Engine/SimulationEngine.RescueShuttle.cs src/DeepSpaceSaga.Engine/SimulationEngine.cs
if ($LASTEXITCODE) { throw 'format' }
dotnet format whitespace tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Engine.Tests/Ep0047Us0001Tk0002Tests.cs
if ($LASTEXITCODE) { throw 'format' }
foreach ($profile in @('false')) {
    $dir = Join-Path $r $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $p = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0047Us0001Tk0002Tests.SoloCaptainFlies','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx') -RedirectStandardOutput "$dir/test.log" -RedirectStandardError "$dir/test.err"
    if (!$p.WaitForExit(300000)) { $p.Kill($true); throw 'timeout' }
    if ($p.ExitCode) { throw 'test' }
    [xml]$trx = Get-Content -LiteralPath "$dir/focused.trx" -Raw
    if ([int]$trx.TestRun.ResultSummary.Counters.passed -lt 1) { throw 'No passing tests' }
}
git diff --check
```

## Definition of Done

- Выполнены шаги только в пределах Code context. Соблюдены ограничения и заявленная граница API.
- AC-02 подтверждён указанным тестом с ненулевым числом проверок. Сборка и проверка формата проходят либо исходная ошибка записана отдельно.
- Для результата приложены фактические команды и наблюдения. Нет незаписанных допущений и скрытой работы.

## Self-containment check

Входом служит результат `EP-0047-US-0001-TK-0001-hull`. Граница изменения, ожидаемый результат и способ проверки приведены выше. Статус относится к плану. Реализация и приёмка не проводились.

## Реализация

Создание корабля отделено от публикации. Роль капитана, профиль и расстановка проверяются до смены мира. Пара контейнеров добавляется в US-0002. Управление проходит через штатные команды.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0001 по разделу Tests. [Реестр](../../Execution.md).
