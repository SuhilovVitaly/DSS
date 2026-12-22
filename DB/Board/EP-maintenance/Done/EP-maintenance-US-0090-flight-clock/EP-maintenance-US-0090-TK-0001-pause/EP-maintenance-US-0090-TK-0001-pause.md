---
story: EP-maintenance-US-0090-flight-clock
ticket: EP-maintenance-US-0090-TK-0001-pause
stage: done
layer: Client
depends_on: []
---
# Согласовать подтверждённую паузу и время прогноза без накопленного опережения.

[История](../EP-maintenance-US-0090-flight-clock.md) · [EP-0055](../../../../EP-0055-navigation-commands/Documentation.md)

## Code context

SnapshotBuffer.cs, SnapshotBufferTests.cs, GameSessionScreen.cs

## Проверка

SnapshotBufferTests и PauseResumeVisualContinuityTests прошли. В 196 комбинациях с задержкой до 40 мс и без неё остаточная ошибка часов равна нулю. Последняя видимая поза удерживается до возобновления и сглаживается.

Сводка проверок в истории.
