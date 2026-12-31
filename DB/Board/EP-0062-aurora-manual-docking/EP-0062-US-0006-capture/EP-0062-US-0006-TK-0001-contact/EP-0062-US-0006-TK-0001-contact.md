---
epic: EP-0062-aurora-manual-docking
story: EP-0062-US-0006-capture
ticket: EP-0062-US-0006-TK-0001-contact
title: "Проверить первый контакт по журналу команд"
stage: implemented
approval: workflow
layer: motion
test_project: tests/DeepSpaceSaga.Motion.Tests/DeepSpaceSaga.Motion.Tests.csproj
depends_on: [EP-0062-US-0004-TK-0001-relative-roll, EP-0062-US-0003-TK-0003-translation-hud, EP-0062-US-0004-TK-0002-roll-display]
files_touched: 3
serves: [AC-01, AC-02]
created: 2026-12-29T17:28:41Z
revision: 1
---

# Проверить первый контакт по журналу команд

## Why

На малой частоте кадров корабль не должен пролетать ворота или исправлять ошибку после удара.

[История](../EP-0062-US-0006-capture.md) · [Эпик](../../Documentation.md)

## Decisions

Владелец утвердил истории одним сообщением, зарегистрированным 2026-12-29T17:21:15Z.

> утверждаю все истории. сделай для них тикеты. в автономном режиме

## Assumptions

Сравнение пределов между шагами ввода проверить на чистой функции контакта с вещественными величинами, не расширять шаг или диапазон пользовательского ввода.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Motion/DockContact.cs` | Предлагаемый новый файл | Определить первый контакт, ближайший док и причину результата |
| `src/DeepSpaceSaga.Motion/DockMotion.cs` | Вводится в EP-0062-US-0003-TK-0001-linear-motion | Разделить продвижение до события и после контакта, добавить Replay и Evaluate |
| `tests/DeepSpaceSaga.Motion.Tests/Dock61Tests.cs` | Предлагаемый новый файл | Добавить сценарий FirstIntersectionDecidesOutcome и его граничные случаи |

Предшественники — [EP-0062-US-0004-TK-0001-relative-roll](../../EP-0062-US-0004-roll-match/EP-0062-US-0004-TK-0001-relative-roll/EP-0062-US-0004-TK-0001-relative-roll.md), [EP-0062-US-0003-TK-0003-translation-hud](../../EP-0062-US-0003-translation/EP-0062-US-0003-TK-0003-translation-hud/EP-0062-US-0003-TK-0003-translation-hud.md), [EP-0062-US-0004-TK-0002-roll-display](../../EP-0062-US-0004-roll-match/EP-0062-US-0004-TK-0002-roll-display/EP-0062-US-0004-TK-0002-roll-display.md).

## Public API after the change

Motion. `DockMotion.Evaluate(DockPermit permit, ImmutableArray<DockInput> inputs, long toMs)` возвращает `DockResult(DockPose Pose, string Status, string? Reason, int? NearDock)`. До контакта статус flying, при первом контакте lock либо impact, при нарушении формата invalid. `DockMotion.Replay(DockPermit permit, ImmutableArray<DockInput> inputs)` доигрывает последний прямолинейный участок до первого контакта либо возвращает flying при остановке или отходе. Оба пути используют одну проверку.

## Implementation steps

1. На каждом линейном участке вычислять пересечение нулевой дальности до следующей команды, включая равенство. При остановке или отходе пересечения нет. На первом контакте определить соседний док по проекции смещения на повёрнутую ось ряда с шагом 5,8 м. Ворота своего дока полностью открыты к старту. У занятого и закрытого входа разные причины.
2. При своём доке проверить скорость ≤0,65 м/с, длину смещения ≤0,42 м, длину сноса <0,24 м/с, точное совпадение оборотов и модуль ошибки ≤6°. Работать с исходными величинами. Сохранить причину и состояние контакта, не применять последующие импульсы.
3. Проверить порядок, типы, отрицательное время, переполнение, некорректный set, пустой и повреждённый журнал. Вычислять аналитически по числу действий. На Replay не использовать время или координаты результата от клиента.

## Out of scope

Не выдавать стоянку по сигналу интерфейса. Не менять тариф станции и порядок последующих сцен. Изменения ограничены таблицей Code context.

## Invariants

Переход к первому визиту происходит только после стоянки на SPC-0002. Финансовая операция и сюжет не дублируются. Основание — `src/DeepSpaceSaga.Engine/SimulationEngine.StoryFlow.cs:74-80,264-281`.

## Tests

Проект `tests/DeepSpaceSaga.Motion.Tests/DeepSpaceSaga.Motion.Tests.csproj`. Новый сценарий `DeepSpaceSaga.Motion.Tests.Dock61Tests.FirstIntersectionDecidesOutcome` проверяет вклад тикета в AC-01, AC-02. Сравнить крупный шаг с мелкими. Ввести подготовленные состояния на обеих сторонах границ и точно на них, X=Y=0,31, угол на переходе 120°, остановку перед контактом, чужой док и позднюю коррекцию.

Будущая проверка из корня DSS. Ограничить дерево каждого процесса 300000 мс. Использовать отдельный run и сохранить вывод проверки в нём, если нужен файл.

```powershell
$run = 'D:/DeepSpaceSaga/artifacts/validation/EP-0062-US-0006-TK-0001-contact/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -Force | Out-Null
$env:ArtifactsPath = "$run/build"
dotnet build tests/DeepSpaceSaga.Motion.Tests/DeepSpaceSaga.Motion.Tests.csproj -c Debug
if ($LASTEXITCODE -ne 0) { throw "build" }
dotnet format src/DeepSpaceSaga.Motion/DeepSpaceSaga.Motion.csproj --no-restore --verify-no-changes --include src/DeepSpaceSaga.Motion/DockContact.cs src/DeepSpaceSaga.Motion/DockMotion.cs
if ($LASTEXITCODE -ne 0) { throw "format" }
dotnet format tests/DeepSpaceSaga.Motion.Tests/DeepSpaceSaga.Motion.Tests.csproj --no-restore --verify-no-changes --include tests/DeepSpaceSaga.Motion.Tests/Dock61Tests.cs
if ($LASTEXITCODE -ne 0) { throw "format" }
dotnet test tests/DeepSpaceSaga.Motion.Tests/DeepSpaceSaga.Motion.Tests.csproj -c Debug --no-build --filter "FullyQualifiedName=DeepSpaceSaga.Motion.Tests.Dock61Tests.FirstIntersectionDecidesOutcome" --results-directory "$run/results"
if ($LASTEXITCODE -ne 0) { throw "test" }
```

## Definition of Done

- [x] AC-01 · При первом пересечении плоскости ворот проверить назначение, открытие, смещение, снос, скорость, угол и синхронность независимо от частоты кадров.
- [x] AC-02 · Видеть мягкий захват и три замка. До подтверждения игры нет стоянки или доступа к услугам.
- [x] Вклад в критерии проверен сценарием `FirstIntersectionDecidesOutcome` по ожидаемому результату выше. Фильтр действительно выбрал тест.
- [x] Выполнены шаги в разрешённых файлах. Проверены diff, контракт и инварианты. Сборка и форматирование успешны либо исходная ошибка отдельно воспроизведена и отражена в отчёте.
- [x] Нет скрытых изменений в других слоях, незаписанных допущений или открытых блокеров. Результаты исполнения отделены от ручной приёмки игры.

## Self-containment check

Граница работы — motion, 3 файла с учётом теста. Входные условия задают предшественники, наблюдаемый результат указан в Tests.

Используемая схема из зависимых карточек. Motion. Статические `DockMotion.Start(DockPermit permit)`, `DockMotion.Advance(DockPermit permit, DockPose pose, long toMs)`, `DockMotion.Apply(DockPermit permit, DockPose pose, DockInput input)` возвращают `DockPose`. Предлагаемая неизменяемая запись `DockPose(long AtMs, double Range, double X, double Y, int Vx10, int Vy10, int V10, double Angle, int Spin)` использует метры, десятые м/с, градусы и °/с. Начало журнала совпадает со стартом. Ключи a/d/w/s/q/e/c/b/f/stop/capture/set, только set несёт SpeedTenths.

## Исполнение

Проверять первое пересечение аналитически, ограничить журнал 65536 действиями и временем Int32 мс

Debug build, scoped dotnet format whitespace, проверка diff и границ слоёв выполнены. Тесты на момент коммита NOT RUN до проверки истории по Tests. Окно проверяет оператор.

Проверено в составе истории. [Реестр](../../Tickets.md).
