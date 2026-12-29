---
epic: EP-0062-aurora-manual-docking
story: EP-0062-US-0001-port-guidance
ticket: EP-0062-US-0001-TK-0001-arrival-lines
title: "Объяснить ручной заход в репликах диспетчера"
stage: implemented
approval: workflow
layer: content-data
test_project: tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj
depends_on: []
files_touched: 3
serves: [AC-01]
created: 2026-12-29T17:28:41Z
revision: 1
---

# Объяснить ручной заход в репликах диспетчера

## Why

Обещание автоматического подхвата противоречит первому ручному заходу.

[История](../EP-0062-US-0001-port-guidance.md) · [Эпик](../../Documentation.md)

## Decisions

Владелец утвердил истории одним сообщением, зарегистрированным 2026-12-29T17:21:15Z.

> утверждаю все истории. сделай для них тикеты. в автономном режиме

## Assumptions

Сохранить последовательность действий и предельную дистанцию карты.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Locale/Russian.json` | Инструкции диспетчера и ответ порта, строки 131–150 (`src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Locale/Russian.json:131`) | Исправить arrival.guide, steps, Dock.Request, Dock.First и реплику согласия |
| `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Locale/English.json` | Английская пара ключей прибытия и разрешения, строки 131–150 (`src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Locale/English.json:131`) | Согласовать те же ветви и подписи на английском |
| `tests/DeepSpaceSaga.Client.Tests/Dock11Tests.cs` | Предлагаемый новый файл | Добавить сценарий FirstCallExplainsManualEntry и его граничные случаи |

Предшественники — none.

## Public API after the change

No API change

## Implementation steps

1. Сохранить действующие идентификаторы, параметры имени, зону 200 км и порядок двух синхронизаций. Развести запуск времени на карте и старт манёвра после согласия.
2. Объяснить, что диспетчер назначит шлюз, пилот выполнит первый заход вручную и протокол будет доступен после успеха. Сохранить явный отказ. Проверить обе локали и ограничение ширины панели.

## Out of scope

Не запускать стыковку с карты без допуска и не изменять способ движения на системной карте. Изменения ограничены таблицей Code context.

## Invariants

Карту ведут текущая цель, тяга и подтверждённые команды. Подсказка не запускает двигатель. Основание — `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.AuroraDock.cs:25-54`.

## Tests

Проект `tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj`. Новый сценарий `DeepSpaceSaga.Client.Tests.Dock11Tests.FirstCallExplainsManualEntry` проверяет вклад тикета в AC-01. Одинаковые ключи и подстановки RU/EN, текст первого обращения содержит следующий шаг, не обещает немедленную стоянку. Для контрольного примера использовать проверки AuroraDockHintTests.cs:10–19.

Будущая проверка из корня DSS. Ограничить дерево каждого процесса 300000 мс. Использовать отдельный run и сохранить вывод проверки в нём, если нужен файл.

```powershell
$run = 'D:/DeepSpaceSaga/artifacts/validation/EP-0062-US-0001-TK-0001-arrival-lines/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -Force | Out-Null
$env:ArtifactsPath = "$run/build"
dotnet build tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -c Debug
if ($LASTEXITCODE -ne 0) { throw "build" }
dotnet format tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --no-restore --verify-no-changes --include tests/DeepSpaceSaga.Client.Tests/Dock11Tests.cs
if ($LASTEXITCODE -ne 0) { throw "format" }
dotnet test tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -c Debug --no-build --filter "FullyQualifiedName=DeepSpaceSaga.Client.Tests.Dock11Tests.FirstCallExplainsManualEntry" --results-directory "$run/results"
if ($LASTEXITCODE -ne 0) { throw "test" }
```

## Definition of Done

- [x] AC-01 · Дойти от arrival до доступной команды запроса с корректными репликами RU/EN и без обещания немедленного подхвата.
- [x] Вклад в критерии проверен сценарием `FirstCallExplainsManualEntry` по ожидаемому результату выше. Фильтр действительно выбрал тест.
- [x] Выполнены шаги в разрешённых файлах. Проверены diff, контракт и инварианты. Сборка и форматирование успешны либо исходная ошибка отдельно воспроизведена и отражена в отчёте.
- [x] Нет скрытых изменений в других слоях, незаписанных допущений или открытых блокеров. Результаты исполнения отделены от ручной приёмки игры.

## Self-containment check

Граница работы — content-data, 3 файла с учётом теста. Входные условия задают предшественники, наблюдаемый результат указан в Tests.

## Исполнение

Объяснить ручной заход и момент передачи протокола в RU и EN

Debug build, scoped dotnet format whitespace, проверка diff и границ слоёв выполнены. Тесты на момент коммита NOT RUN до проверки истории по Tests. Окно проверяет оператор.

Проверено в составе истории. [Реестр](../../Tickets.md).
