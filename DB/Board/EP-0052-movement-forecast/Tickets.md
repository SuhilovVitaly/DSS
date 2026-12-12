# EP-0052 · Исполнение

База origin/main 9a5fba890eb295eb9673fb8f47b2a6861edab8f9. Ветка origin/feature/ep-0052-movement-forecast. В исходном Board было 11 функциональных историй без TK. US-0011 снята. Виза открыта.

G6. В базе отсутствуют EP-0049 и EP-0051 из feature/ep-0050-scenario-content. Связанные с Aurora X проверки требуют интеграции. Не переносим несвязанные изменения из той ветки.

## Порядок и покрытие

Номера AC соответствуют порядку Completion evidence каждой истории. Карточки уточняются до изменения кода. Сначала US-0001 → 0002 → 0003 → 0004, затем 0005 → 0006, далее 0007, 0008, 0009, 0010, 0012 и документация. Проверка новых режимов с предыдущими прогнозами повторяется в конце.

## Проверки

Из DSS, Release. R = D:/DeepSpaceSaga/artifacts/validation/ep-0052/01a26bea. Для проекта P используем dotnet build tests/DeepSpaceSaga.P.Tests -c Release --artifacts-path R/build -m:1 -nr:false, dotnet format whitespace с --include по изменённым .cs. После публикации истории выполняем dotnet test R/build/bin/DeepSpaceSaga.P.Tests/release/DeepSpaceSaga.P.Tests.dll --filter F --results-directory R --logger "trx;LogFileName=N.trx". F объединяет указанные FullyQualifiedName~имя через |. Лимит дерева 300000 мс. Игра и ручная проверка 1280×720 в двух локалях — NOT RUN, оператор. Отчёты по историям ниже.

## Публикации и проверки

### US-0001 · проверка истории

- 10e8c1e36317d198e18cc60cc1bc2949c2922082 EP-0052-US-0001-TK-0001 Show enemy maneuver boundary and straight-course reference · push подтверждён

Проверен 10e8c1e36317d198e18cc60cc1bc2949c2922082. Client Release · EnemyReachTests,TabletopMoveTests,MovementOrdersTests,ForecastTabTests · 12/12 PASS, 0 ошибок и пропусков. R/us1.trx. Самопроверка по совокупному diff. AC1–4 по EveryEdgeUsesCurrentThrustAndSpeedSpecificTurn и MovementOrdersTests, AC5–6 по OnlyCurrentEnemyHoverPaintsWithoutChangingOrders и TabletopMoveTests. Изменяются только пиксели, исходный план сохраняется. В игре навести на два разных дрона, сменить масштаб и убрать курсор. Оранжевый контур и ромб должны исчезнуть вместе. Виза и нативный запуск остаются оператору.

### US-0002 · проверка истории

- 04733a2a875fb6fc0fcebb53b6f0f51936b64fe4 EP-0052-US-0001 Record story verification and review · push подтверждён
- 520bffac2065532dfb9b55f78ae730392a630453 EP-0052-US-0002-TK-0001 Classify post-move target access and conditional hits · push подтверждён

Проверен 520bffac2065532dfb9b55f78ae730392a630453. Client Release · ForecastTabTests,PilotCardMoveBlockTests,EnemyReachTests,TabletopMoveTests · 11/11 PASS, 0 ошибок и пропусков. R/us2.trx. Самопроверка по совокупному diff. AC1–4 ContinuousAccessSeparatesTouchFromRangeAndAbsorption, AC5 PilotCardMoveBlockTests и TabletopMoveTests. Углы, дальность, скорость и тепловая линия используют параметры снимка, в расчёт не входит будущий залп. Сравнить в игре правку перетаскиванием и кнопками с последующим списком Fire. Запрет возврата зависит от US-0009. Виза и нативный запуск остаются оператору.
