---
epic: EP-0053-aurora-chapter-one
story: EP-0053-US-0021-debug
ticket: EP-0053-US-0021-TK-0001-recipes
title: "Описать точки главы"
stage: implemented
approval_kind: workflow
layer: content-data
depends_on: [EP-0053-US-0021-TK-0004-schema]
files_touched: 5
serves: [AC-1]
created: 2026-12-14T10:27:42Z
revision: 2
---

# Описать точки главы

## Why

[Контрольные точки обновлённой главы](../EP-0053-US-0021-debug.md). Сценарист перескакивает через бой и проверяет отдельные события главы. Обычное прохождение остаётся доступным в своём слоте.

## Decisions

D2 · «Противник не выходит на связь несмотря на попытки капитана связаться с ним.»

D3 · «Игрок узнает об этом только на "Авроре" от особиста»

D10 · «Установка сканера и путешествия до маяка республиканского корабля»

## Assumptions

A10. Обновить семантику новых точек только для v2. Старая нумерация относится к v1. См. [договорённости по реализации](../../Documentation.md#условия-реализации).

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/DebugPoints/points.json` | Новый файл по плану | Описать точки главы |
| `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Locale/Russian.json` | Вводится в US-0004-TK-0003 | Согласовать ключи и подстановки RU для этой истории |
| `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Locale/English.json` | Вводится в US-0004-TK-0003 | Согласовать ключи и подстановки EN для этой истории |
| `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/ScenarioContent.json` | Вводится в US-0004-TK-0002 | Объявить только ресурсы и привязки текущего этапа v2 |
| `tests/DeepSpaceSaga.Client.Tests/Aurora/Ep0053Us0021Tk0001Tests.cs` | Новый файл по плану | Проверить AC-1 через RecipesAcceptance |

## Public API after the change

Пакет aurora v2. DebugPoints/points.json, Locale/Russian.json, Locale/English.json, ScenarioContent.json. Ссылки и словари проверяет загрузчик пакета.

## Implementation steps

1. Описать 11 состояний от первой победы до обнаружения поля с фиксированным seed и достижимыми целями.
2. Подключить debugPoints в ScenarioContent.json. Точные состояния и переходы заданы в разделе «Контрольные точки v2». Для ранних стадий не использовать названия со спойлерами.

## Out of scope

A10. Обновить семантику новых точек только для v2. Старая нумерация относится к v1. Границы записи определяет таблица Code context.

## Invariants

Миром владеет Engine, UI читает подтверждённое состояние. Сбой и повтор не дублируют событие, новый пакет проверяется до подмены сессии. См. DB/Documentation/01-Requirements/EngineRequirements.md:13, :44, :156.

## Tests

**AC-1** В каталоге v2 ровно 11 пронумерованных этапов без старого доклада. Первый next в начальном бою даёт ровно одну пленную. При открытом диалоге переход отклонён.

Проект `tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj`. Добавить одиночный тест `RecipesAcceptance` для AC-1. Выполнить после истории в [подготовленном окружении с лимитом 300000 мс](../../Documentation.md#проверки-при-исполнении).

~~~powershell
Invoke-AuroraCheck tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj DeepSpaceSaga.Client.Tests.Ep0053Us0021Tk0001Tests.RecipesAcceptance 'tests/DeepSpaceSaga.Client.Tests/Aurora/Ep0053Us0021Tk0001Tests.cs'
~~~

## Definition of Done

- Выполнены все шаги в пределах Code context и соблюдены инварианты.
- Подтверждён AC-1. В каталоге v2 ровно 11 пронумерованных этапов без старого доклада. Первый next в начальном бою даёт ровно одну пленную. При открытом диалоге переход отклонён.
- Проверки функциональности, сборки и формата выполнены на версии истории. Отдельно указать исходные сбои и проверки оператора.
- Фактический результат и оставшиеся ограничения записаны в Board.

## Self-containment check

Условия и контрольные значения — [в эпике](../../Documentation.md#условия-реализации). Порядок указан в [карте истории](../EP-0053-US-0021-debug.md#approved-ticket-map). Результат проверяется по AC-1.

## Исполнение

Пакет главы содержит 11 локализованных точек с seed 53. Вступление и свободная игра различаются по фактам, старый доклад исключён.

Сборка Debug прошла. Формат C# проверен. Проверка истории US-0021 пройдена на aca9b13464f436865f2a175a517c22e3725ab0bb. Игра не запускалась.
