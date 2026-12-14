---
epic: EP-0053-aurora-chapter-one
story: EP-0053-US-0021-debug
ticket: EP-0053-US-0021-TK-0003-isolate
title: "Изолировать отладочные продолжения"
stage: implemented
approval_kind: workflow
layer: local-client
depends_on: [EP-0053-US-0021-TK-0002-replay]
files_touched: 7
serves: [AC-3]
created: 2026-12-14T10:27:42Z
revision: 2
---

# Изолировать отладочные продолжения

## Why

[Контрольные точки обновлённой главы](../EP-0053-US-0021-debug.md). Сценарист перескакивает через бой и проверяет отдельные события главы. Обычное прохождение остаётся доступным в своём слоте.

## Decisions

D2 · «Противник не выходит на связь несмотря на попытки капитана связаться с ним.»

D3 · «Игрок узнает об этом только на "Авроре" от особиста»

D10 · «Установка сканера и путешествия до маяка республиканского корабля»

## Assumptions

A10. Обновить семантику новых точек только для v2. Старая нумерация относится к v1. См. [договорённости по реализации](../../Documentation.md#условия-реализации).

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.ScenarioPoints.cs` | `src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.ScenarioPoints.cs:7` · private readonly Guid _epoch = Guid.NewGuid(); | Изолировать отладочные продолжения |
| `src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.Autosave.cs` | `src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.Autosave.cs:5` · private readonly object _autosaveGate = new(); | Изолировать отладочные продолжения |
| `src/DeepSpaceSaga.Engine.LocalClient/SaveSlotRepository.cs` | `src/DeepSpaceSaga.Engine.LocalClient/SaveSlotRepository.cs:13` · public static SaveSlotInfo? GetLatestValidSlot(string saveDirectory, string? settingsPath = null, | Изолировать отладочные продолжения |
| `src/DeepSpaceSaga.Engine.LocalClient/DebugBranchStorage.cs` | `src/DeepSpaceSaga.Engine.LocalClient/DebugBranchStorage.cs:5` · internal sealed class DebugBranchStorage(string normal, string scenario, string generation, string run) | Изолировать отладочные продолжения |
| `src/DeepSpaceSaga.Engine/SimulationEngine.ScenarioPoints.cs` | Существующий файл | Ключ каталога отладки включает версию, идентификатор запуска и ревизию рецептов. Передать его в LocalClient и проверить при открытии. |
| `src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.cs` | Существующий файл | Ключ каталога отладки включает версию, идентификатор запуска и ревизию рецептов. Передать его в LocalClient и проверить при открытии. |
| `tests/DeepSpaceSaga.Engine.Tests/Aurora/Ep0053Us0021Tk0003Tests.cs` | Новый файл по плану | Проверить AC-3 через IsolateAcceptance |

## Public API after the change

Внешний API не меняется.

## Implementation steps

1. Проверять ветку и версию до публикации результата перехода.
2. Запретить переход при открытом диалоге.
3. Сохранить обычное продолжение и работоспособность next list.
4. Разделить поколения по версии, запуску и ревизии рецептов. При отказе публикации или отмене восстановить старый указатель. Проверить независимость старой отладки и продолжения из обычного слота.

## Out of scope

A10. Обновить семантику новых точек только для v2. Старая нумерация относится к v1. Границы записи определяет таблица Code context.

## Invariants

Миром владеет Engine, UI читает подтверждённое состояние. Сбой и повтор не дублируют событие, новый пакет проверяется до подмены сессии. См. DB/Documentation/01-Requirements/EngineRequirements.md:13, :44, :156.

## Tests

**AC-3** После ошибки записи не меняется активный мир. Продолжение обычного слота и откат отладки независимы.

Проект `tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj`. Добавить одиночный тест `IsolateAcceptance` для AC-3. Выполнить после истории в [подготовленном окружении с лимитом 300000 мс](../../Documentation.md#проверки-при-исполнении).

~~~powershell
Invoke-AuroraCheck tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj DeepSpaceSaga.Engine.Tests.Ep0053Us0021Tk0003Tests.IsolateAcceptance 'src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.ScenarioPoints.cs','src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.Autosave.cs','src/DeepSpaceSaga.Engine.LocalClient/SaveSlotRepository.cs','src/DeepSpaceSaga.Engine.LocalClient/DebugBranchStorage.cs','tests/DeepSpaceSaga.Engine.Tests/Aurora/Ep0053Us0021Tk0003Tests.cs'
~~~

## Definition of Done

- Выполнены все шаги в пределах Code context и соблюдены инварианты.
- Подтверждён AC-3. После ошибки записи не меняется активный мир. Продолжение обычного слота и откат отладки независимы.
- Проверки функциональности, сборки и формата выполнены на версии истории. Отдельно указать исходные сбои и проверки оператора.
- Фактический результат и оставшиеся ограничения записаны в Board.

## Self-containment check

Условия и контрольные значения — [в эпике](../../Documentation.md#условия-реализации). Порядок указан в [карте истории](../EP-0053-US-0021-debug.md#approved-ticket-map). Результат проверяется по AC-3.

## Уточнение перед реализацией

Ключ каталога отладки включает версию, идентификатор запуска и ревизию рецептов. Передать его в LocalClient и проверить при открытии.

## Исполнение

Для v2 каталог поколения изолирован по запуску и ревизии. Перед атомарной публикацией проверены владельцы и точка. Запись возврата нужна только на этапе свободного полёта до стыковки.

Сборка Debug прошла. Формат C# проверен. Проверка истории US-0021 пройдена на aca9b13464f436865f2a175a517c22e3725ab0bb. Игра не запускалась.
