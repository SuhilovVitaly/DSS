---
epic: EP-0062-aurora-manual-docking
story: EP-0062-US-0006-capture
ticket: EP-0062-US-0006-TK-0004-alpha-route
title: "Сохранить путь первой стоянки в проверках клиента"
stage: implemented
approval: workflow
layer: client
test_project: tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj
depends_on: [EP-0062-US-0006-TK-0001-contact, EP-0062-US-0006-TK-0002-seal-report]
files_touched: 3
serves: [AC-02, AC-03, AC-04]
created: 2026-12-29T17:28:41Z
revision: 1
---

# Сохранить путь первой стоянки в проверках клиента

## Why

Контрольные сохранения альфы должны воспроизводить тот же ручной вход, что проходит пилот.

[История](../EP-0062-US-0006-capture.md) · [Эпик](../../Documentation.md)

## Decisions

Владелец утвердил истории одним сообщением, зарегистрированным 2026-12-29T17:21:15Z.

> утверждаю все истории. сделай для них тикеты. в автономном режиме

## Assumptions

A1. Подвешенная фаза переговоров владеет допуском, виден только визир. Согласие не применяет расчёт до захвата.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `tests/DeepSpaceSaga.Client.Tests/Alpha/Alpha6012.cs` | Общий Choose и проходы через accept_fee на 86 и 165 (`tests/DeepSpaceSaga.Client.Tests/Alpha/Alpha6012.cs:13`) | Вспомогательный проход после получения разрешения довести до security обычными нажатиями |
| `tests/DeepSpaceSaga.Client.Tests/Alpha/Alpha6031.cs` | Ручное сохранение на переходе к security (`tests/DeepSpaceSaga.Client.Tests/Alpha/Alpha6031.cs:28`) | Проверить раздельно снимок разрешения и снимок успешного входа |
| `tests/DeepSpaceSaga.Client.Tests/Dock64Tests.cs` | Предлагаемый новый файл | Добавить сценарий AlphaJourneyWaitsForSecurity и его граничные случаи |

Предшественники — [EP-0062-US-0006-TK-0001-contact](../../EP-0062-US-0006-capture/EP-0062-US-0006-TK-0001-contact/EP-0062-US-0006-TK-0001-contact.md), [EP-0062-US-0006-TK-0002-seal-report](../../EP-0062-US-0006-capture/EP-0062-US-0006-TK-0002-seal-report/EP-0062-US-0006-TK-0002-seal-report.md).

## Public API after the change

No API change

## Implementation steps

1. В общей тестовой последовательности при появлении разрешения подать обычные входы через обработчик визира и текущий канал диалога. Стоп и C, четыре шага по каждой оси к центру, гашение Y через 4 с и X через 6 с, доводка с разницей 1°/с до ближайшего замка, C и 0,5 м/с. Последующие ответы давать уже новому кадру.
2. Добавить проверки разделения фазы допуска и захвата на моделируемом снимке. Сохранить действующие проверки прохождения после возврата и выбора первой услуги. Не добавлять ссылки клиента на тестовый проект движка.

## Out of scope

Не выдавать стоянку по сигналу интерфейса. Не менять тариф станции и порядок последующих сцен. Изменения ограничены таблицей Code context.

## Invariants

Переход к первому визиту происходит только после стоянки на SPC-0002. Финансовая операция и сюжет не дублируются. Основание — `src/DeepSpaceSaga.Engine/SimulationEngine.StoryFlow.cs:74-80,264-281`.

## Tests

Проект `tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj`. Новый сценарий `DeepSpaceSaga.Client.Tests.Dock64Tests.AlphaJourneyWaitsForSecurity` проверяет вклад тикета в AC-02, AC-03, AC-04. На подготовленном допуске получен валидный журнал без прямой записи мира. При отказе finish не отправляется. В сценарном проходе оставить проверку первой контрольной точки и восстановления после неё.

Будущая проверка из корня DSS. Ограничить дерево каждого процесса 300000 мс. Использовать отдельный run и сохранить вывод проверки в нём, если нужен файл.

```powershell
$run = 'D:/DeepSpaceSaga/artifacts/validation/EP-0062-US-0006-TK-0004-alpha-route/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -Force | Out-Null
$env:ArtifactsPath = "$run/build"
dotnet build tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -c Debug
if ($LASTEXITCODE -ne 0) { throw "build" }
dotnet format tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --no-restore --verify-no-changes --include tests/DeepSpaceSaga.Client.Tests/Alpha/Alpha6012.cs tests/DeepSpaceSaga.Client.Tests/Alpha/Alpha6031.cs tests/DeepSpaceSaga.Client.Tests/Dock64Tests.cs
if ($LASTEXITCODE -ne 0) { throw "format" }
dotnet test tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -c Debug --no-build --filter "FullyQualifiedName=DeepSpaceSaga.Client.Tests.Dock64Tests.AlphaJourneyWaitsForSecurity" --results-directory "$run/results"
if ($LASTEXITCODE -ne 0) { throw "test" }
```

## Definition of Done

- [x] AC-02 · Видеть мягкий захват и три замка. До подтверждения игры нет стоянки или доступа к услугам.
- [x] AC-03 · После проверки произвести одну операцию стоянки и расчёта, открыть первую встречу со службой безопасности ровно один раз. Исключить обход через старую команду.
- [x] AC-04 · Сохранить достижимость контрольной точки и существующих сюжетных маршрутов с полноценным первым заходом.
- [x] Вклад в критерии проверен сценарием `AlphaJourneyWaitsForSecurity` по ожидаемому результату выше. Фильтр действительно выбрал тест.
- [x] Выполнены шаги в разрешённых файлах. Проверены diff, контракт и инварианты. Сборка и форматирование успешны либо исходная ошибка отдельно воспроизведена и отражена в отчёте.
- [x] Нет скрытых изменений в других слоях, незаписанных допущений или открытых блокеров. Результаты исполнения отделены от ручной приёмки игры.

## Self-containment check

Граница работы — client, 3 файла с учётом теста. Входные условия задают предшественники, наблюдаемый результат указан в Tests.

Используемая схема из зависимых карточек. Motion. `DockMotion.Evaluate(DockPermit permit, ImmutableArray<DockInput> inputs, long toMs)` возвращает `DockResult(DockPose Pose, string Status, string? Reason, int? NearDock)`. До контакта статус flying, при первом контакте lock либо impact, при нарушении формата invalid. `DockMotion.Replay(DockPermit permit, ImmutableArray<DockInput> inputs)` доигрывает последний прямолинейный участок до первого контакта либо возвращает flying при остановке или отходе. Оба пути используют одну проверку.

Contracts. К существующим записям добавить необязательные init-свойства `DialogueState.Docking: DockPermit?` и `DialogueCommand.Docking: DockRequest?`, пропускать null в JSON. Предлагаемые записи `DockPermit(string AttemptId, string ShipId, string StationId, int Dock, int BusyMask, int OffsetSign, int AngleMilliDeg, int StationDegPerSec, long Fee)` и `DockRequest(string Operation, string? AttemptId, ImmutableArray<DockInput> Inputs)`. `DockInput(long AtMs, string Key, int? SpeedTenths = null)`. Команды идут через Choose в том же InstanceId с текущей ExpectedRevision. Начало ручного захода — accept_fee с manual и пустым журналом, подтверждение — accept_fee с finish и журналом. Повтор — accept_fee с retry, выход — refuse_fee с cancel. Для повторного делегирования предусмотрен auto. Во всех операциях после выдачи обязателен AttemptId. Не передавать итог захвата или стоимость от клиента.

## Исполнение

Проводить альфа-маршрут через визир и проверять кадр службы безопасности

Debug build, scoped dotnet format whitespace, проверка diff и границ слоёв выполнены. Тесты на момент коммита NOT RUN до проверки истории по Tests. Окно проверяет оператор.

Проверено в составе истории. [Реестр](../../Tickets.md).
