# EP-0051 · Влияние на документы

Проверены отслеживаемые Markdown в репозитории, включая README, руководства и Board. Для кода и данных сопоставлены изменения от `a2fdaf4daa4df00e6d23448c7406de1d501d6daa` с историями и тестами в [реестре](Execution.md). Выборка по `DebugConsole, DebugCommandCatalog, campaign-rescue, campaign-continuation, DebugSaves, ScenarioContent.json, branchKind, next list, автосохран, F5/F9, PublicDemoProfile, Aurora`. Планы зависимых эпиков и датированные результаты сохранены. История исполнения и публикации текущего эпика ведутся отдельно в [реестре](Execution.md).

Перепроверены имена и ключи в пакете, API контракта, списки и команды консоли, хранение в адаптере и состав публикации. Состояние текущей поставки описано в инженерных документах. Проверки и замечания сохраняются в Board. Старые планы и материалы о прототипе сохранены как исторические.

| Документ | Результат сверки |
|---|---|
| `DB/Documentation/01-Requirements/EngineRequirements.md` | Сверено. Упоминание смежной функции, правила этой области не меняются. |
| `DB/Documentation/02-FirstRelease/Screens/BattleResults.md` | Сверено. Упоминание смежной функции, правила этой области не меняются. |
| `DB/Documentation/02-FirstRelease/Screens/Dialog.md` | Сверено. Упоминание смежной функции, правила этой области не меняются. |
| `DB/Documentation/02-FirstRelease/Screens/GameMenu.md` | Сверено. Упоминание смежной функции, правила этой области не меняются. |
| `DB/Documentation/02-FirstRelease/Screens/GameSession.md` | Сверено. Упоминание смежной функции, правила этой области не меняются. |
| `DB/Documentation/02-FirstRelease/Screens/Load.md` | Выбор debug и отдельное продолжение. Сверено с Program и SlotKey. |
| `DB/Documentation/02-FirstRelease/Screens/MainMenu.md` | Сверено. Упоминание смежной функции, правила этой области не меняются. |
| `DB/Documentation/02-FirstRelease/Screens/Save.md` | Фильтрация и зарезервированные ID. Сверено с WritableSlots и SaveSlotNaming. |
| `DB/Documentation/02-FirstRelease/Screens/ScenarioSelect.md` | Сверено. Упоминание смежной функции, правила этой области не меняются. |
| `DB/Documentation/02-FirstRelease/Screens/ScreenCatalog.md` | Сверено. Упоминание смежной функции, правила этой области не меняются. |
| `DB/Documentation/02-FirstRelease/Screens/TacticalBattle.md` | Сверено. Упоминание смежной функции, правила этой области не меняются. |
| `DB/Documentation/04-Engineering/ApproachRoutes.md` | Сверено. Упоминание смежной функции, правила этой области не меняются. |
| `DB/Documentation/04-Engineering/DebugConsole.md` | Рабочая регистрация, синтаксис, контекст и отказы. Сверено с NextDebugCommand и SkiaWindow. |
| `DB/Documentation/04-Engineering/DemoCampaign.md` | Таблица семи этапов, управляющие действия, топливо и часы. Сверено с AllSevenDurable и маршрутом. |
| `DB/Documentation/04-Engineering/DemoLocalization.md` | Сверено. Упоминание смежной функции, правила этой области не меняются. |
| `DB/Documentation/04-Engineering/DemoRewards.md` | Сверено. Упоминание смежной функции, правила этой области не меняются. |
| `DB/Documentation/04-Engineering/DemoTransportContracts.md` | Сверено. Упоминание смежной функции, правила этой области не меняются. |
| `DB/Documentation/04-Engineering/Modding.md` | Параметры версии 1. Сверено с ScenarioPointReader и points.json. |
| `DB/Documentation/04-Engineering/SaveFormat.md` | Два корня, привязка поколения и атомарный указатель. Сверено с DebugBranchStorage. |
| `DB/Documentation/04-Engineering/TacticalBattle.md` | Сверено. Упоминание смежной функции, правила этой области не меняются. |
| `DB/Documentation/04-Engineering/TradingAndSolarSystem.md` | Сверено. Упоминание смежной функции, правила этой области не меняются. |
| `DB/Documentation/06-Tooling/DemoRelease.md` | Поставка двух профилей. Сверено с тестами пакетов. |
| `DB/Documentation/README.md` | Сверено. Упоминание смежной функции, правила этой области не меняются. |

Связанные планы или архивные упоминания в Board по папкам. EP-0015-tactical-carrier-battle, EP-0017-pilot-initiative, EP-0018-map-geography-and-scale, EP-0020-tactical-battle-mechanics, EP-0022-tactical-battle-xenon-star, EP-0023-pilot-card-commands, EP-0024-battle-field-redesign, EP-0027-tutorial-start, EP-0029-unified-carrier-and-torpedoes, EP-0030-debug-console, EP-0031-board-and-demo-scope, EP-0032-demo-campaign-continuity, EP-0034-demo-transport-contracts, EP-0035-demo-pirate-encounters, EP-0036-demo-bounties-and-loot, EP-0041-demo-validation-and-release, EP-0042-postbattle-results-and-loot, EP-0047-rescue-shuttle, EP-0048-aurora-system, EP-0049-aurora-sabotage, EP-0050-scenario-content, EP-0051-scenario-debug-points, EP-maintenance

## Сверка после ревью

После независимого ревью проверены границы рецепта боя, защита перехода при вводе, восстановление при повреждении указателя и длительность медленного подлёта. Сверены DB/Documentation/04-Engineering/DebugConsole.md, DB/Documentation/04-Engineering/SaveFormat.md, DB/Documentation/04-Engineering/DemoCampaign.md, DB/Documentation/04-Engineering/Modding.md. Повторно проверены граф, публикации и ссылки.
