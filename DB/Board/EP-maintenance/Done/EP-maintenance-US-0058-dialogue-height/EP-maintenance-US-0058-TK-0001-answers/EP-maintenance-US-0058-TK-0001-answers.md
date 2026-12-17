---
epic: EP-maintenance
story: EP-maintenance-US-0058-dialogue-height
ticket: EP-maintenance-US-0058-TK-0001-answers
stage: done
layer: Client
depends_on: []
files_touched:
  - src/DeepSpaceSaga.Client/UI/Screens/Dialogue/ComicPanel.cs
  - src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DialogueScreen.cs
  - tests/DeepSpaceSaga.Client.Tests/Aurora/ComicDialogueTests.cs
  - tests/DeepSpaceSaga.Client.Tests/Aurora/Ep0053Us0002Tk0004Tests.cs
---

# Расширять окно комикса вниз без изменения изображения

[История](../EP-maintenance-US-0058-dialogue-height.md)

Сохранить геометрию одной кнопки и фиксированную границу сцены. Рисование, наведение, выбор, отмена и прокрутка используют одну геометрию. Проверить попиксельное совпадение сцены, размеры, доступность кнопок на узком окне и переходы в DeepSpaceSaga.Client.Tests.

Готово. 38 тестов клиента прошли в Release. Сравнены пиксели сцены при 1–3 ответах на пяти разрешениях. Проверены клики, прокрутка и отмена на компактном и расширенном макетах.

[Отчёт и кадры](D:/DeepSpaceSaga/artifacts/validation/m10-skills/20261217-01/report.md)
