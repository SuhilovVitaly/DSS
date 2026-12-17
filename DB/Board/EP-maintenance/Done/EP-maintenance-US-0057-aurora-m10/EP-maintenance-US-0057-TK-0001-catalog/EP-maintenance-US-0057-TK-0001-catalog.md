---
epic: EP-maintenance
story: EP-maintenance-US-0057-aurora-m10
ticket: EP-maintenance-US-0057-TK-0001-catalog
stage: done
layer: Contracts
depends_on: []
files_touched:
  - tests/DeepSpaceSaga.Contracts.Tests/M10CatalogTests.cs
  - src/DeepSpaceSaga.Contracts/PackedPortraitCatalog.cs
---

# Развести пути и кеш каталогов W10 и M10 с проверкой версии и префикса.

[История](../EP-maintenance-US-0057-aurora-m10.md) · [Первая глава](../../../../EP-0053-aurora-chapter-one/Documentation.md)

## Реализация и приёмка

Развести пути и кеш каталогов W10 и M10 с проверкой версии и префикса. Сохранить формат архива EP-0046, логику гибели и переход к профилю игрока. Исключить подмену W10 и M10 при совпадении ID. Проверить через DeepSpaceSaga.Contracts.Tests и сценарный проход AuroraV2. Контрольный набор включает Marek_Havel, Luca_Bellini, Owen_Bennett, Etienne_Morel и Erik_Solberg.

## Проверка 16 декабря 2026 года

В M10CatalogTests проверены обе версии каталога и запрет ссылки на кадр из другого набора. Обе проверки пройдены. [Отчёт](D:/DeepSpaceSaga/artifacts/validation/m10-five/20261216-01/report.md)
