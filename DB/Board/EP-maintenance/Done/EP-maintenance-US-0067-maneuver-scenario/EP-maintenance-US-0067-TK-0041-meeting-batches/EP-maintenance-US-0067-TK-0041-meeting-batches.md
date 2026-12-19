---
ticket: EP-maintenance-US-0067-TK-0041
story: EP-maintenance-US-0067
stage: done
---

# Поэтапный прогноз встречи

[История](../EP-maintenance-US-0067-maneuver-scenario.md) · Зависимость — TK-0040.

## Задача и критерии

При изменении скорости пилотом убрать повторные решения на границах шагов, проверять предполагаемые варианты параллельно в пределах четырёх потоков и выводить подтверждённые участки до готовности полной линии. После первого несовпадения отбросить зависимые шаги. При отмене или смене приказа исключить устаревшие результаты. Сохранить физику, точность, порядок выбора, блокировки и действия игрока.

## Code context

- Motion — PilotNavigation.cs, CoastIntercept.cs, CoastIntercept.Curves.cs и новый MeetingForecast.cs. Обычное исполнение приказов остаётся последовательным.
- Client — ManeuverThrottleForecast.cs и ManeuverForecastCache.cs. Показывать неполную линию без времени прибытия.
- Motion.Tests и Client.Tests — MeetingForecastTests.cs и ContactThrottleForecastTests.cs. Сравнить все точки с последовательным полётом, проверить повтор шага, отказ от ошибочной ветки, отмену и публикацию участков. Повторить глубокие проверки TK-0040 и измерить Release до и после на снимке №50.

## Результат

Выполнено. На время разгона и торможения с движущейся линейной целью MeetingForecast проверяет до 16 отсчётов по 250 мс. Повторный расчёт незавершённого шага использует последнее решение внутри группы при точном совпадении входов решателя. Проверки двух вариантов используют общий планировщик максимум с четырьмя исполнителями. При расхождении последовательный алгоритм восстанавливает первый спорный отсчёт, последующие отбрасываются. Каждая фоновая задача публикует свою копию проверенных точек без ETA. Смена приказа отсоединяет старую публикацию.

## Сравнение до и после

База 7ab0da896, та же рабочая папка с параллельными изменениями интерфейса и графики. Две отдельные сборки Release, .NET 8, 8 логических процессоров, DOTNET_TieredCompilation=0. Снимок tactical-map-20261218-120301-254-seq50.json, 20 астероидов, 13 740 мс, 4°/с и 40 м/с². Полный ход 6000 м/с, разгон с 1249,6 до 6000 и торможение с 6000 до 3500 м/с. После прогрева по три прогона каждого изменяемого профиля встречи.

| Показатель | До | После |
|---|---:|---:|
| Медиана 120 полных расчётов встречи с тягой | 217,56 мс | 114,91 мс |
| P95 | 465,52 мс | 224,62 мс |
| Максимум | 520,64 мс | 288,23 мс |
| Суммарное процессорное время процесса | 26,02 с | 25,88 с |
| Выделения всех потоков | 8487 МБ | 7723 МБ |
| Медиана до получения ≥4 с линии через кэш | 231,93 мс | 15,05 мс |
| P95 до получения ≥4 с линии | 489,19 мс | 32,08 мс |

- [Траектории и время](D:/DeepSpaceSaga/artifacts/validation/meeting-parallel/1797686015376/comparison.csv). У 180 исходных прогнозов ApproachTo, перехвата и встречи совпали побайтно сериализованные результаты с 68 642 точками, длиной, временем и состоянием. Совпали и хеши 80 повторов и 40 запросов начального участка. На постоянной скорости медиана встречи 0,918 → 0,906 мс, при тяге для ApproachTo 41,22 → 40,39 мс и перехвата 24,84 → 24,92 мс.
- [Выдача через кэш](D:/DeepSpaceSaga/artifacts/validation/meeting-parallel/1797686015376/progress.csv). 40 запросов с опросом через 1 мс, включая запуск фоновой задачи. Проверены 63 231 точка в 315 наблюдаемых промежуточных линиях с повторами. Каждая совпала с соответствующей точкой окончательного результата. В 39 случаях из 40 кэш отдал минимум четыре секунды движения до завершения полного прогноза. Начальные две точки доступны в обеих версиях. Время рендеринга и FPS не измерялись.
- [Полёты](D:/DeepSpaceSaga/artifacts/validation/meeting-parallel/1797686015376/flights.csv). В 600 полётах с шагами 173 и 1000 мс, включая остановку с последующим стартом и смену скорости, совпали хеши всех 721 148 шагов до и после. У 300 пар совпали время и статус. 546 проходов и контактов, 54 недостижимые цели в пределах моделирования.
- [Дополнительные случаи](D:/DeepSpaceSaga/artifacts/validation/meeting-parallel/1797686015376/additional.csv). По обеим сборкам совпали 288 зеркальных пар, 60 полётов с переменным шагом и 28 проверок при шагах 10, 16, 50, 100, 173, 250 и 1000 мс.
- [Случайные случаи](D:/DeepSpaceSaga/artifacts/validation/meeting-parallel/1797686015376/random.csv). Seed 774011, 10 000 сценариев, 47 639 сравнений времени синхронизации с полным контроллером и его границами. В первых 300 сценариях дополнительно сравнили 4608 шагов группового расчёта с последовательным, включая исправление ошибочного выбора. Расхождений нет.

## Автоматические проверки

MeetingForecastTests и ContactThrottleForecastTests добавили девять проверок. Покрыты повтор шага, сброс при изменении входов, AST-0010 на двух временных сетках, первый ошибочный выбор, предел потоков, отмена, смена цели, неизменность и точность промежуточных участков.

Из корня DSS для двух сборок подставить before и after. Для полного Motion убрать фильтр. В Client предупреждение xUnit2031 из Ep0055Us0016Tk0003Tests.cs разрешено только в проверочной команде.

```powershell
$r = 'D:/DeepSpaceSaga/artifacts/validation/meeting-parallel/1797686015376'
$env:TEMP=$r
$env:TMP=$r
$env:DSS_VALIDATION_ROOT=$r
dotnet build src/DeepSpaceSaga.Client -c Release --artifacts-path "$r/$tag" -p:NuGetAudit=false -m:1 -nr:false
dotnet test "tests/DeepSpaceSaga.$layer.Tests" -c Release --artifacts-path "$r/after" -p:NuGetAudit=false -m:1 -p:WarningsNotAsErrors=xUnit2031 -nr:false --filter "FullyQualifiedName~Approach|FullyQualifiedName~PilotSpeed|FullyQualifiedName~Intercept|FullyQualifiedName~Meeting|FullyQualifiedName~Rendezvous|FullyQualifiedName~DynamicContact|FullyQualifiedName~FlightOrder|FullyQualifiedName~FlightSave|FullyQualifiedName~TurnLock|FullyQualifiedName~NavigationTrajectory|FullyQualifiedName~Ep0055Us0019|FullyQualifiedName~Ep0055Us0018|FullyQualifiedName~Ep0055Us0017|FullyQualifiedName~Ep0055Us0016|FullyQualifiedName~VelocityPlan|FullyQualifiedName~SpeedPlan|FullyQualifiedName~Throttle|FullyQualifiedName~Ep0055Us0009Tk0004" --results-directory "$r" --logger "trx;LogFileName=$report.trx"
```

[Client](D:/DeepSpaceSaga/artifacts/validation/meeting-parallel/1797686015376/ClientFinal.trx) 111/111, [Motion](D:/DeepSpaceSaga/artifacts/validation/meeting-parallel/1797686015376/MotionAll.trx) 1366/1367, [Engine](D:/DeepSpaceSaga/artifacts/validation/meeting-parallel/1797686015376/Engine.trx) 78/79. Два прежних падения воспроизведены теми же тестами на исходных сборках с идентичными сообщениями. [ForbiddenCallsTests](D:/DeepSpaceSaga/artifacts/validation/meeting-parallel/1797686015376/BaseMotion.trx) проверяет исходники TacticalBattle, [ResourceSurveyTests](D:/DeepSpaceSaga/artifacts/validation/meeting-parallel/1797686015376/BaseEngine.trx) сравнивает JSON координат. Эти участки не изменены. Ручная приёмка в игре открыта.
