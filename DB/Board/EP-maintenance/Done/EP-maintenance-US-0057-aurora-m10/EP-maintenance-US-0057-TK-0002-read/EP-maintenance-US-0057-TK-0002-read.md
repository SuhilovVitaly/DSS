---
epic: EP-maintenance
story: EP-maintenance-US-0057-aurora-m10
ticket: EP-maintenance-US-0057-TK-0002-read
stage: done
layer: Client
depends_on: [EP-maintenance-US-0057-TK-0001-catalog]
files_touched:
  - tests/DeepSpaceSaga.Client.Tests/Aurora/M10PortraitTests.cs
  - src/DeepSpaceSaga.Client/Portraits/Packed/ContentImages.cs
  - src/DeepSpaceSaga.Client/Portraits/Packed/W10PortraitStore.cs
  - src/DeepSpaceSaga.Client/UI/Portraits/DialoguePortraitComposer.cs
  - src/DeepSpaceSaga.Client/UI/Screens/Dialogue/LieutenantForm.cs
---

# Подключить чтение обоих пакетов, пол и предпросмотр анкеты.

[История](../EP-maintenance-US-0057-aurora-m10.md) · [Первая глава](../../../../EP-0053-aurora-chapter-one/Documentation.md)

## Реализация и приёмка

Подключить чтение обоих пакетов, пол и предпросмотр анкеты. Сохранить формат архива EP-0046, логику гибели и переход к профилю игрока. Исключить подмену W10 и M10 при совпадении ID. Проверить через DeepSpaceSaga.Client.Tests и сценарный проход AuroraV2. Контрольный набор включает Marek_Havel, Luca_Bellini, Owen_Bennett, Etienne_Morel и Erik_Solberg.

## Проверка 16 декабря 2026 года

В M10PortraitTests проверены 45 декодированных кадров, отдельные кеши Марека и переключение 8 портретов в форме. Рендер ComicDialogueTests проверен на русском и английском языках. [Отчёт](D:/DeepSpaceSaga/artifacts/validation/m10-five/20261216-01/report.md)
