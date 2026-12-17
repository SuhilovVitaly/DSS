---
epic: EP-0053-aurora-chapter-one
story: EP-0053-US-0015-trade-in
ticket: EP-0053-US-0015-TK-0004-transfer
title: "Восстановить покупку после сбоя"
stage: implemented
approval_kind: workflow
layer: local-client
depends_on: [EP-0053-US-0015-TK-0003-swap]
files_touched: 4
serves: [AC-4]
created: 2026-12-14T10:27:42Z
revision: 2
---

# Восстановить покупку после сбоя

## Why

[Покупатели шаттла и пересадка](../EP-0053-US-0015-trade-in.md). После первого рейса герой встречает покупателя республиканского шаттла. Он может отказаться, получить предложение позже и доплатить остаток за малый корабль при обмене.

## Decisions

D8 · «Добавим интеракции - к игроку будут переодически приходить люди на "Авроре" с предложением куить шаттл»

D9 · «Свободная платформа под сканер - да.»

## Assumptions

A8. Первый контакт при первом возвращении после выполненного рейса, интервал последующих визитов задаёт контент. См. [договорённости по реализации](../../Documentation.md#условия-реализации).

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.cs` | `src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.cs:295` · Выполнение команды через локальную сессию | Восстановить покупку после сбоя |
| `src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.Autosave.cs` | `src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.Autosave.cs:5` · private readonly object _autosaveGate = new(); | Восстановить покупку после сбоя |
| `src/DeepSpaceSaga.Engine.LocalClient/SaveSlotRepository.cs` | `src/DeepSpaceSaga.Engine.LocalClient/SaveSlotRepository.cs:13` · public static SaveSlotInfo? GetLatestValidSlot(string saveDirectory, string? settingsPath = null, | Восстановить покупку после сбоя |
| `tests/DeepSpaceSaga.Engine.Tests/Aurora/Ep0053Us0015Tk0004Tests.cs` | Новый файл по плану | Проверить AC-4 через TransferAcceptance |

## Public API after the change

Внешний API не меняется.

## Implementation steps

1. Зафиксировать результат смены борта и ключ команды согласованно с продолжением.
2. Обрабатывать отказ записи и повтор без публикации частичного состояния.

## Out of scope

A8. Первый контакт при первом возвращении после выполненного рейса, интервал последующих визитов задаёт контент. Границы записи определяет таблица Code context.

## Invariants

Миром владеет Engine, UI читает подтверждённое состояние. Сбой и повтор не дублируют событие, новый пакет проверяется до подмены сессии. См. DB/Documentation/01-Requirements/EngineRequirements.md:13, :44, :156.

## Tests

**AC-4** После моделирования сбоя доступен либо старый комплект, либо подтверждённая покупка целиком. Загрузка не возвращает покупателя после продажи.

Проект `tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj`. Добавить одиночный тест `TransferAcceptance` для AC-4. Выполнить после истории в [подготовленном окружении с лимитом 300000 мс](../../Documentation.md#проверки-при-исполнении).

~~~powershell
Invoke-AuroraCheck tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj DeepSpaceSaga.Engine.Tests.Ep0053Us0015Tk0004Tests.TransferAcceptance 'src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.cs','src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.Autosave.cs','src/DeepSpaceSaga.Engine.LocalClient/SaveSlotRepository.cs','tests/DeepSpaceSaga.Engine.Tests/Aurora/Ep0053Us0015Tk0004Tests.cs'
~~~

## Definition of Done

- Выполнены все шаги в пределах Code context и соблюдены инварианты.
- Подтверждён AC-4. После моделирования сбоя доступен либо старый комплект, либо подтверждённая покупка целиком. Загрузка не возвращает покупателя после продажи.
- Проверки функциональности, сборки и формата выполнены на версии истории. Отдельно указать исходные сбои и проверки оператора.
- Фактический результат и оставшиеся ограничения записаны в Board.

## Self-containment check

Условия и контрольные значения — [в эпике](../../Documentation.md#условия-реализации). Порядок указан в [карте истории](../EP-0053-US-0015-trade-in.md#approved-ticket-map). Результат проверяется по AC-4.

## Исполнение

Команды магазина записывают полный снимок продолжения через существующую атомарную замену. Повтор ключа восстанавливает запись по квитанции.

Сборка Debug прошла. Формат C# проверен. Проверка истории US-0015 пройдена на 21bf8989ff57c5a391ede5ae7563b4d18ba2acea. Игра не запускалась.
