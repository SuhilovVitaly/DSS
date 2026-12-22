---
story: EP-maintenance-US-0095-meeting-control
ticket: EP-maintenance-US-0095-TK-0005-space
layer: Client
stage: done
---
# Короткое нажатие пробела между кадрами

[История](../EP-maintenance-US-0095-meeting-control.md) · [Условия встречи](../../../../EP-0055-navigation-commands/EP-0055-US-0019-rendezvous/EP-0055-US-0019-rendezvous.md)

## Code context

KeyboardEdgeTracker.cs, SkiaWindow.cs, KeyboardEdgeTrackerTests.cs

## Проверка

Учитывать нажатие и отпускание между опросами, исключить двойное действие и перенос через смену фокуса. Проверить паузу и продолжение в игре.

Проверено в Release. Указанные проверки прошли. Состав прогонов и ограничения приведены в истории.
