---
epic: EP-0053-aurora-chapter-one
story: EP-0053-US-0009-flight
ticket: EP-0053-US-0009-TK-0006-serialization
title: "Разделить поля сохранения съёмки и питания"
stage: implemented
approval_kind: workflow
layer: engine
depends_on: [EP-0053-US-0009-TK-0005-retry]
files_touched: 2
serves: [AC-2]
created: 2026-12-14T12:09:15Z
revision: 1
---

# Разделить поля сохранения съёмки и питания

## Why

На 7b5f2a33b атрибут passage попал на целочисленный счётчик, из-за чего десериализация отвергала схему.

## Decisions

D4 · «Планеты и малые планеты. Они сразу будут отображаться на карте.»

D5 · «Думаю сам полет на максимальной скорости должен занять 30-40 секунд и пройти без проишествий.»

## Assumptions

A1. Скорость времени и тяга двигателя различаются. Отклонение от курса меняет остаток и время. См. [договорённости по реализации](../../Documentation.md#условия-реализации).

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/Scenario/DemoCampaignData.cs` | Существующий файл | Разделить поля сохранения съёмки и питания |
| `tests/DeepSpaceSaga.Engine.Tests/Aurora/Ep0053Us0009Tk0002Tests.cs` | Существующий файл | Разделить поля сохранения съёмки и питания |

## Public API after the change

Публичный контракт без изменений.

## Implementation steps

1. Выделить самостоятельные ключи для каждого поля.
2. Проверить JSON при неполных сутках и после загрузки.

## Out of scope

A1. Скорость времени и тяга двигателя различаются. Отклонение от курса меняет остаток и время. Границы записи определяет таблица Code context.

## Invariants

Миром владеет Engine, UI читает подтверждённое состояние. Сбой и повтор не дублируют событие, новый пакет проверяется до подмены сессии. См. DB/Documentation/01-Requirements/EngineRequirements.md:13, :44, :156.

## Tests

**AC-2** Один герой стартует с 12 днями питания, после прямого полёта остаётся 9. Пассажир увеличивает расход, длинный обход может исчерпать топливо.

Проект `tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj`. Добавить одиночный тест `SuppliesAcceptance` для AC-2. Выполнить после истории в [подготовленном окружении с лимитом 300000 мс](../../Documentation.md#проверки-при-исполнении).

~~~powershell
Invoke-AuroraCheck tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj DeepSpaceSaga.Engine.Tests.Ep0053Us0009Tk0002Tests.SuppliesAcceptance 'src/DeepSpaceSaga.Engine/SimulationEngine.RescueShuttle.cs','src/DeepSpaceSaga.Engine/SimulationEngine.MarketTime.cs','src/DeepSpaceSaga.Engine/SimulationEngine.VoyageFuel.cs','src/DeepSpaceSaga.Engine/Scenario/DemoCampaignData.cs','tests/DeepSpaceSaga.Engine.Tests/Aurora/Ep0053Us0009Tk0002Tests.cs'
~~~

## Definition of Done

- Выполнены все шаги в пределах Code context и соблюдены инварианты.
- Подтверждён AC-2. Один герой стартует с 12 днями питания, после прямого полёта остаётся 9. Пассажир увеличивает расход, длинный обход может исчерпать топливо.
- Проверки функциональности, сборки и формата выполнены на версии истории. Отдельно указать исходные сбои и проверки оператора.
- Фактический результат и оставшиеся ограничения записаны в Board.

## Self-containment check

Условия и контрольные значения — [в эпике](../../Documentation.md#условия-реализации). Порядок указан в [карте истории](../EP-0053-US-0009-flight.md#approved-ticket-map). Результат проверяется по AC-2.

## Исполнение

У каждого поля отдельный JSON-ключ. Доля человеко-дня проверяется на файле с принудительной загрузкой.

Сборка Debug прошла. Формат C# проверен. Проверка истории US-0009 пройдена на a183ce1058e543c98788c14e0f9cb2988b209032. Игра не запускалась.
