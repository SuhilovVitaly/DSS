---
epic: EP-maintenance
story: EP-maintenance-US-0051-aurora-cast
ticket: EP-maintenance-US-0051-TK-0004-form
title: Заполнить поля имени с возможностью замены
stage: done
approval_kind: workflow
layer: client
depends_on: []
files_touched: 3
serves: [AC4]
created: 2026-12-15T11:41:59.655Z
revision: 1
---

# Заполнить поля имени с возможностью замены

## Why
[История](../EP-maintenance-US-0051-aurora-cast.md), AC4. Для допроса выбрать случайного персонажа W10 вне экипажа, в анкете предложить имя Джерард Дин. При повторной загрузке личность сохраняется.

## Decisions
Сохранить контракты [главы Aurora](../../../../EP-0053-aurora-chapter-one/Documentation.md) за пределами запроса.

## Assumptions
Изменения относятся к новым прохождениям AuroraV2. Ранее записанные данные должны загружаться.

## Code context
| Файл | Область |
|---|---|
| `src/DeepSpaceSaga.Client/UI/Screens/Dialogue/LieutenantForm.cs` | Заполнить поля имени с возможностью замены |
| `tests/DeepSpaceSaga.Client.Tests/Aurora/Ep0053Us0007Tk0004Tests.cs` | Заполнить поля имени с возможностью замены |
| `DB/Documentation/02-FirstRelease/Screens/Dialog.md` | Заполнить поля имени с возможностью замены |

## Public API after the change
Формат сохранения и команды прежние.

## Implementation steps
Заполнить поля имени с возможностью замены. Проверить вместе со связанными изменениями истории.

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
