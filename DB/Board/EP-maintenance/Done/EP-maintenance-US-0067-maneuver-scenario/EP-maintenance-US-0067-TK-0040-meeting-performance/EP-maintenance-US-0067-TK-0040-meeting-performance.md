---
ticket: EP-maintenance-US-0067-TK-0040
story: EP-maintenance-US-0067
stage: done
---

# Ускорить прогноз встречи с сохранением точности

[История](../EP-maintenance-US-0067-maneuver-scenario.md) · Зависимость — TK-0039.

## Задача и критерии

При изменении скорости пилотом прогноз встречи многократно моделирует синхронизацию. Убрать временные объекты из оценки вариантов, прерывать заведомо проигравший расчёт и кэшировать начальный участок в ожидании фонового прогноза. Сохранить шаги физики, правила выбора при равенстве, блокировку поворота, управление скоростью и точность траектории.

## Code context

Motion — сравнение вариантов CoastIntercept, общая математика движения и синхронизации. Client — ManeuverForecastCache и ManeuverThrottleForecast. Добавить тесты в соответствующие проекты, сверить граничные случаи с исходным контроллером. Повторить глубокие прогоны снимка №50 и сравнить все точки, статусы, время контакта, время работы и выделения памяти до и после оптимизации.

## Реализация

RendezvousScore рассчитывает только время согласования с линейно движущейся целью, используя общие функции RangePlan, SpeedPlan и VelocityPlan. Состояние пробного полёта хранится в числах. Для неподвижных и нелинейных целей и зон Objective оставлен обычный контроллер. Шаг наведения 50 мс и шаг синхронизации 100 мс сохранены.

CoastIntercept сначала оценивает заход с выходом на курс цели, когда его торможение начинается не позднее чем через 30 с после входа касательной в зону торможения. Этот порог влияет только на порядок проверки. При равенстве выигрывает касательная. Для второго варианта срок ограничен временем первого. Проверка достижимости использует предельное изменение скорости и курса и верхний предел пути. Первый полупериод ограничен разгоном от начальной скорости, второй — торможением до конечной. Ранний контакт допускает дальнейший полёт вместе с целью. Пограничные значения остаются на полной проверке.

ManeuverForecastCache сохраняет начальный сегмент при равенстве входных данных FlightFrame. Фоновый расчёт получает уже вычисленный шаг 250 мс. Более короткий остаток тяги пересчитывается с собственной длительностью. Смена наблюдения и очистка кэша проверены отдельно.

## Точность и производительность

Обе сборки Release в основном checkout, исходная версия cdccab42e и версия с изменениями TK-0040. Параллельные изменения ассетов и панели присутствовали в checkout, в коммит не включены. Одинаковый снимок tactical-map-20261218-120301-254-seq50, один поток расчёта, DOTNET_TieredCompilation=0, прогрев до измерений. Измерены сами вызовы проектора без сериализации и отрисовки, выделения на текущем потоке. Время относится к этой машине.

- [Сравнение прогнозов](D:/DeepSpaceSaga/artifacts/validation/meeting-speed/1797669589516/comparison.csv). Для 20 астероидов, трёх манёвров и трёх режимов скорости сравнили 180 пар полных результатов побайтно, включая 68 642 точки. Совпали 153 времени завершения и 27 случаев без решения. В таблице rep < 0 означает прогрев, 0 — первый прогон, 1 и 2 — повторы для встречи с тягой. UI обозначает повторный запрос одного и того же начального участка.
- 120 прогнозов встречи с тягой, по три повтора разгона и торможения для каждой цели. Сумма 61,46 → 27,78 с, медиана 470,91 → 227,39 мс, выделения 224,07 → 8,49 ГБ суммарно. Медианы улучшились для всех 40 комбинаций. AST-0007 при торможении 1266 → 456 мс и 5234 → 21,1 МБ, при разгоне 1220 → 481 мс. Медиана 40 повторных запросов одинакового начального участка AST-0007 снизилась с 6,72 до менее 0,001 мс, выделения с 27,39 МБ до нуля. Это не время отрисовки кадра.
- [600 полётов](D:/DeepSpaceSaga/artifacts/validation/meeting-speed/1797669589516/flights.csv). Шаги 173 и 1000 мс, полный ход, разгон до 6000 м/с, торможение до 3500, остановка с повторным стартом, смена скорости на 30-й секунде. Совпали контрольные суммы последовательностей всех 721 148 шагов с позицией, курсом, скоростью, фазой, ограничением смены поворота и параметрами перехвата. 546 контактов и проходов, 54 случая недостижимости. В 300 парах совпали статус и время.
- [Дополнительные проверки](D:/DeepSpaceSaga/artifacts/validation/meeting-speed/1797669589516/additional.csv). Совпали результаты 288 зеркальных пар, 60 прогонов с переменным шагом 1–277 мс и 28 прогонов AST-0009, AST-0011, AST-0002, AST-0008 с шагами 10, 16, 50, 100, 173, 250 и 1000 мс.
- [Границы отсечения](D:/DeepSpaceSaga/artifacts/validation/meeting-speed/1797669589516/scores.csv). На 10 000 сценариев с seed 774011 выполнено 41 764 сравнения RendezvousScore с исходным RendezvousPlan.Step, включая разные ускорения, скорости, дистанции, моменты старта и сроки до, в момент и после завершения. Расхождений нет.

## Автоматические тесты

Новые проверки в RendezvousScoreTests и ContactThrottleForecastTests охватывают границы, смену наблюдений и параметров, повторное использование начального шага, выделения памяти, короткое изменение скорости, ранний контакт и исходную траекторию AST-0007.

Команды из корня DSS с подстановкой before и after для сборок. Для тестов подставить слой и имя отчёта. Для полного Motion убрать фильтр.

```powershell
$r = 'D:/DeepSpaceSaga/artifacts/validation/meeting-speed/1797669589516'
$env:TEMP=$r
$env:TMP=$r
$env:DSS_VALIDATION_ROOT=$r
dotnet build src/DeepSpaceSaga.Client -c Release --artifacts-path "$r/$tag" -p:NuGetAudit=false -m:1 -nr:false
dotnet test "tests/DeepSpaceSaga.$layer.Tests" -c Release --artifacts-path "$r/after" -p:NuGetAudit=false -m:1 -p:WarningsNotAsErrors=xUnit2031 -nr:false --filter "FullyQualifiedName~Approach|FullyQualifiedName~PilotSpeed|FullyQualifiedName~Intercept|FullyQualifiedName~Meeting|FullyQualifiedName~Rendezvous|FullyQualifiedName~DynamicContact|FullyQualifiedName~FlightOrder|FullyQualifiedName~FlightSave|FullyQualifiedName~TurnLock|FullyQualifiedName~NavigationTrajectory|FullyQualifiedName~Ep0055Us0019|FullyQualifiedName~Ep0055Us0018|FullyQualifiedName~Ep0055Us0017|FullyQualifiedName~Ep0055Us0016|FullyQualifiedName~VelocityPlan|FullyQualifiedName~SpeedPlan|FullyQualifiedName~Throttle|FullyQualifiedName~Ep0055Us0009Tk0004" --results-directory "$r" --logger "trx;LogFileName=$report.trx"
```

[Motion](D:/DeepSpaceSaga/artifacts/validation/meeting-speed/1797669589516/Motion.trx) 94/94, [Client](D:/DeepSpaceSaga/artifacts/validation/meeting-speed/1797669589516/ClientFinal.trx) 107/107, [Engine](D:/DeepSpaceSaga/artifacts/validation/meeting-speed/1797669589516/Engine.trx) 78/79, [полный Motion](D:/DeepSpaceSaga/artifacts/validation/meeting-speed/1797669589516/MotionAll.trx) 1361/1362. Повторились известные по TK-0039 падения ResourceSurveyTests.cs на строке 448 при точном сравнении JSON и ForbiddenCallsTests.cs на строке 25 для TacticalBattle. Для Client xUnit2031 на строке 60 Ep0055Us0016Tk0003Tests.cs оставлен предупреждением только для проверки. Ручная приёмка в игре открыта.
