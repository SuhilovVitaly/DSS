---
epic: EP-0051-scenario-debug-points
story: EP-0051-US-0008-documentation
ticket: EP-0051-US-0008-TK-0001-contracts
title: "Сверка требований и пользовательских инструкций"
stage: approved
approval_kind: delegated-planning
layer: documentation
test_project: none
depends_on: [EP-0051-US-0001-TK-0004-console-list, EP-0051-US-0002-TK-0004-next-console, EP-0051-US-0003-TK-0002-number-command, EP-0051-US-0004-TK-0003-battle-console, EP-0051-US-0005-TK-0005-console-acceptance, EP-0051-US-0006-TK-0002-load-points, EP-0051-US-0007-TK-0002-branch-picker]
files_touched: 5
serves: [AC-01, AC-02]
created: 2026-12-12T08:53:27Z
revision: 1
---

# Сверка требований и пользовательских инструкций

## Why

[Последняя история](../EP-0051-US-0008-documentation.md) закрывает изменения в области сценарных команд DebugConsole. Сверить схема точек, next, next N и next list, семь рубежей, отказ из диалога, эталон боя, откат и защита обычных файлов.

## Decisions

Записано UTC 2026-12-12T08:53:27Z. «сделай все что считаешь правильным по результатам своего анализа - я хочу чтобы эпики были готовы к работе». Документация относится к последующему исполнению эпика.

## Assumptions

A. Перечень основан на известных контрактах. Если итоговый diff выявит новые затронутые документы, сначала зафиксировать обоснование и актуализировать карту и границы в Board по разделу 6 EpicExecutionPrompt.md. Не оставлять пропуски из-за исходного перечня.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `DB/Documentation/04-Engineering/DebugConsole.md` | `DB/Documentation/04-Engineering/DebugConsole.md:1` · # Дебаг-консоль | Сверить действующий контракт |
| `DB/Documentation/04-Engineering/SaveFormat.md` | `DB/Documentation/04-Engineering/SaveFormat.md:1` · # Сохранения и восстановление | Сверить действующий контракт |
| `DB/Documentation/02-FirstRelease/Screens/Load.md` | `DB/Documentation/02-FirstRelease/Screens/Load.md:1` · # Загрузка игры | Сверить действующий контракт |
| `DB/Documentation/04-Engineering/DemoCampaign.md` | `DB/Documentation/04-Engineering/DemoCampaign.md:1` · # Непрерывная демо-кампания | Сверить действующий контракт |
| `DB/Documentation/06-Tooling/DemoRelease.md` | `DB/Documentation/06-Tooling/DemoRelease.md:1` · # Публичная сборка и проверка демо | Сверить действующий контракт |

## Public API after the change

No API change. Только сверка с уже реализованным поведением.

## Implementation steps

1. Проверить результаты всех функциональных историй и область изменения по общему основанию ветки.
2. По полному diff эпика проверить документацию, README, инструкции в src, tests, tools, рядом с данными и графикой, нормативные требования, API, схемы и комментарии. Зафиксировать в карте влияния путь, изменение, статус и проверку для каждого совпадения. В канонических материалах привести условия, примеры и проверяемый результат из фактической версии. Сохранить историю заменённых решений.
3. Проверить критерии по источникам, отметить фактически пройденные и пропущенные проверки раздельно.

## Out of scope

Реализация функций, запуск игры и изменение исторических результатов задним числом.

## Invariants

`DB/Board/EpicExecutionPrompt.md:119–132` требует последнюю историю после функциональных. Для документационных правок не требуется запуск тестового проекта. Сохранять канонический Board и дату исторических измерений.

## Tests

ImpactReview — сверить команды, поля, единицы и ограничения с реализованными результатами функциональных историй и их проверками. Для каждого найденного документа есть изменение или проверенное объяснение его отсутствия.

```powershell
$base = git merge-base origin/main HEAD
git diff --name-status $base HEAD
git grep -n -E 'DebugPoints|DebugSaves|next list|campaign-rescue' -- '*.md' '*.cs' '*.json'
git diff --check $base
git status --short -- DB/Board/EP-0051-scenario-debug-points
```

## Definition of Done

- **AC-01.** По итоговому diff для каждой затронутой поверхности указан владелец, путь, изменение и способ проверки. Действующая документация описывает схема точек, next, next N и next list, семь рубежей, отказ из диалога, эталон боя, откат и защита обычных файлов.
- **AC-02.** Проектные инструкции и связанные документы не противоречат фактическому поведению. Датированные материалы сохраняют прежние результаты с явной ссылкой на замену.

Проверки содержания, навигации и diff выполнены. Отчёт учитывает подтверждённый результат без неподтверждённых обещаний, объём и основания всех дополнительных правок документированы.

## Self-containment check

Вход — завершённые зависимости из шапки. Известные пути и проверяемые утверждения перечислены выше. Выполняется в рамках финальной синхронизации текущего эпика.
