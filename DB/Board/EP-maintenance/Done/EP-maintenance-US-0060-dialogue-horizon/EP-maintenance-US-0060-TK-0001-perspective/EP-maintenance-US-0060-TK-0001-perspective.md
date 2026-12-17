---
epic: EP-maintenance
story: EP-maintenance-US-0060-dialogue-horizon
ticket: EP-maintenance-US-0060-TK-0001-perspective
stage: done
layer: Client
depends_on: []
files_touched:
  - src/DeepSpaceSaga.Client/UI/Screens/Dialogue/ComicPanel.cs
  - tests/DeepSpaceSaga.Client.Tests/Aurora/ComicDialogueTests.cs
  - src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DialogueScreen.cs
  - tools/DeepSpaceSaga.DialogueEditor/ScenePreview.cs
---

# Перспектива интерьеров AuroraV2

[История](../EP-maintenance-US-0060-dialogue-horizon.md)

Настроить кадрирование комнаты допроса, мостика, офиса и шаттла по уровню глаз W10/M10. В двух половинах кадра использовать общую перспективу. Передать идентификатор фона из игры и редактора в ComicPanel. Учитывать размер портретов под длинной репликой. Сохранить пропорции, кнопки, портреты, отдельные иллюстрации, журнал и исходные ресурсы.

Проверить совпадение высоты горизонта в обеих панелях, заполнение кадра и неизменность при смене числа ответов. Выполнить тесты клиента и редактора в Release. Визуально проверить допрос и мостик через Skia.

Готово. В четырёх интерьерах настроена общая перспектива на уровне глаз. В Release прошли 42 проверки клиента и 8 проверок редактора. Кадры проверены через Skia без запуска окна игры. [Отчёт и сравнение](D:/DeepSpaceSaga/artifacts/validation/dialogue-horizon/20261217-01/report.md)
