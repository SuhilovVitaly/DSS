---
ticket: EP-maintenance-US-0037-TK-0004
story: EP-maintenance-US-0037
stage: done
layer: client
files_touched: 2
---

# Кадрирование лица в панели связи

Сохранить размер аватара и рассчитать область лица по размерам исходного портрета. Проверить панель на реальном W10 PNG.

## Code context

- `src/DeepSpaceSaga.Client/UI/Screens/Tutorial/TutorialCommsPanel.cs`
- `tests/DeepSpaceSaga.Client.Tests/Tutorial/TutorialCommsPanelTests.cs`

## Приёмка

Проверить штатный сценарий, панель урока и связанные тесты клиента.

Проверки нового портрета, выбора офицера по ID, локалей и открытия панели прошли. В выборке 99/106. Семь сбоев воспроизведены с теми же сообщениями на сборке до правки (резерв кают, финальные реплики и их перенос). [Панель](D:/DeepSpaceSaga/artifacts/validation/tutorial-officer/20261208-01a25522/tutorial-panel.png), [результаты](D:/DeepSpaceSaga/artifacts/validation/tutorial-officer/20261208-01a25522/tutorial.trx), [сравнение](D:/DeepSpaceSaga/artifacts/validation/tutorial-officer/20261208-01a25522/baseline.trx).
