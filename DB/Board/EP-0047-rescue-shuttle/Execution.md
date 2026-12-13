# EP-0047 · Исполнение

Общая ветка `origin/feature/ep-0050-scenario-content`, https://github.com/SuhilovVitaly/DSS. База этого этапа `7cadd96abea36e7cedb9c48565dc8c5a5d152706`. Основание серии `9a5fba890eb295eb9673fb8f47b2a6861edab8f9`. Приоритет имеет заданная оператором последовательность 50 → 47 → 48 → 49 → 51. Статусы планирования и исторические оценки в исходных карточках датированы их созданием. Результаты исполнения указаны ниже. Виза открыта.

Истории выполняются по порядку 1–6. EP-0032 и EP-0034 дают действующие сохранения и расчёт мест. Объект строится независимо от места спасения и действия EP-0049. Числа A-1–A-7 проверяются как допущения баланса. Вход в зону станции завершает контрольный полёт.

Осмотр оператором после автоматических проверок. Проверить силуэт при поворотах, места и контейнеры, доступные команды, остаток топлива и пайков, паузу, дрейф после исчерпания. Доступ к штатной сцене спасения появится в EP-0049.

Для каждой функциональной истории запускаются указанные проверки и связанные регрессии в Debug из корня DSS. Выборки повторяются для интеграции. Лимит 300000 мс с остановкой дерева. В `D:/DeepSpaceSaga/artifacts/validation/ep-0047/20261212-01a2697f/<имя>` сохраняются command.txt и <имя>.trx. Для документов проверяются ссылки, контракты и публикации. Игра NOT RUN, оператор.

## Покрытие

| История | Критерии | Изменение | Проверка и ожидаемый результат |
|---|---|---|---|
| EP-0047-US-0001 | AC-01 | [EP-0047-US-0001-TK-0001-hull](EP-0047-US-0001-solo-flight/EP-0047-US-0001-TK-0001-hull/EP-0047-US-0001-TK-0001-hull.md) | План · `DeepSpaceSaga.Client.Tests` · `Ep0047Us0001Tk0001Tests.LoadsShuttleProfile`. Сверить штатный каталог и копию в сборке. Для каждого нового ID ожидать ровно одно определение, для ship.tetrarch по-прежнему hullMax 400. |
| EP-0047-US-0001 | AC-02 | [EP-0047-US-0001-TK-0002-factory](EP-0047-US-0001-solo-flight/EP-0047-US-0001-TK-0002-factory/EP-0047-US-0001-TK-0002-factory.md) | План · `DeepSpaceSaga.Engine.Tests` · `Ep0047Us0001Tk0002Tests.SoloCaptainFlies`. В контрольном мире задать капитана с собственным CrewId, точку (0,0), 0°, 125 кг, станцию (0,−12000) и Speed0. После навигации и 1 с движения расстояние меньше на 1 км, ручной разворот меняет направление. Отклонить NaN, пустой ID, чужую роль, заправку <0 и >150. |
| EP-0047-US-0001 | AC-03 | [EP-0047-US-0001-TK-0003-silhouette](EP-0047-US-0001-solo-flight/EP-0047-US-0001-TK-0003-silhouette/EP-0047-US-0001-TK-0003-silhouette.md) | План · `DeepSpaceSaga.Client.Tests` · `Ep0047Us0001Tk0003Tests.GlyphTracksCourse`. Сравнить растровые кадры при 0° и 90° на двух масштабах и при повторном открытии демо. Проверить разницу масок маркеров, ориентацию носа и сохранность рамки выбора. |
| EP-0047-US-0002 | AC-01 | [EP-0047-US-0002-TK-0001-holds](EP-0047-US-0002-shuttle-capacity/EP-0047-US-0002-TK-0001-holds/EP-0047-US-0002-TK-0001-holds.md) | План · `DeepSpaceSaga.Client.Tests` · `Ep0047Us0002Tk0001Tests.RescueHoldIsHalfTonne`. Разобрать обе записи из сборки, сравнить тип категории, ID и независимые пределы 500 и 100000. |
| EP-0047-US-0002 | AC-02 | [EP-0047-US-0002-TK-0002-capacity](EP-0047-US-0002-shuttle-capacity/EP-0047-US-0002-TK-0002-capacity/EP-0047-US-0002-TK-0002-capacity.md) | План · `DeepSpaceSaga.Engine.Tests` · `Ep0047Us0002Tk0002Tests.RoundTripsIndependentHolds`. В тестовом мире без новых заданий проверить слоты с 0, 1 и 2 пассажирами, пустой и заполненный бак. Для операций с трюмом использовать штатный путь с допустимым грузом известной массы в тестовом порту. Отказы не меняют трюм и деньги. |
| EP-0047-US-0002 | AC-03 | [EP-0047-US-0002-TK-0003-labels](EP-0047-US-0002-shuttle-capacity/EP-0047-US-0002-TK-0003-labels/EP-0047-US-0002-TK-0003-labels.md) | План · `DeepSpaceSaga.Client.Tests` · `Ep0047Us0002Tk0003Tests.ShuttleLabelsMatch`. Сравнить наборы и подстановки, проверить непустое значение и отсутствие дубликатов. |
| EP-0047-US-0002 | AC-04 | [EP-0047-US-0002-TK-0004-summary](EP-0047-US-0002-shuttle-capacity/EP-0047-US-0002-TK-0004-summary/EP-0047-US-0002-TK-0004-summary.md) | План · `DeepSpaceSaga.Client.Tests` · `Ep0047Us0002Tk0004Tests.ShipShowsTwoHolds`. Сверить представление пустого и загруженного судна при 400/500 и 500/500 кг, при 125 и 25 кг топлива. Проверить переключение на носитель без остаточных строк. Локализация из предыдущего тикета. |
| EP-0047-US-0003 | AC-01 | [EP-0047-US-0003-TK-0001-supplies](EP-0047-US-0003-emergency-rations/EP-0047-US-0003-TK-0001-supplies/EP-0047-US-0003-TK-0001-supplies.md) | План · `DeepSpaceSaga.Contracts.Tests` · `Ep0047Us0003Tk0001Tests.ReadsOptionalShuttle`. Проверить round-trip с 12 пайками и дробными 124,75 кг, 1247,5 км. При отсутствии поля ожидать null. |
| EP-0047-US-0003 | AC-02 | [EP-0047-US-0003-TK-0002-reserve](EP-0047-US-0003-emergency-rations/EP-0047-US-0003-TK-0002-reserve/EP-0047-US-0003-TK-0002-reserve.md) | План · `DeepSpaceSaga.Engine.Tests` · `Ep0047Us0003Tk0002Tests.ConsumesReserveOnce`. Проверить 43 199 999 и 43 200 000 календарных мс, паузу и Save/Load с обеих сторон. Через 300 000 000 мс от нуля у капитана 6, грузовой лимит 1000 кг. 13 и −1 отклонить до публикации. Проверку посадки завершает следующий тикет. |
| EP-0047-US-0003 | AC-03 | [EP-0047-US-0003-TK-0003-readiness](EP-0047-US-0003-emergency-rations/EP-0047-US-0003-TK-0003-readiness/EP-0047-US-0003-TK-0003-readiness.md) | План · `DeepSpaceSaga.Engine.Tests` · `Ep0047Us0003Tk0003Tests.ChecksReserveBeforeBoarding`. Проверить 4+0, 3+1 и 3+0 аварийных и товарных пайков. Для носителя без укладки сохранить существующее правило. |
| EP-0047-US-0003 | AC-04 | [EP-0047-US-0003-TK-0004-reserve-ui](EP-0047-US-0003-emergency-rations/EP-0047-US-0003-TK-0004-reserve-ui/EP-0047-US-0003-TK-0004-reserve-ui.md) | План · `DeepSpaceSaga.Client.Tests` · `Ep0047Us0003Tk0004Tests.ReserveDoesNotFillCargo`. Подать через экран снимки со значениями 12, 11 и 0, другой ShipId и null. Остаток трюмов не меняется. |
| EP-0047-US-0004 | AC-01 | [EP-0047-US-0004-TK-0001-distance](EP-0047-US-0004-flight-fuel/EP-0047-US-0004-TK-0001-distance/EP-0047-US-0004-TK-0001-distance.md) | План · `DeepSpaceSaga.Motion.Tests` · `Ep0047Us0004Tk0001Tests.IntegratesArcsAndStops`. Ожидать 30 км за 30 с на 1 км/с по полному кругу 12°/с. Торможение 0,25 км/с² с 1 км/с за 10 с даёт 2 км, разгон от нуля до предела 1 за 10 с даёт 8 км. Разбиение участков даёт тот же результат. |
| EP-0047-US-0004 | AC-02 | [EP-0047-US-0004-TK-0002-fuel-ledger](EP-0047-US-0004-flight-fuel/EP-0047-US-0004-TK-0002-fuel-ledger/EP-0047-US-0004-TK-0002-fuel-ledger.md) | План · `DeepSpaceSaga.Engine.Tests` · `Ep0047Us0004Tk0002Tests.PreservesSubKilogramFuel`. Сравнить 10 км одним отрезком и 4×2,5 с записью и чтением между шагами. Проверить дробь 1, дробь при нуле, пропущенный fuelAmountKg шаттла, повтор снимка и обычный межстанционный резерв. |
| EP-0047-US-0004 | AC-03 | [EP-0047-US-0004-TK-0003-cutoff](EP-0047-US-0004-flight-fuel/EP-0047-US-0004-TK-0003-cutoff/EP-0047-US-0004-TK-0003-cutoff.md) | План · `DeepSpaceSaga.Engine.Tests` · `Ep0047Us0004Tk0003Tests.CutsThrustAtDistance`. Подать 1 кг на 1 км/с и один шаг 12 с либо 9+1+2 с, в том числе в развороте. Сравнить позицию, курс и одно событие, проверить Load после потери тяги. На паузе и при вращении на месте расход ноль. |
| EP-0047-US-0004 | AC-04 | [EP-0047-US-0004-TK-0004-fuel-ui](EP-0047-US-0004-flight-fuel/EP-0047-US-0004-TK-0004-fuel-ui/EP-0047-US-0004-TK-0004-fuel-ui.md) | План · `DeepSpaceSaga.Client.Tests` · `Ep0047Us0004Tk0004Tests.ShowsRangeWithoutRecalculation`. Сравнить 124,75 и 1247,5, положительный остаток 0,001 и пустой бак. После смены мира предупреждение исчезает. |
| EP-0047-US-0005 | AC-01 | [EP-0047-US-0005-TK-0001-guard](EP-0047-US-0005-shuttle-controls/EP-0047-US-0005-TK-0001-guard/EP-0047-US-0005-TK-0001-guard.md) | План · `DeepSpaceSaga.Engine.Tests` · `Ep0047Us0005Tk0001Tests.ShuttleCannotLaunchSortie`. С валидными идентификаторами шаттла и ревизией ожидать CarrierNotReady, отсутствие боя и неизменный мир. Повторить на носителе с крылом и проверить прежний запуск. |
| EP-0047-US-0005 | AC-02 | [EP-0047-US-0005-TK-0002-commands](EP-0047-US-0005-shuttle-controls/EP-0047-US-0005-TK-0002-commands/EP-0047-US-0005-TK-0002-commands.md) | План · `DeepSpaceSaga.Client.Tests` · `Ep0047Us0005Tk0002Tests.HidesCarrierActions`. В headless-проверке подменить подтверждённый снимок носителя на шаттл и обратно. Сравнить действия мыши и клавиатуры, число отправленных боевых запросов на шаттле ноль. |
| EP-0047-US-0005 | AC-03 | [EP-0047-US-0005-TK-0003-shuttle-check](EP-0047-US-0005-shuttle-controls/EP-0047-US-0005-TK-0003-shuttle-check/EP-0047-US-0005-TK-0003-shuttle-check.md) | План · `DeepSpaceSaga.Engine.Tests` · `Ep0047Us0005Tk0003Tests.RoundTripsShuttleJourney`. Через настоящую локальную сессию и файлы слотов сравнить непрерывный полёт и паузу с перезагрузкой через 502 500 физических мс. Остаток на границе 74,75 кг. Использовать управляемое время и точку на 1200 км строго впереди, контроль на расстоянии 200 км. При касании порога нет стыковки и платы. Отрезки продвигать детерминированно в Engine, в точках проверки передавать поставленный на паузу Engine в LocalGameSessionConnection, сверять реальные файлы и снимки, не измерять время через Sleep. |
| EP-0047-US-0006 | AC-01, AC-02 | [EP-0047-US-0006-TK-0001-contracts](EP-0047-US-0006-documentation/EP-0047-US-0006-TK-0001-contracts/EP-0047-US-0006-TK-0001-contracts.md) | ImpactReview — сверить команды, поля, единицы и ограничения с реализованными результатами функциональных историй и их проверками. Для каждого найденного документа есть изменение или проверенное объяснение его отсутствия. |
| EP-0047-US-0006 | AC-02, AC-03 | [EP-0047-US-0006-TK-0002-board](EP-0047-US-0006-documentation/EP-0047-US-0006-TK-0002-board/EP-0047-US-0006-TK-0002-board.md) | BoardTrace — открыть все ссылки, разрешить US/TK и проверить отсутствие циклов. Сверить количество карточек с файлами и соответствие публикаций истории Git. В отчёте разделены проверки кода, окна и приёмка владельцем. |
| EP-0047-US-0002 | AC-02 | [EP-0047-US-0002-TK-0005-passenger-fixture](EP-0047-US-0002-shuttle-capacity/EP-0047-US-0002-TK-0005-passenger-fixture/EP-0047-US-0002-TK-0005-passenger-fixture.md) | DemoEp0034Us0001Tk0003Tests и Ep0047 |
| EP-0047-US-0004 | AC-02 | [EP-0047-US-0004-TK-0005-module-order](EP-0047-US-0004-flight-fuel/EP-0047-US-0004-TK-0005-module-order/EP-0047-US-0004-TK-0005-module-order.md) | VoyageFuelAccountingTests и Ep0047 |
| EP-0047-US-0004 | AC-02 | [EP-0047-US-0004-TK-0006-fresh-market](EP-0047-US-0004-flight-fuel/EP-0047-US-0004-TK-0006-fresh-market/EP-0047-US-0004-TK-0006-fresh-market.md) | QuotedTradeExecutionTests, VoyageFuelAccountingTests и Ep0047 |
| EP-0047-US-0001 | AC-03 | [EP-0047-US-0001-TK-0004-marker-size](EP-0047-US-0001-solo-flight/EP-0047-US-0001-TK-0004-marker-size/EP-0047-US-0001-TK-0004-marker-size.md) | Ep0047Us0001Tk0003Tests.GlyphTracksCourse и масштаб карты |
| EP-0047-US-0004 | AC-02 | [EP-0047-US-0004-TK-0007-fuel-basis](EP-0047-US-0004-flight-fuel/EP-0047-US-0004-TK-0007-fuel-basis/EP-0047-US-0004-TK-0007-fuel-basis.md) | Ep0047Us0004Tk0002Tests.PreservesSubKilogramFuel |
| EP-0047-US-0001 | AC-02 | [EP-0047-US-0001-TK-0005-speed-limit](EP-0047-US-0001-solo-flight/EP-0047-US-0001-TK-0005-speed-limit/EP-0047-US-0001-TK-0005-speed-limit.md) | Ep0047Us0001Tk0002Tests.SoloCaptainFlies |
| EP-0047-US-0006 | AC-01, AC-02, AC-03 | [EP-0047-US-0006-TK-0003-review-sync](EP-0047-US-0006-documentation/EP-0047-US-0006-TK-0003-review-sync/EP-0047-US-0006-TK-0003-review-sync.md) | ImpactReview, BoardTrace |

## Публикации

### EP-0047-US-0001

AC-01–03. Сверены паспорт, контрольный полёт к станции, отмена сближения ручным поворотом, отказ от повреждённой сборки и маски поворота с рамкой выбора. Соседние проверки Approach и масштабирования прошли. Нового старта нет. Движение и груз принадлежат движку, вид выбирается по подтверждённым ID.

Проверено на `72120e71883591633a4a08d7da39d03054376a28` в Debug. Игра NOT RUN, оператор. Команды и TRX сохранены в каталогах прогонов.

- us1-Engine — 21/21, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0047/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Engine.Tests/debug/DeepSpaceSaga.Engine.Tests.dll --filter FullyQualifiedName~Ep0047|FullyQualifiedName~Engine.Tests.ApproachCommandTests. --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0047\20261212-01a2697f\us1-Engine --logger trx;LogFileName=us1-Engine.trx`.
- us1-Client — 19/19, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0047/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0047|FullyQualifiedName~LocalMapScalePolicyTests --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0047\20261212-01a2697f\us1-Client --logger trx;LogFileName=us1-Client.trx`.

### EP-0047-US-0002

AC-01–04. Проверены ограничения загрузки, адресные покупки и продажа 100 кг с сохранением 400 и 500, отдельные вместимости, места и строки RU/EN. В us2-Engine 2/25 отказов в EP-0034 из-за создания копии мира без манифеста. После TK-0005 повторены оба набора с настоящим Demo. Пределы трюмов проверяются до записи и на загрузке. Резерв питания добавляется далее.

Проверено на `a20591bcbd8bc5af60b5044d809faf2383c484d6` в Debug. Игра NOT RUN, оператор. Команды и TRX сохранены в каталогах прогонов.

- us2b-Engine — 25/25, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0047/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Engine.Tests/debug/DeepSpaceSaga.Engine.Tests.dll --filter FullyQualifiedName~Ep0047|FullyQualifiedName~Engine.Tests.ApproachCommandTests.|FullyQualifiedName~DemoEp0034Us0001 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0047\20261212-01a2697f\us2b-Engine --logger trx;LogFileName=us2b-Engine.trx`.
- us2b-Client — 28/28, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0047/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0047|FullyQualifiedName~LocalMapScalePolicyTests|FullyQualifiedName~Client.Tests.ShipScreenTests. --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0047\20261212-01a2697f\us2b-Client --logger trx;LogFileName=us2b-Client.trx`.

### EP-0047-US-0003

AC-01–04. После повторной загрузки на границе списывается одна порция на человека. Контрольные суммы запасов 4+0 и 3+1 разрешают посадку, 3+0 даёт отказ при свободном кресле. Автономный расчёт и StationJobBlocker совпадают. Старый снимок не выдаёт укладку, UI проверяет владельца и не включает запас в массу.

Проверено на `a1a6f6ad4dc16d617e2eceeab6973d889527e36b` в Debug. Игра NOT RUN, оператор. Команды и TRX сохранены в каталогах прогонов.

- us3-Engine — 27/27, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0047/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Engine.Tests/debug/DeepSpaceSaga.Engine.Tests.dll --filter FullyQualifiedName~Ep0047|FullyQualifiedName~Engine.Tests.ApproachCommandTests.|FullyQualifiedName~DemoEp0034Us0001 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0047\20261212-01a2697f\us3-Engine --logger trx;LogFileName=us3-Engine.trx`.
- us3-Client — 29/29, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0047/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0047|FullyQualifiedName~LocalMapScalePolicyTests|FullyQualifiedName~Client.Tests.ShipScreenTests. --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0047\20261212-01a2697f\us3-Client --logger trx;LogFileName=us3-Client.trx`.
- us3-Contracts — 1/1, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0047/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Contracts.Tests/debug/DeepSpaceSaga.Contracts.Tests.dll --filter FullyQualifiedName~Ep0047 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0047\20261212-01a2697f\us3-Contracts --logger trx;LogFileName=us3-Contracts.trx`.

### EP-0047-US-0004

AC-01–04. Интеграл по участкам, дробь в файле, дуга, дрейф при разбиении 9+1+2, отсутствие повторного события и вывод малых значений проверены. В us4-Engine 16 ошибок VoyageFuelAccountingTests. Порядок записей менял цель проверки эффективности, а независимый рынок наследовал контекст из сохранения Demo. TK-0005 и TK-0006 исправили обе причины. Дополнительно повторены все проверки QuotedTradeExecutionTests. Команды применяются после списания за прошедший интервал. Обычное резервирование не менялось.

Проверено на `3156bac8c5a376c67912b3fe0044ad403df234fb` в Debug. Игра NOT RUN, оператор. Команды и TRX сохранены в каталогах прогонов.

- us4b-Engine — 116/116, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0047/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Engine.Tests/debug/DeepSpaceSaga.Engine.Tests.dll --filter FullyQualifiedName~Ep0047|FullyQualifiedName~Engine.Tests.ApproachCommandTests.|FullyQualifiedName~DemoEp0034Us0001|FullyQualifiedName~VoyageFuelAccountingTests|FullyQualifiedName~SpeedHoldEngineTests|FullyQualifiedName~QuotedTradeExecutionTests --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0047\20261212-01a2697f\us4b-Engine --logger trx;LogFileName=us4b-Engine.trx`.
- us4b-Client — 30/30, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0047/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0047|FullyQualifiedName~LocalMapScalePolicyTests|FullyQualifiedName~Client.Tests.ShipScreenTests. --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0047\20261212-01a2697f\us4b-Client --logger trx;LogFileName=us4b-Client.trx`.
- us4b-Contracts — 1/1, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0047/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Contracts.Tests/debug/DeepSpaceSaga.Contracts.Tests.dll --filter FullyQualifiedName~Ep0047 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0047\20261212-01a2697f\us4b-Contracts --logger trx;LogFileName=us4b-Contracts.trx`.
- us4b-Motion — 11/11, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0047/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Motion.Tests/debug/DeepSpaceSaga.Motion.Tests.dll --filter FullyQualifiedName~Ep0047|FullyQualifiedName~HoldMotion --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0047\20261212-01a2697f\us4b-Motion --logger trx;LogFileName=us4b-Motion.trx`.

### EP-0047-US-0005

AC-01–03. Сверены окончательный diff и границы подключения. Кнопка и F8 не открывают вылет, прямой запрос отклонён. Соседние вылеты и клавиши проверены в памяти. Через остановленную локальную сессию и файл обе траектории до первого входа в радиус 200 км дали 25 кг, 6 пайков и 1000 кг свободно. В середине 74,75 кг, автоплаты нет.

Проверено на `b184fc46d96aec96d79f5ffa9e01a33229aa108d` в Debug. Игра NOT RUN, оператор. Команды и TRX сохранены в каталогах прогонов.

- us5-Engine — 125/125, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0047/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Engine.Tests/debug/DeepSpaceSaga.Engine.Tests.dll --filter FullyQualifiedName~Ep0047|FullyQualifiedName~Engine.Tests.ApproachCommandTests.|FullyQualifiedName~DemoEp0034Us0001|FullyQualifiedName~VoyageFuelAccountingTests|FullyQualifiedName~SpeedHoldEngineTests|FullyQualifiedName~QuotedTradeExecutionTests|FullyQualifiedName~Ep0029Us0005Tk0003Tests --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0047\20261212-01a2697f\us5-Engine --logger trx;LogFileName=us5-Engine.trx`.
- us5-Client — 38/38, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0047/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0047|FullyQualifiedName~LocalMapScalePolicyTests|FullyQualifiedName~Client.Tests.ShipScreenTests.|FullyQualifiedName~TacticalBattle.BattleKeyTests. --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0047\20261212-01a2697f\us5-Client --logger trx;LogFileName=us5-Client.trx`.
- us5-Contracts — 1/1, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0047/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Contracts.Tests/debug/DeepSpaceSaga.Contracts.Tests.dll --filter FullyQualifiedName~Ep0047 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0047\20261212-01a2697f\us5-Contracts --logger trx;LogFileName=us5-Contracts.trx`.
- us5-Motion — 11/11, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0047/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Motion.Tests/debug/DeepSpaceSaga.Motion.Tests.dll --filter FullyQualifiedName~Ep0047|FullyQualifiedName~HoldMotion --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0047\20261212-01a2697f\us5-Motion --logger trx;LogFileName=us5-Motion.trx`.

### EP-0047-US-0006

AC-01 и AC-02. Проверены зависимости и уникальность ID в рабочем дереве, соответствие каждой карточки опубликованному коммиту, итоговые правила и карта влияния. Проверка навигации и графа прошла с ограничениями в FinalValidation.md. Сверка на `60013fef6b4f7b008db15df9b085d1807ab15633`. Только Markdown, программные тесты неприменимы. Окно NOT RUN, оператор.

### EP-0047-US-0001

Повтор AC-01–03 после ревью. Обе тёмные панели, интервалы между ними, яркий двигатель и рамка проверены в пикселях при радиусе из реальной политики карты. Поворот проверен дополнительно при увеличенной отрисовке. Реальное окно не запускалось.

Проверено на `0e56b904595997f3b86ec0d192b3ecd03be4a198` в Debug. Игра NOT RUN, оператор. Команды и TRX сохранены в каталогах прогонов.

- review1-Engine — 125/125, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0047/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Engine.Tests/debug/DeepSpaceSaga.Engine.Tests.dll --filter FullyQualifiedName~Ep0047|FullyQualifiedName~Engine.Tests.ApproachCommandTests.|FullyQualifiedName~DemoEp0034Us0001|FullyQualifiedName~VoyageFuelAccountingTests|FullyQualifiedName~SpeedHoldEngineTests|FullyQualifiedName~QuotedTradeExecutionTests|FullyQualifiedName~Ep0029Us0005Tk0003Tests --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0047\20261212-01a2697f\review1-Engine --logger trx;LogFileName=review1-Engine.trx`.
- review1-Client — 38/38, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0047/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0047|FullyQualifiedName~LocalMapScalePolicyTests|FullyQualifiedName~Client.Tests.ShipScreenTests.|FullyQualifiedName~TacticalBattle.BattleKeyTests. --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0047\20261212-01a2697f\review1-Client --logger trx;LogFileName=review1-Client.trx`.
- review1-Contracts — 1/1, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0047/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Contracts.Tests/debug/DeepSpaceSaga.Contracts.Tests.dll --filter FullyQualifiedName~Ep0047 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0047\20261212-01a2697f\review1-Contracts --logger trx;LogFileName=review1-Contracts.trx`.
- review1-Motion — 11/11, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0047/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Motion.Tests/debug/DeepSpaceSaga.Motion.Tests.dll --filter FullyQualifiedName~Ep0047|FullyQualifiedName~HoldMotion --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0047\20261212-01a2697f\review1-Motion --logger trx;LogFileName=review1-Motion.trx`.

### EP-0047-US-0004

После ревью повторены AC-01–04. Воспроизведение для дроби 0,9 и стоимости 41 даёт остаток 21 кредит при обоих вариантах шага. Полёт, сохранение и обычные рейсы повторены.

Проверено на `5041e36b40827320e6279ea17e16c05d8cf20232` в Debug. Игра NOT RUN, оператор. Команды и TRX сохранены в каталогах прогонов.

- review4-Engine — 125/125, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0047/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Engine.Tests/debug/DeepSpaceSaga.Engine.Tests.dll --filter FullyQualifiedName~Ep0047|FullyQualifiedName~Engine.Tests.ApproachCommandTests.|FullyQualifiedName~DemoEp0034Us0001|FullyQualifiedName~VoyageFuelAccountingTests|FullyQualifiedName~SpeedHoldEngineTests|FullyQualifiedName~QuotedTradeExecutionTests|FullyQualifiedName~Ep0029Us0005Tk0003Tests --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0047\20261212-01a2697f\review4-Engine --logger trx;LogFileName=review4-Engine.trx`.
- review4-Client — 38/38, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0047/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0047|FullyQualifiedName~LocalMapScalePolicyTests|FullyQualifiedName~Client.Tests.ShipScreenTests.|FullyQualifiedName~TacticalBattle.BattleKeyTests. --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0047\20261212-01a2697f\review4-Client --logger trx;LogFileName=review4-Client.trx`.
- review4-Contracts — 1/1, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0047/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Contracts.Tests/debug/DeepSpaceSaga.Contracts.Tests.dll --filter FullyQualifiedName~Ep0047 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0047\20261212-01a2697f\review4-Contracts --logger trx;LogFileName=review4-Contracts.trx`.
- review4-Motion — 11/11, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0047/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Motion.Tests/debug/DeepSpaceSaga.Motion.Tests.dll --filter FullyQualifiedName~Ep0047|FullyQualifiedName~HoldMotion --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0047\20261212-01a2697f\review4-Motion --logger trx;LogFileName=review4-Motion.trx`.

### EP-0047-US-0001

После проверки границ профиля повторены все AC. Недопустимая скорость отбрасывается до публикации. Проверены и штатный маркер, и полёт с сохранением.

Проверено на `977037b9fe52d29c0acf12e205bebd26279a4691` в Debug. Игра NOT RUN, оператор. Команды и TRX сохранены в каталогах прогонов.

- review1b-Engine — 125/125, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0047/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Engine.Tests/debug/DeepSpaceSaga.Engine.Tests.dll --filter FullyQualifiedName~Ep0047|FullyQualifiedName~Engine.Tests.ApproachCommandTests.|FullyQualifiedName~DemoEp0034Us0001|FullyQualifiedName~VoyageFuelAccountingTests|FullyQualifiedName~SpeedHoldEngineTests|FullyQualifiedName~QuotedTradeExecutionTests|FullyQualifiedName~Ep0029Us0005Tk0003Tests --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0047\20261212-01a2697f\review1b-Engine --logger trx;LogFileName=review1b-Engine.trx`.
- review1b-Client — 38/38, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0047/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0047|FullyQualifiedName~LocalMapScalePolicyTests|FullyQualifiedName~Client.Tests.ShipScreenTests.|FullyQualifiedName~TacticalBattle.BattleKeyTests. --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0047\20261212-01a2697f\review1b-Client --logger trx;LogFileName=review1b-Client.trx`.
- review1b-Contracts — 1/1, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0047/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Contracts.Tests/debug/DeepSpaceSaga.Contracts.Tests.dll --filter FullyQualifiedName~Ep0047 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0047\20261212-01a2697f\review1b-Contracts --logger trx;LogFileName=review1b-Contracts.trx`.
- review1b-Motion — 11/11, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0047/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Motion.Tests/debug/DeepSpaceSaga.Motion.Tests.dll --filter FullyQualifiedName~Ep0047|FullyQualifiedName~HoldMotion --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0047\20261212-01a2697f\review1b-Motion --logger trx;LogFileName=review1b-Motion.trx`.

### EP-0047-US-0006

Все AC документационной истории. Проверены зависимости и уникальность ID в рабочем дереве, соответствие каждой карточки опубликованному коммиту, итоговые правила и карта влияния. Проверка навигации и графа прошла с ограничениями в FinalValidation.md. Сверка на `c3ac2eaa6e1dacbe4a56db39384b8a78e7ac65f6`. Только Markdown, программные тесты неприменимы. Окно NOT RUN, оператор.

| Изменение | SHA, подтверждённый на origin |
|---|---|
| EP-0047 Register scope and verification plan on shared branch | `15b2d9452e15421ea03ec4ecd1888e5bf51b91af` |
| EP-0047-US-0001-TK-0001 Define rescue hull and propulsion profile | `d00eefd3457e041f3b8f065ac6709d9cf947dd95` |
| EP-0047-US-0001-TK-0002 Construct and validate a solo rescue shuttle | `a9744de05cf5521bfc93b592636d190dfd1b28f5` |
| EP-0047-US-0001-TK-0003 Render a directional rescue shuttle marker | `72120e71883591633a4a08d7da39d03054376a28` |
| EP-0047-US-0001 Record story checks and review | `d2008a17b0c3313b1e9a6a2b4f08e6242ca50b5d` |
| EP-0047-US-0002-TK-0001 Define a half-tonne rescue hold | `463b9fbe2a722984754d1258d45b136f7b9cee44` |
| EP-0047-US-0002-TK-0002 Enforce independent holds and passenger capacity during load and trade | `9d547d33d72c7e0a3e9a77d9f881c37174ba0c51` |
| EP-0047-US-0002-TK-0003 Localize rescue ship capacity and supply labels | `7f12018ed3e4f039b07347546e4a9ac098b32ea4` |
| EP-0047-US-0002-TK-0004 Show live seats holds and tank on the rescue ship | `837f74c6dea42e2346f971e892c1db5fc2864aa5` |
| EP-0047-US-0002-TK-0005 Load passenger fixtures with the installed scenario package | `a20591bcbd8bc5af60b5044d809faf2383c484d6` |
| EP-0047-US-0002 Record story checks and review | `c1de512322354ea9958a68d9236ccf4a4b490b3c` |
| EP-0047-US-0003-TK-0001 Expose optional rescue supplies in authoritative snapshots | `14014169b52945cb1401259ad21357250d8ab299` |
| EP-0047-US-0003-TK-0002 Persist and consume isolated emergency meals on calendar boundaries | `d43a4ca2c795cdeec22ff13630e358161d5735d5` |
| EP-0047-US-0003-TK-0003 Count emergency meals for passenger readiness | `27161d73c342b120159bb6d1deb451fe723d7361` |
| EP-0047-US-0003-TK-0004 Display emergency meals and boarding shortage separately | `a1a6f6ad4dc16d617e2eceeab6973d889527e36b` |
| EP-0047-US-0003 Record story checks and review | `f0108e421b82b8f8b43b7cacb808c0ae2c09f06e` |
| EP-0047-US-0004-TK-0001 Integrate travelled distance across speed caps and turns | `e237f9322060152ab9d8e7fa710638d939252828` |
| EP-0047-US-0004-TK-0002 Meter rescue flight with a persistent fractional fuel balance | `689803267d1d6bf7d5e7ebc60e480116c6cbbb89` |
| EP-0047-US-0004-TK-0003 Cut rescue thrust at the first exhausted motion millisecond | `72d9835a81c2c49e356bcb601729dcae6334dbc3` |
| EP-0047-US-0004-TK-0004 Show precise fuel range and persistent drift notice | `c4ee78702eac798014bf15b09fe19a8f0c939048` |
| EP-0047-US-0004-TK-0005 Append the new engine without shifting existing definitions | `725a8c64a6b02e95c1ff36d4607254db69c095de` |
| EP-0047-US-0004-TK-0006 Drop inherited package ownership when constructing a new market fixture | `3156bac8c5a376c67912b3fe0044ad403df234fb` |
| EP-0047-US-0004 Record story checks and review | `75d3bea3a5f70e79b46d3db86cab71b80d13bc39` |
| EP-0047-US-0005-TK-0001 Reject owned sortie requests from a rescue shuttle | `ed15f25ed4f866d285536069300e7aa581021c2a` |
| EP-0047-US-0005-TK-0002 Hide carrier-only controls and reject stale input on ship change | `f146865bdc2103d44e80b527e770a6114e8a1d14` |
| EP-0047-US-0005-TK-0003 Verify shuttle journey across local snapshots and on-disk continuation | `b184fc46d96aec96d79f5ffa9e01a33229aa108d` |
| EP-0047-US-0005 Record story checks and review | `2e2872d45b17754e8b7477833b3ff321327cb699` |
| EP-0047-US-0006-TK-0001 Document rescue flight supplies seats and session controls | `ad7a617efc14f5d834689ecee1a4b3b911e231ae` |
| EP-0047-US-0006-TK-0002 Synchronize requirements evidence and graph after integration | `60013fef6b4f7b008db15df9b085d1807ab15633` |
| EP-0047-US-0006 Verify documentation and publication coverage | `d92a648dddd0d4e854c2ceab1e12f8076daa94d6` |
| EP-0047-US-0001-TK-0004 Render cockpit and engine at the actual player marker radius | `0e56b904595997f3b86ec0d192b3ecd03be4a198` |
| EP-0047-US-0001 Record story checks and review | `08bbb28375865b0e3e2f3fc7b1bb3cb136b4f8f2` |
| EP-0047-US-0004-TK-0007 Allocate fuel cost at each consumed kilogram boundary | `5041e36b40827320e6279ea17e16c05d8cf20232` |
| EP-0047-US-0004 Record story checks and review | `fa20e7172c6e4ac3360ca5de313f1b4097b1ea58` |
| EP-0047-US-0001-TK-0005 Reject invalid rescue speed before adopting a save | `977037b9fe52d29c0acf12e205bebd26279a4691` |
| EP-0047-US-0001 Record story checks and review | `a4b5872d8bddcfdc44d03e7f457a35314dfab582` |
| EP-0047-US-0006-TK-0003 Synchronize requirements evidence and graph after integration | `c3ac2eaa6e1dacbe4a56db39384b8a78e7ac65f6` |
| EP-0047-US-0006 Verify documentation and publication coverage | `ef2eb0d52bc701866a347d6b98f656608395f1b7` |
