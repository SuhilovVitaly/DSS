---
epic: EP-0053-aurora-chapter-one
story: EP-0053-US-0001-versions
ticket: EP-0053-US-0001-TK-0001-profile
title: "Различить профили по версии истории"
stage: implemented
approval_kind: workflow
layer: engine
depends_on: []
files_touched: 5
serves: [AC-1]
created: 2026-12-14T10:27:42Z
revision: 2
---

# Различить профили по версии истории

## Why

[Новая игра и продолжение прежней «Авроры»](../EP-0053-US-0001-versions.md). Игрок видит в рабочем меню одну «Аврору». Новую версию можно проверить отдельно до переключения по умолчанию в US-0022. Владелец старого слота продолжает прежнюю версию с того же события. Выбор Demo и публичный запуск по-прежнему ведут в прежнее демо.

## Decisions

D1 · «Теперь корабль игрока будет исследовательским кораблем Республиканского Флота. Его задача - сканирование пространства в системах Республики.»

D10 · «Установка сканера и путешествия до маяка республиканского корабля»

## Assumptions

A5, G3. Развивать старый сюжет дальше его исходной границы не требуется. См. [договорённости по реализации](../../Documentation.md#условия-реализации).

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/Content/ScenarioContent.cs` | `src/DeepSpaceSaga.Engine/Content/ScenarioContent.cs:59` · Разрешение версии слота и проверка манифеста | Разрешить и валидировать поля и ссылки профиля |
| `src/DeepSpaceSaga.Engine/Content/DemoCampaignDefinitions.cs` | `src/DeepSpaceSaga.Engine/Content/DemoCampaignDefinitions.cs:86` · Проверка профиля и состава мира | Различить профили по версии истории |
| `src/DeepSpaceSaga.Engine/Content/EngineContentLoader.cs` | `src/DeepSpaceSaga.Engine/Content/EngineContentLoader.cs:21` · Выбор пакета и создание мира | Различить профили по версии истории |
| `src/DeepSpaceSaga.Engine/SimulationEngine.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.cs:281` · Проверка мира Aurora при загрузке | Различить профили по версии истории |
| `tests/DeepSpaceSaga.Engine.Tests/Aurora/Ep0053Us0001Tk0001Tests.cs` | Новый файл по плану | Проверить AC-1 через ProfileAcceptance |

## Public API after the change

ScenarioManifest(schemaVersion=1, scenarioId=aurora, storyVersion=2, capabilities=[opening, staticSingleStation, chapterOne]). Пара scenarioId + storyVersion определяет владельца. Сигнатуры внешних фабрик сохранить.

## Implementation steps

1. Развести разрешение по версии слота и по выбранному рабочему пути. Для aurora разрешить только точные пары Aurora/v1 и AuroraV2/v2. Выявлять дубликаты до отбора кандидата. Для остальных сценариев сохранить уникальность по ID.
2. Согласовать три ветки EngineContentLoader для settings, scenario, save. Ввести профиль главы с собственным отпечатком вместо предположения, что любая Aurora ограничена вступлением. Сохранить хеш v1 и ограничения Demo.
3. Разрешить только объявленные локальные ссылки главы на jobs, shop, lightCarrier и baseEncounter. Разрешать пути от корня пакета. Не читать их как массив QuestDefinition. Обязательность проверять для подключённых возможностей.
4. При загрузке v2 провести собственную проверку SPC-0002, курса и допустимых сохранённых состояний до вызова старых проверок ValidateAuroraWorld и ValidateAuroraRoute. Сохранить жёсткие ограничения v1 только для v1. Проверить неизвестную возможность и отсутствие обязательного графа.

## Out of scope

A5, G3. Развивать старый сюжет дальше его исходной границы не требуется. Границы записи определяет таблица Code context.

## Invariants

Миром владеет Engine, UI читает подтверждённое состояние. Сбой и повтор не дублируют событие, новый пакет проверяется до подмены сессии. См. DB/Documentation/01-Requirements/EngineRequirements.md:13, :44, :156.

## Tests

**AC-1** Для одного scenarioId распознаются v1 и v2. Дубликат той же пары, неизвестная версия и несовпадающий владелец отвергнуты до замены мира.

Проект `tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj`. Добавить одиночный тест `ProfileAcceptance` для AC-1. Выполнить после истории в [подготовленном окружении с лимитом 300000 мс](../../Documentation.md#проверки-при-исполнении).

~~~powershell
Invoke-AuroraCheck tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj DeepSpaceSaga.Engine.Tests.Ep0053Us0001Tk0001Tests.ProfileAcceptance 'src/DeepSpaceSaga.Engine/Content/ScenarioContent.cs','src/DeepSpaceSaga.Engine/Content/DemoCampaignDefinitions.cs','src/DeepSpaceSaga.Engine/Content/EngineContentLoader.cs','src/DeepSpaceSaga.Engine/SimulationEngine.cs','tests/DeepSpaceSaga.Engine.Tests/Aurora/Ep0053Us0001Tk0001Tests.cs'
~~~

## Definition of Done

- Выполнены все шаги в пределах Code context и соблюдены инварианты.
- Подтверждён AC-1. Для одного scenarioId распознаются v1 и v2. Дубликат той же пары, неизвестная версия и несовпадающий владелец отвергнуты до замены мира.
- Проверки функциональности, сборки и формата выполнены на версии истории. Отдельно указать исходные сбои и проверки оператора.
- Фактический результат и оставшиеся ограничения записаны в Board.

## Self-containment check

Условия и контрольные значения — [в эпике](../../Documentation.md#условия-реализации). Порядок указан в [карте истории](../EP-0053-US-0001-versions.md#approved-ticket-map). Результат проверяется по AC-1.

## Исполнение

Разрешение владельца учитывает каталог и версию слота. Введён отдельный отпечаток главы, проверка манифеста, маршрута и каталога. Сохранён прежний профиль v1.

Сборка Debug прошла. Формат C# проверен повторно, исходные замечания вне изменённых строк не правились. Проверка истории US-0001 пройдена на 956f0abe08ab4d8018f1a1b3b5e42d4488ed00a5. Игра не запускалась.
