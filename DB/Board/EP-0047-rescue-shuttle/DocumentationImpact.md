# EP-0047 · Влияние на документы

Проверены отслеживаемые Markdown в репозитории, включая README, руководства и Board. Для кода и данных сопоставлены изменения от `7cadd96abea36e7cedb9c48565dc8c5a5d152706` с историями и тестами в [реестре](Execution.md). Выборка по `rescue-shuttle, PassengerCapacity, emergencyRations, rescueFuelUsedFraction, fuelEfficiencyKmPerKg, F8, SpeedHold, собственн.*вылет, пассажирск.*кают, топлив.*бак`. Планы зависимых эпиков и датированные результаты сохранены. История исполнения и публикации текущего эпика ведутся отдельно в [реестре](Execution.md).

Ограничения F8 касаются только шаттла. Общий запуск на носителе и диагностическая песочница сохраняют поведение. Численные ограничения коллекций и условия рейсов обычных кораблей не менялись.

| Документ | Результат сверки |
|---|---|
| `DB/Documentation/00-Process/CLAUDE.md` | Сверено. Упоминание смежной функции, правила этой области не меняются. |
| `DB/Documentation/01-Requirements/EngineRequirements.md` | Общие инварианты шаттла уточняются в итоговой сверке. |
| `DB/Documentation/01-Requirements/FirstReleaseRequirements.md` | Сверено. Упоминание смежной функции, правила этой области не меняются. |
| `DB/Documentation/02-FirstRelease/Mechanics/CargoHold.md` | Контейнеры `rescue-a` и `rescue-b` вмещают по 500 кг. Адресная покупка проверяет выбранный трюм и общий остаток до оплаты. Свободное место второго контейнера не компенсирует перегрузку первого. Аварийные пайки и бак отделены от товарного груза. |
| `DB/Documentation/02-FirstRelease/Mechanics/CrewAndHabitation.md` | У шаттла два места в `living.quarters.mk1`. Одно занимает капитан. Суточная норма для обоих кресел составляет четыре пайка. Дефицит запрещает посадку и сохраняет число свободных мест. Каждые 12 календарных часов на человека расходуется один паёк, сначала из аварийных двенадцати, затем из трюма. Повтор снимка и восстановление на той же границе расход не повторяют. |
| `DB/Documentation/02-FirstRelease/Mechanics/Fuel.md` | У свободно летящего шаттла бак вмещает 150 кг. Каждый килограмм даёт 10 км пути. Движок интегрирует скорость по физическому времени между изменениями управления. Дуга учитывается по длине, вращение на месте бесплатно. На первой миллисекунде исчерпания прекращаются сближение, поворот и тяга. Дальше корабль летит по касательной с последней скоростью. Новый манёвр получает `rescue_out_of_fuel`. Во время рейса с зарезервированным топливом повторного списания за путь нет. |
| `DB/Documentation/02-FirstRelease/Mechanics/TacticalMapAndManeuvering.md` | Сверено. Упоминание смежной функции, правила этой области не меняются. |
| `DB/Documentation/02-FirstRelease/Screens/BattleResults.md` | Сверено. Упоминание смежной функции, правила этой области не меняются. |
| `DB/Documentation/02-FirstRelease/Screens/Finance.md` | Сверено. Упоминание смежной функции, правила этой области не меняются. |
| `DB/Documentation/02-FirstRelease/Screens/GameSession.md` | На карте шаттл обозначен коротким корпусом с парным остеклением. На мелком масштабе остаётся контур. Направление соответствует курсу. Для шаттла вход в бой и F8 отключены, при потере тяги видна надпись о дрейфе. |
| `DB/Documentation/02-FirstRelease/Screens/Ship.md` | Для `ship.rescue-shuttle` панель показывает прочность, капитана, свободные места, аварийный запас и нехватку еды, загрузку каждого трюма, бак и дальность. Положительный остаток меньше сотой отмечается знаком < перед порогом. Сведения берутся из подтверждённого снимка игрока. Панель крыла и услуги носителя недоступны. Закрытие возвращает к карте. |
| `DB/Documentation/02-FirstRelease/Screens/TacticalBattle.md` | Сверено. Упоминание смежной функции, правила этой области не меняются. |
| `DB/Documentation/02-FirstRelease/Screens/TacticalBattleSetup.md` | Сверено. Упоминание смежной функции, правила этой области не меняются. |
| `DB/Documentation/03-Design/TacticalMapSpecification.md` | Сверено. Упоминание смежной функции, правила этой области не меняются. |
| `DB/Documentation/04-Engineering/CompanyServices.md` | Сверено. Упоминание смежной функции, правила этой области не меняются. |
| `DB/Documentation/04-Engineering/DebugConsole.md` | Сверено. Упоминание смежной функции, правила этой области не меняются. |
| `DB/Documentation/04-Engineering/DemoCampaign.md` | Сверено. Упоминание смежной функции, правила этой области не меняются. |
| `DB/Documentation/04-Engineering/DemoTransportContracts.md` | Для автономного шаттла проекция мест доступна и без доски предложений. Запас на сутки учитывает аварийные и товарные пайки. |
| `DB/Documentation/04-Engineering/DemoVoyageEconomy.md` | Сверено. Упоминание смежной функции, правила этой области не меняются. |
| `DB/Documentation/04-Engineering/ManualManeuver.md` | При нулевом запасе шаттла команда отпускания остаётся доступной. Удержания и повторение команд прекращаются на границе [исчерпания топлива](../../Documentation/02-FirstRelease/Mechanics/Fuel.md). |
| `DB/Documentation/04-Engineering/SaveFormat.md` | Save22 хранит у шаттла обязательные `emergencyRations` (целое 0…12) и `rescueFuelUsedFraction` (десятичная дробь от 0 включительно до 1 исключительно). У других классов полей нет. Модуль двигателя хранит целое `fuelAmountKg` с округлением вверх. Точный остаток в `RescueShuttleSnapshot.FuelKg` равен этому числу за вычетом дроби. При пустом баке дробь равна нулю, активный манёвр без резерва запрещён. При загрузке проверяются владелец, капитан, места и состав модулей. |
| `DB/Documentation/04-Engineering/TacticalBattle.md` | После проверки владельца и ревизии запрос собственного вылета с шаттла получает `CarrierNotReady`. Диагностический бой без привязки к кораблю остаётся отдельным. |
| `DB/Documentation/04-Engineering/TacticalBattleSkins.md` | Сверено. Упоминание смежной функции, правила этой области не меняются. |
| `DB/Documentation/README.md` | Ссылка на описание в итоговой сверке. |
| `src/DeepSpaceSaga.Client/Audio/PROVENANCE.md` | Сверено. Упоминание смежной функции, правила этой области не меняются. |
| `src/DeepSpaceSaga.Client/Skins/README.md` | Сверено. Упоминание смежной функции, правила этой области не меняются. |
| `stories/story-20261115-205202-ep-0029-us0011-0013.md` | Сверено. Упоминание смежной функции, правила этой области не меняются. |
| `tests/DeepSpaceSaga.Engine.Tests/Fixtures/Saves/README.md` | Сверено. Упоминание смежной функции, правила этой области не меняются. |
| `tools/DeepSpaceSaga.Performance/README.md` | Сверено. Упоминание смежной функции, правила этой области не меняются. |

Связанные планы или архивные упоминания в Board по папкам. EP-0001-trading-system, EP-0003-station-clusters-and-trade-geography, EP-0004-ai-territories-and-map-environment, EP-0008-player-defense-and-hostile-combat, EP-0009-battle, EP-0010-combat-reports, EP-0011-short-fixes, EP-0012-combat-rebuild, EP-0013-debug-tuning-panel, EP-0015-tactical-carrier-battle, EP-0016-tactical-battle-skins, EP-0017-pilot-initiative, EP-0018-map-geography-and-scale, EP-0019-tactical-battle-ui-redesign, EP-0020-tactical-battle-mechanics, EP-0021-drone-combat-economy, EP-0023-pilot-card-commands, EP-0024-battle-field-redesign, EP-0026-tabletop-client-ui, EP-0027-tutorial-start, EP-0028-battle-tutorial, EP-0029-unified-carrier-and-torpedoes, EP-0030-debug-console, EP-0031-board-and-demo-scope, EP-0032-demo-campaign-continuity, EP-0033-demo-company-services, EP-0034-demo-transport-contracts, EP-0035-demo-pirate-encounters, EP-0036-demo-bounties-and-loot, EP-0037-demo-voyage-economy, EP-0038-demo-pilot-progression, EP-0040-demo-campaign-onboarding, EP-0041-demo-validation-and-release, EP-0042-postbattle-results-and-loot, EP-0043-demo-ambush-prologue, EP-0047-rescue-shuttle, EP-0050-scenario-content, EP-maintenance

## Сверка после ревью

Уточнены вид карты при штатном размере, распределение стоимости топлива и проверка скорости при загрузке. Сверены DB/Documentation/02-FirstRelease/Screens/GameSession.md, DB/Documentation/02-FirstRelease/Mechanics/Fuel.md, DB/Documentation/04-Engineering/SaveFormat.md. Повторно проверены граф, публикации и ссылки.
