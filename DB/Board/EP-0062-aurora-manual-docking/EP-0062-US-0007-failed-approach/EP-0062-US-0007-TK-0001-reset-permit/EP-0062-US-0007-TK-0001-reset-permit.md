---
epic: EP-0062-aurora-manual-docking
story: EP-0062-US-0007-failed-approach
ticket: EP-0062-US-0007-TK-0001-reset-permit
title: "Повторить заход или отозвать разрешение без расчёта"
stage: implemented
approval: workflow
layer: engine
test_project: tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj
depends_on: [EP-0062-US-0006-TK-0005-commit]
files_touched: 3
serves: [AC-01, AC-02, AC-03]
created: 2026-12-29T17:28:41Z
revision: 1
---

# Повторить заход или отозвать разрешение без расчёта

## Why

После ошибки игроку нужен безопасный повтор, а старый журнал нельзя применить к новому заходу.

[История](../EP-0062-US-0007-failed-approach.md) · [Эпик](../../Documentation.md)

## Decisions

Владелец утвердил истории одним сообщением, зарегистрированным 2026-12-29T17:21:15Z.

> утверждаю все истории. сделай для них тикеты. в автономном режиме

## Assumptions

A2 / G2. Взрыв означает провал попытки, а не гибель героя.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.DockPermit.cs` | Вводится в EP-0062-US-0002-TK-0002-berth | Обработать retry и cancel с проверкой владельца |
| `src/DeepSpaceSaga.Engine/Dialogue/SimulationEngine.Dialogue.cs` | Проверка владельца и ревизии, подготовка выбора на 373, применение на 397–413 (`src/DeepSpaceSaga.Engine/Dialogue/SimulationEngine.Dialogue.cs:344`) | Завершить отмену через ветвь отказа, вернуть обновлённый кадр при повторе |
| `tests/DeepSpaceSaga.Engine.Tests/Dock71Tests.cs` | Предлагаемый новый файл | Добавить сценарий StaleFinishCannotDockAfterRetry и его граничные случаи |

Предшественники — [EP-0062-US-0006-TK-0005-commit](../../EP-0062-US-0006-capture/EP-0062-US-0006-TK-0005-commit/EP-0062-US-0006-TK-0005-commit.md).

## Public API after the change

No API change

## Implementation steps

1. Принять retry только в активной попытке. Сохранить корабль, тариф, номер дока и занятость, заменить угол, скорость и идентификатор попытки, увеличить ревизию без изменения календаря. Не гарантировать различие двух случайных результатов.
2. При cancel снять допуск через штатный отказ и оставить корабль в космосе. При недействительном доступе не выдавать новый, разрешить безопасный выход. Повторные команды и поздний finish отвергнуть без повторного эффекта.

## Out of scope

Не уничтожать корабль кампании, не списывать груз, топливо или штраф за аварию. Изменения ограничены таблицей Code context.

## Invariants

Повтор не оплачивает стоянку. Отказ и потеря допуска без удара не запускают взрыв. Основание — `D:/DeepSpaceSaga/Prototypes/AuroraDockingLab/flight.js:169-186,190-194`.

## Tests

Проект `tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj`. Новый сценарий `DeepSpaceSaga.Engine.Tests.Dock71Tests.StaleFinishCannotDockAfterRetry` проверяет вклад тикета в AC-01, AC-02, AC-03. Сравнить балансы, груз, FirstDocked и время мира до и после нескольких повторов. Старый finish не срабатывает. После отмены возможен свежий запрос в радиусе и при действующей тяге.

Будущая проверка из корня DSS. Ограничить дерево каждого процесса 300000 мс. Использовать отдельный run и сохранить вывод проверки в нём, если нужен файл.

```powershell
$run = 'D:/DeepSpaceSaga/artifacts/validation/EP-0062-US-0007-TK-0001-reset-permit/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -Force | Out-Null
$env:ArtifactsPath = "$run/build"
dotnet build tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj -c Debug
if ($LASTEXITCODE -ne 0) { throw "build" }
dotnet format src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj --no-restore --verify-no-changes --include src/DeepSpaceSaga.Engine/SimulationEngine.DockPermit.cs src/DeepSpaceSaga.Engine/Dialogue/SimulationEngine.Dialogue.cs
if ($LASTEXITCODE -ne 0) { throw "format" }
dotnet format tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj --no-restore --verify-no-changes --include tests/DeepSpaceSaga.Engine.Tests/Dock71Tests.cs
if ($LASTEXITCODE -ne 0) { throw "format" }
dotnet test tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj -c Debug --no-build --filter "FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Dock71Tests.StaleFinishCannotDockAfterRetry" --results-directory "$run/results"
if ($LASTEXITCODE -ne 0) { throw "test" }
```

## Definition of Done

- [x] AC-01 · В момент удара показать вспышку в месте контакта, конкретную причину и коррекцию. При остановке, отказе или потере допуска вспышки нет.
- [x] AC-02 · Повторить заход с тем же доком, новым углом и скоростью, без сбора, сюжетного продвижения и перезапуска главы.
- [x] AC-03 · Выйти в космос, снова запросить разрешение. Отложенные команды старого захода не должны изменить новый.
- [x] Вклад в критерии проверен сценарием `StaleFinishCannotDockAfterRetry` по ожидаемому результату выше. Фильтр действительно выбрал тест.
- [x] Выполнены шаги в разрешённых файлах. Проверены diff, контракт и инварианты. Сборка и форматирование успешны либо исходная ошибка отдельно воспроизведена и отражена в отчёте.
- [x] Нет скрытых изменений в других слоях, незаписанных допущений или открытых блокеров. Результаты исполнения отделены от ручной приёмки игры.

## Self-containment check

Граница работы — engine, 3 файла с учётом теста. Входные условия задают предшественники, наблюдаемый результат указан в Tests.

Используемая схема из зависимых карточек. Contracts. К существующим записям добавить необязательные init-свойства `DialogueState.Docking: DockPermit?` и `DialogueCommand.Docking: DockRequest?`, пропускать null в JSON. Предлагаемые записи `DockPermit(string AttemptId, string ShipId, string StationId, int Dock, int BusyMask, int OffsetSign, int AngleMilliDeg, int StationDegPerSec, long Fee)` и `DockRequest(string Operation, string? AttemptId, ImmutableArray<DockInput> Inputs)`. `DockInput(long AtMs, string Key, int? SpeedTenths = null)`. Команды идут через Choose в том же InstanceId с текущей ExpectedRevision. Начало ручного захода — accept_fee с manual и пустым журналом, подтверждение — accept_fee с finish и журналом. Повтор — accept_fee с retry, выход — refuse_fee с cancel. Для повторного делегирования предусмотрен auto. Во всех операциях после выдачи обязателен AttemptId. Не передавать итог захвата или стоимость от клиента.

## Исполнение

Проверять идентичность при повторе и отзыве, сохранять место и менять ревизию

Debug build, scoped dotnet format whitespace, проверка diff и границ слоёв выполнены. Тесты на момент коммита NOT RUN до проверки истории по Tests. Окно проверяет оператор.

Проверено в составе истории. [Реестр](../../Tickets.md).
