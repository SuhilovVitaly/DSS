---
epic: EP-maintenance
story: EP-maintenance-US-0058-dialogue-height
ticket: EP-maintenance-US-0058-TK-0002-preview
stage: done
layer: DialogueEditor
depends_on: [EP-maintenance-US-0058-TK-0001-answers]
files_touched:
  - tools/DeepSpaceSaga.DialogueEditor/ScenePreview.cs
  - tools/DeepSpaceSaga.DialogueEditor/DialogueValidator.cs
  - tools/DeepSpaceSaga.DialogueEditor/Preview.html
  - tools/DeepSpaceSaga.DialogueEditor/GraphView.html
  - tools/DeepSpaceSaga.DialogueEditor.Tests/Aurora/Ep0053Us0022ExportTests.cs
---

# Отобразить полную высоту ответов в редакторе

[История](../EP-maintenance-US-0058-dialogue-height.md)

Согласовать размер изображения и области клика с общим ComicPanel. Проверить сборку редактора и предпросмотр допроса с портретом капитана из M10.

Готово. 8 тестов редактора прошли в Release, включая экспорт допроса с M10. Предпросмотр двух ответов имеет размер 1400 × 866, строки начинаются на 718 и 784. Области клика рассчитаны из геометрии ComicPanel.

[Отчёт и кадры](D:/DeepSpaceSaga/artifacts/validation/m10-skills/20261217-01/report.md)
