---
epic: EP-0053-aurora-chapter-one
story: EP-0053-US-0010-freeport
ticket: EP-0053-US-0010-TK-0005-briefing
title: "Привязать разговор к первой успешной стыковке"
stage: implemented
approval_kind: workflow
layer: content-data
depends_on: [EP-0053-US-0010-TK-0003-office]
files_touched: 7
serves: [AC-5]
created: 2026-12-14T10:51:03Z
revision: 1
---

# Привязать разговор к первой успешной стыковке

## Why

[Стыковка и разговор с оперативником](../EP-0053-US-0010-freeport.md). Герой попадает на независимую «Аврору» и узнаёт, кто уничтожил корабль. Он понимает историю системы и получает ближайшую цель — заработать на корабль со сканером обломков.

## Decisions

D3 · «Игрок узнает об этом только на "Авроре" от особиста»

D6 · «Аврора самостоятельная станция, фрипорт. Другими словами фракция "Аврора"»

D11 · «Редактор диалогов включи отдельной юзерстори.»

## Assumptions

A3, G2. Судьба других членов команды остаётся открытой. См. [договорённости по реализации](../../Documentation.md#условия-реализации).

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Story/opening.json` | Вводится в US-0004-TK-0005 | Привязать разговор к первой успешной стыковке |
| `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/ScenarioContent.json` | Вводится в US-0004-TK-0002 | Объявить только ресурсы и привязки текущего этапа v2 |
| `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Dialogues/security.json` | Вводится в US-0010-TK-0002 | Привязать разговор к первой успешной стыковке |
| `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Dialogues/freeport.json` | Новый файл | Отдельная повторяемая сцена запроса порта с локализованным подтверждением и отказом. |
| `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Locale/Russian.json` | Существующий файл | Отдельная повторяемая сцена запроса порта с локализованным подтверждением и отказом. |
| `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Locale/English.json` | Существующий файл | Отдельная повторяемая сцена запроса порта с локализованным подтверждением и отказом. |
| `tests/DeepSpaceSaga.Client.Tests/Aurora/Ep0053Us0010Tk0005Tests.cs` | Новый файл по плану | Проверить AC-5 через BriefingAcceptance |

## Public API after the change

В Story/opening.json закрепить событие docked для SPC-0002 и конечные choiceId orders и shop. Сохранять выбранное направление после закрытия.

## Implementation steps

1. Связать событие подтверждённой стыковки и завершение штатного диалога порта с однократным запуском security. Развести отказ, повтор визита и восстановление О2.
2. Передать из О4 намерение открыть доску либо магазин. В этой истории проверить выбор раздела и состояние пустой витрины. Наполнение проверяют US-0011 и US-0014.

## Out of scope

A3, G2. Судьба других членов команды остаётся открытой. Границы записи определяет таблица Code context.

## Invariants

Миром владеет Engine, UI читает подтверждённое состояние. Сбой и повтор не дублируют событие, новый пакет проверяется до подмены сессии. См. DB/Documentation/01-Requirements/EngineRequirements.md:13, :44, :156.

## Tests

**AC-5** В пакете v2 отказ в стыковке оставляет прежнюю цель. После оплаты или допустимого расчёта открывается О1, оба выхода О4 фиксируют выбранный раздел.

Проект `tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj`. Добавить одиночный тест `BriefingAcceptance` для AC-5. Выполнить после истории в [подготовленном окружении с лимитом 300000 мс](../../Documentation.md#проверки-при-исполнении).

~~~powershell
Invoke-AuroraCheck tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj DeepSpaceSaga.Client.Tests.Ep0053Us0010Tk0005Tests.BriefingAcceptance 'tests/DeepSpaceSaga.Client.Tests/Aurora/Ep0053Us0010Tk0005Tests.cs'
~~~

## Definition of Done

- Выполнены все шаги в пределах Code context и соблюдены инварианты.
- Подтверждён AC-5. В пакете v2 отказ в стыковке оставляет прежнюю цель. После оплаты или допустимого расчёта открывается О1, оба выхода О4 фиксируют выбранный раздел.
- Проверки функциональности, сборки и формата выполнены на версии истории. Отдельно указать исходные сбои и проверки оператора.
- Фактический результат и оставшиеся ограничения записаны в Board.

## Self-containment check

Условия и контрольные значения — [в эпике](../../Documentation.md#условия-реализации). Порядок указан в [карте истории](../EP-0053-US-0010-freeport.md#approved-ticket-map). Результат проверяется по AC-5.

## Уточнение перед реализацией

Отдельная повторяемая сцена запроса порта с локализованным подтверждением и отказом.

## Исполнение

Диалог порта принимает явный отказ или проводит штатный расчёт и стыковку. Граф задаёт разовую беседу и оба раздела.

Сборка Debug прошла. Формат C# проверен. Проверка истории US-0010 пройдена на e3e7c5a47554984e73e057d87a96858989ece407. Игра не запускалась.
