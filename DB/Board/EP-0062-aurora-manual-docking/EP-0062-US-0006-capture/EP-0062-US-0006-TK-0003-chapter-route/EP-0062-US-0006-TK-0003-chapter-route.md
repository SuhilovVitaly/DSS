---
epic: EP-0062-aurora-manual-docking
story: EP-0062-US-0006-capture
ticket: EP-0062-US-0006-TK-0003-chapter-route
title: "Провести контрольный маршрут через реальный захват"
stage: implemented
approval: workflow
layer: engine
test_project: tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj
depends_on: [EP-0062-US-0006-TK-0001-contact, EP-0062-US-0002-TK-0002-berth]
files_touched: 5
serves: [AC-01, AC-03, AC-04]
created: 2026-12-29T17:28:41Z
revision: 1
---

# Провести контрольный маршрут через реальный захват

## Why

Эталон главы и её проверки не должны считать согласие доказательством швартовки.

[История](../EP-0062-US-0006-capture.md) · [Эпик](../../Documentation.md)

## Decisions

Владелец утвердил истории одним сообщением, зарегистрированным 2026-12-29T17:21:15Z.

> утверждаю все истории. сделай для них тикеты. в автономном режиме

## Assumptions

A1. Подвешенная фаза переговоров владеет допуском, виден только визир. Согласие не применяет расчёт до захвата.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/ScenarioPointChapter.cs` | Сценарный переход ожидает стоянку сразу после выбора на 64–68 (`src/DeepSpaceSaga.Engine/ScenarioPointChapter.cs:48`) | Довести внутренний сценарный заход от согласия до подтверждённой стоянки |
| `src/DeepSpaceSaga.Engine/DockingReferenceRun.cs` | Предлагаемый новый файл | Сформировать обычный допустимый заход для внутреннего сценарного перехода и совместимого компьютера без обхода проверок |
| `tests/DeepSpaceSaga.Engine.Tests/Aurora/ChapterFlow.cs` | Запрос, отказ и повтор до первого security на 87–101 (`tests/DeepSpaceSaga.Engine.Tests/Aurora/ChapterFlow.cs:87`) | Разделить приём разрешения и управляемое прибытие в контрольном прохождении |
| `tests/DeepSpaceSaga.Engine.Tests/Aurora/AuroraDockTests.cs` | Прямая проверка первого security и повторного визита на 86–135 (`tests/DeepSpaceSaga.Engine.Tests/Aurora/AuroraDockTests.cs:82`) | Уточнить переход первой сцены и сохранить проверки повторного визита |
| `tests/DeepSpaceSaga.Engine.Tests/Dock63Tests.cs` | Предлагаемый новый файл | Добавить сценарий ReferenceRunCoversEveryStationRate и его граничные случаи |

Предшественники — [EP-0062-US-0006-TK-0001-contact](../../EP-0062-US-0006-capture/EP-0062-US-0006-TK-0001-contact/EP-0062-US-0006-TK-0001-contact.md), [EP-0062-US-0002-TK-0002-berth](../../EP-0062-US-0002-assigned-airlock/EP-0062-US-0002-TK-0002-berth/EP-0062-US-0002-TK-0002-berth.md).

## Public API after the change

No API change

## Implementation steps

1. Для сценарной точки и тестов при получении допуска собрать обычный журнал. В нулевой момент остановить сближение, уравнять скорости C, четырьмя импульсами по каждой оси направиться к нулю. На 4 с погасить Y, на 6 с X. Для крена создать разницу 1°/с в сторону ближайшего замка, через число секунд, равное модулю ошибки в градусах, снова включить C. При нулевой ошибке коррекцию пропустить. Включить capture.
2. Послать finish с текущими идентификаторами. Проверить IsDocked, security и неизменный отказ. Пока выдача не подключена, старое прохождение без выданного допуска должно по-прежнему проверять конечную сцену. Принудительно показать захват для всех знаков и вращений на подготовленных данных.

## Out of scope

Не выдавать стоянку по сигналу интерфейса. Не менять тариф станции и порядок последующих сцен. Изменения ограничены таблицей Code context.

## Invariants

Переход к первому визиту происходит только после стоянки на SPC-0002. Финансовая операция и сюжет не дублируются. Основание — `src/DeepSpaceSaga.Engine/SimulationEngine.StoryFlow.cs:74-80,264-281`.

## Tests

Проект `tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj`. Новый сценарий `DeepSpaceSaga.Engine.Tests.Dock63Tests.ReferenceRunCoversEveryStationRate` проверяет вклад тикета в AC-01, AC-03, AC-04. Проверить обе стороны смещения, углы у 0°, 60° и 120°, все шесть скоростей и успешный Replay. Команда контрольной точки не выставляет IsDocked напрямую и не вводит публичную команду пропуска.

Будущая проверка из корня DSS. Ограничить дерево каждого процесса 300000 мс. Использовать отдельный run и сохранить вывод проверки в нём, если нужен файл.

```powershell
$run = 'D:/DeepSpaceSaga/artifacts/validation/EP-0062-US-0006-TK-0003-chapter-route/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -Force | Out-Null
$env:ArtifactsPath = "$run/build"
dotnet build tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj -c Debug
if ($LASTEXITCODE -ne 0) { throw "build" }
dotnet format src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj --no-restore --verify-no-changes --include src/DeepSpaceSaga.Engine/ScenarioPointChapter.cs src/DeepSpaceSaga.Engine/DockingReferenceRun.cs
if ($LASTEXITCODE -ne 0) { throw "format" }
dotnet format tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj --no-restore --verify-no-changes --include tests/DeepSpaceSaga.Engine.Tests/Aurora/ChapterFlow.cs tests/DeepSpaceSaga.Engine.Tests/Aurora/AuroraDockTests.cs tests/DeepSpaceSaga.Engine.Tests/Dock63Tests.cs
if ($LASTEXITCODE -ne 0) { throw "format" }
dotnet test tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj -c Debug --no-build --filter "FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Dock63Tests.ReferenceRunCoversEveryStationRate" --results-directory "$run/results"
if ($LASTEXITCODE -ne 0) { throw "test" }
```

## Definition of Done

- [x] AC-01 · При первом пересечении плоскости ворот проверить назначение, открытие, смещение, снос, скорость, угол и синхронность независимо от частоты кадров.
- [x] AC-03 · После проверки произвести одну операцию стоянки и расчёта, открыть первую встречу со службой безопасности ровно один раз. Исключить обход через старую команду.
- [x] AC-04 · Сохранить достижимость контрольной точки и существующих сюжетных маршрутов с полноценным первым заходом.
- [x] Вклад в критерии проверен сценарием `ReferenceRunCoversEveryStationRate` по ожидаемому результату выше. Фильтр действительно выбрал тест.
- [x] Выполнены шаги в разрешённых файлах. Проверены diff, контракт и инварианты. Сборка и форматирование успешны либо исходная ошибка отдельно воспроизведена и отражена в отчёте.
- [x] Нет скрытых изменений в других слоях, незаписанных допущений или открытых блокеров. Результаты исполнения отделены от ручной приёмки игры.

## Self-containment check

Граница работы — engine, 5 файлов (включая тест). Входные условия задают предшественники, наблюдаемый результат указан в Tests.

Используемая схема из зависимых карточек. Motion. `DockMotion.Evaluate(DockPermit permit, ImmutableArray<DockInput> inputs, long toMs)` возвращает `DockResult(DockPose Pose, string Status, string? Reason, int? NearDock)`. До контакта статус flying, при первом контакте lock либо impact, при нарушении формата invalid. `DockMotion.Replay(DockPermit permit, ImmutableArray<DockInput> inputs)` доигрывает последний прямолинейный участок до первого контакта либо возвращает flying при остановке или отходе. Оба пути используют одну проверку.

Contracts. К существующим записям добавить необязательные init-свойства `DialogueState.Docking: DockPermit?` и `DialogueCommand.Docking: DockRequest?`, пропускать null в JSON. Предлагаемые записи `DockPermit(string AttemptId, string ShipId, string StationId, int Dock, int BusyMask, int OffsetSign, int AngleMilliDeg, int StationDegPerSec, long Fee)` и `DockRequest(string Operation, string? AttemptId, ImmutableArray<DockInput> Inputs)`. `DockInput(long AtMs, string Key, int? SpeedTenths = null)`. Команды идут через Choose в том же InstanceId с текущей ExpectedRevision. Начало ручного захода — accept_fee с manual и пустым журналом, подтверждение — accept_fee с finish и журналом. Повтор — accept_fee с retry, выход — refuse_fee с cancel. Для повторного делегирования предусмотрен auto. Во всех операциях после выдачи обязателен AttemptId. Не передавать итог захвата или стоимость от клиента.

## Исполнение

Проводить контрольные точки главы через проверяемый журнал без установки флага стоянки

Debug build, scoped dotnet format whitespace, проверка diff и границ слоёв выполнены. Тесты на момент коммита NOT RUN до проверки истории по Tests. Окно проверяет оператор.

Проверено в составе истории. [Реестр](../../Tickets.md).
