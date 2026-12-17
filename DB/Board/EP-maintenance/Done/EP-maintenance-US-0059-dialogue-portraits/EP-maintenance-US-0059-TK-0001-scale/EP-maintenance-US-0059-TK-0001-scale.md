---
epic: EP-maintenance
story: EP-maintenance-US-0059-dialogue-portraits
ticket: EP-maintenance-US-0059-TK-0001-scale
stage: done
layer: Client
depends_on: []
files_touched:
  - src/DeepSpaceSaga.Client/UI/Screens/Dialogue/ComicPanel.cs
  - tests/DeepSpaceSaga.Client.Tests/Aurora/ComicDialogueTests.cs
---

# Пропорционально увеличить персонажей в ComicPanel

[История](../EP-maintenance-US-0059-dialogue-portraits.md)

В общем рендерере игры и редактора увеличить погрудные портреты, которые сейчас занимают около половины высоты сцены. Сохранить нижний край, зеркальное отражение, пропорции и единую крупность при смене говорящего. Развести лица и текст, в том числе для длинных реплик над портретом. Сохранить исходные PNG, размеры диалога, фон и кнопки.

Проверить в DeepSpaceSaga.Client.Tests одинаковый масштаб героев по обе стороны, пропорции, видимую высоту и неизменность при смене числа ответов. Сравнить кадр допроса Эймер и Марека до и после. Проверить длинные тексты AuroraV2 на двух языках и предпросмотр редактора в DeepSpaceSaga.DialogueEditor.Tests.

Готово. Размер погрудных портретов увеличен на 34,6% с учётом места под текстом. В Release прошли 38 тестов клиента и 8 тестов редактора. Проверены кадры допроса и первого контакта без запуска игрового окна. [Отчёт и сравнение](D:/DeepSpaceSaga/artifacts/validation/dialogue-portraits/20261217-01/report.md)
