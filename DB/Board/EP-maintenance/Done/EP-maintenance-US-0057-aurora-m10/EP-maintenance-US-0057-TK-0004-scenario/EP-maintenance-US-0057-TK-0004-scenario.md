---
epic: EP-maintenance
story: EP-maintenance-US-0057-aurora-m10
ticket: EP-maintenance-US-0057-TK-0004-scenario
stage: done
layer: Engine
depends_on: [EP-maintenance-US-0057-TK-0003-pack]
files_touched:
  - tests/DeepSpaceSaga.Engine.Tests/Aurora/M10ChapterTests.cs
  - src/DeepSpaceSaga.Engine/Content/ScenarioResources.cs
  - src/DeepSpaceSaga.Engine/SimulationEngine.Lieutenant.cs
  - src/DeepSpaceSaga.Engine/SimulationEngine.OpeningInvestigation.cs
---

# Проверять ссылки на M10 в сценарии и поддержать ранее сохранённый профиль Марека.

[История](../EP-maintenance-US-0057-aurora-m10.md) · [Первая глава](../../../../EP-0053-aurora-chapter-one/Documentation.md)

## Реализация и приёмка

Проверять ссылки на M10 в сценарии и поддержать ранее сохранённый профиль Марека. Сохранить формат архива EP-0046, логику гибели и переход к профилю игрока. Исключить подмену W10 и M10 при совпадении ID. Проверить через DeepSpaceSaga.Engine.Tests и сценарный проход AuroraV2. Контрольный набор включает Marek_Havel, Luca_Bellini, Owen_Bennett, Etienne_Morel и Erik_Solberg.

## Проверка 16 декабря 2026 года

В M10ChapterTests пройдены переход к лейтенанту с каждым из пяти лиц, сохранение, загрузка и совместимость прежнего профиля. В новой анкете старый ID капитана отклоняется. [Отчёт](D:/DeepSpaceSaga/artifacts/validation/m10-five/20261216-01/report.md)
