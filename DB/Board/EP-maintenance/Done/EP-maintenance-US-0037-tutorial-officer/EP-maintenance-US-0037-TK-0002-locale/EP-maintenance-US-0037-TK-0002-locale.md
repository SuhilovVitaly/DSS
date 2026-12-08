---
ticket: EP-maintenance-US-0037-TK-0002
story: EP-maintenance-US-0037
stage: done
layer: content-data
files_touched: 4
---

# Имя инструктора в обеих локалях

Показать имя Веры Лисовой в заголовке урока. Сверить с данными корабля.

## Code context

- `src/DeepSpaceSaga.Client/Data/Locale/Russian.json`
- `src/DeepSpaceSaga.Client/Data/Locale/English.json`
- `tests/DeepSpaceSaga.Client.Tests/Carrier/Ep0029Us0011Tk0003Tests.cs`
- `tests/DeepSpaceSaga.Client.Tests/Tutorial/TutorialContentTests.cs`

## Приёмка

Проверить штатный сценарий, панель урока и связанные тесты клиента.

Проверки нового портрета, выбора офицера по ID, локалей и открытия панели прошли. В выборке 99/106. Семь сбоев воспроизведены с теми же сообщениями на сборке до правки (резерв кают, финальные реплики и их перенос). [Панель](D:/DeepSpaceSaga/artifacts/validation/tutorial-officer/20261208-01a25522/tutorial-panel.png), [результаты](D:/DeepSpaceSaga/artifacts/validation/tutorial-officer/20261208-01a25522/tutorial.trx), [сравнение](D:/DeepSpaceSaga/artifacts/validation/tutorial-officer/20261208-01a25522/baseline.trx).
