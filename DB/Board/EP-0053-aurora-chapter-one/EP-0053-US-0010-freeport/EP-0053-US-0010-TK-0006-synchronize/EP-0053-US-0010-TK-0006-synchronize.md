---
epic: EP-0053-aurora-chapter-one
story: EP-0053-US-0010-freeport
ticket: EP-0053-US-0010-TK-0006-synchronize
title: "Синхронизировать шаттл перед запросом порта"
stage: implemented
approval_kind: workflow
layer: engine
depends_on: [EP-0053-US-0010-TK-0004-guide]
files_touched: 5
serves: [AC-1]
created: 2026-12-14T12:17:54Z
revision: 1
---

# Синхронизировать шаттл перед запросом порта

## Why

На 95ddca3c0 тест запросил причал на полной скорости и получил dock_not_synchronized.

## Decisions

D3 · «Игрок узнает об этом только на "Авроре" от особиста»

D6 · «Аврора самостоятельная станция, фрипорт. Другими словами фракция "Аврора"»

D11 · «Редактор диалогов включи отдельной юзерстори.»

## Assumptions

A3, G2. Судьба других членов команды остаётся открытой. См. [договорённости по реализации](../../Documentation.md#условия-реализации).

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `tests/DeepSpaceSaga.Engine.Tests/Aurora/ChapterFlow.cs` | Существующий файл | Синхронизировать шаттл перед запросом порта |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.MapView.cs` | Существующий файл | Синхронизировать шаттл перед запросом порта |
| `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Locale/Russian.json` | Существующий файл | Синхронизировать шаттл перед запросом порта |
| `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Locale/English.json` | Существующий файл | Синхронизировать шаттл перед запросом порта |
| `tests/DeepSpaceSaga.Engine.Tests/Aurora/Ep0053Us0010Tk0001Tests.cs` | Существующий файл | Синхронизировать шаттл перед запросом порта |

## Public API after the change

Публичный контракт без изменений.

## Implementation steps

1. Использовать штатную команду выравнивания скорости и подсказку в радиусе.
2. Проверить отказ и согласие на неподвижном корабле.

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

Использована штатная синхронизация после входа в зону. На карте доступна подсказка о следующей команде, включая ручной запрос стыковки.

Сборка Debug прошла. Формат C# проверен. Проверка истории US-0010 пройдена на e3e7c5a47554984e73e057d87a96858989ece407. Игра не запускалась.
