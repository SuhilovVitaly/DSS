---
epic: EP-maintenance
story: EP-maintenance-US-0044-comic
ticket: EP-maintenance-US-0044-TK-0003-panels
title: "Вывести комикс с прокруткой, подписями, выбором ответа и прежним вводом"
stage: done
approval_kind: workflow
layer: client
depends_on: [EP-maintenance-US-0044-TK-0002-binding]
files_touched: 5
serves: [AC-3]
created: 2026-12-15T10:33:55.117Z
revision: 1
---

# Вывести комикс с прокруткой, подписями, выбором ответа и прежним вводом

## Why
[Комикс для сюжетных диалогов](../EP-maintenance-US-0044-comic.md), AC-3. Связано с [EP-0053](../../../../EP-0053-aurora-chapter-one/Documentation.md).

## Decisions
Сохранить стиль засады у маяка.

## Assumptions
Без настройки доступен один говорящий.

## Code context
| Файл | Изменение |
|---|---|
| `src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DialogueScreen.cs` | Вывести комикс с прокруткой, подписями, выбором ответа и прежним вводом |
| `src/DeepSpaceSaga.Client/UI/Screens/Dialogue/ComicPanel.cs` | Вывести комикс с прокруткой, подписями, выбором ответа и прежним вводом |
| `src/DeepSpaceSaga.Client/UI/Screens/Dialogue/SabotageStoryboard.cs` | Вывести комикс с прокруткой, подписями, выбором ответа и прежним вводом |
| `tests/DeepSpaceSaga.Client.Tests/Aurora/ComicDialogueTests.cs` | Проверить результат |
| tests/DeepSpaceSaga.Client.Tests/Aurora/Ep0053Us0002Tk0004Tests.cs | Ввод на кнопке новой композиции |

## Public API after the change
Опциональные поля узла comic и listenerId относятся к представлению. Слот сохраняет прежний формат.

## Implementation steps
Вывести комикс с прокруткой, подписями, выбором ответа и прежним вводом. Проверить совместимость с прежними сценами.

## Out of scope
Изменение сюжета и последствий ответов.

## Invariants
Состояние подтверждает Engine.

## Tests
DeepSpaceSaga.Client.Tests, фильтр Comic или Dialogue, лимит дерева процессов 300000 мс. Вывод в каталог проверки по AGENTS.md.

## Definition of Done
Выполнен AC-3, проверены сборка и релевантные тесты. Визуальная приёмка владельцем отдельно.

## Self-containment check
Входные данные и зависимости указаны в истории и таблице файлов.

## Результат

Реализовано локально. [Проверки и кадры](D:/DeepSpaceSaga/artifacts/validation/dialogue-comic/1797330793581/Validation.md) · 18 Engine, 42 Client, 2 Contracts и 8 DialogueEditor прошли. Окно игры не запускалось. Приёмка владельцем открыта.
