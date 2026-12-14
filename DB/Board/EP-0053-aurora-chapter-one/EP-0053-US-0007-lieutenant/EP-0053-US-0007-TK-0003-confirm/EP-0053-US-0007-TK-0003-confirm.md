---
epic: EP-0053-aurora-chapter-one
story: EP-0053-US-0007-lieutenant
ticket: EP-0053-US-0007-TK-0003-confirm
title: "Подтвердить личность героя"
stage: implemented
approval_kind: workflow
layer: engine
depends_on: [EP-0053-US-0007-TK-0002-blast]
files_touched: 11
serves: [AC-3]
created: 2026-12-14T10:27:42Z
revision: 2
---

# Подтвердить личность героя

## Why

[Пробуждение и создание лейтенанта В](../EP-0053-US-0007-lieutenant.md). После взрыва игрок приходит в себя на шаттле и вспоминает, кто он. Он задаёт личные данные лейтенанта и продолжает в новой роли, не зная судьбы команды.

## Decisions

D3 · «Игрок узнает об этом только на "Авроре" от особиста»

D5 · «Думаю сам полет на максимальной скорости должен занять 30-40 секунд и пройти без проишествий.»

D11 · «Редактор диалогов включи отдельной юзерстори.»

## Assumptions

G2. Специализация меняет биографию без бонусов. Герой В не наследует навыки А. См. [договорённости по реализации](../../Documentation.md#условия-реализации).

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.DemoCampaign.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.DemoCampaign.cs:143` · Проекция кампании и диспетчер команд | Подключить проекцию и допустимые команды этапа |
| `src/DeepSpaceSaga.Engine/Scenario/DemoCampaignData.cs` | `src/DeepSpaceSaga.Engine/Scenario/DemoCampaignData.cs:7` · public sealed record AuroraRescueData(string BattleId, string OldShipId, string NewShipId, string CaptainI | Сохранить и проверить факты этапа при загрузке |
| `src/DeepSpaceSaga.Engine/SimulationEngine.RescueShuttle.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.RescueShuttle.cs:17` · Создание и расход запасов шаттла | Подтвердить личность героя |
| `src/DeepSpaceSaga.Engine/SimulationEngine.AuroraOpening.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.AuroraOpening.cs:6` · private AuroraOpeningSnapshot? BuildAuroraOpening() | Подтвердить личность героя |
| `src/DeepSpaceSaga.Engine/Content/ScenarioContent.cs` | Существующий файл | Загрузить каталог анкеты из данных, проверить сохранённый профиль, атомарно обновить героя и текущую реплику, дождаться записи продолжения. |
| `src/DeepSpaceSaga.Engine/Content/ScenarioResources.cs` | Существующий файл | Загрузить каталог анкеты из данных, проверить сохранённый профиль, атомарно обновить героя и текущую реплику, дождаться записи продолжения. |
| `src/DeepSpaceSaga.Engine/SimulationEngine.OpeningInvestigation.cs` | Существующий файл | Загрузить каталог анкеты из данных, проверить сохранённый профиль, атомарно обновить героя и текущую реплику, дождаться записи продолжения. |
| `src/DeepSpaceSaga.Engine/SimulationEngine.Lieutenant.cs` | Новый файл | Загрузить каталог анкеты из данных, проверить сохранённый профиль, атомарно обновить героя и текущую реплику, дождаться записи продолжения. |
| `src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.cs` | Существующий файл | Загрузить каталог анкеты из данных, проверить сохранённый профиль, атомарно обновить героя и текущую реплику, дождаться записи продолжения. |
| `tests/DeepSpaceSaga.Engine.Tests/Aurora/ChapterFlow.cs` | Существующий файл | Загрузить каталог анкеты из данных, проверить сохранённый профиль, атомарно обновить героя и текущую реплику, дождаться записи продолжения. |
| `tests/DeepSpaceSaga.Engine.Tests/Aurora/Ep0053Us0007Tk0003Tests.cs` | Новый файл по плану | Проверить AC-3 через ConfirmAcceptance |

## Public API after the change

Реализация контракта ConfirmLieutenantCommand через ExecuteDemoCampaign(DemoCampaignCommand command). Результат — DemoCampaignResponse и обновлённый снимок.

## Implementation steps

1. Проверить ввод, возраст по каталогу, портрет и фазу.
2. Записать отдельный ID В во все представления экипажа и сохранить отличную от А историю.
3. Принять ConfirmLieutenantCommand только на Ш2. Проверить ожидаемые версии и профиль из A13. Атомарно зафиксировать В и перейти к Ш3. Отдельно проверить одинаковые портреты и имена А и В, две параллельные отправки, сохранение до и после выбора.

## Out of scope

G2. Специализация меняет биографию без бонусов. Герой В не наследует навыки А. Границы записи определяет таблица Code context.

## Invariants

Миром владеет Engine, UI читает подтверждённое состояние. Сбой и повтор не дублируют событие, новый пакет проверяется до подмены сессии. См. DB/Documentation/01-Requirements/EngineRequirements.md:13, :44, :156.

## Tests

**AC-3** Пустые поля, возраст вне границ, неизвестный портрет и повторное создание отклонены. После загрузки совпадают личность, звание и специальность. Три профиля имеют одинаковые игровые параметры.

Проект `tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj`. Добавить одиночный тест `ConfirmAcceptance` для AC-3. Выполнить после истории в [подготовленном окружении с лимитом 300000 мс](../../Documentation.md#проверки-при-исполнении).

~~~powershell
Invoke-AuroraCheck tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj DeepSpaceSaga.Engine.Tests.Ep0053Us0007Tk0003Tests.ConfirmAcceptance 'src/DeepSpaceSaga.Engine/SimulationEngine.DemoCampaign.cs','src/DeepSpaceSaga.Engine/Scenario/DemoCampaignData.cs','src/DeepSpaceSaga.Engine/SimulationEngine.RescueShuttle.cs','src/DeepSpaceSaga.Engine/SimulationEngine.AuroraOpening.cs','tests/DeepSpaceSaga.Engine.Tests/Aurora/Ep0053Us0007Tk0003Tests.cs'
~~~

## Definition of Done

- Выполнены все шаги в пределах Code context и соблюдены инварианты.
- Подтверждён AC-3. Пустые поля, возраст вне границ, неизвестный портрет и повторное создание отклонены. После загрузки совпадают личность, звание и специальность. Три профиля имеют одинаковые игровые параметры.
- Проверки функциональности, сборки и формата выполнены на версии истории. Отдельно указать исходные сбои и проверки оператора.
- Фактический результат и оставшиеся ограничения записаны в Board.

## Self-containment check

Условия и контрольные значения — [в эпике](../../Documentation.md#условия-реализации). Порядок указан в [карте истории](../EP-0053-US-0007-lieutenant.md#approved-ticket-map). Результат проверяется по AC-3.

## Уточнение перед реализацией

Загрузить каталог анкеты из данных, проверить сохранённый профиль, атомарно обновить героя и текущую реплику, дождаться записи продолжения.

## Исполнение

Профиль и Ш3 меняются одной командой. Проверяются фаза, обе ревизии, словарь портретов и границы ввода. Повтор не пересоздаёт героя. Локальный адаптер ждёт записи слота. Параметры корабля от профессии не зависят.

Сборка Debug прошла. Формат C# проверен. Проверка истории US-0007 пройдена на 6487a7ff0128f677c1187dd804acaf10d4887553. Игра не запускалась.
