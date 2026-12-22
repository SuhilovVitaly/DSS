---
epic: EP-maintenance
story: EP-maintenance-US-0091-forecast
stage: done
---
# Прогноз при движении

Игрок видит согласованную с движком траекторию на всех скоростях, при остановке времени и после возобновления.

- [EP-maintenance-US-0091-TK-0001-eta](EP-maintenance-US-0091-TK-0001-eta/EP-maintenance-US-0091-TK-0001-eta.md) Убирать пройденный путь и отсчитывать оставшееся время на ручных и автоматических маршрутах и при синхронизации.
- [EP-maintenance-US-0091-TK-0002-cadence](EP-maintenance-US-0091-TK-0002-cadence/EP-maintenance-US-0091-TK-0002-cadence.md) Повторно использовать прогноз между публикациями при неизменных условиях движения.
- [EP-maintenance-US-0091-TK-0003-reason](EP-maintenance-US-0091-TK-0003-reason/EP-maintenance-US-0091-TK-0003-reason.md) Согласовать состояние недостижимости с новым прогнозом прибытия.
- [EP-maintenance-US-0091-TK-0004-overview](EP-maintenance-US-0091-TK-0004-overview/EP-maintenance-US-0091-TK-0004-overview.md) Сохранить кадрирование M100 у маяка и станции с запасом для панели.
- [EP-maintenance-US-0091-TK-0005-jobs](EP-maintenance-US-0091-TK-0005-jobs/EP-maintenance-US-0091-TK-0005-jobs.md) Согласовать сроки новых заказов Demo с тремя импульсами разгона стартового носителя на 14 направлениях.

Повторное ревью и сборка Release. Целевая выборка dotnet test прошла 668/668, включая все проверяемые здесь регрессии. Расширенная выборка прошла 1582/1606. Остаются сбои тестов Demo, локализации и боёв. Проверка выполнена в памяти, без нативного запуска игры. Замеры и список тестов — D:/DeepSpaceSaga/artifacts/validation/solar-fixes/20261222-163031/Validation.md.
