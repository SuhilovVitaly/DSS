---
epic: EP-maintenance
story: EP-maintenance-US-0052-aurora-orbits
ticket: EP-maintenance-US-0052-TK-0003-route
title: Проверить перелёт, возврат к маяку и поле обломков
stage: done
approval_kind: workflow
layer: engine
depends_on: []
files_touched: 5
serves: [AC3]
created: 2026-12-15T11:41:59.655Z
revision: 1
---

# Проверить перелёт, возврат к маяку и поле обломков

## Why
[История](../EP-maintenance-US-0052-aurora-orbits.md), AC3. На исходном масштабе фрипорт занимает место маяка на снимке. От новой позиции 17б до зоны стыковки остаётся три дня. Заказы и обломки остаются доступны.

## Decisions
Сохранить контракты [главы Aurora](../../../../EP-0053-aurora-chapter-one/Documentation.md) за пределами запроса.

## Assumptions
Изменения относятся к новым прохождениям AuroraV2. Ранее записанные данные должны загружаться.

## Code context
| Файл | Область |
|---|---|
| `tests/DeepSpaceSaga.Engine.Tests/Aurora/Ep0053Us0009Tk0001Tests.cs` | Проверить перелёт, возврат к маяку и поле обломков |
| `tests/DeepSpaceSaga.Engine.Tests/Aurora/Ep0053Us0019Tk0002Tests.cs` | Проверить перелёт, возврат к маяку и поле обломков |
| `tests/DeepSpaceSaga.Engine.Tests/Aurora/Ep0053Us0022Tk0002Tests.cs` | Проверить перелёт, возврат к маяку и поле обломков |
| `tests/DeepSpaceSaga.Engine.Tests/Aurora/ChapterReviewTests.cs` | Проверить перелёт, возврат к маяку и поле обломков |
| `tests/DeepSpaceSaga.Engine.Tests/Aurora/Ep0053Us0008Tk0003Tests.cs` | Проверить перелёт, возврат к маяку и поле обломков |

## Public API after the change
Формат сохранения и команды прежние.

## Implementation steps
Проверить перелёт, возврат к маяку и поле обломков. Проверить вместе со связанными изменениями истории.

## Out of scope
Остальные сценарии и изменение баланса.

## Invariants
Сохраняются исход боя, длительность рейса и параметры камеры.

## Tests
Целевые тесты EP-0053 в DeepSpaceSaga.Engine.Tests, лимит 300000 мс.

## Definition of Done
AC3 проверен на пакете AuroraV2.

## Self-containment check
Указаны область работ и сценарий.

## Результат

Выполнено. [Отчёт и результаты тестов](D:/DeepSpaceSaga/artifacts/validation/aurora-cast-map/1797334886192/Validation.md). Прошли 64 проверки движка, 51 проверка клиента и 6 проверок контрактов. В расширенном наборе остаётся расхождение VerifySharedImport из EP-0050 с настройкой сценария по умолчанию. Ручная проверка в окне игры не проводилась.
