---
epic: EP-0053-aurora-chapter-one
story: EP-0053-US-0006-captive
ticket: EP-0053-US-0006-TK-0001-capture
title: "Назначить пленную при победе"
stage: implemented
approval_kind: workflow
layer: engine
depends_on: [EP-0053-US-0005-TK-0004-menu]
files_touched: 7
serves: [AC-1]
created: 2026-12-14T10:27:42Z
revision: 2
---

# Назначить пленную при победе

## Why

[Гарантированная пленная и безрезультатный допрос](../EP-0053-US-0006-captive.md). Любая победа приводит к короткому допросу одной пилотки. Игрок слышит отказ отвечать и приказывает отправить её в обычную тюремную камеру.

## Decisions

D2 · «Противник не выходит на связь несмотря на попытки капитана связаться с ним.»

D3 · «Игрок узнает об этом только на "Авроре" от особиста»

## Assumptions

A4. Информация о природе пленной закрыта до встречи с оперативником. См. [договорённости по реализации](../../Documentation.md#условия-реализации).

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.Prisoners.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.Prisoners.cs:9` · internal static string LootPilotIdentity(string battle, string drone, string pilot) => battle + "/" + dron | Назначить пленную при победе |
| `src/DeepSpaceSaga.Engine/SimulationEngine.BattleLootLifecycle.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.BattleLootLifecycle.cs:9` · private bool LootOpen => _demoCampaign.LootSession?.Phase == LootPhases.Open; | Назначить пленную при победе |
| `src/DeepSpaceSaga.Engine/SimulationEngine.BattleResults.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.BattleResults.cs:9` · private sealed record FrozenBattleResults(TacticalBattleSnapshot Map, BattleResultsSnapshot Results); | Назначить пленную при победе |
| `src/DeepSpaceSaga.Engine/Scenario/DemoCampaignData.cs` | `src/DeepSpaceSaga.Engine/Scenario/DemoCampaignData.cs:7` · public sealed record AuroraRescueData(string BattleId, string OldShipId, string NewShipId, string CaptainI | Сохранить и проверить факты этапа при загрузке |
| `src/DeepSpaceSaga.Engine/SimulationEngine.BattleLoot.cs` | Существующий файл | Создать источник спасённой в штатном построителе добычи. В интеграционной фикстуре варьировать число доступных пилотов. |
| `tests/DeepSpaceSaga.Engine.Tests/Aurora/ChapterFlow.cs` | Существующий файл | Создать источник спасённой в штатном построителе добычи. В интеграционной фикстуре варьировать число доступных пилотов. |
| `tests/DeepSpaceSaga.Engine.Tests/Aurora/Ep0053Us0006Tk0001Tests.cs` | Новый файл по плану | Проверить AC-1 через CaptureAcceptance |

## Public API after the change

Внешний API не меняется.

## Implementation steps

1. Выбрать одну подходящую пилотку из результата, при пустом наборе использовать предусмотренную сценарием спасённую из капсулы.
2. Сверить журнал и источник, исключить дубли или воскрешение погибших.
3. Зафиксировать выбор по устойчивому порядку ID до показа добычи. Удалить выбранную личность из доступных для ручного ареста. Для резерва записать отдельный источник без подмены погибших.

## Out of scope

A4. Информация о природе пленной закрыта до встречи с оперативником. Границы записи определяет таблица Code context.

## Invariants

Миром владеет Engine, UI читает подтверждённое состояние. Сбой и повтор не дублируют событие, новый пакет проверяется до подмены сессии. См. DB/Documentation/01-Requirements/EngineRequirements.md:13, :44, :156.

## Tests

**AC-1** Победы с нулём, одним и несколькими кандидатами дают ровно одну личность после загрузки. Ручной второй арест отклонён.

Проект `tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj`. Добавить одиночный тест `CaptureAcceptance` для AC-1. Выполнить после истории в [подготовленном окружении с лимитом 300000 мс](../../Documentation.md#проверки-при-исполнении).

~~~powershell
Invoke-AuroraCheck tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj DeepSpaceSaga.Engine.Tests.Ep0053Us0006Tk0001Tests.CaptureAcceptance 'src/DeepSpaceSaga.Engine/SimulationEngine.Prisoners.cs','src/DeepSpaceSaga.Engine/SimulationEngine.BattleLootLifecycle.cs','src/DeepSpaceSaga.Engine/SimulationEngine.BattleResults.cs','src/DeepSpaceSaga.Engine/Scenario/DemoCampaignData.cs','tests/DeepSpaceSaga.Engine.Tests/Aurora/Ep0053Us0006Tk0001Tests.cs'
~~~

## Definition of Done

- Выполнены все шаги в пределах Code context и соблюдены инварианты.
- Подтверждён AC-1. Победы с нулём, одним и несколькими кандидатами дают ровно одну личность после загрузки. Ручной второй арест отклонён.
- Проверки функциональности, сборки и формата выполнены на версии истории. Отдельно указать исходные сбои и проверки оператора.
- Фактический результат и оставшиеся ограничения записаны в Board.

## Self-containment check

Условия и контрольные значения — [в эпике](../../Documentation.md#условия-реализации). Порядок указан в [карте истории](../EP-0053-US-0006-captive.md#approved-ticket-map). Результат проверяется по AC-1.

## Уточнение перед реализацией

Создать источник спасённой в штатном построителе добычи. В интеграционной фикстуре варьировать число доступных пилотов.

## Исполнение

Добыча фиксирует первую подходящую пилотку по ID, иначе Ada Ferrer из отдельной капсулы. При чтении сверяются источник, снимок боя и личность. Повтор ареста закрыт штатными проверками.

Сборка Debug прошла. Формат C# проверен. Проверка истории US-0006 пройдена на 15302a299df3708ab15bc47ac96e8fa606b513e1. Игра не запускалась.
