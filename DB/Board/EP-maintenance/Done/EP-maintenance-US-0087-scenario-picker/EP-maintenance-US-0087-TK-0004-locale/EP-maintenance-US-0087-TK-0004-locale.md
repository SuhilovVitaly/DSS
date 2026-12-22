---
ticket: EP-maintenance-US-0087-TK-0004
story: EP-maintenance-US-0087
stage: done
---

# Состояние загрузки

[История](../EP-maintenance-US-0087-scenario-picker.md) · [EP-0048](../../../../EP-0048-aurora-system/Documentation.md)

## Задача и проверка

Во время загрузки доступна отмена. При пустом каталоге показать сообщение на выбранном языке.

## Code context

- src/DeepSpaceSaga.Client/Data/Locale/English.json
- src/DeepSpaceSaga.Client/Data/Locale/Russian.json

## Результат

Добавлены русские и английские сообщения о загрузке и пустом каталоге. Проверены ключи обоих языков.

Проверка выполнена в Release. Протокол — `D:/DeepSpaceSaga/artifacts/validation/scenario-menu/20261221-151337/PickerReleaseClient.trx`.
