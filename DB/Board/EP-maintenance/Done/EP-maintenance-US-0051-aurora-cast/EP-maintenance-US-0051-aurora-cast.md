---
epic: EP-maintenance
story: EP-maintenance-US-0051-aurora-cast
title: Пленная из W10 и имя лейтенанта
stage: done
dependencies: [EP-maintenance-US-0046-longley]
---

# Пленная из W10 и имя лейтенанта

## Связь с техническим заданием
Поручение владельца от 15 декабря 2026 года. Для допроса выбрать случайного персонажа W10 вне экипажа, в анкете предложить имя Джерард Дин. При повторной загрузке личность сохраняется.

## User story
Для допроса выбрать случайного персонажа W10 вне экипажа, в анкете предложить имя Джерард Дин. При повторной загрузке личность сохраняется.

## Зависимости
Вступление «Лонгли» из US-0046 и [глава Aurora](../../../EP-0053-aurora-chapter-one/Documentation.md).

## Completion evidence
- AC1. [EP-maintenance-US-0051-TK-0001-profile](EP-maintenance-US-0051-TK-0001-profile/EP-maintenance-US-0051-TK-0001-profile.md) — Дать лейтенанту имя Джерард Дин.
- AC2. [EP-maintenance-US-0051-TK-0002-crew](EP-maintenance-US-0051-TK-0002-crew/EP-maintenance-US-0051-TK-0002-crew.md) — Выбрать пилотку W10 вне экипажа для обоих исходов захвата.
- AC3. [EP-maintenance-US-0051-TK-0003-saved](EP-maintenance-US-0051-TK-0003-saved/EP-maintenance-US-0051-TK-0003-saved.md) — Проверить захват, загрузку и имя в контрольной точке.
- AC4. [EP-maintenance-US-0051-TK-0004-form](EP-maintenance-US-0051-TK-0004-form/EP-maintenance-US-0051-TK-0004-form.md) — Заполнить поля имени с возможностью замены.

## Ограничения и gaps
Ручная приёмка в клиенте отдельно.

## Результат

Выполнено. [Отчёт и результаты тестов](D:/DeepSpaceSaga/artifacts/validation/aurora-cast-map/1797334886192/Validation.md). Прошли 64 проверки движка, 51 проверка клиента и 6 проверок контрактов. В расширенном наборе остаётся расхождение VerifySharedImport из EP-0050 с настройкой сценария по умолчанию. Ручная проверка в окне игры не проводилась.
