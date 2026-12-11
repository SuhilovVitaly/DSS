---
epic: EP-maintenance
story: EP-maintenance-US-0038-portrait-atlas-cleanup
ticket: EP-maintenance-US-0038-TK-0001-remove-w9-w10-sheets
title: Удаление папок атласов W9 и W10
stage: done
layer: client
depends_on: []
serves: [AC-1, AC-2]
created: 2026-12-11T07:06:27Z
revision: 1
---

# Удаление папок атласов W9 и W10

## Why

Атласы занимают 244,0 МБ в дереве Git. Убираем их по прямому поручению владельца DSS.

## Code context

- Область удаления — папки `_sheets` в `src/DeepSpaceSaga.Client/Images/Persons/W9` и `src/DeepSpaceSaga.Client/Images/Persons/W10`.
- `DialoguePortraitComposer.Compose` в `src/DeepSpaceSaga.Client/UI/Portraits/DialoguePortraitComposer.cs:25` принимает путь к индивидуальному кадру W10.
- Тестовый проект — `tests/DeepSpaceSaga.Client.Tests`.

## Проверка

- В обоих деревьях осталось 0 папок `_sheets`.
- В изменениях игровых файлов ровно 600 удалений, все внутри `_sheets`. W9 — 297 файлов и 118 843 894 байта. W10 — 303 файла и 125 163 955 байт.
- 438 незакоммиченных файлов вынесены в восстановимую копию вне репозитория.
- MSBuild включает PNG W9 и W10 в копирование в выходной каталог. В вычисленном списке 3159 PNG и 0 файлов из `_sheets`.
- Сборка клиента и тестового проекта прошла. Headless-прогон `DialogueScreenTests`, `DialoguePortraitComposerTests` и `PilotPortraitCatalogTests` прошёл 29 из 29 тестов.
