---
epic: EP-maintenance
story: EP-maintenance-US-0046-longley
title: "Пять окон до боя у червоточины"
stage: done
dependencies: [EP-maintenance-US-0044-comic, EP-maintenance-US-0045-comic-editor]
created: 2026-12-15T11:04:35.845Z
source_request: "давай изменим первые диалоги. вместо первого диалога сделай информативное диалоговое окно без персонажей."
current_review: complete
revision: 1
---

# Пять окон до боя у червоточины

## Входное техническое задание
Журнал «Лонгли» от 6 мая 2718 года, 12:23. Затем оператор сканера, совместный кадр штурмана и капитана, доклад об атаке и приказ капитана. Основа — [EP-0053](../../../EP-0053-aurora-chapter-one/Documentation.md), истории 2–5.

## User story
Игрок читает ровно пять окон, видит кто говорит и вступает в бой по приказу капитана. Сценарист меняет обе реплики, не добавляя переходов.

## Acceptance criteria
- AC-1. [EP-maintenance-US-0046-TK-0001-shot](EP-maintenance-US-0046-TK-0001-shot/EP-maintenance-US-0046-TK-0001-shot.md) — Передать ключ второй реплики с ресурсами комикса.
- AC-2. [EP-maintenance-US-0046-TK-0002-opening](EP-maintenance-US-0046-TK-0002-opening/EP-maintenance-US-0046-TK-0002-opening.md) — Поддержать бортовой журнал, проверить ключ ответа и прохождение контрольных точек.
- AC-3. [EP-maintenance-US-0046-TK-0003-text](EP-maintenance-US-0046-TK-0003-text/EP-maintenance-US-0046-TK-0003-text.md) — Поставить пять окон на двух языках и назвать корабль Longley.
- AC-4. [EP-maintenance-US-0046-TK-0004-comic](EP-maintenance-US-0046-TK-0004-comic/EP-maintenance-US-0046-TK-0004-comic.md) — Нарисовать журнал без персонажей и обмен репликами в одном окне.
- AC-5. [EP-maintenance-US-0046-TK-0005-route](EP-maintenance-US-0046-TK-0005-route/EP-maintenance-US-0046-TK-0005-route.md) — Проверить переходы, локализацию и восстановление кадров.

## Non-goals
Не менять игровые часы, экономику и состав противника.

## Dependencies
Общий ComicPanel.Draw и ScenePreview.At из US-0044 и US-0045.

## Approved ticket map
Порядок указан в критериях.

## Gaps and backlog
Продуктовая приёмка владельцем отдельно.

## Review log
2026-12-15T11:04:35.845Z · Поручение на реализацию, коммит и push. Разбиение рабочее.

## Результат

[Проверки и кадры](D:/DeepSpaceSaga/artifacts/validation/longley-opening/1797332622017/Validation.md) · Прошли 76 тестов Engine, 46 Client, 2 Contracts и 8 DialogueEditor. В браузере проверены сохранение второй реплики и завершение сцены. Игровое окно не запускалось. Приёмка владельцем открыта.
