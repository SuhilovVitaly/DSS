---
epic: EP-0053-aurora-chapter-one
story: EP-0053-US-0011-orders
ticket: EP-0053-US-0011-TK-0002-publish
title: "Разрешить заказы главы"
stage: implemented
approval_kind: workflow
layer: engine
depends_on: [EP-0053-US-0011-TK-0001-offer]
files_touched: 8
serves: [AC-2]
created: 2026-12-14T10:27:42Z
revision: 2
---

# Разрешить заказы главы

## Why

[Общая доска заданий «Авроры»](../EP-0053-US-0011-orders.md). Игрок выбирает задания разных типов и заранее видит, какие из них ему по силам. При изменении оснащения условия доступности пересчитываются.

## Decisions

D7 · «задания должны быть общие, зависят от обвеса корабля.»

D10 · «Установка сканера и путешествия до маяка республиканского корабля»

## Assumptions

A1. Доска действует без обязательной очереди сюжетных поручений. См. [договорённости по реализации](../../Documentation.md#условия-реализации).

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/Content/DemoCampaignDefinitions.cs` | `src/DeepSpaceSaga.Engine/Content/DemoCampaignDefinitions.cs:86` · Проверка профиля и состава мира | Разрешить заказы главы |
| `src/DeepSpaceSaga.Engine/SimulationEngine.DemoCampaign.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.DemoCampaign.cs:143` · Проекция кампании и диспетчер команд | Подключить проекцию и допустимые команды этапа |
| `src/DeepSpaceSaga.Engine/SimulationEngine.OpeningInvestigation.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.OpeningInvestigation.cs:40` · Ограничения активной кампании при загрузке | Разрешить заказы главы |
| `src/DeepSpaceSaga.Engine/SimulationEngine.StationJobs.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.StationJobs.cs:25` · Доступность и публикация предложений | Разрешить заказы главы |
| `src/DeepSpaceSaga.Engine/Scenario/DemoCampaignData.cs` | Существующий файл | Изолировать календарную выдачу главы, сохранённые обязательства и проверку каталога от кластерных заказов Demo. |
| `src/DeepSpaceSaga.Engine/SimulationEngine.AuroraOrders.cs` | Новый файл | Изолировать календарную выдачу главы, сохранённые обязательства и проверку каталога от кластерных заказов Demo. |
| `src/DeepSpaceSaga.Engine/Content/AuroraJobsCatalog.cs` | Новый файл | Изолировать календарную выдачу главы, сохранённые обязательства и проверку каталога от кластерных заказов Demo. |
| `tests/DeepSpaceSaga.Engine.Tests/Aurora/Ep0053Us0011Tk0002Tests.cs` | Новый файл по плану | Проверить AC-2 через PublishAcceptance |

## Public API after the change

Читать jobs из манифеста v2 как каталог targets и предложений. Внешний контракт из TK-0001.

## Implementation steps

1. Открыть только службы главы для v2.
2. Генерировать предложения по календарю и отдельному RNG, проверять оснащение, ревизию, собственность и повторное принятие.
3. Читать каталог jobs через профиль главы без обязательного кластера Demo. Проверить отдельную ветку StationJobsEnabled и разрешения PrepareDemoCampaignCommand. Выпускать тип только после подключения обработчика. До US-0012 проверять доступность на данных и тестовой сессии, не брать обязательство без исполнителя.

## Out of scope

A1. Доска действует без обязательной очереди сюжетных поручений. Границы записи определяет таблица Code context.

## Invariants

Миром владеет Engine, UI читает подтверждённое состояние. Сбой и повтор не дублируют событие, новый пакет проверяется до подмены сессии. См. DB/Documentation/01-Requirements/EngineRequirements.md:13, :44, :156.

## Tests

**AC-2** Повторное открытие не меняет список. Устаревший состав оснащения блокирует принятие. В первой выдаче есть достижимый без покупок заказ, боевой на шаттле закрыт.

Проект `tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj`. Добавить одиночный тест `PublishAcceptance` для AC-2. Выполнить после истории в [подготовленном окружении с лимитом 300000 мс](../../Documentation.md#проверки-при-исполнении).

~~~powershell
Invoke-AuroraCheck tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj DeepSpaceSaga.Engine.Tests.Ep0053Us0011Tk0002Tests.PublishAcceptance 'src/DeepSpaceSaga.Engine/Content/DemoCampaignDefinitions.cs','src/DeepSpaceSaga.Engine/SimulationEngine.DemoCampaign.cs','src/DeepSpaceSaga.Engine/SimulationEngine.OpeningInvestigation.cs','src/DeepSpaceSaga.Engine/SimulationEngine.StationJobs.cs','tests/DeepSpaceSaga.Engine.Tests/Aurora/Ep0053Us0011Tk0002Tests.cs'
~~~

## Definition of Done

- Выполнены все шаги в пределах Code context и соблюдены инварианты.
- Подтверждён AC-2. Повторное открытие не меняет список. Устаревший состав оснащения блокирует принятие. В первой выдаче есть достижимый без покупок заказ, боевой на шаттле закрыт.
- Проверки функциональности, сборки и формата выполнены на версии истории. Отдельно указать исходные сбои и проверки оператора.
- Фактический результат и оставшиеся ограничения записаны в Board.

## Self-containment check

Условия и контрольные значения — [в эпике](../../Documentation.md#условия-реализации). Порядок указан в [карте истории](../EP-0053-US-0011-orders.md#approved-ticket-map). Результат проверяется по AC-2.

## Уточнение перед реализацией

Изолировать календарную выдачу главы, сохранённые обязательства и проверку каталога от кластерных заказов Demo.

## Исполнение

Отдельная ветвь доски открывается после О4. Набор и цена воспроизводятся по периоду и seed, оснащение и ревизия проверяются повторно. До подключения исполнителей приём заблокирован.

Сборка Debug прошла. Формат C# проверен. Проверка истории US-0011 пройдена на ef0196ebd34dda88dbb3af3672ee7e9692a3e7f0. Игра не запускалась.
