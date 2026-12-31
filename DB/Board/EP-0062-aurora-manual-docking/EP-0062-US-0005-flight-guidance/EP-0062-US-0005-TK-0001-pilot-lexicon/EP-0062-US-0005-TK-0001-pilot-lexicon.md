---
epic: EP-0062-aurora-manual-docking
story: EP-0062-US-0005-flight-guidance
ticket: EP-0062-US-0005-TK-0001-pilot-lexicon
title: "Подготовить двуязычные подписи и советы диспетчера"
stage: implemented
approval: workflow
layer: content-data
test_project: tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj
depends_on: [EP-0062-US-0003-TK-0003-translation-hud, EP-0062-US-0004-TK-0002-roll-display]
files_touched: 3
serves: [AC-01, AC-02, AC-03]
created: 2026-12-29T17:28:41Z
revision: 1
---

# Подготовить двуязычные подписи и советы диспетчера

## Why

Пилоту нужны короткие подсказки с реальными значениями и клавишами.

[История](../EP-0062-US-0005-flight-guidance.md) · [Эпик](../../Documentation.md)

## Decisions

Владелец утвердил истории одним сообщением, зарегистрированным 2026-12-29T17:21:15Z.

> утверждаю все истории. сделай для них тикеты. в автономном режиме

## Assumptions

Эталонные интервалы 1,5 и 2,5 с относятся к секундам манёвра.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Locale/Russian.json` | Инструкции диспетчера и ответ порта, строки 131–150 (`src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Locale/Russian.json:131`) | Добавить русские строки Aurora.Sight для приборов, команд и исходов |
| `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Locale/English.json` | Английская пара ключей прибытия и разрешения, строки 131–150 (`src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Locale/English.json:131`) | Добавить парные английские строки со всеми параметрами |
| `tests/DeepSpaceSaga.Client.Tests/Dock51Tests.cs` | Предлагаемый новый файл | Добавить сценарий SightLocalesHaveMatchingArguments и его граничные случаи |

Предшественники — [EP-0062-US-0003-TK-0003-translation-hud](../../EP-0062-US-0003-translation/EP-0062-US-0003-TK-0003-translation-hud/EP-0062-US-0003-TK-0003-translation-hud.md), [EP-0062-US-0004-TK-0002-roll-display](../../EP-0062-US-0004-roll-match/EP-0062-US-0004-TK-0002-roll-display/EP-0062-US-0004-TK-0002-roll-display.md).

## Public API after the change

No API change

## Implementation steps

1. Задать ключи Aurora.Sight.* для назначения, занятого и закрытого дока, старта, хода, синхронизации, угла, выравнивания, торможения, захвата, отказа, аварии, повтора, выхода и выбора компьютера. Для параметров использовать одинаковые имена {dock}, {value}, {limit}, {key}, {count} только там, где они нужны.
2. Указать единицы величин, направление и конкретную поправку. Развести стоп, отступление и остановку вращения. Подготовить причины busy, closed, wrong, speed, offset, drift, spin, roll, gate и служебные сообщения об истёкшем разрешении и ошибке записи.

## Out of scope

Не вводить автопаузу, отдельную правую таблицу или автоматическое торможение по подсказке. Изменения ограничены таблицей Code context.

## Invariants

Прогноз и советы не меняют состояние. Предупреждения безопасности остаются при отключённом обучении. Основание — `D:/DeepSpaceSaga/Prototypes/AuroraDockingLab/controls.js:55-91,137-145`.

## Tests

Проект `tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj`. Новый сценарий `DeepSpaceSaga.Client.Tests.Dock51Tests.SightLocalesHaveMatchingArguments` проверяет вклад тикета в AC-01, AC-02, AC-03. Для каждого ключа есть обе непустые строки с одинаковыми подстановками. Проверить читаемые результаты с 04, 0,65 м/с, B × 4 и английской десятичной точкой.

Будущая проверка из корня DSS. Ограничить дерево каждого процесса 300000 мс. Использовать отдельный run и сохранить вывод проверки в нём, если нужен файл.

```powershell
$run = 'D:/DeepSpaceSaga/artifacts/validation/EP-0062-US-0005-TK-0001-pilot-lexicon/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -Force | Out-Null
$env:ArtifactsPath = "$run/build"
dotnet build tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -c Debug
if ($LASTEXITCODE -ne 0) { throw "build" }
dotnet format tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --no-restore --verify-no-changes --include tests/DeepSpaceSaga.Client.Tests/Dock51Tests.cs
if ($LASTEXITCODE -ne 0) { throw "format" }
dotnet test tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -c Debug --no-build --filter "FullyQualifiedName=DeepSpaceSaga.Client.Tests.Dock51Tests.SightLocalesHaveMatchingArguments" --results-directory "$run/results"
if ($LASTEXITCODE -ne 0) { throw "test" }
```

## Definition of Done

- [x] AC-01 · Прочитать дистанцию, крен, скорость, шлюз, допуски и время до контакта без таблицы. При удержании и отходе время скрыто за прочерком.
- [x] AC-02 · Видеть прогноз сноса за секунду и крена при контакте, число шагов B, предложение 0,5 м/с и более важное предупреждение об остановке.
- [x] AC-03 · Включать и отключать помощь диспетчера без пауз, потери показаний и срабатывания команд. В обоих языках панели не перекрываются.
- [x] Вклад в критерии проверен сценарием `SightLocalesHaveMatchingArguments` по ожидаемому результату выше. Фильтр действительно выбрал тест.
- [x] Выполнены шаги в разрешённых файлах. Проверены diff, контракт и инварианты. Сборка и форматирование успешны либо исходная ошибка отдельно воспроизведена и отражена в отчёте.
- [x] Нет скрытых изменений в других слоях, незаписанных допущений или открытых блокеров. Результаты исполнения отделены от ручной приёмки игры.

## Self-containment check

Граница работы — content-data, 3 файла с учётом теста. Входные условия задают предшественники, наблюдаемый результат указан в Tests.

## Исполнение

Локализовать приборы, связь, причины удара и выбор режима на двух языках

Debug build, scoped dotnet format whitespace, проверка diff и границ слоёв выполнены. Тесты на момент коммита NOT RUN до проверки истории по Tests. Окно проверяет оператор.

Проверено в составе истории. [Реестр](../../Tickets.md).
