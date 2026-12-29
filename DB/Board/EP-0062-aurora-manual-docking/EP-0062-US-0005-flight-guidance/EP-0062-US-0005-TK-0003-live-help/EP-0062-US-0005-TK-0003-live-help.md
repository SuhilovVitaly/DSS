---
epic: EP-0062-aurora-manual-docking
story: EP-0062-US-0005-flight-guidance
ticket: EP-0062-US-0005-TK-0003-live-help
title: "Подсказывать одну поправку без остановки полёта"
stage: implemented
approval: workflow
layer: client
test_project: tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj
depends_on: [EP-0062-US-0005-TK-0002-approach-cues]
files_touched: 5
serves: [AC-01, AC-02, AC-03]
created: 2026-12-29T17:28:41Z
revision: 1
---

# Подсказывать одну поправку без остановки полёта

## Why

Новичку нужна рекомендация в момент ошибки, опытному игроку достаточно приборов.

[История](../EP-0062-US-0005-flight-guidance.md) · [Эпик](../../Documentation.md)

## Decisions

Владелец утвердил истории одним сообщением, зарегистрированным 2026-12-29T17:21:15Z.

> утверждаю все истории. сделай для них тикеты. в автономном режиме

## Assumptions

Эталонные интервалы 1,5 и 2,5 с относятся к секундам манёвра.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DockGuidance.cs` | Вводится в EP-0062-US-0005-TK-0002-approach-cues | Выбирать одно адресное действие с учётом уже набранной скорости |
| `src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DockingView.cs` | Вводится в EP-0062-US-0002-TK-0003-ready-view | Показать связь снизу слева и отключаемые реплики |
| `src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DockControls.cs` | Вводится в EP-0062-US-0003-TK-0002-one-press | Подсвечивать рекомендуемую кнопку, обработать переключатель помощи |
| `src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DockInstruments.cs` | Вводится в EP-0062-US-0003-TK-0003-translation-hud | Согласовать поля и размер текста с панелями и видимыми границами |
| `tests/DeepSpaceSaga.Client.Tests/Dock53Tests.cs` | Предлагаемый новый файл | Добавить сценарий HelpToggleNeverStopsFlight и его граничные случаи |

Предшественники — [EP-0062-US-0005-TK-0002-approach-cues](../../EP-0062-US-0005-flight-guidance/EP-0062-US-0005-TK-0002-approach-cues/EP-0062-US-0005-TK-0002-approach-cues.md).

## Public API after the change

No API change

## Implementation steps

1. Приоритет отдать сигналу стоп и торможению, затем гашению сноса у центра, совмещению замков, синхронизации и коррекции по X/Y. Не советовать повтор импульса, когда корабль уже движется к цели. Короткий ответ выбранного дока не меняет назначение.
2. При скрытой помощи оставить допуски, скорость, сигналы опасности и управление. Развести панели по краям, номер шлюза над входной полосой. Проверять границы текста и кнопок на двух языках, без растяжения круглого визира.

## Out of scope

Не вводить автопаузу, отдельную правую таблицу или автоматическое торможение по подсказке. Изменения ограничены таблицей Code context.

## Invariants

Прогноз и советы не меняют состояние. Предупреждения безопасности остаются при отключённом обучении. Основание — `D:/DeepSpaceSaga/Prototypes/AuroraDockingLab/controls.js:55-91,137-145`.

## Tests

Проект `tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj`. Новый сценарий `DeepSpaceSaga.Client.Tests.Dock53Tests.HelpToggleNeverStopsFlight` проверяет вклад тикета в AC-01, AC-02, AC-03. На 1366×768, 1920×1080 и 3440×1440 сравнить границы элементов. Один поток команд при включённых и выключенных советах даёт те же координаты и время. Проверить смену подсказки при встречном импульсе.

Будущая проверка из корня DSS. Ограничить дерево каждого процесса 300000 мс. Использовать отдельный run и сохранить вывод проверки в нём, если нужен файл.

```powershell
$run = 'D:/DeepSpaceSaga/artifacts/validation/EP-0062-US-0005-TK-0003-live-help/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -Force | Out-Null
$env:ArtifactsPath = "$run/build"
dotnet build tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -c Debug
if ($LASTEXITCODE -ne 0) { throw "build" }
dotnet format src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj --no-restore --verify-no-changes --include src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DockGuidance.cs src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DockingView.cs src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DockControls.cs src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DockInstruments.cs
if ($LASTEXITCODE -ne 0) { throw "format" }
dotnet format tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --no-restore --verify-no-changes --include tests/DeepSpaceSaga.Client.Tests/Dock53Tests.cs
if ($LASTEXITCODE -ne 0) { throw "format" }
dotnet test tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -c Debug --no-build --filter "FullyQualifiedName=DeepSpaceSaga.Client.Tests.Dock53Tests.HelpToggleNeverStopsFlight" --results-directory "$run/results"
if ($LASTEXITCODE -ne 0) { throw "test" }
```

## Definition of Done

- [x] AC-01 · Прочитать дистанцию, крен, скорость, шлюз, допуски и время до контакта без таблицы. При удержании и отходе время скрыто за прочерком.
- [x] AC-02 · Видеть прогноз сноса за секунду и крена при контакте, число шагов B, предложение 0,5 м/с и более важное предупреждение об остановке.
- [x] AC-03 · Включать и отключать помощь диспетчера без пауз, потери показаний и срабатывания команд. В обоих языках панели не перекрываются.
- [x] Вклад в критерии проверен сценарием `HelpToggleNeverStopsFlight` по ожидаемому результату выше. Фильтр действительно выбрал тест.
- [x] Выполнены шаги в разрешённых файлах. Проверены diff, контракт и инварианты. Сборка и форматирование успешны либо исходная ошибка отдельно воспроизведена и отражена в отчёте.
- [x] Нет скрытых изменений в других слоях, незаписанных допущений или открытых блокеров. Результаты исполнения отделены от ручной приёмки игры.

## Self-containment check

Граница работы — client, 5 файлов (включая тест). Входные условия задают предшественники, наблюдаемый результат указан в Tests.

## Исполнение

Выбирать одну поправку и сохранять приборы при отключении подсказок

Debug build, scoped dotnet format whitespace, проверка diff и границ слоёв выполнены. Тесты на момент коммита NOT RUN до проверки истории по Tests. Окно проверяет оператор.

Проверено в составе истории. [Реестр](../../Tickets.md).
