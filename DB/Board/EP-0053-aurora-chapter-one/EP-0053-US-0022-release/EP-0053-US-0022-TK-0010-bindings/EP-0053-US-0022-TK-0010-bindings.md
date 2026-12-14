---
epic: EP-0053-aurora-chapter-one
story: EP-0053-US-0022-release
ticket: EP-0053-US-0022-TK-0010-bindings
title: "Защитить анкету и роли при экспорте"
stage: implemented
approval_kind: workflow
layer: client
depends_on: [EP-0053-US-0022-TK-0009-trips]
files_touched: 3
serves: [AC-3]
created: 2026-12-14T13:34:13Z
revision: 1
---

# Защитить анкету и роли при экспорте

## Why

Ревью выявило достижимые графы с недоступным участником и обходом или повтором обязательного подтверждения.

## Decisions

D1 · «Теперь корабль игрока будет исследовательским кораблем Республиканского Флота. Его задача - сканирование пространства в системах Республики.»

D10 · «Установка сканера и путешествия до маяка республиканского корабля»

D11 · «Редактор диалогов включи отдельной юзерстори.»

## Assumptions

G2, G3. Автоматические проверки и осмотр владельцем фиксируются раздельно. См. [договорённости по реализации](../../Documentation.md#условия-реализации).

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/Content/ScenarioResources.cs` | Существующий файл | Защитить анкету и роли при экспорте |
| `tools/DeepSpaceSaga.DialogueEditor.Tests/Aurora/Ep0053Us0022ExportTests.cs` | Существующий файл | Защитить анкету и роли при экспорте |
| `tests/DeepSpaceSaga.Client.Tests/Aurora/Ep0053Us0022Tk0003Tests.cs` | Существующий файл | Защитить анкету и роли при экспорте |

## Public API after the change

Публичный контракт без изменений.

## Implementation steps

1. Валидировать привязки сцены при загрузке.
2. Проверить атомарный отказ редактора и повторное открытие.

## Out of scope

G2, G3. Автоматические проверки и осмотр владельцем фиксируются раздельно. Границы записи определяет таблица Code context.

## Invariants

Миром владеет Engine, UI читает подтверждённое состояние. Сбой и повтор не дублируют событие, новый пакет проверяется до подмены сессии. См. DB/Documentation/01-Requirements/EngineRequirements.md:13, :44, :156.

## Tests

**AC-3** В рабочем комплекте доступны две кампании, в публичном только Demo без обеих Aurora, редактора и каталога next. Загрузчик читает экспорт редактора, кадр совпадает с предпросмотром.

Проект `tools/DeepSpaceSaga.DialogueEditor.Tests/DeepSpaceSaga.DialogueEditor.Tests.csproj`. Добавить одиночный тест `ChapterPreviewSurvivesExport` для AC-3. Выполнить после истории в [подготовленном окружении с лимитом 300000 мс](../../Documentation.md#проверки-при-исполнении).

~~~powershell
Invoke-AuroraCheck tools/DeepSpaceSaga.DialogueEditor.Tests/DeepSpaceSaga.DialogueEditor.Tests.csproj DeepSpaceSaga.DialogueEditor.Tests.Ep0053Us0022ExportTests.ChapterPreviewSurvivesExport 'src/DeepSpaceSaga.Engine/Content/ScenarioResources.cs','tools/DeepSpaceSaga.DialogueEditor.Tests/Aurora/Ep0053Us0022ExportTests.cs'
~~~

## Definition of Done

- Выполнены все шаги в пределах Code context и соблюдены инварианты.
- Подтверждён AC-3. В рабочем комплекте доступны две кампании, в публичном только Demo без обеих Aurora, редактора и каталога next. Загрузчик читает экспорт редактора, кадр совпадает с предпросмотром.
- Проверки функциональности, сборки и формата выполнены на версии истории. Отдельно указать исходные сбои и проверки оператора.
- Фактический результат и оставшиеся ограничения записаны в Board.

## Self-containment check

Условия и контрольные значения — [в эпике](../../Documentation.md#условия-реализации). Порядок указан в [карте истории](../EP-0053-US-0022-release.md#approved-ticket-map). Результат проверяется по AC-3.

## Исполнение

Загрузчик отвергает повтор анкеты, удаление подтверждения, неподходящие роли и ложный выход из основной сцены. Экспорт проверяет три повреждённых варианта до записи.

Сборка Debug прошла. Формат C# проверен. Проверка истории US-0022 пройдена на 183cee66e311aa5a824edc2e2460889a30878618. Игра не запускалась.
