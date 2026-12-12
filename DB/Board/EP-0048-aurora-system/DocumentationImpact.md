# EP-0048 · Влияние на документы

Проверены отслеживаемые Markdown в репозитории, включая README, руководства и Board. Для кода и данных сопоставлены изменения от `906ea9ec8c959903bbcd6c837b6a6f0bd9d53317` с историями и тестами в [реестре](Execution.md). Выборка по `Aurora, Аврор, выбор сценария, ScenarioSelect, MainMenu, ScenarioRepository, DssPublicDemo, defaultScenario, arrivalReached, спасательн.{1,5} шаттл`. Планы зависимых эпиков и датированные результаты сохранены. История исполнения и публикации текущего эпика ведутся отдельно в [реестре](Execution.md).

Контракты сверены с результатами US-0001…0005. Движок загружает пакет по владельцу слота. Время и расход проверены до первого пересечения. Подмена корабля по сюжету относится к EP-0049. Проверка меню здесь охватывает обработчики. Нативный ввод остаётся на приёмке.

| Документ | Результат сверки |
|---|---|
| `DB/Documentation/00-Process/CLAUDE.md` | Сверено. Упоминание смежной функции, правила этой области не меняются. |
| `DB/Documentation/01-Requirements/EngineRequirements.md` | Границы новой игры и прибытия, TK-0002 |
| `DB/Documentation/02-FirstRelease/Mechanics/CargoHold.md` | Сверено. Упоминание смежной функции, правила этой области не меняются. |
| `DB/Documentation/02-FirstRelease/Mechanics/CrewAndHabitation.md` | Сверено. Упоминание смежной функции, правила этой области не меняются. |
| `DB/Documentation/02-FirstRelease/Mechanics/Fuel.md` | Сверено. Упоминание смежной функции, правила этой области не меняются. |
| `DB/Documentation/02-FirstRelease/Screens/GameSession.md` | Сверено. Упоминание смежной функции, правила этой области не меняются. |
| `DB/Documentation/02-FirstRelease/Screens/MainMenu.md` | Кнопки и профили |
| `DB/Documentation/02-FirstRelease/Screens/ScenarioSelect.md` | Каталог, доступность и отказ |
| `DB/Documentation/02-FirstRelease/Screens/ScreenCatalog.md` | Сверено. Упоминание смежной функции, правила этой области не меняются. |
| `DB/Documentation/02-FirstRelease/Screens/Ship.md` | Сверено. Упоминание смежной функции, правила этой области не меняются. |
| `DB/Documentation/02-FirstRelease/Screens/TacticalBattle.md` | Сверено. Упоминание смежной функции, правила этой области не меняются. |
| `DB/Documentation/04-Engineering/ApproachRoutes.md` | Календарь и расход при подходе |
| `DB/Documentation/04-Engineering/DemoCampaign.md` | Публичный файл настроек |
| `DB/Documentation/04-Engineering/DemoTransportContracts.md` | Сверено. Упоминание смежной функции, правила этой области не меняются. |
| `DB/Documentation/04-Engineering/ManualManeuver.md` | Сверено. Упоминание смежной функции, правила этой области не меняются. |
| `DB/Documentation/04-Engineering/Modding.md` | Сверено. Упоминание смежной функции, правила этой области не меняются. |
| `DB/Documentation/04-Engineering/SaveFormat.md` | Сверено. Упоминание смежной функции, правила этой области не меняются. |
| `DB/Documentation/04-Engineering/TacticalBattle.md` | Сверено. Упоминание смежной функции, правила этой области не меняются. |
| `DB/Documentation/04-Engineering/TradingAndSolarSystem.md` | Статический мир и предложения |
| `DB/Documentation/06-Tooling/DemoRelease.md` | Проверка публичной поставки |
| `DB/Documentation/README.md` | Навигация к выбору, TK-0002 |
| `stories/story-20261115-205202-ep-0029-us0011-0013.md` | Сверено. Упоминание смежной функции, правила этой области не меняются. |

Связанные планы или архивные упоминания в Board по папкам. EP-0001-trading-system, EP-0008-player-defense-and-hostile-combat, EP-0009-battle, EP-0012-combat-rebuild, EP-0015-tactical-carrier-battle, EP-0018-map-geography-and-scale, EP-0021-drone-combat-economy, EP-0026-tabletop-client-ui, EP-0027-tutorial-start, EP-0028-battle-tutorial, EP-0029-unified-carrier-and-torpedoes, EP-0030-debug-console, EP-0031-board-and-demo-scope, EP-0032-demo-campaign-continuity, EP-0034-demo-transport-contracts, EP-0035-demo-pirate-encounters, EP-0041-demo-validation-and-release, EP-0043-demo-ambush-prologue, EP-0046-w10-portrait-pack, EP-0047-rescue-shuttle, EP-0048-aurora-system, EP-0050-scenario-content, EP-maintenance, README.md

## Сверка после ревью

Исправлены выбор уникального владельца, подпись кнопки и численность экипажа, проверка сохранённого входа и подтверждение маршрута. Сверены DB/Documentation/02-FirstRelease/Screens/ScenarioSelect.md, DB/Documentation/04-Engineering/ApproachRoutes.md. Повторно проверены граф, публикации и ссылки.
