---
epic: EP-maintenance
story: EP-maintenance-US-0092-navigation-checks
stage: done
---
# Точность сближения и проверки карты

Игрок видит согласованную с движком траекторию на всех скоростях, при остановке времени и после возобновления.

- [EP-maintenance-US-0092-TK-0001-stations](EP-maintenance-US-0092-TK-0001-stations/EP-maintenance-US-0092-TK-0001-stations.md) Проверить выбор станции на паузе и восстановление построений в исходном многостанционном сценарии.
- [EP-maintenance-US-0092-TK-0002-clock](EP-maintenance-US-0092-TK-0002-clock/EP-maintenance-US-0092-TK-0002-clock.md) Проверить остановку календаря на паузе на корректном исходном состоянии мира.
- [EP-maintenance-US-0092-TK-0003-sampling](EP-maintenance-US-0092-TK-0003-sampling/EP-maintenance-US-0092-TK-0003-sampling.md) Сохранять остаток шага встречи и подхода на дистанцию при дроблении времени.
- [EP-maintenance-US-0092-TK-0004-continuation](EP-maintenance-US-0092-TK-0004-continuation/EP-maintenance-US-0092-TK-0004-continuation.md) Проверять незавершённый шаг сближения при восстановлении полёта.

Повторное ревью и сборка Release. Целевая выборка dotnet test прошла 668/668, включая все проверяемые здесь регрессии. Расширенная выборка прошла 1582/1606. Остаются сбои тестов Demo, локализации и боёв. Проверка выполнена в памяти, без нативного запуска игры. Замеры и список тестов — D:/DeepSpaceSaga/artifacts/validation/solar-fixes/20261222-163031/Validation.md.
