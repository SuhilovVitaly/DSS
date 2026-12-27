---
epic: EP-maintenance
story: EP-maintenance-US-0100-ep59-review
title: Исправления по ревью EP-0059
stage: ready
dependencies: []
ticket_plan: approved
---
# Исправления по ревью EP-0059

[Эпик](../Documentation.md) · [EP-0059](../../EP-0059-alpha-voyage/Documentation.md)

## Входное техническое задание

Статическое ревью диапазона `32a16c056..38a96e291` (EP-0059 alpha voyage) нашло один дефект Major, два Minor и два пробела в регрессионных тестах. «оформи находки 1–3 тикетами в EP-maintenance и пусть Кодекс выполнит все 5».

## User story

Как тестировщик Aurora v2 я получаю доску заказов, которая не падает на допустимом каталоге, честную оценку дохода при долге, безопасную оценку топлива до маяка и тесты, которые ловят возврат исправленных дефектов EP-0059.

## Acceptance criteria

- AC-01. Штраф активного договора находится по точному `OfferId` (период публикации + ID предложения). Каталог с ID `cargo-pier` и `special/cargo-pier` не ломает снимок доски и расторжение.
- AC-02. Карточка доступного заказа при ненулевом долге не выдаёт сумму без удержания долга за чистый доход: подпись или значение явно отражает долговое удержание, в русской и английской локали с паритетом плейсхолдеров.
- AC-03. `EstimateBeaconRange` возвращает `null` вместо исключения при расстояниях вне диапазона `decimal` и при переполнении суммы.
- AC-04. Тест уровня `AuroraShopScreen` проверяет Escape и двойной клик в подтверждении расторжения по числу реально отправленных команд.
- AC-05. Тест уровня `AuroraShopScreen` воспроизводит смену платформы и нажатие замены до перерисовки: команда для прежней платформы не создаётся.

## Non-goals

Изменение формата сохранений, экономических чисел каталога AuroraV2 и правил расторжения.

## Dependencies

EP-0059 завершён (`38a96e291`). EP-0060 изменил `AuroraShopScreen.cs` после EP-0059 — работать от текущего HEAD.

## Approved ticket map

| Тикет | Слой | Зависит от | Покрытие |
|---|---|---|---|
| [Искать штраф по точному OfferId](../Done/EP-maintenance-US-0100-ep59-review/EP-maintenance-US-0100-ep59-review-TK-0001-penalty/EP-maintenance-US-0100-ep59-review-TK-0001-penalty.md) | engine | — | AC-01 |
| [Учесть долг в подписи чистого дохода заказа](../Done/EP-maintenance-US-0100-ep59-review/EP-maintenance-US-0100-ep59-review-TK-0002-debt/EP-maintenance-US-0100-ep59-review-TK-0002-debt.md) | client | — | AC-02 |
| [Возвращать null при переполнении оценки маяка](../Done/EP-maintenance-US-0100-ep59-review/EP-maintenance-US-0100-ep59-review-TK-0003-overflow/EP-maintenance-US-0100-ep59-review-TK-0003-overflow.md) | engine | — | AC-03 |
| [Проверить Escape и двойной клик расторжения на экране](../Done/EP-maintenance-US-0100-ep59-review/EP-maintenance-US-0100-ep59-review-TK-0004-cancel-input/EP-maintenance-US-0100-ep59-review-TK-0004-cancel-input.md) | client tests | — | AC-04 |
| [Воспроизвести смену платформы до перерисовки](../Done/EP-maintenance-US-0100-ep59-review/EP-maintenance-US-0100-ep59-review-TK-0005-platform/EP-maintenance-US-0100-ep59-review-TK-0005-platform.md) | client tests | — | AC-05 |

## Gaps and backlog

Находки 1–3 подтверждены по коду `38a96e291`; 4–5 — по описанию ревью.

## Completion evidence

Заполняется при выполнении.
