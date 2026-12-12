---
epic: EP-0051-scenario-debug-points
story: EP-0051-US-0008-documentation
ticket: EP-0051-US-0008-TK-0003-review-sync
title: Сверить контракты после ревью
stage: implemented
approval_kind: workflow
layer: docs
depends_on: [EP-0051-US-0008-TK-0002-board]
files_touched: 7
serves: [AC-01, AC-02, AC-03]
---

# Сверить контракты после ревью

## Why

[AC-01, AC-02, AC-03](../EP-0051-US-0008-documentation.md). После независимого ревью проверены границы рецепта боя, защита перехода при вводе, восстановление при повреждении указателя и длительность медленного подлёта.

## Decisions

Отдельное исправление после 507e051091490a556c7716d6008b3e764e1e9eaf по разделу 3 промта.

## Assumptions

Сохранить прежние проверки и их критерии.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `DB/Board/EP-0051-scenario-debug-points/FinalValidation.md` | См. воспроизведение | Сверить итоговые контракты, навигацию и граф |
| `DB/Documentation/04-Engineering/DebugConsole.md` | См. воспроизведение | Сверить итоговые контракты, навигацию и граф |
| `DB/Documentation/04-Engineering/SaveFormat.md` | См. воспроизведение | Сверить итоговые контракты, навигацию и граф |
| `DB/Documentation/04-Engineering/DemoCampaign.md` | См. воспроизведение | Сверить итоговые контракты, навигацию и граф |
| `DB/Documentation/04-Engineering/Modding.md` | См. воспроизведение | Сверить итоговые контракты, навигацию и граф |
| `DB/Board/EP-0051-scenario-debug-points/DocumentationImpact.md` | См. воспроизведение | Сверить итоговые контракты, навигацию и граф |
| `DB/Board/EP-0051-scenario-debug-points/Tickets.md` | См. воспроизведение | Сверить итоговые контракты, навигацию и граф |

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
