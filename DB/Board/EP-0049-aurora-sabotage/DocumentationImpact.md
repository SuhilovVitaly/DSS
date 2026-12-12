# EP-0049 · Влияние на документы

Проверены отслеживаемые Markdown в репозитории, включая README, руководства и Board. Для кода и данных сопоставлены изменения от `ad5ace9fe3f740dc8fc869f568bf3143e7892fc0` с историями и тестами в [реестре](Execution.md). Выборка по `Aurora, Аврор, засад, спасательн.{0,4} шаттл, campaign-rescue, DemoCampaign, ScenarioContext, BattleResults, допрос`. Планы зависимых эпиков и датированные результаты сохранены. История исполнения и публикации текущего эпика ведутся отдельно в [реестре](Execution.md).

Проверены обработчики диалога и боя, загрузка и атомарная публикация слотов, чтение пакетов, оба профиля, карта и экран проигрыша. Demo сохраняет отдельный путь. Иллюстрации сценария упакованы из оригинального листа, отдельная настройка поставки не требуется.

| Документ | Результат сверки |
|---|---|
| `DB/Documentation/00-Process/CLAUDE.md` | Сверено. Упоминание смежной функции, правила этой области не меняются. |
| `DB/Documentation/01-Requirements/EngineRequirements.md` | Отражены движение, исход и отдельная точка восстановления в итоговой сверке. |
| `DB/Documentation/01-Requirements/FirstReleaseRequirements.md` | Сверено. Упоминание смежной функции, правила этой области не меняются. |
| `DB/Documentation/02-FirstRelease/Mechanics/CargoHold.md` | Сверено. Упоминание смежной функции, правила этой области не меняются. |
| `DB/Documentation/02-FirstRelease/Mechanics/CrewAndHabitation.md` | Сверено. Упоминание смежной функции, правила этой области не меняются. |
| `DB/Documentation/02-FirstRelease/Mechanics/DemoBountiesAndLoot.md` | Сверено. Упоминание смежной функции, правила этой области не меняются. |
| `DB/Documentation/02-FirstRelease/Mechanics/DemoStory.md` | Сверено. Упоминание смежной функции, правила этой области не меняются. |
| `DB/Documentation/02-FirstRelease/Mechanics/Fuel.md` | Сверено. Упоминание смежной функции, правила этой области не меняются. |
| `DB/Documentation/02-FirstRelease/Screens/BattleResults.md` | Сверено с реализацией и проверками. Обновлён раздел «Результат засады Aurora». |
| `DB/Documentation/02-FirstRelease/Screens/Contracts.md` | Сверено. Упоминание смежной функции, правила этой области не меняются. |
| `DB/Documentation/02-FirstRelease/Screens/Dialog.md` | Сверено с реализацией и проверками. Обновлён раздел «Диверсия в Aurora». |
| `DB/Documentation/02-FirstRelease/Screens/GameMenu.md` | Сверено с реализацией и проверками. Обновлён раздел «После спасения». |
| `DB/Documentation/02-FirstRelease/Screens/GameSession.md` | Сверено. Упоминание смежной функции, правила этой области не меняются. |
| `DB/Documentation/02-FirstRelease/Screens/Load.md` | Сверено с реализацией и проверками. Обновлён раздел «Продолжение после засады». |
| `DB/Documentation/02-FirstRelease/Screens/MainMenu.md` | Сверено. Упоминание смежной функции, правила этой области не меняются. |
| `DB/Documentation/02-FirstRelease/Screens/Save.md` | Сверено. Упоминание смежной функции, правила этой области не меняются. |
| `DB/Documentation/02-FirstRelease/Screens/ScenarioSelect.md` | Сверено. Упоминание смежной функции, правила этой области не меняются. |
| `DB/Documentation/02-FirstRelease/Screens/ScreenCatalog.md` | Сверено. Упоминание смежной функции, правила этой области не меняются. |
| `DB/Documentation/02-FirstRelease/Screens/Ship.md` | Сверено. Упоминание смежной функции, правила этой области не меняются. |
| `DB/Documentation/02-FirstRelease/Screens/TacticalBattle.md` | Сверено. Упоминание смежной функции, правила этой области не меняются. |
| `DB/Documentation/03-Design/TabletopClient.md` | Сверено. Упоминание смежной функции, правила этой области не меняются. |
| `DB/Documentation/04-Engineering/ApproachRoutes.md` | Сверено. Упоминание смежной функции, правила этой области не меняются. |
| `DB/Documentation/04-Engineering/CompanyServices.md` | Сверено. Упоминание смежной функции, правила этой области не меняются. |
| `DB/Documentation/04-Engineering/DemoCampaign.md` | Сверено с реализацией и проверками. Обновлён раздел «Вступление Aurora». |
| `DB/Documentation/04-Engineering/DemoPilotProgression.md` | Сверено. Упоминание смежной функции, правила этой области не меняются. |
| `DB/Documentation/04-Engineering/DemoRewards.md` | Сверено с реализацией и проверками. Обновлён раздел «Эвакуация в Aurora». |
| `DB/Documentation/04-Engineering/DemoStory.md` | Сверено. Упоминание смежной функции, правила этой области не меняются. |
| `DB/Documentation/04-Engineering/DemoTransportContracts.md` | Сверено. Упоминание смежной функции, правила этой области не меняются. |
| `DB/Documentation/04-Engineering/ManualManeuver.md` | Сверено. Упоминание смежной функции, правила этой области не меняются. |
| `DB/Documentation/04-Engineering/Modding.md` | Сверено. Упоминание смежной функции, правила этой области не меняются. |
| `DB/Documentation/04-Engineering/SaveFormat.md` | Сверено с реализацией и проверками. Обновлён раздел «Переходы Aurora». |
| `DB/Documentation/04-Engineering/TacticalBattle.md` | Сверено. Упоминание смежной функции, правила этой области не меняются. |
| `DB/Documentation/04-Engineering/TradingAndSolarSystem.md` | Сверено. Упоминание смежной функции, правила этой области не меняются. |
| `DB/Documentation/06-Tooling/DemoRelease.md` | Сверено. Упоминание смежной функции, правила этой области не меняются. |
| `DB/Documentation/README.md` | Добавлен переход к описанию сценария. |

Связанные планы или архивные упоминания в Board по папкам. EP-0015-tactical-carrier-battle, EP-0016-tactical-battle-skins, EP-0017-pilot-initiative, EP-0018-map-geography-and-scale, EP-0019-tactical-battle-ui-redesign, EP-0020-tactical-battle-mechanics, EP-0023-pilot-card-commands, EP-0024-battle-field-redesign, EP-0029-unified-carrier-and-torpedoes, EP-0032-demo-campaign-continuity, EP-0033-demo-company-services, EP-0034-demo-transport-contracts, EP-0035-demo-pirate-encounters, EP-0036-demo-bounties-and-loot, EP-0037-demo-voyage-economy, EP-0038-demo-pilot-progression, EP-0039-demo-cluster-story, EP-0040-demo-campaign-onboarding, EP-0041-demo-validation-and-release, EP-0042-postbattle-results-and-loot, EP-0043-demo-ambush-prologue, EP-0046-w10-portrait-pack, EP-0047-rescue-shuttle, EP-0048-aurora-system, EP-0049-aurora-sabotage, EP-0050-scenario-content, EP-maintenance, README.md

## Сверка после ревью

Уточнены разделение точек одного запуска и четверти физических миллисекунд, проверена доступность 2×. После ревью проверены также блокировка ввода, двигатель шаттла и отказ испорченному кадру. Сверены DB/Documentation/04-Engineering/SaveFormat.md, DB/Documentation/04-Engineering/DemoCampaign.md. Повторно проверены граф, публикации и ссылки.
