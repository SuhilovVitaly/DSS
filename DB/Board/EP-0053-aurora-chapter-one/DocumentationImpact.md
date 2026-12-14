# Область изменений EP-0053

Проверены совокупный diff от b91bbe77e, актуальные Markdown в DB/Documentation, тексты Board, правила в корне и документы рядом с src, tests и tools. Поиск включал aurora, Аврор, storyVersion, defaultScenario, DebugPoints, DialogueEditor, Save22, идентификаторы команд и пути пакетов. Номера тикетов относятся к [US-0023](EP-0053-US-0023-documentation/EP-0053-US-0023-documentation.md). Результат общей проверки приведён в [отчёте](FinalValidation.md).

| Документ | Причина и действие | Тикет | Проверка |
|---|---|---|---|
| [EngineRequirements](../../Documentation/01-Requirements/EngineRequirements.md) | Смена командира, границы главы и подтверждение состояния | TK-0001 | Сверка с кодом и данными, ссылки |
| [DemoCampaign](../../Documentation/04-Engineering/DemoCampaign.md) | Прохождение от мостика до скана, отдельный старый пролог | TK-0001 | Сверка с кодом и данными, ссылки |
| [SaveFormat](../../Documentation/04-Engineering/SaveFormat.md) | Save22, владелец слота, факты и отладочные поколения | TK-0001 | Сверка с кодом и данными, ссылки |
| [Modding](../../Documentation/04-Engineering/Modding.md) | Манифест, связи графа и локализация | TK-0001 | Сверка с кодом и данными, ссылки |
| [Dialog](../../Documentation/02-FirstRelease/Screens/Dialog.md) | Передача хода, профиль и типы кадров | TK-0002 | Сверка с кодом и данными, ссылки |
| [Contracts](../../Documentation/02-FirstRelease/Screens/Contracts.md) | Перевозка, разведка, база, долг | TK-0002 | Сверка с кодом и данными, ссылки |
| [Ship](../../Documentation/02-FirstRelease/Screens/Ship.md) | Обмен и оснащение, пилот и дроны | TK-0002 | Сверка с кодом и данными, ссылки |
| [DebugConsole](../../Documentation/04-Engineering/DebugConsole.md) | Одиннадцать фактов v2 и отличие от семи v1 | TK-0002 | Сверка с кодом и данными, ссылки |
| [DialogueEditor](../../Documentation/06-Tooling/DialogueEditor.md) | Запуск инструмента, возврат, проверка и запись | TK-0002 | Сверка с кодом и данными, ссылки |
| [GameMenu](../../Documentation/02-FirstRelease/Screens/GameMenu.md) | Граница повторного полёта | TK-0004 | Сверка с кодом и данными, ссылки |
| [Load](../../Documentation/02-FirstRelease/Screens/Load.md) | Поражение и ручные слоты | TK-0004 | Сверка с кодом и данными, ссылки |
| [MainMenu](../../Documentation/02-FirstRelease/Screens/MainMenu.md) | Старт П1 в рабочем профиле | TK-0004 | Сверка с кодом и данными, ссылки |
| [ScenarioSelect](../../Documentation/02-FirstRelease/Screens/ScenarioSelect.md) | Единственный владелец новой игры | TK-0004 | Сверка с кодом и данными, ссылки |
| [DemoRelease](../../Documentation/06-Tooling/DemoRelease.md) | Состав комплектов и фильтрация | TK-0004 | Сверка с кодом и данными, ссылки |
| [BattleResults](../../Documentation/02-FirstRelease/Screens/BattleResults.md) | Засада и отдельный боевой заказ | TK-0005 | Сверка с кодом и данными, ссылки |
| [DemoRewards](../../Documentation/04-Engineering/DemoRewards.md) | Пленная и учёт экипажа | TK-0005 | Сверка с кодом и данными, ссылки |
| [TradingAndSolarSystem](../../Documentation/04-Engineering/TradingAndSolarSystem.md) | Координаты и видимость | TK-0005 | Сверка с кодом и данными, ссылки |
| [ApproachRoutes](../../Documentation/04-Engineering/ApproachRoutes.md) | Единицы, порог и стыковка | TK-0005 | Сверка с кодом и данными, ссылки |
| [README](../../Documentation/README.md) | Навигация к правилам и авторскому инструменту | TK-0005 | Сверка с кодом и данными, ссылки |

## Повторная проверка

По замечаниям ревью TK-0006 уточняет в Ship период повторного приглашения и перенос обязательств. В Load, BattleResults и SaveFormat разграничена загрузка после поражения для v1 и v2. Основание — проверки Defeated и NextBuyerVisit в коде.

## Остальные источники

- [CLAUDE](../../Documentation/00-Process/CLAUDE.md) описывает расположение defaultScenario и границы слоёв. Путь файла и зависимости слоёв остались прежними. Корневые AGENTS и CLAUDE задают порядок работы, игровых правил там нет.
- [DemoStory](../../Documentation/04-Engineering/DemoStory.md) и остальные главы старой кампании относятся к Demo. Отдельный владелец, пять станций, старая стыковка и квесты проверяются без замены их правилами Aurora. Общая геометрия, Motion, W10 и процесс подготовки графики не менялись. Рядом с проектами нет другого руководства по этим версиям.
- Материалы EP-0047–0051 описывают результаты своих версий. Для новой игры описание пролога и каталога v1 заменено [главой v2](../../Documentation/04-Engineering/DemoCampaign.md) и [каталогом v2](../../Documentation/04-Engineering/DebugConsole.md). Прежние результаты сохранены как исторические. EP-0052 не является зависимостью.
- [Board](../README.md), [эпик](Documentation.md), [реестр](Tickets.md), [исполнение](Execution.md) и отчёт синхронизируются в TK-0003 и TK-0006 по Git, критериям и TRX. Операторская приёмка учитывается отдельно.
