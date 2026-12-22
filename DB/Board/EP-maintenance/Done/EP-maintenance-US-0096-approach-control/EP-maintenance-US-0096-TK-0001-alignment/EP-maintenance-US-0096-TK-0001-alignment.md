---
story: EP-maintenance-US-0096-approach-control
ticket: EP-maintenance-US-0096-TK-0001-alignment
layer: Motion
stage: done
---
# Выход на курс с учётом полного оборота

[История](../EP-maintenance-US-0096-approach-control.md) · [Правило выбора](../../EP-maintenance-US-0086-approach-wake/EP-maintenance-US-0086-approach-wake.md)

## Code context

ApproachAlignment.cs, ApproachGuidance.cs, ApproachAlignmentTests.cs, ApproachRoutes.md

## Проверка

Проверить развёрнутые углы, включая AST-0015 и AST-0009. Допуск 1% действует для непрерывного и округлённого времени. Загружаются и прежние маршруты.

Проверено в Release. Указанные проверки прошли. Состав прогонов и ограничения приведены в истории.
