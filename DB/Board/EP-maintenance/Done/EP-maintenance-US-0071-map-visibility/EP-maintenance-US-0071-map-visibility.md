---
story: EP-maintenance-US-0071
epic: EP-maintenance
stage: done
---

# Читаемая карта и доступные меню

Как пилот я хочу видеть корабль и маршрут на карте и пользоваться меню даже при крупном масштабе интерфейса. Основа — [EP-0055](../../../EP-0055-navigation-commands/Documentation.md) и [полигон US-0067](../EP-maintenance-US-0067-maneuver-scenario/EP-maintenance-US-0067-maneuver-scenario.md). Новые команды в интерфейс не добавлять.

## Тикеты и критерии приёмки

- [EP-maintenance-US-0071-TK-0001](./EP-maintenance-US-0071-TK-0001-overlay/EP-maintenance-US-0071-TK-0001-overlay.md) — Согласовать приоритет отрисовки и мыши для меню поверх панели карты в 1280×720 при 150%.
- [EP-maintenance-US-0071-TK-0002](./EP-maintenance-US-0071-TK-0002-follow-camera/EP-maintenance-US-0071-TK-0002-follow-camera.md) — В режиме слежения при перекрытии центра панелями оставить корабль в видимой части карты.
- [EP-maintenance-US-0071-TK-0003](./EP-maintenance-US-0071-TK-0003-fit-route/EP-maintenance-US-0071-TK-0003-fit-route.md) — Для активного маршрута и черновика помещать оставшиеся точки и кривую в кадр и отмечать цель за краем.
- [EP-maintenance-US-0071-TK-0004](./EP-maintenance-US-0071-TK-0004-arrows/EP-maintenance-US-0071-TK-0004-arrows.md) — Рисовать стрелки перестановки точек независимо от шрифта.
- [EP-maintenance-US-0071-TK-0005](./EP-maintenance-US-0071-TK-0005-map-locale/EP-maintenance-US-0071-TK-0005-map-locale.md) — Локализовать слои карты в RU и EN.

## Результат

Проверены отрисовка Skia и обработка ввода, включая 1280×720 при 150% и первые два кадра Default_500. Кадры приведены в тикетах.
