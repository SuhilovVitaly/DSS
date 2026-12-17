---
epic: EP-maintenance
story: EP-maintenance-US-0057-aurora-m10
ticket: EP-maintenance-US-0057-TK-0005-cast
stage: done
layer: Client
depends_on: [EP-maintenance-US-0057-TK-0004-scenario]
files_touched:
  - tools/DeepSpaceSaga.DialogueEditor/DialogueValidator.cs
  - tools/DeepSpaceSaga.DialogueEditor/ScenePreview.cs
  - tools/DeepSpaceSaga.DialogueEditor.Tests/Aurora/Ep0053Us0022ExportTests.cs
  - src/DeepSpaceSaga.Client/Scenarios/AuroraV2/ScenarioContent.json
  - src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Ships/research.json
  - src/DeepSpaceSaga.Client/Scenarios/AuroraV2/scenario.json
---

# Назначить капитана корабля и собеседника. Дать выбор всех пяти портретов в шаттле и проверить анкету.

[История](../EP-maintenance-US-0057-aurora-m10.md) · [Первая глава](../../../../EP-0053-aurora-chapter-one/Documentation.md)

## Реализация и приёмка

Назначить капитана корабля и собеседника. Дать выбор всех пяти портретов в шаттле и проверить анкету. Сохранить формат архива EP-0046, логику гибели и переход к профилю игрока. Исключить подмену W10 и M10 при совпадении ID. Проверить через DeepSpaceSaga.Client.Tests и сценарный проход AuroraV2. Контрольный набор включает Marek_Havel, Luca_Bellini, Owen_Bennett, Etienne_Morel и Erik_Solberg.

## Проверка 16 декабря 2026 года

В M10PortraitTests и M10ChapterTests проверены список из пяти мужчин и трёх женщин, анкета, первый контакт и допрос. В анкете по умолчанию выбран Лука Беллини. Капитан Марек Гавел доступен пятым. [Отчёт](D:/DeepSpaceSaga/artifacts/validation/m10-five/20261216-01/report.md)
