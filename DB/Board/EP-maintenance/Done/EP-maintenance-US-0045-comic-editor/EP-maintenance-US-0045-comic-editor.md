---
epic: EP-maintenance
story: EP-maintenance-US-0045-comic-editor
title: "Комикс в редакторе диалогов"
stage: done
dependencies: [EP-maintenance-US-0044-comic]
created: 2026-12-15T10:33:55.117Z
source_request: "Да, давай сделаем комикс универсальным для всех сюжетных диалогов, как в старой засаде. И редактор диалогов тоже под это адаптируй."
current_review: complete
revision: 1
---

# Комикс в редакторе диалогов

## Входное техническое задание
По поручению владельца распространить оформление BeaconStoryboard.Draw на сюжетные диалоги и предпросмотр. Связано с [EP-0053](../../../EP-0053-aurora-chapter-one/Documentation.md), US-0002 и US-0003.

## User story
Сценарист видит композицию в редакторе, меняет её и проверяет переходы до сохранения.

## Acceptance criteria
- AC-1. [EP-maintenance-US-0045-TK-0001-inspector](EP-maintenance-US-0045-TK-0001-inspector/EP-maintenance-US-0045-TK-0001-inspector.md) — Выбирать композицию и собеседника, отменять и сохранять правки.
- AC-2. [EP-maintenance-US-0045-TK-0002-preview](EP-maintenance-US-0045-TK-0002-preview/EP-maintenance-US-0045-TK-0002-preview.md) — Показывать общий с игрой рисунок с переходами по ответам.

## Non-goals
Смена механики, специальной анкеты и состава служебных сцен редактора.

## Dependencies
[Отрисовка кадра](../EP-maintenance-US-0044-comic/EP-maintenance-US-0044-comic.md) и ScenePreview.At.

## Approved ticket map
Порядок соответствует критериям выше.

## Completion evidence
Кадры проверены в RU и EN, клиент рисовал без окна при 1280×720 и 1920×1080. В редакторе проверены выбор собеседника, отмена, экспорт и открытие пакета. В браузере проверены переходы на копии сборки.

## Gaps and backlog
Образцы динамических ролей в редакторе берутся из каталога.

## Review log
2026-12-15T10:33:55.117Z · Поручение на реализацию. Декомпозиция рабочая, приёмка открыта.

## Результат

Реализовано локально. [Проверки и кадры](D:/DeepSpaceSaga/artifacts/validation/dialogue-comic/1797330793581/Validation.md) · 18 Engine, 42 Client, 2 Contracts и 8 DialogueEditor прошли. Окно игры не запускалось. Приёмка владельцем открыта.
