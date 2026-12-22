---
epic: EP-maintenance
story: EP-maintenance-US-0090-flight-clock
stage: done
---
# Время и точность движения

Игрок видит согласованную с движком траекторию на всех скоростях, при остановке времени и после возобновления.

- [EP-maintenance-US-0090-TK-0001-pause](EP-maintenance-US-0090-TK-0001-pause/EP-maintenance-US-0090-TK-0001-pause.md) Согласовать подтверждённую паузу и время прогноза без накопленного опережения.
- [EP-maintenance-US-0090-TK-0002-cycles](EP-maintenance-US-0090-TK-0002-cycles/EP-maintenance-US-0090-TK-0002-cycles.md) Не применять разовые команды раньше срока из-за внутренних экономических шагов.
- [EP-maintenance-US-0090-TK-0003-dock](EP-maintenance-US-0090-TK-0003-dock/EP-maintenance-US-0090-TK-0003-dock.md) Устранить расхождение при попадании на границу зоны стыковки.
- [EP-maintenance-US-0090-TK-0004-arrival](EP-maintenance-US-0090-TK-0004-arrival/EP-maintenance-US-0090-TK-0004-arrival.md) Уточнить момент выхода на курс и перехода к удержанию или орбите.

Повторное ревью и сборка Release. Целевая выборка dotnet test прошла 668/668, включая все проверяемые здесь регрессии. Расширенная выборка прошла 1582/1606. Остаются сбои тестов Demo, локализации и боёв. Проверка выполнена в памяти, без нативного запуска игры. Замеры и список тестов — D:/DeepSpaceSaga/artifacts/validation/solar-fixes/20261222-163031/Validation.md.
