---
ticket: EP-maintenance-US-0067-TK-0037
story: EP-maintenance-US-0067
stage: done
---

# Сохранить короткий заход ApproachTo при разгоне

[История](../EP-maintenance-US-0067-maneuver-scenario.md)

На снимке №245 сценария Default_500 при разгоне от 982,44 до 6 000 м/с прогноз прохода через AST-0002, 0004, 0005, 0012, 0017 и 0020 увеличивается на 95–106 с за один шаг. Корабль уходит на лишнюю петлю. Смена стороны поворота происходит лишь в части случаев.

## Code context

- В Motion ограничить исправление динамическим ApproachTo в PilotNavigation и при необходимости отдельным расчётом захода в этом слое. Сохранить скорость пилота, предел поворота, выход по курсу цели и прогноз при текущей скорости. Не менять Интерсепт и Встречу.
- В DeepSpaceSaga.Motion.Tests воспроизвести шесть случаев снимка без зависимости от файла сохранения. Проверять непрерывность прогноза и исполнение до прохода при разгоне 40 м/с². Сверить поведение на всех 20 целях.

## Результат

При разгоне растёт радиус разворота. На финальной прямой PilotNavigation.LeadPassTurn учитывает радиус при ожидаемой скорости и целится на линию движения объекта с запасом полсекунды. Вспомогательный расчёт задаёт только поворот в пределах текущего шага. Скоростью управляет пилот. Последние полсекунды, прогноз при текущей скорости и завершение прохода используют обычное решение для реальной цели. Фриз не вводился.

Все шесть вариантов Snapshot245KeepsShortPassWhileAccelerating [воспроизвели сбой до правки](D:/DeepSpaceSaga/artifacts/validation/approach-acceleration/1797586379198/Before.trx). После правки проверены выход по курсу цели, ограничение угловой скорости, сохранение тяги, отсутствие скачка времени и завершение на первом заходе. [Прогон по 20 целям](D:/DeepSpaceSaga/artifacts/validation/approach-acceleration/1797586379198/targets.log) с шагом 50 мс и [повтор шести случаев](D:/DeepSpaceSaga/artifacts/validation/approach-acceleration/1797586379198/irregular.log) с шагами 13–19 мс прошли без прежних петель.

Профильные проверки dotnet test из корня DSS

- [Motion](D:/DeepSpaceSaga/artifacts/validation/approach-acceleration/1797586379198/Motion.trx) — 75 из 75 с фильтром `FullyQualifiedName~Approach|FullyQualifiedName~PilotSpeed|FullyQualifiedName~CoastIntercept|FullyQualifiedName~MeetingTurn`.
- [Engine](D:/DeepSpaceSaga/artifacts/validation/approach-acceleration/1797586379198/EngineFinal.trx) и [Client](D:/DeepSpaceSaga/artifacts/validation/approach-acceleration/1797586379198/Client.trx) — по 14 из 14 с фильтром `FullyQualifiedName~ApproachTo`. Для Client при повторном запуске применён `-p:WarningsNotAsErrors=xUnit2031` из-за [ошибки сборки](D:/DeepSpaceSaga/artifacts/validation/approach-acceleration/1797586379198/Client.log) в неизменённом Ep0055Us0016Tk0003Tests.cs на строке 60.

Ручная приёмка в игре открыта.
