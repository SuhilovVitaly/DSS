---
epic: EP-maintenance
story: EP-maintenance-US-0103-db-docs
ticket: EP-maintenance-US-0103-db-docs-TK-0003-registry
title: Сверить реестр с карточками эпиков
stage: done
layer: docs
depends_on: [EP-maintenance-US-0103-db-docs-TK-0002-links]
files_touched: 0
serves: [AC-03]
created: 2026-12-28T06:32:44Z
revision: 1
---

# Сверить реестр с карточками эпиков

[История](../EP-maintenance-US-0103-db-docs.md)

## Why

Выполнить AC-03 истории. Точка проверки — `DB/Board/README.md:23`.

## Decisions

Сопоставить все каталоги эпиков с реестром, разделить стадию, результат и приёмку, обозначить исторические срезы.

## Assumptions

Учитывается текущая ветка. Изменения только в Markdown, файлов реализации нет.

## Code context

| Область | Исходная точка | Допустимое изменение |
|---|---|---|
| DB | `DB/Board/README.md:23` | Описание и связанные страницы в рамках AC-03 |

## Public API after the change

API остаётся прежним.

## Implementation steps

Сопоставить все каталоги эпиков с реестром, разделить стадию, результат и приёмку, обозначить исторические срезы.

## Out of scope

Код, игровые ресурсы, пересмотр приёмки.

## Invariants

Сохраняются ID, решения и результаты прошлых проверок согласно DB/Documentation/00-Process/DocumentationSystem.md.

## Tests

Проверить уникальность и полноту строк, пути и stage по каждому Documentation.md. Проверить `git diff --check -- DB`.

## Definition of Done

AC-03 проверен, результат внесён в историю. Проверка Markdown и ссылок пройдена.

## Self-containment check

Область ограничена DB. Результат проверяется без запуска игры.
