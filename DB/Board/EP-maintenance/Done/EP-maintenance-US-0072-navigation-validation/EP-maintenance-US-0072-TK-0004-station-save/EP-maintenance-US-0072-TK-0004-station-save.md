---
ticket: EP-maintenance-US-0072-TK-0004
story: EP-maintenance-US-0072
stage: done
---

# Проверить загрузку станции в пакете исходного сценария для Client

[История](../EP-maintenance-US-0072-navigation-validation.md) · [EP-0055](../../../../EP-0055-navigation-commands/Documentation.md)

## Code context

- tests/DeepSpaceSaga.Client.Tests/StationMarketDemoContentTests.cs

## Проверка

Повторно открыть сохранение со станцией и убедиться, что пакет совместим и проверки стыковки и торговли доходят до конца.

## Результат

В Release прошли проверки `Every_demo_station_docks_and_trades_via_session`. Протоколы [Client](D:/DeepSpaceSaga/artifacts/validation/navigation-fix/20261220-0910-n1/ReleaseClient.trx).
