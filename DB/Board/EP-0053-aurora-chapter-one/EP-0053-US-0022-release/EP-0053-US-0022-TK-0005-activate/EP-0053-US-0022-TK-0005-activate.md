---
epic: EP-0053-aurora-chapter-one
story: EP-0053-US-0022-release
ticket: EP-0053-US-0022-TK-0005-activate
title: "Включить проверенную главу в рабочем профиле"
stage: implemented
approval_kind: workflow
layer: content-data
depends_on: [EP-0053-US-0022-TK-0004-review]
files_touched: 3
serves: [AC-5]
created: 2026-12-14T10:51:03Z
revision: 1
---

# Включить проверенную главу в рабочем профиле

## Why

[Проверка главы от новой игры до обломков](../EP-0053-US-0022-release.md). Владелец проверяет обе языковые версии, альтернативы прохождения и продолжение после загрузки. Сценарист открывает сохранённый редактором диалог в поставляемом пакете.

## Decisions

D1 · «Теперь корабль игрока будет исследовательским кораблем Республиканского Флота. Его задача - сканирование пространства в системах Республики.»

D10 · «Установка сканера и путешествия до маяка республиканского корабля»

D11 · «Редактор диалогов включи отдельной юзерстори.»

## Assumptions

G2, G3. Автоматические проверки и осмотр владельцем фиксируются раздельно. См. [договорённости по реализации](../../Documentation.md#условия-реализации).

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/Settings.json` | `src/DeepSpaceSaga.Client/Settings.json:1` · { | Переключить только defaultScenario рабочего профиля |
| `tests/DeepSpaceSaga.Client.Tests/Aurora/AuroraPresentationPath.cs` | Существующий файл | Сверять стартовую иллюстрацию с выбранным пакетом. Атлас саботажа принадлежит прежнему прологу. |
| `tests/DeepSpaceSaga.Client.Tests/Aurora/Ep0053Us0022Tk0005Tests.cs` | Новый файл по плану | Проверить AC-5 через ActivateAcceptance |

## Public API after the change

Рабочее поле defaultScenario меняет путь. scenarioId остаётся aurora.

## Implementation steps

1. После сквозной проверки v2 установить рабочий defaultScenario в Scenarios/AuroraV2/scenario.json. Не редактировать Settings.Public.json.
2. Повторить на итоговой сборке проверки стартового пути, меню, продолжения обеих версий и раздельного состава рабочих и публичных файлов. При сбое не считать переключение принятым.

## Out of scope

G2, G3. Автоматические проверки и осмотр владельцем фиксируются раздельно. Границы записи определяет таблица Code context.

## Invariants

Миром владеет Engine, UI читает подтверждённое состояние. Сбой и повтор не дублируют событие, новый пакет проверяется до подмены сессии. См. DB/Documentation/01-Requirements/EngineRequirements.md:13, :44, :156.

## Tests

**AC-5** Новая игра и выбор Aurora по умолчанию открывают П1 версии 2. Старый слот открывает v1. Публичный профиль загружает только Demo.

Проект `tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj`. Добавить одиночный тест `ActivateAcceptance` для AC-5. Выполнить после истории в [подготовленном окружении с лимитом 300000 мс](../../Documentation.md#проверки-при-исполнении).

~~~powershell
Invoke-AuroraCheck tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj DeepSpaceSaga.Client.Tests.Ep0053Us0022Tk0005Tests.ActivateAcceptance 'tests/DeepSpaceSaga.Client.Tests/Aurora/Ep0053Us0022Tk0005Tests.cs'
~~~

## Definition of Done

- Выполнены все шаги в пределах Code context и соблюдены инварианты.
- Подтверждён AC-5. Новая игра и выбор Aurora по умолчанию открывают П1 версии 2. Старый слот открывает v1. Публичный профиль загружает только Demo.
- Проверки функциональности, сборки и формата выполнены на версии истории. Отдельно указать исходные сбои и проверки оператора.
- Фактический результат и оставшиеся ограничения записаны в Board.

## Self-containment check

Условия и контрольные значения — [в эпике](../../Documentation.md#условия-реализации). Порядок указан в [карте истории](../EP-0053-US-0022-release.md#approved-ticket-map). Результат проверяется по AC-5.

## Уточнение перед реализацией

Сверять стартовую иллюстрацию с выбранным пакетом. Атлас саботажа принадлежит прежнему прологу.

## Исполнение

Рабочий профиль открывает П1. Старт публичного профиля остался закреплён за Demo. Добавлена проверка штатного загрузчика на обеих поставках.

Сборка Debug прошла. Формат C# проверен. Проверка истории US-0022 пройдена на bc004e535d122dca4e2a99b245539e86fe1ad049. Игра не запускалась.
