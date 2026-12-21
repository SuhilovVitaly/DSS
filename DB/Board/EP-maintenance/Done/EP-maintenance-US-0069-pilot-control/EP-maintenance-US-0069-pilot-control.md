---
story: EP-maintenance-US-0069
epic: EP-maintenance
stage: done
---

# Независимое управление тягой и наведением

Как пилот я хочу менять курс без сброса заданной скорости и продолжать полёт после загрузки. Основа — [EP-0055](../../../EP-0055-navigation-commands/Documentation.md) и [полигон US-0067](../EP-maintenance-US-0067-maneuver-scenario/EP-maintenance-US-0067-maneuver-scenario.md). Новые команды в интерфейс не добавлять.

## Тикеты и критерии приёмки

- [EP-maintenance-US-0069-TK-0001](./EP-maintenance-US-0069-TK-0001-speed-tail/EP-maintenance-US-0069-TK-0001-speed-tail.md) — После короткого поворота и пролёта продолжать торможение до нуля при разных шагах времени.
- [EP-maintenance-US-0069-TK-0002](./EP-maintenance-US-0069-TK-0002-speed-transfer/EP-maintenance-US-0069-TK-0002-speed-transfer.md) — При смене наведения сохранять активный разгон и удержание пилота. Старые приказы загружать по прежним правилам.
- [EP-maintenance-US-0069-TK-0003](./EP-maintenance-US-0069-TK-0003-manual-range/EP-maintenance-US-0069-TK-0003-manual-range.md) — Считать явный радиус 8 км достигнутым только на 7,6–8,4 км. Зона задания допускает вход внутрь.
- [EP-maintenance-US-0069-TK-0004](./EP-maintenance-US-0069-TK-0004-lost-contact/EP-maintenance-US-0069-TK-0004-lost-contact.md) — Освобождать управление при потере цели трёх динамических манёвров. При временной недостижимости ждать.
- [EP-maintenance-US-0069-TK-0005](./EP-maintenance-US-0069-TK-0005-escape-time/EP-maintenance-US-0069-TK-0005-escape-time.md) — Уход заканчивается за 60 секунд движения мира даже после остановки пилотом.

## Результат

Задание тяги сохраняется при смене наведения и после короткого манёвра. Различаются ручной радиус и зона задания, временная недостижимость и потеря контакта. Таймер ухода учитывает время остановки.
