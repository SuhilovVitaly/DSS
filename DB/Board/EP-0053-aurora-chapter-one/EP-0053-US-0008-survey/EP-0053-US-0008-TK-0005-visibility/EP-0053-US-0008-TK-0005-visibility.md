---
epic: EP-0053-aurora-chapter-one
story: EP-0053-US-0008-survey
ticket: EP-0053-US-0008-TK-0005-visibility
title: "Ограничить все проекции карты результатами съёмки"
stage: implemented
approval_kind: workflow
layer: engine
depends_on: [EP-0053-US-0008-TK-0003-scan]
files_touched: 4
serves: [AC-5]
created: 2026-12-14T10:51:03Z
revision: 1
---

# Ограничить все проекции карты результатами съёмки

## Why

[Частичная карта новой системы](../EP-0053-US-0008-survey.md). Игрок видит данные, которые корабль успел собрать в бою. Он различает планеты, крупные тела пояса, местный маяк и далёкий техногенный сигнал.

## Decisions

D4 · «Планеты и малые планеты. Они сразу будут отображаться на карте.»

## Assumptions

Спутники существуют в мире и требуют открытия. Полное исследование системы за пределами главы. См. [договорённости по реализации](../../Documentation.md#условия-реализации).

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.cs:856` · Видимость объектов и публикация карты в строке 961 | Ограничить все проекции карты результатами съёмки |
| `src/DeepSpaceSaga.Engine/SimulationEngine.DemoCampaign.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.DemoCampaign.cs:143` · Проекция кампании и диспетчер команд | Подключить проекцию и допустимые команды этапа |
| `src/DeepSpaceSaga.Engine/Scenario/AuroraSystem.cs` | Вводится в US-0008-TK-0002 | Ограничить все проекции карты результатами съёмки |
| `tests/DeepSpaceSaga.Engine.Tests/Aurora/Ep0053Us0008Tk0005Tests.cs` | Новый файл по плану | Проверить AC-5 через VisibilityAcceptance |

## Public API after the change

Без изменения внешнего API.

## Implementation steps

1. Построить видимый срез для Objects, SolarSystemMap и проекции главы из одного множества открытых ID. Проверить также вложенные ссылки, подписи и цели.
2. Разделить полный граф сохранения и данные кадра. После открытия конкретной цели добавить только допустимую метку. Сравнить сериализованный снимок с полным сохранением до боя и после победы, затем после загрузки.

## Out of scope

Спутники существуют в мире и требуют открытия. Полное исследование системы за пределами главы. Границы записи определяет таблица Code context.

## Invariants

Миром владеет Engine, UI читает подтверждённое состояние. Сбой и повтор не дублируют событие, новый пакет проверяется до подмены сессии. См. DB/Documentation/01-Requirements/EngineRequirements.md:13, :44, :156.

## Tests

**AC-5** Скрытые спутники, базы и поле отсутствуют во всём снимке, включая координаты, ID и связи орбит. Полный мир сохраняется при повторной загрузке.

Проект `tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj`. Добавить одиночный тест `VisibilityAcceptance` для AC-5. Выполнить после истории в [подготовленном окружении с лимитом 300000 мс](../../Documentation.md#проверки-при-исполнении).

~~~powershell
Invoke-AuroraCheck tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj DeepSpaceSaga.Engine.Tests.Ep0053Us0008Tk0005Tests.VisibilityAcceptance 'src/DeepSpaceSaga.Engine/SimulationEngine.cs','src/DeepSpaceSaga.Engine/SimulationEngine.DemoCampaign.cs','src/DeepSpaceSaga.Engine/Scenario/AuroraSystem.cs','tests/DeepSpaceSaga.Engine.Tests/Aurora/Ep0053Us0008Tk0005Tests.cs'
~~~

## Definition of Done

- Выполнены все шаги в пределах Code context и соблюдены инварианты.
- Подтверждён AC-5. Скрытые спутники, базы и поле отсутствуют во всём снимке, включая координаты, ID и связи орбит. Полный мир сохраняется при повторной загрузке.
- Проверки функциональности, сборки и формата выполнены на версии истории. Отдельно указать исходные сбои и проверки оператора.
- Фактический результат и оставшиеся ограничения записаны в Board.

## Self-containment check

Условия и контрольные значения — [в эпике](../../Documentation.md#условия-реализации). Порядок указан в [карте истории](../EP-0053-US-0008-survey.md#approved-ticket-map). Результат проверяется по AC-5.

## Исполнение

Карта, орбиты и список объектов строятся одной функцией по ID съёмки. Орбиты спутников и координаты скрытых целей остаются в сохранении.

Сборка Debug прошла. Формат C# проверен. Проверка истории US-0008 пройдена на cb7dfd6421ab8d8b5e517d0997c21efafaa59a2f. Игра не запускалась.
