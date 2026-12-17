---
epic: EP-0053-aurora-chapter-one
story: EP-0053-US-0003-dialogue-editor
ticket: EP-0053-US-0003-TK-0001-project
title: "Открыть сценарий и создать сцену"
stage: implemented
approval_kind: workflow
layer: tooling
depends_on: [EP-0053-US-0002-TK-0004-render]
files_touched: 6
serves: [AC-1]
created: 2026-12-14T10:27:42Z
revision: 2
---

# Открыть сценарий и создать сцену

## Why

[Редактор диалогов сценария](../EP-0053-US-0003-dialogue-editor.md). Сценарист открывает пакет и меняет сцены через граф и инспектор. Он видит результат в предпросмотре, проверяет оба направления переходов и сохраняет диалог для игры.

## Decisions

D11 · «Редактор диалогов включи отдельной юзерстори.»

## Assumptions

A6. Локальное приложение для авторов по принятому макету. Многопользовательская работа вне объёма. См. [договорённости по реализации](../../Documentation.md#условия-реализации).

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `tools/DeepSpaceSaga.DialogueEditor/DialogueEditor.csproj` | Новый файл по плану | Открыть сценарий и создать сцену |
| `tools/DeepSpaceSaga.DialogueEditor/Program.cs` | Новый файл по плану | Открыть сценарий и создать сцену |
| `tools/DeepSpaceSaga.DialogueEditor/ScenarioWorkspace.cs` | Новый файл по плану | Открыть сценарий и создать сцену |
| `tools/DeepSpaceSaga.DialogueEditor.Tests/DeepSpaceSaga.DialogueEditor.Tests.csproj` | Новый файл по плану | Открыть сценарий и создать сцену |
| `src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj` | Существующий файл | Открыть внутренний штатный валидатор для отдельной сборки DialogueEditor без изменения публичного API Engine. |
| `tools/DeepSpaceSaga.DialogueEditor.Tests/Aurora/Ep0053Us0003Tk0001Tests.cs` | Новый файл по плану | Проверить AC-1 через ProjectAcceptance |

## Public API after the change

Внешний API не меняется.

## Implementation steps

1. Подготовить локальное приложение и выбор пакета.
2. Читать список сцен, героев, должностей, фонов и локалей, создавать сцену с начальным экраном и уникальным ID.
3. Создать парный проект проверок с явной ссылкой на инструмент.
4. Использовать .NET 8, локальный веб-интерфейс и доступ только к выбранному каталогу сценария.
5. Поднимать интерфейс только на loopback. Пять тестовых сцен собрать в изолированной фикстуре из правил US-0002. Подключить к инструменту штатный загрузчик пакета. Общие ресурсы открывать только для чтения, игровые слоты не открывать.

## Out of scope

A6. Локальное приложение для авторов по принятому макету. Многопользовательская работа вне объёма. Границы записи определяет таблица Code context.

## Invariants

Рабочая копия выбранного сценария изолирована от игровых сохранений. Сохранять связи, локализации и ссылки на ресурсы по DB/Documentation/01-Requirements/EngineRequirements.md:156.

## Tests

**AC-1** На тестовом пакете видны все пять сюжетных сцен, служебные диалоги отделены. Новая сцена появляется слева, отмена смены сохраняет ввод.

Проект `tools/DeepSpaceSaga.DialogueEditor.Tests/DeepSpaceSaga.DialogueEditor.Tests.csproj`. Добавить одиночный тест `ProjectAcceptance` для AC-1. Выполнить после истории в [подготовленном окружении с лимитом 300000 мс](../../Documentation.md#проверки-при-исполнении).

~~~powershell
Invoke-AuroraCheck tools/DeepSpaceSaga.DialogueEditor.Tests/DeepSpaceSaga.DialogueEditor.Tests.csproj DeepSpaceSaga.DialogueEditor.Tests.Ep0053Us0003Tk0001Tests.ProjectAcceptance 'tools/DeepSpaceSaga.DialogueEditor/Program.cs','tools/DeepSpaceSaga.DialogueEditor/ScenarioWorkspace.cs','tools/DeepSpaceSaga.DialogueEditor.Tests/Aurora/Ep0053Us0003Tk0001Tests.cs'
~~~

## Definition of Done

- Выполнены все шаги в пределах Code context и соблюдены инварианты.
- Подтверждён AC-1. На тестовом пакете видны все пять сюжетных сцен, служебные диалоги отделены. Новая сцена появляется слева, отмена смены сохраняет ввод.
- Проверки функциональности, сборки и формата выполнены на версии истории. Отдельно указать исходные сбои и проверки оператора.
- Фактический результат и оставшиеся ограничения записаны в Board.

## Self-containment check

Условия и контрольные значения — [в эпике](../../Documentation.md#условия-реализации). Порядок указан в [карте истории](../EP-0053-US-0003-dialogue-editor.md#approved-ticket-map). Результат проверяется по AC-1.

## Уточнение перед реализацией

Открыть внутренний штатный валидатор для отдельной сборки DialogueEditor без изменения публичного API Engine.

## Исполнение

Добавлены отдельные проекты инструмента и проверок. Каталоги выбираются аргументами запуска, доступ разрешён через 127.0.0.1 на порту 5183. Штатный загрузчик проверяет пакет, новые сцены добавляются в память. Служебные диалоги отделены.

Сборка Debug прошла. Формат C# проверен. Проверка истории US-0003 пройдена на 0882af9e262dce467d2f016175584ba190715a51. Игра не запускалась.
