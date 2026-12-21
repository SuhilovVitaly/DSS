---
ticket: EP-maintenance-US-0082-TK-0003
story: EP-maintenance-US-0082
stage: done
---

# Проверка кнопки стыковки

[История](../EP-maintenance-US-0082-approach-refresh.md) · [EP-0055](../../../../EP-0055-navigation-commands/Documentation.md)

## Задача и проверка

Проверить фактический клик при исправном, отключённом и разрушенном компьютере.

## Code context

- tests/DeepSpaceSaga.Client.Tests/GameSessionDockingRequestTests.cs

## Результат

Исправный компьютер отправляет Dock, выключенный и разрушенный блокируют клик.

Проверка выполнена в Release. Протокол — `D:/DeepSpaceSaga/artifacts/validation/solar-navigation/20261221-084853/TurnClient.trx`.
