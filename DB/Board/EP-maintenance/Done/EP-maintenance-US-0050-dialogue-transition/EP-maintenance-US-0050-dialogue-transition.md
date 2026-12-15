---
epic: EP-maintenance
story: EP-maintenance-US-0050-dialogue-transition
title: Переход от журнала к докладу без мерцания
stage: done
dependencies: [EP-maintenance-US-0046-longley]
---

# Переход от журнала к докладу без мерцания

## Связь с техническим заданием
Поручение владельца от 15 декабря 2026 года. Вступление «Лонгли» мерцает при переходе от первого окна ко второму.

## User story
После нажатия «На мостик» я вижу доклад оператора сканера. Карта между кадрами не появляется.

## Зависимости
[Вступление «Лонгли»](../EP-maintenance-US-0046-longley/EP-maintenance-US-0046-longley.md).

## Completion evidence
AC1. [EP-maintenance-US-0050-TK-0001-keep-overlay](EP-maintenance-US-0050-TK-0001-keep-overlay/EP-maintenance-US-0050-TK-0001-keep-overlay.md) проверяет непрерывность диалога, сохранение глубины окна и переходы до завершения сцены.

## Ограничения и gaps
Сценарий, реплики и порядок подтверждения остаются прежними.

## Результат

Выполнено. [Проверки перехода](D:/DeepSpaceSaga/artifacts/validation/dialogue-transition/1797334027175/Validation.md) · Дефект воспроизведён до правки. После правки прошли все 45 тестов клиента из выбранного набора. Нативное окно не запускалось.
