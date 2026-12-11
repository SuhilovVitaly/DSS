---
epic: EP-0045-tetrarch-portrait-studio
story: EP-0045-US-0002-workbench
ticket: EP-0045-US-0002-TK-0002-composer
implementation_status: delivered_for_acceptance
layer: tooling
---
# Подключить библиотеку и редактирование персонажей

## Результат и приёмка

Конструктор читает собственные паспорта, размещает слои целочисленным сдвигом, даёт выбрать детали и цвета, хранит историю и коллекцию, экспортирует PNG. Проверка на техническом наборе не закрывает художественную приёмку.

[Контракт](../../Specification.md) · [История](../EP-0045-US-0002-workbench.md)

## Code context

- `tools/Tetrarch.FaceStudio/Composer.cs`
- `tools/Tetrarch.FaceStudio/CharacterEditor.cs`
- `tools/Tetrarch.FaceStudio/Collection.cs`
- `tools/Tetrarch.FaceStudio/Studio.cs`
- `tools/Tetrarch.FaceStudio/Checks.cs`

Проверка — выделенный режим `--check` нового инструмента, сопоставление с данным мастер-холстом и визуальный просмотр.
