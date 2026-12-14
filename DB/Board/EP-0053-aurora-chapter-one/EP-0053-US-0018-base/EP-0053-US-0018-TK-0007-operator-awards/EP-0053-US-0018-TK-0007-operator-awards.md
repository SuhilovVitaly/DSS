---
epic: EP-0053-aurora-chapter-one
story: EP-0053-US-0018-base
ticket: EP-0053-US-0018-TK-0007-operator-awards
title: "Сохранить роль В при расчёте наград пилотов"
stage: implemented
approval_kind: workflow
layer: engine
depends_on: [EP-0053-US-0018-TK-0006-stationary-target]
files_touched: 2
serves: [AC-3]
created: 2026-12-14T13:05:40Z
revision: 1
---

# Сохранить роль В при расчёте наград пилотов

## Why

Повторная загрузка отклонила пилотную награду для капитана. В управляет дистанционно без должности пилота.

## Decisions

D7 · «задания должны быть общие, зависят от обвеса корабля.»

D9 · «Свободная платформа под сканер - да.»

## Assumptions

A9. Достаточно одной готовой машины с пилотом, вторая опциональна. Боевой путь не обязателен для финала. См. [договорённости по реализации](../../Documentation.md#условия-реализации).

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.PilotExperience.cs` | Существующий файл | Сохранить роль В при расчёте наград пилотов |
| `tests/DeepSpaceSaga.Engine.Tests/Aurora/Ep0053Us0018Tk0003Tests.cs` | Существующий файл | Сохранить роль В при расчёте наград пилотов |

## Public API after the change

Публичный контракт без изменений.

## Implementation steps

1. Исправить источник данных.
2. Проверить повторным прогоном истории.

## Out of scope

A9. Достаточно одной готовой машины с пилотом, вторая опциональна. Боевой путь не обязателен для финала. Границы записи определяет таблица Code context.

## Invariants

Миром владеет Engine, UI читает подтверждённое состояние. Сбой и повтор не дублируют событие, новый пакет проверяется до подмены сессии. См. DB/Documentation/01-Requirements/EngineRequirements.md:13, :44, :156.

## Tests

**AC-3** Оплата и лояльность выданы один раз за подтверждённое уничтожение назначенной базы. Обычная победа с уцелевшей базой, поражение и повтор результата не платят.

Проект `tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj`. Добавить одиночный тест `OutcomeAcceptance` для AC-3. Выполнить после истории в [подготовленном окружении с лимитом 300000 мс](../../Documentation.md#проверки-при-исполнении).

~~~powershell
Invoke-AuroraCheck tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj DeepSpaceSaga.Engine.Tests.Ep0053Us0018Tk0003Tests.OutcomeAcceptance 'src/DeepSpaceSaga.Engine/SimulationEngine.BattleResults.cs','src/DeepSpaceSaga.Engine/SimulationEngine.BountyPayment.cs','src/DeepSpaceSaga.Engine/SimulationEngine.StationJobs.cs','src/DeepSpaceSaga.Engine/Scenario/DemoCampaignData.cs','tests/DeepSpaceSaga.Engine.Tests/Aurora/Ep0053Us0018Tk0003Tests.cs'
~~~

## Definition of Done

- Выполнены все шаги в пределах Code context и соблюдены инварианты.
- Подтверждён AC-3. Оплата и лояльность выданы один раз за подтверждённое уничтожение назначенной базы. Обычная победа с уцелевшей базой, поражение и повтор результата не платят.
- Проверки функциональности, сборки и формата выполнены на версии истории. Отдельно указать исходные сбои и проверки оператора.
- Фактический результат и оставшиеся ограничения записаны в Board.

## Self-containment check

Условия и контрольные значения — [в эпике](../../Documentation.md#условия-реализации). Порядок указан в [карте истории](../EP-0053-US-0018-base.md#approved-ticket-map). Результат проверяется по AC-3.

## Исполнение

Опыт по должности пилота начисляется пилоту. Дистанционное управление с мостика не создаёт чужую запись награды.

Сборка Debug прошла. Формат C# проверен. Проверка истории US-0018 пройдена на 97ac4e56826e7d1cf675312d79e11ceaa4ab2192. Игра не запускалась.
