---
epic: EP-maintenance
story: EP-maintenance-US-0057-aurora-m10
ticket: EP-maintenance-US-0057-TK-0003-pack
stage: done
layer: Client
depends_on: [EP-maintenance-US-0057-TK-0002-read]
files_touched:
  - src/DeepSpaceSaga.Client/Images/Persons/.gitattributes
  - src/DeepSpaceSaga.Client/Portraits/Packed/W10PortraitPackBuilder.cs
  - src/DeepSpaceSaga.Client/W10PortraitPack.targets
  - src/DeepSpaceSaga.Client/Images/Persons/M10.pack/**
  - tools/DeepSpaceSaga.W10PortraitPacker/Program.cs
---

# Выпустить пять архивов M10, включить проверку SHA и доставку. Проверить декодирование всех кадров.

[История](../EP-maintenance-US-0057-aurora-m10.md) · [Первая глава](../../../../EP-0053-aurora-chapter-one/Documentation.md)

## Реализация и приёмка

Выпустить пять архивов M10, включить проверку SHA и доставку. Проверить декодирование всех кадров. Сохранить формат архива EP-0046, логику гибели и переход к профилю игрока. Исключить подмену W10 и M10 при совпадении ID. Проверить через DeepSpaceSaga.Client.Tests и сценарный проход AuroraV2. Контрольный набор включает Marek_Havel, Luca_Bellini, Owen_Bennett, Etienne_Morel и Erik_Solberg.

## Проверка 16 декабря 2026 года

Сборка Release и dotnet publish прошли. Упаковщик с --edition M10 восстановил 45 кадров без расхождений. Пять архивов занимают 3 284 439 байт. Контрольные суммы из проекта и публикации совпали. [Отчёт](D:/DeepSpaceSaga/artifacts/validation/m10-five/20261216-01/report.md)
