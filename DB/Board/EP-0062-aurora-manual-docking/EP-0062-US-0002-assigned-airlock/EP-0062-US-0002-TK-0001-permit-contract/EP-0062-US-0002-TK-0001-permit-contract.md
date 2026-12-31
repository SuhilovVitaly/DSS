---
epic: EP-0062-aurora-manual-docking
story: EP-0062-US-0002-assigned-airlock
ticket: EP-0062-US-0002-TK-0001-permit-contract
title: "Передать разрешение и действия пилота без клиентского результата"
stage: implemented
approval: workflow
layer: contracts
test_project: tests/DeepSpaceSaga.Contracts.Tests/DeepSpaceSaga.Contracts.Tests.csproj
depends_on: [EP-0062-US-0001-TK-0002-map-cue]
files_touched: 4
serves: [AC-01, AC-02, AC-03]
created: 2026-12-29T17:28:41Z
revision: 1
---

# Передать разрешение и действия пилота без клиентского результата

## Why

Для повторного открытия экрана и проверки захвата нужно отличать выданный допуск от старого согласия.

[История](../EP-0062-US-0002-assigned-airlock.md) · [Эпик](../../Documentation.md)

## Decisions

Владелец утвердил истории одним сообщением, зарегистрированным 2026-12-29T17:21:15Z.

> утверждаю все истории. сделай для них тикеты. в автономном режиме

## Assumptions

G1. Занятость задаётся на одну попытку и не влияет на экономику мира.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Contracts/DialogueState.cs` | Состояние и параметры кадра, необязательные свойства в теле записи (`src/DeepSpaceSaga.Contracts/DialogueState.cs:5`) | Добавить необязательный допуск |
| `src/DeepSpaceSaga.Contracts/DialogueCommand.cs` | Идентификатор, ревизия и выбор участника переговоров (`src/DeepSpaceSaga.Contracts/DialogueCommand.cs:6`) | Добавить необязательный запрос манёвра |
| `src/DeepSpaceSaga.Contracts/Docking.cs` | Предлагаемый новый файл | Описать неизменяемые данные назначения, команд и идентификатор попытки |
| `tests/DeepSpaceSaga.Contracts.Tests/Dock21Tests.cs` | Предлагаемый новый файл | Добавить сценарий PermitRoundTripsWithoutVerdict и его граничные случаи |

Предшественники — [EP-0062-US-0001-TK-0002-map-cue](../../EP-0062-US-0001-port-guidance/EP-0062-US-0001-TK-0002-map-cue/EP-0062-US-0001-TK-0002-map-cue.md).

## Public API after the change

Contracts. К существующим записям добавить необязательные init-свойства `DialogueState.Docking: DockPermit?` и `DialogueCommand.Docking: DockRequest?`, пропускать null в JSON. Предлагаемые записи `DockPermit(string AttemptId, string ShipId, string StationId, int Dock, int BusyMask, int OffsetSign, int AngleMilliDeg, int StationDegPerSec, long Fee)` и `DockRequest(string Operation, string? AttemptId, ImmutableArray<DockInput> Inputs)`. `DockInput(long AtMs, string Key, int? SpeedTenths = null)`. Команды идут через Choose в том же InstanceId с текущей ExpectedRevision. Начало ручного захода — accept_fee с manual и пустым журналом, подтверждение — accept_fee с finish и журналом. Повтор — accept_fee с retry, выход — refuse_fee с cancel. Для повторного делегирования предусмотрен auto. Во всех операциях после выдачи обязателен AttemptId. Не передавать итог захвата или стоимость от клиента.

## Implementation steps

1. Добавить типы по схеме ниже без изменения позиционных конструкторов существующих записей. Номера доков 1–6, младший бит занятости соответствует 01. Знак смещения ±1, угол в тысячных долях градуса в диапазоне [0,360000).
2. Зафиксировать семантику пустого списка для действий без манёвров. Не включать портреты, графику, финальные координаты или признак успеха. Сравнить сериализацию прежнего кадра и полного запроса.

## Out of scope

Не создавать реальные торговые рейсы для заполнения чужих доков. Не добавлять выбор корпуса в полёте. Изменения ограничены таблицей Code context.

## Invariants

Начальное назначение не даёт доступа к порту и не меняет счета. Основание — `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Dialogues/freeport.json:15-38`.

## Tests

Проект `tests/DeepSpaceSaga.Contracts.Tests/DeepSpaceSaga.Contracts.Tests.csproj`. Новый сценарий `DeepSpaceSaga.Contracts.Tests.Dock21Tests.PermitRoundTripsWithoutVerdict` проверяет вклад тикета в AC-01, AC-02, AC-03. Прочесть прежний JSON без добавления обязательных полей, повторно записать с тем же набором ключей. Сверить после чтения каждый элемент журнала, включая действия одной миллисекунды.

Будущая проверка из корня DSS. Ограничить дерево каждого процесса 300000 мс. Использовать отдельный run и сохранить вывод проверки в нём, если нужен файл.

```powershell
$run = 'D:/DeepSpaceSaga/artifacts/validation/EP-0062-US-0002-TK-0001-permit-contract/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -Force | Out-Null
$env:ArtifactsPath = "$run/build"
dotnet build tests/DeepSpaceSaga.Contracts.Tests/DeepSpaceSaga.Contracts.Tests.csproj -c Debug
if ($LASTEXITCODE -ne 0) { throw "build" }
dotnet format src/DeepSpaceSaga.Contracts/DeepSpaceSaga.Contracts.csproj --no-restore --verify-no-changes --include src/DeepSpaceSaga.Contracts/DialogueState.cs src/DeepSpaceSaga.Contracts/DialogueCommand.cs src/DeepSpaceSaga.Contracts/Docking.cs
if ($LASTEXITCODE -ne 0) { throw "format" }
dotnet format tests/DeepSpaceSaga.Contracts.Tests/DeepSpaceSaga.Contracts.Tests.csproj --no-restore --verify-no-changes --include tests/DeepSpaceSaga.Contracts.Tests/Dock21Tests.cs
if ($LASTEXITCODE -ne 0) { throw "format" }
dotnet test tests/DeepSpaceSaga.Contracts.Tests/DeepSpaceSaga.Contracts.Tests.csproj -c Debug --no-build --filter "FullyQualifiedName=DeepSpaceSaga.Contracts.Tests.Dock21Tests.PermitRoundTripsWithoutVerdict" --results-directory "$run/results"
if ($LASTEXITCODE -ne 0) { throw "test" }
```

## Definition of Done

- [x] AC-01 · Получить допуск только после действительного согласия, без списания, стоянки, смены главы или доступа к услугам.
- [x] AC-02 · Увидеть одинаковый номер в сообщении, на воротах и в прицеле. Из шести доков открывается один, два заняты, три закрыты.
- [x] AC-03 · До явного старта осматривать неподвижную станцию без показаний вращения и манёвров. Вызов другого дока не меняет назначения.
- [x] Вклад в критерии проверен сценарием `PermitRoundTripsWithoutVerdict` по ожидаемому результату выше. Фильтр действительно выбрал тест.
- [x] Выполнены шаги в разрешённых файлах. Проверены diff, контракт и инварианты. Сборка и форматирование успешны либо исходная ошибка отдельно воспроизведена и отражена в отчёте.
- [x] Нет скрытых изменений в других слоях, незаписанных допущений или открытых блокеров. Результаты исполнения отделены от ручной приёмки игры.

## Self-containment check

Граница работы — contracts, 4 файла с учётом теста. Входные условия задают предшественники, наблюдаемый результат указан в Tests.

## Исполнение

Добавить допуск и журнал действий без клиентского вердикта

Debug build, scoped dotnet format whitespace, проверка diff и границ слоёв выполнены. Тесты на момент коммита NOT RUN до проверки истории по Tests. Окно проверяет оператор.

Проверено в составе истории. [Реестр](../../Tickets.md).
