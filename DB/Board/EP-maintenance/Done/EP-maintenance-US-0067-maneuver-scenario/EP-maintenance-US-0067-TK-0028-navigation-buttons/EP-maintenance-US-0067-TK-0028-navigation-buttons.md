---
ticket: EP-maintenance-US-0067-TK-0028
story: EP-maintenance-US-0067
stage: done
---

# Перенос снимка и кнопок синхронизации

[История](../EP-maintenance-US-0067-maneuver-scenario.md)

В GameSessionScreen перенести «Снимок» на правую панель рядом с TempCharacterImage. В NavigationSpeed и NavigationCourse заменить текстовые кнопки синхронизации пиктограммами между кнопками остановки и полного хода, левого и правого поворота соответственно. Все три кнопки в каждом ряду должны иметь одинаковый размер. Сохранить команды и блокировку синхронизации без цели.

## Проверка

Прошли [99 тестов клиента](D:/DeepSpaceSaga/artifacts/validation/navigation-buttons/1797542910982/Client.trx), включая MechanicsPanelTests, ApproachToViewTests, NavigationSpeedPanelTests и NavigationCoursePanelTests. Проверены размеры и расположение кнопок, выбор контакта, отсутствие приказов без цели и создание снимка без команды кораблю. Проверена отрисовка русской панели в памяти при масштабах [100%](D:/DeepSpaceSaga/artifacts/validation/navigation-buttons/1797542910982/buttons-ru.png) и [150%](D:/DeepSpaceSaga/artifacts/validation/navigation-buttons/1797542910982/buttons-ru150.png). Ручная приёмка в игре открыта.
