---
epic: EP-0053-aurora-chapter-one
story: EP-0053-US-0002-dialogue-flow
ticket: EP-0053-US-0002-TK-0005-bindings
title: "Проверить ресурсы сцены и привязки участников"
stage: implemented
approval_kind: workflow
layer: engine
depends_on: [EP-0053-US-0002-TK-0002-validate]
files_touched: 5
serves: [AC-5]
created: 2026-12-14T10:51:03Z
revision: 1
---

# Проверить ресурсы сцены и привязки участников

## Why

[Разговор с выбранным героем и возврат к реплике](../EP-0053-US-0002-dialogue-flow.md). Сценарист указывает конкретного героя либо должность. Игрок может уточнить вопрос и вернуться на прежний экран, сохранив говорящего, фон и уже сделанные выборы.

## Decisions

D11 · «Редактор диалогов включи отдельной юзерстори.»

## Assumptions

Возврат внутри беседы не откатывает состояние мира. См. [договорённости по реализации](../../Documentation.md#условия-реализации).

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/Content/ScenarioResources.cs` | `src/DeepSpaceSaga.Engine/Content/ScenarioResources.cs:49` · Проверка ресурсов и словарей | Проверить ресурсы сцены и привязки участников |
| `src/DeepSpaceSaga.Engine/Content/ScenarioContent.cs` | `src/DeepSpaceSaga.Engine/Content/ScenarioContent.cs:59` · Разрешение версии слота и проверка манифеста | Разрешить и валидировать поля и ссылки профиля |
| `src/DeepSpaceSaga.Engine/Content/DialogueContentLoader.cs` | `src/DeepSpaceSaga.Engine/Content/DialogueContentLoader.cs:7` · internal static class DialogueContentLoader | Проверить ресурсы сцены и привязки участников |
| `src/DeepSpaceSaga.Engine/Dialogue/SimulationEngine.Dialogue.cs` | `src/DeepSpaceSaga.Engine/Dialogue/SimulationEngine.Dialogue.cs:189` · Применение команд диалога | Проверить ресурсы сцены и привязки участников |
| `tests/DeepSpaceSaga.Engine.Tests/Aurora/Ep0053Us0002Tk0005Tests.cs` | Новый файл по плану | Проверить AC-5 через BindingsAcceptance |

## Public API after the change

Без изменения внешнего API.

## Implementation steps

1. Валидировать ссылки в обеих локалях и PNG, включая упакованные портреты. Для роли с меняющимся составом проверять объявленный источник при чтении, единственного доступного участника при входе.
2. Отклонять отсутствующий или неоднозначный источник до публикации нового кадра. Для Ш1 и Ш2 допустить явную нейтральную заглушку до выбора В.
3. Сравнить ошибки загрузчика и входа на фиксированных примерах, включая старый диалог без новых полей.

## Out of scope

Возврат внутри беседы не откатывает состояние мира. Границы записи определяет таблица Code context.

## Invariants

Миром владеет Engine, UI читает подтверждённое состояние. Сбой и повтор не дублируют событие, новый пакет проверяется до подмены сессии. См. DB/Documentation/01-Requirements/EngineRequirements.md:13, :44, :156.

## Tests

**AC-5** Пакет с отсутствующим фоном, переводом, героем или незанятой ролью выдаёт ошибку с ID сцены и кадра. Валидная динамическая роль разрешается при входе.

Проект `tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj`. Добавить одиночный тест `BindingsAcceptance` для AC-5. Выполнить после истории в [подготовленном окружении с лимитом 300000 мс](../../Documentation.md#проверки-при-исполнении).

~~~powershell
Invoke-AuroraCheck tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj DeepSpaceSaga.Engine.Tests.Ep0053Us0002Tk0005Tests.BindingsAcceptance 'src/DeepSpaceSaga.Engine/Content/ScenarioResources.cs','src/DeepSpaceSaga.Engine/Content/ScenarioContent.cs','src/DeepSpaceSaga.Engine/Content/DialogueContentLoader.cs','src/DeepSpaceSaga.Engine/Dialogue/SimulationEngine.Dialogue.cs','tests/DeepSpaceSaga.Engine.Tests/Aurora/Ep0053Us0002Tk0005Tests.cs'
~~~

## Definition of Done

- Выполнены все шаги в пределах Code context и соблюдены инварианты.
- Подтверждён AC-5. Пакет с отсутствующим фоном, переводом, героем или незанятой ролью выдаёт ошибку с ID сцены и кадра. Валидная динамическая роль разрешается при входе.
- Проверки функциональности, сборки и формата выполнены на версии истории. Отдельно указать исходные сбои и проверки оператора.
- Фактический результат и оставшиеся ограничения записаны в Board.

## Self-containment check

Условия и контрольные значения — [в эпике](../../Documentation.md#условия-реализации). Порядок указан в [карте истории](../EP-0053-US-0002-dialogue-flow.md#approved-ticket-map). Результат проверяется по AC-5.

## Исполнение

Пакет проверяет пары RU и EN, заголовки PNG, каталог упакованных портретов и источники участников. При входе динамическая роль требует одного носителя. Нейтральный портрет разрешён в wake и identity сцены shuttle.

Сборка Debug прошла. Формат C# проверен. Проверка истории US-0002 пройдена на 20a1213ac6342c81b5f0a684a877bbe87fdf37d3. Игра не запускалась.
