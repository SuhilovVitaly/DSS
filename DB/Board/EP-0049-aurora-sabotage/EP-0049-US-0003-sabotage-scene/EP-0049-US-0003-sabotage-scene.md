---
epic: EP-0049-aurora-sabotage
story: EP-0049-US-0003-sabotage-scene
title: "Десять секунд движения и диверсия"
stage: implemented
approval_kind: delegated-planning
dependencies: [EP-0049-US-0002-navigator-report]
created: 2026-12-12T08:10:55Z
source_request: "После снятия паузы дать капитану время управлять носителем и показать причину его гибели."
current_review: complete
revision: 2
---

# Десять секунд движения и диверсия

## Входное техническое задание

После снятия паузы дать капитану время управлять носителем и показать причину его гибели. [Решения и основания](../Documentation.md).

## User story

Движение любым курсом после доклада приближает катастрофу. Игрок узнаёт своего пленного, видит взрыв изнутри и отделение единственного шаттла. Смена кадров происходит по действию игрока. Реплики подтверждают гибель оставшейся команды.

## Acceptance criteria

- **AC-01** При непрерывном движении 2 500 мс физического времени достигаются через 10 с на 1×, 5 с на 2×, 0,1 с на 100×. После 4 с на 1×, паузы и 3 с на 2× возникает ровно одна сцена. Смена курса не обнуляет накопление, стоянка и пауза ничего не добавляют.
- **AC-02** На 2 499 мс сцены нет. При переходе порога крупным шагом остановить мир в той же позиции и в то же время, что при малых шагах. Загрузка на границе и внутри сцены восстанавливает остаток или конкретный кадр.
- **AC-03** Три разных иллюстрированных кадра идут по порядку. На первом узнаваем именно выбранный андроид. На последнем один шаттл, подтверждена гибель остальных. На паузе закрыты команды мира, автопролистывания нет.

## Completion evidence

Сравнить позицию, календарь и состояние при одном пересечении 2 499 → 3 000 и двух шагах до порога. Загрузить каждый кадр, проверить стабильность лица и последовательность.

- `Ep0049Us0003Tk0001Tests.MotionBoundary` · AC-01, AC-02 · Пройти 4 с на 1×, остановку без движения, загрузку и 3 с на 2×. Отдельно проверить 100× и перескок с 2499 на 3000 мс. Сравнить обе шкалы, позу и одиночное событие с разбитым шагом.
- `Ep0049Us0003Tk0002Tests.RestoreFrame` · AC-02, AC-03 · Открыть каждый узел, повторить доставку выбора и загрузить. На повторной доставке ревизия не растёт, кадр не перепрыгивает, ускорение и бой недоступны. Подменённый пленник отвергается.
- `Ep0049Us0003Tk0003Tests.SceneBundle` · AC-03 · По манифесту прочитать лист и JSON вне исходных папок. Проверить геометрию, различные изображения, ручной порядок трёх узлов. Визуальную проверку делает владелец отдельно.
- `Ep0049Us0003Tk0004Tests.SceneGraph` · AC-01, AC-02, AC-03 · Из course в обеих локалях выполнить motionReached и пролистать до escape. Недопустимы потеря участника, отсутствие ресурса, автоматический пропуск и возврат к докладу.
- `Ep0049Us0003Tk0005Tests.FrameIdentity` · AC-02, AC-03 · В headless-отрисовке сравнить двух разных пленных и капсулу. Текст читается при 1280×720 и 1920×1080, последний кадр не меняется от времени. Два нажатия до receipt дают один запрос.

## Non-goals

Управление новым кораблём до завершения сцены, пропуск сцены, спасение дополнительных людей.

## Invariants

Засчитывать интервалы положительной линейной скорости относительно карты, в том числе дрейф. Вращение на месте исключить. Граница равна первому физическому миллисекундному отсчёту с накоплением 2 500 мс. Субмиллисекундный остаток хранить по часам движка. Задержка доставки кадра измеряется отдельно. Прежние сессии Demo и публичная сборка сохраняют свои правила. Повторная доставка команды или загрузка не дублирует последствий.

## Dependencies

- EP-0049-US-0002-navigator-report — Штурман направляет капитана к «Авроре Х».

## Approved ticket map

| ID | Title | Layer | Dependencies | Served criteria |
|---|---|---|---|---|
| [EP-0049-US-0003-TK-0001-motion-cut](EP-0049-US-0003-TK-0001-motion-cut/EP-0049-US-0003-TK-0001-motion-cut.md) | Остановка мира точно на границе движения | engine | EP-0049-US-0002-TK-0004-map-goal | AC-01, AC-02 |
| [EP-0049-US-0003-TK-0002-scene-state](EP-0049-US-0003-TK-0002-scene-state/EP-0049-US-0003-TK-0002-scene-state.md) | Обязательная сцена с сохранением кадра | engine | EP-0049-US-0003-TK-0001-motion-cut | AC-02, AC-03 |
| [EP-0049-US-0003-TK-0003-scene-frames](EP-0049-US-0003-TK-0003-scene-frames/EP-0049-US-0003-TK-0003-scene-frames.md) | Уникальные иллюстрации катастрофы | content-data | EP-0049-US-0003-TK-0002-scene-state | AC-03 |
| [EP-0049-US-0003-TK-0004-scene-script](EP-0049-US-0003-TK-0004-scene-script/EP-0049-US-0003-TK-0004-scene-script.md) | Переход к диверсии и локализованные реплики | content-data | EP-0049-US-0003-TK-0003-scene-frames | AC-01, AC-02, AC-03 |
| [EP-0049-US-0003-TK-0005-scene-view](EP-0049-US-0003-TK-0005-scene-view/EP-0049-US-0003-TK-0005-scene-view.md) | Пленный узнаваем при любом выборе | client | EP-0049-US-0003-TK-0004-scene-script | AC-02, AC-03 |
| [EP-0049-US-0003-TK-0006-clock-rate](EP-0049-US-0003-TK-0006-clock-rate/EP-0049-US-0003-TK-0006-clock-rate.md) | Проверить физический множитель 2× | engine | EP-0049-US-0003-TK-0005-scene-view | AC-01 |
| [EP-0049-US-0003-TK-0007-motion-quarter](EP-0049-US-0003-TK-0007-motion-quarter/EP-0049-US-0003-TK-0007-motion-quarter.md) | Учитывать остаток физической миллисекунды | engine | EP-0049-US-0003-TK-0006-clock-rate | AC-01, AC-02 |
| [EP-0049-US-0003-TK-0008-modal-save](EP-0049-US-0003-TK-0008-modal-save/EP-0049-US-0003-TK-0008-modal-save.md) | Проверить целостность обязательного кадра | engine | EP-0049-US-0003-TK-0007-motion-quarter | AC-02, AC-03 |
| [EP-0049-US-0003-TK-0009-course-speeds](EP-0049-US-0003-TK-0009-course-speeds/EP-0049-US-0003-TK-0009-course-speeds.md) | Дать доступ к 2× на паузе | client | EP-0049-US-0003-TK-0008-modal-save | AC-01 |

## Gaps and backlog

A-3 · Засчитывать интервалы положительной линейной скорости относительно карты, в том числе дрейф. Вращение на месте исключить. Граница равна первому физическому миллисекундному отсчёту с накоплением 2 500 мс. Субмиллисекундный остаток хранить по часам движка. Задержка доставки кадра измеряется отдельно.

G-3 · Проверки из Completion evidence ожидают реализации. За границами истории остаются следующие темы. Управление новым кораблём до завершения сцены, пропуск сцены, спасение дополнительных людей.

## Review log

Поручение от владельца, время записи UTC 2026-12-12T08:43:25Z — «сделай все что считаешь правильным по результатам своего анализа - я хочу чтобы эпики были готовы к работе». Готовность плана определена по делегированному поручению. Отдельного согласования карточек, реализации и приёмки не было.

- D-8 · «10 реальных секунд на 1×, на 2× — 5 секунд и так далее, курс любой.»
- D-9 · «Короткая сцена из нескольких иллюстраций с репликами. Видим андроида, взрыв изнутри и отделение шаттла.»

Исправление добавлено после 0cfb4310.

## Проверка истории

Проверены часы на трёх скоростях, пауза, перескок порога и загрузка каждого узла. Первый прогон выявил неверный множитель в тесте, TK-0006 исправил его. Два портрета и три панели проверены на холсте Skia в RU/EN, оценка читаемости оператором остаётся ручной.

Проверено на `2a76e1d5557c553effcfbe85e96c9b4e1d344f68` в Debug. Игра NOT RUN, оператор. Команды и TRX сохранены в каталогах прогонов.

- us3b-Engine — 44/44, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0049/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Engine.Tests/debug/DeepSpaceSaga.Engine.Tests.dll --filter FullyQualifiedName~Ep0049|FullyQualifiedName~Ep0048|FullyQualifiedName~DemoEp0043|FullyQualifiedName~Ep0047|FullyQualifiedName~Ep0050Us0006 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0049\20261212-01a2697f\us3b-Engine --logger trx;LogFileName=us3b-Engine.trx`.
- us3b-Client — 42/42, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0049/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0049|FullyQualifiedName~Ep0048|FullyQualifiedName~DemoEp0043 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0049\20261212-01a2697f\us3b-Client --logger trx;LogFileName=us3b-Client.trx`.
- us3b-Contracts — 3/3, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0049/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Contracts.Tests/debug/DeepSpaceSaga.Contracts.Tests.dll --filter FullyQualifiedName~Ep0049|FullyQualifiedName~Ep0050|FullyQualifiedName~Ep0047 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0049\20261212-01a2697f\us3b-Contracts --logger trx;LogFileName=us3b-Contracts.trx`.

Исправление добавлено после b1e610a1.

Исправление добавлено после 20edbea5.

Исправление добавлено после 0ad27b8a.

## Проверка истории

После ревью закрыты дробный остаток, целостность обязательной сцены и выбор 2× кнопкой на отрисованной панели и клавиатурой. Загрузка подозрительного кадра сохраняет предыдущий мир.

Проверено на `6d7305c68f2006de215bd053ed7594e5a6b1f217` в Debug. Игра NOT RUN, оператор. Команды и TRX сохранены в каталогах прогонов.

- us3c-Engine — 51/51, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0049/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Engine.Tests/debug/DeepSpaceSaga.Engine.Tests.dll --filter FullyQualifiedName~Ep0049|FullyQualifiedName~Ep0048|FullyQualifiedName~DemoEp0043|FullyQualifiedName~Ep0047|FullyQualifiedName~Ep0050Us0006 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0049\20261212-01a2697f\us3c-Engine --logger trx;LogFileName=us3c-Engine.trx`.
- us3c-Client — 49/49, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0049/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0049|FullyQualifiedName~Ep0048|FullyQualifiedName~DemoEp0043 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0049\20261212-01a2697f\us3c-Client --logger trx;LogFileName=us3c-Client.trx`.
- us3c-Contracts — 4/4, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0049/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Contracts.Tests/debug/DeepSpaceSaga.Contracts.Tests.dll --filter FullyQualifiedName~Ep0049|FullyQualifiedName~Ep0050|FullyQualifiedName~Ep0047 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0049\20261212-01a2697f\us3c-Contracts --logger trx;LogFileName=us3c-Contracts.trx`.
