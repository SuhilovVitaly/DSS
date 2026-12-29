# Deep Space Saga: документация

Здесь описаны текущие игровые контракты. Статус разработки, результаты тестов и приёмка находятся в [Board](../Board). [Тактический бой, прогноз, приказы, инициатива и возврат дронов](04-Engineering/TacticalBattle.md) запускается с карты; [Save22](04-Engineering/SaveFormat.md) хранит мир и читает поддерживаемые архивные сохранения.

## Начать здесь

- [Контрольные точки сценария и next](04-Engineering/DebugConsole.md#контрольные-точки-сценария)

- [Первая глава Aurora v2 и прежний пролог](04-Engineering/DemoCampaign.md)
- [Редактор диалогов и проверка обратного перехода](06-Tooling/DialogueEditor.md)
- [Заказы фрипорта](02-FirstRelease/Screens/Contracts.md) и [оснащение корабля](02-FirstRelease/Screens/Ship.md)

- [Стартовый сценарий и профили поставки](02-FirstRelease/Screens/ScenarioSelect.md)

- [Шаттл и расход топлива](02-FirstRelease/Mechanics/Fuel.md) · [Панель корабля](02-FirstRelease/Screens/Ship.md).

- [Требования движка](01-Requirements/EngineRequirements.md).
- [Текущая игра и граница первой демо-версии](01-Requirements/FirstReleaseRequirements.md).
- [Реестр эпиков и дорожная карта демо](../Board/README.md).
- [Архитектура](00-Process/CLAUDE.md).
- [Правила документации](00-Process/DocumentationSystem.md).
- [Эпики и задачи](../Board).

## Темы

### 02-FirstRelease/Mechanics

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

- [Оболочка Tabletop](03-Design/TabletopClient.md).
- [Портреты в диалогах](03-Design/DialoguePortraits.md).
- [Портретные наборы и композиция](03-Design/PortraitGenerator.md).
- [Мужской набор M4](03-Design/PortraitGeneratorM4.md).
- [Женский набор W4](03-Design/PortraitGeneratorW4.md).
- [Стиль тактических кнопок](03-Design/TacticalButtons/STYLE.md).
- [Дизайн тактической карты](03-Design/TacticalMapSpecification.md).

### 04-Engineering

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

- [Инструмент подготовки портретов](06-Tooling/DeepSpaceSaga.PortraitAssets.md).
- [Ассеты и данные тактического UI](06-Tooling/GameSessionScreenUI.md).
- [Контент V4 и проверки инициативной стрельбы](06-Tooling/CarrierWingSim.md).
- [Навигационный граф](06-Tooling/Graphify.md).

Здесь хранятся только `.md`. Результаты тестов, дампы, скрипты,
архивы и старые журналы запусков не являются документацией игры. Исторические
версии документов доступны через Git; планы и execution evidence находятся в Board.

- [Поставка Demo и закрытой альфы «Авроры»](06-Tooling/DemoRelease.md), [звуковые события и настройки](04-Engineering/DemoAudio.md).
- [Подсказки демо-кампании](02-FirstRelease/Mechanics/DemoOnboarding.md) и [локализация экранов](04-Engineering/DemoLocalization.md).
- [Сюжетные рейсы и встреча с капитаном](02-FirstRelease/Mechanics/DemoStory.md).
- [Непрерывная демо-кампания, пилоты и автосохранение](04-Engineering/DemoCampaign.md).

- [Станционные услуги компании](04-Engineering/CompanyServices.md) — ремонт, снабжение, замена, наём, payroll и сохранение.

## Боевые награды

- [Игровой цикл bounty, добычи и пленных](02-FirstRelease/Mechanics/DemoBountiesAndLoot.md).
- [Авторитет, Save22 и продолжение](04-Engineering/DemoRewards.md).
