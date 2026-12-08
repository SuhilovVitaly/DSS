---
ticket: EP-maintenance-US-0034-TK-0001
story: EP-maintenance-US-0034
stage: done
layer: Client
files_touched: 3
---

# Диалоговые портреты W4/M4

Диалоги показывают выбранную голову и детерминированный костюм в штатном компоновщике, включая старые сохранения.

## Code context

- `src/DeepSpaceSaga.Client/UI/Portraits/DialoguePortraitComposer.cs`
- `tests/DeepSpaceSaga.Client.Tests/DialoguePortraitComposerTests.cs`
- `DB/Documentation/06-Tooling/ThreeQuarterCharacterSkinTone.md`

## Проверка

Сравнить кадры диалога со штатной сборкой мастерской.

Выполнено. Общий прогон четырёх групп тестов клиента: 25/25. Чистая Release-публикация содержит W4/M4; каталог ModularCrew и таблица назначений отсутствуют.
