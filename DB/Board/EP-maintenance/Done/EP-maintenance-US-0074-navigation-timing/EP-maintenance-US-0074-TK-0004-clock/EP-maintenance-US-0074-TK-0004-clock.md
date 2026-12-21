---
ticket: EP-maintenance-US-0074-TK-0004
story: EP-maintenance-US-0074
stage: done
---

# Согласовать прогноз с подтверждением движка

[История](../EP-maintenance-US-0074-navigation-timing.md) · [EP-0055](../../../../EP-0055-navigation-commands/Documentation.md)

## Задача и проверка

После TK-0002 и TK-0003 не запускать прогноз при отказе движка. Исключить бесконечное ожидание подтверждения уже применённой скорости. Проверить паузу и смену темпа.

## Code context

- src/DeepSpaceSaga.Client/GameSessionHandle.cs
- src/DeepSpaceSaga.Client/SnapshotBuffer.cs
- tests/DeepSpaceSaga.Client.Tests/TimeSessionContinuityTests.cs
- tests/DeepSpaceSaga.Client.Tests/SnapshotBufferTests.cs

## Результат

Подтверждение уже установленной скорости не маскирует последующую автоматическую остановку. Проверены отложенное подтверждение и отказ.

Проверка выполнена в Release. Протокол — `D:/DeepSpaceSaga/artifacts/validation/solar-navigation/20261221-084853/Dispatch2Client.trx`.
