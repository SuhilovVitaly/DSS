---
epic: EP-maintenance
story: EP-maintenance-US-0052-aurora-orbits
title: Перенести Аврору к прежней позиции 17б и расширить систему
stage: done
dependencies: [EP-maintenance-US-0046-longley]
---

# Перенести Аврору к прежней позиции 17б и расширить систему

## Связь с техническим заданием
Поручение владельца от 15 декабря 2026 года. На исходном масштабе фрипорт занимает место маяка на снимке. От новой позиции 17б до зоны стыковки остаётся три дня. Заказы и обломки остаются доступны.

## User story
На исходном масштабе фрипорт занимает место маяка на снимке. От новой позиции 17б до зоны стыковки остаётся три дня. Заказы и обломки остаются доступны.

## Зависимости
Вступление «Лонгли» из US-0046 и [глава Aurora](../../../EP-0053-aurora-chapter-one/Documentation.md).

## Completion evidence
- AC1. [EP-maintenance-US-0052-TK-0001-system](EP-maintenance-US-0052-TK-0001-system/EP-maintenance-US-0052-TK-0001-system.md) — Расширить систему и согласовать проверку координат.
- AC2. [EP-maintenance-US-0052-TK-0002-signals](EP-maintenance-US-0052-TK-0002-signals/EP-maintenance-US-0052-TK-0002-signals.md) — Согласовать станцию, спасение, заказы и прежние сохранения.
- AC3. [EP-maintenance-US-0052-TK-0003-route](EP-maintenance-US-0052-TK-0003-route/EP-maintenance-US-0052-TK-0003-route.md) — Проверить перелёт, возврат к маяку и поле обломков.
- AC4. [EP-maintenance-US-0052-TK-0004-positions](EP-maintenance-US-0052-TK-0004-positions/EP-maintenance-US-0052-TK-0004-positions.md) — Задать старт и фрипорт при прежнем масштабе.

## Ограничения и gaps
Ручная приёмка в клиенте отдельно.

## Результат

Выполнено. [Отчёт и результаты тестов](D:/DeepSpaceSaga/artifacts/validation/aurora-cast-map/1797334886192/Validation.md). Прошли 64 проверки движка, 51 проверка клиента и 6 проверок контрактов. В расширенном наборе остаётся расхождение VerifySharedImport из EP-0050 с настройкой сценария по умолчанию. Ручная проверка в окне игры не проводилась.
