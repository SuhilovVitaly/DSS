# EP-0055 · Влияние на документацию

Проверены изменения от 3a0fdc754, клиентские подписи, каталог команд, сохранения и сценарии. Поиск по отслеживаемым документам и комментариям включал Approach, engine.orbit, FlightOrder, Save22, AutoDock, манёвр, орбиту, навигацию, ручные оси и стыковку. Для работы после EP-0055 действует [контракт полёта](../../Documentation/04-Engineering/NavigationCommands.md).

| Документ | Изменение и проверка содержания |
|---|---|
| [NavigationCommands.md](../../Documentation/04-Engineering/NavigationCommands.md) | Единая точка входа для выбора приказа, представления, времени и топлива. Сверено. |
| [README.md](../../Documentation/README.md) | Ссылка из оглавления и отделение старого цикла. Сверено. |
| [EngineRequirements.md](../../Documentation/01-Requirements/EngineRequirements.md) | Подтверждение, восстановление, замещение приказа и пределы двигателя. Сверено. |
| [FirstReleaseRequirements.md](../../Documentation/01-Requirements/FirstReleaseRequirements.md) | Состав навигации первой версии. Сверено. |
| [CommandPanels.md](../../Documentation/02-FirstRelease/Mechanics/CommandPanels.md) | Два блока по пять действий, клавиатура и регулятор. Сверено. |
| [GameSession.md](../../Documentation/02-FirstRelease/Screens/GameSession.md) | Черновик, выбранная цель и карточка. Сверено. |
| [Contracts.md](../../Documentation/02-FirstRelease/Screens/Contracts.md) | Переход из журнала в редактор, центр и зона, независимые действия. Сверено. |
| [Docking.md](../../Documentation/02-FirstRelease/Mechanics/Docking.md) | Ручной допуск, автодок, согласие и ограничения. Сверено. |
| [TacticalMapAndManeuvering.md](../../Documentation/02-FirstRelease/Mechanics/TacticalMapAndManeuvering.md) | ПКМ, пролёт через Ctrl, назначение объекта и прогноз. Сверено. |
| [ManualManeuver.md](../../Documentation/04-Engineering/ManualManeuver.md) | Применение и очистка удержаний, переход на автопилот. Сверено. |
| [ApproachRoutes.md](../../Documentation/04-Engineering/ApproachRoutes.md) | Сохранённый заход, совместимость и ручной урок. Сверено. |
| [SaveFormat.md](../../Documentation/04-Engineering/SaveFormat.md) | Save18–22 и подтверждённое состояние полёта. Сверено. |
| [DemoCampaign.md](../../Documentation/04-Engineering/DemoCampaign.md) | Прохождение к Пирсу и скану через редактор. Сверено. |
| [Modding.md](../../Documentation/04-Engineering/Modding.md) | Совместимость операции approach с маршрутом. Сверено. |
| [README.md](../../../tools/DeepSpaceSaga.Performance/README.md) | Изменение протокола оценки полёта, без запуска замера. Сверено. |
| [README.md](../README.md) | Ссылка на ветку и исполнение в текущем реестре. Сверено. |
| [Documentation.md](Documentation.md) | Состав, число историй и тикетов, обновление карты. Сверено. |
| [Tickets.md](Tickets.md) | Контроль публикаций, результатов и покрытия. Сверено. |

## Границы

- Предыдущие отчёты Board, в том числе [глава Aurora](../EP-0053-aurora-chapter-one/Documentation.md), описывают свои версии. В части нового захода к станции их заменяют правила полёта. Старые отчёты и доказательства оставлены датированными. EP-0054 и EP-0056 остаются самостоятельными планами. Приказ OrbitObject пока выполняет управляемый облёт.
- README, руководства процесса, документы ресурсов, тестов и редактора, описания диалога и контактов не задают новых клавиш или формата полёта. Тактическое сближение в бою и внутреннее имя engine.orbit для пролёта сохраняются. Старый цикл Approach и его комментарии применимы к уже запущенному заходу. Имена старых измерений в Performance сохранены для сравнения.
- Карта тикетов включает корректирующие публикации. Строки исходных планов и датированные результаты предыдущих прогонов остаются историей. Сверка путей, идентификаторов и производного графа относится к [проверке истории](EP-0055-US-0024-documentation/EP-0055-US-0024-documentation.md). Оценку управления и графики проводит оператор.
