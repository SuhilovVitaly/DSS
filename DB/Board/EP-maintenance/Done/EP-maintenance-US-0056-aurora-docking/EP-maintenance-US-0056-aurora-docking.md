---
epic: EP-maintenance
story: EP-maintenance-US-0056-aurora-docking
title: Первый подлёт к Авроре
stage: done
dependencies: [EP-0053-US-0010-freeport]
---

# Первый подлёт к Авроре

## Связь с техническим заданием
Решение владельца от 15 декабря 2026. Продолжение [первой стыковки](../../../EP-0053-aurora-chapter-one/EP-0053-US-0010-freeport/EP-0053-US-0010-freeport.md). Условие разблокировки согласовано с [EP-0055](../../../EP-0055-navigation-commands/EP-0055-US-0014-dock/EP-0055-US-0014-dock.md).

## User story
Я хочу узнать от диспетчера причину несовместимости и выполнить стыковку пошагово, чтобы освоить управление и сохранить протокол на будущее.

## Completion evidence
- AC1. [EP-maintenance-US-0056-TK-0001-call](EP-maintenance-US-0056-TK-0001-call/EP-maintenance-US-0056-TK-0001-call.md) — Диспетчер W10, имя лейтенанта из анкеты, повтор инструкции, RU и EN.
- AC2. [EP-maintenance-US-0056-TK-0002-pause](EP-maintenance-US-0056-TK-0002-pause/EP-maintenance-US-0056-TK-0002-pause.md) — Без пролёта на 100×. Восстановление разговора из сохранения. После подтверждения начинается контроль.
- AC3. [EP-maintenance-US-0056-TK-0003-hints](EP-maintenance-US-0056-TK-0003-hints/EP-maintenance-US-0056-TK-0003-hints.md) — Выбор станции, скорость, направление, Dock. Возобновление на 1×. Возврат в радиус по напоминанию.
- AC4. [EP-maintenance-US-0056-TK-0004-autodock](EP-maintenance-US-0056-TK-0004-autodock/EP-maintenance-US-0056-TK-0004-autodock.md) — Только после первой успешной стыковки. Обычный запрос и решение игрока, отказ без повторов.
- AC5. [EP-maintenance-US-0056-TK-0005-checks](EP-maintenance-US-0056-TK-0005-checks/EP-maintenance-US-0056-TK-0005-checks.md) — Пройти маршрут, проверить отладочные переходы, сохранения и подсказки.

## Ограничения
Обучение относится к первой главе Авроры. Общие приказы EP-0055 остаются отдельной работой.

## Результат

Выполнено. [Проверки](D:/DeepSpaceSaga/artifacts/validation/aurora-docking/1797340922851/Validation.md) охватывают 92 теста движка, 129 тестов клиента и 7 тестов редактора. Нативное окно игры не запускалось.
