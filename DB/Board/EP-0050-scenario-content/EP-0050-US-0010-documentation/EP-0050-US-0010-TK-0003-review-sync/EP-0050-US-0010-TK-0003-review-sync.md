---
epic: EP-0050-scenario-content
story: EP-0050-US-0010-documentation
ticket: EP-0050-US-0010-TK-0003-review-sync
title: Сверить контракты после ревью
stage: implemented
approval_kind: workflow
layer: docs
depends_on: [EP-0050-US-0010-TK-0002-board]
files_touched: 6
serves: [AC-01, AC-02]
---

# Сверить контракты после ревью

## Why

[AC-01, AC-02](../EP-0050-US-0010-documentation.md). Изменились правила событий, проверки текста и продолжения.

## Decisions

Отдельное исправление после c5deb152a7e401e2e8c2c4c360a61ac30e7c8f87 по разделу 3 промта.

## Assumptions

Сохранить прежние проверки и их критерии.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `DB/Board/EP-0050-scenario-content/FinalValidation.md` | См. воспроизведение | Сверить итоговые контракты, навигацию и граф |
| `DB/Documentation/04-Engineering/DemoStory.md` | См. воспроизведение | Сверить итоговые контракты, навигацию и граф |
| `DB/Documentation/04-Engineering/DemoLocalization.md` | См. воспроизведение | Сверить итоговые контракты, навигацию и граф |
| `DB/Documentation/04-Engineering/SaveFormat.md` | См. воспроизведение | Сверить итоговые контракты, навигацию и граф |
| `DB/Board/EP-0050-scenario-content/DocumentationImpact.md` | См. воспроизведение | Сверить итоговые контракты, навигацию и граф |
| `DB/Board/EP-0050-scenario-content/Tickets.md` | См. воспроизведение | Сверить итоговые контракты, навигацию и граф |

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

Согласованы правила продолжения, выбора финала, обработки боя и переводов. Повторно построен и проверен граф. Учтено 50 тикетов.

Сверены ссылки, содержание, JSON-примеры при наличии и git diff --cached --check. Программные проверки к изменениям Markdown неприменимы. Проверка документов завершена. Программные тесты неприменимы. [Реестр](../../Execution.md).
