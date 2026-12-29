---
epic: EP-0062-aurora-manual-docking
story: EP-0062-US-0009-resume
ticket: EP-0062-US-0009-TK-0001-restore-permit
title: "Проверить допуск при загрузке мира"
stage: implemented
approval: workflow
layer: engine
test_project: tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj
depends_on: [EP-0062-US-0008-TK-0001-protocol, EP-0062-US-0007-TK-0001-reset-permit, EP-0062-US-0008-TK-0002-mode-choice]
files_touched: 4
serves: [AC-01, AC-02, AC-03]
created: 2026-12-29T17:28:41Z
revision: 1
---

# Проверить допуск при загрузке мира

## Why

Сохранение на финальном участке не должно порождать второй бросок, захват или переход к услугам.

[История](../EP-0062-US-0009-resume.md) · [Эпик](../../Documentation.md)

## Decisions

Владелец утвердил истории одним сообщением, зарегистрированным 2026-12-29T17:21:15Z.

> утверждаю все истории. сделай для них тикеты. в автономном режиме

## Assumptions

A3. Журнал до отправки finish находится в текущем сеансе управления. Незавершённый заход восстанавливается с исходной позиции, без записи на каждый импульс.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.cs` | Загрузка и проверка кадра перед публикацией на 558–564, снимок на 1010 (`src/DeepSpaceSaga.Engine/SimulationEngine.cs:558`) | Проверить согласованность допущенного захода до принятия кандидата загрузки |
| `src/DeepSpaceSaga.Engine/Dialogue/SimulationEngine.Dialogue.cs` | Проверка владельца и ревизии, подготовка выбора на 373, применение на 397–413 (`src/DeepSpaceSaga.Engine/Dialogue/SimulationEngine.Dialogue.cs:344`) | Валидировать разрешение как часть активного кадра, включить события стыковки в запрос контрольной записи |
| `src/DeepSpaceSaga.Engine/SimulationEngine.DockPermit.cs` | Вводится в EP-0062-US-0002-TK-0002-berth | Проверить инварианты восстановленного допуска без повторного выбора |
| `tests/DeepSpaceSaga.Engine.Tests/Dock91Tests.cs` | Предлагаемый новый файл | Добавить сценарий RestoredPermitIsBoundToItsWorld и его граничные случаи |

Предшественники — [EP-0062-US-0008-TK-0001-protocol](../../EP-0062-US-0008-return-assist/EP-0062-US-0008-TK-0001-protocol/EP-0062-US-0008-TK-0001-protocol.md), [EP-0062-US-0007-TK-0001-reset-permit](../../EP-0062-US-0007-failed-approach/EP-0062-US-0007-TK-0001-reset-permit/EP-0062-US-0007-TK-0001-reset-permit.md), [EP-0062-US-0008-TK-0002-mode-choice](../../EP-0062-US-0008-return-assist/EP-0062-US-0008-TK-0002-mode-choice/EP-0062-US-0008-TK-0002-mode-choice.md).

## Public API after the change

No API change

## Implementation steps

1. Разрешить Docking только у активного кадра freeport/permit Aurora v2 в остановленном мире. Проверить владельца, ревизию, корабль в космосе, станцию, текущий тариф, номер, маску двух занятых доков, знак, угол и список скоростей. Не доверять сохранённому праву автоматической стыковки. Отклонить невалидный кандидат до замены сессии.
2. Хранить допуск в активном кадре. До подтверждённого завершения загружать неподвижную готовность с теми же исходными данными. Для прежнего формата без допуска оставить старую проверку кадра. Для нового согласия, повтора, отказа и завершения Aurora v2 запрашивать контрольную запись через QueueDialogueCommand, не переопределять принадлежность остальных сцен.

## Out of scope

Не сохранять каждый кадр или каждый импульс. Не менять публичный сценарий Demo и существующий откат первой стоянки. Изменения ограничены таблицей Code context.

## Invariants

Старые владельцы сохранений сохраняются. Ошибка записи не даёт права на вторую стоянку. Основание — `DB/Documentation/01-Requirements/EngineRequirements.md:7,18,167`.

## Tests

Проект `tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj`. Новый сценарий `DeepSpaceSaga.Engine.Tests.Dock91Tests.RestoredPermitIsBoundToItsWorld` проверяет вклад тикета в AC-01, AC-02, AC-03. Сверить снимки до согласия, после него, при логически идущем манёвре и после захвата. Подменить каждый элемент назначения, проверить отклонение. Прочесть старую стоянку, v1 и Demo без создания визира.

Будущая проверка из корня DSS. Ограничить дерево каждого процесса 300000 мс. Использовать отдельный run и сохранить вывод проверки в нём, если нужен файл.

```powershell
$run = 'D:/DeepSpaceSaga/artifacts/validation/EP-0062-US-0009-TK-0001-restore-permit/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -Force | Out-Null
$env:ArtifactsPath = "$run/build"
dotnet build tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj -c Debug
if ($LASTEXITCODE -ne 0) { throw "build" }
dotnet format src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj --no-restore --verify-no-changes --include src/DeepSpaceSaga.Engine/SimulationEngine.cs src/DeepSpaceSaga.Engine/Dialogue/SimulationEngine.Dialogue.cs src/DeepSpaceSaga.Engine/SimulationEngine.DockPermit.cs
if ($LASTEXITCODE -ne 0) { throw "format" }
dotnet format tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj --no-restore --verify-no-changes --include tests/DeepSpaceSaga.Engine.Tests/Dock91Tests.cs
if ($LASTEXITCODE -ne 0) { throw "format" }
dotnet test tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj -c Debug --no-build --filter "FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Dock91Tests.RestoredPermitIsBoundToItsWorld" --results-directory "$run/results"
if ($LASTEXITCODE -ne 0) { throw "test" }
```

## Definition of Done

- [x] AC-01 · После продолжения до захвата вернуться к безопасной готовности с тем же назначением и исходными параметрами. До согласия остаются переговоры.
- [x] AC-02 · После принятого результата загрузить одну стоянку, сохранить штатную первую контрольную точку и не списать повторно сбор при ошибке записи.
- [x] AC-03 · Прочитать прежние слоты до и после стоянки, сохранить v1 и запуск Demo. Отвергнуть противоречивые данные без замены текущего мира.
- [x] Вклад в критерии проверен сценарием `RestoredPermitIsBoundToItsWorld` по ожидаемому результату выше. Фильтр действительно выбрал тест.
- [x] Выполнены шаги в разрешённых файлах. Проверены diff, контракт и инварианты. Сборка и форматирование успешны либо исходная ошибка отдельно воспроизведена и отражена в отчёте.
- [x] Нет скрытых изменений в других слоях, незаписанных допущений или открытых блокеров. Результаты исполнения отделены от ручной приёмки игры.

## Self-containment check

Граница работы — engine, 4 файла с учётом теста. Входные условия задают предшественники, наблюдаемый результат указан в Tests.

Используемая схема из зависимых карточек. Contracts. К существующим записям добавить необязательные init-свойства `DialogueState.Docking: DockPermit?` и `DialogueCommand.Docking: DockRequest?`, пропускать null в JSON. Предлагаемые записи `DockPermit(string AttemptId, string ShipId, string StationId, int Dock, int BusyMask, int OffsetSign, int AngleMilliDeg, int StationDegPerSec, long Fee)` и `DockRequest(string Operation, string? AttemptId, ImmutableArray<DockInput> Inputs)`. `DockInput(long AtMs, string Key, int? SpeedTenths = null)`. Команды идут через Choose в том же InstanceId с текущей ExpectedRevision. Начало ручного захода — accept_fee с manual и пустым журналом, подтверждение — accept_fee с finish и журналом. Повтор — accept_fee с retry, выход — refuse_fee с cancel. Для повторного делегирования предусмотрен auto. Во всех операциях после выдачи обязателен AttemptId. Не передавать итог захвата или стоимость от клиента.

## Исполнение

Привязать разрешение к рейсу и валидировать кандидата до замены мира, сохранять команды порта

Debug build, scoped dotnet format whitespace, проверка diff и границ слоёв выполнены. Тесты на момент коммита NOT RUN до проверки истории по Tests. Окно проверяет оператор.

Проверено в составе истории. [Реестр](../../Tickets.md).
