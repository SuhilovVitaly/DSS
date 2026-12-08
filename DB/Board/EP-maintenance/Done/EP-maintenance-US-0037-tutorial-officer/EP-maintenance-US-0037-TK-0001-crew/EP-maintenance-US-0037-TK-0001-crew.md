---
ticket: EP-maintenance-US-0037-TK-0001
story: EP-maintenance-US-0037
stage: done
layer: content-data
files_touched: 4
---

# Портрет Веры в экипаже и сценарии обучения

Связать инструктора с CHR-PLAYER-DEFENSE и указать штатный кадр Vera_Lisova/IVORYFLIGHT. Сохранить идентификаторы экипажа и назначения.

## Code context

- `src/DeepSpaceSaga.Client/Data/Ships/starter-carrier.json`
- `src/DeepSpaceSaga.Client/Data/Tutorial/battle-tutorial.json`
- `tests/DeepSpaceSaga.Client.Tests/Carrier/Ep0029Us0011Tk0002Tests.cs`
- `tests/DeepSpaceSaga.Client.Tests/Carrier/Ep0029Us0013Tk0002Tests.cs`

## Приёмка

Проверить штатный сценарий, панель урока и связанные тесты клиента.

Проверки нового портрета, выбора офицера по ID, локалей и открытия панели прошли. В выборке 99/106. Семь сбоев воспроизведены с теми же сообщениями на сборке до правки (резерв кают, финальные реплики и их перенос). [Панель](D:/DeepSpaceSaga/artifacts/validation/tutorial-officer/20261208-01a25522/tutorial-panel.png), [результаты](D:/DeepSpaceSaga/artifacts/validation/tutorial-officer/20261208-01a25522/tutorial.trx), [сравнение](D:/DeepSpaceSaga/artifacts/validation/tutorial-officer/20261208-01a25522/baseline.trx).
