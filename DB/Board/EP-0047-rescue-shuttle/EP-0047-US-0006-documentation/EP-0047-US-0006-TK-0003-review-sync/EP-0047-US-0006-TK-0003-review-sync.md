---
epic: EP-0047-rescue-shuttle
story: EP-0047-US-0006-documentation
ticket: EP-0047-US-0006-TK-0003-review-sync
title: Сверить контракты после ревью
stage: implemented
approval_kind: workflow
layer: docs
depends_on: [EP-0047-US-0006-TK-0002-board]
files_touched: 6
serves: [AC-01, AC-02, AC-03]
---

# Сверить контракты после ревью

## Why

[AC-01, AC-02, AC-03](../EP-0047-US-0006-documentation.md). Уточнены вид карты при штатном размере, распределение стоимости топлива и проверка скорости при загрузке.

## Decisions

Отдельное исправление после a4b5872d8bddcfdc44d03e7f457a35314dfab582 по разделу 3 промта.

## Assumptions

Сохранить прежние проверки и их критерии.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `DB/Board/EP-0047-rescue-shuttle/FinalValidation.md` | См. воспроизведение | Сверить итоговые контракты, навигацию и граф |
| `DB/Documentation/02-FirstRelease/Screens/GameSession.md` | См. воспроизведение | Сверить итоговые контракты, навигацию и граф |
| `DB/Documentation/02-FirstRelease/Mechanics/Fuel.md` | См. воспроизведение | Сверить итоговые контракты, навигацию и граф |
| `DB/Documentation/04-Engineering/SaveFormat.md` | См. воспроизведение | Сверить итоговые контракты, навигацию и граф |
| `DB/Board/EP-0047-rescue-shuttle/DocumentationImpact.md` | См. воспроизведение | Сверить итоговые контракты, навигацию и граф |
| `DB/Board/EP-0047-rescue-shuttle/Tickets.md` | См. воспроизведение | Сверить итоговые контракты, навигацию и граф |

## Public API after the change

Без изменений.

## Implementation steps

Сверить итоговые контракты, навигацию и граф

## Out of scope

Несвязанные изменения поведения.

## Invariants

Сохранить независимые проверки исходных данных.

## Tests

ImpactReview, BoardTrace. Лимит 300000 мс. TRX в validation.

## Definition of Done

Воспроизведение устранено. Повторены проверки истории.

## Self-containment check

Источники и тесты доступны в checkout.

## Реализация

Проверены ссылки, требования, реестр AC и коммитов, рабочее дерево и граф. Последняя публикация добавляется в реестр при сверке истории.

Сверены ссылки, содержание, JSON-примеры при наличии и git diff --cached --check. Программные проверки к изменениям Markdown неприменимы. Проверка документов завершена. Программные тесты неприменимы. [Реестр](../../Execution.md).
