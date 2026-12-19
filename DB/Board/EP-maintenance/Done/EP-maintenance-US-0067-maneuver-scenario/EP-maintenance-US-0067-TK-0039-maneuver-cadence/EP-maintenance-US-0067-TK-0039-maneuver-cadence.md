---
ticket: EP-maintenance-US-0067-TK-0039
story: EP-maintenance-US-0067
stage: done
---

# Независимость манёвров от шага и прогноз с тягой

[История](../EP-maintenance-US-0067-maneuver-scenario.md) · Зависимость — TK-0038.

## Задача

Согласовать ApproachTo, перехват и встречу при дроблении времени симуляции. Учесть тягу игрока в прогнозах обеих команд контакта. Воспроизвести расхождение на снимке tactical-map-20261218-120301-254-seq50 и повторить глубокие проверки.

## Code context

PilotNavigation выбирает курс на физический интервал до 50 мс с учётом момента окончания тяги. RendezvousPlan на финальном участке использует интервалы до 100 мс. GuidanceSampling сохраняет начало незавершённого интервала и вычитает уже пройденное расстояние и время при продолжении. При смене тяги или наблюдаемых параметров расчёт начинается с текущего состояния. Для трёхдуговой кривой внутри интервала курс интерполируется до следующей физической отсечки. FlightSave проверяет сохранённые данные.

ManeuverThrottleForecast и ManeuverForecastCache воспроизводят разгон и торможение фоновым расчётом Motion. В точке выхода на заданную скорость продолжается соответствующий манёвр. Перехват заканчивается на первом контакте, встреча учитывает согласование движения. Маркер динамического перехвата и время на панели используют тот же результат. Во время расчёта доступен начальный участок без выдуманного времени контакта. Описание обновлено в NavigationCommands.md и ApproachRoutes.md.

## Проверка

[До изменения](D:/DeepSpaceSaga/artifacts/validation/flight-cadence/1797598373903/Before.trx) падали три проверки дробления шага. [Контрольные полёты](D:/DeepSpaceSaga/artifacts/validation/flight-cadence/1797598373903/before.log) воспроизвели 97 038 и 28 215 мс для AST-0009. [После изменения](D:/DeepSpaceSaga/artifacts/validation/flight-cadence/1797598373903/cadenceFinal.log) шаги 10, 16, 50, 100, 173, 250 и 1000 мс дали одно время на цель. Перехват AST-0009 занял 97 038 мс, встречи AST-0011 и AST-0002 заняли 190 160 и 193 760 мс, проход AST-0008 занял 143 408 мс.

- [600 полётов](D:/DeepSpaceSaga/artifacts/validation/flight-cadence/1797598373903/final.csv) по 20 астероидам для трёх манёвров при шагах 173 и 1000 мс. Пять режимов — полный ход, разгон с 1249,6 до 6000 м/с, торможение до 3500 м/с, смена задания с 1800 на 6000 через 30 с, остановка и новый разгон через 155 с. Состояние и время совпали во всех 300 парах. В 546 полётах достигнута цель или управление передано оставшемуся заданию скорости после прохода. В 54 случаях при торможении цель недостижима на горизонте 1600 с. Превышений тяги и скорости поворота не обнаружено.
- [180 прогнозов](D:/DeepSpaceSaga/artifacts/validation/flight-cadence/1797598373903/forecastFinal.csv) для первых трёх режимов. Все 153 рассчитанных времени совпали с полётом до миллисекунды. 27 недостижимых вариантов остались без ETA. В отладочной сборке при параллельных прогонах наиболее долгий фоновый прогноз встречи занял 4,37 с.
- [60 проверок с переменным шагом](D:/DeepSpaceSaga/artifacts/validation/flight-cadence/1797598373903/jitter.csv) от 1 до 277 мс с чередованием 6000 и 800 м/с на границах участков 4173, 6071, 9183 и 5021 мс. Сравнение до окончания полёта с одним вызовом на участок. Максимальная разница положения менее 0,004 мм. [288 зеркальных пар](D:/DeepSpaceSaga/artifacts/validation/flight-cadence/1797598373903/symmetry.csv) завершились симметрично.

Команда из DSS для каждого слоя с подстановкой имени проекта и отчёта. Для Motion дополнительный фильтр Ep0055Us0009Tk0004 не применялся.

```powershell
$r = 'D:/DeepSpaceSaga/artifacts/validation/flight-cadence/1797598373903'
dotnet test "tests/DeepSpaceSaga.$layer.Tests" --artifacts-path "$r/build" -p:NuGetAudit=false -m:1 -p:WarningsNotAsErrors=xUnit2031 -nr:false --filter "FullyQualifiedName~Approach|FullyQualifiedName~PilotSpeed|FullyQualifiedName~Intercept|FullyQualifiedName~Meeting|FullyQualifiedName~Rendezvous|FullyQualifiedName~DynamicContact|FullyQualifiedName~FlightOrder|FullyQualifiedName~FlightSave|FullyQualifiedName~TurnLock|FullyQualifiedName~NavigationTrajectory|FullyQualifiedName~Ep0055Us0019|FullyQualifiedName~Ep0055Us0018|FullyQualifiedName~Ep0055Us0017|FullyQualifiedName~Ep0055Us0016|FullyQualifiedName~VelocityPlan|FullyQualifiedName~SpeedPlan|FullyQualifiedName~Throttle|FullyQualifiedName~Ep0055Us0009Tk0004" --results-directory "$r" --logger "trx;LogFileName=$report.trx"
```

[Motion](D:/DeepSpaceSaga/artifacts/validation/flight-cadence/1797598373903/MotionVerified.trx) 85/85, [Client](D:/DeepSpaceSaga/artifacts/validation/flight-cadence/1797598373903/ClientVerified.trx) 102/102, [Engine](D:/DeepSpaceSaga/artifacts/validation/flight-cadence/1797598373903/EngineVerified.trx) 78/79. Прежний ResourceSurveyTests.cs на строке 448 сравнивает JSON обычного Route/Stop при сканировании, разница в последнем разряде координаты. Для запуска Client оставлено предупреждение xUnit2031 в Ep0055Us0016Tk0003Tests.cs на строке 60. [Полный Motion](D:/DeepSpaceSaga/artifacts/validation/flight-cadence/1797598373903/MotionAll.trx) без фильтра 1352/1353. ForbiddenCallsTests.cs на строке 25 проверяет только исходники TacticalBattle, не затронутые задачей. Ручная приёмка в игре остаётся открытой.
