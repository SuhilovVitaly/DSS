---
epic: EP-0053-aurora-chapter-one
story: EP-0053-US-0003-dialogue-editor
ticket: EP-0053-US-0003-TK-0003-inspector
title: "Настроить реплику и ответы"
stage: implemented
approval_kind: workflow
layer: tooling
depends_on: [EP-0053-US-0003-TK-0002-graph]
files_touched: 8
serves: [AC-3]
created: 2026-12-14T10:27:42Z
revision: 2
---

# Настроить реплику и ответы

## Why

[Редактор диалогов сценария](../EP-0053-US-0003-dialogue-editor.md). Сценарист открывает пакет и меняет сцены через граф и инспектор. Он видит результат в предпросмотре, проверяет оба направления переходов и сохраняет диалог для игры.

## Decisions

D11 · «Редактор диалогов включи отдельной юзерстори.»

## Assumptions

A6. Локальное приложение для авторов по принятому макету. Многопользовательская работа вне объёма. См. [договорённости по реализации](../../Documentation.md#условия-реализации).

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `tools/DeepSpaceSaga.DialogueEditor/Program.cs` | Вводится в US-0003-TK-0001 | Настроить реплику и ответы |
| `tools/DeepSpaceSaga.DialogueEditor/FrameInspector.cs` | Новый файл по плану | Настроить реплику и ответы |
| `tools/DeepSpaceSaga.DialogueEditor/Inspector.html` | Новый файл по плану | Настроить реплику и ответы |
| `tools/DeepSpaceSaga.DialogueEditor/ScenarioWorkspace.cs` | Вводится в US-0003-TK-0001 | Настроить реплику и ответы |
| `tools/DeepSpaceSaga.DialogueEditor/DialogueGraph.cs` | Существующий файл | Встроить инспектор в существующую страницу и связать его с общей историей отмены и проверкой внешних ссылок. |
| `tools/DeepSpaceSaga.DialogueEditor/GraphCanvas.cs` | Существующий файл | Встроить инспектор в существующую страницу и связать его с общей историей отмены и проверкой внешних ссылок. |
| `tools/DeepSpaceSaga.DialogueEditor/GraphView.html` | Существующий файл | Встроить инспектор в существующую страницу и связать его с общей историей отмены и проверкой внешних ссылок. |
| `tools/DeepSpaceSaga.DialogueEditor.Tests/Aurora/Ep0053Us0003Tk0003Tests.cs` | Новый файл по плану | Проверить AC-3 через InspectorAcceptance |

## Public API after the change

Внешний API не меняется.

## Implementation steps

1. В правой панели переключать имя и должность, выбирать доступный фон, редактировать RU и EN, добавлять, сортировать и удалять ответы и цель каждого.
2. Сохранять ключ выбора при правке текста. Предупреждать до удаления ответа, на который ссылается сюжет. Не разрешать экспорт при потере внешней ссылки.

## Out of scope

A6. Локальное приложение для авторов по принятому макету. Многопользовательская работа вне объёма. Границы записи определяет таблица Code context.

## Invariants

Рабочая копия выбранного сценария изолирована от игровых сохранений. Сохранять связи, локализации и ссылки на ресурсы по DB/Documentation/01-Requirements/EngineRequirements.md:156.

## Tests

**AC-3** Смена роли на персонажа убирает прежнюю привязку, правка текста ответа сразу меняет подпись дуги, порядок сохраняется.

Проект `tools/DeepSpaceSaga.DialogueEditor.Tests/DeepSpaceSaga.DialogueEditor.Tests.csproj`. Добавить одиночный тест `InspectorAcceptance` для AC-3. Выполнить после истории в [подготовленном окружении с лимитом 300000 мс](../../Documentation.md#проверки-при-исполнении).

~~~powershell
Invoke-AuroraCheck tools/DeepSpaceSaga.DialogueEditor.Tests/DeepSpaceSaga.DialogueEditor.Tests.csproj DeepSpaceSaga.DialogueEditor.Tests.Ep0053Us0003Tk0003Tests.InspectorAcceptance 'tools/DeepSpaceSaga.DialogueEditor/Program.cs','tools/DeepSpaceSaga.DialogueEditor/FrameInspector.cs','tools/DeepSpaceSaga.DialogueEditor/ScenarioWorkspace.cs','tools/DeepSpaceSaga.DialogueEditor.Tests/Aurora/Ep0053Us0003Tk0003Tests.cs'
~~~

## Definition of Done

- Выполнены все шаги в пределах Code context и соблюдены инварианты.
- Подтверждён AC-3. Смена роли на персонажа убирает прежнюю привязку, правка текста ответа сразу меняет подпись дуги, порядок сохраняется.
- Проверки функциональности, сборки и формата выполнены на версии истории. Отдельно указать исходные сбои и проверки оператора.
- Фактический результат и оставшиеся ограничения записаны в Board.

## Self-containment check

Условия и контрольные значения — [в эпике](../../Documentation.md#условия-реализации). Порядок указан в [карте истории](../EP-0053-US-0003-dialogue-editor.md#approved-ticket-map). Результат проверяется по AC-3.

## Уточнение перед реализацией

Встроить инспектор в существующую страницу и связать его с общей историей отмены и проверкой внешних ссылок.

## Исполнение

Инспектор правит RU и EN независимо, сохраняет идентификаторы и порядок ответов. Исходная привязка заменяется атомарно. Сюжетные команды отмечены, удаление запрашивает подтверждение.

Сборка Debug прошла. Формат C# проверен. Проверка истории US-0003 пройдена на 0882af9e262dce467d2f016175584ba190715a51. Игра не запускалась.
