---
epic: EP-maintenance
story: EP-maintenance-US-0062-interrogation-table
ticket: EP-maintenance-US-0062-TK-0001-seating
stage: done
layer: Client
depends_on: []
files_touched:
  - src/DeepSpaceSaga.Client/UI/Screens/Dialogue/ComicPanel.cs
  - tests/DeepSpaceSaga.Client.Tests/Aurora/ComicDialogueTests.cs
  - src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Images/interrogation-table.png
  - src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Images/interrogation-room.png
  - src/DeepSpaceSaga.Client/Scenarios/AuroraV2/ScenarioContent.json
---

# Допрос в общей рамке без стола

[История](../EP-maintenance-US-0062-interrogation-table.md)

По уточнению владельца убрать стол, папку и кружку. Убрать оба кресла. Справа установить решётку камеры, оставив видимым край единственной койки. В общем ComicPanel игры и редактора убрать обрезку портретов по предметам. В диалоговых интерьерах держать пол и стык стены с полом за нижней границей кадра. Сохранить единую рамку, сторону капитана, высоту камеры и увеличение W10/M10 на 20%. Проверить видимость обоих портретов до нижней границы, смену говорящего и три реплики допроса.

Выполнено. Фон заменён, портреты видны до нижнего края. В Release прошли 46 тестов клиента и 8 тестов редактора. Все три реплики отрисованы в Skia. [Проверки и кадры](D:/DeepSpaceSaga/artifacts/validation/dialogue-seats/20261217-01/report.md)
