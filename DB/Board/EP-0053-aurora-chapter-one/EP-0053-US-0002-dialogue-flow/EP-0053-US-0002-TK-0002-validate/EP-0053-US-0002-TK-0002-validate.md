---
epic: EP-0053-aurora-chapter-one
story: EP-0053-US-0002-dialogue-flow
ticket: EP-0053-US-0002-TK-0002-validate
title: "Проверить ссылки диалога"
stage: implemented
approval_kind: workflow
layer: engine
depends_on: [EP-0053-US-0002-TK-0001-frame]
files_touched: 5
serves: [AC-2]
created: 2026-12-14T10:27:42Z
revision: 2
---

# Проверить ссылки диалога

## Why

[Разговор с выбранным героем и возврат к реплике](../EP-0053-US-0002-dialogue-flow.md). Сценарист указывает конкретного героя либо должность. Игрок может уточнить вопрос и вернуться на прежний экран, сохранив говорящего, фон и уже сделанные выборы.

## Decisions

D11 · «Редактор диалогов включи отдельной юзерстори.»

## Assumptions

Возврат внутри беседы не откатывает состояние мира. См. [договорённости по реализации](../../Documentation.md#условия-реализации).

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/Content/DialogueDefinition.cs` | `src/DeepSpaceSaga.Engine/Content/DialogueDefinition.cs:15` · Форма узла и ответа | Проверить ссылки диалога |
| `src/DeepSpaceSaga.Engine/Content/DialogueContentLoader.cs` | `src/DeepSpaceSaga.Engine/Content/DialogueContentLoader.cs:9` · private static readonly JsonSerializerOptions Options = new() | Проверить ссылки диалога |
| `src/DeepSpaceSaga.Engine/Content/ScenarioContent.cs` | `src/DeepSpaceSaga.Engine/Content/ScenarioContent.cs:59` · Разрешение версии слота и проверка манифеста | Разрешить и валидировать поля и ссылки профиля |
| `src/DeepSpaceSaga.Engine/Content/StoryGraph.cs` | `src/DeepSpaceSaga.Engine/Content/StoryGraph.cs:46` · Допустимые события и операции сценария | Проверить ссылки диалога |
| `tests/DeepSpaceSaga.Engine.Tests/Aurora/Ep0053Us0002Tk0002Tests.cs` | Новый файл по плану | Проверить AC-2 через ValidateAcceptance |

## Public API after the change

Для узла v2 ровно одно из speakerId и speakerRole, один ключ фона portraitBackground и textKey. Ответ имеет choiceId, textKey и либо nextNodeId (включая предыдущий экран), либо явное завершение. Режим v1 сохраняется.

## Implementation steps

1. Проверить ссылки на узлы, ресурсы, переводы и говорящих.
2. Разрешить возврат по клику при достижимом выходе, исключить автоматические циклы и тупики.

## Out of scope

Возврат внутри беседы не откатывает состояние мира. Границы записи определяет таблица Code context.

## Invariants

Миром владеет Engine, UI читает подтверждённое состояние. Сбой и повтор не дублируют событие, новый пакет проверяется до подмены сессии. См. DB/Documentation/01-Requirements/EngineRequirements.md:13, :44, :156.

## Tests

**AC-2** Граф с обратной дугой и выходом принят. Ошибки содержат ID для неизвестной цели, двойной привязки, недостижимого узла и цикла без выхода.

Проект `tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj`. Добавить одиночный тест `ValidateAcceptance` для AC-2. Выполнить после истории в [подготовленном окружении с лимитом 300000 мс](../../Documentation.md#проверки-при-исполнении).

~~~powershell
Invoke-AuroraCheck tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj DeepSpaceSaga.Engine.Tests.Ep0053Us0002Tk0002Tests.ValidateAcceptance 'src/DeepSpaceSaga.Engine/Content/DialogueDefinition.cs','src/DeepSpaceSaga.Engine/Content/DialogueContentLoader.cs','src/DeepSpaceSaga.Engine/Content/ScenarioContent.cs','src/DeepSpaceSaga.Engine/Content/StoryGraph.cs','tests/DeepSpaceSaga.Engine.Tests/Aurora/Ep0053Us0002Tk0002Tests.cs'
~~~

## Definition of Done

- Выполнены все шаги в пределах Code context и соблюдены инварианты.
- Подтверждён AC-2. Граф с обратной дугой и выходом принят. Ошибки содержат ID для неизвестной цели, двойной привязки, недостижимого узла и цикла без выхода.
- Проверки функциональности, сборки и формата выполнены на версии истории. Отдельно указать исходные сбои и проверки оператора.
- Фактический результат и оставшиеся ограничения записаны в Board.

## Self-containment check

Условия и контрольные значения — [в эпике](../../Documentation.md#условия-реализации). Порядок указан в [карте истории](../EP-0053-US-0002-dialogue-flow.md#approved-ticket-map). Результат проверяется по AC-2.

## Исполнение

Проверены достижимость, единственная привязка и путь к выходу из каждого узла. У v2 переходы безусловны, эффекты и сюжетные команды разрешены на выходе. Ссылки на файлы и участников проверяет соседний TK-0005.

Сборка Debug прошла. Формат C# проверен. Проверка истории US-0002 пройдена на 20a1213ac6342c81b5f0a684a877bbe87fdf37d3. Игра не запускалась.
