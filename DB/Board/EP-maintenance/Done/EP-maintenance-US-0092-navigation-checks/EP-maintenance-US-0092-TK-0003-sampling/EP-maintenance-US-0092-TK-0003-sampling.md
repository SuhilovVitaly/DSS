---
story: EP-maintenance-US-0092-navigation-checks
ticket: EP-maintenance-US-0092-TK-0003-sampling
stage: done
layer: Motion
depends_on: []
---
# Сохранять остаток шага встречи и подхода на дистанцию при дроблении времени.

[История](../EP-maintenance-US-0092-navigation-checks.md) · [EP-0055](../../../../EP-0055-navigation-commands/Documentation.md)

## Code context

RendezvousPlan.cs, GuidanceSampling.cs, PilotNavigation.cs, SolarGuidanceTests.cs

## Проверка

SolarGuidanceTests и 224 сравнения дробления времени прошли. Фазы совпали. При шаге 137 мс исчезло расхождение в конце Near и LegacyMatch.

Сводка проверок в истории.
