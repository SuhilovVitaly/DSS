---
epic: EP-0053-aurora-chapter-one
story: EP-0053-US-0013-recon
ticket: EP-0053-US-0013-TK-0001-inspect
title: "Подтвердить разведку в районе"
stage: implemented
approval_kind: workflow
layer: engine
depends_on: [EP-0053-US-0011-TK-0005-settlement]
files_touched: 9
serves: [AC-1]
created: 2026-12-14T10:27:42Z
revision: 2
---

# Подтвердить разведку в районе

## Why

[Разведка отмеченных точек](../EP-0053-US-0013-recon.md). Игрок выбирает доступный заказ разведки и проверяет район по координатам. Подтверждённые сведения дают оплату и обновляют карту.

## Decisions

D7 · «задания должны быть общие, зависят от обвеса корабля.»

## Assumptions

A7. Простой осмотр доступен со штатным оборудованием. Сканирование обломков — отдельная задача. См. [договорённости по реализации](../../Documentation.md#условия-реализации).

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.StationJobs.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.StationJobs.cs:25` · Доступность и публикация предложений | Подтвердить разведку в районе |
| `src/DeepSpaceSaga.Engine/SimulationEngine.AuroraSurvey.cs` | Новый файл по плану | Подтвердить разведку в районе |
| `src/DeepSpaceSaga.Engine/SimulationEngine.DemoCampaign.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.DemoCampaign.cs:143` · Проекция кампании и диспетчер команд | Подключить проекцию и допустимые команды этапа |
| `src/DeepSpaceSaga.Engine/Scenario/DemoCampaignData.cs` | `src/DeepSpaceSaga.Engine/Scenario/DemoCampaignData.cs:7` · public sealed record AuroraRescueData(string BattleId, string OldShipId, string NewShipId, string CaptainI | Сохранить и проверить факты этапа при загрузке |
| `src/DeepSpaceSaga.Engine/SimulationEngine.AuroraOrders.cs` | Существующий файл | Подключить принятие и проекцию осмотра. Разместить отражатель в 110 км от шлюза за Пирсом 7, вне его радиуса, для проверки пролёта разных целей. |
| `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Quests/jobs.json` | Существующий файл | Подключить принятие и проекцию осмотра. Разместить отражатель в 110 км от шлюза за Пирсом 7, вне его радиуса, для проверки пролёта разных целей. |
| `src/DeepSpaceSaga.Engine/SimulationEngine.PassengerContracts.cs` | Существующий файл | Подключить принятие и проекцию осмотра. Разместить отражатель в 110 км от шлюза за Пирсом 7, вне его радиуса, для проверки пролёта разных целей. |
| `tests/DeepSpaceSaga.Engine.Tests/Aurora/ChapterFlow.cs` | Существующий файл | Подключить принятие и проекцию осмотра. Разместить отражатель в 110 км от шлюза за Пирсом 7, вне его радиуса, для проверки пролёта разных целей. |
| `tests/DeepSpaceSaga.Engine.Tests/Aurora/Ep0053Us0013Tk0001Tests.cs` | Новый файл по плану | Проверить AC-1 через InspectAcceptance |

## Public API after the change

Реализация контракта InspectPointCommand через ExecuteDemoCampaign(DemoCampaignCommand command). Результат — DemoCampaignResponse и обновлённый снимок.

## Implementation steps

1. Проверить принятый заказ, дальность и требуемый исправный модуль, затем сохранить наблюдение и провести выплату.
2. Для осмотра достаточно штатного обзора.
3. Обработать InspectPointCommand. Доступность штатного обзора не должна требовать ни свободного модуля, ни сканера обломков. Проверить смену цели и загрузку после оплаты.

## Out of scope

A7. Простой осмотр доступен со штатным оборудованием. Сканирование обломков — отдельная задача. Границы записи определяет таблица Code context.

## Invariants

Миром владеет Engine, UI читает подтверждённое состояние. Сбой и повтор не дублируют событие, новый пакет проверяется до подмены сессии. См. DB/Documentation/01-Requirements/EngineRequirements.md:13, :44, :156.

## Tests

**AC-1** Команда издалека и без нужного оборудования отклоняется. На месте только заданная точка считается разведанной, повтор не оплачивается.

Проект `tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj`. Добавить одиночный тест `InspectAcceptance` для AC-1. Выполнить после истории в [подготовленном окружении с лимитом 300000 мс](../../Documentation.md#проверки-при-исполнении).

~~~powershell
Invoke-AuroraCheck tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj DeepSpaceSaga.Engine.Tests.Ep0053Us0013Tk0001Tests.InspectAcceptance 'src/DeepSpaceSaga.Engine/SimulationEngine.StationJobs.cs','src/DeepSpaceSaga.Engine/SimulationEngine.AuroraSurvey.cs','src/DeepSpaceSaga.Engine/SimulationEngine.DemoCampaign.cs','src/DeepSpaceSaga.Engine/Scenario/DemoCampaignData.cs','tests/DeepSpaceSaga.Engine.Tests/Aurora/Ep0053Us0013Tk0001Tests.cs'
~~~

## Definition of Done

- Выполнены все шаги в пределах Code context и соблюдены инварианты.
- Подтверждён AC-1. Команда издалека и без нужного оборудования отклоняется. На месте только заданная точка считается разведанной, повтор не оплачивается.
- Проверки функциональности, сборки и формата выполнены на версии истории. Отдельно указать исходные сбои и проверки оператора.
- Фактический результат и оставшиеся ограничения записаны в Board.

## Self-containment check

Условия и контрольные значения — [в эпике](../../Documentation.md#условия-реализации). Порядок указан в [карте истории](../EP-0053-US-0013-recon.md#approved-ticket-map). Результат проверяется по AC-1.

## Уточнение перед реализацией

Подключить принятие и проекцию осмотра. Разместить отражатель в 110 км от шлюза за Пирсом 7, вне его радиуса, для проверки пролёта разных целей.

## Исполнение

Осмотр проверяет исправный штатный мостик, координаты, адресата и срок. Выполненный договор сохраняет наблюдение и единственную выплату.

Сборка Debug прошла. Формат C# проверен. Проверка истории US-0013 пройдена на 87da453fcb1717c8c693430de093bddf3fc820ce. Игра не запускалась.
