---
epic: EP-0053-aurora-chapter-one
story: EP-0053-US-0007-lieutenant
ticket: EP-0053-US-0007-TK-0001-identity
title: "Задать поля личного дела"
stage: implemented
approval_kind: workflow
layer: contracts
depends_on: [EP-0053-US-0006-TK-0004-result]
files_touched: 3
serves: [AC-1]
created: 2026-12-14T10:27:42Z
revision: 2
---

# Задать поля личного дела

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
| `src/DeepSpaceSaga.Contracts/DemoCampaign.cs` | `src/DeepSpaceSaga.Contracts/DemoCampaign.cs:14` · Снимок кампании | Задать поля личного дела |
| `src/DeepSpaceSaga.Contracts/LieutenantProfile.cs` | Новый файл по плану | Задать поля личного дела |
| `tests/DeepSpaceSaga.Contracts.Tests/Aurora/Ep0053Us0007Tk0001Tests.cs` | Новый файл по плану | Проверить AC-1 через IdentityAcceptance |

## Public API after the change

LieutenantProfile(firstName, lastName, age, portraitId, specialty), каталог выбора и подтверждённый профиль в DemoCampaignSnapshot. ConfirmLieutenantCommand(CommandId, ExpectedRevision, DialogueInstanceId, DialogueRevision, Profile) наследует DemoCampaignCommand. ID героя назначает Engine.

## Implementation steps

1. Описать идентичность В, имя, фамилию, возраст, портрет из каталога и выбор инженера, штурмана или координатора боевой группы.
2. Передавать допустимый диапазон возраста из данных.

## Out of scope

G2. Специализация меняет биографию без бонусов. Герой В не наследует навыки А. Границы записи определяет таблица Code context.

## Invariants

Миром владеет Engine, UI читает подтверждённое состояние. Сбой и повтор не дублируют событие, новый пакет проверяется до подмены сессии. См. DB/Documentation/01-Requirements/EngineRequirements.md:13, :44, :156.

## Tests

**AC-1** Три специализации проходят круг сериализации, пустой профиль отличим от подтверждённого.

Проект `tests/DeepSpaceSaga.Contracts.Tests/DeepSpaceSaga.Contracts.Tests.csproj`. Добавить одиночный тест `IdentityAcceptance` для AC-1. Выполнить после истории в [подготовленном окружении с лимитом 300000 мс](../../Documentation.md#проверки-при-исполнении).

~~~powershell
Invoke-AuroraCheck tests/DeepSpaceSaga.Contracts.Tests/DeepSpaceSaga.Contracts.Tests.csproj DeepSpaceSaga.Contracts.Tests.Ep0053Us0007Tk0001Tests.IdentityAcceptance 'src/DeepSpaceSaga.Contracts/DemoCampaign.cs','src/DeepSpaceSaga.Contracts/LieutenantProfile.cs','tests/DeepSpaceSaga.Contracts.Tests/Aurora/Ep0053Us0007Tk0001Tests.cs'
~~~

## Definition of Done

- Выполнены все шаги в пределах Code context и соблюдены инварианты.
- Подтверждён AC-1. Три специализации проходят круг сериализации, пустой профиль отличим от подтверждённого.
- Проверки функциональности, сборки и формата выполнены на версии истории. Отдельно указать исходные сбои и проверки оператора.
- Фактический результат и оставшиеся ограничения записаны в Board.

## Self-containment check

Условия и контрольные значения — [в эпике](../../Documentation.md#условия-реализации). Порядок указан в [карте истории](../EP-0053-US-0007-lieutenant.md#approved-ticket-map). Результат проверяется по AC-1.

## Исполнение

Опциональный профиль отделён от каталога доступных портретов и возрастных границ. Команда подтверждения несёт обе ревизии и экземпляр разговора. Три специальности не меняют параметры.

Сборка Debug прошла. Формат C# проверен. Проверка истории US-0007 пройдена на 6487a7ff0128f677c1187dd804acaf10d4887553. Игра не запускалась.
