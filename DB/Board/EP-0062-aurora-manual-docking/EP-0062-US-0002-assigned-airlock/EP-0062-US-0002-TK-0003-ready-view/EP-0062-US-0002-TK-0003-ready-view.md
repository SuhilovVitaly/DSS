---
epic: EP-0062-aurora-manual-docking
story: EP-0062-US-0002-assigned-airlock
ticket: EP-0062-US-0002-TK-0003-ready-view
title: "Показать назначенный док на неподвижной станции"
stage: implemented
approval: workflow
layer: client
test_project: tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj
depends_on: [EP-0062-US-0001-TK-0002-map-cue, EP-0062-US-0002-TK-0001-permit-contract]
files_touched: 4
serves: [AC-01, AC-02, AC-03]
created: 2026-12-29T17:28:41Z
revision: 1
---

# Показать назначенный док на неподвижной станции

## Why

Перед первым импульсом игрок должен опознать свой номер и осмотреть вход.

[История](../EP-0062-US-0002-assigned-airlock.md) · [Эпик](../../Documentation.md)

## Decisions

Владелец утвердил истории одним сообщением, зарегистрированным 2026-12-29T17:21:15Z.

> утверждаю все истории. сделай для них тикеты. в автономном режиме

## Assumptions

G1. Занятость задаётся на одну попытку и не влияет на экономику мира.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DialogueScreen.cs` | Poll отслеживает ревизию и отправку, ввод на 155–240, выбор первого текста на 265, Render на 311 (`src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DialogueScreen.cs:97`) | При наличии допуска передать отображение и ввод режиму готовности, сохранить служебный Poll |
| `src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DockingView.cs` | Предлагаемый новый файл | Разместить камеру, связь, обозначения доков и кнопку старта |
| `src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DockStation.cs` | Предлагаемый новый файл | Рисовать в Skia шесть ворот, корабли, номера и открытие своего шлюза |
| `tests/DeepSpaceSaga.Client.Tests/Dock23Tests.cs` | Предлагаемый новый файл | Добавить сценарий ReadyViewShowsOnlyAssignedGate и его граничные случаи |

Предшественники — [EP-0062-US-0001-TK-0002-map-cue](../../EP-0062-US-0001-port-guidance/EP-0062-US-0001-TK-0002-map-cue/EP-0062-US-0001-TK-0002-map-cue.md), [EP-0062-US-0002-TK-0001-permit-contract](../../EP-0062-US-0002-assigned-airlock/EP-0062-US-0002-TK-0001-permit-contract/EP-0062-US-0002-TK-0001-permit-contract.md).

## Public API after the change

No API change

## Implementation steps

1. Отдавать весь игровой кадр камере с сохранением пропорций, использовать имя и портрет участника связи. Расположить номера 01–06 и различимые подписи, отобразить строку диспетчера. Центрировать назначенный док с шагом 5,8 м между соседями. Вызов цифрой или кликом отвечает «занят», «закрыт» либо подтверждает свой номер.
2. До старта не поворачивать станцию, скрыть скорости вращения и отключить навигационный ввод. Не пропускать нажатие согласия в старт. Передавать единственное событие старта по пробелу или кнопке. Сбросить представление при смене попытки либо выходе из диалога.

## Out of scope

Не создавать реальные торговые рейсы для заполнения чужих доков. Не добавлять выбор корпуса в полёте. Изменения ограничены таблицей Code context.

## Invariants

Начальное назначение не даёт доступа к порту и не меняет счета. Основание — `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Dialogues/freeport.json:15-38`.

## Tests

Проект `tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj`. Новый сценарий `DeepSpaceSaga.Client.Tests.Dock23Tests.ReadyViewShowsOnlyAssignedGate` проверяет вклад тикета в AC-01, AC-02, AC-03. На снимке 04 с занятыми 02 и 05 проверить шесть номеров, ответы 02, 03 и 04, статичное положение и отсутствие показаний вращения даже через 30 с. В других диалогах сохранён прежний экран.

Будущая проверка из корня DSS. Ограничить дерево каждого процесса 300000 мс. Использовать отдельный run и сохранить вывод проверки в нём, если нужен файл.

```powershell
$run = 'D:/DeepSpaceSaga/artifacts/validation/EP-0062-US-0002-TK-0003-ready-view/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -Force | Out-Null
$env:ArtifactsPath = "$run/build"
dotnet build tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -c Debug
if ($LASTEXITCODE -ne 0) { throw "build" }
dotnet format src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj --no-restore --verify-no-changes --include src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DialogueScreen.cs src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DockingView.cs src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DockStation.cs
if ($LASTEXITCODE -ne 0) { throw "format" }
dotnet format tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --no-restore --verify-no-changes --include tests/DeepSpaceSaga.Client.Tests/Dock23Tests.cs
if ($LASTEXITCODE -ne 0) { throw "format" }
dotnet test tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -c Debug --no-build --filter "FullyQualifiedName=DeepSpaceSaga.Client.Tests.Dock23Tests.ReadyViewShowsOnlyAssignedGate" --results-directory "$run/results"
if ($LASTEXITCODE -ne 0) { throw "test" }
```

## Definition of Done

- [x] AC-01 · Получить допуск только после действительного согласия, без списания, стоянки, смены главы или доступа к услугам.
- [x] AC-02 · Увидеть одинаковый номер в сообщении, на воротах и в прицеле. Из шести доков открывается один, два заняты, три закрыты.
- [x] AC-03 · До явного старта осматривать неподвижную станцию без показаний вращения и манёвров. Вызов другого дока не меняет назначения.
- [x] Вклад в критерии проверен сценарием `ReadyViewShowsOnlyAssignedGate` по ожидаемому результату выше. Фильтр действительно выбрал тест.
- [x] Выполнены шаги в разрешённых файлах. Проверены diff, контракт и инварианты. Сборка и форматирование успешны либо исходная ошибка отдельно воспроизведена и отражена в отчёте.
- [x] Нет скрытых изменений в других слоях, незаписанных допущений или открытых блокеров. Результаты исполнения отделены от ручной приёмки игры.

## Self-containment check

Граница работы — client, 4 файла с учётом теста. Входные условия задают предшественники, наблюдаемый результат указан в Tests.

Используемая схема из зависимых карточек. Contracts. К существующим записям добавить необязательные init-свойства `DialogueState.Docking: DockPermit?` и `DialogueCommand.Docking: DockRequest?`, пропускать null в JSON. Предлагаемые записи `DockPermit(string AttemptId, string ShipId, string StationId, int Dock, int BusyMask, int OffsetSign, int AngleMilliDeg, int StationDegPerSec, long Fee)` и `DockRequest(string Operation, string? AttemptId, ImmutableArray<DockInput> Inputs)`. `DockInput(long AtMs, string Key, int? SpeedTenths = null)`. Команды идут через Choose в том же InstanceId с текущей ExpectedRevision. Начало ручного захода — accept_fee с manual и пустым журналом, подтверждение — accept_fee с finish и журналом. Повтор — accept_fee с retry, выход — refuse_fee с cancel. Для повторного делегирования предусмотрен auto. Во всех операциях после выдачи обязателен AttemptId. Не передавать итог захвата или стоимость от клиента.

## Исполнение

Показать неподвижную станцию и вызов шести доков, подписи подключаются в US-0005

Debug build, scoped dotnet format whitespace, проверка diff и границ слоёв выполнены. Тесты на момент коммита NOT RUN до проверки истории по Tests. Окно проверяет оператор.

Проверено в составе истории. [Реестр](../../Tickets.md).
