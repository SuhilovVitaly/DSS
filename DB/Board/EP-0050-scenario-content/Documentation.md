---
epic: EP-0050-scenario-content
title: Диалоги, скрипты и ресурсы в папках сценариев
stage: implemented
approval_kind: delegated-planning
revision: 2
created: 2026-12-12T08:22:40Z
source_request: "Все диалоги и сценарные скрипты нужно перенести в папку сценария"
current_review: complete
---

# Диалоги, скрипты и ресурсы в папках сценариев

**Реализация опубликована, виза открыта.** Историй — 10, тикетов — 50. [Исполнение и проверки](Execution.md) · [Изменения](Tickets.md) · [Итог](FinalValidation.md) · [Влияние](DocumentationImpact.md).

По указанию владельца используется одна ветка в порядке EP-0050 → [EP-0047](../EP-0047-rescue-shuttle/Documentation.md) → [EP-0048](../EP-0048-aurora-system/Documentation.md) → [EP-0049](../EP-0049-aurora-sabotage/Documentation.md) → [EP-0051](../EP-0051-scenario-debug-points/Documentation.md).

## Исходное техническое задание

> Все диалоги и сценарные скрипты нужно перенести в папку сценария

Автор сценария должен находить в его папке весь ход событий, диалоги и связанные с ними уникальные материалы. Дополнение пользователя о локализации, иллюстрациях и портретах — «да переносим. если они уникальные. подумай некоторые возможно можно будет переиспользовать». Рисунок шаттла в исходной задаче задаёт внешний ориентир, никаких операций с ним для переноса не требуется.

## Что уже есть в игре

- Пути к диалогам и заданиям заданы для всей игры в `src/DeepSpaceSaga.Client/Settings.json:9–10`. Чтение использует эти каталоги в `src/DeepSpaceSaga.Engine/Content/EngineContentLoader.cs:206–207`. Создание новой игры, выбор сценария и загрузка слота имеют разные точки входа в том же файле, строки 27–32, 44–53 и 63–75.
- Пример связи между событием и текстом — `src/DeepSpaceSaga.Client/Data/Dialogues/demo-opening-ambush.json:4–18` и `src/DeepSpaceSaga.Client/Data/Locale/Russian.json:18–21`. Допрос и доклад запускаются из `src/DeepSpaceSaga.Engine/SimulationEngine.DemoCampaign.cs:110–117`. Одного переноса текстов недостаточно для управления порядком сцен.
- Текущие маршруты содержат ссылки на станции внутри `src/DeepSpaceSaga.Client/Data/Quests/demo-main.json:5–20`. Правила поставки данных отдельно упоминают JSON каталога Data и файлы scenario.json в `src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj:310–319`.
- Сценарий и сохранение проверяются до замены мира. См. `DB/Documentation/01-Requirements/EngineRequirements.md:13–19,150–152`. Сохраняем результаты EP-0043-US-0002…0005 и EP-0039-US-0005 в прежнем демо.

## Решения и границы

- D1. Все диалоги и сценарные скрипты принадлежат папкам сценариев. Сюда входят условия, порядок сцен, переходы и сценарные цели. Правила симуляции и обработка команд остаются общими.
- D2. Уникальные тексты локализации, портреты и иллюстрации находятся у владельца. Повторно используемые ресурсы обслуживают несколько сценариев из общего места.
- A1. Кандидаты на повторное использование — штатные портреты, типовые виды мостика и станции, общие подписи интерфейса. Кандидаты на размещение в сценарии — кадры диверсии и реплики об «Авроре Х». Перед переносом сверить фактические ссылки, смысл, языки и варианты изображения. Совпадение имени недостаточно.
- A2. Общий ресурс можно использовать из локального описания. Для запуска одного сценария не требуется другой. В сценариях без диалогов не появляется чужой сюжет.

## Инвентаризация и границы переноса

Срез исходников перед работой. Проверить каждый ID ещё раз на коммите реализации. Источник — первые определения в `src/DeepSpaceSaga.Client/Data/Dialogues/*.json` и `Data/Quests/*.json` (строки 1–4, в demo-events.json также 28). В восьми каталогах `src/DeepSpaceSaga.Client/Scenarios` сверять метаданные каждого scenario.json.

| Нынешние имена JSON | Целевой владелец | Проверка |
|---|---|---|
| demo-opening-ambush, demo-opening-interrogation, demo-opening-refuel | Demo/Dialogues/opening.json | Маяк, допрос, заправка |
| demo-intro, demo-first-job, demo-dangerous-job | Demo/Dialogues/jobs.json | Брифинг и оба заказа |
| demo-events (два вызова), demo-finale | Demo/Dialogues/ending.json | Оба вызова, исходы финала |
| demo-main, demo-side-jobs | Demo/Quests/jobs.json | Цели и привязки заданий |
| station-docking и station-arrival | _Shared/Dialogues и _Shared/Quests | Один оригинал разговора и связанной цели |
| sensor-pirate-contact | _Shared/Dialogues | Только явное подключение механики |

Итого 10 исходных файлов диалогов, 11 определений и 3 файла заданий. Проверить Default, Default_500, Demo, Docked, MarketProfiles, PlayerShipOnly, Tutorial и Undocked. Для прежнего мира без манифеста поддерживать только применимые общие события. Отдельно сверить `Data/Demo/encounters.json:10`, обе локали и W10. Условия запуска находятся также в `src/DeepSpaceSaga.Engine/Dialogue/SimulationEngine.Dialogue.cs:259–275` и `SimulationEngine.DemoCampaign.cs:107–135`. В `src/DeepSpaceSaga.Client/UI/Screens/Dialogue/BeaconStoryboard.cs:15–29` зашиты пути изображений и ID. Указатели см. `GameSessionScreen.MapView.cs:493–497`.

## Проектируемый контракт

A3. У каждого игрового пакета рядом с scenario.json есть ScenarioContent.json. Системные диалоги нескольких миров принадлежат библиотеке Scenarios/_Shared без игрового старта. Локальный файл объявляет импорт. Не искать пропавшие ресурсы в соседнем игровом пакете. Пустой явный набор остаётся пустым. Пример формы для нового потребителя, поля rescue и debugPoints добавляют соответственно EP-0048 и EP-0051.

```json
{
  "schemaVersion": 1,
  "scenarioId": "aurora",
  "storyVersion": 1,
  "capabilities": ["opening", "staticSingleStation"],
  "story": "Story/opening.json",
  "dialogues": ["Dialogues/ambush.json", "Dialogues/interrogation.json", "Dialogues/navigator.json"],
  "quests": [],
  "locales": {"ru": "Locale/Russian.json", "en": "Locale/English.json"},
  "assets": {"bridge": "shared:Images/Persons/Background/Tetrarch-Comic/bridge.png"},
  "rescue": {"stationId": "SPC-0002", "fuelKg": 125},
  "debugPoints": "DebugPoints/points.json"
}
```

A4. В Story обязательны entry и nodes. Узел содержит id, when, необязательное guard, actions, next и onFailure при ветвлении. Условия и действия ссылаются на закрытый список типов через type и объект args. Обработчики общие, последовательность, выбор участника, цели и условия принадлежат пакету. Базовые события и расширения перечислены в картах US-0006 и US-0002. Одно подтверждение применяется единожды. Незавершённый эффект не меняет ревизию или мир. Исполняемые пользовательские скрипты и новый редактор исключены.

A5. Сейчас writer использует quicksave (`src/DeepSpaceSaga.Engine/SimulationEngine.cs:1317`), совместимость каталога предметов не заменяет идентичность истории (`src/DeepSpaceSaga.Engine/Content/GameDataRegistry.cs:43–44`). GameStateData.ScenarioContext сохраняет scenarioId, storyVersion, campaignRunId, nodeId, participantId, revision и применённые события с отпечатками. Выбирать установленный каталог до загрузки реестра. Смена текста при прежних ID допустима. Изменение семантики узлов требует смены storyVersion с явной миграцией либо отказом без замены текущей сессии. Повреждённый манифест не равен отсутствующему. Открывать прежнее Demo по известным данным совместимости независимо от новой игры по умолчанию.

A6. На границе US-0007 допускается промежуточный импорт прежних приватных определений только в Demo до переключения US-0008. В конце US-0008 исключить обращение к старым каталогам. Проверить прежние фиксированные тестовые установки при каждой смене расположения. Для сборки из разработки включить копирование вложенных ресурсов до их первого использования. US-0004 завершает проверку чистой поставки и разделение профилей.

## Ограничения и backlog

G1. Проверять на собранной установке с изолированными настройками. Не включать отладочные точки в public. Фактический запуск окна и оценка качества иллюстраций остаются владельцу.
G2. Редактор, автоматический перевод, перепаковка библиотеки художника, новые команды языка и поддержка произвольного кода не планируются.

## Порядок историй и зависимости

| История | Результат | Зависимости | Тикетов |
|---|---|---|---|
| [EP-0050-US-0001-scenario-scope](EP-0050-US-0001-scenario-scope/EP-0050-US-0001-scenario-scope.md) | Изолированный каталог сценария | Нет | 4 |
| [EP-0050-US-0005-scenario-save](EP-0050-US-0005-scenario-save/EP-0050-US-0005-scenario-save.md) | Возврат в исходный сценарий из слота | EP-0050-US-0001-scenario-scope | 8 |
| [EP-0050-US-0006-event-flow](EP-0050-US-0006-event-flow/EP-0050-US-0006-event-flow.md) | Переходы между сценами из данных | EP-0050-US-0005-scenario-save | 4 |
| [EP-0050-US-0009-content-regression](EP-0050-US-0009-content-regression/EP-0050-US-0009-content-regression.md) | Проверка прежних сценариев без привязки к расположению файлов | EP-0050-US-0006-event-flow | 5 |
| [EP-0050-US-0007-common-events](EP-0050-US-0007-common-events/EP-0050-US-0007-common-events.md) | Стыковка и радиоконтакт в подключивших их мирах | EP-0050-US-0009-content-regression | 3 |
| [EP-0050-US-0008-demo-package](EP-0050-US-0008-demo-package/EP-0050-US-0008-demo-package.md) | Полный каталог истории прежнего демо | EP-0050-US-0007-common-events | 5 |
| [EP-0050-US-0002-script-migration](EP-0050-US-0002-script-migration/EP-0050-US-0002-script-migration.md) | Управление прежними сюжетами из каталога сценария | EP-0050-US-0008-demo-package | 9 |
| [EP-0050-US-0003-local-assets](EP-0050-US-0003-local-assets/EP-0050-US-0003-local-assets.md) | Локальные иллюстрации и переводы без дублирования общего фонда | EP-0050-US-0008-demo-package, EP-0050-US-0002-script-migration | 7 |
| [EP-0050-US-0004-packaged-scenarios](EP-0050-US-0004-packaged-scenarios/EP-0050-US-0004-packaged-scenarios.md) | Сценарии в чистой установке | EP-0050-US-0002-script-migration, EP-0050-US-0003-local-assets | 2 |
| [EP-0050-US-0010-documentation](EP-0050-US-0010-documentation/EP-0050-US-0010-documentation.md) | Документация и проверка итогов сценарных пакетов | EP-0050-US-0001-scenario-scope, EP-0050-US-0002-script-migration, EP-0050-US-0003-local-assets, EP-0050-US-0004-packaged-scenarios, EP-0050-US-0005-scenario-save, EP-0050-US-0006-event-flow, EP-0050-US-0007-common-events, EP-0050-US-0008-demo-package, EP-0050-US-0009-content-regression | 3 |

<details>
<summary>Все тикеты в порядке выполнения</summary>

**US-0001 · Изолированный каталог сценария**

- [TK-0001 · Чтение и проверка владельца](EP-0050-US-0001-scenario-scope/EP-0050-US-0001-TK-0001-manifest/EP-0050-US-0001-TK-0001-manifest.md) — engine
- [TK-0002 · Выбор каталога до публикации мира](EP-0050-US-0001-scenario-scope/EP-0050-US-0001-TK-0002-load-scope/EP-0050-US-0001-TK-0002-load-scope.md) — engine
- [TK-0003 · Проверка смены через штатную сессию](EP-0050-US-0001-scenario-scope/EP-0050-US-0001-TK-0003-switch-worlds/EP-0050-US-0001-TK-0003-switch-worlds.md) — local-client
- [TK-0004 · Доступ к вложенным файлам из рабочего выхода](EP-0050-US-0001-scenario-scope/EP-0050-US-0001-TK-0004-output/EP-0050-US-0001-TK-0004-output.md) — client

**US-0005 · Возврат в исходный сценарий из слота**

- [TK-0001 · Привязка снимка к принятой сессии](EP-0050-US-0005-scenario-save/EP-0050-US-0005-TK-0001-scope-view/EP-0050-US-0005-TK-0001-scope-view.md) — contracts
- [TK-0002 · Сохранение кампании и курсора](EP-0050-US-0005-scenario-save/EP-0050-US-0005-TK-0002-save-owner/EP-0050-US-0005-TK-0002-save-owner.md) — engine
- [TK-0003 · Совместимость сохранения с установленными сценариями](EP-0050-US-0005-scenario-save/EP-0050-US-0005-TK-0003-resolve-save/EP-0050-US-0005-TK-0003-resolve-save.md) — engine
- [TK-0004 · Проверка чередования слотов A и B](EP-0050-US-0005-scenario-save/EP-0050-US-0005-TK-0004-continue-owner/EP-0050-US-0005-TK-0004-continue-owner.md) — local-client

- [TK-0005 · Совместимость прежних рынков](EP-0050-US-0005-scenario-save/EP-0050-US-0005-TK-0005-legacy-market/EP-0050-US-0005-TK-0005-legacy-market.md) — engine

- [TK-0006 · Наблюдения рынка](EP-0050-US-0005-scenario-save/EP-0050-US-0005-TK-0006-legacy-observations/EP-0050-US-0005-TK-0006-legacy-observations.md) — engine

- [TK-0007 · Стабильность сохранения](EP-0050-US-0005-scenario-save/EP-0050-US-0005-TK-0007-legacy-income/EP-0050-US-0005-TK-0007-legacy-income.md) — engine
- [TK-0008 · Проверка доступности изображений при продолжении](EP-0050-US-0005-scenario-save/EP-0050-US-0005-TK-0008-continue-images/EP-0050-US-0005-TK-0008-continue-images.md)

**US-0006 · Переходы между сценами из данных**

- [TK-0001 · Схема узлов и статические проверки](EP-0050-US-0006-event-flow/EP-0050-US-0006-TK-0001-flow-schema/EP-0050-US-0006-TK-0001-flow-schema.md) — engine
- [TK-0002 · Атомарная обработка событий](EP-0050-US-0006-event-flow/EP-0050-US-0006-TK-0002-dispatch/EP-0050-US-0006-TK-0002-dispatch.md) — engine
- [TK-0003 · Контроль переходов на реальной регистрации событий](EP-0050-US-0006-event-flow/EP-0050-US-0006-TK-0003-author-check/EP-0050-US-0006-TK-0003-author-check.md) — engine
- [TK-0004 · Связать событие завершения боя с результатом движка](EP-0050-US-0006-event-flow/EP-0050-US-0006-TK-0004-battle-event/EP-0050-US-0006-TK-0004-battle-event.md)

**US-0009 · Проверка прежних сценариев без привязки к расположению файлов**

- [TK-0001 · Общий разговор в тестах движка](EP-0050-US-0009-content-regression/EP-0050-US-0009-TK-0001-dock-fixture/EP-0050-US-0009-TK-0001-dock-fixture.md) — engine
- [TK-0002 · Регрессия вступления по ID](EP-0050-US-0009-content-regression/EP-0050-US-0009-TK-0002-opening-fixtures/EP-0050-US-0009-TK-0002-opening-fixtures.md) — client
- [TK-0003 · Регрессия двух заказов и брифинга](EP-0050-US-0009-content-regression/EP-0050-US-0009-TK-0003-job-fixtures/EP-0050-US-0009-TK-0003-job-fixtures.md) — client
- [TK-0004 · Регрессия радио и финала](EP-0050-US-0009-content-regression/EP-0050-US-0009-TK-0004-ending-fixtures/EP-0050-US-0009-TK-0004-ending-fixtures.md) — client
- [TK-0005 · Канонический путь диалога стыковки](EP-0050-US-0009-content-regression/EP-0050-US-0009-TK-0005-dock-path/EP-0050-US-0009-TK-0005-dock-path.md)

**US-0007 · Стыковка и радиоконтакт в подключивших их мирах**

- [TK-0001 · Проверка явных общих импортов](EP-0050-US-0007-common-events/EP-0050-US-0007-TK-0001-shared-import/EP-0050-US-0007-TK-0001-shared-import.md) — engine
- [TK-0002 · Перенос пары стыковка и цель](EP-0050-US-0007-common-events/EP-0050-US-0007-TK-0002-port-dialogue/EP-0050-US-0007-TK-0002-port-dialogue.md) — content-data
- [TK-0003 · Радиодоклад без утечек сюжета](EP-0050-US-0007-common-events/EP-0050-US-0007-TK-0003-contact-dialogue/EP-0050-US-0007-TK-0003-contact-dialogue.md) — content-data

**US-0008 · Полный каталог истории прежнего демо**

- [TK-0001 · Вступление](EP-0050-US-0008-demo-package/EP-0050-US-0008-TK-0001-move-intro/EP-0050-US-0008-TK-0001-move-intro.md) — content-data
- [TK-0002 · Первая и опасная работа](EP-0050-US-0008-demo-package/EP-0050-US-0008-TK-0002-move-jobs/EP-0050-US-0008-TK-0002-move-jobs.md) — content-data
- [TK-0003 · Вызовы и финал](EP-0050-US-0008-demo-package/EP-0050-US-0008-TK-0003-move-radio/EP-0050-US-0008-TK-0003-move-radio.md) — content-data
- [TK-0004 · Цепочки основной и побочной истории](EP-0050-US-0008-demo-package/EP-0050-US-0008-TK-0004-move-quests/EP-0050-US-0008-TK-0004-move-quests.md) — content-data
- [TK-0005 · Активация локальных определений](EP-0050-US-0008-demo-package/EP-0050-US-0008-TK-0005-activate-demo/EP-0050-US-0008-TK-0005-activate-demo.md) — content-data

**US-0002 · Управление прежними сюжетами из каталога сценария**

- [TK-0001 · События вступления и связи с допросом](EP-0050-US-0002-script-migration/EP-0050-US-0002-TK-0001-opening-hooks/EP-0050-US-0002-TK-0001-opening-hooks.md) — engine
- [TK-0002 · Задания, вызовы и завершение кампании](EP-0050-US-0002-script-migration/EP-0050-US-0002-TK-0002-campaign-hooks/EP-0050-US-0002-TK-0002-campaign-hooks.md) — engine
- [TK-0003 · Вызов общих сцен из событий мира](EP-0050-US-0002-script-migration/EP-0050-US-0002-TK-0003-world-hooks/EP-0050-US-0002-TK-0003-world-hooks.md) — engine
- [TK-0004 · Граф исходной кампании](EP-0050-US-0002-script-migration/EP-0050-US-0002-TK-0004-demo-graph/EP-0050-US-0002-TK-0004-demo-graph.md) — content-data
- [TK-0005 · Прохождение прежнего демо через сессию](EP-0050-US-0002-script-migration/EP-0050-US-0002-TK-0005-old-story/EP-0050-US-0002-TK-0005-old-story.md) — local-client
- [TK-0006 · Пути пакета и терминальная реплика контрольной сцены](EP-0050-US-0002-script-migration/EP-0050-US-0002-TK-0006-fixture/EP-0050-US-0002-TK-0006-fixture.md)
- [TK-0007 · Проверять участника и позицию сохранённой сцены](EP-0050-US-0002-script-migration/EP-0050-US-0002-TK-0007-opening-cursor/EP-0050-US-0002-TK-0007-opening-cursor.md)
- [TK-0008 · Изолировать служебные роли от произвольных вызовов](EP-0050-US-0002-script-migration/EP-0050-US-0002-TK-0008-reserved-scenes/EP-0050-US-0002-TK-0008-reserved-scenes.md)
- [TK-0009 · Согласовать проверку исхода с привязкой пакета](EP-0050-US-0002-script-migration/EP-0050-US-0002-TK-0009-outcome-binding/EP-0050-US-0002-TK-0009-outcome-binding.md)

**US-0003 · Локальные иллюстрации и переводы без дублирования общего фонда**

- [TK-0001 · Распределение текстов RU и EN](EP-0050-US-0003-local-assets/EP-0050-US-0003-TK-0001-locale/EP-0050-US-0003-TK-0001-locale.md) — content-data
- [TK-0002 · Перечень ссылок на общий фонд и локальные ресурсы](EP-0050-US-0003-local-assets/EP-0050-US-0003-TK-0002-asset-map/EP-0050-US-0003-TK-0002-asset-map.md) — content-data
- [TK-0003 · Проверка локалей и изображений перед активацией](EP-0050-US-0003-local-assets/EP-0050-US-0003-TK-0003-asset-check/EP-0050-US-0003-TK-0003-asset-check.md) — engine
- [TK-0004 · Изоляция текста и кэша кадров](EP-0050-US-0003-local-assets/EP-0050-US-0003-TK-0004-active-art/EP-0050-US-0003-TK-0004-active-art.md) — client
- [TK-0005 · Карта и диалоги по привязкам владельца](EP-0050-US-0003-local-assets/EP-0050-US-0003-TK-0005-story-views/EP-0050-US-0003-TK-0005-story-views.md) — client
- [TK-0006 · Чтение контрольной точки как сохранения](EP-0050-US-0003-local-assets/EP-0050-US-0003-TK-0006-continue-slot/EP-0050-US-0003-TK-0006-continue-slot.md)
- [TK-0007 · Проверять обязательные подписи даже без словарей](EP-0050-US-0003-local-assets/EP-0050-US-0003-TK-0007-required-text/EP-0050-US-0003-TK-0007-required-text.md)

**US-0004 · Сценарии в чистой установке**

- [TK-0001 · Копирование только разрешённого содержимого](EP-0050-US-0004-packaged-scenarios/EP-0050-US-0004-TK-0001-publish-content/EP-0050-US-0004-TK-0001-publish-content.md) — client
- [TK-0002 · Проверка комплекта без запуска окна](EP-0050-US-0004-packaged-scenarios/EP-0050-US-0004-TK-0002-check-package/EP-0050-US-0004-TK-0002-check-package.md) — tooling

**US-0010 · Документация и проверка итогов сценарных пакетов**

- [TK-0001 · Сверка требований и пользовательских инструкций](EP-0050-US-0010-documentation/EP-0050-US-0010-TK-0001-contracts/EP-0050-US-0010-TK-0001-contracts.md) — documentation
- [TK-0002 · Карта влияния, доказательства и навигация](EP-0050-US-0010-documentation/EP-0050-US-0010-TK-0002-board/EP-0050-US-0010-TK-0002-board.md) — documentation
- [TK-0003 · Сверить контракты после ревью](EP-0050-US-0010-documentation/EP-0050-US-0010-TK-0003-review-sync/EP-0050-US-0010-TK-0003-review-sync.md)

</details>


## Журнал решений

Запись ответов в UTC — 2026-12-12T08:22:40Z. Сообщения относятся к требованиям.

- «Все диалоги и сценарные скрипты нужно перенести в папку сценария»
- «да переносим. если они уникальные. подумай некоторые возможно можно будет переиспользовать»
- «это все. выполняй. разве что измени грузоподъемность шатла на 1 тонну двумя контейнерами по 500 кг»

## Review log

Запись UTC 2026-12-12T08:50:24Z. «сделай все что считаешь правильным по результатам своего анализа - я хочу чтобы эпики были готовы к работе». Исходные ID сохранены. После ревью дополнены сценарии отказов, совместимость, проверяемые границы и карты тикетов.

## Epic review log

2026-12-12T08:50:24Z · approved обозначает готовность плана по делегированному поручению. Отдельного утверждения каждой карточки пользователем нет. Реализация, проверки игры, приёмка в окне и продуктовая оценка впереди.


2026-12-12T08:56:25Z · Последняя история охватывает документацию по фактическому результату всех функциональных историй. Карта приведена в порядке зависимостей.

## Исполнение

[Реестр проверок и публикаций](Execution.md). Очерёдность пользователя от 12 декабря имеет приоритет. Сначала EP-0050, далее EP-0047, EP-0048, EP-0049 и EP-0051. Карточки следующих эпиков пока локальные.
