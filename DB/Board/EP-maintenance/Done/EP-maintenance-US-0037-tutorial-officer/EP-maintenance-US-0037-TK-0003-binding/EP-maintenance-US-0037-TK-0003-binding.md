---
ticket: EP-maintenance-US-0037-TK-0003
story: EP-maintenance-US-0037
stage: done
layer: client
files_touched: 5
---

# Выбор лица по члену экипажа

Выбирать изображение по ID офицера из состава корабля при открытии урока. При отсутствии привязки использовать объявленный в сценарии портрет. Проверить повторное открытие.

## Code context

- `src/DeepSpaceSaga.Client/UI/Screens/Tutorial/TutorialScript.cs`
- `src/DeepSpaceSaga.Client/UI/Screens/Tutorial/TutorialScriptLoader.cs`
- `src/DeepSpaceSaga.Client/UI/Screens/Tutorial/TutorialSession.cs`
- `src/DeepSpaceSaga.Client/UI/SkiaWindow.cs`
- `tests/DeepSpaceSaga.Client.Tests/Tutorial/TutorialContentTests.cs`

## Приёмка

Проверить штатный сценарий, панель урока и связанные тесты клиента.

Проверки нового портрета, выбора офицера по ID, локалей и открытия панели прошли. В выборке 99/106. Семь сбоев воспроизведены с теми же сообщениями на сборке до правки (резерв кают, финальные реплики и их перенос). [Панель](D:/DeepSpaceSaga/artifacts/validation/tutorial-officer/20261208-01a25522/tutorial-panel.png), [результаты](D:/DeepSpaceSaga/artifacts/validation/tutorial-officer/20261208-01a25522/tutorial.trx), [сравнение](D:/DeepSpaceSaga/artifacts/validation/tutorial-officer/20261208-01a25522/baseline.trx).
