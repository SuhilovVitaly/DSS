---
epic: EP-maintenance
story: EP-maintenance-US-0052-aurora-orbits
ticket: EP-maintenance-US-0052-TK-0004-positions
title: Задать старт и фрипорт при прежнем масштабе
stage: done
approval_kind: workflow
layer: client
depends_on: []
files_touched: 5
serves: [AC4]
created: 2026-12-15T11:41:59.655Z
revision: 1
---

# Задать старт и фрипорт при прежнем масштабе

## Why
[История](../EP-maintenance-US-0052-aurora-orbits.md), AC4. На исходном масштабе фрипорт занимает место маяка на снимке. От новой позиции 17б до зоны стыковки остаётся три дня. Заказы и обломки остаются доступны.

## Decisions
Сохранить контракты [главы Aurora](../../../../EP-0053-aurora-chapter-one/Documentation.md) за пределами запроса.

## Assumptions
Изменения относятся к новым прохождениям AuroraV2. Ранее записанные данные должны загружаться.

## Code context
| Файл | Область |
|---|---|
| `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/scenario.json` | Задать старт и фрипорт при прежнем масштабе |
| `tests/DeepSpaceSaga.Client.Tests/Aurora/Ep0053Us0009Tk0003Tests.cs` | Задать старт и фрипорт при прежнем масштабе |
| `tests/DeepSpaceSaga.Client.Tests/Aurora/Ep0053Us0008Tk0004Tests.cs` | Задать старт и фрипорт при прежнем масштабе |
| `tests/DeepSpaceSaga.Client.Tests/Aurora/Ep0053Us0020Tk0002Tests.cs` | Задать старт и фрипорт при прежнем масштабе |
| `DB/Documentation/04-Engineering/DemoCampaign.md` | Задать старт и фрипорт при прежнем масштабе |

## Public API after the change
Формат сохранения и команды прежние.

## Implementation steps
Задать старт и фрипорт при прежнем масштабе. Проверить вместе со связанными изменениями истории.

## Out of scope
Остальные сценарии и изменение баланса.

## Invariants
Сохраняются исход боя, длительность рейса и параметры камеры.

## Tests
Целевые тесты EP-0053 в DeepSpaceSaga.Client.Tests, лимит 300000 мс.

## Definition of Done
AC4 проверен на пакете AuroraV2.

## Self-containment check
Указаны область работ и сценарий.

## Результат

Выполнено. [Отчёт и результаты тестов](D:/DeepSpaceSaga/artifacts/validation/aurora-cast-map/1797334886192/Validation.md). Прошли 64 проверки движка, 51 проверка клиента и 6 проверок контрактов. В расширенном наборе остаётся расхождение VerifySharedImport из EP-0050 с настройкой сценария по умолчанию. Ручная проверка в окне игры не проводилась.
