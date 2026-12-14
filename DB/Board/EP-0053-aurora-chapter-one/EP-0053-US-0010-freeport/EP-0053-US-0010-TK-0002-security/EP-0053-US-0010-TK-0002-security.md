---
epic: EP-0053-aurora-chapter-one
story: EP-0053-US-0010-freeport
ticket: EP-0053-US-0010-TK-0002-security
title: "Записать четыре кадра оперативника"
stage: implemented
approval_kind: workflow
layer: content-data
depends_on: [EP-0053-US-0010-TK-0001-port]
files_touched: 5
serves: [AC-2]
created: 2026-12-14T10:27:42Z
revision: 2
---

# Записать четыре кадра оперативника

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
| `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Dialogues/security.json` | Новый файл по плану | Записать четыре кадра оперативника |
| `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Locale/Russian.json` | Вводится в US-0004-TK-0003 | Согласовать ключи и подстановки RU для этой истории |
| `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Locale/English.json` | Вводится в US-0004-TK-0003 | Согласовать ключи и подстановки EN для этой истории |
| `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/ScenarioContent.json` | Вводится в US-0004-TK-0002 | Объявить только ресурсы и привязки текущего этапа v2 |
| `tests/DeepSpaceSaga.Client.Tests/Aurora/Ep0053Us0010Tk0002Tests.cs` | Новый файл по плану | Проверить AC-2 через SecurityAcceptance |

## Public API after the change

Пакет aurora v2. Dialogues/security.json, Locale/Russian.json, Locale/English.json, ScenarioContent.json. Ссылки и словари проверяет загрузчик пакета.

## Implementation steps

1. Оформить О1–О4, связать с местной фракцией, историей корабля поколений и причиной аварии по следам бортового журнала.
2. Сохранить варианты ответа.
3. Дать в О3 доступ к архиву из раскадровки в пределах того же экрана. Прямо объяснить происхождение базы, орбиту, эвакуацию и две человеческие стороны.

## Out of scope

A3, G2. Судьба других членов команды остаётся открытой. Границы записи определяет таблица Code context.

## Invariants

Миром владеет Engine, UI читает подтверждённое состояние. Сбой и повтор не дублируют событие, новый пакет проверяется до подмены сессии. См. DB/Documentation/01-Requirements/EngineRequirements.md:13, :44, :156.

## Tests

**AC-2** Первое раскрытие происходит в О2. После О4 понятны обе мотивации поиска, назначение двух сканеров и возможность выбора магазина или заказов.

Проект `tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj`. Добавить одиночный тест `SecurityAcceptance` для AC-2. Выполнить после истории в [подготовленном окружении с лимитом 300000 мс](../../Documentation.md#проверки-при-исполнении).

~~~powershell
Invoke-AuroraCheck tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj DeepSpaceSaga.Client.Tests.Ep0053Us0010Tk0002Tests.SecurityAcceptance 'tests/DeepSpaceSaga.Client.Tests/Aurora/Ep0053Us0010Tk0002Tests.cs'
~~~

## Definition of Done

- Выполнены все шаги в пределах Code context и соблюдены инварианты.
- Подтверждён AC-2. Первое раскрытие происходит в О2. После О4 понятны обе мотивации поиска, назначение двух сканеров и возможность выбора магазина или заказов.
- Проверки функциональности, сборки и формата выполнены на версии истории. Отдельно указать исходные сбои и проверки оператора.
- Фактический результат и оставшиеся ограничения записаны в Board.

## Self-containment check

Условия и контрольные значения — [в эпике](../../Documentation.md#условия-реализации). Порядок указан в [карте истории](../EP-0053-US-0010-freeport.md#approved-ticket-map). Результат проверяется по AC-2.

## Исполнение

Четыре двуязычных кадра. Разоблачение по журналу на О2, архив на О3, обе цели и различие приборов на О4.

Сборка Debug прошла. Формат C# проверен. Проверка истории US-0010 пройдена на e3e7c5a47554984e73e057d87a96858989ece407. Игра не запускалась.
