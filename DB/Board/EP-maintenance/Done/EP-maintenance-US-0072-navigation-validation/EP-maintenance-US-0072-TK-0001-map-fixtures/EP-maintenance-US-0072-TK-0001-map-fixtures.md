---
ticket: EP-maintenance-US-0072-TK-0001
story: EP-maintenance-US-0072
stage: done
---

# Загружать согласованный мир для проверок подписей, ресурсов и карты. Устранить ошибку сборки xUnit2031.

[История](../EP-maintenance-US-0072-navigation-validation.md) · [EP-0055](../../../../EP-0055-navigation-commands/Documentation.md)

## Code context

- tests/DeepSpaceSaga.Client.Tests/FullMapRenderEvidenceTests.cs
- tests/DeepSpaceSaga.Client.Tests/MapDetailLabelTests.cs
- tests/DeepSpaceSaga.Client.Tests/SystemMapNavigationTests.cs
- tests/DeepSpaceSaga.Client.Tests/PoiMapSelectionTests.cs
- tests/DeepSpaceSaga.Client.Tests/Ep0055Us0016Tk0003Tests.cs

## Проверка

Воспроизвести описанный случай в Release через DeepSpaceSaga.Client.Tests. Проверить соседние режимы. Не расширять набор команд интерфейса.

## Результат

В Release прошли проверки `FullMapInteractionMatrix`, `MapDetailLabelTests`, `SystemMapNavigationTests`. Протоколы [Client](D:/DeepSpaceSaga/artifacts/validation/navigation-fix/20261220-0910-n1/ReleaseClient.trx).
