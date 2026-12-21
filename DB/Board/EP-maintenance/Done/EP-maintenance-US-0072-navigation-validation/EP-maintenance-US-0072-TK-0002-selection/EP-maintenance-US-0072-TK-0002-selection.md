---
ticket: EP-maintenance-US-0072-TK-0002
story: EP-maintenance-US-0072
stage: done
---

# Проверять выбор реальной станции и обработку мыши после изменения размера с учётом меню.

[История](../EP-maintenance-US-0072-navigation-validation.md) · [EP-0055](../../../../EP-0055-navigation-commands/Documentation.md)

## Code context

- tests/DeepSpaceSaga.Client.Tests/EnvironmentFieldRenderingTests.cs
- tests/DeepSpaceSaga.Client.Tests/TacticalMapSmoothnessTests.cs
- tests/DeepSpaceSaga.Client.Tests/PoiMapSelectionTests.cs

## Проверка

Воспроизвести описанный случай в Release через DeepSpaceSaga.Client.Tests. Проверить соседние режимы. Не расширять набор команд интерфейса.

## Результат

В Release прошли проверки `PoiMapSelectionTests`, `EnvironmentFieldRenderingTests`, `TacticalMapSmoothnessTests`. Протоколы [Client](D:/DeepSpaceSaga/artifacts/validation/navigation-fix/20261220-0910-n1/ReleaseClient.trx).
