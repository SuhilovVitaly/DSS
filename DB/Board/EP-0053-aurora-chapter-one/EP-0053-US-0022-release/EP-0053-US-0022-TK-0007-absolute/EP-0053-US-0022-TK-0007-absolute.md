---
epic: EP-0053-aurora-chapter-one
story: EP-0053-US-0022-release
ticket: EP-0053-US-0022-TK-0007-absolute
title: "Нормализовать пути обоих каталогов Release"
stage: implemented
approval_kind: workflow
layer: client
depends_on: [EP-0053-US-0022-TK-0006-compare]
files_touched: 2
serves: [AC-3]
created: 2026-12-14T13:30:54Z
revision: 1
---

# Нормализовать пути обоих каталогов Release

## Why

Форматы разделителей в исходном абсолютном пути и результате Path.GetFullPath различны на Windows.

## Decisions

D1 · «Теперь корабль игрока будет исследовательским кораблем Республиканского Флота. Его задача - сканирование пространства в системах Республики.»

D10 · «Установка сканера и путешествия до маяка республиканского корабля»

D11 · «Редактор диалогов включи отдельной юзерстори.»

## Assumptions

G2, G3. Автоматические проверки и осмотр владельцем фиксируются раздельно. См. [договорённости по реализации](../../Documentation.md#условия-реализации).

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `tests/DeepSpaceSaga.Client.Tests/Aurora/Ep0053Us0022Tk0005Tests.cs` | Существующий файл | Нормализовать пути обоих каталогов Release |
| `tests/DeepSpaceSaga.Client.Tests/Aurora/Ep0053Us0022Tk0003Tests.cs` | Существующий файл | Нормализовать пути обоих каталогов Release |

## Public API after the change

Публичный контракт без изменений.

## Implementation steps

1. Исправить источник данных.
2. Проверить повторным прогоном истории.

## Out of scope

G2, G3. Автоматические проверки и осмотр владельцем фиксируются раздельно. Границы записи определяет таблица Code context.

## Invariants

Миром владеет Engine, UI читает подтверждённое состояние. Сбой и повтор не дублируют событие, новый пакет проверяется до подмены сессии. См. DB/Documentation/01-Requirements/EngineRequirements.md:13, :44, :156.

## Tests

**AC-3** В рабочем комплекте доступны две кампании, в публичном только Demo без обеих Aurora, редактора и каталога next. Загрузчик читает экспорт редактора, кадр совпадает с предпросмотром.

Проект `tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj`. Добавить одиночный тест `PackageAcceptance` для AC-3. Выполнить после истории в [подготовленном окружении с лимитом 300000 мс](../../Documentation.md#проверки-при-исполнении).

~~~powershell
Invoke-AuroraCheck tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj DeepSpaceSaga.Client.Tests.Ep0053Us0022Tk0003Tests.PackageAcceptance 'src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DialogueScreen.cs','src/DeepSpaceSaga.Client/PublicDemoProfile.cs','src/DeepSpaceSaga.Client/Program.cs','tests/DeepSpaceSaga.Client.Tests/Aurora/Ep0053Us0022Tk0003Tests.cs'
~~~

## Definition of Done

- Выполнены все шаги в пределах Code context и соблюдены инварианты.
- Подтверждён AC-3. В рабочем комплекте доступны две кампании, в публичном только Demo без обеих Aurora, редактора и каталога next. Загрузчик читает экспорт редактора, кадр совпадает с предпросмотром.
- Проверки функциональности, сборки и формата выполнены на версии истории. Отдельно указать исходные сбои и проверки оператора.
- Фактический результат и оставшиеся ограничения записаны в Board.

## Self-containment check

Условия и контрольные значения — [в эпике](../../Documentation.md#условия-реализации). Порядок указан в [карте истории](../EP-0053-US-0022-release.md#approved-ticket-map). Результат проверяется по AC-3.

## Исполнение

Пути обоих комплектов приведены к полному пути Windows перед проверкой профилей.

Сборка Debug прошла. Формат C# проверен. Проверка истории US-0022 пройдена на bc004e535d122dca4e2a99b245539e86fe1ad049. Игра не запускалась.
