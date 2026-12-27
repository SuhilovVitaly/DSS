---
epic: EP-maintenance
story: EP-maintenance-US-0101-ep60-review
title: Исправления по ревью EP-0060
stage: ready
dependencies: []
ticket_plan: approved
---
# Исправления по ревью EP-0060

[Эпик](../Documentation.md) · [EP-0060](../../EP-0060-alpha-recovery/Documentation.md)

## Входное техническое задание

Статическое ревью диапазона `a56715211..6385be0eb` (EP-0060 alpha recovery) нашло два дефекта Major, два Minor и пробел в тестах перезапуска. «оформи все 5 тикетами в EP-maintenance и пусть Кодекс выполнит».

## User story

Как тестировщик Aurora v2 я возвращаюсь к первой стоянке и переживаю ошибки диска без потери или подмены прогресса, а тесты ловят поломку обязательных сохранений.

## Acceptance criteria

- AC-01. После возврата к первой стоянке ни одна запоздавшая задача автосохранения старой сессии не перезаписывает новый continuation.
- AC-02. Файл первой стоянки, сохранённый позже фактической первой стоянки (продвинутое время без заказов и покупок), отклоняется.
- AC-03. Отменённая повторная попытка обязательной записи не снимает признак ранее подтверждённой ошибки диска; `AbandonFailedChapterAsync` остаётся доступен.
- AC-04. Закрытие окна во время подготовки кандидата при возврате гарантирует освобождение нового соединения.
- AC-05. Тесты перезапуска проверяют файл, записанный самой операцией, без дополнительного ручного `SaveAsync`.

## Non-goals

Изменение формата Save22 без отдельного решения; новые механики восстановления.

## Dependencies

EP-0060 завершён (`6385be0eb`); после него в ветке только EP-maintenance-US-0100, эти файлы не затронуты.

## Approved ticket map

| Тикет | Слой | Зависит от | Покрытие |
|---|---|---|---|
| [Не давать старому автосохранению перезаписать возврат](EP-maintenance-US-0101-ep60-review-TK-0001-autosave/EP-maintenance-US-0101-ep60-review-TK-0001-autosave.md) | client/localclient | — | AC-01 |
| [Привязать проверку первой стоянки ко времени](EP-maintenance-US-0101-ep60-review-TK-0002-first-visit/EP-maintenance-US-0101-ep60-review-TK-0002-first-visit.md) | engine | — | AC-02 |
| [Сохранять признак ошибки диска при отмене повтора](EP-maintenance-US-0101-ep60-review-TK-0003-storage-flag/EP-maintenance-US-0101-ep60-review-TK-0003-storage-flag.md) | localclient | — | AC-03 |
| [Освобождать кандидата при закрытии окна](EP-maintenance-US-0101-ep60-review-TK-0004-close/EP-maintenance-US-0101-ep60-review-TK-0004-close.md) | client | TK-0001 | AC-04 |
| [Проверять собственную запись операции в тестах перезапуска](EP-maintenance-US-0101-ep60-review-TK-0005-restart-tests/EP-maintenance-US-0101-ep60-review-TK-0005-restart-tests.md) | client tests | — | AC-05 |

## Gaps and backlog

Находки 1–3 подтверждены по коду `6385be0eb`; 4–5 — по описанию ревью. Находка 2 требует ручной подмены файла профиля, поэтому это защита от подделки, а не штатный сценарий.

## Completion evidence

Заполняется при выполнении.
