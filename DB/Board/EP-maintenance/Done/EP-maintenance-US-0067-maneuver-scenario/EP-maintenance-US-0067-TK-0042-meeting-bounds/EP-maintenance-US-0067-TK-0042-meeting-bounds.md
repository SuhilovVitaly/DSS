---
ticket: EP-maintenance-US-0067-TK-0042
story: EP-maintenance-US-0067
stage: done
---

# Ускорить поиск и проверку вариантов встречи

[История](../EP-maintenance-US-0067-maneuver-scenario.md) · Зависимость — TK-0041.

## Задача и критерии

Пилот хочет получать полный прогноз встречи быстрее при сохранении всех точек и времени контакта. Реализовать адаптивный поиск касательной на исходной сетке, исключение проигрывающих кривых, ускорение предельных поворотов с тягой, одновременное построение и проверку с общим лимитом в четыре потока, нижнюю и верхнюю оценки времени завершения. При неопределённости использовать полный расчёт. Сохранить выбор касательной при равенстве и последовательную физику полёта.

## Code context

- Motion — CoastIntercept.cs, CoastIntercept.Curves.cs, ApproachPursuitMath.Rendezvous.cs, RendezvousScore.cs, MeetingForecast.cs, новый MeetingBounds.cs.
- Motion.Tests — MeetingForecastTests.cs и новые MeetingBoundsTests.cs. Регрессии на границах выбора, отмену, порядок и параллелизм. Повторить сравнение точности и производительности с 14ccd5575 на снимке №50 и дополнительных сценариях. Отдельно измерить долю полных прогнозов дольше целевых 100 мс.

## Реализация

- В поиске касательной пропускаются только целые интервалы исходной сетки до ближайшей возможной смены знака невязки, пересечения окружности поворота или перехода угла через ноль. На границах сохраняется прежнее уточнение.
- Для каждой кривой учтены уже найденная длина и нижняя граница времени сближения. Сохранены равные варианты и точность вычисления корней.
- При одновременном насыщении поворота и тяги используется тот же интеграл HoldMotion.SampleArc. Вблизи порогов сохраняется штатный контроллер.
- Для групп прогноза один поток строит отсчёты, до трёх проверяют их по мере поступления. При любом порядке выполнения выбирается первое по времени расхождение. Остаток отбрасывается.
- MeetingBounds учитывает ограничения тяги, поворота и шаг синхронизации. Верхняя граница известна при гарантированном удержании в зоне или на проверенной линии торможения. Неоднозначное сравнение возвращается к штатной оценке. При одинаковом времени побеждает касательная.

## Сравнение Release до и после

Исходная версия 14ccd5575. Одна рабочая папка с теми же параллельными изменениями интерфейса и изображений, две отдельные сборки, .NET 8, 8 логических процессоров, DOTNET_TieredCompilation=0. Снимок tactical-map-20261218-120301-254-seq50.json, 20 астероидов, 13 740 мс, поворот 4°/с, разгон и торможение 40 м/с². После прогрева по три расчёта на цель с разгоном 1249,6 → 6000 м/с и торможением 6000 → 3500 м/с. P95 по ближайшему рангу с округлением вверх.

| 120 полных прогнозов встречи | До | После |
|---|---:|---:|
| Медиана | 105,16 мс | 58,94 мс |
| P95 | 233,34 мс | 114,48 мс |
| Максимум | 283,37 мс | 132,90 мс |
| Не дольше 100 мс | 55 | 105 |
| Суммарное время | 13,52 с | 7,62 с |
| Суммарное процессорное время | 26,16 с | 21,55 с |
| Выделения всех потоков | 7723 МБ | 7539 МБ |

Цель в 100 мс для каждого расчёта остаётся открытой. Самый долгий основной расчёт после оптимизации — разгон к AST-0007. Измерялся прогноз в памяти, без окна игры. Влияние на FPS и ручная приёмка открыты.

- [Основное сравнение](D:/DeepSpaceSaga/artifacts/validation/meeting-bounds/1797716292735/comparison.csv). Побайтно совпали 180 сериализованных прогнозов трёх манёвров с 68 642 точками, включая время, длину и состояние. Совпали хеши всех 80 повторов и 40 запросов начального участка. При постоянных 6000 м/с медиана встречи 0,94 → 1,07 мс. При тяге медиана ApproachTo 40,75 → 25,64 мс. Для перехвата первая серия дала 24,80 → 28,77 мс, [отдельные 160 сравнений](D:/DeepSpaceSaga/artifacts/validation/meeting-bounds/1797716292735/control.csv) дали 25,76 → 25,38 мс с теми же результатами по каждой траектории.
- [Дополнительные 540 прогнозов](D:/DeepSpaceSaga/artifacts/validation/meeting-bounds/1797716292735/stress.csv). В 20 разгонах с нуля и 20 полных торможениях число превышений 100 мс снизилось с 22 до 12, максимум с 260,88 до 143,78 мс. Ещё 500 случаев со случайными курсами, скоростями, смещением времени, дистанциями и поворотами, включая близкие скорости. Максимум 34,35 → 16,90 мс. Все результаты совпали побайтно. На 660 расчётах встречи с учётом повторов совпали 259 026 точек.
- [Частичная выдача](D:/DeepSpaceSaga/artifacts/validation/meeting-bounds/1797716292735/progress.csv). На 40 запросах с опросом кэша через 1 мс медиана до четырёх секунд линии 15,42 → 15,46 мс, P95 31,31 → 15,90 мс. Все 36 602 проверенные точки промежуточных линий совпали с полными прогнозами.
- [600 полётов](D:/DeepSpaceSaga/artifacts/validation/meeting-bounds/1797716292735/flights.csv). Совпали хеши последовательностей 721 148 шагов, включая остановку с повторным стартом и смену скорости. В 300 парах шагов 173 и 1000 мс совпали время и статус. 546 контактов и проходов, 54 недостижимые цели.
- [Дополнительные проверки](D:/DeepSpaceSaga/artifacts/validation/meeting-bounds/1797716292735/additional.csv). Совпали результаты 288 зеркальных пар, 60 прогонов с переменным шагом и 28 прогонов с шагом от 10 до 1000 мс.
- [Геометрия](D:/DeepSpaceSaga/artifacts/validation/meeting-bounds/1797716292735/geometry.csv). Seed 42248, по 20 000 сравнений касательных и кривых, включая окружности, переход угла через ноль, почти равные скорости и блокировки. Расхождений нет.
- [Контроллер](D:/DeepSpaceSaga/artifacts/validation/meeting-bounds/1797716292735/random.csv). Seed 774011, 47 639 проверок оценки времени по полному контроллеру и его срокам на 10 000 сценариев. На первых 300 сценариях совпали 4608 шагов группового и последовательного расчётов.
- [Оценки времени](D:/DeepSpaceSaga/artifacts/validation/meeting-bounds/1797716292735/bound-checks.csv). Seed 4567, 20 000 проверок в зоне и на линии торможения. Все времена попали в рассчитанные границы. В 19 901 случае границы совпали, в 87 верхняя граница осталась неизвестной.

## Регрессии и проверки

14 новых случаев в MeetingForecastTests и MeetingBoundsTests. Проверены порядок завершения и ранний старт задач, границы движения, исходная сетка, семейства кривых, предельная тяга и переходы. Четыре повторных запуска по 28/28 с RendezvousScoreTests — [прогон 1](D:/DeepSpaceSaga/artifacts/validation/meeting-bounds/1797716292735/Focus1.trx), [прогон 2](D:/DeepSpaceSaga/artifacts/validation/meeting-bounds/1797716292735/Focus2.trx), [прогон 3](D:/DeepSpaceSaga/artifacts/validation/meeting-bounds/1797716292735/Focus3.trx), [прогон 4](D:/DeepSpaceSaga/artifacts/validation/meeting-bounds/1797716292735/Focus4.trx).

Команды из корня DSS. Для сборок подставить before и after. Для полного Motion убрать фильтр. В Client сохранено прежнее предупреждение xUnit2031 из Ep0055Us0016Tk0003Tests.cs.

```powershell
$r = 'D:/DeepSpaceSaga/artifacts/validation/meeting-bounds/1797716292735'
$env:TEMP=$r
$env:TMP=$r
$env:DSS_VALIDATION_ROOT=$r
dotnet build src/DeepSpaceSaga.Client -c Release --artifacts-path "$r/$tag" -p:NuGetAudit=false -m:1 -nr:false
dotnet test "tests/DeepSpaceSaga.$layer.Tests" -c Release --artifacts-path "$r/after" -p:NuGetAudit=false -m:1 -p:WarningsNotAsErrors=xUnit2031 -nr:false --filter "FullyQualifiedName~Approach|FullyQualifiedName~PilotSpeed|FullyQualifiedName~Intercept|FullyQualifiedName~Meeting|FullyQualifiedName~Rendezvous|FullyQualifiedName~DynamicContact|FullyQualifiedName~FlightOrder|FullyQualifiedName~FlightSave|FullyQualifiedName~TurnLock|FullyQualifiedName~NavigationTrajectory|FullyQualifiedName~Ep0055Us0019|FullyQualifiedName~Ep0055Us0018|FullyQualifiedName~Ep0055Us0017|FullyQualifiedName~Ep0055Us0016|FullyQualifiedName~VelocityPlan|FullyQualifiedName~SpeedPlan|FullyQualifiedName~Throttle|FullyQualifiedName~Ep0055Us0009Tk0004" --results-directory "$r" --logger "trx;LogFileName=$report.trx"
```

[Client](D:/DeepSpaceSaga/artifacts/validation/meeting-bounds/1797716292735/ClientFinal.trx) 111/111, [Motion](D:/DeepSpaceSaga/artifacts/validation/meeting-bounds/1797716292735/MotionAll.trx) 1380/1381, [Engine](D:/DeepSpaceSaga/artifacts/validation/meeting-bounds/1797716292735/Engine.trx) 78/79. Оба падения воспроизведены с идентичными сообщениями на исходных сборках. [ForbiddenCallsTests](D:/DeepSpaceSaga/artifacts/validation/meeting-bounds/1797716292735/BaseMotion.trx) проверяет исходники TacticalBattle, [ResourceSurveyTests](D:/DeepSpaceSaga/artifacts/validation/meeting-bounds/1797716292735/BaseEngine.trx) сравнивает JSON координат. Эти участки не изменялись.
