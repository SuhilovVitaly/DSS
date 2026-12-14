---
epic: EP-0053-aurora-chapter-one
story: EP-0053-US-0018-base
ticket: EP-0053-US-0018-TK-0005-profile-error
title: "Унифицировать отказ при неверном формате профиля"
stage: implemented
approval_kind: workflow
layer: content-data
depends_on: [EP-0053-US-0018-TK-0004-show]
files_touched: 2
serves: [AC-1]
created: 2026-12-14T13:04:22Z
revision: 1
---

# Унифицировать отказ при неверном формате профиля

## Why

Загрузчик отклонил чужую схему через JsonException. Контракт проверки пакета требует ScenarioException.

## Decisions

D7 · «задания должны быть общие, зависят от обвеса корабля.»

D9 · «Свободная платформа под сканер - да.»

## Assumptions

A9. Достаточно одной готовой машины с пилотом, вторая опциональна. Боевой путь не обязателен для финала. См. [договорённости по реализации](../../Documentation.md#условия-реализации).

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/Content/AuroraJobsCatalog.cs` | Существующий файл | Унифицировать отказ при неверном формате профиля |
| `tests/DeepSpaceSaga.Client.Tests/Aurora/Ep0053Us0018Tk0001Tests.cs` | Существующий файл | Унифицировать отказ при неверном формате профиля |

## Public API after the change

Публичный контракт без изменений.

## Implementation steps

1. Исправить источник данных.
2. Проверить повторным прогоном истории.

## Out of scope

A9. Достаточно одной готовой машины с пилотом, вторая опциональна. Боевой путь не обязателен для финала. Границы записи определяет таблица Code context.

## Invariants

Миром владеет Engine, UI читает подтверждённое состояние. Сбой и повтор не дублируют событие, новый пакет проверяется до подмены сессии. См. DB/Documentation/01-Requirements/EngineRequirements.md:13, :44, :156.

## Tests

**AC-1** Цель связана с поясом и недоступна для торговли. Некорректная ссылка на базу отвергнута при загрузке.

Проект `tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj`. Добавить одиночный тест `TargetAcceptance` для AC-1. Выполнить после истории в [подготовленном окружении с лимитом 300000 мс](../../Documentation.md#проверки-при-исполнении).

~~~powershell
Invoke-AuroraCheck tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj DeepSpaceSaga.Client.Tests.Ep0053Us0018Tk0001Tests.TargetAcceptance 'tests/DeepSpaceSaga.Client.Tests/Aurora/Ep0053Us0018Tk0001Tests.cs'
~~~

## Definition of Done

- Выполнены все шаги в пределах Code context и соблюдены инварианты.
- Подтверждён AC-1. Цель связана с поясом и недоступна для торговли. Некорректная ссылка на базу отвергнута при загрузке.
- Проверки функциональности, сборки и формата выполнены на версии истории. Отдельно указать исходные сбои и проверки оператора.
- Фактический результат и оставшиеся ограничения записаны в Board.

## Self-containment check

Условия и контрольные значения — [в эпике](../../Documentation.md#условия-реализации). Порядок указан в [карте истории](../EP-0053-US-0018-base.md#approved-ticket-map). Результат проверяется по AC-1.

## Исполнение

Ошибка схемы профиля теперь передаётся как ошибка сценария с исходным исключением.

Сборка Debug прошла. Формат C# проверен. Проверка истории US-0018 пройдена на 97ac4e56826e7d1cf675312d79e11ceaa4ab2192. Игра не запускалась.
