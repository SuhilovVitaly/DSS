---
epic: EP-maintenance
story: EP-maintenance-US-0102-ep58-review
title: Исправления по ревью EP-0058
stage: ready
dependencies: []
ticket_plan: approved
---
# Исправления по ревью EP-0058

[Эпик](../Documentation.md) · [EP-0058](../../EP-0058-alpha-first-run/Documentation.md)

## Входное техническое задание

Статическое ревью диапазона `df804d4ba..32a16c056` (EP-0058 alpha first run), сверенное с HEAD `f7c3845f4`, нашло три дефекта Major, два Minor и пробел в тестах исхода засады. «оформи все тикетами в EP-maintenance и пусть Кодекс выполнит». Для находки 1 согласовано изменение команды полёта в Contracts и проверка договора в Engine.

## User story

Как тестировщик Aurora v2 я не могу улететь по недействительному заказу, редактирование маршрута не теряет проверки заказов, экран поражения сразу показывает конец запуска, а журнал после главы продолжает подсказывать следующее действие.

## Acceptance criteria

- AC-01. Маршрут, построенный из журнала, несёт привязку к договорам; Engine отклоняет приказ, если на момент принятия какой-либо привязанный договор уже не активен (в том числе просрочен в том же продвижении времени).
- AC-02. Цели, добавленные к уже запущенному маршруту после `EditRemainingRoute`, регистрируются и проверяются при подтверждении; расторгнутый дополнительный заказ блокирует старт.
- AC-03. Экран итогов поражения засады до прихода снимка с соответствующим боем не предлагает возврат на карту, F5/F9 и не скрывает конец запуска.
- AC-04. Известный маяк без сканера — допустимая точка маршрута; черновик не сбрасывается. Доступность сканирования по-прежнему требует сканер.
- AC-05. После `ChapterComplete` журнал показывает строку текущего действия и для действий без договора (`return`, `choose`, `restock`).
- AC-06. Тесты через экран проверяют двойной Enter на итогах засады, восстановленный итог и настоящий бой у базы.

## Non-goals

Повышение версии Save22; изменение правил заказов и экономики.

## Dependencies

EP-0058 завершён (`32a16c056`); после него EP-0059, EP-0060, US-0100, US-0101. Работать от текущего HEAD.

## Approved ticket map

| Тикет | Слой | Зависит от | Покрытие |
|---|---|---|---|
| [Привязать маршрут к договорам и проверять в Engine](EP-maintenance-US-0102-ep58-review-TK-0001-route-contract/EP-maintenance-US-0102-ep58-review-TK-0001-route-contract.md) | contracts/engine/client | — | AC-01 |
| [Сохранять привязки при редактировании маршрута](EP-maintenance-US-0102-ep58-review-TK-0002-edit-route/EP-maintenance-US-0102-ep58-review-TK-0002-edit-route.md) | client | TK-0001 | AC-02 |
| [Ждать подтверждённый исход на экране поражения](EP-maintenance-US-0102-ep58-review-TK-0003-loss-results/EP-maintenance-US-0102-ep58-review-TK-0003-loss-results.md) | client | — | AC-03 |
| [Разрешить известный маяк без сканера в маршруте](EP-maintenance-US-0102-ep58-review-TK-0004-beacon/EP-maintenance-US-0102-ep58-review-TK-0004-beacon.md) | client | TK-0002 | AC-04 |
| [Показывать действие журнала после главы](EP-maintenance-US-0102-ep58-review-TK-0005-ending-hint/EP-maintenance-US-0102-ep58-review-TK-0005-ending-hint.md) | client | — | AC-05 |
| [Проверить исход засады через экран](EP-maintenance-US-0102-ep58-review-TK-0006-ambush-tests/EP-maintenance-US-0102-ep58-review-TK-0006-ambush-tests.md) | client tests | TK-0003 | AC-06 |

## Gaps and backlog

Находки 1, 2, 4 подтверждены по коду HEAD; 3, 5, 6 — по описанию ревью.

## Completion evidence

Заполняется при выполнении.
