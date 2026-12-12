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

### US-0003 · проверка истории

- 5b642c15594a6cf77cb61ebdae89accecc39484c EP-0052-US-0002 Record story verification and review · push подтверждён
- 3f3d3ef46d7f92fdbc7aacb18fe9a1bdedbc2f0a EP-0052-US-0003-TK-0001 Show rear arcs and feasible incoming attacks · push подтверждён

Проверен 3f3d3ef46d7f92fdbc7aacb18fe9a1bdedbc2f0a. Client Release · RearExposureTests,ForecastTabTests,TabletopMoveTests,PilotCardMoveBlockTests · 10/10 PASS, 0 ошибок и пропусков. R/us3.trx. Самопроверка по совокупному diff. AC1–4 RearRequiresOneFeasibleArmedShooterPose и ForecastTabTests. AC5 список строится для каждой активной цели, отрисовка и ввод проверены TabletopMoveTests и PilotCardMoveBlockTests. В игре сверить двух стрелков и исчезновение меток при развороте. На этапе Move будущие выстрелы неизвестны. Виза и нативный запуск остаются оператору.

### US-0004 · проверка истории

- c07ff0648b1eaa7e8be977866e34ed2f28671af7 EP-0052-US-0003 Record story verification and review · push подтверждён
- 4c1e431cc0c7aabeaf1f413b8898774b256e6425 EP-0052-US-0004-TK-0001 Preview a second turn while Shift is held · push подтверждён
- df757cd2338657bd4ec9036c4698c4f78e4d786c EP-0052-US-0004 Separate concurrent Board planning from the second-turn delivery · push подтверждён
- 34e01acbda2a0fc6f94fd2661b00151b19c2588f EP-0052-US-0004-TK-0002 Check exact seed-one order restoration and Russian rounding · push подтверждён

Проверен 34e01acbda2a0fc6f94fd2661b00151b19c2588f. Client Release · SecondTurnTests,TabletopMoveTests,MovementOrdersTests,PilotCardMoveBlockTests,PhaseMoveInputTests · 12/12 PASS, 0 ошибок и пропусков. R/us4fix.trx. Самопроверка по совокупному diff. AC1–4 TrialUsesEndPoseAndNeverEntersMoveRequest и проверки ввода. Исходное падение 11/12 в R/us4.trx из-за устаревшего числа скорости, исходный снимок main и новое точное сравнение разобраны в TK-0002. Изменения соседних карточек, попавшие в 4c1e431cc при параллельном планировании, отделены в df757cd23, локальные оригиналы сохранены. Проверить Shift со стрелками, щелчок, потерю фокуса и Shift+Tab в игре. Виза и нативный запуск остаются оператору.
