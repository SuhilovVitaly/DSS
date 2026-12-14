---
epic: EP-0053-aurora-chapter-one
story: EP-0053-US-0023-documentation
ticket: EP-0053-US-0023-TK-0003-evidence
title: "Сверить Board и навигацию"
stage: approved
approval_kind: workflow
layer: tooling
depends_on: [EP-0053-US-0023-TK-0005-world]
files_touched: 5
serves: [AC-3]
created: 2026-12-14T10:27:42Z
revision: 2
---

# Сверить Board и навигацию

## Why

[Актуальные правила, руководство редактора и проверка поставки](../EP-0053-US-0023-documentation.md). Автор находит инструкцию по созданию сцен, а игрок и разработчик — актуальные правила главы и ограничения. Владелец видит, на какой версии проверено каждое изменение.

## Decisions

«Хорошо, макет подходит. Если вопросов больше нет, оформляй в Board эпик с юзерсторисами и тикетами по всем изменениям Авроры. Редактор диалогов включи отдельной юзерстори.»

## Assumptions

Историю запусков хранить только в Board. По §6 EpicExecutionPrompt сверить весь затронутый объём проекта. См. [договорённости по реализации](../../Documentation.md#условия-реализации).

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `DB/Board/README.md` | Документ Board | Сверить Board и навигацию |
| `DB/Board/EP-0053-aurora-chapter-one/Documentation.md` | Документ Board | Сверить Board и навигацию |
| `DB/Board/EP-0053-aurora-chapter-one/Tickets.md` | Создать или дополнить при исполнении | Сверить Board и навигацию |
| `DB/Board/EP-0053-aurora-chapter-one/Execution.md` | Создать или дополнить при исполнении | Сверить Board и навигацию |
| `DB/Board/EP-0053-aurora-chapter-one/FinalValidation.md` | Создать или дополнить при исполнении | Сверить Board и навигацию |

## Public API after the change

Внешний API не меняется.

## Implementation steps

1. Сверить статусы карточек, зависимости, покрытие, SHA из Git и пути доказательств.
2. Проверить ссылки, ID и счётчики.
3. После правок обновить используемый граф проекта и описать ограничения.
4. После поздних исправлений повторить сверку.
5. Проверить переходы между всеми картами и отчётом. Не приписывать оператору приёмку. Отдельно показать непройденные ручные проверки.

## Out of scope

Историю запусков хранить только в Board. По §6 EpicExecutionPrompt сверить весь затронутый объём проекта. Границы записи определяет таблица Code context.

## Invariants

Исторические результаты сохраняются с датой и границами проверки. Требования актуализируются по факту поставки. См. DB/Board/EpicExecutionPrompt.md:117.

## Tests

**AC-3** Навигация проходит проверку, каждому критерию соответствует фактическая проверка или открытая приёмка, отчёт различает проверенную версию и опубликованную вершину.

Содержательная проверка US-0023-TK-0003 по критерию выше. Сверить локальные ссылки, заголовки и ID с картой влияния. Изменяются только Markdown-файлы, сборка и тестовый проект неприменимы.

~~~powershell
rg -n "EP-0053|Аврора|aurora|DialogueEditor" DB/Board/EP-0053-aurora-chapter-one DB/Documentation
git diff --check HEAD -- DB/Board/README.md DB/Board/EP-0053-aurora-chapter-one/Documentation.md DB/Board/EP-0053-aurora-chapter-one/Tickets.md DB/Board/EP-0053-aurora-chapter-one/Execution.md DB/Board/EP-0053-aurora-chapter-one/FinalValidation.md
~~~

## Definition of Done

- Выполнены все шаги в пределах Code context и соблюдены инварианты.
- Подтверждён AC-3. Навигация проходит проверку, каждому критерию соответствует фактическая проверка или открытая приёмка, отчёт различает проверенную версию и опубликованную вершину.
- Содержание, ссылки и diff проверены по перечню файлов.
- Фактический результат и оставшиеся ограничения записаны в Board.

## Self-containment check

Условия и контрольные значения — [в эпике](../../Documentation.md#условия-реализации). Порядок указан в [карте истории](../EP-0053-US-0023-documentation.md#approved-ticket-map). Результат проверяется по AC-3.
