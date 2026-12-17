---
epic: EP-0053-aurora-chapter-one
story: EP-0053-US-0015-trade-in
ticket: EP-0053-US-0015-TK-0006-route-profile
title: "Применить профиль шаттла при расчёте эвакуации"
stage: implemented
approval_kind: workflow
layer: engine
depends_on: [EP-0053-US-0015-TK-0005-confirm]
files_touched: 2
serves: [AC-3]
created: 2026-12-14T12:48:52Z
revision: 1
---

# Применить профиль шаттла при расчёте эвакуации

## Why

До эвакуации текущий борт ещё не содержит двигателя шаттла. В первом прогоне упали все четыре проверки Engine.

## Decisions

D8 · «Добавим интеракции - к игроку будут переодически приходить люди на "Авроре" с предложением куить шаттл»

D9 · «Свободная платформа под сканер - да.»

## Assumptions

A8. Первый контакт при первом возвращении после выполненного рейса, интервал последующих визитов задаёт контент. См. [договорённости по реализации](../../Documentation.md#условия-реализации).

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.AuroraRescue.cs` | Существующий файл | Применить профиль шаттла при расчёте эвакуации |
| `tests/DeepSpaceSaga.Engine.Tests/Aurora/Ep0053Us0015Tk0003Tests.cs` | Существующий файл | Применить профиль шаттла при расчёте эвакуации |

## Public API after the change

Публичный контракт без изменений.

## Implementation steps

1. Исправить источник данных.
2. Проверить повторным прогоном истории.

## Out of scope

A8. Первый контакт при первом возвращении после выполненного рейса, интервал последующих визитов задаёт контент. Границы записи определяет таблица Code context.

## Invariants

Миром владеет Engine, UI читает подтверждённое состояние. Сбой и повтор не дублируют событие, новый пакет проверяется до подмены сессии. См. DB/Documentation/01-Requirements/EngineRequirements.md:13, :44, :156.

## Tests

**AC-3** При нехватке одного токена, места или конфликте ревизии остаётся шаттл. При успехе один новый корабль, одна доплата, В и маяк сохранены, повтор без списания.

Проект `tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj`. Добавить одиночный тест `SwapAcceptance` для AC-3. Выполнить после истории в [подготовленном окружении с лимитом 300000 мс](../../Documentation.md#проверки-при-исполнении).

~~~powershell
Invoke-AuroraCheck tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj DeepSpaceSaga.Engine.Tests.Ep0053Us0015Tk0003Tests.SwapAcceptance 'src/DeepSpaceSaga.Engine/SimulationEngine.AuroraShop.cs','src/DeepSpaceSaga.Engine/SimulationEngine.Carrier.cs','src/DeepSpaceSaga.Engine/SimulationEngine.RescueShuttle.cs','src/DeepSpaceSaga.Engine/Scenario/CarrierStateData.cs','tests/DeepSpaceSaga.Engine.Tests/Aurora/Ep0053Us0015Tk0003Tests.cs'
~~~

## Definition of Done

- Выполнены все шаги в пределах Code context и соблюдены инварианты.
- Подтверждён AC-3. При нехватке одного токена, места или конфликте ревизии остаётся шаттл. При успехе один новый корабль, одна доплата, В и маяк сохранены, повтор без списания.
- Проверки функциональности, сборки и формата выполнены на версии истории. Отдельно указать исходные сбои и проверки оператора.
- Фактический результат и оставшиеся ограничения записаны в Board.

## Self-containment check

Условия и контрольные значения — [в эпике](../../Documentation.md#условия-реализации). Порядок указан в [карте истории](../EP-0053-US-0015-trade-in.md#approved-ticket-map). Результат проверяется по AC-3.

## Исполнение

До замены борта расчёт пути до станции использует характеристики будущего шаттла.

Сборка Debug прошла. Формат C# проверен. Проверка истории US-0015 пройдена на 21bf8989ff57c5a391ede5ae7563b4d18ba2acea. Игра не запускалась.
