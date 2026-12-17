---
ticket: EP-maintenance-US-0067-TK-0015
story: EP-maintenance-US-0067
stage: done
---

# Выбирать скорость на круговой шкале

[История](../EP-maintenance-US-0067-maneuver-scenario.md) · [Круговая шкала курса](../EP-maintenance-US-0067-TK-0014-course-dial/EP-maintenance-US-0067-TK-0014-course-dial.md)

Заменить ползунок скорости круговым регулятором в стиле курса. Сохранить текущую и заданную скорость, единицы м/с и четыре кнопки. Ноль и максимум находятся на разных концах дуги. При перетаскивании показывать выбранную скорость и отправлять приказ при отпускании.

Область изменений — клиентские `GameSessionScreen.NavigationSpeed.cs`, `GameSessionScreen.NavigationCourse.cs`, `GameSessionScreen.NavigationDial.cs`, `NavigationSpeedPanelTests` и `NavigationCoursePanelTests`.

Оба регулятора используют общую отрисовку. Дуга скорости занимает 270° по часовой стрелке от минимума слева внизу через 50% вверху до максимума справа внизу. Отпускание мыши в центре или в разрыве шкалы отменяет выбор.

[Клиентские проверки](D:/DeepSpaceSaga/artifacts/validation/speed-dial/1797533766843/SpeedDial.trx) прошли 106 из 106. Проверены крайние и промежуточные значения, перетаскивание, отмена ввода и независимость управления курсом. Отрисовка проверена без запуска игры при [100%](D:/DeepSpaceSaga/artifacts/validation/speed-dial/1797533766843/view-100.png) и [150%](D:/DeepSpaceSaga/artifacts/validation/speed-dial/1797533766843/view-150.png). Использован `-p:NoWarn=xUnit2031` из-за существующего замечания в `Ep0055Us0016Tk0003Tests.cs` на строке 60. Ручная приёмка открыта.
