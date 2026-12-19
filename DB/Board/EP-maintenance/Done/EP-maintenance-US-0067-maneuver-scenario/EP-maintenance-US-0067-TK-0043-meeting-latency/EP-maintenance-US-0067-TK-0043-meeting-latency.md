---
ticket: EP-maintenance-US-0067-TK-0043
story: EP-maintenance-US-0067
stage: done
---

# Сократить задержку прогноза встречи

[История](../EP-maintenance-US-0067-maneuver-scenario.md) · [Зависимость TK-0042](../EP-maintenance-US-0067-TK-0042-meeting-bounds/EP-maintenance-US-0067-TK-0042-meeting-bounds.md). В 15 из 120 расчётов на снимке №50 полная линия заняла более 100 мс. Ускорить проверку, сохраняя выбор варианта, шаг физики, все точки и время финиша.

## Реализация и критерии

- В Motion задействовать освободившийся поток построения для проверки группы в MeetingForecast. Не более четырёх участников, одно выполнение на проверку, первое расхождение по времени.
- В CoastIntercept и CoastIntercept.Curves ограничить проверку касательной подтверждённым сроком конкурента и применить относительную скорость на прямой. Равенство выигрывает касательная.
- В ArrivalPlan и HoldMotion сократить вычисления углов и прямолинейного движения без изменения округления.
- В MeetingBounds обосновать границы для медленных целей, при неопределённости использовать полный контроллер.
- Добавить регрессии в Motion.Tests. Сопоставить Release до и после на снимке №50, включая восемь тяжёлых сочетаний. Сравнить полные траектории и фактические полёты, проверить предельные случаи, повторить профильные и расширенные тесты. Отдельно указать превышения 100 мс.

## Что изменилось

1. В MeetingForecast один поток строит группу, до трёх проверяют варианты. Закончив построение, первый поток забирает свободные проверки по порядку. Interlocked.Exchange разрешает выполнение ровно одному участнику. До возврата ждём проверки группы, выбираем самое раннее расхождение и учитываем отмену.
2. В CoastIntercept.Curves для касательной с ранним входом ограничиваем срок расчёта известной верхней границей конкурирующего варианта. Сохраняем сам граничный момент. При неизвестной границе используем полный горизонт.
3. В CoastIntercept.FirstEntry после завершения дуги ограничиваем скорость изменения дистанции модулем относительной скорости с запасом 0,000001 единицы/мс для округления. Условие действует только на прямой при линейном движении цели в проверенном диапазоне. Для дуг и орбит остаётся общая оценка.
4. ArrivalPlan использует точное вычитание целых оборотов на интервале [0,1080). Для остальных углов сохранён остаток от деления. HoldMotion сохраняет порядок округления и использует sinc(0) = 1.
5. В MeetingBounds.IsBrakingLine нижний предел скорости цели снижен до 700 м/с. Для бокового отклонения до 0,75 м коррекция угла не превосходит 0,6 × 0,00075 / 0,7 < 0,00065 рад. Даже смена знака укладывается в 100 мс при 1°/с. После пересечения линии боковое смещение ограничено полным шагом и половиной следующего при возврате курса. С запасом на округление 1,5 × 0,6 × 0,00065 + 0,0001 < 0,00075 км. Продольная потеря за 600 с меньше 0,77 м. Вместе с начальной погрешностью до 6,1 м сохраняется допуск 10 м для оценки торможения. При входе требуются совпадение курсов, поперечная ошибка не выше 1 мм и прежние ограничения контроллера. Если условия не выполнены, этот способ определения верхней границы не используется.

## Парные измерения

Исходный коммит db8a5ffef. Одна рабочая папка с неизменёнными параллельными правками, отдельные сборки before и after. Release, .NET 8, DOTNET_TieredCompilation=0, без запуска окна. Снимок tactical-map-20261218-120301-254-seq50.json, момент 13 740 мс. Обе сборки загружены в один процесс в разные AssemblyLoadContext. После прогрева порядок вычислений чередовался, сериализация и сравнение вне таймера. Медиана по двум средним значениям, P95 по ближайшему рангу с округлением вверх. Все значения в мс. Порог 100 мс относится к полному прогнозу.

| Выборка | Пар | Медиана до → после | P95 до → после | Максимум до → после | Выше 100 мс до → после |
|---|---:|---:|---:|---:|---:|
| Тяжёлые сочетания | 128 | 88,40 → 64,14 | 112,03 → 83,74 | 113,69 → 129,06 | 26 → 1 |
| Все 20 целей | 120 | 46,72 → 31,31 | 98,64 → 71,99 | 115,30 → 86,24 | 5 → 0 |
| AST-0016, отдельный повтор торможения | 40 | 88,98 → 67,16 | 93,95 → 72,19 | 98,26 → 124,51 | 0 → 1 |
| С нуля и до полной остановки | 40 | 50,70 → 32,19 | 123,38 → 85,90 | 131,86 → 100,23 | 6 → 1 |
| Случайные параметры | 500 | 2,45 → 1,95 | 39,76 → 20,74 | 199,62 → 102,69 | 6 → 1 |

- [Основная серия](D:/DeepSpaceSaga/artifacts/validation/meeting-latency/1797717474227/paired.csv). По 16 повторов разгона к AST-0001, 0002, 0007, 0008, 0009, 0016, 0019 и торможения к AST-0016. Все цели по три раза для 1249,6 → 6000 м/с и 6000 → 3500 м/с. У AST-0007 медиана 111,81 → 83,42 мс, превышения 16 → 0. Средние выделения на тяжёлый прогноз 67,66 → 27,88 МБ, процессорное время 260,13 → 219,85 мс.
- [Дополнительная серия](D:/DeepSpaceSaga/artifacts/validation/meeting-latency/1797717474227/extra.csv). Отдельные 40 повторов AST-0016, 40 предельных разгонов и торможений, 500 случайных сценариев (seed 61837 + номер повтора), 20 встреч на постоянной скорости, 60 ApproachTo и 60 перехватов. В четырёх замерах встречи из 848 превышено 100 мс. Максимум на тяжёлой выборке вырос. Причина единичных задержек при торможении к AST-0016 не установлена. Гарантии в 100 мс для всех случаев нет.
- Для 968 пар совпали хеши полных сериализованных результатов с 445 770 точками, из них 410 028 точек в 848 парах встреч. [Кэш клиента](D:/DeepSpaceSaga/artifacts/validation/meeting-latency/1797717474227/progress.csv). При опросе с паузой 1 мс медиана выдачи первых 4 секунд траектории 14,83 → 14,90 мс, полной линии 60,31 → 45,32 мс. Промежуточные точки сверялись с готовой линией, ошибок нет. FPS и ручная приёмка не проверялись.

## Глубокая проверка

- 600 полётов, 721 148 шагов. [До](D:/DeepSpaceSaga/artifacts/validation/meeting-latency/1797717474227/motion-before.csv) и [после](D:/DeepSpaceSaga/artifacts/validation/meeting-latency/1797717474227/motion-after.csv) идентичны, включая хеши последовательностей движения. В 300 парах шагов 173 и 1000 мс совпадают время и статус. 54 полёта дошли до лимита времени стенда в обеих сборках.
- 288 зеркальных пар, 60 прогонов с переменным шагом и 28 проверок шага симуляции. [До](D:/DeepSpaceSaga/artifacts/validation/meeting-latency/1797717474227/edges-before.csv) и [после](D:/DeepSpaceSaga/artifacts/validation/meeting-latency/1797717474227/edges-after.csv) идентичны.
- 20 000 пар решений для касательной и столько же для кривой. [До](D:/DeepSpaceSaga/artifacts/validation/meeting-latency/1797717474227/geo-before.csv) и [после](D:/DeepSpaceSaga/artifacts/validation/meeting-latency/1797717474227/geo-after.csv) идентичны. [Контроллер](D:/DeepSpaceSaga/artifacts/validation/meeting-latency/1797717474227/random.csv). 47 639 проверок сроков и 4608 сравнений группового и последовательного расчёта без расхождений.
- [40 000 проверок границ](D:/DeepSpaceSaga/artifacts/validation/meeting-latency/1797717474227/bound-checks.csv). Половина сосредоточена на малой скорости, включая 700 м/с, ближайшее меньшее значение double, скорость AST-0007 и диапазон до 1 км/с. Нет нарушений оценок. Для 4163 случаев верхняя граница осталась неизвестной. На части примеров дополнительно сопоставлен полный RendezvousPlan.Step.

## Регрессии

Добавлены 13 случаев в MeetingBoundsTests и MeetingForecastTests. Охвачены граничная скорость и отклонения при торможении, точный срок синхронизации, поиск входа по миллисекундам, углы, занятие свободного потока без повторного выполнения и разгон к AST-0007 с последовательным эталоном. Четыре прогона по 41/41 с RendezvousScoreTests — [прогон 1](D:/DeepSpaceSaga/artifacts/validation/meeting-latency/1797717474227/Focus1.trx), [прогон 2](D:/DeepSpaceSaga/artifacts/validation/meeting-latency/1797717474227/Focus2.trx), [прогон 3](D:/DeepSpaceSaga/artifacts/validation/meeting-latency/1797717474227/Focus3.trx), [прогон 4](D:/DeepSpaceSaga/artifacts/validation/meeting-latency/1797717474227/Focus4.trx).

[Motion](D:/DeepSpaceSaga/artifacts/validation/meeting-latency/1797717474227/MotionAll.trx) 1393/1394, [Engine](D:/DeepSpaceSaga/artifacts/validation/meeting-latency/1797717474227/Engine.trx) 78/79, [Client](D:/DeepSpaceSaga/artifacts/validation/meeting-latency/1797717474227/ClientFinal.trx) 111/111. Повтор на тех же тестах с библиотеками исходной сборки дал те же сообщения в [ForbiddenCallsTests](D:/DeepSpaceSaga/artifacts/validation/meeting-latency/1797717474227/BaseMotion.trx) (TacticalBattle) и [ResourceSurveyTests](D:/DeepSpaceSaga/artifacts/validation/meeting-latency/1797717474227/BaseEngine.trx) (сравнение JSON). Эти участки не изменялись. В тестах Client ранее существовавшее предупреждение xUnit2031 в Ep0055Us0016Tk0003Tests.cs.

Команды из корня DSS. Для сборки подставить before и after, для тестов — слой и имя отчёта. Для всего Motion убрать фильтр, для повторных профильных запусков использовать фильтр ниже.

```powershell
$r = 'D:/DeepSpaceSaga/artifacts/validation/meeting-latency/1797717474227'
$env:TEMP=$r
$env:TMP=$r
$env:DSS_VALIDATION_ROOT=$r
dotnet build src/DeepSpaceSaga.Client -c Release --artifacts-path "$r/$tag" -p:NuGetAudit=false -m:1 -nr:false
$filter='FullyQualifiedName~Approach|FullyQualifiedName~PilotSpeed|FullyQualifiedName~Intercept|FullyQualifiedName~Meeting|FullyQualifiedName~Rendezvous|FullyQualifiedName~DynamicContact|FullyQualifiedName~FlightOrder|FullyQualifiedName~FlightSave|FullyQualifiedName~TurnLock|FullyQualifiedName~NavigationTrajectory|FullyQualifiedName~Ep0055Us0019|FullyQualifiedName~Ep0055Us0018|FullyQualifiedName~Ep0055Us0017|FullyQualifiedName~Ep0055Us0016|FullyQualifiedName~VelocityPlan|FullyQualifiedName~SpeedPlan|FullyQualifiedName~Throttle|FullyQualifiedName~Ep0055Us0009Tk0004'
$focused='FullyQualifiedName~MeetingForecastTests|FullyQualifiedName~MeetingBoundsTests|FullyQualifiedName~RendezvousScoreTests|FullyQualifiedName~MeetingLatencyTests'
dotnet test "tests/DeepSpaceSaga.$layer.Tests" -c Release --artifacts-path "$r/after" -p:NuGetAudit=false -m:1 -p:WarningsNotAsErrors=xUnit2031 -nr:false --filter $filter --results-directory "$r" --logger "trx;LogFileName=$report.trx"
git diff --cached --check
```
