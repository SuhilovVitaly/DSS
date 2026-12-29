---
epic: EP-0062-aurora-manual-docking
story: EP-0062-US-0009-resume
ticket: EP-0062-US-0009-TK-0002-durable-result
title: "Повторять запись результата без повторного расчёта"
stage: implemented
approval: workflow
layer: local-client
test_project: tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj
depends_on: [EP-0062-US-0009-TK-0001-restore-permit, EP-0062-US-0008-TK-0002-mode-choice]
files_touched: 2
serves: [AC-01, AC-02]
created: 2026-12-29T17:28:41Z
revision: 1
---

# Повторять запись результата без повторного расчёта

## Why

Сбой записи между проверкой и продолжением не должен заставлять повторять манёвр или переводить сбор второй раз.

[История](../EP-0062-US-0009-resume.md) · [Эпик](../../Documentation.md)

## Decisions

Владелец утвердил истории одним сообщением, зарегистрированным 2026-12-29T17:21:15Z.

> утверждаю все истории. сделай для них тикеты. в автономном режиме

## Assumptions

A3 / G3. Незавершённый манёвр не расходует календарь. Восстановление до захвата начинается с готовности при тех же исходных условиях.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.cs` | Отправка диалога, проверка идентичности и контрольная запись на 485–541 (`src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.cs:475`) | Согласовать очередь переходов визира, восстановление после ошибки и штатную публикацию первой стоянки |
| `tests/DeepSpaceSaga.Client.Tests/Dock92Tests.cs` | Предлагаемый новый файл | Добавить сценарий RetryAfterWriteFaultKeepsOneVisit и его граничные случаи |

Предшественники — [EP-0062-US-0009-TK-0001-restore-permit](../../EP-0062-US-0009-resume/EP-0062-US-0009-TK-0001-restore-permit/EP-0062-US-0009-TK-0001-restore-permit.md), [EP-0062-US-0008-TK-0002-mode-choice](../../EP-0062-US-0008-return-assist/EP-0062-US-0008-TK-0002-mode-choice/EP-0062-US-0008-TK-0002-mode-choice.md).

## Public API after the change

No API change

## Implementation steps

1. Сохранить сериализацию через checkpointGate и защиту pending при согласии, смене попытки и результате. При повторе одного CommandId сравнить содержимое последовательности действий по значениям, а не ссылке ImmutableArray. При конфликте отклонить. При совпадении завершить ожидающую запись без повторной постановки команды в движок.
2. Сохранить разделение обычного продолжения и первой точки возврата после security. При ошибке оставить доступный повтор и прежнее целое сохранение. Не публиковать готовность к услугам до успешной записи. Не писать состояние для каждого движения мыши или импульса.

## Out of scope

Не сохранять каждый кадр или каждый импульс. Не менять публичный сценарий Demo и существующий откат первой стоянки. Изменения ограничены таблицей Code context.

## Invariants

Старые владельцы сохранений сохраняются. Ошибка записи не даёт права на вторую стоянку. Основание — `DB/Documentation/01-Requirements/EngineRequirements.md:7,18,167`.

## Tests

Проект `tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj`. Новый сценарий `DeepSpaceSaga.Client.Tests.Dock92Tests.RetryAfterWriteFaultKeepsOneVisit` проверяет вклад тикета в AC-01, AC-02. Через реальную локальную сессию смоделировать сбой на ready и finish, повторить отправку с заново прочитанным эквивалентным списком. Убедиться в одной стоянке, одном переходе, сохранности ручного слота и отказе при конфликтующем содержимом.

Будущая проверка из корня DSS. Ограничить дерево каждого процесса 300000 мс. Использовать отдельный run и сохранить вывод проверки в нём, если нужен файл.

```powershell
$run = 'D:/DeepSpaceSaga/artifacts/validation/EP-0062-US-0009-TK-0002-durable-result/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -Force | Out-Null
$env:ArtifactsPath = "$run/build"
dotnet build tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -c Debug
if ($LASTEXITCODE -ne 0) { throw "build" }
dotnet format src/DeepSpaceSaga.Engine.LocalClient/DeepSpaceSaga.Engine.LocalClient.csproj --no-restore --verify-no-changes --include src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.cs
if ($LASTEXITCODE -ne 0) { throw "format" }
dotnet format tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --no-restore --verify-no-changes --include tests/DeepSpaceSaga.Client.Tests/Dock92Tests.cs
if ($LASTEXITCODE -ne 0) { throw "format" }
dotnet test tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -c Debug --no-build --filter "FullyQualifiedName=DeepSpaceSaga.Client.Tests.Dock92Tests.RetryAfterWriteFaultKeepsOneVisit" --results-directory "$run/results"
if ($LASTEXITCODE -ne 0) { throw "test" }
```

## Definition of Done

- [x] AC-01 · После продолжения до захвата вернуться к безопасной готовности с тем же назначением и исходными параметрами. До согласия остаются переговоры.
- [x] AC-02 · После принятого результата загрузить одну стоянку, сохранить штатную первую контрольную точку и не списать повторно сбор при ошибке записи.
- [x] Вклад в критерии проверен сценарием `RetryAfterWriteFaultKeepsOneVisit` по ожидаемому результату выше. Фильтр действительно выбрал тест.
- [x] Выполнены шаги в разрешённых файлах. Проверены diff, контракт и инварианты. Сборка и форматирование успешны либо исходная ошибка отдельно воспроизведена и отражена в отчёте.
- [x] Нет скрытых изменений в других слоях, незаписанных допущений или открытых блокеров. Результаты исполнения отделены от ручной приёмки игры.

## Self-containment check

Граница работы — local-client, 2 файла с учётом теста. Входные условия задают предшественники, наблюдаемый результат указан в Tests.

Используемая схема из зависимых карточек. Contracts. К существующим записям добавить необязательные init-свойства `DialogueState.Docking: DockPermit?` и `DialogueCommand.Docking: DockRequest?`, пропускать null в JSON. Предлагаемые записи `DockPermit(string AttemptId, string ShipId, string StationId, int Dock, int BusyMask, int OffsetSign, int AngleMilliDeg, int StationDegPerSec, long Fee)` и `DockRequest(string Operation, string? AttemptId, ImmutableArray<DockInput> Inputs)`. `DockInput(long AtMs, string Key, int? SpeedTenths = null)`. Команды идут через Choose в том же InstanceId с текущей ExpectedRevision. Начало ручного захода — accept_fee с manual и пустым журналом, подтверждение — accept_fee с finish и журналом. Повтор — accept_fee с retry, выход — refuse_fee с cancel. Для повторного делегирования предусмотрен auto. Во всех операциях после выдачи обязателен AttemptId. Не передавать итог захвата или стоимость от клиента.

## Исполнение

Дождаться записи до публикации снимка и повторять эквивалентный журнал без повторного расчёта

Debug build, scoped dotnet format whitespace, проверка diff и границ слоёв выполнены. Тесты на момент коммита NOT RUN до проверки истории по Tests. Окно проверяет оператор.

Проверено в составе истории. [Реестр](../../Tickets.md).
