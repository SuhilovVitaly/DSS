---
story: EP-maintenance-US-0084
epic: EP-maintenance
stage: done
---

# Встреча с орбитальной целью при малой скорости корабля

Как пилот я хочу видеть достижимый маршрут и оставшееся время при изменении тяги, масштаба, скорости симуляции и при загрузке полёта. Сценарий Default_500. Сохраняются управление скоростью у пилота, ограничения двигателя и текущие элементы интерфейса.

Связано с [EP-0055](../../../EP-0055-navigation-commands/Documentation.md) и [проверками манёвров US-0067](../EP-maintenance-US-0067-maneuver-scenario/EP-maintenance-US-0067-maneuver-scenario.md).

## Задачи и критерии

- [EP-maintenance-US-0084-TK-0001](./EP-maintenance-US-0084-TK-0001-catch/EP-maintenance-US-0084-TK-0001-catch.md) — Расчёт времени встречи
- [EP-maintenance-US-0084-TK-0002](./EP-maintenance-US-0084-TK-0002-plot/EP-maintenance-US-0084-TK-0002-plot.md) — Проверка карты и сохранений
- [EP-maintenance-US-0084-TK-0003](./EP-maintenance-US-0084-TK-0003-guide/EP-maintenance-US-0084-TK-0003-guide.md) — Уточнение правил построения
- [EP-maintenance-US-0084-TK-0004](./EP-maintenance-US-0084-TK-0004-world-save/EP-maintenance-US-0084-TK-0004-world-save.md) — Восстановление движения объектов после загрузки

## Проверка и повторное ревью

Проверка на 432 орбитальных целях seq25 × 1, 5, 10, 20 м/с. До исправлений пропущена 221 встреча, p95 построения при 1 м/с 266,89 мс. После — 1728 маршрутов, p95 при 1 м/с 0,57 мс, 203 ранее найденных пути короче, ни один дольше более чем на миллисекунду. Расхождение центров в целую миллисекунду пересечения до 0,015 м. Отдельно 72 сочетания при 0,01–0,5 м/с. Цели вне доступной дальности до предела 10¹⁰ с остаются без ETA. При 0,01 м/с медиана 37,58 → 0,57 мс. Учитываются случаи почти касательного сближения и возврата станции. Проверен SPC-1026, где погрешность курса при длине прямого участка 9,7 млн км исключала более короткий RSR. Поправка ограничена 0,1 мм. Восстановление предыдущей кривой требует точного совпадения с одним из двух расчётов. Прежний алгоритм вызывается только при загрузке несовпадающего профиля.

Протоколы `D:/DeepSpaceSaga/artifacts/validation/solar-navigation/20261221-084853/` — SlowBefore.csv, SlowFinal.csv, SlowEdge.csv, SlowEdgeFinal.csv, SlowRedMotion.trx, SlowSaveEngine.trx, SlowWorldEngine.trx. Выполнены dotnet test -c Release с фильтрами ApproachTo, PoweredApproach, ApproachProfile и NavigationTiming (Motion 36, Client 37). Engine дополнительно включает GeneratedWorldPersistence, AuthoritativeOrbitRuntime, FullMapCorrectnessCorpus и OrbitalPortSave (127). Во время первого прогона полного корпуса выявлены тестовые данные V1 с масштабом V2 и загрузка сценария без его каталога. После исправлений 127 из 127. Проверка повторного воспроизведения обоих снимков — `D:/DeepSpaceSaga/artifacts/validation/solar-navigation/20261221-084853/Replay.txt`. На 12 проходах нет дополнительных перестроений.
