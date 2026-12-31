---
epic: EP-0062-aurora-manual-docking
story: EP-0062-US-0008-return-assist
ticket: EP-0062-US-0008-TK-0002-mode-choice
title: "Дать капитану выбор способа повторного захода"
stage: implemented
approval: workflow
layer: client
test_project: tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj
depends_on: [EP-0062-US-0008-TK-0001-protocol, EP-0062-US-0007-TK-0002-impact]
files_touched: 4
serves: [AC-01, AC-02, AC-03]
created: 2026-12-29T17:28:41Z
revision: 1
---

# Дать капитану выбор способа повторного захода

## Why

Игрок должен понимать, что он выбирает передачу управления, а не уже свершившуюся стоянку.

[История](../EP-0062-US-0008-return-assist.md) · [Эпик](../../Documentation.md)

## Decisions

Владелец утвердил истории одним сообщением, зарегистрированным 2026-12-29T17:21:15Z.

> утверждаю все истории. сделай для них тикеты. в автономном режиме

## Assumptions

A4 / G4. Рабочий признак совместимости — полученный при первой стоянке протокол для этого порта.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DialogueScreen.cs` | Poll отслеживает ревизию и отправку, ввод на 155–240, выбор первого текста на 265, Render на 311 (`src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DialogueScreen.cs:97`) | Отобразить явный выбор на повторном разрешении и отправить одну выбранную операцию |
| `src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DockingView.cs` | Вводится в EP-0062-US-0002-TK-0003-ready-view | Открыть ручной режим только по выданному допуску |
| `src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DockControls.cs` | Вводится в EP-0062-US-0003-TK-0002-one-press | Развести выбор способа и старт, сохранить отказ с клавиатуры и мыши |
| `tests/DeepSpaceSaga.Client.Tests/Dock82Tests.cs` | Предлагаемый новый файл | Добавить сценарий CaptainChoosesFinalApproach и его граничные случаи |

Предшественники — [EP-0062-US-0008-TK-0001-protocol](../../EP-0062-US-0008-return-assist/EP-0062-US-0008-TK-0001-protocol/EP-0062-US-0008-TK-0001-protocol.md), [EP-0062-US-0007-TK-0002-impact](../../EP-0062-US-0007-failed-approach/EP-0062-US-0007-TK-0002-impact/EP-0062-US-0007-TK-0002-impact.md).

## Public API after the change

No API change

## Implementation steps

1. При первом визите оставить ручное согласие и отказ с объяснением несовместимости. При sightAuto = 1 дать отдельные варианты вручную, компьютером и остаться в космосе. Не подставлять выбор по умолчанию за игрока.
2. Передать выбранную операцию с текущей ревизией, запретить вторую отправку во время ожидания. Ручная ветвь ждёт старта, автоматическая ждёт ответа порта. При отказе или утрате совместимости показать актуальные действия.

## Out of scope

Не добавлять магазин, модуль оборудования или автоприём условий порта. Изменения ограничены таблицей Code context.

## Invariants

До первой стоянки автоматический заход запрещён. Решение о согласии остаётся за капитаном. Основание — `src/DeepSpaceSaga.Engine/SimulationEngine.AutoDock.cs:14-24,45-64`.

## Tests

Проект `tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj`. Новый сценарий `DeepSpaceSaga.Client.Tests.Dock82Tests.CaptainChoosesFinalApproach` проверяет вклад тикета в AC-01, AC-02, AC-03. Сравнить три состояния доступности, возврат с автоподходом, оба способа управления и отказ. До решения нет исходящих команд, после нажатия одна команда даже при повторе, при отказе нет экрана услуг.

Будущая проверка из корня DSS. Ограничить дерево каждого процесса 300000 мс. Использовать отдельный run и сохранить вывод проверки в нём, если нужен файл.

```powershell
$run = 'D:/DeepSpaceSaga/artifacts/validation/EP-0062-US-0008-TK-0002-mode-choice/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -Force | Out-Null
$env:ArtifactsPath = "$run/build"
dotnet build tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -c Debug
if ($LASTEXITCODE -ne 0) { throw "build" }
dotnet format src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj --no-restore --verify-no-changes --include src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DialogueScreen.cs src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DockingView.cs src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DockControls.cs
if ($LASTEXITCODE -ne 0) { throw "format" }
dotnet format tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --no-restore --verify-no-changes --include tests/DeepSpaceSaga.Client.Tests/Dock82Tests.cs
if ($LASTEXITCODE -ne 0) { throw "format" }
dotnet test tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -c Debug --no-build --filter "FullyQualifiedName=DeepSpaceSaga.Client.Tests.Dock82Tests.CaptainChoosesFinalApproach" --results-directory "$run/results"
if ($LASTEXITCODE -ne 0) { throw "test" }
```

## Definition of Done

- [x] AC-01 · До первой стоянки автоматический захват недоступен. Без совместимости можно выбрать ручное управление либо отказ.
- [x] AC-02 · При повторном визите явно выбрать ручной или автоматический заход. Автоподход к порту не заменяет согласие.
- [x] AC-03 · Сохранить одинаковый тариф, проверки допуска и результат обеих ветвей без повторной первой сцены или второго расчёта.
- [x] Вклад в критерии проверен сценарием `CaptainChoosesFinalApproach` по ожидаемому результату выше. Фильтр действительно выбрал тест.
- [x] Выполнены шаги в разрешённых файлах. Проверены diff, контракт и инварианты. Сборка и форматирование успешны либо исходная ошибка отдельно воспроизведена и отражена в отчёте.
- [x] Нет скрытых изменений в других слоях, незаписанных допущений или открытых блокеров. Результаты исполнения отделены от ручной приёмки игры.

## Self-containment check

Граница работы — client, 4 файла с учётом теста. Входные условия задают предшественники, наблюдаемый результат указан в Tests.

Используемая схема из зависимых карточек. Contracts. К существующим записям добавить необязательные init-свойства `DialogueState.Docking: DockPermit?` и `DialogueCommand.Docking: DockRequest?`, пропускать null в JSON. Предлагаемые записи `DockPermit(string AttemptId, string ShipId, string StationId, int Dock, int BusyMask, int OffsetSign, int AngleMilliDeg, int StationDegPerSec, long Fee)` и `DockRequest(string Operation, string? AttemptId, ImmutableArray<DockInput> Inputs)`. `DockInput(long AtMs, string Key, int? SpeedTenths = null)`. Команды идут через Choose в том же InstanceId с текущей ExpectedRevision. Начало ручного захода — accept_fee с manual и пустым журналом, подтверждение — accept_fee с finish и журналом. Повтор — accept_fee с retry, выход — refuse_fee с cancel. Для повторного делегирования предусмотрен auto. Во всех операциях после выдачи обязателен AttemptId. Не передавать итог захвата или стоимость от клиента.

## Исполнение

Разделить ручное согласие, передачу компьютеру и отказ в кадре порта

Debug build, scoped dotnet format whitespace, проверка diff и границ слоёв выполнены. Тесты на момент коммита NOT RUN до проверки истории по Tests. Окно проверяет оператор.

Проверено в составе истории. [Реестр](../../Tickets.md).
