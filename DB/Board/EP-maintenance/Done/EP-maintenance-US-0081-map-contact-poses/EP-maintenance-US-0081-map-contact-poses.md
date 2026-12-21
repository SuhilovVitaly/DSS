---
story: EP-maintenance-US-0081
epic: EP-maintenance
stage: done
---

# Связать маркеры и доступность команд с текущим кадром карты

Как пилот я хочу видеть достижимый маршрут и оставшееся время при изменении тяги, масштаба, скорости симуляции и при загрузке полёта. Сценарий Default_500. Сохраняются управление скоростью у пилота, ограничения двигателя и текущие элементы интерфейса.

Связано с [EP-0055](../../../EP-0055-navigation-commands/Documentation.md) и [проверками манёвров US-0067](../EP-maintenance-US-0067-maneuver-scenario/EP-maintenance-US-0067-maneuver-scenario.md).

## Задачи и критерии

- [EP-maintenance-US-0081-TK-0001](./EP-maintenance-US-0081-TK-0001-markers/EP-maintenance-US-0081-TK-0001-markers.md) — Исправить отставание зоны и кормовой точки
- [EP-maintenance-US-0081-TK-0002](./EP-maintenance-US-0081-TK-0002-route/EP-maintenance-US-0081-TK-0002-route.md) — Привязать номер и линию к отображаемым позициям
- [EP-maintenance-US-0081-TK-0003](./EP-maintenance-US-0081-TK-0003-port/EP-maintenance-US-0081-TK-0003-port.md) — Сверить доступность стыковки в контекстном меню и на панели

## Проверка и повторное ревью

Разные координаты наблюдались при чтении последнего снимка между показами на ×100. Теперь кольца, маркеры, подписи и начало линии используют позиции данного кадра. При потере объекта старый маркер не сохраняется. Вершины прогноза в памяти остаются физическими. Исправлен пункт станции при отсутствии компьютера стыковки. В Default_500 на снимке №25 установлены двигатель, грузовой и жилой модули. Причина module_unavailable зарегистрирована в `D:/DeepSpaceSaga/artifacts/validation/solar-navigation/20261221-084853/Native6/frames.tsv`, кадр 961. Сценарий и состав модулей не менялись.

Release dotnet test, 51 успешная проверка. Фильтры ContactOverlay, PortAccessView, NavigationTiming, Ep0055Us0011, Ep0055Us0012, Ep0055Us0014, TacticalMapSmoothness, FullMapRender, MapDetailLabel, FollowTests, FlightLayout и NavigationPlot. После ревью проверены неподвижный лидер, потерянный объект, отключённый модуль и неизменность рассчитанного конца линии.
