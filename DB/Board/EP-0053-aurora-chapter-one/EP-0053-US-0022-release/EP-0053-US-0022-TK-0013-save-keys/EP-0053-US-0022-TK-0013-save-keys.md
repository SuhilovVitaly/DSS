---
epic: EP-0053-aurora-chapter-one
story: EP-0053-US-0022-release
ticket: EP-0053-US-0022-TK-0013-save-keys
title: "Разделить ключи карты и финала в Save22"
stage: implemented
approval_kind: workflow
layer: local-client
depends_on: [EP-0053-US-0022-TK-0012-custody]
files_touched: 3
serves: [AC-2]
created: 2026-12-14T13:38:38Z
revision: 1
---

# Разделить ключи карты и финала в Save22

## Why

Совместная проверка US-0009 и US-0019 обнаружила атрибут карты на свойстве финала после добавления скана.

## Decisions

D1 · «Теперь корабль игрока будет исследовательским кораблем Республиканского Флота. Его задача - сканирование пространства в системах Республики.»

D10 · «Установка сканера и путешествия до маяка республиканского корабля»

D11 · «Редактор диалогов включи отдельной юзерстори.»

## Assumptions

G2, G3. Автоматические проверки и осмотр владельцем фиксируются раздельно. См. [договорённости по реализации](../../Documentation.md#условия-реализации).

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/Scenario/DemoCampaignData.cs` | Существующий файл | Разделить ключи карты и финала в Save22 |
| `tests/DeepSpaceSaga.Engine.Tests/Aurora/Ep0053Us0009Tk0002Tests.cs` | Существующий файл | Разделить ключи карты и финала в Save22 |
| `tests/DeepSpaceSaga.Engine.Tests/Aurora/Ep0053Us0022Tk0002Tests.cs` | Существующий файл | Разделить ключи карты и финала в Save22 |

## Public API after the change

Публичный контракт без изменений.

## Implementation steps

1. Разнести свойства knowledge и chapterComplete.
2. Сверить оба JSON-ключа до и после скана.

## Out of scope

G2, G3. Автоматические проверки и осмотр владельцем фиксируются раздельно. Границы записи определяет таблица Code context.

## Invariants

Миром владеет Engine, UI читает подтверждённое состояние. Сбой и повтор не дублируют событие, новый пакет проверяется до подмены сессии. См. DB/Documentation/01-Requirements/EngineRequirements.md:13, :44, :156.

## Tests

**AC-2** Восстановлены фаза и деньги. После поражения продолжение не возвращает игрока в пролог, повтор не выдаёт вторую награду или раскрытие. Возврат в меню проверяется в US-0005.

Проект `tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj`. Добавить одиночный тест `MatrixAcceptance` для AC-2. Выполнить после истории в [подготовленном окружении с лимитом 300000 мс](../../Documentation.md#проверки-при-исполнении).

~~~powershell
Invoke-AuroraCheck tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj DeepSpaceSaga.Engine.Tests.Ep0053Us0022Tk0002Tests.MatrixAcceptance 'tests/DeepSpaceSaga.Engine.Tests/Aurora/Ep0053Us0022Tk0002Tests.cs'
~~~

## Definition of Done

- Выполнены все шаги в пределах Code context и соблюдены инварианты.
- Подтверждён AC-2. Восстановлены фаза и деньги. После поражения продолжение не возвращает игрока в пролог, повтор не выдаёт вторую награду или раскрытие. Возврат в меню проверяется в US-0005.
- Проверки функциональности, сборки и формата выполнены на версии истории. Отдельно указать исходные сбои и проверки оператора.
- Фактический результат и оставшиеся ограничения записаны в Board.

## Self-containment check

Условия и контрольные значения — [в эпике](../../Documentation.md#условия-реализации). Порядок указан в [карте истории](../EP-0053-US-0022-release.md#approved-ticket-map). Результат проверяется по AC-2.

## Исполнение

Разделены knowledge и chapterComplete. Добавлена проверка структуры Save22 на стадиях до и после скана.

Сборка Debug прошла. Формат C# проверен. Проверка истории US-0022 пройдена на 183cee66e311aa5a824edc2e2460889a30878618. Игра не запускалась.
