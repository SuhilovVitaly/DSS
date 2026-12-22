---
story: EP-maintenance-US-0095-meeting-control
ticket: EP-maintenance-US-0095-TK-0001-entry
layer: Motion
stage: done
---
# Выбор времени перехода к согласованию

[История](../EP-maintenance-US-0095-meeting-control.md) · [Условия встречи](../../../../EP-0055-navigation-commands/EP-0055-US-0019-rendezvous/EP-0055-US-0019-rendezvous.md)

## Code context

MeetingGuidance.cs, MeetingGuidanceTests.cs

## Проверка

Сравнить немедленный и промежуточный переходы при движении быстрее и медленнее цели. Сохранить допуск 1% от минимального времени, затем сравнивать длину и повороты. Проверить AST-0011 и AST-0020.

Проверено в Release. Указанные проверки прошли. Состав прогонов и ограничения приведены в истории.
