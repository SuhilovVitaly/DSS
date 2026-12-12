---
epic: EP-0047-rescue-shuttle
story: EP-0047-US-0002-shuttle-capacity
ticket: EP-0047-US-0002-TK-0002-capacity
title: "Раздельный учёт массы и двух кресел"
stage: implemented
approval_kind: delegated-planning
layer: engine
depends_on: [EP-0047-US-0002-TK-0001-holds]
files_touched: 5
serves: [AC-02]
created: 2026-12-12T08:41:28Z
revision: 1
---

# Раздельный учёт массы и двух кресел

## Why

[Одно пассажирское место и два контейнера по 500 кг](../EP-0047-US-0002-shuttle-capacity.md) · **AC-02**. Пустой шаттл принимает одного пассажира и отклоняет второго. Каждый трюм допускает 500 кг, загрузка 501 кг в один или 1001 кг в сумме отвергается. После выгрузки 100 кг из первого и загрузки слота остаются 400 и 500 кг, свободно 100 кг.

## Decisions

«это все. выполняй. разве что измени грузоподъемность шатла на 1 тонну двумя контейнерами по 500 кг» (запись UTC 2026-12-12T08:41:28Z).

## Assumptions

A-2. Кресла используют существующий счётчик мест. Готовность к посадке проверяется независимо от физической вместимости. Контейнеры rescue-a и rescue-b имеют свои ID, заправка не занимает их объём.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.RescueShuttle.cs` | Проектируется в EP-0047-US-0001-TK-0002-factory | На (0,1) и (1,1) разместить пустые module.container.rescue с разными ID rescue-a, rescue-b. |
| `src/DeepSpaceSaga.Engine/SimulationEngine.PassengerCapacity.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.PassengerCapacity.cs:38` `if (ship is null &#124;&#124; ship.IsDestroyed &#124;&#124; ship.ShipClassId is null &#124;&#124; !_registry.ShipClasses.Contains(ship.ShipClassId) &#124;&#124;` | Обеспечить расчёт кресел шаттла независимо от наличия каталога демо. |
| `src/DeepSpaceSaga.Engine/SimulationEngine.Carrier.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.Carrier.cs:122` `private CabinReservationSnapshot BuildCabinReservationProjection(SpaceObjectRuntime ship, DemoCampaignData? state = null)` | Сохранить общий расчёт по двум местам, включая уже занятого пассажира и резерв. |
| `src/DeepSpaceSaga.Engine/SimulationEngine.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.cs:2838` `long addedMassKg = checked(qty * itemType.UnitMassKg);` | Подключить валидацию при создании и восстановлении. |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0047Us0002Tk0002Tests.cs` | Новый тест | `RoundTripsIndependentHolds` |

## Public API after the change

No API change

## Implementation steps

1. `SimulationEngine.RescueShuttle.cs` — На (0,1) и (1,1) разместить пустые module.container.rescue с разными ID rescue-a, rescue-b. Валидировать по каждому модулю массу и идентичность, отвергать перестановку типа и лишние модули.
2. `SimulationEngine.PassengerCapacity.cs` — Обеспечить расчёт кресел шаттла независимо от наличия каталога демо. Считать объём и готовность к посадке раздельно.
3. `SimulationEngine.Carrier.cs` — Сохранить общий расчёт по двум местам, включая уже занятого пассажира и резерв. При загрузке отказать для превышения вместимости или второго члена экипажа.
4. `SimulationEngine.cs` — Подключить валидацию при создании и восстановлении. Для адресованной загрузки использовать предел выбранного контейнера без переноса остатка.

## Out of scope

Без новой торговой услуги, пассажирского задания или интерьера. Готовность по питанию уточняет US-0003. Изменения за пределами таблицы исключены.

## Invariants

Для груза два независимых лимита по 500 кг. Капитан занимает первое кресло, свободное место одно даже при пустом трюме. Сохранить правила движка [DB/Documentation/01-Requirements/EngineRequirements.md:65–73, 82–86](../../../../Documentation/01-Requirements/EngineRequirements.md).

## Tests

План · `DeepSpaceSaga.Engine.Tests` · `Ep0047Us0002Tk0002Tests.RoundTripsIndependentHolds`. В тестовом мире без новых заданий проверить слоты с 0, 1 и 2 пассажирами, пустой и заполненный бак. Для операций с трюмом использовать штатный путь с допустимым грузом известной массы в тестовом порту. Отказы не меняют трюм и деньги.

Из корня DSS. Каждый тестовый процесс ограничить 300000 мс с остановкой дерева. Сборка и форматирование относятся к указанному проекту и его зависимостям. Выполнять при реализации в рамках проверок истории.

```powershell
$r = 'D:/DeepSpaceSaga/artifacts/validation/ep-0047/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $r -ErrorAction Stop | Out-Null
$env:TEMP = $env:TMP = $env:DSS_VALIDATION_ROOT = $r
dotnet build tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj -m:1 -nr:false
if ($LASTEXITCODE) { throw 'build' }
dotnet format whitespace src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Engine/SimulationEngine.RescueShuttle.cs src/DeepSpaceSaga.Engine/SimulationEngine.PassengerCapacity.cs src/DeepSpaceSaga.Engine/SimulationEngine.Carrier.cs src/DeepSpaceSaga.Engine/SimulationEngine.cs
if ($LASTEXITCODE) { throw 'format' }
dotnet format whitespace tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Engine.Tests/Ep0047Us0002Tk0002Tests.cs
if ($LASTEXITCODE) { throw 'format' }
foreach ($profile in @('false')) {
    $dir = Join-Path $r $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $p = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0047Us0002Tk0002Tests.RoundTripsIndependentHolds','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx') -RedirectStandardOutput "$dir/test.log" -RedirectStandardError "$dir/test.err"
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

Входом служит результат `EP-0047-US-0002-TK-0001-holds`. Граница изменения, ожидаемый результат и способ проверки приведены выше. Статус относится к плану. Реализация и приёмка не проводились.

## Реализация

Добавлены контейнеры и ограничения при восстановлении. Общая проекция мест учитывает кандидата загрузки до замены мира. Штатный адресный Buy уже проверяет и модуль, и общий остаток, что проверяется в тестовом порту.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0002 по разделу Tests. [Реестр](../../Execution.md).
