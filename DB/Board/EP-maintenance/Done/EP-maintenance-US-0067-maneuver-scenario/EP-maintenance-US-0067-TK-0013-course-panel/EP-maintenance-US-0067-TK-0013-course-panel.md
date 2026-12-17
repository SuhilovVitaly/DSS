---
ticket: EP-maintenance-US-0067-TK-0013
story: EP-maintenance-US-0067
stage: done
---

# Управлять курсом из нижней панели

[История](../EP-maintenance-US-0067-maneuver-scenario.md) · [Панель скорости](../EP-maintenance-US-0067-TK-0012-target-speed/EP-maintenance-US-0067-TK-0012-target-speed.md)

Рядом со скоростью расположить шкалу 0–360° с текущим и заданным курсом. Стрелки используют штатный шаг и непрерывное вращение при удержании. «Держать курс» фиксирует текущий курс при повороте. Синхронизация запоминает направление движения выбранной наблюдаемой цели на момент нажатия. Поворот выполняется по кратчайшей дуге с угловой скоростью двигателя.

Область изменений — клиентские `GameSessionScreen.cs`, `GameSessionScreen.NavigationSpeed.cs`, `GameSessionScreen.NavigationCourse.cs`, `GameSessionScreen.FlightOrders.cs` и `NavigationCoursePanelTests`.

[Клиентские проверки без окна игры](D:/DeepSpaceSaga/artifacts/validation/course-panel/1797532899083/Course.trx) прошли 93 из 93. Покрыты оба направления поворота, шаг и удержание, отмена перетаскивания, масштаб 100% и 150%, синхронизация 350° → 10° через 0° и фиксация курса между снимками после паузы. Для повторного прогона использован `dotnet test tests/DeepSpaceSaga.Client.Tests --no-restore -p:NoWarn=xUnit2031` с фильтром навигационных тестов. Исключение связано с существующим замечанием в `Ep0055Us0016Tk0003Tests.cs` на строке 60. Ручная приёмка открыта.
