---
epic: EP-0062-aurora-manual-docking
story: EP-0062-US-0008-return-assist
ticket: EP-0062-US-0008-TK-0001-protocol
title: "Разрешить делегирование только после первого визита"
stage: implemented
approval: workflow
layer: engine
test_project: tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj
depends_on: [EP-0062-US-0006-TK-0005-commit, EP-0062-US-0007-TK-0001-reset-permit, EP-0062-US-0007-TK-0002-impact]
files_touched: 5
serves: [AC-01, AC-02, AC-03]
created: 2026-12-29T17:28:41Z
revision: 1
---

# Разрешить делегирование только после первого визита

## Why

Завершение маршрута до порта, согласие капитана и делегирование пилотирования — разные действия.

[История](../EP-0062-US-0008-return-assist.md) · [Эпик](../../Documentation.md)

## Decisions

Владелец утвердил истории одним сообщением, зарегистрированным 2026-12-29T17:21:15Z.

> утверждаю все истории. сделай для них тикеты. в автономном режиме

## Assumptions

G4. В пределах Aurora v2 первый подтверждённый визит даёт протокол для корабля игрока у SPC-0002. Нет покупки, отдельного предмета и автоматического допуска в другие порты.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.DockPermit.cs` | Вводится в EP-0062-US-0002-TK-0002-berth | Определить совместимость и ветви выбора manual либо auto |
| `src/DeepSpaceSaga.Engine/Dialogue/SimulationEngine.Dialogue.cs` | Проверка владельца и ревизии, подготовка выбора на 373, применение на 397–413 (`src/DeepSpaceSaga.Engine/Dialogue/SimulationEngine.Dialogue.cs:344`) | Согласовать повторное согласие, отказ и финальную проверку назначения |
| `src/DeepSpaceSaga.Engine/SimulationEngine.AutoDock.cs` | RequestPermit и разрешение приказа после закрытия связи на 55–64 (`src/DeepSpaceSaga.Engine/SimulationEngine.AutoDock.cs:45`) | Сохранить ожидание результата при ручном завершении автоподхода |
| `src/DeepSpaceSaga.Engine/SimulationEngine.AuroraOpening.cs` | Выбор фазы после FirstDocked на строках 24–27 (`src/DeepSpaceSaga.Engine/SimulationEngine.AuroraOpening.cs:24`) | Вывести доступность по факту первой стоянки и версии сценария |
| `tests/DeepSpaceSaga.Engine.Tests/Dock81Tests.cs` | Предлагаемый новый файл | Добавить сценарий ComputerCannotBypassFirstVisit и его граничные случаи |

Предшественники — [EP-0062-US-0006-TK-0005-commit](../../EP-0062-US-0006-capture/EP-0062-US-0006-TK-0005-commit/EP-0062-US-0006-TK-0005-commit.md), [EP-0062-US-0007-TK-0001-reset-permit](../../EP-0062-US-0007-failed-approach/EP-0062-US-0007-TK-0001-reset-permit/EP-0062-US-0007-TK-0001-reset-permit.md), [EP-0062-US-0007-TK-0002-impact](../../EP-0062-US-0007-failed-approach/EP-0062-US-0007-TK-0002-impact/EP-0062-US-0007-TK-0002-impact.md).

## Public API after the change

В проекции DialogueState.Parameters для повторного разрешения опциональный текстовый ключ `sightAuto = "1"`. Отсутствие означает запрет. Новых типов запросов нет.

## Implementation steps

1. Для подтверждённого повторного визита сообщать через параметры разрешения freeport ключ sightAuto со значением 1 только при доступной помощи. Не доверять параметру из сохранения. Перед выполнением повторно вывести право из сценария и подтверждённой первой стоянки.
2. Явный manual всегда открывает полноценный визир. Явный auto требует совместимости, действующего назначения и согласия. Выполнить внутренний DockingReferenceRun для назначенного шлюза по общим правилам и провести тот же расчёт без повторной security. Старое accept_fee без режима на повторе допускает прежнюю автоматическую ветвь только при совместимости, иначе выдаёт ручной заход.
3. Сохранить ограничение first_manual на автоподходе. Для активного Permit дождаться фактического закрытия связи, при отказе не учитывать рейс, при завершении засчитать его один раз.

## Out of scope

Не добавлять магазин, модуль оборудования или автоприём условий порта. Изменения ограничены таблицей Code context.

## Invariants

До первой стоянки автоматический заход запрещён. Решение о согласии остаётся за капитаном. Основание — `src/DeepSpaceSaga.Engine/SimulationEngine.AutoDock.cs:14-24,45-64`.

## Tests

Проект `tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj`. Новый сценарий `DeepSpaceSaga.Engine.Tests.Dock81Tests.ComputerCannotBypassFirstVisit` проверяет вклад тикета в AC-01, AC-02, AC-03. Проверить запрещённый auto до первой стоянки, отсутствие протокола, явный ручной возврат, auto и отмену после автоподхода. Сравнить суммы и число визитов, проверить ReturnApproachSurvivesSaveAndAsksOnce.

Будущая проверка из корня DSS. Ограничить дерево каждого процесса 300000 мс. Использовать отдельный run и сохранить вывод проверки в нём, если нужен файл.

```powershell
$run = 'D:/DeepSpaceSaga/artifacts/validation/EP-0062-US-0008-TK-0001-protocol/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -Force | Out-Null
$env:ArtifactsPath = "$run/build"
dotnet build tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj -c Debug
if ($LASTEXITCODE -ne 0) { throw "build" }
dotnet format src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj --no-restore --verify-no-changes --include src/DeepSpaceSaga.Engine/SimulationEngine.DockPermit.cs src/DeepSpaceSaga.Engine/Dialogue/SimulationEngine.Dialogue.cs src/DeepSpaceSaga.Engine/SimulationEngine.AutoDock.cs src/DeepSpaceSaga.Engine/SimulationEngine.AuroraOpening.cs
if ($LASTEXITCODE -ne 0) { throw "format" }
dotnet format tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj --no-restore --verify-no-changes --include tests/DeepSpaceSaga.Engine.Tests/Dock81Tests.cs
if ($LASTEXITCODE -ne 0) { throw "format" }
dotnet test tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj -c Debug --no-build --filter "FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Dock81Tests.ComputerCannotBypassFirstVisit" --results-directory "$run/results"
if ($LASTEXITCODE -ne 0) { throw "test" }
```

## Definition of Done

- [x] AC-01 · До первой стоянки автоматический захват недоступен. Без совместимости можно выбрать ручное управление либо отказ.
- [x] AC-02 · При повторном визите явно выбрать ручной или автоматический заход. Автоподход к порту не заменяет согласие.
- [x] AC-03 · Сохранить одинаковый тариф, проверки допуска и результат обеих ветвей без повторной первой сцены или второго расчёта.
- [x] Вклад в критерии проверен сценарием `ComputerCannotBypassFirstVisit` по ожидаемому результату выше. Фильтр действительно выбрал тест.
- [x] Выполнены шаги в разрешённых файлах. Проверены diff, контракт и инварианты. Сборка и форматирование успешны либо исходная ошибка отдельно воспроизведена и отражена в отчёте.
- [x] Нет скрытых изменений в других слоях, незаписанных допущений или открытых блокеров. Результаты исполнения отделены от ручной приёмки игры.

## Self-containment check

Граница работы — engine, 5 файлов (включая тест). Входные условия задают предшественники, наблюдаемый результат указан в Tests.

Используемая схема из зависимых карточек. Contracts. К существующим записям добавить необязательные init-свойства `DialogueState.Docking: DockPermit?` и `DialogueCommand.Docking: DockRequest?`, пропускать null в JSON. Предлагаемые записи `DockPermit(string AttemptId, string ShipId, string StationId, int Dock, int BusyMask, int OffsetSign, int AngleMilliDeg, int StationDegPerSec, long Fee)` и `DockRequest(string Operation, string? AttemptId, ImmutableArray<DockInput> Inputs)`. `DockInput(long AtMs, string Key, int? SpeedTenths = null)`. Команды идут через Choose в том же InstanceId с текущей ExpectedRevision. Начало ручного захода — accept_fee с manual и пустым журналом, подтверждение — accept_fee с finish и журналом. Повтор — accept_fee с retry, выход — refuse_fee с cancel. Для повторного делегирования предусмотрен auto. Во всех операциях после выдачи обязателен AttemptId. Не передавать итог захвата или стоимость от клиента.

## Исполнение

Выводить совместимость из первой стоянки и воспроизводить автоматический заход перед тем же расчётом

Debug build, scoped dotnet format whitespace, проверка diff и границ слоёв выполнены. Тесты на момент коммита NOT RUN до проверки истории по Tests. Окно проверяет оператор.

Проверено в составе истории. [Реестр](../../Tickets.md).
