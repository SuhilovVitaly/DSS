---
epic: EP-0053-aurora-chapter-one
story: EP-0053-US-0006-captive
ticket: EP-0053-US-0006-TK-0002-conceal
title: "Скрыть сведения до раскрытия"
stage: implemented
approval_kind: workflow
layer: engine
depends_on: [EP-0053-US-0006-TK-0001-capture]
files_touched: 8
serves: [AC-2]
created: 2026-12-14T10:27:42Z
revision: 2
---

# Скрыть сведения до раскрытия

## Why

[Гарантированная пленная и безрезультатный допрос](../EP-0053-US-0006-captive.md). Любая победа приводит к короткому допросу одной пилотки. Игрок слышит отказ отвечать и приказывает отправить её в обычную тюремную камеру.

## Decisions

D2 · «Противник не выходит на связь несмотря на попытки капитана связаться с ним.»

D3 · «Игрок узнает об этом только на "Авроре" от особиста»

## Assumptions

A4. Информация о природе пленной закрыта до встречи с оперативником. См. [договорённости по реализации](../../Documentation.md#условия-реализации).

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.AuroraOpening.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.AuroraOpening.cs:6` · private AuroraOpeningSnapshot? BuildAuroraOpening() | Скрыть сведения до раскрытия |
| `src/DeepSpaceSaga.Engine/Dialogue/SimulationEngine.Dialogue.cs` | `src/DeepSpaceSaga.Engine/Dialogue/SimulationEngine.Dialogue.cs:189` · Применение команд диалога | Скрыть сведения до раскрытия |
| `src/DeepSpaceSaga.Engine/SimulationEngine.OpeningInvestigation.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.OpeningInvestigation.cs:40` · Ограничения активной кампании при загрузке | Скрыть сведения до раскрытия |
| `src/DeepSpaceSaga.Engine/SimulationEngine.StoryFlow.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.StoryFlow.cs:13` · public ScenarioResourcesView? CaptureScenarioResources() | Скрыть сведения до раскрытия |
| `src/DeepSpaceSaga.Engine/Content/StoryGraph.cs` | Существующий файл | Для подтверждения заключения и скрытого события добавить операцию графа, сохраняемую запись и общий путь с закрытием итогов. |
| `src/DeepSpaceSaga.Engine/Scenario/DemoCampaignData.cs` | Существующий файл | Для подтверждения заключения и скрытого события добавить операцию графа, сохраняемую запись и общий путь с закрытием итогов. |
| `tests/DeepSpaceSaga.Engine.Tests/Aurora/ChapterFlow.cs` | Существующий файл | Для подтверждения заключения и скрытого события добавить операцию графа, сохраняемую запись и общий путь с закрытием итогов. |
| `tests/DeepSpaceSaga.Engine.Tests/Aurora/Ep0053Us0006Tk0002Tests.cs` | Новый файл по плану | Проверить AC-2 через ConcealAcceptance |

## Public API after the change

Внешний API не меняется.

## Implementation steps

1. Проецировать пленную как человека, убрать прежнюю выдачу координат и доклад штурмана.
2. Завершить допрос отправкой в камеру и скрытым событием аварии.

## Out of scope

A4. Информация о природе пленной закрыта до встречи с оперативником. Границы записи определяет таблица Code context.

## Invariants

Миром владеет Engine, UI читает подтверждённое состояние. Сбой и повтор не дублируют событие, новый пакет проверяется до подмены сессии. См. DB/Documentation/01-Requirements/EngineRequirements.md:13, :44, :156.

## Tests

**AC-2** Итоги, журнал и портрет проецируют человека без спойлера. После обоих вопросов нет координат, доклада и доступного старого курса.

Проект `tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj`. Добавить одиночный тест `ConcealAcceptance` для AC-2. Выполнить после истории в [подготовленном окружении с лимитом 300000 мс](../../Documentation.md#проверки-при-исполнении).

~~~powershell
Invoke-AuroraCheck tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj DeepSpaceSaga.Engine.Tests.Ep0053Us0006Tk0002Tests.ConcealAcceptance 'src/DeepSpaceSaga.Engine/SimulationEngine.AuroraOpening.cs','src/DeepSpaceSaga.Engine/Dialogue/SimulationEngine.Dialogue.cs','src/DeepSpaceSaga.Engine/SimulationEngine.OpeningInvestigation.cs','src/DeepSpaceSaga.Engine/SimulationEngine.StoryFlow.cs','tests/DeepSpaceSaga.Engine.Tests/Aurora/Ep0053Us0006Tk0002Tests.cs'
~~~

## Definition of Done

- Выполнены все шаги в пределах Code context и соблюдены инварианты.
- Подтверждён AC-2. Итоги, журнал и портрет проецируют человека без спойлера. После обоих вопросов нет координат, доклада и доступного старого курса.
- Проверки функциональности, сборки и формата выполнены на версии истории. Отдельно указать исходные сбои и проверки оператора.
- Фактический результат и оставшиеся ограничения записаны в Board.

## Self-containment check

Условия и контрольные значения — [в эпике](../../Documentation.md#условия-реализации). Порядок указан в [карте истории](../EP-0053-US-0006-captive.md#approved-ticket-map). Результат проверяется по AC-2.

## Уточнение перед реализацией

Для подтверждения заключения и скрытого события добавить операцию графа, сохраняемую запись и общий путь с закрытием итогов.

## Исполнение

Эффект confine подтверждает единственную пленную и источник боя. В снимок не передаются сведения о причине аварии и маршрут старого доклада. Проверки обоих вопросов опираются на сборку сцен этой истории.

Сборка Debug прошла. Формат C# проверен. Проверка истории US-0006 пройдена на 15302a299df3708ab15bc47ac96e8fa606b513e1. Игра не запускалась.
