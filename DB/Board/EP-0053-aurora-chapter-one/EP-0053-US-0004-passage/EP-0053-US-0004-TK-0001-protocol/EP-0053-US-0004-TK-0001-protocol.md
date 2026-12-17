---
epic: EP-0053-aurora-chapter-one
story: EP-0053-US-0004-passage
ticket: EP-0053-US-0004-TK-0001-protocol
title: "Ввести событие прохода"
stage: implemented
approval_kind: workflow
layer: engine
depends_on: [EP-0053-US-0002-TK-0004-render]
files_touched: 6
serves: [AC-1]
created: 2026-12-14T10:27:42Z
revision: 2
---

# Ввести событие прохода

## Why

[Протокол 17б и два маяка](../EP-0053-US-0004-passage.md). Капитан А заканчивает рядовое сканирование сектора Республики. Игрок узнаёт о червоточине и сроке операции, оставляет входной маяк, проходит тоннель и получает подтверждение второго сигнала.

## Decisions

D1 · «Теперь корабль игрока будет исследовательским кораблем Республиканского Флота. Его задача - сканирование пространства в системах Республики.»

D2 · «Противник не выходит на связь несмотря на попытки капитана связаться с ним.»

D11 · «Редактор диалогов включи отдельной юзерстори.»

## Assumptions

40 минут определяют оценку риска. Отдельной игры на время здесь нет. См. [договорённости по реализации](../../Documentation.md#условия-реализации).

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/Content/StoryGraph.cs` | `src/DeepSpaceSaga.Engine/Content/StoryGraph.cs:46` · Допустимые события и операции сценария | Ввести событие прохода |
| `src/DeepSpaceSaga.Engine/SimulationEngine.StoryFlow.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.StoryFlow.cs:13` · public ScenarioResourcesView? CaptureScenarioResources() | Ввести событие прохода |
| `src/DeepSpaceSaga.Engine/SimulationEngine.DemoStart.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.DemoStart.cs:8` · private DemoStartSnapshot? BuildDemoStartProjection() | Ввести событие прохода |
| `src/DeepSpaceSaga.Engine/Scenario/DemoCampaignData.cs` | `src/DeepSpaceSaga.Engine/Scenario/DemoCampaignData.cs:7` · public sealed record AuroraRescueData(string BattleId, string OldShipId, string NewShipId, string CaptainI | Сохранить и проверить факты этапа при загрузке |
| `src/DeepSpaceSaga.Engine/SimulationEngine.OpeningInvestigation.cs` | Существующий файл | Сверять факт прохода и два маяка с журналом при восстановлении главы, отклонять состояние вне v2. |
| `tests/DeepSpaceSaga.Engine.Tests/Aurora/Ep0053Us0004Tk0001Tests.cs` | Новый файл по плану | Проверить AC-1 через ProtocolAcceptance |

## Public API after the change

В данных главы два разных ID маяков, локальные координаты и зафиксированный факт прохода.

## Implementation steps

1. Разрешить для главы событие прохода после подтверждения приказа.
2. Разделить маяк флота и местный сигнал с сохранённой позицией корабля у выхода.
3. Описать допустимые события v2 в StoryGraph, включая стыковку, смену героя и скан. Последующие истории подключают эффекты по мере появления данных. Не разрешать неизвестные операции. Проверить повтор после П3 и П4. Связать проекцию DemoStart с действительным исследовательским манифестом.

## Out of scope

40 минут определяют оценку риска. Отдельной игры на время здесь нет. Границы записи определяет таблица Code context.

## Invariants

Миром владеет Engine, UI читает подтверждённое состояние. Сбой и повтор не дублируют событие, новый пакет проверяется до подмены сессии. См. DB/Documentation/01-Requirements/EngineRequirements.md:13, :44, :156.

## Tests

**AC-1** Повтор ответа или загрузка на границе не создают третий маяк. У первого сигнала нет доступного маршрута обратно.

Проект `tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj`. Добавить одиночный тест `ProtocolAcceptance` для AC-1. Выполнить после истории в [подготовленном окружении с лимитом 300000 мс](../../Documentation.md#проверки-при-исполнении).

~~~powershell
Invoke-AuroraCheck tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj DeepSpaceSaga.Engine.Tests.Ep0053Us0004Tk0001Tests.ProtocolAcceptance 'src/DeepSpaceSaga.Engine/Content/StoryGraph.cs','src/DeepSpaceSaga.Engine/SimulationEngine.StoryFlow.cs','src/DeepSpaceSaga.Engine/SimulationEngine.DemoStart.cs','src/DeepSpaceSaga.Engine/Scenario/DemoCampaignData.cs','tests/DeepSpaceSaga.Engine.Tests/Aurora/Ep0053Us0004Tk0001Tests.cs'
~~~

## Definition of Done

- Выполнены все шаги в пределах Code context и соблюдены инварианты.
- Подтверждён AC-1. Повтор ответа или загрузка на границе не создают третий маяк. У первого сигнала нет доступного маршрута обратно.
- Проверки функциональности, сборки и формата выполнены на версии истории. Отдельно указать исходные сбои и проверки оператора.
- Фактический результат и оставшиеся ограничения записаны в Board.

## Self-containment check

Условия и контрольные значения — [в эпике](../../Documentation.md#условия-реализации). Порядок указан в [карте истории](../EP-0053-US-0004-passage.md#approved-ticket-map). Результат проверяется по AC-1.

## Уточнение перед реализацией

Сверять факт прохода и два маяка с журналом при восстановлении главы, отклонять состояние вне v2.

## Исполнение

Факт прохода привязан ко второму событию запуска и содержит сигналы флота без маршрута и местного маяка у выхода. Добавлены проверки продолжения и путь исследовательского манифеста. Проверка реальных команд П3 и П4 выполняется на собранном пакете в TK-0005.

Сборка Debug прошла. Формат C# проверен. Проверка истории US-0004 пройдена на 8c221102d0c2d2dde99a2a9b75c2e8bb0706940f. Игра не запускалась.
