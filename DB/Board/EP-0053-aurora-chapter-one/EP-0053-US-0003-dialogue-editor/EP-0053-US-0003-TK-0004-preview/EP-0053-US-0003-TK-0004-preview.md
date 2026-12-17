---
epic: EP-0053-aurora-chapter-one
story: EP-0053-US-0003-dialogue-editor
ticket: EP-0053-US-0003-TK-0004-preview
title: "Проиграть диалог в редакторе"
stage: implemented
approval_kind: workflow
layer: tooling
depends_on: [EP-0053-US-0003-TK-0003-inspector]
files_touched: 8
serves: [AC-4]
created: 2026-12-14T10:27:42Z
revision: 2
---

# Проиграть диалог в редакторе

## Why

[Редактор диалогов сценария](../EP-0053-US-0003-dialogue-editor.md). Сценарист открывает пакет и меняет сцены через граф и инспектор. Он видит результат в предпросмотре, проверяет оба направления переходов и сохраняет диалог для игры.

## Decisions

D11 · «Редактор диалогов включи отдельной юзерстори.»

## Assumptions

A6. Локальное приложение для авторов по принятому макету. Многопользовательская работа вне объёма. См. [договорённости по реализации](../../Documentation.md#условия-реализации).

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `tools/DeepSpaceSaga.DialogueEditor/Program.cs` | Вводится в US-0003-TK-0001 | Проиграть диалог в редакторе |
| `tools/DeepSpaceSaga.DialogueEditor/ScenePreview.cs` | Новый файл по плану | Проиграть диалог в редакторе |
| `tools/DeepSpaceSaga.DialogueEditor/Preview.html` | Новый файл по плану | Проиграть диалог в редакторе |
| `tools/DeepSpaceSaga.DialogueEditor/FrameInspector.cs` | Вводится в US-0003-TK-0003 | Проиграть диалог в редакторе |
| `tools/DeepSpaceSaga.DialogueEditor/GraphCanvas.cs` | Существующий файл | Включить шаблон предпросмотра и штатный кодек W10 для упакованных кадров без запуска клиента. |
| `tools/DeepSpaceSaga.DialogueEditor/DialogueEditor.csproj` | Существующий файл | Включить шаблон предпросмотра и штатный кодек W10 для упакованных кадров без запуска клиента. |
| `tools/DeepSpaceSaga.DialogueEditor/Inspector.html` | Существующий файл | Включить шаблон предпросмотра и штатный кодек W10 для упакованных кадров без запуска клиента. |
| `tools/DeepSpaceSaga.DialogueEditor.Tests/Aurora/Ep0053Us0003Tk0004Tests.cs` | Новый файл по плану | Проверить AC-4 через PreviewAcceptance |

## Public API after the change

Внешний API не меняется.

## Implementation steps

1. Под графом показать фон, портрет, полное имя, текст и ответы.
2. Запускать просмотр от входа и выбранного узла с локальным примером носителя роли.
3. Сравнить с полной репликой инспектора на RU и EN, включая многострочный текст и одну и ту же роль с разными носителями. Прогон не применяет эффекты.

## Out of scope

A6. Локальное приложение для авторов по принятому макету. Многопользовательская работа вне объёма. Границы записи определяет таблица Code context.

## Invariants

Рабочая копия выбранного сценария изолирована от игровых сохранений. Сохранять связи, локализации и ссылки на ресурсы по DB/Documentation/01-Requirements/EngineRequirements.md:156.

## Tests

**AC-4** При 02→01→02 фон и полная реплика совпадают с инспектором. Прогон не меняет игровые слоты или исходный граф.

Проект `tools/DeepSpaceSaga.DialogueEditor.Tests/DeepSpaceSaga.DialogueEditor.Tests.csproj`. Добавить одиночный тест `PreviewAcceptance` для AC-4. Выполнить после истории в [подготовленном окружении с лимитом 300000 мс](../../Documentation.md#проверки-при-исполнении).

~~~powershell
Invoke-AuroraCheck tools/DeepSpaceSaga.DialogueEditor.Tests/DeepSpaceSaga.DialogueEditor.Tests.csproj DeepSpaceSaga.DialogueEditor.Tests.Ep0053Us0003Tk0004Tests.PreviewAcceptance 'tools/DeepSpaceSaga.DialogueEditor/Program.cs','tools/DeepSpaceSaga.DialogueEditor/ScenePreview.cs','tools/DeepSpaceSaga.DialogueEditor/FrameInspector.cs','tools/DeepSpaceSaga.DialogueEditor.Tests/Aurora/Ep0053Us0003Tk0004Tests.cs'
~~~

## Definition of Done

- Выполнены все шаги в пределах Code context и соблюдены инварианты.
- Подтверждён AC-4. При 02→01→02 фон и полная реплика совпадают с инспектором. Прогон не меняет игровые слоты или исходный граф.
- Проверки функциональности, сборки и формата выполнены на версии истории. Отдельно указать исходные сбои и проверки оператора.
- Фактический результат и оставшиеся ограничения записаны в Board.

## Self-containment check

Условия и контрольные значения — [в эпике](../../Documentation.md#условия-реализации). Порядок указан в [карте истории](../EP-0053-US-0003-dialogue-editor.md#approved-ticket-map). Результат проверяется по AC-4.

## Уточнение перед реализацией

Включить шаблон предпросмотра и штатный кодек W10 для упакованных кадров без запуска клиента.

## Исполнение

Предпросмотр читает текущий граф, словари и разрешённые изображения. Переход и локальная замена носителя роли не меняют документ и не вызывают игровых эффектов.

Сборка Debug прошла. Формат C# проверен. Проверка истории US-0003 пройдена на 0882af9e262dce467d2f016175584ba190715a51. Игра не запускалась.
