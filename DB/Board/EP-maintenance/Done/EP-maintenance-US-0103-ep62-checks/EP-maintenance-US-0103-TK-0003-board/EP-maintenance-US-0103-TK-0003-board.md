---
epic: EP-maintenance
story: EP-maintenance-US-0103-ep62-checks
ticket: EP-maintenance-US-0103-TK-0003-board
title: "Согласовать статусы девяти историй EP-0062"
stage: implemented
approval: workflow
layer: board
test_project: null
files_touched: 9
depends_on: [EP-maintenance-US-0103-TK-0002-screen]
serves: [AC-03]
---
# Согласовать статусы девяти историй EP-0062

## Why

P3-02 · [EP-0062-US-0010](../../../../EP-0062-aurora-manual-docking/Documentation.md). В US-0001–0009 при stage implemented осталось implementation not_started. Согласовать метаданные с реестром, сохранив открытую операторскую приёмку.

## Decisions

«Исправь все замечания по результатам ревью EP-0062 в автономном режиме. На каждое исправление заведи отдельный тикет, сделай коммит и пуш. После завершения проведи повторное ревью. На коммит и пуш у тебя есть разрешение»

## Assumptions

Срез b868654d2 служит основанием для проверки регрессий. Работа ведётся в текущей ветке эпика.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `DB/Board/EP-0062-aurora-manual-docking/EP-0062-US-0001-port-guidance/EP-0062-US-0001-port-guidance.md` | P3-02 на b868654d2 | Согласовать статусы девяти историй EP-0062 |
| `DB/Board/EP-0062-aurora-manual-docking/EP-0062-US-0002-assigned-airlock/EP-0062-US-0002-assigned-airlock.md` | P3-02 на b868654d2 | Согласовать статусы девяти историй EP-0062 |
| `DB/Board/EP-0062-aurora-manual-docking/EP-0062-US-0003-translation/EP-0062-US-0003-translation.md` | P3-02 на b868654d2 | Согласовать статусы девяти историй EP-0062 |
| `DB/Board/EP-0062-aurora-manual-docking/EP-0062-US-0004-roll-match/EP-0062-US-0004-roll-match.md` | P3-02 на b868654d2 | Согласовать статусы девяти историй EP-0062 |
| `DB/Board/EP-0062-aurora-manual-docking/EP-0062-US-0005-flight-guidance/EP-0062-US-0005-flight-guidance.md` | P3-02 на b868654d2 | Согласовать статусы девяти историй EP-0062 |
| `DB/Board/EP-0062-aurora-manual-docking/EP-0062-US-0006-capture/EP-0062-US-0006-capture.md` | P3-02 на b868654d2 | Согласовать статусы девяти историй EP-0062 |
| `DB/Board/EP-0062-aurora-manual-docking/EP-0062-US-0007-failed-approach/EP-0062-US-0007-failed-approach.md` | P3-02 на b868654d2 | Согласовать статусы девяти историй EP-0062 |
| `DB/Board/EP-0062-aurora-manual-docking/EP-0062-US-0008-return-assist/EP-0062-US-0008-return-assist.md` | P3-02 на b868654d2 | Согласовать статусы девяти историй EP-0062 |
| `DB/Board/EP-0062-aurora-manual-docking/EP-0062-US-0009-resume/EP-0062-US-0009-resume.md` | P3-02 на b868654d2 | Согласовать статусы девяти историй EP-0062 |

## Public API after the change

No API change

## Implementation steps

В US-0001–0009 при stage implemented осталось implementation not_started. Согласовать метаданные с реестром, сохранив открытую операторскую приёмку.

## Out of scope

Прочие сценарии, изменение экономики и операторская приёмка.

## Invariants

Проверка и расчёт принадлежат движку (DB/Documentation/01-Requirements/EngineRequirements.md:70). Сохраняется прежний слот при ошибке загрузки (там же, строка 18).

## Tests

Сверить девять пар статусов, operator_acceptance и ссылки Board.

```powershell
git diff --check && git diff --stat
```

## Definition of Done

AC-03 выполнен, проверены указанные файлы и git diff --check. Результат зафиксирован перед публикацией.

## Self-containment check

Область ограничена таблицей, требуемый результат и проверка заданы выше.

## Проверка

Сверены 9 пар статусов, открытое визирование и ссылки на документы EP-0062. В diff только девять изменений implementation и документы этой задачи. Проверка git diff --check перед коммитом.
