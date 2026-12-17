---
story: EP-maintenance-US-0066
epic: EP-maintenance
stage: done
---

# Навигация после ревью EP-0055

Как пилот хочу видеть достоверный прогноз и сохранять контроль над приказом при изменении полёта и загрузке.

Исправить шесть замечаний P1 и десять P2 в порядке ревью. Для приёмки выполнить регрессии по каждому тикету и повторно проверить [EP-0055](../../../EP-0055-navigation-commands/Documentation.md). Игровая приёмка остаётся у владельца.

- [EP-maintenance-US-0066-TK-0001](./EP-maintenance-US-0066-TK-0001-turn/EP-maintenance-US-0066-TK-0001-turn.md) — Боковая точка вне радиуса разворота вызывает бесконечный облёт
- [EP-maintenance-US-0066-TK-0002](./EP-maintenance-US-0066-TK-0002-cadence/EP-maintenance-US-0066-TK-0002-cadence.md) — Промежуточный снимок меняет траекторию перехвата
- [EP-maintenance-US-0066-TK-0003](./EP-maintenance-US-0066-TK-0003-limit/EP-maintenance-US-0066-TK-0003-limit.md) — Недоступный предел скорости прерывает действующий приказ
- [EP-maintenance-US-0066-TK-0004](./EP-maintenance-US-0066-TK-0004-fuel/EP-maintenance-US-0066-TK-0004-fuel.md) — Предпросмотр списывает резерв рейса из свободного топлива
- [EP-maintenance-US-0066-TK-0005](./EP-maintenance-US-0066-TK-0005-hidden/EP-maintenance-US-0066-TK-0005-hidden.md) — Синхронизация принимает скрытый контакт
- [EP-maintenance-US-0066-TK-0006](./EP-maintenance-US-0066-TK-0006-tutorial/EP-maintenance-US-0066-TK-0006-tutorial.md) — Автоматика обходит обучение у станции Авроры
- [EP-maintenance-US-0066-TK-0007](./EP-maintenance-US-0066-TK-0007-pass/EP-maintenance-US-0066-TK-0007-pass.md) — Прогноз одиночного пролёта расходится с циклом двигателя
- [EP-maintenance-US-0066-TK-0008](./EP-maintenance-US-0066-TK-0008-resume/EP-maintenance-US-0066-TK-0008-resume.md) — Возобновление пролёта сбрасывает идентификатор и замедление
- [EP-maintenance-US-0066-TK-0009](./EP-maintenance-US-0066-TK-0009-manual/EP-maintenance-US-0066-TK-0009-manual.md) — Ручное управление после ухода теряет маршрут
- [EP-maintenance-US-0066-TK-0010](./EP-maintenance-US-0066-TK-0010-receipt/EP-maintenance-US-0066-TK-0010-receipt.md) — Вытеснение квитанции перезапускает отложенный маршрут
- [EP-maintenance-US-0066-TK-0011](./EP-maintenance-US-0066-TK-0011-render/EP-maintenance-US-0066-TK-0011-render.md) — Между снимками корабль летит по инерции вопреки приказу
- [EP-maintenance-US-0066-TK-0012](./EP-maintenance-US-0066-TK-0012-time/EP-maintenance-US-0066-TK-0012-time.md) — Время совпадения скоростей включает свободный ход
- [EP-maintenance-US-0066-TK-0013](./EP-maintenance-US-0066-TK-0013-save/EP-maintenance-US-0066-TK-0013-save.md) — Загрузка принимает несовместимые фазы и оси
- [EP-maintenance-US-0066-TK-0014](./EP-maintenance-US-0066-TK-0014-escape/EP-maintenance-US-0066-TK-0014-escape.md) — Уход от угрозы запускается без подтверждения
- [EP-maintenance-US-0066-TK-0015](./EP-maintenance-US-0066-TK-0015-switch/EP-maintenance-US-0066-TK-0015-switch.md) — Для перехвата и стыковки недоступны помощники времени
- [EP-maintenance-US-0066-TK-0016](./EP-maintenance-US-0066-TK-0016-warning/EP-maintenance-US-0066-TK-0016-warning.md) — Приказ остановки скрывает необходимость повторного захода

## Итог

Выполнено 16 исправлений. Пройдены 329 исходных сценариев EP-0055, 27 новых регрессионных случаев и 152 смежных случая из реестра эпика. Повторное ревью охватывает 22 истории и 115 исходных тикетов. В расширенной выборке сохранились 16 падений предыдущего прогона, новых падений нет.

Проверка выполнена на локальных изменениях поверх `2d30ea7a1` в общей рабочей папке. Проверки без запуска игры. Ручная приёмка и публикация остаются отдельными действиями.

Сборка Release с `--artifacts-path`, тесты через `dotnet test` с фильтрами EP-0055, смежных методов и расширенной регрессии. Артефакты находятся в `D:/DeepSpaceSaga/artifacts/validation/ep55-fixes/1797520170301/`. Именованные тесты и смежные методы записаны в `*.epic.trx`, два смежных теста экономики входят в `EconomyBalance.wide.trx`. Расширенный прогон записан в `*.wide.trx`.
