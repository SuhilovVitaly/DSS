---
ticket: EP-maintenance-US-0035-TK-0001
story: EP-maintenance-US-0035
stage: done
layer: content-data
files_touched: 2
---

# Экипаж пролога

Заменить имя, пол и портрет инженера и имя и портрет оператора сканера в стартовом экипаже демо. Сохранить идентификаторы членов экипажа и назначения. Проверить имена, пути IVORYFLIGHT и предыдущую реплику при переходе между узлами.

## Code context

- `src/DeepSpaceSaga.Client/Data/Ships/demo-starter-carrier.json`
- `tests/DeepSpaceSaga.Engine.Tests/DemoEp0043Us0002Tk0003Tests.cs`

## Приёмка

Прогнать связанные тесты первого диалога из корня DSS в headless-режиме. Проверить изменения через `git diff --check`.

Три проверки `DemoEp0043Us0002Tk0003Tests` прошли. Движок вернул портреты IVORYFLIGHT из стартового экипажа для обеих реплик и перенёс Астрид в предыдущую реплику. [Результаты](D:/DeepSpaceSaga/artifacts/validation/w10-opening/20261208-01a25522/Engine-verified.trx).
