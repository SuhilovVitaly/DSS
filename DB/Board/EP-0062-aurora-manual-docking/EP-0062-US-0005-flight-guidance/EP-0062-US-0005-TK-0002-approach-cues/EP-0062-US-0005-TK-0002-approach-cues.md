---
epic: EP-0062-aurora-manual-docking
story: EP-0062-US-0005-flight-guidance
ticket: EP-0062-US-0005-TK-0002-approach-cues
title: "Предупредить о скорости и вывести прогноз контакта"
stage: implemented
approval: workflow
layer: client
test_project: tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj
depends_on: [EP-0062-US-0005-TK-0001-pilot-lexicon]
files_touched: 4
serves: [AC-01, AC-02]
created: 2026-12-29T17:28:41Z
revision: 1
---

# Предупредить о скорости и вывести прогноз контакта

## Why

Заход должен оставлять время на исправление скорости и угла без автоматической паузы.

[История](../EP-0062-US-0005-flight-guidance.md) · [Эпик](../../Documentation.md)

## Decisions

Владелец утвердил истории одним сообщением, зарегистрированным 2026-12-29T17:21:15Z.

> утверждаю все истории. сделай для них тикеты. в автономном режиме

## Assumptions

Эталонные интервалы 1,5 и 2,5 с относятся к секундам манёвра.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DockGuidance.cs` | Предлагаемый новый файл | Рассчитать приоритет предупреждений, прогноз и значения для приборов |
| `src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DockInstruments.cs` | Вводится в EP-0062-US-0003-TK-0003-translation-hud | Совместить подписи, прогнозные метки и нижнюю полосу с номером шлюза |
| `src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DockingView.cs` | Вводится в EP-0062-US-0002-TK-0003-ready-view | Связать показания с единым кадром визира |
| `tests/DeepSpaceSaga.Client.Tests/Dock52Tests.cs` | Предлагаемый новый файл | Добавить сценарий StopTakesPriorityOverBraking и его граничные случаи |

Предшественники — [EP-0062-US-0005-TK-0001-pilot-lexicon](../../EP-0062-US-0005-flight-guidance/EP-0062-US-0005-TK-0001-pilot-lexicon/EP-0062-US-0005-TK-0001-pilot-lexicon.md).

## Public API after the change

No API change

## Implementation steps

1. При V > 0 время равно дальности, делённой на V. Прогноз крена показывать на последних 5 м или при безопасной скорости и времени ≤ 18 с. Для бокового прогноза использовать смещение через 1 с. При V ≤ 0 скрыть прогноз контакта и вывести прочерк.
2. При времени < 2,5 с и нарушении смещения, сноса, синхронности или прогнозного крена предлагать стоп. Иначе при превышении лимита и времени ≤ 1,5 с предложить 0,5 м/с. В остальных случаях превышения показать B × (V10 − 6). Предел и номер шлюза оставить видимыми.

## Out of scope

Не вводить автопаузу, отдельную правую таблицу или автоматическое торможение по подсказке. Изменения ограничены таблицей Code context.

## Invariants

Прогноз и советы не меняют состояние. Предупреждения безопасности остаются при отключённом обучении. Основание — `D:/DeepSpaceSaga/Prototypes/AuroraDockingLab/controls.js:55-91,137-145`.

## Tests

Проект `tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj`. Новый сценарий `DeepSpaceSaga.Client.Tests.Dock52Tests.StopTakesPriorityOverBraking` проверяет вклад тикета в AC-01, AC-02. Сравнить 1,0 м/с с четырьмя шагами, границы 1,5 и 2,5 с и оба направления вращения. Проверить отсутствие бесконечности, ложного ETA и подсказок на отходе.

Будущая проверка из корня DSS. Ограничить дерево каждого процесса 300000 мс. Использовать отдельный run и сохранить вывод проверки в нём, если нужен файл.

```powershell
$run = 'D:/DeepSpaceSaga/artifacts/validation/EP-0062-US-0005-TK-0002-approach-cues/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -Force | Out-Null
$env:ArtifactsPath = "$run/build"
dotnet build tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -c Debug
if ($LASTEXITCODE -ne 0) { throw "build" }
dotnet format src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj --no-restore --verify-no-changes --include src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DockGuidance.cs src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DockInstruments.cs src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DockingView.cs
if ($LASTEXITCODE -ne 0) { throw "format" }
dotnet format tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --no-restore --verify-no-changes --include tests/DeepSpaceSaga.Client.Tests/Dock52Tests.cs
if ($LASTEXITCODE -ne 0) { throw "format" }
dotnet test tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -c Debug --no-build --filter "FullyQualifiedName=DeepSpaceSaga.Client.Tests.Dock52Tests.StopTakesPriorityOverBraking" --results-directory "$run/results"
if ($LASTEXITCODE -ne 0) { throw "test" }
```

## Definition of Done

- [x] AC-01 · Прочитать дистанцию, крен, скорость, шлюз, допуски и время до контакта без таблицы. При удержании и отходе время скрыто за прочерком.
- [x] AC-02 · Видеть прогноз сноса за секунду и крена при контакте, число шагов B, предложение 0,5 м/с и более важное предупреждение об остановке.
- [x] Вклад в критерии проверен сценарием `StopTakesPriorityOverBraking` по ожидаемому результату выше. Фильтр действительно выбрал тест.
- [x] Выполнены шаги в разрешённых файлах. Проверены diff, контракт и инварианты. Сборка и форматирование успешны либо исходная ошибка отдельно воспроизведена и отражена в отчёте.
- [x] Нет скрытых изменений в других слоях, незаписанных допущений или открытых блокеров. Результаты исполнения отделены от ручной приёмки игры.

## Self-containment check

Граница работы — client, 4 файла с учётом теста. Входные условия задают предшественники, наблюдаемый результат указан в Tests.

Используемая схема из зависимых карточек. Motion. Статические `DockMotion.Start(DockPermit permit)`, `DockMotion.Advance(DockPermit permit, DockPose pose, long toMs)`, `DockMotion.Apply(DockPermit permit, DockPose pose, DockInput input)` возвращают `DockPose`. Предлагаемая неизменяемая запись `DockPose(long AtMs, double Range, double X, double Y, int Vx10, int Vy10, int V10, double Angle, int Spin)` использует метры, десятые м/с, градусы и °/с. Начало журнала совпадает со стартом. Ключи a/d/w/s/q/e/c/b/f/stop/capture/set, только set несёт SpeedTenths.

## Исполнение

Прогнозировать вход и секундный снос с приоритетом аварийной остановки

Debug build, scoped dotnet format whitespace, проверка diff и границ слоёв выполнены. Тесты на момент коммита NOT RUN до проверки истории по Tests. Окно проверяет оператор.

Проверено в составе истории. [Реестр](../../Tickets.md).
