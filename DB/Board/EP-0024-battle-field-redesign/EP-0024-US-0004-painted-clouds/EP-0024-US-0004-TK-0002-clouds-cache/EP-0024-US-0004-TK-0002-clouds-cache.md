---
epic: EP-0024-battle-field-redesign
story: EP-0024-US-0004-painted-clouds
ticket: EP-0024-US-0004-TK-0002-clouds-cache
title: Кэш облаков и бюджет времени
stage: approved
layer: client-ui
test_project: tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj
depends_on: [EP-0024-US-0004-TK-0001-clouds-render]
files_touched: 3
serves: [US4-AC2]
created: 2026-11-12T13:00:00Z
revision: 1
---

# Кэш облаков и бюджет времени

## Why

Шум и размытие на весь экран дорогие (R-2).

## Decisions

Применяются [D-01–D-11](../../Documentation.md#решения-пользователя). Нормативный вид — [UiSpec](../../UiSpec.md); всё, что там не названо, остаётся как в Classic на базе. Материалы — [Materials](../../Materials/README.md). Утверждение эпика пользователем — в [review log эпика](../../Documentation.md#review-log).

## Assumptions

A-07.

## Code context

Строки — `main` @ `d7895f73`; перед правкой сверить с текущей веткой.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/PaintedCloudLayer.cs` | отрисовка (TK-0001) | Кэш: изображение размером видимой области в пикселях устройства, ключ UiSpec §4.2, счётчик сборок `BuildCount` для тестов; освобождение при выходе из экрана. |
| `src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalBattleScreen.cs` | :135-147 владение `InteractiveAnomalyField` | Владение слоем облаков режима и его освобождение. |
| `tests/DeepSpaceSaga.Client.Tests/TacticalBattle/TabletopCloudTests.cs` | — | Повторный кадр не пересобирает кэш; смена камеры пересобирает; замер времени пересборки (информационный, с записью). |

## Public API after the change

`internal int PaintedCloudLayer.BuildCount { get; }`.

## Implementation steps

1. Добавить кэш и счётчик.
2. Освобождение ресурсов вместе с экраном.
3. Тесты и замер времени при 1920×1080.

## Out of scope

—

## Invariants

Изображение кэша не используется после смены скина.

## Tests

Проект `tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj`. Именованные проверки:

- `TabletopCloudTests`

Команды из корня DSS. Заменить `<run>` уникальным ID, создать каталог результатов заранее, ограничить дерево каждого тестового процесса 300000 ms.

```powershell
dotnet build src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj --no-restore
dotnet test tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --no-restore --filter "FullyQualifiedName~TabletopCloudTests" --results-directory "D:/DeepSpaceSaga/artifacts/validation/ep-0024/<run>/us4-tk2" --logger "trx;LogFileName=client.trx"
dotnet format whitespace src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj --no-restore --include src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/PaintedCloudLayer.cs src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalBattleScreen.cs --verify-no-changes
git diff --check
```

## Definition of Done

- Выполнены все шаги в пределах Code context (расширение scope — по EpicExecutionPrompt с записью причины в карточке).
- Для US4-AC2 записано, какую часть критерия демонстрирует тикет и каким результатом это подтверждено.
- Именованные проверки, сборка и scoped форматирование выполнены; фактические результаты и пути artifacts записаны в раздел «Исполнение».
- Соблюдены инварианты.

## Self-containment check

Ключ и бюджет — UiSpec §4.2.

## Исполнение

### Продолжение оптимизации 2026-11-12

**Итог: IMPLEMENTED / GPU gate OPEN, stage approved.** Отсечение и ограничение области обработки реализованы. Финально: движение cold7.49ms / warm≤5.3126ms, центр облака cold13.7655ms, обзор177 сгустков cold81.275ms / warm≤44.933ms. Все замеры1920×1080/S1.5 с ожиданием GPU; BuildCount9, reused=true.32/32 focused tests,46/46 native, Release build0 warnings/errors. Исходные PNG и mask blur сохранены. Статус Done не выставлен из-за превышения12ms; итог и точные artifacts — [CloudOptimization](../../CloudOptimization.md).

По запросу пользователя работа ограничена 30 минутами. Scope уточнён до изменений: `TacticalBattleCloudEvidence.cs` расширяет существующий GPU-замер сценами с видимыми аномалиями, `tools/DeepSpaceSaga.Performance/README.md` описывает замер; `DB/Documentation/04-Engineering/TacticalBattle.md` — актуальный механизм кэша. Отсечение невидимых сгустков и ограничение проходов областью с запасом размытия выполняются в разрешённом PaintedCloudLayer; цвета, шум и authoritative данные не меняются. Результат и статус будут определены по фактическим замерам с ожиданием GPU, включая первый кадр.

Расширение Code context перед реализацией: `BattleMapRenderer.cs` получает принадлежащий экрану слой; `UI/SkiaWindow.cs` передаёт существующий GRContext в RenderNative. Это необходимо для кэша в ресурсах текущего GPU-контекста, без глобального кэша и медленной CPU-пересборки в игровом окне. Headless сохраняет CPU-путь. Контекст не принадлежит слою и не освобождается им.


### Результат us4-tk2

Кэш по view/scale/clumps, GPU-context path, освобождение экраном проверены. 12 ms gate НЕ закрыт: CPU raster 1627.97/1519.05/1558.23 ms; native GPU NOT RUN. Evidence: cloud-raster-timing.json. Проба центра уточнена на максимальный видимый сгусток: глобальный максимум вне кадра; цвет ближе к тону жара, чем фону.

Проверки: 7/7 PASS; сборка Client/tests выполнена тестовой командой. Scoped whitespace и diff check PASS. Evidence: `D:/DeepSpaceSaga/artifacts/validation/ep-0024/20261112-implementation-01/us4-tk2/client.trx`, `us4-tk2-test.log`, `us4-tk2-format.log` в том же run. Самопроверка diff выполнена; это не независимое review. Native/product gates отдельно в ExecutionStatus.

## Дополнение native GPU evidence

Scope до изменения: tools/DeepSpaceSaga.Performance/TacticalBattleNativeEvidence.cs и новый TacticalBattleCloudEvidence.cs. Опциональный замер в реальном текущем GRContext: 1920x1080, фиксированная сцена движения seed1, холодная и 8 тёплых пересборок при смене камеры, ожидание GPU через Flush(true,true), затем reuse. Данные пишутся рядом с native report; production render не синхронизируется принудительно. Verified display layout: DISPLAY2 1920x1080 справа, крупнейший DISPLAY1; изолированный profile, explicit monitor и DSS_VALIDATION_SMALL_MONITOR=1 обязательны.

### Native GPU 1920×1080

Реальный OpenGL, Intel Arc 140V, монитор index1 origin(3440,0), videoMode1920x1080 (не крупнейший3440x1440). Native workflow46/46 PASS: настройки/Tabletop, движение, огонь, E/D, повтор, итог, новый бой, возврат, Save/Load. GPU completion wait включён в замер кэша: seed1/turn1/177сгустков, cold17.7917ms; warm8.5952…11.4795ms (8пересборок); reuse1.2831ms, BuildCount не растёт. Строгий12ms gate остаётся OPEN из-за первого замера; warm PASS не выдаётся за полный PASS. Native draw p95=7.2231ms, max20.0081ms; это не физический FPS.

Evidence `D:/DeepSpaceSaga/artifacts/validation/ep-0024/20261112-implementation-01/native-tabletop-1080.json`, `native-tabletop-1080-clouds.json`, `native-tabletop-1080.log`, `native-build.log`, `native-format.log`, фазовые PNG. Build0warnings/errors, scoped format/diff PASS. Самопроверка диагностического пути пройдена; физических нажатий/owner review не было.

Первый запуск остановил harness на проверке размеров: Bounds Silk исключает taskbar (1920x1032), videoMode1920x1080. Проверка исправлена на VideoMode.Resolution с fallback Bounds, как guard SkiaWindow; выбор меньшего монитора остался обязательным. Повтор успешен.


### Повтор на финальном runtime

GPU gate остаётся OPEN: cold20.609ms, warm7.8765…17.3615ms, reuse1.7412ms, BuildCount9 и reused=true. Это 177 сгустков, seed1/turn1, 1920×1080/S1.5, GPU completion wait. Новый замер не подтверждает даже стабильный warm12ms, поэтому прежний warm PASS не является текущей гарантией. Evidence: `D:/DeepSpaceSaga/artifacts/validation/ep-0024/20261112-implementation-01/final-native-tabletop-1080-clouds.json`.

### Продолжение 2026-12-02 — точность измерений GPU и стоимость масок

Расширение области до правок: tools/DeepSpaceSaga.Performance/TacticalBattleCloudEvidence.cs, tools/DeepSpaceSaga.Performance.Tests/TacticalBattleCloudEvidenceTests.cs и существующие TabletopCloudTests. Для подтверждения 12 ms требуется обнаруживать несостоявшиеся внутренние пересборки и отдельно проверять качество при оптимизации низкочастотной маски. Существующие нативные проверки и все три сцены остаются обязательными.

Уточнение области по измерениям: для карты боевых облаков отдельный нативный режим в Program/TacticalBattleNativeEvidence запускает начальный автономный бой независимо от вступительного диалога демо. GPU-маски и шейдеры вынесены в частичный класс PaintedCloudLayer.Gpu.cs. Проверяется предварительно рассчитанная таблица постоянной экранной модуляции Perlin с воспроизводимым генератором, включением в Client и попиксельным сравнением с исходным GPU-рендером. Координаты, форма, состав и цвет облаков по-прежнему рассчитываются из активного боя. Общая фикстура Ep0019Scenes сверяет поглощение с текущим кандидатом движка вместо константы старого баланса.

### Итог функциональной реализации 2026-12-02

На Intel Arc 140V при 1920×1080/S1.5 замер gpu-authored-table подтвердил 27/27 пересборок ≤12 ms с ожиданием GPU. Cold / max warm: движение 8.4274 / 7.5232 ms, центр 4.1446 / 10.0039 ms, обзор 177 сгустков 7.6528 / 9.9663 ms. В каждой сцене BuildCount=9, reused=true. Два крупных скачка выходят из 32-пиксельного запаса; после смены позиции сверено изображение с исходной GPU-отрисовкой: среднее абсолютное отклонение ≤0.193, максимум 12/9/11 по 8-битному каналу. Кэш сохраняет реальные эллипсы и направление шума, CPU использует штатную полноразмерную маску. Таблица математической модуляции 1280×720 RG88 воспроизводится нативным инструментом, SHA-256 9e00e4d34fc4247eff85b662a02120de0d2219698d1cbf8f6f4893b7dee15152. Независимое ревью выполнено; 22/22 клиентских тестов истории и 5/5 проверок стенда. Путь: D:/DeepSpaceSaga/artifacts/validation/ep-0024/20261202-cloud-review/.
