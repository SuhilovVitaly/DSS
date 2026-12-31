# Deep Space Saga · Документация

[Требования движка](01-Requirements/EngineRequirements.md) · [Состав игры и Demo](01-Requirements/FirstReleaseRequirements.md) · [Архитектура](00-Process/CLAUDE.md) · [Правила работы](00-Process/AGENTS.md) · [Правила документации](00-Process/DocumentationSystem.md) · [Реестр эпиков](../Board/README.md)

## Начать здесь

| Сборка | Новая игра | Управление и диагностика |
|---|---|---|
| Рабочая, штатные настройки | [Журнал «Лонгли» и глава Aurora v2](04-Engineering/DemoCampaign.md). [Выбор сценария](02-FirstRelease/Screens/ScenarioSelect.md) доступен отдельно | Ctrl+Alt+P, F12, F8 при доступном вылете |
| Закрытая альфа | Только Aurora v2. [Поставка и профили](06-Tooling/DemoRelease.md) | Ctrl+Alt+P и [11 точек next](04-Engineering/DebugConsole.md#контрольные-точки-сценария). Песочница F8 и панель F12 отключены |
| Публичная Demo | Отдельная кампания Demo на собственном носителе | Служебная консоль, песочница и панель F12 отключены |

- **Первая глава.** [Засада и её исход](02-FirstRelease/Screens/BattleResults.md) → [анкета](02-FirstRelease/Screens/Dialog.md) → [первый перелёт](04-Engineering/ApproachRoutes.md) → [заказы фрипорта](02-FirstRelease/Screens/Contracts.md) → [оснащение](02-FirstRelease/Screens/Ship.md) → [скан и финал](04-Engineering/DemoCampaign.md).
- **Продолжение.** [Меню и профили](02-FirstRelease/Screens/MainMenu.md), [выбор слота](02-FirstRelease/Screens/Load.md), [возврат к первой стоянке](02-FirstRelease/Screens/GameMenu.md), [Save22 и совместимость](04-Engineering/SaveFormat.md).
- **Разработка.** [Подготовка сценария](04-Engineering/Modding.md), [редактор диалогов](06-Tooling/DialogueEditor.md), [портреты W11/M11](03-Design/DialoguePortraits.md).
- **Приёмка.** [Карта работ](../Board/AlphaIndex.md) и [условия допуска](../Board/AlphaChecks.md) ведутся в Board.

## Темы

### 02-FirstRelease/Mechanics

- [Боевые заказы, добыча и пленные](02-FirstRelease/Mechanics/DemoBountiesAndLoot.md).
- [Подсказки](02-FirstRelease/Mechanics/DemoOnboarding.md), [развитие пилотов](02-FirstRelease/Mechanics/DemoPilotProgression.md) и [сюжет Demo](02-FirstRelease/Mechanics/DemoStory.md).
- [Грузовой отсек](02-FirstRelease/Mechanics/CargoHold.md).
- [Команды корабля](02-FirstRelease/Mechanics/CommandPanels.md).
- [Экипаж и жилые модули](02-FirstRelease/Mechanics/CrewAndHabitation.md).
- [Перевозки пассажиров и груза](02-FirstRelease/Mechanics/DemoTransportContracts.md).
- [Стыковка и управление «Визиром»](02-FirstRelease/Mechanics/Docking.md).
- [Energy Cells и электричество](02-FirstRelease/Mechanics/ElectricityAndEnergyCells.md).
- [Топливо двигателя](02-FirstRelease/Mechanics/Fuel.md).
- [Добыча и обследование](02-FirstRelease/Mechanics/IceMining.md).
- [Валюта и финансы](02-FirstRelease/Mechanics/Money.md).
- [Солнечная система и кластеры](02-FirstRelease/Mechanics/SolarSystemMapConcept.md).
  Frozen v2 география и совместимость — [технический контракт](04-Engineering/TradingAndSolarSystem.md);
  Local/Region/Cluster/System и фокус станции — [дизайн карты](03-Design/TacticalMapSpecification.md).
- [Склад и рынок станции](02-FirstRelease/Mechanics/StationInventory.md).
- [Тактическая карта и маневрирование](02-FirstRelease/Mechanics/TacticalMapAndManeuvering.md).
- [Корабль Tetrarch](02-FirstRelease/Mechanics/TetrarchClass.md).
- [Торговля](02-FirstRelease/Mechanics/Trading.md).
- [Пиратские встречи, наблюдения, перехват и выбор пути](02-FirstRelease/Mechanics/DemoEncounters.md).

### 02-FirstRelease/Screens

- [Контракты: доска заказов и журнал перевозок](02-FirstRelease/Screens/Contracts.md).
- [Диалог](02-FirstRelease/Screens/Dialog.md).
- [Финансы](02-FirstRelease/Screens/Finance.md).
- [Меню игровой сессии](02-FirstRelease/Screens/GameMenu.md).
- [Карта игровой сессии](02-FirstRelease/Screens/GameSession.md).
- [Подготовка боя](02-FirstRelease/Screens/TacticalBattleSetup.md).
- [Экран тактического боя, команды пилота и Tabletop](02-FirstRelease/Screens/TacticalBattle.md).
- [Результаты боя и сбор трофеев](02-FirstRelease/Screens/BattleResults.md).
- [Найм экипажа](02-FirstRelease/Screens/Hire.md).
- [Загрузка игры](02-FirstRelease/Screens/Load.md).
- [Главное меню](02-FirstRelease/Screens/MainMenu.md).
- [Сохранение игры](02-FirstRelease/Screens/Save.md).
- [Выбор сценария](02-FirstRelease/Screens/ScenarioSelect.md).
- [Экраны и переходы](02-FirstRelease/Screens/ScreenCatalog.md).
- [Настройки](02-FirstRelease/Screens/Settings.md).
- [Обзор корабля](02-FirstRelease/Screens/Ship.md).
- [Окно станции](02-FirstRelease/Screens/Station.md).
- [Торговля](02-FirstRelease/Screens/Trade.md).

### 03-Design

- [Изометрия палубы Tetrarch](03-Design/TetrarchIsometricDeck.md).
- [Оболочка Tabletop](03-Design/TabletopClient.md).
- [Портреты в диалогах](03-Design/DialoguePortraits.md).
- [Портретные наборы и композиция](03-Design/PortraitGenerator.md).
- [Мужской набор M4](03-Design/PortraitGeneratorM4.md).
- [Женский набор W4](03-Design/PortraitGeneratorW4.md).
- [Стиль тактических кнопок](03-Design/TacticalButtons/STYLE.md).
- [Дизайн тактической карты](03-Design/TacticalMapSpecification.md).

### 04-Engineering

- [Кампании и автосохранение](04-Engineering/DemoCampaign.md), [сюжет Demo](04-Engineering/DemoStory.md).
- [Станционные услуги](04-Engineering/CompanyServices.md), [экономика рейса](04-Engineering/DemoVoyageEconomy.md), [награды](04-Engineering/DemoRewards.md) и [пилоты](04-Engineering/DemoPilotProgression.md).
- [Локализация](04-Engineering/DemoLocalization.md) и [звук](04-Engineering/DemoAudio.md).
- [Базы ИИ, поля и точки интереса](04-Engineering/AiMapEnvironment.md).
- [Полёт по приказу](04-Engineering/NavigationCommands.md).
- [Урок Aurora и пролёт ApproachTo](04-Engineering/ApproachRoutes.md).
- [Дебаг-консоль Ctrl+Alt+P и её команды](04-Engineering/DebugConsole.md).
- [Демо-перевозки: доска заказов, пассажиры и груз](04-Engineering/DemoTransportContracts.md).
- [Отладка двигателей](04-Engineering/DebugTuning.md) и [панель F12](04-Engineering/DebugTuningPanel.md).
- [Ручное управление кораблём](04-Engineering/ManualManeuver.md).
- [Каталог товаров и совместимость](04-Engineering/ItemCatalogSchema.md).
- [Пакет сценария, граф событий и архивный прототип C#-мода](04-Engineering/Modding.md).
- [Прогноз движения NPC по наблюдениям](04-Engineering/NpcObservedTrajectories.md).
- [Тактический бой, прогноз, приказы, инициатива и возврат дронов](04-Engineering/TacticalBattle.md).
- [Создание и установка скинов боя](04-Engineering/TacticalBattleSkins.md).
- [Сохранения и восстановление](04-Engineering/SaveFormat.md).
- [Экономика и процедурный мир](04-Engineering/TradingAndSolarSystem.md).

### 06-Tooling

- [Поставка Demo и альфы](06-Tooling/DemoRelease.md), [редактор диалогов](06-Tooling/DialogueEditor.md).
- [Перестройка графа](06-Tooling/GraphifyRebuild.md).
- [Инструмент подготовки портретов](06-Tooling/DeepSpaceSaga.PortraitAssets.md).
- [Ассеты и данные тактического UI](06-Tooling/GameSessionScreenUI.md).
- [Контент V4 и проверки инициативной стрельбы](06-Tooling/CarrierWingSim.md).
- [Навигационный граф](06-Tooling/Graphify.md).

### Архивная технология W8

[Сборка](06-Tooling/W8DollAssembly.md) · [Голова](06-Tooling/W8BaldHeadCharacterCodexPrompt.md) · [Персонаж](06-Tooling/ThreeQuarterCharacterCodexPrompt.md) · [Тон кожи](06-Tooling/ThreeQuarterCharacterSkinTone.md) · [Костюм](06-Tooling/ThreeQuarterOutfitCodexPrompt.md)
