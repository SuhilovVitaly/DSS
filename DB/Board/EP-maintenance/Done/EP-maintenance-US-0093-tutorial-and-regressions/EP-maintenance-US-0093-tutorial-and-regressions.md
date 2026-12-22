---
epic: EP-maintenance
story: EP-maintenance-US-0093-tutorial-and-regressions
stage: done
---
# Учебный бой и регрессионные проверки

Игрок может выиграть учебный бой по подсказкам и при игре через Enter. Проверки тактического боя, локализации и перевозок воспроизводят действующие правила игры. Движок, формат сохранений и баланс остальных боёв остаются прежними.

- [EP-maintenance-US-0093-TK-0001-tutorial](EP-maintenance-US-0093-TK-0001-tutorial/EP-maintenance-US-0093-TK-0001-tutorial.md) Учебный бой завершается победой за 60 ходов при обеих стратегиях. В сюжетной засаде сохраняется seed 1.
- [EP-maintenance-US-0093-TK-0002-world](EP-maintenance-US-0093-TK-0002-world/EP-maintenance-US-0093-TK-0002-world.md) Проверить запрет старта боя на Speed1 и Speed2 в мире без блокировки прологом.
- [EP-maintenance-US-0093-TK-0003-outcome](EP-maintenance-US-0093-TK-0003-outcome/EP-maintenance-US-0093-TK-0003-outcome.md) Исключить обход обязательных результатов боя через Esc и прямое закрытие.
- [EP-maintenance-US-0093-TK-0004-build](EP-maintenance-US-0093-TK-0004-build/EP-maintenance-US-0093-TK-0004-build.md) Проверить выбор, наведение и залп по идентификаторам дронов постоянного крыла.
- [EP-maintenance-US-0093-TK-0005-salvo](EP-maintenance-US-0093-TK-0005-salvo/EP-maintenance-US-0093-TK-0005-salvo.md) Сверить цель в отчёте залпа с отображаемым именем пилота.
- [EP-maintenance-US-0093-TK-0006-saves](EP-maintenance-US-0093-TK-0006-saves/EP-maintenance-US-0093-TK-0006-saves.md) Восстановить проверки экранов перевозок на сохранениях Demo после пролога и завершённого диалога.
- [EP-maintenance-US-0093-TK-0007-keys](EP-maintenance-US-0093-TK-0007-keys/EP-maintenance-US-0093-TK-0007-keys.md) Проверить локализацию и аргументы строк резервирования и прокрутки заказов.
- [EP-maintenance-US-0093-TK-0008-locales](EP-maintenance-US-0093-TK-0008-locales/EP-maintenance-US-0093-TK-0008-locales.md) Проверить ссылки на переводы Demo с учётом общих и сценарных ресурсов.
- [EP-maintenance-US-0093-TK-0009-meal](EP-maintenance-US-0093-TK-0009-meal/EP-maintenance-US-0093-TK-0009-meal.md) Проверить однократность пассажирской выплаты при расходе пайков в порту.
- [EP-maintenance-US-0093-TK-0010-fees](EP-maintenance-US-0093-TK-0010-fees/EP-maintenance-US-0093-TK-0010-fees.md) Сравнить оплату за груз с контрольным рейсом с учётом портового долга.
- [EP-maintenance-US-0093-TK-0011-grant](EP-maintenance-US-0093-TK-0011-grant/EP-maintenance-US-0093-TK-0011-grant.md) Проверить выдачу груза диалогом и откат выбора в контексте Demo.
- [EP-maintenance-US-0093-TK-0012-market](EP-maintenance-US-0093-TK-0012-market/EP-maintenance-US-0093-TK-0012-market.md) Проверить сохранение собственных товаров после рейса и доступную для продажи партию при наличии места на складе.

## Повторное ревью и проверка

Сборка Release без предупреждений и ошибок. В выборке US-0092 прошли 1 606 из 1 606 проверок, включая все 24 ранее падавших случая. Для теста завершения боя обновлено имя. Других отличий по составу нет. При seed 2 обучение завершается победой на 17-м ходу через Enter и на 26-м по подсказкам. Для сюжетного боя сохранён seed 1.

В дополнительной выборке прошли 98 из 106 проверок. Восемь падений за пределами исходной выборки повторились и при seed 1. Они относятся к резервированию кают, повторному бою, отчётам залпа, сохранению и переходам после обучения. Эти сценарии остаются открытыми. Проверка автоматическая, без запуска окна игры.

Команды, фильтры и результаты хранятся в D:/DeepSpaceSaga/artifacts/validation/tutorial-regression/20261222-170101/Validation.md.
