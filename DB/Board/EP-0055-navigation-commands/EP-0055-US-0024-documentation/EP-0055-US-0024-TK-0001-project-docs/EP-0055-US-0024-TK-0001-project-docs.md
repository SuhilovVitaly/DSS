---
epic: EP-0055-navigation-commands
story: EP-0055-US-0024-documentation
ticket: EP-0055-US-0024-TK-0001-project-docs
title: "Синхронизировать правила полёта, справку и реестр проверки"
stage: implemented
layer: documentation
depends_on: [EP-0055-US-0001-TK-0008-cancelled-receipt, EP-0055-US-0002-TK-0004-repeat-latch, EP-0055-US-0003-TK-0004-show-setspeed, EP-0055-US-0004-TK-0004-pass-input, EP-0055-US-0005-TK-0004-show-goto, EP-0055-US-0006-TK-0004-show-alignto, EP-0055-US-0007-TK-0005-dock-regression, EP-0055-US-0009-TK-0005-immediate-capture, EP-0055-US-0011-TK-0004-show-keepdistance, EP-0055-US-0012-TK-0004-show-follow, EP-0055-US-0013-TK-0006-limit-time, EP-0055-US-0014-TK-0007-hostile-port, EP-0055-US-0015-TK-0006-single-port-slot, EP-0055-US-0016-TK-0008-map-only-actions, EP-0055-US-0017-TK-0004-legacy-fixture, EP-0055-US-0018-TK-0008-balance-registry, EP-0055-US-0019-TK-0005-beacon-zone, EP-0055-US-0020-TK-0006-restart, EP-0055-US-0021-TK-0007-voyage-stop, EP-0055-US-0022-TK-0006-intercept-time, EP-0055-US-0023-TK-0005-cap-phase]
serves: [AC-1, AC-2, AC-3]
files_touched: 19
---

# Синхронизировать правила полёта, справку и реестр проверки

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `DB/Documentation/04-Engineering/NavigationCommands.md` | Существующий документ | Единая точка входа для выбора приказа, представления, времени и топлива. |
| `DB/Documentation/README.md` | Существующий документ | Ссылка из оглавления и отделение старого цикла. |
| `DB/Documentation/01-Requirements/EngineRequirements.md` | Существующий документ | Подтверждение, восстановление, замещение приказа и пределы двигателя. |
| `DB/Documentation/01-Requirements/FirstReleaseRequirements.md` | Существующий документ | Состав навигации первой версии. |
| `DB/Documentation/02-FirstRelease/Mechanics/CommandPanels.md` | Существующий документ | Два блока по пять действий, клавиатура и регулятор. |
| `DB/Documentation/02-FirstRelease/Screens/GameSession.md` | Существующий документ | Черновик, выбранная цель и карточка. |
| `DB/Documentation/02-FirstRelease/Screens/Contracts.md` | Существующий документ | Переход из журнала в редактор, центр и зона, независимые действия. |
| `DB/Documentation/02-FirstRelease/Mechanics/Docking.md` | Существующий документ | Ручной допуск, автодок, согласие и ограничения. |
| `DB/Documentation/02-FirstRelease/Mechanics/TacticalMapAndManeuvering.md` | Существующий документ | ПКМ, пролёт через Ctrl, назначение объекта и прогноз. |
| `DB/Documentation/04-Engineering/ManualManeuver.md` | Существующий документ | Применение и очистка удержаний, переход на автопилот. |
| `DB/Documentation/04-Engineering/ApproachRoutes.md` | Существующий документ | Сохранённый заход, совместимость и ручной урок. |
| `DB/Documentation/04-Engineering/SaveFormat.md` | Существующий документ | Save18–22 и подтверждённое состояние полёта. |
| `DB/Documentation/04-Engineering/DemoCampaign.md` | Существующий документ | Прохождение к Пирсу и скану через редактор. |
| `DB/Documentation/04-Engineering/Modding.md` | Существующий документ | Совместимость операции approach с маршрутом. |
| `tools/DeepSpaceSaga.Performance/README.md` | Существующий документ | Изменение протокола оценки полёта, без запуска замера. |
| `DB/Board/README.md` | Существующий документ | Ссылка на ветку и исполнение в текущем реестре. |
| `DB/Board/EP-0055-navigation-commands/Documentation.md` | Существующий документ | Состав, число историй и тикетов, обновление карты. |
| `DB/Board/EP-0055-navigation-commands/Tickets.md` | Существующий документ | Контроль публикаций, результатов и покрытия. |
| `DB/Board/EP-0055-navigation-commands/DocumentationImpact.md` | Существующий документ | Инвентаризация по всему проекту, ссылки и ограничения. |

## Implementation steps

1. Собрать перечень влияния по diff от базы и поиску API, команд, сохранений и данных. Уточнить перечень файлов до записи.
2. Синхронизировать требования, механику, ввод, маршруты, профили, сценарии и контракты.
3. Проверить README, Board, смежные руководства около исходников, тестов, ресурсов и инструментов, значимые комментарии.
4. Сохранить историю и отметить заменённые решения ссылками на текущие документы.
5. Сверить карту критериев, доказательства проверок, статусы и публикации.
6. Проверить пути и относительные ссылки, выяснить применимость и обновить используемый Graphify.

## Definition of Done

Для каждого документа записать эффект и проверку в реестре. Разделить проверенный SHA кода, удалённую вершину и открытую визу. Проверить ссылки и git diff --check. Оценка игры остаётся оператору.

## Исполнение

[Реестр влияния](../../DocumentationImpact.md) связывает текущие руководства и исторические решения. Проверены 115 тикетов, 22 истории и 329 разных именованных проверок. Карта тикетов дополнена корректирующими задачами. Проверены 1965 локальных ссылок, пути контекста кода, производный граф и git diff --check. Проверка истории и итогового набора следуют после публикации. Игра и виза остаются оператору.

Проверка истории на eed2292b0cf061c8bc1b0ec9ce59bf31b2fd2536 — PASS. См. [реестр](../../Tickets.md).
