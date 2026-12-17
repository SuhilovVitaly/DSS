---
epic: EP-0055-navigation-commands
story: EP-0055-US-0024-documentation
ticket: EP-0055-US-0024-TK-0001-project-docs
title: "Синхронизировать правила полёта, справку и реестр проверки"
stage: approved
layer: documentation
depends_on: [EP-0055-US-0001-TK-0005-card, EP-0055-US-0002-TK-0002-keys, EP-0055-US-0003-TK-0004-show-setspeed, EP-0055-US-0004-TK-0004-pass-input, EP-0055-US-0005-TK-0004-show-goto, EP-0055-US-0006-TK-0004-show-alignto, EP-0055-US-0007-TK-0004-show-matchvelocity, EP-0055-US-0023-TK-0004-view, EP-0055-US-0009-TK-0004-show-intercept, EP-0055-US-0011-TK-0004-show-keepdistance, EP-0055-US-0012-TK-0004-show-follow, EP-0055-US-0013-TK-0005-show-orbitobject, EP-0055-US-0014-TK-0005-aurora-bridge, EP-0055-US-0019-TK-0004-view, EP-0055-US-0015-TK-0005-route-preview, EP-0055-US-0020-TK-0004-view, EP-0055-US-0021-TK-0005-view, EP-0055-US-0022-TK-0004-view, EP-0055-US-0016-TK-0004-locales, EP-0055-US-0017-TK-0003-restore-view, EP-0055-US-0018-TK-0004-trade-trip]
serves: [AC-1, AC-2, AC-3]
files_touched: 5
---

# Синхронизировать правила полёта, справку и реестр проверки

## Code context

| File | Current state | Allowed change |
|---|---|---|
| DB/Documentation/01-Requirements/EngineRequirements.md | Движение | Обновить контракт |
| DB/Documentation/02-FirstRelease/Mechanics/CommandPanels.md | Панели | Ввод и доступность |
| DB/Documentation/04-Engineering/ApproachRoutes.md | Старый подход | Переход и совместимость |
| DB/Documentation/04-Engineering/SaveFormat.md | Save22 | Прогресс и восстановление |
| DB/Board/README.md | Индекс | Ссылка и статус |

## Implementation steps

1. Собрать перечень влияния по diff от базы и поиску API, команд, сохранений и данных. Уточнить перечень файлов до записи.
2. Синхронизировать требования, механику, ввод, маршруты, профили, сценарии и контракты.
3. Проверить README, Board, смежные руководства около исходников, тестов, ресурсов и инструментов, значимые комментарии.
4. Сохранить историю и отметить заменённые решения ссылками на текущие документы.
5. Сверить карту критериев, доказательства проверок, статусы и публикации.
6. Проверить пути и относительные ссылки, выяснить применимость и обновить используемый Graphify.

## Definition of Done

Для каждого документа записать эффект и проверку в реестре. Разделить проверенный SHA кода, удалённую вершину и открытую визу. Проверить ссылки и git diff --check. Оценка игры остаётся оператору.
