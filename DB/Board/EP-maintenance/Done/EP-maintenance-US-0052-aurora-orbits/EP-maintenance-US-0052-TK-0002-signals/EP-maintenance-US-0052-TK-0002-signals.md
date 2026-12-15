---
epic: EP-maintenance
story: EP-maintenance-US-0052-aurora-orbits
ticket: EP-maintenance-US-0052-TK-0002-signals
title: Согласовать станцию, спасение, заказы и прежние сохранения
stage: done
approval_kind: workflow
layer: engine
depends_on: []
files_touched: 5
serves: [AC2]
created: 2026-12-15T11:41:59.655Z
revision: 1
---

# Согласовать станцию, спасение, заказы и прежние сохранения

## Why
[История](../EP-maintenance-US-0052-aurora-orbits.md), AC2. На исходном масштабе фрипорт занимает место маяка на снимке. От новой позиции 17б до зоны стыковки остаётся три дня. Заказы и обломки остаются доступны.

## Decisions
Сохранить контракты [главы Aurora](../../../../EP-0053-aurora-chapter-one/Documentation.md) за пределами запроса.

## Assumptions
Изменения относятся к новым прохождениям AuroraV2. Ранее записанные данные должны загружаться.

## Code context
| Файл | Область |
|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.AuroraRescue.cs` | Согласовать станцию, спасение, заказы и прежние сохранения |
| `src/DeepSpaceSaga.Engine/SimulationEngine.OpeningInvestigation.cs` | Согласовать станцию, спасение, заказы и прежние сохранения |
| `src/DeepSpaceSaga.Engine/SimulationEngine.AuroraOrders.cs` | Согласовать станцию, спасение, заказы и прежние сохранения |
| `tests/DeepSpaceSaga.Engine.Tests/Aurora/Ep0053Us0004Tk0001Tests.cs` | Согласовать станцию, спасение, заказы и прежние сохранения |
| `tests/DeepSpaceSaga.Engine.Tests/Aurora/Ep0053Us0008Tk0002Tests.cs` | Согласовать станцию, спасение, заказы и прежние сохранения |

## Public API after the change
Формат сохранения и команды прежние.

## Implementation steps
Согласовать станцию, спасение, заказы и прежние сохранения. Проверить вместе со связанными изменениями истории.

## Out of scope
Остальные сценарии и изменение баланса.

## Invariants
Сохраняются исход боя, длительность рейса и параметры камеры.

## Tests
Целевые тесты EP-0053 в DeepSpaceSaga.Engine.Tests, лимит 300000 мс.

## Definition of Done
AC2 проверен на пакете AuroraV2.

## Self-containment check
Указаны область работ и сценарий.

## Результат

Выполнено. [Отчёт и результаты тестов](D:/DeepSpaceSaga/artifacts/validation/aurora-cast-map/1797334886192/Validation.md). Прошли 64 проверки движка, 51 проверка клиента и 6 проверок контрактов. В расширенном наборе остаётся расхождение VerifySharedImport из EP-0050 с настройкой сценария по умолчанию. Ручная проверка в окне игры не проводилась.
