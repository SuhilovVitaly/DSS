---
epic: EP-maintenance
story: EP-maintenance-US-0048-hide-rear
title: Скрыть кормовые сектора на карте манёвра
stage: done
dependencies: [EP-0052-US-0003-rear-exposure]
---

# Скрыть кормовые сектора на карте манёвра

## Связь с техническим заданием
Поручение владельца от 15 декабря 2026 года и снимок выбранного дрона. В DrawMovement поверх маршрута видны две цветные области.

## User story
При планировании я хочу видеть манёвр без двух клиньев позади дрона. Последующее решение [US-0049](../EP-maintenance-US-0049-hide-move-targets/EP-maintenance-US-0049-hide-move-targets.md) также убирает строки предупреждений из карточки.

## Зависимости
EP-0052-US-0003-rear-exposure добавила подсветку и оценку угрозы.

## Completion evidence
AC1. [EP-maintenance-US-0048-TK-0001-hide-rear](EP-maintenance-US-0048-TK-0001-hide-rear/EP-maintenance-US-0048-TK-0001-hide-rear.md) проверяет отсутствие обоих секторов на классической и настольной картах при выбранном манёвре.

## Ограничения и gaps
Сохранить траектории и правила боя.

## Результат

Выполнено. [Проверки и кадры](D:/DeepSpaceSaga/artifacts/validation/hide-rear/1797333503671/Validation.md) · 43 из 43 клиентских тестов прошли. Игровое окно не запускалось.
