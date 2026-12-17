---
epic: EP-0053-aurora-chapter-one
story: EP-0053-US-0015-trade-in
ticket: EP-0053-US-0015-TK-0007-sync-return
title: "Проверять начало синхронизации без ожидания мгновенного завершения"
stage: implemented
approval_kind: workflow
layer: engine
depends_on: [EP-0053-US-0015-TK-0006-route-profile]
files_touched: 2
serves: [AC-1]
created: 2026-12-14T12:49:40Z
revision: 1
---

# Проверять начало синхронизации без ожидания мгновенного завершения

## Why

Команда синхронизации завершается после шага времени. Фикстура требовала квитанцию в первом снимке.

## Decisions

D8 · «Добавим интеракции - к игроку будут переодически приходить люди на "Авроре" с предложением куить шаттл»

D9 · «Свободная платформа под сканер - да.»

## Assumptions

A8. Первый контакт при первом возвращении после выполненного рейса, интервал последующих визитов задаёт контент. См. [договорённости по реализации](../../Documentation.md#условия-реализации).

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `tests/DeepSpaceSaga.Engine.Tests/Aurora/ChapterFlow.cs` | Существующий файл | Проверять начало синхронизации без ожидания мгновенного завершения |
| `tests/DeepSpaceSaga.Engine.Tests/Aurora/Ep0053Us0015Tk0001Tests.cs` | Существующий файл | Проверять начало синхронизации без ожидания мгновенного завершения |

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

**AC-1** Первая стыковка после успешного рейса даёт одно обращение, даже за два договора. Отказ переносит приглашение на заданный визит, повтор экрана и загрузка не меняют счётчик.

Проект `tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj`. Добавить одиночный тест `VisitsAcceptance` для AC-1. Выполнить после истории в [подготовленном окружении с лимитом 300000 мс](../../Documentation.md#проверки-при-исполнении).

~~~powershell
Invoke-AuroraCheck tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj DeepSpaceSaga.Engine.Tests.Ep0053Us0015Tk0001Tests.VisitsAcceptance 'src/DeepSpaceSaga.Engine/SimulationEngine.DemoCampaign.cs','src/DeepSpaceSaga.Engine/Scenario/DemoCampaignData.cs','src/DeepSpaceSaga.Engine/SimulationEngine.AuroraShop.cs','tests/DeepSpaceSaga.Engine.Tests/Aurora/Ep0053Us0015Tk0001Tests.cs'
~~~

## Definition of Done

- Выполнены все шаги в пределах Code context и соблюдены инварианты.
- Подтверждён AC-1. Первая стыковка после успешного рейса даёт одно обращение, даже за два договора. Отказ переносит приглашение на заданный визит, повтор экрана и загрузка не меняют счётчик.
- Проверки функциональности, сборки и формата выполнены на версии истории. Отдельно указать исходные сбои и проверки оператора.
- Фактический результат и оставшиеся ограничения записаны в Board.

## Self-containment check

Условия и контрольные значения — [в эпике](../../Documentation.md#условия-реализации). Порядок указан в [карте истории](../EP-0053-US-0015-trade-in.md#approved-ticket-map). Результат проверяется по AC-1.

## Исполнение

Фикстура проверяет отказ и фактическое открытие портового диалога после остановки.

Сборка Debug прошла. Формат C# проверен. Проверка истории US-0015 пройдена на 21bf8989ff57c5a391ede5ae7563b4d18ba2acea. Игра не запускалась.
