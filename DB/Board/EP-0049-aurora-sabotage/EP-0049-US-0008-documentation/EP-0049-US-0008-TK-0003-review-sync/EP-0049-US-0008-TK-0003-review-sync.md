---
epic: EP-0049-aurora-sabotage
story: EP-0049-US-0008-documentation
ticket: EP-0049-US-0008-TK-0003-review-sync
title: Сверить контракты после ревью
stage: implemented
approval_kind: workflow
layer: docs
depends_on: [EP-0049-US-0008-TK-0002-board]
files_touched: 5
serves: [AC-01, AC-02, AC-03]
---

# Сверить контракты после ревью

## Why

[AC-01, AC-02, AC-03](../EP-0049-US-0008-documentation.md). Уточнены разделение точек одного запуска и четверти физических миллисекунд, проверена доступность 2×. После ревью проверены также блокировка ввода, двигатель шаттла и отказ испорченному кадру.

## Decisions

Отдельное исправление после 69a01941cdf314b4ea6d26f58a8ae68bd369c4dc по разделу 3 промта.

## Assumptions

Сохранить прежние проверки и их критерии.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `DB/Board/EP-0049-aurora-sabotage/FinalValidation.md` | См. воспроизведение | Сверить итоговые контракты, навигацию и граф |
| `DB/Documentation/04-Engineering/SaveFormat.md` | См. воспроизведение | Сверить итоговые контракты, навигацию и граф |
| `DB/Documentation/04-Engineering/DemoCampaign.md` | См. воспроизведение | Сверить итоговые контракты, навигацию и граф |
| `DB/Board/EP-0049-aurora-sabotage/DocumentationImpact.md` | См. воспроизведение | Сверить итоговые контракты, навигацию и граф |
| `DB/Board/EP-0049-aurora-sabotage/Tickets.md` | См. воспроизведение | Сверить итоговые контракты, навигацию и граф |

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
