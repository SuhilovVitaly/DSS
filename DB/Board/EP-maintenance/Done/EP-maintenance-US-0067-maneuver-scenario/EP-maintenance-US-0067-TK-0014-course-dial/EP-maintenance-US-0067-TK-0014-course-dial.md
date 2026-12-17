---
ticket: EP-maintenance-US-0067-TK-0014
story: EP-maintenance-US-0067
stage: done
---

# Выбирать курс на круговой шкале

[История](../EP-maintenance-US-0067-maneuver-scenario.md) · [Панель курса](../EP-maintenance-US-0067-TK-0013-course-panel/EP-maintenance-US-0067-TK-0013-course-panel.md)

Заменить линейный ползунок курса круговым регулятором. Ноль направлен вверх, угол растёт по часовой стрелке. Показывать текущий и заданный курс. При перетаскивании предварительно показывать угол, при отпускании отдавать один приказ. Сохранить кнопки курса и линейное управление скоростью.

Область изменений — клиентские `GameSessionScreen.cs`, `GameSessionScreen.NavigationSpeed.cs`, `GameSessionScreen.NavigationCourse.cs` и `NavigationCoursePanelTests`.

[Клиентские проверки](D:/DeepSpaceSaga/artifacts/validation/course-dial/1797533358088/Dial.trx) прошли 100 из 100. Проверены основные направления и диагонали, переход через север, точная наводка за ободом, отмена перетаскивания и отсутствие приказа при щелчке в центре. Отрисовка проверена без окна игры при [100%](D:/DeepSpaceSaga/artifacts/validation/course-dial/1797533358088/view-100.png) и [150%](D:/DeepSpaceSaga/artifacts/validation/course-dial/1797533358088/view-150.png). Использован `-p:NoWarn=xUnit2031` из-за существующего замечания в `Ep0055Us0016Tk0003Tests.cs` на строке 60. Ручная приёмка открыта.
