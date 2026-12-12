---
epic: EP-0051-scenario-debug-points
story: EP-0051-US-0005-aurora-points
title: "Семь воспроизводимых точек «Авроры Х»"
stage: implemented
approval_kind: delegated-planning
dependencies: [EP-0051-US-0004-skip-ambush, EP-0049-US-0004-captain-survives, EP-0049-US-0007-prologue-run, EP-0050-US-0004-packaged-scenarios, EP-0050-US-0003-local-assets]
created: 2026-12-12T08:22:40Z
source_request: "Сравнить каждую из семи точек с допустимым состоянием пролога в рабочей поставке."
current_review: complete
revision: 2
---

# Семь воспроизводимых точек «Авроры Х»

## Входное техническое задание

Сравнить каждую из семи точек с допустимым состоянием пролога в рабочей поставке. [Решения и состояния](../Documentation.md).

## User story

Сценарист выбирает точку от победы до первого входа в зону «Авроры Х». Из каждой точки можно продолжить обычными действиями. Допрос, доклад и диверсию можно дочитать вручную, сохраняя реальные последствия выбора.

## Grounding

Опорные участки текущего кода — `src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj:317`. Идентичность сценария, режим ветки и новые операции задаются планом. Реализация на этой стадии не подтверждена.

## Acceptance criteria

- **AC-01.** В чистой рабочей сборке Aurora даёт ровно 7 точек, Demo — пустой список. Для 1…7 подтверждены состояние по таблице эпика, корректная локализация, повторная загрузка и ближайшее доступное действие.
- **AC-02.** Пройти 4 → 5, дочитать сцену до 6, вернуться 6 → 1, перейти 1 → 7 и 7 → 6. Точки 2 и 3 читает игрок. Ветвь с другим пленником сохраняет его при next, next N возвращает эталон. Проверить также 6 → 1 → 6 без повторных эффектов.
- **AC-03.** При полёте 6 → 7 состояние совпадает с контрольным маршрутом. Вход в зону не открывает стыковку. Маршрут после отклонения учитывает реальный расход, при невозможности достичь цели next не создаёт топливо. Ни один переход не меняет обычное продолжение и точку повтора.

## Completion evidence

- `Ep0051Us0005Tk0001Tests.SevenRecipesAndLocales` — Сверить 7 номеров и локали с манифестом и таблицей. Проверить наличие рецептов и переводов в чистом выходном каталоге рабочей сборки. Не создавать точек или ключей в Demo.
- `Ep0051Us0005Tk0002Tests.ChosenPrisonerAndScene` — Сравнить два возможных выбора при обычной победе и отказ при неоднозначности. Сверить ID и портрет в 2 и 5. Проверить 4 с ненулевым счётчиком, открытие кадра 5, переход 6 → 1 → 6. Ни старых потерь, ни повторных выплат.
- `Ep0051Us0005Tk0003Tests.FuelFoodAndArrival` — При 125 кг, 12 пайках и дистанции 1200 км проверить 25 кг, 6 пайков и 200 км до станции на первом входе. Сопоставить с реальным подходом на 100×. При detour сверить фактический путь, при нулевой тяге отказ без выдачи топлива.
- `Ep0051Us0005Tk0004Tests.AllSevenDurable` — Сравнить реальные файлы и загрузку точек 1…7, пути 4 → 5 → ручное завершение → 6, 6 → 1 → 6, 1 → 7 → повтор 6. Проверить повторный запуск при сбое второй записи. Обычный слот и обычный rescue сохранить побайтно с mtime.
- `Ep0051Us0005Tk0005Tests.WorkingPackageAndPublicBoundary` — В чистом рабочем выводе без исходных каталогов через контроллер проверить next list и все N из разрешённых состояний, прочитать диалоги вручную и сравнить повтор с реальным полётом. В Demo нет точек. При DssPublicDemo=true сценарий, debug-команда и debug-слоты недоступны. Запуск окна остаётся владельцу.

## Non-goals

Без новых заданий, автоматической стыковки и отладочного контента в публичной сборке.

## Dependencies

- EP-0051-US-0004-skip-ambush
- EP-0049-US-0004-captain-survives
- EP-0049-US-0007-prologue-run
- EP-0050-US-0004-packaged-scenarios
- EP-0050-US-0003-local-assets

## Invariants

Сравнивать не только видимый кадр, но и сохранённые факты, следующий допустимый приказ и отсутствие повторных эффектов.

## Approved ticket map

| Тикет | Результат | Слой | Зависимости | Критерии |
|---|---|---|---|---|
| [EP-0051-US-0005-TK-0001-aurora-data](EP-0051-US-0005-TK-0001-aurora-data/EP-0051-US-0005-TK-0001-aurora-data.md) | Проверяемые рецепты и подписи семи точек | content-data | EP-0051-US-0004-TK-0003-battle-console, EP-0049-US-0004-TK-0004-camera-reset, EP-0049-US-0007-TK-0002-view-run, EP-0050-US-0004-TK-0002-check-package, EP-0050-US-0003-TK-0005-story-views | AC-01, AC-02 |
| [EP-0051-US-0005-TK-0002-story-replay](EP-0051-US-0005-TK-0002-story-replay/EP-0051-US-0005-TK-0002-story-replay.md) | Допрос, доклад и диверсия с выбранным пленным | engine | EP-0051-US-0005-TK-0001-aurora-data | AC-01, AC-02 |
| [EP-0051-US-0005-TK-0003-arrival-replay](EP-0051-US-0005-TK-0003-arrival-replay/EP-0051-US-0005-TK-0003-arrival-replay.md) | Вход в зону по фактическому пути | engine | EP-0051-US-0005-TK-0002-story-replay | AC-01, AC-03 |
| [EP-0051-US-0005-TK-0004-branch-roundtrip](EP-0051-US-0005-TK-0004-branch-roundtrip/EP-0051-US-0005-TK-0004-branch-roundtrip.md) | Интеграционная проверка семи этапов и повторов | local-client | EP-0051-US-0005-TK-0003-arrival-replay | AC-01, AC-02, AC-03 |
| [EP-0051-US-0005-TK-0005-console-acceptance](EP-0051-US-0005-TK-0005-console-acceptance/EP-0051-US-0005-TK-0005-console-acceptance.md) | Проверка команд в рабочей сборке и изоляции публичной | client | EP-0051-US-0005-TK-0004-branch-roundtrip | AC-01, AC-02, AC-03 |
| [EP-0051-US-0005-TK-0006-manual-rewind](EP-0051-US-0005-TK-0006-manual-rewind/EP-0051-US-0005-TK-0006-manual-rewind.md) | Продолжать старые ручные слоты после отката | engine | EP-0051-US-0005-TK-0005-console-acceptance | AC-02 |
| [EP-0051-US-0005-TK-0007-dialogue-progress](EP-0051-US-0005-TK-0007-dialogue-progress/EP-0051-US-0005-TK-0007-dialogue-progress.md) | Отражать вторую реплику как продвижение | engine | EP-0051-US-0005-TK-0006-manual-rewind | AC-01 |
| [EP-0051-US-0005-TK-0008-slow-approach](EP-0051-US-0005-TK-0008-slow-approach/EP-0051-US-0005-TK-0008-slow-approach.md) | Рассчитывать время подлёта по текущей скорости | engine | EP-0051-US-0005-TK-0007-dialogue-progress | AC-03 |
| [EP-0051-US-0005-TK-0009-failure-coverage](EP-0051-US-0005-TK-0009-failure-coverage/EP-0051-US-0005-TK-0009-failure-coverage.md) | Проверить сбой второй записи и недопустимый итог | engine | EP-0051-US-0005-TK-0008-slow-approach | AC-01, AC-02 |

## Decisions and review log

- «Любого одного из выживших. Все пилоты в этой засаде — андроиды, сцена учитывает выбор.»
- «12 пайков в отдельном аварийном запасе. Оба грузовых контейнера полностью свободны, потребуется новое правило хранения.»
- «По пройденному пути, включая манёвры. Топлива хватает с запасом на прямой маршрут, при долгом отклонении можно остаться без тяги.»
- «При передаче шаттла сохранить отдельную точку «После спасения». По выбору игрока повторить полёт с неё.»
- «это все. выполняй. разве что измени грузоподъемность шатла на 1 тонну двумя контейнерами по 500 кг»

Время записи UTC 2026-12-12T08:43:58Z. Запрос «сделай все что считаешь правильным по результатам своего анализа - я хочу чтобы эпики были готовы к работе». Готовность планирования делегирована. Карта тикетов принята процессом epic-writer без отдельного утверждения человеком. Реализация и приёмка не проводились.

## Gaps and backlog

**A-01.** Контрольный маршрут использует заранее заданный прямой курс. Сопоставление обычной победы с эталоном проверяет структуру и инварианты, без требования повторить случайный урон.

**G-01.** Доказательства выполнения появятся при реализации и проверке задачи. Без новых заданий, автоматической стыковки и отладочного контента в публичной сборке.

Исправление добавлено после 892fe08f.

Исправление добавлено после 625b0896.

## Проверка истории

AC-01…03. На us5 обычный и оба профильных набора прошли. Дополнительно исправлены продолжение после возврата к ручной записи и фаза второй реплики. На us5b устарел путь теста US7, исправлен и проверен на us7b. Перезапуск 1…7, откат и повтор спасения, смена экранов без окна, рабочий и публичный пакеты проверены заново. Полная клавиатурная и визуальная приёмка остаётся оператору.

Проверено на `51102468ae81a73ccaf81bda6c76228eb938429b` в Debug. Игра NOT RUN, оператор. Команды и TRX сохранены в каталогах прогонов.

- us5c-Engine — 68/68, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0051/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Engine.Tests/debug/DeepSpaceSaga.Engine.Tests.dll --filter FullyQualifiedName~Ep0051|FullyQualifiedName~Ep0050|FullyQualifiedName~Ep0049|FullyQualifiedName~Ep0048Us0003|FullyQualifiedName~DemoEp0043 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0051\20261212-01a2697f\us5c-Engine --logger trx;LogFileName=us5c-Engine.trx`.
- us5c-Client — 45/45, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0051/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0051|FullyQualifiedName~Ep0049|FullyQualifiedName~DebugCommandCatalog|FullyQualifiedName~DebugConsoleController|FullyQualifiedName~Ep0048Us0001 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0051\20261212-01a2697f\us5c-Client --logger trx;LogFileName=us5c-Client.trx`.
- us5c-Contracts — 5/5, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0051/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Contracts.Tests/debug/DeepSpaceSaga.Contracts.Tests.dll --filter FullyQualifiedName~Ep0051|FullyQualifiedName~Ep0049|FullyQualifiedName~Ep0050 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0051\20261212-01a2697f\us5c-Contracts --logger trx;LogFileName=us5c-Contracts.trx`.
- us5c-dev-Client — 20/20, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0051/20261212-01a2697f/dev5/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0051Us0005Tk0005|FullyQualifiedName~Ep0051Us0005Tk0001|FullyQualifiedName~Ep0051Us0001Tk0004|FullyQualifiedName~Ep0051Us0007Tk0002|FullyQualifiedName~Ep0049Us0007|FullyQualifiedName~Ep0048Us0001|FullyQualifiedName~Ep0048Us0005|FullyQualifiedName~Ep0050Us0004|FullyQualifiedName~Ep0050Us0001Tk0004|FullyQualifiedName~Ep0050Us0003|FullyQualifiedName~Ep0050Us0008 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0051\20261212-01a2697f\us5c-dev-Client --logger trx;LogFileName=us5c-dev-Client.trx`.
- us5c-dev-Performance — 4/4, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0051/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Performance.Tests/debug/DeepSpaceSaga.Performance.Tests.dll --filter FullyQualifiedName~Ep0048Us0005|FullyQualifiedName~Ep0050Us0004|FullyQualifiedName~DemoEp0041Us0003Tk0002Tests --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0051\20261212-01a2697f\us5c-dev-Performance --logger trx;LogFileName=us5c-dev-Performance.trx`.
- us5c-pub-Client — 20/20, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0051/20261212-01a2697f/pub5/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0051Us0005Tk0005|FullyQualifiedName~Ep0051Us0005Tk0001|FullyQualifiedName~Ep0051Us0001Tk0004|FullyQualifiedName~Ep0051Us0007Tk0002|FullyQualifiedName~Ep0049Us0007|FullyQualifiedName~Ep0048Us0001|FullyQualifiedName~Ep0048Us0005|FullyQualifiedName~Ep0050Us0004|FullyQualifiedName~Ep0050Us0001Tk0004|FullyQualifiedName~Ep0050Us0003|FullyQualifiedName~Ep0050Us0008 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0051\20261212-01a2697f\us5c-pub-Client --logger trx;LogFileName=us5c-pub-Client.trx`.
- us5c-pub-Performance — 4/4, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0051/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Performance.Tests/debug/DeepSpaceSaga.Performance.Tests.dll --filter FullyQualifiedName~Ep0048Us0005|FullyQualifiedName~Ep0050Us0004|FullyQualifiedName~DemoEp0041Us0003Tk0002Tests --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0051\20261212-01a2697f\us5c-pub-Performance --logger trx;LogFileName=us5c-pub-Performance.trx`.

Исправление добавлено после b753a31f.

Исправление добавлено после 1d26990e.

## Проверка истории

AC-01…03 после ревью. Проверены штатный полёт и прямой подлёт при 600 м/с, отказ по несовместимому профилю победы и сбой перед записью спасения. Восстановлены прежнее поколение и точка повтора, активный бой не прерван. Повторены оба профильных набора.

Проверено на `fe0bfe166e211ba1af495131a967d716b629802b` в Debug. Игра NOT RUN, оператор. Команды и TRX сохранены в каталогах прогонов.

- us5d-Engine — 73/73, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0051/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Engine.Tests/debug/DeepSpaceSaga.Engine.Tests.dll --filter FullyQualifiedName~Ep0051|FullyQualifiedName~Ep0050|FullyQualifiedName~Ep0049|FullyQualifiedName~Ep0048Us0003|FullyQualifiedName~DemoEp0043 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0051\20261212-01a2697f\us5d-Engine --logger trx;LogFileName=us5d-Engine.trx`.
- us5d-Client — 45/45, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0051/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0051|FullyQualifiedName~Ep0049|FullyQualifiedName~DebugCommandCatalog|FullyQualifiedName~DebugConsoleController|FullyQualifiedName~Ep0048Us0001 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0051\20261212-01a2697f\us5d-Client --logger trx;LogFileName=us5d-Client.trx`.
- us5d-Contracts — 5/5, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0051/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Contracts.Tests/debug/DeepSpaceSaga.Contracts.Tests.dll --filter FullyQualifiedName~Ep0051|FullyQualifiedName~Ep0049|FullyQualifiedName~Ep0050 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0051\20261212-01a2697f\us5d-Contracts --logger trx;LogFileName=us5d-Contracts.trx`.
- us5d-dev-Client — 20/20, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0051/20261212-01a2697f/dev5/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0051Us0005Tk0005|FullyQualifiedName~Ep0051Us0005Tk0001|FullyQualifiedName~Ep0051Us0001Tk0004|FullyQualifiedName~Ep0051Us0007Tk0002|FullyQualifiedName~Ep0049Us0007|FullyQualifiedName~Ep0048Us0001|FullyQualifiedName~Ep0048Us0005|FullyQualifiedName~Ep0050Us0004|FullyQualifiedName~Ep0050Us0001Tk0004|FullyQualifiedName~Ep0050Us0003|FullyQualifiedName~Ep0050Us0008 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0051\20261212-01a2697f\us5d-dev-Client --logger trx;LogFileName=us5d-dev-Client.trx`.
- us5d-dev-Performance — 4/4, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0051/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Performance.Tests/debug/DeepSpaceSaga.Performance.Tests.dll --filter FullyQualifiedName~Ep0048Us0005|FullyQualifiedName~Ep0050Us0004|FullyQualifiedName~DemoEp0041Us0003Tk0002Tests --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0051\20261212-01a2697f\us5d-dev-Performance --logger trx;LogFileName=us5d-dev-Performance.trx`.
- us5d-pub-Client — 20/20, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0051/20261212-01a2697f/pub5/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0051Us0005Tk0005|FullyQualifiedName~Ep0051Us0005Tk0001|FullyQualifiedName~Ep0051Us0001Tk0004|FullyQualifiedName~Ep0051Us0007Tk0002|FullyQualifiedName~Ep0049Us0007|FullyQualifiedName~Ep0048Us0001|FullyQualifiedName~Ep0048Us0005|FullyQualifiedName~Ep0050Us0004|FullyQualifiedName~Ep0050Us0001Tk0004|FullyQualifiedName~Ep0050Us0003|FullyQualifiedName~Ep0050Us0008 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0051\20261212-01a2697f\us5d-pub-Client --logger trx;LogFileName=us5d-pub-Client.trx`.
- us5d-pub-Performance — 4/4, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0051/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Performance.Tests/debug/DeepSpaceSaga.Performance.Tests.dll --filter FullyQualifiedName~Ep0048Us0005|FullyQualifiedName~Ep0050Us0004|FullyQualifiedName~DemoEp0041Us0003Tk0002Tests --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0051\20261212-01a2697f\us5d-pub-Performance --logger trx;LogFileName=us5d-pub-Performance.trx`.
