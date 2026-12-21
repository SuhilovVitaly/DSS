---
ticket: EP-maintenance-US-0072-TK-0003
story: EP-maintenance-US-0072
stage: done
---

# Повторить проверку восстановления старого курса и активного сканирования с корректным контрактом сохранения.

[История](../EP-maintenance-US-0072-navigation-validation.md) · [EP-0055](../../../../EP-0055-navigation-commands/Documentation.md)

## Code context

- tests/DeepSpaceSaga.Engine.Tests/Demo/Ep0035Us5Tk2Tests.cs
- tests/DeepSpaceSaga.Engine.Tests/ResourceSurveyTests.cs

## Проверка

Воспроизвести описанный случай в Release через DeepSpaceSaga.Engine.Tests. Проверить соседние режимы. Не расширять набор команд интерфейса.

## Результат

В Release прошли проверки `SelectionReservesOnceOnUndockAndRestoresRealNavigation`, `Real_approach_and_active_scan_resume_together`. Протоколы [Engine](D:/DeepSpaceSaga/artifacts/validation/navigation-fix/20261220-0910-n1/SerialEngine.trx).
