---
epic: EP-0053-aurora-chapter-one
story: EP-0053-US-0012-delivery
ticket: EP-0053-US-0012-TK-0004-receipt
title: "Дать выполнить передачу"
stage: implemented
approval_kind: workflow
layer: client
depends_on: [EP-0053-US-0012-TK-0005-expiry]
files_touched: 10
serves: [AC-4]
created: 2026-12-14T10:27:42Z
revision: 2
---

# Дать выполнить передачу

## Why

[Совместная перевозка пассажира и груза](../EP-0053-US-0012-delivery.md). Лейтенант берёт на шаттл одного пассажира и до одной тонны груза одновременно. Он довозит их до аванпоста или встречает получателя в указанной точке.

## Decisions

D5 · «Думаю сам полет на максимальной скорости должен занять 30-40 секунд и пройти без проишествий.»

D7 · «задания должны быть общие, зависят от обвеса корабля.»

## Assumptions

Пункт в космосе требует подтверждённой передачи получателю. См. [договорённости по реализации](../../Documentation.md#условия-реализации).

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/Screens/Contracts/ContractsScreen.cs` | `src/DeepSpaceSaga.Client/UI/Screens/Contracts/ContractsScreen.cs:29` · private readonly StationPanelViewport _viewport = new(); | Дать выполнить передачу |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.cs` | `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.cs:17` · private readonly ModuleDiagram _moduleDiagram = new(); | Дать выполнить передачу |
| `src/DeepSpaceSaga.Client/UI/Demo/PassengerContractsPresentation.cs` | `src/DeepSpaceSaga.Client/UI/Demo/PassengerContractsPresentation.cs:7` · public sealed record PassengerContractsView(string Title, string? Summary, ImmutableArray<string> Lines, s | Дать выполнить передачу |
| `src/DeepSpaceSaga.Client/UI/Demo/CargoContractsPresentation.cs` | `src/DeepSpaceSaga.Client/UI/Demo/CargoContractsPresentation.cs:9` · public sealed record CargoContractsView(string Title, string? Hold, string? NotForSale, ImmutableArray<str | Дать выполнить передачу |
| `src/DeepSpaceSaga.Client/UI/Screens/Station/AuroraShopScreen.cs` | Существующий файл | В общий журнал фрипорта передать свободную массу с вычетом пломб, остаток долга и действие передачи. |
| `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Locale/Russian.json` | Существующий файл | В общий журнал фрипорта передать свободную массу с вычетом пломб, остаток долга и действие передачи. |
| `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Locale/English.json` | Существующий файл | В общий журнал фрипорта передать свободную массу с вычетом пломб, остаток долга и действие передачи. |
| `src/DeepSpaceSaga.Engine/SimulationEngine.AuroraOrders.cs` | Существующий файл | В общий журнал фрипорта передать свободную массу с вычетом пломб, остаток долга и действие передачи. |
| `src/DeepSpaceSaga.Contracts/StationJobsContracts.cs` | Существующий файл | В общий журнал фрипорта передать свободную массу с вычетом пломб, остаток долга и действие передачи. |
| `tests/DeepSpaceSaga.Client.Tests/Aurora/Ep0053Us0012Tk0004Tests.cs` | Новый файл по плану | Проверить AC-4 через ReceiptAcceptance |

## Public API after the change

Внешний API не меняется.

## Implementation steps

1. Показывать свободное место, массу, пункт назначения и доступную передачу.
2. Отразить подтверждённую выплату и лояльность отдельно по договору.

## Out of scope

Пункт в космосе требует подтверждённой передачи получателю. Границы записи определяет таблица Code context.

## Invariants

Миром владеет Engine, UI читает подтверждённое состояние. Сбой и повтор не дублируют событие, новый пакет проверяется до подмены сессии. См. DB/Documentation/01-Requirements/EngineRequirements.md:13, :44, :156.

## Tests

**AC-4** При совмещённом рейсе видно оба заказа и два независимых результата, отказ не очищает карточку.

Проект `tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj`. Добавить одиночный тест `ReceiptAcceptance` для AC-4. Выполнить после истории в [подготовленном окружении с лимитом 300000 мс](../../Documentation.md#проверки-при-исполнении).

~~~powershell
Invoke-AuroraCheck tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj DeepSpaceSaga.Client.Tests.Ep0053Us0012Tk0004Tests.ReceiptAcceptance 'src/DeepSpaceSaga.Client/UI/Screens/Contracts/ContractsScreen.cs','src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.cs','src/DeepSpaceSaga.Client/UI/Demo/PassengerContractsPresentation.cs','src/DeepSpaceSaga.Client/UI/Demo/CargoContractsPresentation.cs','tests/DeepSpaceSaga.Client.Tests/Aurora/Ep0053Us0012Tk0004Tests.cs'
~~~

## Definition of Done

- Выполнены все шаги в пределах Code context и соблюдены инварианты.
- Подтверждён AC-4. При совмещённом рейсе видно оба заказа и два независимых результата, отказ не очищает карточку.
- Проверки функциональности, сборки и формата выполнены на версии истории. Отдельно указать исходные сбои и проверки оператора.
- Фактический результат и оставшиеся ограничения записаны в Board.

## Self-containment check

Условия и контрольные значения — [в эпике](../../Documentation.md#условия-реализации). Порядок указан в [карте истории](../EP-0053-US-0012-delivery.md#approved-ticket-map). Результат проверяется по AC-4.

## Уточнение перед реализацией

В общий журнал фрипорта передать свободную массу с вычетом пломб, остаток долга и действие передачи.

## Исполнение

Показаны свободная масса и места, контакт, передача, отмена, задолженность и отдельные результаты. Движок определяет доступный объём.

Сборка Debug прошла. Формат C# проверен. Проверка истории US-0012 пройдена на e3d111a9a45d7f71ae5e3285f019cfae2a8087fd. Игра не запускалась.
