---
epic: EP-0053-aurora-chapter-one
story: EP-0053-US-0012-delivery
ticket: EP-0053-US-0012-TK-0003-handoff
title: "Завершить рейс у адресата"
stage: implemented
approval_kind: workflow
layer: engine
depends_on: [EP-0053-US-0012-TK-0002-mass]
files_touched: 8
serves: [AC-3]
created: 2026-12-14T10:27:42Z
revision: 2
---

# Завершить рейс у адресата

## Why

[Совместная перевозка пассажира и груза](../EP-0053-US-0012-delivery.md). Лейтенант берёт на шаттл одного пассажира и до одной тонны груза одновременно. Он довозит их до аванпоста или встречает получателя в указанной точке.

## Decisions

D5 · «Думаю сам полет на максимальной скорости должен занять 30-40 секунд и пройти без проишествий.»

D7 · «задания должны быть общие, зависят от обвеса корабля.»

## Assumptions

Пункт в космосе требует подтверждённой передачи получателю. См. [договорённости по реализации](../../Documentation.md#условия-реализации).

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.PassengerContracts.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.PassengerContracts.cs:18` · private const string PassengerIdInfix = ":pax-"; | Завершить рейс у адресата |
| `src/DeepSpaceSaga.Engine/SimulationEngine.CargoContracts.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.CargoContracts.cs:25` · private static bool CargoOccupiesHold(JobObligation obligation, DemoCampaignData data) | Завершить рейс у адресата |
| `src/DeepSpaceSaga.Engine/SimulationEngine.DemoCampaign.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.DemoCampaign.cs:143` · Проекция кампании и диспетчер команд | Подключить проекцию и допустимые команды этапа |
| `src/DeepSpaceSaga.Engine/SimulationEngine.AuroraDelivery.cs` | Новый файл по плану | Завершить рейс у адресата |
| `src/DeepSpaceSaga.Engine/SimulationEngine.cs` | Существующий файл | Отслеживать момент входа на физических шагах, хранить долг и вызывать реальный вылет в интеграционных проверках. |
| `tests/DeepSpaceSaga.Engine.Tests/Aurora/ChapterFlow.cs` | Существующий файл | Отслеживать момент входа на физических шагах, хранить долг и вызывать реальный вылет в интеграционных проверках. |
| `src/DeepSpaceSaga.Engine/Scenario/DemoCampaignData.cs` | Существующий файл | Отслеживать момент входа на физических шагах, хранить долг и вызывать реальный вылет в интеграционных проверках. |
| `tests/DeepSpaceSaga.Engine.Tests/Aurora/Ep0053Us0012Tk0003Tests.cs` | Новый файл по плану | Проверить AC-3 через HandoffAcceptance |

## Public API after the change

Реализация контракта HandoffCommand через ExecuteDemoCampaign(DemoCampaignCommand command). Результат — DemoCampaignResponse и обновлённый снимок.

## Implementation steps

1. Проверить достижение точки и наличие получателя, зафиксировать прибытие и совершить передачу по каждому договору.
2. Учесть граничный срок и разные адреса.
3. Обработать HandoffCommand для активного contractId в пределах радиуса. До подтверждения зафиксировать своевременный контакт. На чужой точке или после ухода без передачи не выдавать оплату. Применить A14.

## Out of scope

Пункт в космосе требует подтверждённой передачи получателю. Границы записи определяет таблица Code context.

## Invariants

Миром владеет Engine, UI читает подтверждённое состояние. Сбой и повтор не дублируют событие, новый пакет проверяется до подмены сессии. См. DB/Documentation/01-Requirements/EngineRequirements.md:13, :44, :156.

## Tests

**AC-3** У правильной цели переданы только относящиеся к ней пассажир и груз. Прибытие ровно в срок засчитано, чужая точка и повтор не платят.

Проект `tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj`. Добавить одиночный тест `HandoffAcceptance` для AC-3. Выполнить после истории в [подготовленном окружении с лимитом 300000 мс](../../Documentation.md#проверки-при-исполнении).

~~~powershell
Invoke-AuroraCheck tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj DeepSpaceSaga.Engine.Tests.Ep0053Us0012Tk0003Tests.HandoffAcceptance 'src/DeepSpaceSaga.Engine/SimulationEngine.PassengerContracts.cs','src/DeepSpaceSaga.Engine/SimulationEngine.CargoContracts.cs','src/DeepSpaceSaga.Engine/SimulationEngine.DemoCampaign.cs','src/DeepSpaceSaga.Engine/SimulationEngine.AuroraDelivery.cs','tests/DeepSpaceSaga.Engine.Tests/Aurora/Ep0053Us0012Tk0003Tests.cs'
~~~

## Definition of Done

- Выполнены все шаги в пределах Code context и соблюдены инварианты.
- Подтверждён AC-3. У правильной цели переданы только относящиеся к ней пассажир и груз. Прибытие ровно в срок засчитано, чужая точка и повтор не платят.
- Проверки функциональности, сборки и формата выполнены на версии истории. Отдельно указать исходные сбои и проверки оператора.
- Фактический результат и оставшиеся ограничения записаны в Board.

## Self-containment check

Условия и контрольные значения — [в эпике](../../Documentation.md#условия-реализации). Порядок указан в [карте истории](../EP-0053-US-0012-delivery.md#approved-ticket-map). Результат проверяется по AC-3.

## Уточнение перед реализацией

Отслеживать момент входа на физических шагах, хранить долг и вызывать реальный вылет в интеграционных проверках.

## Исполнение

Передача проверяет договор, адресата и радиус. При успехе оплачивается и освобождается только соответствующий пассажир или груз, погашается долг.

Сборка Debug прошла. Формат C# проверен. Проверка истории US-0012 пройдена на e3d111a9a45d7f71ae5e3285f019cfae2a8087fd. Игра не запускалась.
