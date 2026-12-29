---
epic: EP-0062-aurora-manual-docking
story: EP-0062-US-0009-resume
ticket: EP-0062-US-0009-TK-0003-resume-ui
title: "Вернуть пилота в согласованное состояние при продолжении"
stage: implemented
approval: workflow
layer: client
test_project: tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj
depends_on: [EP-0062-US-0009-TK-0002-durable-result, EP-0062-US-0005-TK-0003-live-help, EP-0062-US-0007-TK-0002-impact, EP-0062-US-0008-TK-0002-mode-choice]
files_touched: 4
serves: [AC-01, AC-02, AC-03]
created: 2026-12-29T17:28:41Z
revision: 1
---

# Вернуть пилота в согласованное состояние при продолжении

## Why

При перезапуске игрок должен понимать, сохранилась ли стоянка, и видеть одно доступное действие.

[История](../EP-0062-US-0009-resume.md) · [Эпик](../../Documentation.md)

## Decisions

Владелец утвердил истории одним сообщением, зарегистрированным 2026-12-29T17:21:15Z.

> утверждаю все истории. сделай для них тикеты. в автономном режиме

## Assumptions

A3 / G3. Незавершённый манёвр не расходует календарь. Восстановление до захвата начинается с готовности при тех же исходных условиях.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DialogueScreen.cs` | Poll отслеживает ревизию и отправку, ввод на 155–240, выбор первого текста на 265, Render на 311 (`src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DialogueScreen.cs:97`) | Синхронизировать повтор отправки, смену сессии и выход из режима стыковки |
| `src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DockingView.cs` | Вводится в EP-0062-US-0002-TK-0003-ready-view | Сбросить локальное время и журнал при новом экземпляре сессии |
| `tests/DeepSpaceSaga.Client.Tests/Alpha/Alpha6031.cs` | Ручное сохранение на переходе к security (`tests/DeepSpaceSaga.Client.Tests/Alpha/Alpha6031.cs:28`) | Проверить ветви продолжения перед первым визитом и после него |
| `tests/DeepSpaceSaga.Client.Tests/Dock93Tests.cs` | Предлагаемый новый файл | Добавить сценарий ContinueShowsOnePlayableState и его граничные случаи |

Предшественники — [EP-0062-US-0009-TK-0002-durable-result](../../EP-0062-US-0009-resume/EP-0062-US-0009-TK-0002-durable-result/EP-0062-US-0009-TK-0002-durable-result.md), [EP-0062-US-0005-TK-0003-live-help](../../EP-0062-US-0005-flight-guidance/EP-0062-US-0005-TK-0003-live-help/EP-0062-US-0005-TK-0003-live-help.md), [EP-0062-US-0007-TK-0002-impact](../../EP-0062-US-0007-failed-approach/EP-0062-US-0007-TK-0002-impact/EP-0062-US-0007-TK-0002-impact.md), [EP-0062-US-0008-TK-0002-mode-choice](../../EP-0062-US-0008-return-assist/EP-0062-US-0008-TK-0002-mode-choice/EP-0062-US-0008-TK-0002-mode-choice.md).

## Public API after the change

No API change

## Implementation steps

1. При новом клиентском сеансе восстановить из подтверждённого снимка переговоры, готовность или экран после завершения. Не сбрасывать движение на штатных обновлениях текущей попытки. При ожидании записи показать статус и повтор отправки, не принимать управление фоном.
2. Проверить продолжение из карты, после допуска, до отправки finish, при отказе записи и после первой услуги. Сопоставить номер шлюза, исходный угол и обороты, состояние главы, календарь, баланс и набор доступных действий. Отдельно проверить старое сохранение, v1, Demo и повторный визит.

## Out of scope

Не сохранять каждый кадр или каждый импульс. Не менять публичный сценарий Demo и существующий откат первой стоянки. Изменения ограничены таблицей Code context.

## Invariants

Старые владельцы сохранений сохраняются. Ошибка записи не даёт права на вторую стоянку. Основание — `DB/Documentation/01-Requirements/EngineRequirements.md:7,18,167`.

## Tests

Проект `tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj`. Новый сценарий `DeepSpaceSaga.Client.Tests.Dock93Tests.ContinueShowsOnePlayableState` проверяет вклад тикета в AC-01, AC-02, AC-03. После перезапуска до фиксации видна готовность с прежними данными без потери времени мира. После успешной фиксации нет визира и повторного расчёта. Отказ записи даёт только повтор, без действия на карте. Проверить ручной проход от arrival через аварию и успешный повтор до следующего возврата.

Будущая проверка из корня DSS. Ограничить дерево каждого процесса 300000 мс. Использовать отдельный run и сохранить вывод проверки в нём, если нужен файл.

```powershell
$run = 'D:/DeepSpaceSaga/artifacts/validation/EP-0062-US-0009-TK-0003-resume-ui/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -Force | Out-Null
$env:ArtifactsPath = "$run/build"
dotnet build tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -c Debug
if ($LASTEXITCODE -ne 0) { throw "build" }
dotnet format src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj --no-restore --verify-no-changes --include src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DialogueScreen.cs src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DockingView.cs
if ($LASTEXITCODE -ne 0) { throw "format" }
dotnet format tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --no-restore --verify-no-changes --include tests/DeepSpaceSaga.Client.Tests/Alpha/Alpha6031.cs tests/DeepSpaceSaga.Client.Tests/Dock93Tests.cs
if ($LASTEXITCODE -ne 0) { throw "format" }
dotnet test tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -c Debug --no-build --filter "FullyQualifiedName=DeepSpaceSaga.Client.Tests.Dock93Tests.ContinueShowsOnePlayableState" --results-directory "$run/results"
if ($LASTEXITCODE -ne 0) { throw "test" }
```

## Definition of Done

- [x] AC-01 · После продолжения до захвата вернуться к безопасной готовности с тем же назначением и исходными параметрами. До согласия остаются переговоры.
- [x] AC-02 · После принятого результата загрузить одну стоянку, сохранить штатную первую контрольную точку и не списать повторно сбор при ошибке записи.
- [x] AC-03 · Прочитать прежние слоты до и после стоянки, сохранить v1 и запуск Demo. Отвергнуть противоречивые данные без замены текущего мира.
- [x] Вклад в критерии проверен сценарием `ContinueShowsOnePlayableState` по ожидаемому результату выше. Фильтр действительно выбрал тест.
- [x] Выполнены шаги в разрешённых файлах. Проверены diff, контракт и инварианты. Сборка и форматирование успешны либо исходная ошибка отдельно воспроизведена и отражена в отчёте.
- [x] Нет скрытых изменений в других слоях, незаписанных допущений или открытых блокеров. Результаты исполнения отделены от ручной приёмки игры.

## Self-containment check

Граница работы — client, 4 файла с учётом теста. Входные условия задают предшественники, наблюдаемый результат указан в Tests.

Используемая схема из зависимых карточек. Contracts. К существующим записям добавить необязательные init-свойства `DialogueState.Docking: DockPermit?` и `DialogueCommand.Docking: DockRequest?`, пропускать null в JSON. Предлагаемые записи `DockPermit(string AttemptId, string ShipId, string StationId, int Dock, int BusyMask, int OffsetSign, int AngleMilliDeg, int StationDegPerSec, long Fee)` и `DockRequest(string Operation, string? AttemptId, ImmutableArray<DockInput> Inputs)`. `DockInput(long AtMs, string Key, int? SpeedTenths = null)`. Команды идут через Choose в том же InstanceId с текущей ExpectedRevision. Начало ручного захода — accept_fee с manual и пустым журналом, подтверждение — accept_fee с finish и журналом. Повтор — accept_fee с retry, выход — refuse_fee с cancel. Для повторного делегирования предусмотрен auto. Во всех операциях после выдачи обязателен AttemptId. Не передавать итог захвата или стоимость от клиента.

## Исполнение

Восстанавливать готовность из допуска и блокировать фоновое управление до записи

Debug build, scoped dotnet format whitespace, проверка diff и границ слоёв выполнены. Тесты на момент коммита NOT RUN до проверки истории по Tests. Окно проверяет оператор.

Проверено в составе истории. [Реестр](../../Tickets.md).
