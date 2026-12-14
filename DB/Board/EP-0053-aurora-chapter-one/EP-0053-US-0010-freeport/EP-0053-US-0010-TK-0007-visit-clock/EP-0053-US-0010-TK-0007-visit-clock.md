---
epic: EP-0053-aurora-chapter-one
story: EP-0053-US-0010-freeport
ticket: EP-0053-US-0010-TK-0007-visit-clock
title: "Сохранять время стыковки в тесте брифинга"
stage: implemented
approval_kind: workflow
layer: engine
depends_on: [EP-0053-US-0010-TK-0006-synchronize]
files_touched: 2
serves: [AC-1]
created: 2026-12-14T12:18:56Z
revision: 1
---

# Сохранять время стыковки в тесте брифинга

## Why

На d4decf105 тестовый Choose с нулевым временем перемотал часы до входа в радиус. Валидатор отверг сохранение.

## Decisions

D3 · «Игрок узнает об этом только на "Авроре" от особиста»

D6 · «Аврора самостоятельная станция, фрипорт. Другими словами фракция "Аврора"»

D11 · «Редактор диалогов включи отдельной юзерстори.»

## Assumptions

A3, G2. Судьба других членов команды остаётся открытой. См. [договорённости по реализации](../../Documentation.md#условия-реализации).

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `tests/DeepSpaceSaga.Engine.Tests/Aurora/ChapterFlow.cs` | Существующий файл | Сохранять время стыковки в тесте брифинга |
| `tests/DeepSpaceSaga.Engine.Tests/Aurora/Ep0053Us0010Tk0001Tests.cs` | Существующий файл | Сохранять время стыковки в тесте брифинга |

## Public API after the change

Публичный контракт без изменений.

## Implementation steps

1. Использовать реальное состояние часов паузы для реплик.
2. Повторить загрузку в О2 и после О4.

## Out of scope

A3, G2. Судьба других членов команды остаётся открытой. Границы записи определяет таблица Code context.

## Invariants

Миром владеет Engine, UI читает подтверждённое состояние. Сбой и повтор не дублируют событие, новый пакет проверяется до подмены сессии. См. DB/Documentation/01-Requirements/EngineRequirements.md:13, :44, :156.

## Tests

**AC-1** Вход в радиус ещё не открывает диалог, повторная стыковка не повторяет брифинг. Прерванная беседа продолжается с сохранённого ответа.

Проект `tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj`. Добавить одиночный тест `PortAcceptance` для AC-1. Выполнить после истории в [подготовленном окружении с лимитом 300000 мс](../../Documentation.md#проверки-при-исполнении).

~~~powershell
Invoke-AuroraCheck tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj DeepSpaceSaga.Engine.Tests.Ep0053Us0010Tk0001Tests.PortAcceptance 'src/DeepSpaceSaga.Engine/Dialogue/SimulationEngine.Dialogue.cs','src/DeepSpaceSaga.Engine/SimulationEngine.StoryFlow.cs','src/DeepSpaceSaga.Engine/SimulationEngine.DemoCampaign.cs','src/DeepSpaceSaga.Engine/SimulationEngine.AuroraOpening.cs','tests/DeepSpaceSaga.Engine.Tests/Aurora/Ep0053Us0010Tk0001Tests.cs'
~~~

## Definition of Done

- Выполнены все шаги в пределах Code context и соблюдены инварианты.
- Подтверждён AC-1. Вход в радиус ещё не открывает диалог, повторная стыковка не повторяет брифинг. Прерванная беседа продолжается с сохранённого ответа.
- Проверки функциональности, сборки и формата выполнены на версии истории. Отдельно указать исходные сбои и проверки оператора.
- Фактический результат и оставшиеся ограничения записаны в Board.

## Self-containment check

Условия и контрольные значения — [в эпике](../../Documentation.md#условия-реализации). Порядок указан в [карте истории](../EP-0053-US-0010-freeport.md#approved-ticket-map). Результат проверяется по AC-1.

## Исполнение

Выборы после полёта сохраняют оба времени из движка. Валидация хронологии без изменений.

Сборка Debug прошла. Формат C# проверен. Проверка истории US-0010 пройдена на e3e7c5a47554984e73e057d87a96858989ece407. Игра не запускалась.
