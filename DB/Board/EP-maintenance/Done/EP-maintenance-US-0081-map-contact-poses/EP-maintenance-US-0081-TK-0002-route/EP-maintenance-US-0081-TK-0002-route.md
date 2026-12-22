---
ticket: EP-maintenance-US-0081-TK-0002
story: EP-maintenance-US-0081
stage: done
---

# Привязать номер и линию к отображаемым позициям

[История](../EP-maintenance-US-0081-map-contact-poses.md) · [EP-0055](../../../../EP-0055-navigation-commands/Documentation.md)

## Задача и проверка

Визуальная коррекция, пауза и поступление нового снимка не должны отрывать начало линии от корабля или номер точки от движущейся цели. Не менять физику прогноза и сохранённые точки.

## Code context

- src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.Proposal.cs
- src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.RouteEditor.cs
- src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.OrbitObject.cs
- src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.Escape.cs
- tests/DeepSpaceSaga.Client.Tests/ContactOverlayTests.cs

## Результат

Отдельная копия для заметной поправки начала линии сохраняет исходную геометрию и конечную точку прогноза.

Проверка выполнена в Release. Протокол — `D:/DeepSpaceSaga/artifacts/validation/solar-navigation/20261221-084853/Overlay1Client.trx`.
