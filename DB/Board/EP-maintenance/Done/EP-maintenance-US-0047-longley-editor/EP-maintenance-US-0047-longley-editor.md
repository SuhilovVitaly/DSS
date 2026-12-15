---
epic: EP-maintenance
story: EP-maintenance-US-0047-longley-editor
title: "Редактирование и продолжение вступления «Лонгли»"
stage: done
dependencies: [EP-maintenance-US-0046-longley]
created: 2026-12-15T11:04:35.845Z
source_request: "давай изменим первые диалоги. вместо первого диалога сделай информативное диалоговое окно без персонажей."
current_review: complete
revision: 1
---

# Редактирование и продолжение вступления «Лонгли»

## Входное техническое задание
Журнал «Лонгли» от 6 мая 2718 года, 12:23. Затем оператор сканера, совместный кадр штурмана и капитана, доклад об атаке и приказ капитана. Основа — [EP-0053](../../../EP-0053-aurora-chapter-one/Documentation.md), истории 2–5.

## User story
Игрок читает ровно пять окон, видит кто говорит и вступает в бой по приказу капитана. Сценарист меняет обе реплики, не добавляя переходов.

## Acceptance criteria
- AC-1. [EP-maintenance-US-0047-TK-0001-bindings](EP-maintenance-US-0047-TK-0001-bindings/EP-maintenance-US-0047-TK-0001-bindings.md) — Проверять привязки персонажей и совместимость активной сцены с прежним вступлением.
- AC-2. [EP-maintenance-US-0047-TK-0002-inspector](EP-maintenance-US-0047-TK-0002-inspector/EP-maintenance-US-0047-TK-0002-inspector.md) — Редактировать журнал и вторую реплику в двух локалях.
- AC-3. [EP-maintenance-US-0047-TK-0003-preview](EP-maintenance-US-0047-TK-0003-preview/EP-maintenance-US-0047-TK-0003-preview.md) — Проверить предпросмотр журнала и двух реплик.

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
