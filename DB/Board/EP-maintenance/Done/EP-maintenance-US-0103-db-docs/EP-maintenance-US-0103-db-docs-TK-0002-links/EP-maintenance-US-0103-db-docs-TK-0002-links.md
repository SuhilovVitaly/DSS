---
epic: EP-maintenance
story: EP-maintenance-US-0103-db-docs
ticket: EP-maintenance-US-0103-db-docs-TK-0002-links
title: Восстановить ссылки документации и Board
stage: done
layer: docs
depends_on: [EP-maintenance-US-0103-db-docs-TK-0001-contracts]
files_touched: 0
serves: [AC-02]
created: 2026-12-28T06:32:44Z
revision: 1
---

# Восстановить ссылки документации и Board

[История](../EP-maintenance-US-0103-db-docs.md)

## Why

Выполнить AC-02 истории. Точка проверки — `DB/Documentation/06-Tooling/W8DollAssembly.md:11`.

## Decisions

Разрешить перемещения в Board. Привязать удалённые ресурсы к проверенным версиям Git. Для утраченных снимков оставить имена и явную отметку о недоступности.

## Assumptions

Учитывается текущая ветка. Изменения только в Markdown, файлов реализации нет.

## Code context

| Область | Исходная точка | Допустимое изменение |
|---|---|---|
| DB | `DB/Documentation/06-Tooling/W8DollAssembly.md:11` | Описание и связанные страницы в рамках AC-02 |

## Public API after the change

API остаётся прежним.

## Implementation steps

Разрешить перемещения в Board. Привязать удалённые ресурсы к проверенным версиям Git. Для утраченных снимков оставить имена и явную отметку о недоступности.

## Out of scope

Код, игровые ресурсы, пересмотр приёмки.

## Invariants

Сохраняются ID, решения и результаты прошлых проверок согласно DB/Documentation/00-Process/DocumentationSystem.md.

## Tests

Обойти Markdown вне блоков кода, проверить локальные пути и якоря, архивные файлы проверить через git cat-file. Проверить `git diff --check -- DB`.

## Definition of Done

AC-02 проверен, результат внесён в историю. Проверка Markdown и ссылок пройдена.

## Self-containment check

Область ограничена DB. Результат проверяется без запуска игры.
