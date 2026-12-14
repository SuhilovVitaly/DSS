---
epic: EP-0053-aurora-chapter-one
story: EP-0053-US-0008-survey
ticket: EP-0053-US-0008-TK-0001-objects
title: "Различать открытые объекты и ориентиры"
stage: implemented
approval_kind: workflow
layer: contracts
depends_on: [EP-0053-US-0007-TK-0005-waking]
files_touched: 3
serves: [AC-1]
created: 2026-12-14T10:27:42Z
revision: 2
---

# Различать открытые объекты и ориентиры

## Why

[Частичная карта новой системы](../EP-0053-US-0008-survey.md). Игрок видит данные, которые корабль успел собрать в бою. Он различает планеты, крупные тела пояса, местный маяк и далёкий техногенный сигнал.

## Decisions

D4 · «Планеты и малые планеты. Они сразу будут отображаться на карте.»

## Assumptions

Спутники существуют в мире и требуют открытия. Полное исследование системы за пределами главы. См. [договорённости по реализации](../../Documentation.md#условия-реализации).

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Contracts/AuroraSurvey.cs` | Новый файл по плану | Различать открытые объекты и ориентиры |
| `src/DeepSpaceSaga.Contracts/DemoCampaign.cs` | `src/DeepSpaceSaga.Contracts/DemoCampaign.cs:14` · Снимок кампании | Различать открытые объекты и ориентиры |
| `tests/DeepSpaceSaga.Contracts.Tests/Aurora/Ep0053Us0008Tk0001Tests.cs` | Новый файл по плану | Проверить AC-1 через ObjectsAcceptance |

## Public API after the change

AuroraSurvey содержит revealedBodies, localBeacon и stationSignal со стабильными ID и координатами.

## Implementation steps

1. Описать доступный срез карты, типы объектов, идентификаторы, координаты и источник обнаружения.
2. Исключить из среза сведения о скрытых телах.

## Out of scope

Спутники существуют в мире и требуют открытия. Полное исследование системы за пределами главы. Границы записи определяет таблица Code context.

## Invariants

Миром владеет Engine, UI читает подтверждённое состояние. Сбой и повтор не дублируют событие, новый пакет проверяется до подмены сессии. См. DB/Documentation/01-Requirements/EngineRequirements.md:13, :44, :156.

## Tests

**AC-1** Клиент получает только наблюдаемое, в том числе два разных навигационных ориентира.

Проект `tests/DeepSpaceSaga.Contracts.Tests/DeepSpaceSaga.Contracts.Tests.csproj`. Добавить одиночный тест `ObjectsAcceptance` для AC-1. Выполнить после истории в [подготовленном окружении с лимитом 300000 мс](../../Documentation.md#проверки-при-исполнении).

~~~powershell
Invoke-AuroraCheck tests/DeepSpaceSaga.Contracts.Tests/DeepSpaceSaga.Contracts.Tests.csproj DeepSpaceSaga.Contracts.Tests.Ep0053Us0008Tk0001Tests.ObjectsAcceptance 'src/DeepSpaceSaga.Contracts/AuroraSurvey.cs','src/DeepSpaceSaga.Contracts/DemoCampaign.cs','tests/DeepSpaceSaga.Contracts.Tests/Aurora/Ep0053Us0008Tk0001Tests.cs'
~~~

## Definition of Done

- Выполнены все шаги в пределах Code context и соблюдены инварианты.
- Подтверждён AC-1. Клиент получает только наблюдаемое, в том числе два разных навигационных ориентира.
- Проверки функциональности, сборки и формата выполнены на версии истории. Отдельно указать исходные сбои и проверки оператора.
- Фактический результат и оставшиеся ограничения записаны в Board.

## Self-containment check

Условия и контрольные значения — [в эпике](../../Documentation.md#условия-реализации). Порядок указан в [карте истории](../EP-0053-US-0008-survey.md#approved-ticket-map). Результат проверяется по AC-1.

## Исполнение

Добавлен срез съёмки с координатами доступных тел и двумя раздельными источниками сигнала.

Сборка Debug прошла. Формат C# проверен. Проверка истории US-0008 пройдена на cb7dfd6421ab8d8b5e517d0997c21efafaa59a2f. Игра не запускалась.
