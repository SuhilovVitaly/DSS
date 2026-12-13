# EP-0048 · Исполнение

Общая ветка `origin/feature/ep-0050-scenario-content`, https://github.com/SuhilovVitaly/DSS. База этого этапа `906ea9ec8c959903bbcd6c837b6a6f0bd9d53317`. Основание серии `9a5fba890eb295eb9673fb8f47b2a6861edab8f9`. Приоритет имеет заданная оператором последовательность 50 → 47 → 48 → 49 → 51. Статусы планирования и исторические оценки в исходных карточках датированы их созданием. Результаты исполнения указаны ниже. Виза открыта.

Порядок 4 → 1 → 2 → 3 → 5 → 6. Пакеты EP-0050 и контрольный полёт EP-0047 опубликованы в базе этапа. Статический профиль изолируется от географии и служб Demo. Допущения A3–A5 проверяются по реальным координатам и часам движка.

Осмотр оператором после автоматических проверок. В рабочей установке открыть новую игру со слотами и без них, явно выбрать Demo, проверить одну и пять станций, загрузить слоты попеременно. Из точки спасения EP-0049 сверить 40 секунд на 100× без пауз и ухода с курса. В публичном профиле доступна только Demo.

Для каждой функциональной истории запускаются указанные проверки и связанные регрессии в Debug из корня DSS. Выборки повторяются для интеграции. Лимит 300000 мс с остановкой дерева. В `D:/DeepSpaceSaga/artifacts/validation/ep-0048/20261212-01a2697f/<имя>` сохраняются command.txt и <имя>.trx. Для документов проверяются ссылки, контракты и публикации. Игра NOT RUN, оператор.

## Покрытие

| История | Критерии | Изменение | Проверка и ожидаемый результат |
|---|---|---|---|
| EP-0048-US-0001 | AC-01, AC-02 | [EP-0048-US-0001-TK-0001-catalog](EP-0048-US-0001-scenario-selection/EP-0048-US-0001-TK-0001-catalog/EP-0048-US-0001-TK-0001-catalog.md) | Проект `DeepSpaceSaga.Engine.Tests`, новый набор `Ep0048Us0001Tk0001CatalogTests`. Проверка `Ep0048Us0001Tk0001CatalogTests.VerifyCatalog` — восемь исходных каталогов плюс Aurora → два игровых выбора в рабочем профиле. Невалидный default не превращает Tutorial в новую игру. |
| EP-0048-US-0001 | AC-01, AC-03 | [EP-0048-US-0001-TK-0002-settings](EP-0048-US-0001-scenario-selection/EP-0048-US-0001-TK-0002-settings/EP-0048-US-0001-TK-0002-settings.md) | Проект `DeepSpaceSaga.Client.Tests`, новый набор `Ep0048Us0001Tk0002SettingsTests`. Проверка `Ep0048Us0001Tk0002SettingsTests.VerifySettings` — оба файла настроек разрешают нужный ID из чистой установки соответствующего профиля. |
| EP-0048-US-0001 | AC-01, AC-03 | [EP-0048-US-0001-TK-0003-public-default](EP-0048-US-0001-scenario-selection/EP-0048-US-0001-TK-0003-public-default/EP-0048-US-0001-TK-0003-public-default.md) | Проект `DeepSpaceSaga.Client.Tests`, новый набор `Ep0048Us0001Tk0003PublicDefaultTests`. Проверка `Ep0048Us0001Tk0003PublicDefaultTests.VerifyPublicDefault` — проверка чистой public установки и старого профиля с чужим default, запрещён прямой путь Aurora. Рабочая сборка запускает Aurora. |
| EP-0048-US-0001 | AC-01, AC-02, AC-03 | [EP-0048-US-0001-TK-0004-menu](EP-0048-US-0001-scenario-selection/EP-0048-US-0001-TK-0004-menu/EP-0048-US-0001-TK-0004-menu.md) | Проект `DeepSpaceSaga.Client.Tests`, новый набор `Ep0048Us0001Tk0004MenuTests`. Проверка `Ep0048Us0001Tk0004MenuTests.VerifyMenu` — матрица рабочая/public × 0/1 слот, отмена и отказ. Оба рабочих пути приводят к карте и вступлению, без пропуска диалога. |
| EP-0048-US-0002 | AC-01, AC-02 | [EP-0048-US-0002-TK-0001-snapshot](EP-0048-US-0002-scenario-continuity/EP-0048-US-0002-TK-0001-snapshot/EP-0048-US-0002-TK-0001-snapshot.md) | Проект `DeepSpaceSaga.Engine.Tests`, новый набор `Ep0048Us0002Tk0001SnapshotTests`. Проверка `Ep0048Us0002Tk0001SnapshotTests.VerifySnapshot` — после роста календаря, паузы и продолжения нет межстанционных данных. Demo сохраняет заказ и связи. |
| EP-0048-US-0002 | AC-01, AC-02 | [EP-0048-US-0002-TK-0002-journal](EP-0048-US-0002-scenario-continuity/EP-0048-US-0002-TK-0002-journal/EP-0048-US-0002-TK-0002-journal.md) | Проект `DeepSpaceSaga.Client.Tests`, новый набор `Ep0048Us0002Tk0002JournalTests`. Проверка `Ep0048Us0002Tk0002JournalTests.VerifyJournal` — RU/EN, A → B → A, одна приоритетная цель без устаревших указателей и предложений. |
| EP-0048-US-0002 | AC-01, AC-02, AC-03 | [EP-0048-US-0002-TK-0003-alternate](EP-0048-US-0002-scenario-continuity/EP-0048-US-0002-TK-0003-alternate/EP-0048-US-0002-TK-0003-alternate.md) | Проект `DeepSpaceSaga.Engine.Tests`, новый набор `Ep0048Us0002Tk0003AlternateTests`. Проверка `Ep0048Us0002Tk0003AlternateTests.VerifyAlternate` — проверить ID, цели и число станций после каждого шага. Старый контракт и баланс сохраняются. |
| EP-0048-US-0003 | AC-01, AC-03 | [EP-0048-US-0003-TK-0001-rescue-pose](EP-0048-US-0003-shuttle-approach/EP-0048-US-0003-TK-0001-rescue-pose/EP-0048-US-0003-TK-0001-rescue-pose.md) | Проект `DeepSpaceSaga.Engine.Tests`, новый набор `Ep0048Us0003Tk0001RescuePoseTests`. Проверка `Ep0048Us0003Tk0001RescuePoseTests.VerifyRescuePose` — курс 0°, боковое и обратное смещение. Расстояние до центра минус радиус ≤ 1250 км даже на максимальной скорости носителя. |
| EP-0048-US-0003 | AC-01, AC-02 | [EP-0048-US-0003-TK-0002-route-values](EP-0048-US-0003-shuttle-approach/EP-0048-US-0003-TK-0002-route-values/EP-0048-US-0003-TK-0002-route-values.md) | Проект `DeepSpaceSaga.Client.Tests`, новый набор `Ep0048Us0003Tk0002RouteValuesTests`. Проверка `Ep0048Us0003Tk0002RouteValuesTests.VerifyRouteValues` — 1200 км по координатам, путь 1000 км, расход 100 кг и запас 25 кг. |
| EP-0048-US-0003 | AC-01, AC-02, AC-03 | [EP-0048-US-0003-TK-0003-flight-clock](EP-0048-US-0003-shuttle-approach/EP-0048-US-0003-TK-0003-flight-clock/EP-0048-US-0003-TK-0003-flight-clock.md) | Проект `DeepSpaceSaga.Engine.Tests`, новый набор `Ep0048Us0003Tk0003FlightClockTests`. Проверка `Ep0048Us0003Tk0003FlightClockTests.VerifyFlightClock` — ровно 200 км, перед границей, шаг поверх порога, загрузка и выход обратно из зоны без повторного события. |
| EP-0048-US-0003 | AC-01, AC-02, AC-03 | [EP-0048-US-0003-TK-0004-measure](EP-0048-US-0003-shuttle-approach/EP-0048-US-0003-TK-0004-measure/EP-0048-US-0003-TK-0004-measure.md) | Проект `DeepSpaceSaga.Engine.Tests`, новый набор `Ep0048Us0003Tk0004MeasureTests`. Проверка `Ep0048Us0003Tk0004MeasureTests.VerifyMeasure` — 40000 мс активного времени, 1000000 мс движения, 300000000 мс календаря, 25 кг и 6 пайков. Ошибка более шага или стыковка считаются провалом. |
| EP-0048-US-0004 | AC-01, AC-02 | [EP-0048-US-0004-TK-0001-world](EP-0048-US-0004-single-station/EP-0048-US-0004-TK-0001-world/EP-0048-US-0004-TK-0001-world.md) | Проект `DeepSpaceSaga.Client.Tests`, новый набор `Ep0048Us0004Tk0001WorldTests`. Проверка `Ep0048Us0004Tk0001WorldTests.VerifyWorld` — посчитать одну станцию, проверить стартовые координаты, направление и идентификаторы. После 2,5 с прямого хода до цели 1200 км. |
| EP-0048-US-0004 | AC-02, AC-03 | [EP-0048-US-0004-TK-0002-prologue](EP-0048-US-0004-single-station/EP-0048-US-0004-TK-0002-prologue/EP-0048-US-0004-TK-0002-prologue.md) | Проект `DeepSpaceSaga.Client.Tests`, новый набор `Ep0048Us0004Tk0002PrologueTests`. Проверка `Ep0048Us0004Tk0002PrologueTests.VerifyPrologue` — обход графа по победе и поражению. Ссылки не требуют папки Demo, номинальный путь заканчивается на карте. |
| EP-0048-US-0004 | AC-02, AC-03 | [EP-0048-US-0004-TK-0003-translations](EP-0048-US-0004-single-station/EP-0048-US-0004-TK-0003-translations/EP-0048-US-0004-TK-0003-translations.md) | Проект `DeepSpaceSaga.Client.Tests`, новый набор `Ep0048Us0004Tk0003TranslationsTests`. Проверка `Ep0048Us0004Tk0003TranslationsTests.VerifyTranslations` — вывести RU и EN от вступления до паузы, совпадение параметров подстановки, отсутствие чужого текста. |
| EP-0048-US-0004 | AC-01, AC-03 | [EP-0048-US-0004-TK-0004-static-profile](EP-0048-US-0004-single-station/EP-0048-US-0004-TK-0004-static-profile/EP-0048-US-0004-TK-0004-static-profile.md) | Проект `DeepSpaceSaga.Engine.Tests`, новый набор `Ep0048Us0004Tk0004StaticProfileTests`. Проверка `Ep0048Us0004Tk0004StaticProfileTests.VerifyStaticProfile` — aurora 0/1/2 Station → отказ/успех/отказ. Demo 4/5 → отказ/успех. Битый кандидат сохраняет предыдущую сессию. |
| EP-0048-US-0004 | AC-02, AC-03 | [EP-0048-US-0004-TK-0005-opening-only](EP-0048-US-0004-single-station/EP-0048-US-0004-TK-0005-opening-only/EP-0048-US-0004-TK-0005-opening-only.md) | Проект `DeepSpaceSaga.Engine.Tests`, новый набор `Ep0048Us0004Tk0005OpeningOnlyTests`. Проверка `Ep0048Us0004Tk0005OpeningOnlyTests.VerifyOpeningOnly` — полный проход до паузы при нулевых запасах рынка, повтор после загрузки. Длительный шаг не порождает задания и столкновения. |
| EP-0048-US-0005 | AC-01, AC-02, AC-03 | [EP-0048-US-0005-TK-0001-profile-check](EP-0048-US-0005-profile-regression/EP-0048-US-0005-TK-0001-profile-check/EP-0048-US-0005-TK-0001-profile-check.md) | Проект `DeepSpaceSaga.Client.Tests`, новый набор `Ep0048Us0005Tk0001ProfileCheckTests`. Проверка `Ep0048Us0005Tk0001ProfileCheckTests.VerifyProfileCheck` — рабочий профиль с пустым и старым каталогом, public со старым Demo. Ошибка во втором сценарии не меняет первый. |
| EP-0048-US-0005 | AC-01, AC-02, AC-03 | [EP-0048-US-0005-TK-0002-matrix](EP-0048-US-0005-profile-regression/EP-0048-US-0005-TK-0002-matrix/EP-0048-US-0005-TK-0002-matrix.md) | Проект `DeepSpaceSaga.Performance.Tests`, новый набор `Ep0048Us0005Tk0002MatrixTests`. Проверка `Ep0048Us0005Tk0002MatrixTests.VerifyMatrix` — изолированные build и publish. Лишняя папка Aurora в public и недостающий кадр в рабочем мире дают точное имя проблемы. |
| EP-0048-US-0006 | AC-01, AC-02 | [EP-0048-US-0006-TK-0001-contracts](EP-0048-US-0006-documentation/EP-0048-US-0006-TK-0001-contracts/EP-0048-US-0006-TK-0001-contracts.md) | ImpactReview — сверить команды, поля, единицы и ограничения с реализованными результатами функциональных историй и их проверками. Для каждого найденного документа есть изменение или проверенное объяснение его отсутствия. |
| EP-0048-US-0006 | AC-02, AC-03 | [EP-0048-US-0006-TK-0002-board](EP-0048-US-0006-documentation/EP-0048-US-0006-TK-0002-board/EP-0048-US-0006-TK-0002-board.md) | BoardTrace — открыть все ссылки, разрешить US/TK и проверить отсутствие циклов. Сверить количество карточек с файлами и соответствие публикаций истории Git. В отчёте разделены проверки кода, окна и приёмка владельцем. |
| EP-0048-US-0004 | AC-03 | [EP-0048-US-0004-TK-0006-empty-stock](EP-0048-US-0004-single-station/EP-0048-US-0004-TK-0006-empty-stock/EP-0048-US-0004-TK-0006-empty-stock.md) | VerifyOpeningOnly, us4b |
| EP-0048-US-0004 | AC-03 | [EP-0048-US-0004-TK-0007-transport-scope](EP-0048-US-0004-single-station/EP-0048-US-0004-TK-0007-transport-scope/EP-0048-US-0004-TK-0007-transport-scope.md) | VerifyOpeningOnly, us4c |
| EP-0048-US-0001 | AC-01 | [EP-0048-US-0001-TK-0005-profile-assumptions](EP-0048-US-0001-scenario-selection/EP-0048-US-0001-TK-0005-profile-assumptions/EP-0048-US-0001-TK-0005-profile-assumptions.md) | VerifySharedImport, VerifyMenu, us1b и public |
| EP-0048-US-0003 | AC-02 | [EP-0048-US-0003-TK-0005-market-clock](EP-0048-US-0003-shuttle-approach/EP-0048-US-0003-TK-0005-market-clock/EP-0048-US-0003-TK-0005-market-clock.md) | VerifyFlightClock, VerifyMeasure, us3b |
| EP-0048-US-0005 | AC-01 | [EP-0048-US-0005-TK-0003-installed-assets](EP-0048-US-0005-profile-regression/EP-0048-US-0005-TK-0003-installed-assets/EP-0048-US-0005-TK-0003-installed-assets.md) | VerifyPublishContent и VerifyMatrix, us5b |
| EP-0048-US-0001 | AC-02 | [EP-0048-US-0001-TK-0006-unique-owner](EP-0048-US-0001-scenario-selection/EP-0048-US-0001-TK-0006-unique-owner/EP-0048-US-0001-TK-0006-unique-owner.md) | VerifyCatalog, VerifyMenu, review1 |
| EP-0048-US-0001 | AC-01 | [EP-0048-US-0001-TK-0007-catalog-crew](EP-0048-US-0001-scenario-selection/EP-0048-US-0001-TK-0007-catalog-crew/EP-0048-US-0001-TK-0007-catalog-crew.md) | VerifyCatalog, VerifyMenu, review1b |
| EP-0048-US-0003 | AC-03 | [EP-0048-US-0003-TK-0006-arrival-integrity](EP-0048-US-0003-shuttle-approach/EP-0048-US-0003-TK-0006-arrival-integrity/EP-0048-US-0003-TK-0006-arrival-integrity.md) | VerifyFlightClock, VerifyMeasure, review3 |
| EP-0048-US-0006 | AC-01, AC-02, AC-03 | [EP-0048-US-0006-TK-0003-review-sync](EP-0048-US-0006-documentation/EP-0048-US-0006-TK-0003-review-sync/EP-0048-US-0006-TK-0003-review-sync.md) | ImpactReview, BoardTrace |

## Публикации

### EP-0048-US-0004

AC-01…03. Проверены изоляция графа и статическая станция, состав экипажа, запуск, бой, пленник, допрос, доклад, пауза и загрузка. В us4 и us4b обнаружены ошибки подготовки рынка и предположения о секции вместимости. TK-0006/7 уточняют проверки. us4c без замечаний.

Проверено на `017794190d185d318622ca53a6bdf868ff01d1a8` в Debug. Игра NOT RUN, оператор. Команды и TRX сохранены в каталогах прогонов.

- us4c-Engine — 42/42, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0048/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Engine.Tests/debug/DeepSpaceSaga.Engine.Tests.dll --filter FullyQualifiedName~Ep0048|FullyQualifiedName~Ep0050|FullyQualifiedName~DemoEp0043 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0048\20261212-01a2697f\us4c-Engine --logger trx;LogFileName=us4c-Engine.trx`.
- us4c-Client — 9/9, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0048/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0048|FullyQualifiedName~Ep0050Us0001Tk0004|FullyQualifiedName~Ep0050Us0008 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0048\20261212-01a2697f\us4c-Client --logger trx;LogFileName=us4c-Client.trx`.

### EP-0048-US-0001

AC-01…03. Сверил прямой старт с двумя состояниями каталога слотов, обработчики выбора, отказов и отмены и public с прежней настройкой. В us1 обнаружено старое ожидание импорта задания для default. TK-0005 проверяет оба профиля. В us1b-Public использована сборка pub1 с DssPublicDemo=true. Нативная навигация остаётся оператору.

Проверено на `4bff6ed91d0c618c2ea491d90a422a2799db953a` в Debug. Игра NOT RUN, оператор. Команды и TRX сохранены в каталогах прогонов.

- us1b-Engine — 43/43, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0048/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Engine.Tests/debug/DeepSpaceSaga.Engine.Tests.dll --filter FullyQualifiedName~Ep0048|FullyQualifiedName~Ep0050|FullyQualifiedName~DemoEp0043 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0048\20261212-01a2697f\us1b-Engine --logger trx;LogFileName=us1b-Engine.trx`.
- us1b-Client — 12/12, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0048/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0048|FullyQualifiedName~Ep0050Us0001Tk0004|FullyQualifiedName~Ep0050Us0008 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0048\20261212-01a2697f\us1b-Client --logger trx;LogFileName=us1b-Client.trx`.
- us1b-Public — 4/4, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0048/20261212-01a2697f/pub1/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0048Us0001|FullyQualifiedName~Ep0050Us0001Tk0004|FullyQualifiedName~Ep0048Us0005 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0048\20261212-01a2697f\us1b-Public --logger trx;LogFileName=us1b-Public.trx`.

### EP-0048-US-0002

AC-01…03. Проверены A → B → A, выбор предыдущего исправного слота, Save22 без контекста с принятым заказом, неизменность исходного файла, подмена назначения, снимок после шага, RU/EN журнал и отрисовка указателей на SKBitmap. Новых дефектов нет.

Проверено на `3d2f42a9d07fa311254deb0dff13b63e2b86726a` в Debug. Игра NOT RUN, оператор. Команды и TRX сохранены в каталогах прогонов.

- us2-Engine — 45/45, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0048/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Engine.Tests/debug/DeepSpaceSaga.Engine.Tests.dll --filter FullyQualifiedName~Ep0048|FullyQualifiedName~Ep0050|FullyQualifiedName~DemoEp0043 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0048\20261212-01a2697f\us2-Engine --logger trx;LogFileName=us2-Engine.trx`.
- us2-Client — 13/13, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0048/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0048|FullyQualifiedName~Ep0050Us0001Tk0004|FullyQualifiedName~Ep0050Us0008 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0048\20261212-01a2697f\us2-Client --logger trx;LogFileName=us2-Client.trx`.

### EP-0048-US-0003

AC-01…03. Начальная ошибка us3 в ручном переносе календаря устранена в TK-0005. В us3b реальный SimulationClock с управляемым временем, Approach и 200/777/40000 мс за шаг дали 40000 активных мс, движение 1000000, календарь 300000000, остаток 25 кг и 6 пайков. Первое пересечение без стыковки переживает сохранение. Проверены боковые и обратные смещения.

Проверено на `d67f8f5c07f9010f4d07bfe42c8b20230d12fef0` в Debug. Игра NOT RUN, оператор. Команды и TRX сохранены в каталогах прогонов.

- us3b-Engine — 56/56, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0048/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Engine.Tests/debug/DeepSpaceSaga.Engine.Tests.dll --filter FullyQualifiedName~Ep0048|FullyQualifiedName~Ep0050|FullyQualifiedName~DemoEp0043|FullyQualifiedName~Ep0047 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0048\20261212-01a2697f\us3b-Engine --logger trx;LogFileName=us3b-Engine.trx`.
- us3b-Client — 14/14, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0048/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0048|FullyQualifiedName~Ep0050Us0001Tk0004|FullyQualifiedName~Ep0050Us0008 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0048\20261212-01a2697f\us3b-Client --logger trx;LogFileName=us3b-Client.trx`.

### EP-0048-US-0005

AC-01…03. dev5/pub5 в отдельных каталогах build и publish, DssPublicDemo=false/true. Для Performance DSS_CLIENT_OUTPUT указывает на bin/DeepSpaceSaga.Client/debug соответствующего корня, DSS_PACKAGE_PUBLISH на dev5-publish или pub5-publish, DSS_PACKAGE_PUBLIC=0/1. В us5-dev старый тест ожидал Demo и отрицательный пример терял общие кадры. TK-0003 устраняет обе причины. us5b подтвердил владельцев, оба языка, сохранение и переход после восстановления, отдельный отказ контента, отсутствие Aurora в public.

Проверено на `c5c2b49e2eca0ce4cc15dd65d40428b545f26b70` в Debug. Игра NOT RUN, оператор. Команды и TRX сохранены в каталогах прогонов.

- us5b-dev-Client — 15/15, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0048/20261212-01a2697f/dev5/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0048Us0001|FullyQualifiedName~Ep0048Us0005|FullyQualifiedName~Ep0050Us0004|FullyQualifiedName~Ep0050Us0001Tk0004|FullyQualifiedName~Ep0050Us0003|FullyQualifiedName~Ep0050Us0008 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0048\20261212-01a2697f\us5b-dev-Client --logger trx;LogFileName=us5b-dev-Client.trx`.
- us5b-dev-Performance — 4/4, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0048/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Performance.Tests/debug/DeepSpaceSaga.Performance.Tests.dll --filter FullyQualifiedName~Ep0048Us0005|FullyQualifiedName~Ep0050Us0004|FullyQualifiedName~DemoEp0041Us0003Tk0002Tests --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0048\20261212-01a2697f\us5b-dev-Performance --logger trx;LogFileName=us5b-dev-Performance.trx`.
- us5b-pub-Client — 15/15, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0048/20261212-01a2697f/pub5/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0048Us0001|FullyQualifiedName~Ep0048Us0005|FullyQualifiedName~Ep0050Us0004|FullyQualifiedName~Ep0050Us0001Tk0004|FullyQualifiedName~Ep0050Us0003|FullyQualifiedName~Ep0050Us0008 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0048\20261212-01a2697f\us5b-pub-Client --logger trx;LogFileName=us5b-pub-Client.trx`.
- us5b-pub-Performance — 4/4, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0048/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Performance.Tests/debug/DeepSpaceSaga.Performance.Tests.dll --filter FullyQualifiedName~Ep0048Us0005|FullyQualifiedName~Ep0050Us0004|FullyQualifiedName~DemoEp0041Us0003Tk0002Tests --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0048\20261212-01a2697f\us5b-pub-Performance --logger trx;LogFileName=us5b-pub-Performance.trx`.

### EP-0048-US-0006

Все AC документационной истории. Проверены зависимости и уникальность ID в рабочем дереве, соответствие каждой карточки опубликованному коммиту, итоговые правила и карта влияния. Проверка навигации и графа прошла с ограничениями в FinalValidation.md. Сверка на `e1331b42f8c862160f8f9c25d9b1fa90fdb3fead`. Только Markdown, программные тесты неприменимы. Окно NOT RUN, оператор.

### EP-0048-US-0001

Повтор после ревью. В review1 недоставало файла носителя в тестовой копии. review1b проверил отказ до старта при дубликате, численность обоих экипажей, доступность служб и меню. Поставка public повторно проверяется на итоговой версии.

Проверено на `82c5cc4318cc4dc4588f2d26d34f0789b0f5af46` в Debug. Игра NOT RUN, оператор. Команды и TRX сохранены в каталогах прогонов.

- review1b-Engine — 56/56, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0048/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Engine.Tests/debug/DeepSpaceSaga.Engine.Tests.dll --filter FullyQualifiedName~Ep0048|FullyQualifiedName~Ep0050|FullyQualifiedName~DemoEp0043|FullyQualifiedName~Ep0047 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0048\20261212-01a2697f\review1b-Engine --logger trx;LogFileName=review1b-Engine.trx`.
- review1b-Client — 15/15, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0048/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0048|FullyQualifiedName~Ep0050Us0001Tk0004|FullyQualifiedName~Ep0050Us0008 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0048\20261212-01a2697f\review1b-Client --logger trx;LogFileName=review1b-Client.trx`.

### EP-0048-US-0003

Ревью подтвердило недостаточность проверки по курсу. Проверены отправка через LocalGameSessionConnection, авторитетный маршрут, время, ресурс и отказ поддельным отметкам в сериализованных данных.

Проверено на `5c9c10d128cb0cd1de41a50e0c472c953c5c45f1` в Debug. Игра NOT RUN, оператор. Команды и TRX сохранены в каталогах прогонов.

- review3-Engine — 56/56, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0048/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Engine.Tests/debug/DeepSpaceSaga.Engine.Tests.dll --filter FullyQualifiedName~Ep0048|FullyQualifiedName~Ep0050|FullyQualifiedName~DemoEp0043|FullyQualifiedName~Ep0047 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0048\20261212-01a2697f\review3-Engine --logger trx;LogFileName=review3-Engine.trx`.
- review3-Client — 15/15, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0048/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0048|FullyQualifiedName~Ep0050Us0001Tk0004|FullyQualifiedName~Ep0050Us0008 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0048\20261212-01a2697f\review3-Client --logger trx;LogFileName=review3-Client.trx`.

### EP-0048-US-0006

Все AC документационной истории. Проверены зависимости и уникальность ID в рабочем дереве, соответствие каждой карточки опубликованному коммиту, итоговые правила и карта влияния. Проверка навигации и графа прошла с ограничениями в FinalValidation.md. Сверка на `b49b2a01572507589586cb14f6af50b1a6835276`. Только Markdown, программные тесты неприменимы. Окно NOT RUN, оператор.

| Изменение | SHA, подтверждённый на origin |
|---|---|
| EP-0048 Register scope and verification plan on shared branch | `68eb7a78952b484a9d4c2857326972ce9e1c494d` |
| EP-0048-US-0004-TK-0001 Add the fixed Aurora X world and its isolated manifest | `81a3d66a65af528c603f295ed0c617cae68cc644` |
| EP-0048-US-0004-TK-0002 Bind Aurora ambush interrogation and navigator to the local graph | `7f22802dbefc10783337baa0b4d8a055fd6e871a` |
| EP-0048-US-0004-TK-0003 Provide paired Aurora dialogue and objective translations | `26f45c2fb9dca4829903e2cdecc84392c3dbebc7` |
| EP-0048-US-0004-TK-0004 Load an isolated opening profile without demo cluster services | `337685f1ffdc78e54990bf708e562687225555c6` |
| EP-0048-US-0004-TK-0005 Route the Aurora interrogation directly to the navigator | `b9de4213272c10d9c02a987354c8395a5da1496b` |
| EP-0048-US-0004-TK-0006 Exercise a depleted market with the full required assortment | `616d02ff7892f05ccb4a5929accadc083093080d` |
| EP-0048-US-0004-TK-0007 Distinguish prisoner capacity from interstation contracts | `017794190d185d318622ca53a6bdf868ff01d1a8` |
| EP-0048-US-0004 Record story checks and review | `f06ba5ffc7ae6c3b125963f9d6cf818dca3e15f4` |
| EP-0048-US-0001-TK-0001 Resolve the working catalog and default independently | `1b326dee92129657dc26fbbec8909cc9720aa4e0` |
| EP-0048-US-0001-TK-0002 Split working and public scenario defaults | `b0060bb66b34ce1eaacbf517d2fd0736d10321a4` |
| EP-0048-US-0001-TK-0003 Select the installed scenario independently of mutable preferences | `588533d3838d186af3491d72203050a6c80d94f7` |
| EP-0048-US-0001-TK-0004 Offer explicit scenario selection alongside the direct map opening | `cd1016e61af17ca8dfb72259634fbe80086e3b20` |
| EP-0048-US-0001-TK-0005 Check both scenario registries and slot routing | `4bff6ed91d0c618c2ea491d90a422a2799db953a` |
| EP-0048-US-0001 Record story checks and review | `99e2a5b4aaf7971adf832432d5bf6df243a445ee` |
| EP-0048-US-0002-TK-0001 Validate the destination and reject foreign campaign state on resume | `82dd61446f42cbdd7d6e6871871d5714b21a342b` |
| EP-0048-US-0002-TK-0002 Keep the outpost in the journal and point the map to Aurora | `2599dd853ef2c326d12f69edc8d10ed90fa0e9cc` |
| EP-0048-US-0002-TK-0003 Round trip across Aurora and a legacy passenger contract | `3d2f42a9d07fa311254deb0dff13b63e2b86726a` |
| EP-0048-US-0002 Record story checks and review | `1691a67bfe9e8902109b680de032bc93048ff4db` |
| EP-0048-US-0003-TK-0001 Aim the rescue shuttle from its actual release position | `8e7d7a804d9c79f73467a14ee1f0c0a995319a72` |
| EP-0048-US-0003-TK-0002 Bind Aurora rescue to the installed station and fuel provision | `b87cfdd9b43d491b7f7eb5948a7489978a4f2b1d` |
| EP-0048-US-0003-TK-0003 Record the first docking range crossing on the physical timeline | `1345337d84f549f0f065554018264cc2f100c8b7` |
| EP-0048-US-0003-TK-0004 Measure approach through the production clock without a window | `bb3df3d82331f5cc16745903cb8dea4dfb34a1a0` |
| EP-0048-US-0003-TK-0005 Advance the whole economy to the anchor before measuring flight | `d67f8f5c07f9010f4d07bfe42c8b20230d12fef0` |
| EP-0048-US-0003 Record story checks and review | `fdd466ae76ae26c5a1996befaae5217342b0b2e2` |
| EP-0048-US-0005-TK-0001 Exercise isolated preferences and broken sibling content | `922a71140c5677c8f200da8ecedd16ff00d3ab37` |
| EP-0048-US-0005-TK-0002 Check installed defaults and restore the opening twice per package | `db7a0bf1dda93d264064e88b4132fb6a23e5f26c` |
| EP-0048-US-0005-TK-0003 Check the packaged owner and isolate missing frame diagnostics | `c5c2b49e2eca0ce4cc15dd65d40428b545f26b70` |
| EP-0048-US-0005 Record story checks and review | `d0dd9f8e0408c7f9719222a51b8666ea01b576ed` |
| EP-0048-US-0006-TK-0001 Align Aurora selection and approach documentation with the installed profiles | `a4aaf20aae40ea4cf79a3aa39230f7050a715ec3` |
| EP-0048-US-0006-TK-0002 Synchronize requirements evidence and graph after integration | `e1331b42f8c862160f8f9c25d9b1fa90fdb3fead` |
| EP-0048-US-0006 Verify documentation and publication coverage | `f46f55ced156934bc68f921003fda6d50f25bd35` |
| EP-0048-US-0001-TK-0006 Reject ambiguous owners before creating a new slot | `752d1667c2dcbfea94ab3ed04736724204a84517` |
| EP-0048-US-0001-TK-0007 Show the validated roster size in the working picker | `82c5cc4318cc4dc4588f2d26d34f0789b0f5af46` |
| EP-0048-US-0001 Record story checks and review | `5285e10ad6ee323565353dfa448f14fe2d1332db` |
| EP-0048-US-0003-TK-0006 Reject impossible crossing receipts and verify approach through the local connection | `5c9c10d128cb0cd1de41a50e0c472c953c5c45f1` |
| EP-0048-US-0003 Record story checks and review | `a8a3215b78b0fd5c35122fe9ebd8f65f931600cf` |
| EP-0048-US-0006-TK-0003 Synchronize requirements evidence and graph after integration | `b49b2a01572507589586cb14f6af50b1a6835276` |
| EP-0048-US-0006 Verify documentation and publication coverage | `8b4462cad7bd9249069cb4ca2c0dd869d8453206` |
