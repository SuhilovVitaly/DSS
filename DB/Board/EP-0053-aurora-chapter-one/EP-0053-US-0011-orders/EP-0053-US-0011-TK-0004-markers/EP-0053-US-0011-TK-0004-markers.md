---
epic: EP-0053-aurora-chapter-one
story: EP-0053-US-0011-orders
ticket: EP-0053-US-0011-TK-0004-markers
title: "Показать цели и требования"
stage: implemented
approval_kind: workflow
layer: client
depends_on: [EP-0053-US-0011-TK-0003-points]
files_touched: 11
serves: [AC-4]
created: 2026-12-14T10:27:42Z
revision: 2
---

# Показать цели и требования

## Why

[Общая доска заданий «Авроры»](../EP-0053-US-0011-orders.md). Игрок выбирает задания разных типов и заранее видит, какие из них ему по силам. При изменении оснащения условия доступности пересчитываются.

## Decisions

D7 · «задания должны быть общие, зависят от обвеса корабля.»

D10 · «Установка сканера и путешествия до маяка республиканского корабля»

## Assumptions

A1. Доска действует без обязательной очереди сюжетных поручений. См. [договорённости по реализации](../../Documentation.md#условия-реализации).

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/Screens/Contracts/ContractsScreen.cs` | `src/DeepSpaceSaga.Client/UI/Screens/Contracts/ContractsScreen.cs:29` · private readonly StationPanelViewport _viewport = new(); | Показать цели и требования |
| `src/DeepSpaceSaga.Client/UI/Demo/StationJobsPresentation.cs` | `src/DeepSpaceSaga.Client/UI/Demo/StationJobsPresentation.cs:8` · public sealed record StationJobOfferRow(string OfferId, string Headline, string Terms, string Payout, stri | Показать цели и требования |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/SolarSystemLayerRenderer.cs` | `src/DeepSpaceSaga.Client/UI/Screens/GameSession/SolarSystemLayerRenderer.cs:6` · internal readonly record struct MapOrbitCurve(double Major, double Minor, double X, double Y); | Показать цели и требования |
| `src/DeepSpaceSaga.Client/GameSessionHandle.DemoCampaign.cs` | `src/DeepSpaceSaga.Client/GameSessionHandle.DemoCampaign.cs:8` · private readonly object _demoGate = new(); | Показать цели и требования |
| `src/DeepSpaceSaga.Client/UI/Screens/Station/AuroraShopScreen.cs` | Существующий файл | Использовать общую вкладку О4, разрешить свободный вылет без торгового маршрута, показать цель и обновлять снимок после команды на паузе. |
| `src/DeepSpaceSaga.Client/UI/Screens/Station/StationScreen.cs` | Существующий файл | Использовать общую вкладку О4, разрешить свободный вылет без торгового маршрута, показать цель и обновлять снимок после команды на паузе. |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.MapView.cs` | Существующий файл | Использовать общую вкладку О4, разрешить свободный вылет без торгового маршрута, показать цель и обновлять снимок после команды на паузе. |
| `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Locale/Russian.json` | Существующий файл | Использовать общую вкладку О4, разрешить свободный вылет без торгового маршрута, показать цель и обновлять снимок после команды на паузе. |
| `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Locale/English.json` | Существующий файл | Использовать общую вкладку О4, разрешить свободный вылет без торгового маршрута, показать цель и обновлять снимок после команды на паузе. |
| `src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.cs` | Существующий файл | Использовать общую вкладку О4, разрешить свободный вылет без торгового маршрута, показать цель и обновлять снимок после команды на паузе. |
| `tests/DeepSpaceSaga.Client.Tests/Aurora/Ep0053Us0011Tk0004Tests.cs` | Новый файл по плану | Проверить AC-4 через MarkersAcceptance |

## Public API after the change

Внешний API не меняется.

## Implementation steps

1. Показать на доске доступность, препятствие, сроки и награды, в журнале принятый заказ и точку на карте.
2. Передавать ID и ревизию через сессию.

## Out of scope

A1. Доска действует без обязательной очереди сюжетных поручений. Границы записи определяет таблица Code context.

## Invariants

Миром владеет Engine, UI читает подтверждённое состояние. Сбой и повтор не дублируют событие, новый пакет проверяется до подмены сессии. См. DB/Documentation/01-Requirements/EngineRequirements.md:13, :44, :156.

## Tests

**AC-4** Игрок видит причину отказа и меняет курс по журналу. Шаттл не может принять боевой заказ даже при повторном клике.

Проект `tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj`. Добавить одиночный тест `MarkersAcceptance` для AC-4. Выполнить после истории в [подготовленном окружении с лимитом 300000 мс](../../Documentation.md#проверки-при-исполнении).

~~~powershell
Invoke-AuroraCheck tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj DeepSpaceSaga.Client.Tests.Ep0053Us0011Tk0004Tests.MarkersAcceptance 'src/DeepSpaceSaga.Client/UI/Screens/Contracts/ContractsScreen.cs','src/DeepSpaceSaga.Client/UI/Demo/StationJobsPresentation.cs','src/DeepSpaceSaga.Client/UI/Screens/GameSession/SolarSystemLayerRenderer.cs','src/DeepSpaceSaga.Client/GameSessionHandle.DemoCampaign.cs','tests/DeepSpaceSaga.Client.Tests/Aurora/Ep0053Us0011Tk0004Tests.cs'
~~~

## Definition of Done

- Выполнены все шаги в пределах Code context и соблюдены инварианты.
- Подтверждён AC-4. Игрок видит причину отказа и меняет курс по журналу. Шаттл не может принять боевой заказ даже при повторном клике.
- Проверки функциональности, сборки и формата выполнены на версии истории. Отдельно указать исходные сбои и проверки оператора.
- Фактический результат и оставшиеся ограничения записаны в Board.

## Self-containment check

Условия и контрольные значения — [в эпике](../../Documentation.md#условия-реализации). Порядок указан в [карте истории](../EP-0053-US-0011-orders.md#approved-ticket-map). Результат проверяется по AC-4.

## Уточнение перед реализацией

Использовать общую вкладку О4, разрешить свободный вылет без торгового маршрута, показать цель и обновлять снимок после команды на паузе.

## Исполнение

Журнал показывает условия, доступность, сроки и награды. Добавлены свободный вылет без торгового маршрута, метки активных целей и команда курса.

Сборка Debug прошла. Формат C# проверен с исходными замечаниями SolarSystemLayerRenderer. Проверка истории US-0011 пройдена на ef0196ebd34dda88dbb3af3672ee7e9692a3e7f0. Игра не запускалась.
