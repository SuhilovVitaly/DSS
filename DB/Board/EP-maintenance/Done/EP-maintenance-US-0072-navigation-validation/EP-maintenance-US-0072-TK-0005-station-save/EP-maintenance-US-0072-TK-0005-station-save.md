---
ticket: EP-maintenance-US-0072-TK-0005
story: EP-maintenance-US-0072
stage: done
---

# Проверить загрузку станции в пакете исходного сценария для Engine

[История](../EP-maintenance-US-0072-navigation-validation.md) · [EP-0055](../../../../EP-0055-navigation-commands/Documentation.md)

## Code context

- tests/DeepSpaceSaga.Engine.Tests/StationEconomyBatch2Tests.cs

## Проверка

Повторно открыть сохранение со станцией и убедиться, что пакет совместим и проверки стыковки и торговли доходят до конца.

## Результат

В Release прошли проверки `Real_docked_scenario_save_then_reload`. Протоколы [Engine](D:/DeepSpaceSaga/artifacts/validation/navigation-fix/20261220-0910-n1/SerialEngine.trx).
