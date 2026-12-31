---
epic: EP-0062-aurora-manual-docking
story: EP-0062-US-0006-capture
ticket: EP-0062-US-0006-TK-0002-seal-report
title: "Показать мягкий захват и дождаться ответа порта"
stage: implemented
approval: workflow
layer: client
test_project: tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj
depends_on: [EP-0062-US-0006-TK-0001-contact, EP-0062-US-0004-TK-0002-roll-display, EP-0062-US-0005-TK-0001-pilot-lexicon]
files_touched: 4
serves: [AC-01, AC-02]
created: 2026-12-29T17:28:41Z
revision: 1
---

# Показать мягкий захват и дождаться ответа порта

## Why

Переход к стоянке нельзя определять одним окончанием анимации.

[История](../EP-0062-US-0006-capture.md) · [Эпик](../../Documentation.md)

## Decisions

Владелец утвердил истории одним сообщением, зарегистрированным 2026-12-29T17:21:15Z.

> утверждаю все истории. сделай для них тикеты. в автономном режиме

## Assumptions

A1. Подвешенная фаза переговоров владеет допуском, виден только визир. Согласие не применяет расчёт до захвата.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DockingView.cs` | Вводится в EP-0062-US-0002-TK-0003-ready-view | Остановить ввод при касании и показать фиксацию трёх замков |
| `src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DialogueScreen.cs` | Poll отслеживает ревизию и отправку, ввод на 155–240, выбор первого текста на 265, Render на 311 (`src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DialogueScreen.cs:97`) | Отправить журнал штатной командой, отслеживать ответ, обработать ошибку |
| `src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DockInstruments.cs` | Вводится в EP-0062-US-0003-TK-0003-translation-hud | Отобразить ход фиксации и ожидание подтверждения |
| `tests/DeepSpaceSaga.Client.Tests/Dock62Tests.cs` | Предлагаемый новый файл | Добавить сценарий SealWaitsForAuthoritativeResult и его граничные случаи |

Предшественники — [EP-0062-US-0006-TK-0001-contact](../../EP-0062-US-0006-capture/EP-0062-US-0006-TK-0001-contact/EP-0062-US-0006-TK-0001-contact.md), [EP-0062-US-0004-TK-0002-roll-display](../../EP-0062-US-0004-roll-match/EP-0062-US-0004-TK-0002-roll-display/EP-0062-US-0004-TK-0002-roll-display.md), [EP-0062-US-0005-TK-0001-pilot-lexicon](../../EP-0062-US-0005-flight-guidance/EP-0062-US-0005-TK-0001-pilot-lexicon/EP-0062-US-0005-TK-0001-pilot-lexicon.md).

## Public API after the change

No API change

## Implementation steps

1. При контакте вызвать общий Evaluate, зафиксировать журнал и положение. Только при lock показать мягкий захват на 1,45 с и блокировать новые импульсы. Передать один finish для текущего экземпляра и ревизии после фиксации. Ветвь impact не посылает успех.
2. Принять переход только через подтверждённое состояние сессии. При ошибке записи разрешить повтор одной и той же отправки с тем же CommandId. При устаревшей ревизии заменить старое представление актуальным и не проигрывать успех.

## Out of scope

Не выдавать стоянку по сигналу интерфейса. Не менять тариф станции и порядок последующих сцен. Изменения ограничены таблицей Code context.

## Invariants

Переход к первому визиту происходит только после стоянки на SPC-0002. Финансовая операция и сюжет не дублируются. Основание — `src/DeepSpaceSaga.Engine/SimulationEngine.StoryFlow.cs:74-80,264-281`.

## Tests

Проект `tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj`. Новый сценарий `DeepSpaceSaga.Client.Tests.Dock62Tests.SealWaitsForAuthoritativeResult` проверяет вклад тикета в AC-01, AC-02. На границе последнего кадра замков одна команда, при медленном ответе повторного ввода нет. На отказе отсутствуют доступ в порт и ложная надпись об успехе. Повтор отправки сохраняет исходный идентификатор.

Будущая проверка из корня DSS. Ограничить дерево каждого процесса 300000 мс. Использовать отдельный run и сохранить вывод проверки в нём, если нужен файл.

```powershell
$run = 'D:/DeepSpaceSaga/artifacts/validation/EP-0062-US-0006-TK-0002-seal-report/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -Force | Out-Null
$env:ArtifactsPath = "$run/build"
dotnet build tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -c Debug
if ($LASTEXITCODE -ne 0) { throw "build" }
dotnet format src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj --no-restore --verify-no-changes --include src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DockingView.cs src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DialogueScreen.cs src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DockInstruments.cs
if ($LASTEXITCODE -ne 0) { throw "format" }
dotnet format tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --no-restore --verify-no-changes --include tests/DeepSpaceSaga.Client.Tests/Dock62Tests.cs
if ($LASTEXITCODE -ne 0) { throw "format" }
dotnet test tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -c Debug --no-build --filter "FullyQualifiedName=DeepSpaceSaga.Client.Tests.Dock62Tests.SealWaitsForAuthoritativeResult" --results-directory "$run/results"
if ($LASTEXITCODE -ne 0) { throw "test" }
```

## Definition of Done

- [x] AC-01 · При первом пересечении плоскости ворот проверить назначение, открытие, смещение, снос, скорость, угол и синхронность независимо от частоты кадров.
- [x] AC-02 · Видеть мягкий захват и три замка. До подтверждения игры нет стоянки или доступа к услугам.
- [x] Вклад в критерии проверен сценарием `SealWaitsForAuthoritativeResult` по ожидаемому результату выше. Фильтр действительно выбрал тест.
- [x] Выполнены шаги в разрешённых файлах. Проверены diff, контракт и инварианты. Сборка и форматирование успешны либо исходная ошибка отдельно воспроизведена и отражена в отчёте.
- [x] Нет скрытых изменений в других слоях, незаписанных допущений или открытых блокеров. Результаты исполнения отделены от ручной приёмки игры.

## Self-containment check

Граница работы — client, 4 файла с учётом теста. Входные условия задают предшественники, наблюдаемый результат указан в Tests.

Используемая схема из зависимых карточек. Motion. `DockMotion.Evaluate(DockPermit permit, ImmutableArray<DockInput> inputs, long toMs)` возвращает `DockResult(DockPose Pose, string Status, string? Reason, int? NearDock)`. До контакта статус flying, при первом контакте lock либо impact, при нарушении формата invalid. `DockMotion.Replay(DockPermit permit, ImmutableArray<DockInput> inputs)` доигрывает последний прямолинейный участок до первого контакта либо возвращает flying при остановке или отходе. Оба пути используют одну проверку.

Contracts. К существующим записям добавить необязательные init-свойства `DialogueState.Docking: DockPermit?` и `DialogueCommand.Docking: DockRequest?`, пропускать null в JSON. Предлагаемые записи `DockPermit(string AttemptId, string ShipId, string StationId, int Dock, int BusyMask, int OffsetSign, int AngleMilliDeg, int StationDegPerSec, long Fee)` и `DockRequest(string Operation, string? AttemptId, ImmutableArray<DockInput> Inputs)`. `DockInput(long AtMs, string Key, int? SpeedTenths = null)`. Команды идут через Choose в том же InstanceId с текущей ExpectedRevision. Начало ручного захода — accept_fee с manual и пустым журналом, подтверждение — accept_fee с finish и журналом. Повтор — accept_fee с retry, выход — refuse_fee с cancel. Для повторного делегирования предусмотрен auto. Во всех операциях после выдачи обязателен AttemptId. Не передавать итог захвата или стоимость от клиента.

## Исполнение

Блокировать импульсы на контакте и отправлять журнал один раз через 1450 мс

Debug build, scoped dotnet format whitespace, проверка diff и границ слоёв выполнены. Тесты на момент коммита NOT RUN до проверки истории по Tests. Окно проверяет оператор.

Проверено в составе истории. [Реестр](../../Tickets.md).
