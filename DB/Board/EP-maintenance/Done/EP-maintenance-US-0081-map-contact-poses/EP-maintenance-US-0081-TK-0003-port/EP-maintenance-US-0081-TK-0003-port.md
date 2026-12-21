---
ticket: EP-maintenance-US-0081-TK-0003
story: EP-maintenance-US-0081
stage: done
---

# Сверить доступность стыковки в контекстном меню и на панели

[История](../EP-maintenance-US-0081-map-contact-poses.md) · [EP-0055](../../../../EP-0055-navigation-commands/Documentation.md)

## Задача и проверка

В Default_500 отсутствует модуль стыковки. Не предлагать недоступный подход или ручную стыковку, сохранить работу оборудованного корабля и урока. Не добавлять команд в интерфейс.

## Code context

- src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.AutoDock.cs
- tests/DeepSpaceSaga.Client.Tests/PortAccessViewTests.cs

## Результат

Контекстное меню учитывает работоспособность модуля стыковки и не предлагает недоступное действие.

Проверка выполнена в Release. Протокол — `D:/DeepSpaceSaga/artifacts/validation/solar-navigation/20261221-084853/Overlay1Client.trx`.
