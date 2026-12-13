---
epic: EP-0048-aurora-system
story: EP-0048-US-0006-documentation
ticket: EP-0048-US-0006-TK-0003-review-sync
title: Сверить контракты после ревью
stage: implemented
approval_kind: workflow
layer: docs
depends_on: [EP-0048-US-0006-TK-0002-board]
files_touched: 5
serves: [AC-01, AC-02, AC-03]
---

# Сверить контракты после ревью

## Why

[AC-01, AC-02, AC-03](../EP-0048-US-0006-documentation.md). Исправлены выбор уникального владельца, подпись кнопки и численность экипажа, проверка сохранённого входа и подтверждение маршрута.

## Decisions

Отдельное исправление после a8a3215b78b0fd5c35122fe9ebd8f65f931600cf по разделу 3 промта.

## Assumptions

Сохранить прежние проверки и их критерии.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `DB/Board/EP-0048-aurora-system/FinalValidation.md` | См. воспроизведение | Сверить итоговые контракты, навигацию и граф |
| `DB/Documentation/02-FirstRelease/Screens/ScenarioSelect.md` | См. воспроизведение | Сверить итоговые контракты, навигацию и граф |
| `DB/Documentation/04-Engineering/ApproachRoutes.md` | См. воспроизведение | Сверить итоговые контракты, навигацию и граф |
| `DB/Board/EP-0048-aurora-system/DocumentationImpact.md` | См. воспроизведение | Сверить итоговые контракты, навигацию и граф |
| `DB/Board/EP-0048-aurora-system/Tickets.md` | См. воспроизведение | Сверить итоговые контракты, навигацию и граф |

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
