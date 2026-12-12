# EP-0052 · Исполнение

База origin/main 9a5fba890eb295eb9673fb8f47b2a6861edab8f9. Ветка origin/feature/ep-0052-movement-forecast. В исходном Board было 11 функциональных историй без TK. US-0011 снята. Виза открыта.

G6. В базе отсутствуют EP-0049 и EP-0051 из feature/ep-0050-scenario-content. Связанные с Aurora X проверки требуют интеграции. Не переносим несвязанные изменения из той ветки.

## Порядок и покрытие

Для US-0001…0004 и US-0013 номера AC соответствуют пунктам Completion evidence. Для остальных применяется нумерация Acceptance criteria в карточке. Карточки уточняются до изменения кода. Сначала US-0001 → 0002 → 0003 → 0004, затем 0005 → 0006, далее 0007, 0008, 0009, 0010, 0012 и документация. Проверка новых режимов с предыдущими прогнозами повторяется в конце.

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

### US-0005 · проверка истории

- 4259148abc4f94b4273d29a4ae9c6f6cce291f38 EP-0052-US-0004 Record story verification and review · push подтверждён
- 7763ef9fe5b6305ae83495ab5b0bc19bb45f586f EP-0052 Register supplied implementation tickets and dependencies for stories 5 through 12 · push подтверждён
- 2206d706007ba34834e744e43e12383cd008f94f EP-0052-US-0005-TK-0001 Propagate ordered salvo outcomes over hull and armor · push подтверждён
- fc04ddbf9b16e5abe99c45f1bbe3146e8aa1fa44 EP-0052-US-0005-TK-0002 Transmit optional forecast modifiers and activation flag · push подтверждён
- 0139ff61bf36e929b3f3e9e36dcbf40f62eff456 EP-0052-US-0005-TK-0003 Ship forecast tuning and localized commands · push подтверждён
- ddc0de24b524aac0c6a7cf93cb7e2db7a0424703 EP-0052-US-0005-TK-0004 Load strictly validated forecast parameters from the catalog sibling · push подтверждён
- fc6131e2c06e71a1f86a4ae1746af8edd6185548 EP-0052-US-0005-TK-0005 Distinguish disabled and destroyed targets in both pilot cards · push подтверждён
- 640a951c00017757ab89166fc963b1d16908dd25 EP-0052-US-0005-TK-0006 Verify all ten shipped tactical layouts · push подтверждён
- d33b15b825422b7c0a44b8b4d9c70e7795b2d871 EP-0052-US-0005-TK-0007 Pin owned pilot layout and measured absorption · push подтверждён
- e9c680c829b1acc7cc278566b4a54cb4d8f4b5dc EP-0052-US-0005-TK-0008 Cover the third seed-one target and resulting button positions · push подтверждён

Проверен e9c680c829b1acc7cc278566b4a54cb4d8f4b5dc. Client Release · Ep0052Us0005Tk0003Tests,Ep0052Us0005Tk0005Tests,FireForecastTests,PilotCardFireBlockTests · 21/21 PASS, 0 ошибок и пропусков. R/us5allClient.trx. Самопроверка по совокупному diff. AC-01–07 проверены через ThreeStates, QueueOracle, CardOutcomes и PlanInvalidation, обе карточки и загрузчик. В игре изменить стрелков, сверить суммы и отсутствие отключения у носителя. На fc6131e2c R/us5Engine.trx и R/us5Client.trx выявили четыре расхождения с каталогом и снимком main, на d33b15b82 R/us5fixClient.trx осталось одно по высоте. Разбор в TK-0006–0008. Перепроверены все проекты. Motion Ep0052Us0005Tk0001Tests,LimitsAndChanceTests 14 PASS R/us5allMotion.trx · Contracts Ep0052Us0005Tk0002Tests 2 PASS R/us5allContracts.trx · Engine Ep0052Us0005Tk0004Tests,TacticalBattle.ContentLoaderTests 157 PASS R/us5allEngine.trx · Client Ep0052Us0005Tk0003Tests,Ep0052Us0005Tk0005Tests,FireForecastTests,PilotCardFireBlockTests 21 PASS R/us5allClient.trx Виза и нативный запуск остаются оператору.

### US-0006 · проверка истории

- f1e87c00ef41409f9038c9fc50cc60bd86acda89 EP-0052-US-0005 Record story verification and review · push подтверждён
- 4f1f0c93780406098171770abf3b08eab4da9ce1 EP-0052-US-0006-TK-0001 Represent the first actual decoy shot separately from queue position · push подтверждён
- 468132b17380febbb5193df0b1247b4ccf195295 EP-0052-US-0006-TK-0002 Project decoy alternatives for every eligible incoming shot · push подтверждён
- 60fbe3f537364f97fcd2486ddf525cfd53a70f48 EP-0052-US-0006-TK-0003 Compare ordinary, evasion and first-shot decoy risks · push подтверждён

Проверен 60fbe3f537364f97fcd2486ddf525cfd53a70f48. Client Release · Ep0052Us0006Tk0003Tests,Ep0052Us0005Tk0005Tests,PilotCardFireBlockTests · 17/17 PASS, 0 ошибок и пропусков. R/us6Client.trx. Самопроверка по совокупному diff. AC-01–07 TwoRows, OldRow, EachPotentialFirst, NoChargesOrCarrier, FirstActual, DefenseCost. Проверены условный порядок, эффект после пропуска и затраты, границы сознания и неизменность команд. В игре сравнить условные варианты и отдельно первый пропуск. Contracts Ep0052Us0006Tk0001Tests 2 PASS R/us6Contracts.trx · Engine Ep0052Us0006Tk0002Tests,TacticalBattle.DecoyTests,AnomalySalvoTests 22 PASS R/us6Engine.trx · Client Ep0052Us0006Tk0003Tests,Ep0052Us0005Tk0005Tests,PilotCardFireBlockTests 17 PASS R/us6Client.trx Виза и нативный запуск остаются оператору.

### US-0007 · проверка истории

- ce5a276037d01b99dc8b6b959a4513342caefd7c EP-0052-US-0006 Record story verification and review · push подтверждён
- 408c873c485eccb347b7d9a5c8afe33d8cfcdd86 EP-0052-US-0007-TK-0001 Expose aimed mode and applied accuracy on tactical records · push подтверждён
- f9ecf33f2c3d0357d3e763be0abddd542b531b2a EP-0052-US-0007-TK-0002 Apply the larger command bonus before clamping and round aimed damage · push подтверждён
- ef6ae3393f1637b5daccb87d534e3ef30ace11ff EP-0052-US-0007-TK-0003 Validate and resolve aimed fire in initiative order · push подтверждён
- 1121250e5f1957c8219b68c651c47ab003b71539 EP-0052-US-0007-TK-0004 Preview aimed chances and preserve individual damage weights · push подтверждён
- a32640ff1f03961383ce8f012056b39a94408817 EP-0052-US-0007-TK-0005 Toggle aimed fire and compare modes in both pilot layouts · push подтверждён

Проверен a32640ff1f03961383ce8f012056b39a94408817. Client Release · Ep0052Us0007Tk0004Tests,Ep0052Us0007Tk0005Tests,PilotCardFireBlockTests,FireForecastTests,ForecastTabTests · 23/23 PASS, 0 ошибок и пропусков. R/us7Client.trx. Самопроверка по совокупному diff. AC-01 и последующие. Проверены границы направления и скорости, смена режима, атомарность запроса, поглощение и веса округлений. Ревью цепочки от применённого манёвра до результата не выявило расхождений. Оператору сравнить обе карточки при изменении режима и после прилёта. Motion Ep0052Us0007Tk0002Tests,LimitsAndChanceTests 14 PASS R/us7Motion.trx · Contracts Ep0052Us0007Tk0001Tests 2 PASS R/us7Contracts.trx · Engine Ep0052Us0007Tk0003Tests,TacticalBattle.DecoyTests,AnomalySalvoTests 22 PASS R/us7Engine.trx · Client Ep0052Us0007Tk0004Tests,Ep0052Us0007Tk0005Tests,PilotCardFireBlockTests,FireForecastTests,ForecastTabTests 23 PASS R/us7Client.trx Виза и нативный запуск остаются оператору.

### US-0008 · проверка истории

- 24fc09df7f341d395f5eddf2505efedc6590543e EP-0052-US-0007 Record story verification and review · push подтверждён
- 78db7a3d08dd6bbbad919ab6a9a252138a5ac0c7 EP-0052-US-0008-TK-0001 Distinguish explicit tracking orders and skip results · push подтверждён
- 9c3c8b7be3c445150668489a9503ac2c52357269 EP-0052-US-0008-TK-0002 Resolve tracking contact after movement and sequential fire · push подтверждён
- d716ff57a54851244064ccfed03b0841d699b08c EP-0052-US-0008-TK-0003 Show tracking state and projected contact loss across both layouts · push подтверждён
- 9e138f42eb4e078cc9b6d4c859c4d43427e31b04 EP-0052-US-0008-TK-0004 Keep tracked targets out of fire previews and replay confirmed modes · push подтверждён
- 44d89a2a844848eaff3c413f0c0d398488e30470 EP-0052-US-0008-TK-0005 Compare session and reference victory with identical enemy self destruction · push подтверждён
- dd0bad0920d5dab61ac9d20fe64d106494203de1 EP-0052-US-0008-TK-0006 Verify replay against deployed pilot ids and current shot count · push подтверждён
- 61d235f33a0ed48493ea61466d33e347ad70ee9f EP-0052-US-0008 Record story verification and review · push подтверждён

Проверен dd0bad0920d5dab61ac9d20fe64d106494203de1. Client Release · Ep0052Us0008Tk0003Tests,Ep0052Us0008Tk0004Tests,PilotCardFireBlockTests,PhaseSalvoTests,PilotCardSalvoBlockTests,FireForecastTests,ForecastTabTests · 31/31 PASS, 0 ошибок и пропусков. R/us8fixClient.trx. Самопроверка по совокупному diff. Все AC сопровождения, срыва, выбора максимума и повторов. При ревью выявлены разные условия прямой сессии и устаревшие ожидания сцены. Первый прогон 9e138f42e R/us8Contracts.trx, R/us8Engine.trx и R/us8Client.trx 2/2, 59/61, 28/31 соответственно, фильтры те же. TK5–6 устранили расхождения эталонов. Оператору осмотреть два пропуска, последующий выстрел и смену цели. Contracts Ep0052Us0008Tk0001Tests 2 PASS R/us8fixContracts.trx · Engine Ep0052Us0008Tk0002Tests,Ep0052Us0007Tk0003Tests,TacticalBattle.DecoyTests,TacticalBattle.SessionTests 61 PASS R/us8fixEngine.trx · Client Ep0052Us0008Tk0003Tests,Ep0052Us0008Tk0004Tests,PilotCardFireBlockTests,PhaseSalvoTests,PilotCardSalvoBlockTests,FireForecastTests,ForecastTabTests 31 PASS R/us8fixClient.trx Виза и нативный запуск остаются оператору.

### US-0009 · проверка истории

- 23de79f9cbf6f29c8d69c6851fe6f94135d7ff5c EP-0052-US-0008 Record story verification and review · push подтверждён
- 5238bbd6d43b050ba4afe580a45c106c5886464b EP-0052-US-0009-TK-0001 Separate recovery orders from confirmed on-board state · push подтверждён
- c3f39b6df079cd97197ab2dfde8dddc8ca01afd1 EP-0052-US-0009-TK-0002 Recover returning wings after the last shot and settle carrier losses · push подтверждён
- 28086c0f8c31aba0dd88df53a7c1ba8c7461a9f3 EP-0052-US-0009-TK-0003 Validate recovery with the whole maneuver and retain only defensive actions · push подтверждён
- 62743f4ea71b31a0ea4fbd070fef482ee44d1126 EP-0052-US-0009-TK-0004 Keep return intent through maneuver edits and warn before the last landing · push подтверждён
- 481b7fd49b9b9fe4c5a8e20a54aec6004a479af5 EP-0052-US-0009-TK-0005 Show home radius and recovered ids without field markers · push подтверждён

Проверен 481b7fd49b9b9fe4c5a8e20a54aec6004a479af5. Client Release · Ep0052Us0009Tk0004Tests,Ep0052Us0009Tk0005Tests,PilotCardMoveBlockTests,PilotCardFireBlockTests,MovementOrdersTests,ForecastTabTests · 27/27 PASS, 0 ошибок и пропусков. R/us9Client.trx. Самопроверка по совокупному diff. AC возврата. Границы 29,99/30/30,01, группа, автоматическая фаза, защита, два счётчика и загрузка вылета. Проверены статус и ID при повторном построении итогов. Ревью пути начисления опыта подтвердило исключение уничтоженных и защиту по BattleId и CrewId. Оператору проверить зоны, прокрутку и отмену до подтверждения. Contracts Ep0052Us0009Tk0001Tests 4 PASS R/us9Contracts.trx · Engine Ep0052Us0009Tk0002Tests,Ep0052Us0009Tk0003Tests,Ep0029Us0007Tk0002Tests,Ep0029Us0006Tk0002Tests,TacticalBattle.SessionTests 63 PASS R/us9Engine.trx · Client Ep0052Us0009Tk0004Tests,Ep0052Us0009Tk0005Tests,PilotCardMoveBlockTests,PilotCardFireBlockTests,MovementOrdersTests,ForecastTabTests 27 PASS R/us9Client.trx Виза и нативный запуск остаются оператору.

### US-0010 · проверка истории

- 55eec41743e2a942ae273b22e61151901f64f20c EP-0052-US-0009 Record story verification and review · push подтверждён
- c14881dd4794a52111d4128ac75c8efc46d47d59 EP-0052-US-0010-TK-0001 Normalize rear outcomes by current hull and select with one uniform draw · push подтверждён
- e0ed129bdcfa5020ab27dc7a588c2a2c79b12ca6 EP-0052-US-0010-TK-0002 Use one weighted damage draw for both sides on rear hits · push подтверждён
- 369bb09bb175a3ce7b3220421d6d63b129b46e06 EP-0052-US-0010-TK-0003 Share weighted rear predictions and report only applied hull loss · push подтверждён
- 43c1338d42650eaff36485fa54a4c91353b96a10 EP-0052-US-0010-TK-0004 Compare both rule sets and explicit orders across the five tactical series · push подтверждён
- 1a6aa951f609b4ddf93d1e6fc142273ea2a2a633 EP-0052-US-0010-TK-0005 Verify the active weighted rear flag and the isolated legacy fallback · push подтверждён
- 6588a5c45e71f634b23924e1968576747556e33b EP-0052-US-0010-TK-0006 Keep legacy rear forecast checks and pin new nonlethal outcome · push подтверждён

Проверен 6588a5c45e71f634b23924e1968576747556e33b. Client Release · Ep0052Us0010Tk0003Tests,Ep0052Us0005Tk0005Tests,Ep0052Us0006Tk0003Tests,FireForecastTests,PhaseSalvoTests,PilotCardSalvoBlockTests · 16/16 PASS, 0 ошибок и пропусков. R/us10fixClient.trx. Самопроверка по совокупному diff. Все AC — порог, одинаковые веса, одно число RNG, симметрия, первый изменённый результат, путь без просмотра и с просмотром. Прогон 43c1338d4 R/us10Motion.trx 6/6, R/us10Engine.trx 145/146 и R/us10Client.trx 15/16 с теми же фильтрами, D5 потребовал разделить старые проверки. TK5–6 изменили только два теста, результаты пяти отдельных запусков Engine по FullyQualifiedName~SeriesParityTests.<тактика> на 43c1338d4 сохранены. R/us10<тактика>Engine.trx, по 1/1 PASS без пропусков. Для каждой тактики 1000 seed, совпадение полного исхода прямых и явных приказов, V4 отдельно. Победы A / сумма ходов / расход / отключены / уничтожены, актуальная версия и V4 соответственно. Dogfight 858/28762/27714/2489/4091 и 884/29753/27945/2134/4382. Raid 583/27257/29018/4011/2615 и 599/29928/30292/3408/3095. Defence 837/46574/29930/2617/4275 и 854/46539/29986/2218/4581. Balanced 767/50464/32302/3051/4049 и 755/52325/32613/2589/4373. Commander 914/36062/31619/2676/4237 и 930/35796/31792/2292/4509. Сдвиг к отключению вместо гибели ожидаем при D2, D3. Сопоставление одинаковых боёв до первой кормы не выявило побочного изменения RNG. Проверка баланса оператором остаётся открытой. Motion Ep0052Us0010Tk0001Tests,Ep0052Us0005Tk0001Tests,Ep0052Us0007Tk0002Tests 6 PASS R/us10fixMotion.trx · Engine Ep0052Us0010Tk0002Tests,Ep0052Us0010Tk0004Tests,TacticalBattle.SalvoTests,AnomalySalvoTests,TacticalBattle.OutcomeTests,TacticalBattle.GoldenBattleTests,InitiativeFireTests,Ep0052Us0005Tk0004Tests 146 PASS R/us10fixEngine.trx · Client Ep0052Us0010Tk0003Tests,Ep0052Us0005Tk0005Tests,Ep0052Us0006Tk0003Tests,FireForecastTests,PhaseSalvoTests,PilotCardSalvoBlockTests 16 PASS R/us10fixClient.trx Виза и нативный запуск остаются оператору.

### US-0012 · проверка истории

- dd3b5d109408746acb659238317994320589ebe4 EP-0052-US-0010 Record story verification and review · push подтверждён
- 42a70bb1ea7108067223187beceaa142fc66fdf5 EP-0052-US-0012-TK-0001 Localize approach controls and warn of automatic carrier fire · push подтверждён
- 0b58b56593ba2c1ea77e55863db6685378d8fb74 EP-0052-US-0012-TK-0002 Bind approach steps to one command and accepted battle revision · push подтверждён
- e0c7862b253dc30b82ec0ab6fef6b4884497482e EP-0052-US-0012-TK-0003 Dispatch approach from window updates and keep stop available during movement · push подтверждён
- b216a1cfd7d0e6786d86c17e5f8029372b3225c3 EP-0052-US-0012-TK-0004 Compare full manual and accelerated combat traces and campaign receipts · push подтверждён

Проверен b216a1cfd7d0e6786d86c17e5f8029372b3225c3. Engine Release · DemoEp0036Us0007Tk0002Tests,DemoEp0043Us0003Tk0003Tests,TacticalBattle.SessionTests · 48/48 PASS, 0 ошибок и пропусков. R/us12Engine.trx. Самопроверка по совокупному diff. AC-01–05. Сравнение снимков, очередей, RNG, наград и повтора захвата, штатное движение, ввод и запрет повторной отправки. Проверка без окна через createNativeWindow=false. Дополнительно G6 проверен на временном дереве b2c3f31c96532058ad2f25ab1e76bd1020f5ab2e, commit 5a08adec8282781aff678c733898076533b0ba17, git merge-tree этой версии с 235b373b1b6293df733f1e5bd9c012733c73333e. Release Client в R/combined, DSS_EP0052_SCENARIO=Aurora, FullyQualifiedName~Ep0052Us0012Tk0004Tests, 3/3 PASS, 0 пропусков R/aurora12.trx. Ветка EP-0050 не включена в поставку. Оператору проверить кнопку во время показа и предупреждение до старта. Client Ep0052Us0012Tk0001Tests,Ep0052Us0012Tk0002Tests,Ep0052Us0012Tk0003Tests,Ep0052Us0012Tk0004Tests,BattleNavigationTests,PhaseSalvoTests 33 PASS R/us12Client.trx · Engine DemoEp0036Us0007Tk0002Tests,DemoEp0043Us0003Tk0003Tests,TacticalBattle.SessionTests 48 PASS R/us12Engine.trx Виза и нативный запуск остаются оператору.

### US-0009 · повторная проверка после ревью

212ae058f53df5229ed95bb700d0f29bf4cb5477 EP-0052-US-0009-TK-0007 Direct the incoming shot at the recovering drone · push подтверждён

869d0f82c9808b654ed11a84b4930e54ea7f421f EP-0052-US-0009-TK-0006 Freeze shot endpoints before recovery and label recovered targets · push подтверждён

Проверен 212ae058f53df5229ed95bb700d0f29bf4cb5477 Release, ошибок и пропусков нет. Engine Ep0052Us0009Tk0002Tests,Ep0052Us0009Tk0003Tests,Ep0029Us0007Tk0002Tests,Ep0029Us0006Tk0002Tests,TacticalBattle.SessionTests · 64/64 PASS R/review9bEngine.trx

Ревью и повторная сверка AC посадки и итогов. На 869d0f82c R/review9Engine.trx 63/64 (1 ошибка, 0 пропусков, ИИ выбрал носитель). Исправлен выбор цели только в тесте. На той же версии сохранены R/review9Client.trx 27/27 и R/review9Contracts.trx 4/4 PASS, 0 пропусков, фильтры всех трёх проектов совпадают с исходной проверкой US-0009. Точка приёма огня зафиксирована до посадки на границе 30. Проверены обе локали.

### US-0003 · повторная проверка после ревью

ff24788a1852e3992ded32326244423e44ca2426 EP-0052-US-0003-TK-0002 Keep unresolved rear exposure uncertain after an absorbed witness · push подтверждён

Проверен ff24788a1852e3992ded32326244423e44ca2426 Release, ошибок и пропусков нет. Client RearExposureTests,ForecastTabTests,TabletopMoveTests,PilotCardMoveBlockTests · 10/10 PASS R/review3Client.trx

Ревью AC риска. Фиксированная поза с полным поглощением и непрерывный диапазон с неполным доказательством дают разные подписи. Угол и условия допустимости не менялись.

### US-0008 · повторная проверка после ревью

77026d52408b2dd24c220a438b9018b32c028fce EP-0052-US-0008-TK-0007 Project valid tracking bonus and explain changed tracking target · push подтверждён

Проверен 77026d52408b2dd24c220a438b9018b32c028fce Release, ошибок и пропусков нет. Contracts Ep0052Us0008Tk0001Tests · 2/2 PASS R/review8Contracts.trx · Engine Ep0052Us0008Tk0002Tests,Ep0052Us0007Tk0003Tests,TacticalBattle.DecoyTests,TacticalBattle.SessionTests · 61/61 PASS R/review8Engine.trx · Client Ep0052Us0008Tk0003Tests,Ep0052Us0008Tk0004Tests,PilotCardFireBlockTests,PhaseSalvoTests,PilotCardSalvoBlockTests,FireForecastTests,ForecastTabTests,ForecastTabTests,PilotCardMoveBlockTests,EnemyReachTests,TabletopMoveTests · 41/41 PASS R/review8Client.trx

Проверены AC-03 и прогноз из US-0002. В обоих представлениях шанс 60% меняется до 70/80% с учётом цели, границы 30° и сброса при 30,01°. Ревью исключило двойной учёт в Fire. Подпись смены и новая серия проверены в двух локалях.

### US-0005 · повторная проверка после ревью

da1eac7e200f37410c98e70168848569507babc1 EP-0052-US-0005-TK-0011 Assert forecast panel bounds and visible decisions in tactical scenes · push подтверждён

6025c3e17ba617d36a2163c06f8d58862e77660d EP-0052-US-0005-TK-0010 Keep shot counter stable and assert percentages at the launch boundary · push подтверждён

ff8d34f5d1ba9c0c7a1874b2030161b875abd371 EP-0052-US-0005-TK-0009 Reveal queue decisions only when playback reaches each slot · push подтверждён

Проверен da1eac7e200f37410c98e70168848569507babc1 Release, ошибок и пропусков нет. Client Ep0019ViewTests.Scene_layout_matches_design_spec,Ep0019ViewTests.Scene_texts_match_design_spec · 14/14 PASS R/review5cClient.trx

Ревью AC прогноза и воспроизведения. На ff8d34f5d R/review5{Contracts,Motion,Engine,Client}.trx с фильтрами US-0005 плюс ResultsPhaseTests,ForecastTabTests,PhaseSalvoTests,PilotCardSalvoBlockTests,TabletopSalvoTests в Client. 2/2, 14/14, 157/157 и 66/72, пропусков нет. Три различия области действий и три старых ожидания будущих выстрелов. На 6025c3e17 R/review5bClient.trx с добавлением Ep0019ViewTests.Scene_layout_matches_design_spec 75/79, 0 пропусков, все прежние 72 прошли, четыре старых размера в Move и Fire. TK11 изменяет только проверку сцен. Повторено всё затронутое. Проверены очередь, окно до 300 мс, до и на 1275 мс, запуск следующего выстрела и повтор. Скрытые решения до запуска не перечисляются. Учитывается расширение панели на 48, карточек на 149 и 157. В seed 1 новый итог D5 на ходу 24.

## Служебные публикации после US-0012

- f3f66b7cd23b28dd648d8499f94c01cf11e67f39 EP-0052-US-0012 Record story verification and review · push подтверждён
- d72e8acc763082c88b3c83077bcdc081e09a676c EP-0052-US-0009 Record regression checks after independent review · push подтверждён
- 316d2d155dfacb9f4ff6de3e7321174f6d7f16df EP-0052-US-0003 Record regression checks after independent review · push подтверждён
- 27abecf90e338b0918c9a01163fb1ee28b698e1f EP-0052-US-0008 Record regression checks after independent review · push подтверждён
- 78b40aa56e95e50ba122b9be3370d2016395563f EP-0052-US-0005 Record regression checks after independent review · push подтверждён

При работе над US-0004 в 4c1e431cc попали 30 параллельно подготовленных карточек с картами. В df757cd23 они отделены от поставки без удаления локальных файлов, в 7763ef9fe проверены и зарегистрированы отдельно. История публикаций сохранена. Правку оператора в EpicExecutionPrompt.md не включали.

## Документация и охват

Сверены diff от 9a5fba890, типы команд и снимков, JSON, имена режимов и ссылки во всём репозитории. Состояние нормативных текстов проверено по текущим источникам.

| Документ | Что сверено и изменено |
|---|---|
| [Требования](../../Documentation/01-Requirements/EngineRequirements.md) | Владение расчётом, выбор приказов, условия исхода и остановка автодвижения |
| [Механика и архитектура](../../Documentation/04-Engineering/TacticalBattle.md) | Проверены Motion и Engine, порядок clamp, ловушки и аномалий, порог, веса, совместимость каталога, раскрытие слотов, жизненный цикл |
| [Экран](../../Documentation/02-FirstRelease/Screens/TacticalBattle.md) | Отражены Shift, наведение, сравнение, сближение, оба варианта карточки и ожидание в очереди |
| [Итоги](../../Documentation/02-FirstRelease/Screens/BattleResults.md) | Проверены идентификаторы принятых дронов и потери |
| [Сохранения](../../Documentation/04-Engineering/SaveFormat.md) | Разделены временные команды и сохранённые последствия. Формат Save22 не расширен |
| [Указатель](../../Documentation/README.md) и [Graphify](../../Documentation/06-Tooling/GraphifyRebuild.md) | Обновлены темы и правила описания неполного охвата Board |
| [Реестр Board](../README.md), [эпик](Documentation.md), 12 историй и 50 TK | Сверены идентификаторы, исправления, статусы, зависимости и карта. Отдельная виза не получена |
| EP-0015, 0017, 0019, 0020, 0023, 0024, 0029, 0042 | В Documentation.md каждого отмечено уточнение правил. Сохранены исходные критерии и старые замеры |

Поиск вне этих файлов охватил корневые руководства, stories, src, tests, tools и данные. Ссылки на переход с карты, настройку боя, паузу, доступность сохранений и debug не задают новых правил прогнозирования. Подготовка графики, формат ресурсов, тактики ИИ, базовый урон, мировое время, миграции и правила выбора пленных не менялись. Старые V4 и эталоны одновременного залпа остаются историческими. Сценарный стык G6 проверяется отдельно на составе веток.

## План итоговой проверки

Проекты и фильтры для общей Release-сборки после US-0013. Команды и R приведены выше, дополнительно MSBuild получает -p:NuGetAudit=false -p:UseSharedCompilation=false -p:IncludeSourceRevisionInInformationalVersion=false. Каждый набор использует отдельный TRX и лимит 300000 мс. Выбор объединяет проверки историй без повторов, соседние ввод, локализацию, воспроизведение, построение макетов, вылет, сохранение и награды.

- Client · EnemyReachTests,TabletopMoveTests,MovementOrdersTests,ForecastTabTests,PilotCardMoveBlockTests,RearExposureTests,SecondTurnTests,PhaseMoveInputTests,Ep0052Us0005Tk0003Tests,Ep0052Us0005Tk0005Tests,FireForecastTests,PilotCardFireBlockTests,Ep0052Us0006Tk0003Tests,Ep0052Us0007Tk0004Tests,Ep0052Us0007Tk0005Tests,Ep0052Us0008Tk0003Tests,Ep0052Us0008Tk0004Tests,PhaseSalvoTests,PilotCardSalvoBlockTests,Ep0052Us0009Tk0004Tests,Ep0052Us0009Tk0005Tests,Ep0052Us0010Tk0003Tests,Ep0052Us0012Tk0001Tests,Ep0052Us0012Tk0002Tests,Ep0052Us0012Tk0003Tests,Ep0052Us0012Tk0004Tests,BattleNavigationTests,ResultsPhaseTests,TabletopSalvoTests,Ep0019ViewTests.Scene_layout_matches_design_spec,Ep0019ViewTests.Scene_texts_match_design_spec,PilotCardCommandsInputTests
- Motion · Ep0052Us0005Tk0001Tests,LimitsAndChanceTests,Ep0052Us0007Tk0002Tests,Ep0052Us0010Tk0001Tests
- Contracts · Ep0052Us0005Tk0002Tests,Ep0052Us0006Tk0001Tests,Ep0052Us0007Tk0001Tests,Ep0052Us0008Tk0001Tests,Ep0052Us0009Tk0001Tests
- Engine · Ep0052Us0005Tk0004Tests,TacticalBattle.ContentLoaderTests,Ep0052Us0006Tk0002Tests,TacticalBattle.DecoyTests,AnomalySalvoTests,Ep0052Us0007Tk0003Tests,Ep0052Us0008Tk0002Tests,TacticalBattle.SessionTests,Ep0052Us0009Tk0002Tests,Ep0052Us0009Tk0003Tests,Ep0029Us0007Tk0002Tests,Ep0029Us0006Tk0002Tests,Ep0052Us0010Tk0002Tests,Ep0052Us0010Tk0004Tests,TacticalBattle.SalvoTests,TacticalBattle.OutcomeTests,TacticalBattle.GoldenBattleTests,InitiativeFireTests,DemoEp0036Us0007Tk0002Tests,DemoEp0043Us0003Tk0003Tests

Дополнительно Engine по одному SeriesParityTests.Dogfight, Raid, Defence, Balanced, Commander с полным именем класса для каждого метода. Сверить SHA-256 пяти файлов series-*.signatures.txt с первым прогоном, включая число вызовов RNG на каждом seed. Для совместной сборки с Aurora X отдельно повторить Ep0052Us0012Tk0004Tests. За пределами набора остаются несвязанные тесты всей solution, замеры FPS, звук и физический ввод. Игра — NOT RUN, оператор.

### US-0013 · проверка истории

- fc8a952a655b5bc84f107e21604d5e4700086adf EP-0052-US-0013-TK-0001 · push подтверждён.

На этой версии AC1–6 PASS. Изменены только Markdown, программные тесты и форматирование C# неприменимы. Сверены описания по файлам выше, все 99 путей src и tests указаны в Code context. 80 документов, 832 относительные ссылки с проверкой локальных заголовков, 12 историй, 50 отдельных TK с коммитами. Нет потерянных ID или путей. git diff --check для тикета и от базы чист. В ходе ревью сопоставлены D2–D12 с активными параметрами JSON, порядок пропусков, хранение результата и совместимость V4.

Graphify запускался из DSS через ../.graphify-venv/Scripts/python.exe -X utf8 tools/graphify/rebuild.py с PYTHONHASHSEED=0, DSS_GRAPH_SEMANTICS=R/semantics и DSS_GRAPH_OUTPUT=R/graph. Исходный HEAD 78b40aa56 с документами TK1 в рабочем дереве. После публикации сверены SHA-256 всех 2837 входов, 25 источников R/semantics/graph-semantic-ep52.json и 18 производных файлов из R/graph/verification.json. Полный R/graph/graph.json содержит 38 987 узлов, 96 887 рёбер, без несуществующих концов и петель. R/graph/graph.html объединяет 1164 сообщества. Структурный охват — 1501 файл кода и 1336 Markdown по списку утилиты. 11 связей историй EP-0052 с реализацией внесены отдельным фрагментом, выводы о назначении отмечены INFERRED. Служебные статусы эпика не входят в граф. 1970 неразрешённых связей и 1503 петли исключены, 4994 ссылочных символа без расположения. Предупреждение AST относится к ModulePanelLocalizationTests.cs, строка 25. Сохранён весь комплект проверки R/graph с отчётом GRAPH_REPORT.md. Граф служит для навигации.
