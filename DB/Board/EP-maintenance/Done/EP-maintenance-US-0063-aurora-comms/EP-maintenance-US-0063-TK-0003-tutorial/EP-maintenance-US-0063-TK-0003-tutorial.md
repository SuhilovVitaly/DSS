---
epic: EP-maintenance
story: EP-maintenance-US-0063-aurora-comms
ticket: EP-maintenance-US-0063-TK-0003-tutorial
title: Обучение стыковке через боевую панель связи
stage: done
approval_kind: workflow
layer: client
depends_on: [EP-maintenance-US-0063-TK-0002-lines]
files_touched: 5
serves: [AC3, AC5]
created: 2026-12-17T08:01:00Z
revision: 2
---

# Обучение стыковке через боевую панель связи

## Why
[История](../EP-maintenance-US-0063-aurora-comms.md), AC3.

## Decisions
Вера Лисова ведёт обучение. Персонал носит третий комплект. Рафаэль использует новый мужской портрет.

## Assumptions
Использовать поставляемые архивы M10 и W10, существующие команды и журнал связи.

## Code context
| Файл | Область |
|---|---|
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.cs` | Обучение стыковке через боевую панель связи |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.AuroraDock.cs` | Обучение стыковке через боевую панель связи |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/DockingTutorial.cs` | Обучение стыковке через боевую панель связи |
| `src/DeepSpaceSaga.Client/UI/SkiaWindow.cs` | Обучение стыковке через боевую панель связи |
| `tests/DeepSpaceSaga.Client.Tests/Aurora/DockingTutorialTests.cs` | Проверка AC3 |

## Public API after the change
Без изменений.

## Implementation steps
AC5. На паузе и при промежуточных скоростях выделять 100× до первого контакта. Исключить дублирование старой подсказки. Проверить переход к зоне и возврат к 1× при манёвре.

В CurrentDockHint учитывать подход и реальное состояние манёвра. Переиспользовать TutorialCommsPanel, TutorialJournal, TutorialHighlight и офицера battle-tutorial.json. Подключить ввод, настройку профиля, освобождение портрета. Проверить смену этапов, H, Esc, кнопки и выделение.

## Out of scope
Сохранения, механика боя и перелёта, изменение изображений.

## Invariants
Решения о перемещении и доступе принимает движок. Подтверждение текста не выполняет команд.

## Tests
`dotnet test tests/DeepSpaceSaga.Client.Tests -c Release --artifacts-path D:/DeepSpaceSaga/artifacts/validation/aurora-comms/20261217-0801-724c/build --results-directory D:/DeepSpaceSaga/artifacts/validation/aurora-comms/20261217-0801-724c/verified --filter "FullyQualifiedName~DockingTutorialTests|FullyQualifiedName~TutorialCommsPanelTests|FullyQualifiedName~TutorialJournalTests|FullyQualifiedName~TutorialHintsToggleTests|FullyQualifiedName~TutorialHighlightTests|FullyQualifiedName~DockingZoneTests"`. Лимит дерева процессов 300000 мс.

## Definition of Done
AC3 проверен, сборка и git diff --check проходят.

## Self-containment check
Область, зависимости и тесты заданы.

## Результат
Проверены подсветка, переходы, журнал, ввод и сохранение настройки. [Карта](D:/DeepSpaceSaga/artifacts/validation/aurora-comms/20261217-0801-724c/verified/dock-1280-100.png). [62 из 62 проверок Release](D:/DeepSpaceSaga/artifacts/validation/aurora-comms/20261217-0801-724c/verified/tests.trx). git diff --check прошёл.

AC5 выполнен. Проверены подсветка 100× на паузе, промежуточная скорость, нажатие 100×, отсутствие тяги и возврат к 1× при синхронизации. [30 проверок Release](D:/DeepSpaceSaga/artifacts/validation/aurora-speed/20261217-081824/run/tests.trx) прошли, git diff --check без ошибок.
