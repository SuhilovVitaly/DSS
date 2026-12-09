---
ticket: EP-maintenance-US-0036-TK-0001
story: EP-maintenance-US-0036
stage: done
layer: contracts
files_touched: 2
---

# Фон узла в снимке диалога

Добавить необязательное имя файла фона. Проверить передачу через JSON.

## Code context

- `src/DeepSpaceSaga.Contracts/DialogueState.cs`
- `tests/DeepSpaceSaga.Contracts.Tests/DialogueContractTests.cs`

## Приёмка

Проверить передачу настройки из JSON до экрана на реальных данных пролога и штатный фон у диалога с пропущенным полем.

Передача имени фона в снимке проверена через JSON. [3 теста контрактов](D:/DeepSpaceSaga/artifacts/validation/dialogue-background/20261208-01a25522/Contracts.trx).
