# Карта покрытия альфы

[План и границы](PlayableAlpha.md) · [Проверки](AlphaChecks.md)

[Поставка](EP-0057-alpha-build/Tickets.md), [первое прохождение](EP-0058-alpha-first-run/Tickets.md), [экономика рейса](EP-0059-alpha-voyage/Tickets.md) и [восстановление](EP-0060-alpha-recovery/Tickets.md) имеют статус `ready_for_operator`. Продуктовая приёмка открыта. [EP-0061](EP-0061-alpha-acceptance/Documentation.md) остаётся в стадии `draft`.

5 эпиков, 24 истории, 92 тикета. Ссылки ведут к полным путям Board. Каталог сгруппирован по эпикам. Порядок параллельной работы показан в разделе [«Как распределить работу»](#как-распределить-работу). Общие файлы менять последовательно. Номера AC действуют внутри своей истории.

## [EP-0057 · Отдельная сборка «Авроры» для тестера](EP-0057-alpha-build/Documentation.md)

### [EP-0057-US-0001 · Запустить единственную кампанию из чистой установки](EP-0057-alpha-build/EP-0057-US-0001-package/EP-0057-US-0001-package.md)

Зависимости — нет.

| Тикет | Результат | Слой | Файлов | Зависимость | AC |
|---|---|---|---:|---|---|
| [TK-0001](EP-0057-alpha-build/EP-0057-US-0001-package/EP-0057-US-0001-TK-0001-publish/EP-0057-US-0001-TK-0001-publish.md) | Получить чистые выходы build и publish | client | 3 | нет | AC-01 |
| [TK-0002](EP-0057-alpha-build/EP-0057-US-0001-package/EP-0057-US-0001-TK-0002-start/EP-0057-US-0001-TK-0002-start.md) | Связать кнопку запуска с aurora версии 2 | client | 7 | [EP-0057-US-0001-TK-0001](EP-0057-alpha-build/EP-0057-US-0001-package/EP-0057-US-0001-TK-0001-publish/EP-0057-US-0001-TK-0001-publish.md) | AC-02 |
| [TK-0003](EP-0057-alpha-build/EP-0057-US-0001-package/EP-0057-US-0001-TK-0003-isolate/EP-0057-US-0001-TK-0003-isolate.md) | Разнести настройки и данные профилей | client | 5 | [EP-0057-US-0001-TK-0002](EP-0057-alpha-build/EP-0057-US-0001-package/EP-0057-US-0001-TK-0002-start/EP-0057-US-0001-TK-0002-start.md) | AC-03 |

### [EP-0057-US-0002 · Играть без служебных обходов](EP-0057-alpha-build/EP-0057-US-0002-surface/EP-0057-US-0002-surface.md)

Зависимости — [EP-0057-US-0001](EP-0057-alpha-build/EP-0057-US-0001-package/EP-0057-US-0001-package.md).

| Тикет | Результат | Слой | Файлов | Зависимость | AC |
|---|---|---|---:|---|---|
| [TK-0001](EP-0057-alpha-build/EP-0057-US-0002-surface/EP-0057-US-0002-TK-0001-controls/EP-0057-US-0002-TK-0001-controls.md) | Различить запуск боя и песочницу | client | 5 | [EP-0057-US-0001-TK-0003](EP-0057-alpha-build/EP-0057-US-0001-package/EP-0057-US-0001-TK-0003-isolate/EP-0057-US-0001-TK-0003-isolate.md) | AC-01 |
| [TK-0002](EP-0057-alpha-build/EP-0057-US-0002-surface/EP-0057-US-0002-TK-0002-owners/EP-0057-US-0002-TK-0002-owners.md) | Проверить владельца при каждом способе загрузки | client | 6 | [EP-0057-US-0002-TK-0001](EP-0057-alpha-build/EP-0057-US-0002-surface/EP-0057-US-0002-TK-0001-controls/EP-0057-US-0002-TK-0001-controls.md) | AC-02 |
| [TK-0003](EP-0057-alpha-build/EP-0057-US-0002-surface/EP-0057-US-0002-TK-0003-diagnostics/EP-0057-US-0002-TK-0003-diagnostics.md) | Закрыть служебную выгрузку карты | client | 5 | [EP-0057-US-0002-TK-0001](EP-0057-alpha-build/EP-0057-US-0002-surface/EP-0057-US-0002-TK-0001-controls/EP-0057-US-0002-TK-0001-controls.md) | AC-01 |
| [TK-0004](EP-0057-alpha-build/EP-0057-US-0002-surface/EP-0057-US-0002-TK-0004-resume/EP-0057-US-0002-TK-0004-resume.md) | Сохранить ревизию после отказа F9 | client | 3 | [EP-0057-US-0002-TK-0002](EP-0057-alpha-build/EP-0057-US-0002-surface/EP-0057-US-0002-TK-0002-owners/EP-0057-US-0002-TK-0002-owners.md) | AC-02 |

### [EP-0057-US-0003 · Узнать о неполной установке до выдачи](EP-0057-alpha-build/EP-0057-US-0003-inspect/EP-0057-US-0003-inspect.md)

Зависимости — [EP-0057-US-0002](EP-0057-alpha-build/EP-0057-US-0002-surface/EP-0057-US-0002-surface.md).

| Тикет | Результат | Слой | Файлов | Зависимость | AC |
|---|---|---|---:|---|---|
| [TK-0001](EP-0057-alpha-build/EP-0057-US-0003-inspect/EP-0057-US-0003-TK-0001-verify/EP-0057-US-0003-TK-0001-verify.md) | Восстановить запасной слот поставленным EXE | client | 4 | [EP-0057-US-0002-TK-0002](EP-0057-alpha-build/EP-0057-US-0002-surface/EP-0057-US-0002-TK-0002-owners/EP-0057-US-0002-TK-0002-owners.md) | AC-01 |
| [TK-0002](EP-0057-alpha-build/EP-0057-US-0003-inspect/EP-0057-US-0003-TK-0002-manifest/EP-0057-US-0003-TK-0002-manifest.md) | Сверить распакованный пакет и версию | tooling | 5 | [EP-0057-US-0003-TK-0001](EP-0057-alpha-build/EP-0057-US-0003-inspect/EP-0057-US-0003-TK-0001-verify/EP-0057-US-0003-TK-0001-verify.md) | AC-02 |
| [TK-0003](EP-0057-alpha-build/EP-0057-US-0003-inspect/EP-0057-US-0003-TK-0003-profile-guard/EP-0057-US-0003-TK-0003-profile-guard.md) | Защитить действующий профиль от проверочного режима | client | 3 | [EP-0057-US-0003-TK-0001](EP-0057-alpha-build/EP-0057-US-0003-inspect/EP-0057-US-0003-TK-0001-verify/EP-0057-US-0003-TK-0001-verify.md) | AC-01 |
| [TK-0004](EP-0057-alpha-build/EP-0057-US-0003-inspect/EP-0057-US-0003-TK-0004-clean-reference/EP-0057-US-0003-TK-0004-clean-reference.md) | Проверять состав до создания эталона | tooling | 2 | [EP-0057-US-0003-TK-0003](EP-0057-alpha-build/EP-0057-US-0003-inspect/EP-0057-US-0003-TK-0003-profile-guard/EP-0057-US-0003-TK-0003-profile-guard.md) | AC-02 |
| [TK-0005](EP-0057-alpha-build/EP-0057-US-0003-inspect/EP-0057-US-0003-TK-0005-nested-reports/EP-0057-US-0003-TK-0005-nested-reports.md) | Исключить вложенные отчёты | tooling | 2 | [EP-0057-US-0003-TK-0004](EP-0057-alpha-build/EP-0057-US-0003-inspect/EP-0057-US-0003-TK-0004-clean-reference/EP-0057-US-0003-TK-0004-clean-reference.md) | AC-02 |

### [EP-0057-US-0004 · Документация поставки](EP-0057-alpha-build/EP-0057-US-0004-documentation/EP-0057-US-0004-documentation.md)

Зависимости — US-0001, US-0002, US-0003.

| Тикет | Задача | Слой | Файлов | Зависит от | AC |
|---|---|---|---|---|---|
| [TK-0001](EP-0057-alpha-build/EP-0057-US-0004-documentation/EP-0057-US-0004-TK-0001-guide/EP-0057-US-0004-TK-0001-guide.md) | Руководство и сверка | docs | 9 | [EP-0057-US-0002-TK-0003](EP-0057-alpha-build/EP-0057-US-0002-surface/EP-0057-US-0002-TK-0003-diagnostics/EP-0057-US-0002-TK-0003-diagnostics.md), [EP-0057-US-0002-TK-0004](EP-0057-alpha-build/EP-0057-US-0002-surface/EP-0057-US-0002-TK-0004-resume/EP-0057-US-0002-TK-0004-resume.md), [EP-0057-US-0003-TK-0002](EP-0057-alpha-build/EP-0057-US-0003-inspect/EP-0057-US-0003-TK-0002-manifest/EP-0057-US-0003-TK-0002-manifest.md), [EP-0057-US-0003-TK-0004](EP-0057-alpha-build/EP-0057-US-0003-inspect/EP-0057-US-0003-TK-0004-clean-reference/EP-0057-US-0003-TK-0004-clean-reference.md) | AC-01, AC-02 |
| [TK-0002](EP-0057-alpha-build/EP-0057-US-0004-documentation/EP-0057-US-0004-TK-0002-index/EP-0057-US-0004-TK-0002-index.md) | Сверить индекс после исправления поставки | docs | 3 | [EP-0057-US-0003-TK-0005](EP-0057-alpha-build/EP-0057-US-0003-inspect/EP-0057-US-0003-TK-0005-nested-reports/EP-0057-US-0003-TK-0005-nested-reports.md) | AC-01, AC-02 |

## [EP-0058 · Самостоятельный путь от мостика до обломков](EP-0058-alpha-first-run/Documentation.md)

### [EP-0058-US-0001 · Сделать первый осмысленный ход и понять исход](EP-0058-alpha-first-run/EP-0058-US-0001-ambush/EP-0058-US-0001-ambush.md)

Зависимости — [EP-0057-US-0001](EP-0057-alpha-build/EP-0057-US-0001-package/EP-0057-US-0001-package.md).

| Тикет | Результат | Слой | Файлов | Зависимость | AC |
|---|---|---|---:|---|---|
| [TK-0001](EP-0058-alpha-first-run/EP-0058-US-0001-ambush/EP-0058-US-0001-TK-0001-ambush/EP-0058-US-0001-TK-0001-ambush.md) | Объяснить ставки и фазу первого боя | content-data | 3 | [EP-0057-US-0001-TK-0003](EP-0057-alpha-build/EP-0057-US-0001-package/EP-0057-US-0001-TK-0003-isolate/EP-0057-US-0001-TK-0003-isolate.md) | AC-01 |
| [TK-0002](EP-0058-alpha-first-run/EP-0058-US-0001-ambush/EP-0058-US-0001-TK-0002-turn/EP-0058-US-0001-TK-0002-turn.md) | Привязать подсказку к фактической фазе засады | client | 4 | [EP-0058-US-0001-TK-0001](EP-0058-alpha-first-run/EP-0058-US-0001-ambush/EP-0058-US-0001-TK-0001-ambush/EP-0058-US-0001-TK-0001-ambush.md) | AC-02 |
| [TK-0003](EP-0058-alpha-first-run/EP-0058-US-0001-ambush/EP-0058-US-0001-TK-0003-outcome/EP-0058-US-0001-TK-0003-outcome.md) | Показать цену исхода до выхода из результатов | client | 3 | [EP-0058-US-0001-TK-0002](EP-0058-alpha-first-run/EP-0058-US-0001-ambush/EP-0058-US-0001-TK-0002-turn/EP-0058-US-0001-TK-0002-turn.md) | AC-03 |
| [TK-0004](EP-0058-alpha-first-run/EP-0058-US-0001-ambush/EP-0058-US-0001-TK-0004-legacy/EP-0058-US-0001-TK-0004-legacy.md) | Оставить исход старой Aurora без изменений | client | 3 | [EP-0058-US-0001-TK-0003](EP-0058-alpha-first-run/EP-0058-US-0001-ambush/EP-0058-US-0001-TK-0003-outcome/EP-0058-US-0001-TK-0003-outcome.md) | AC-03 |
| [TK-0005](EP-0058-alpha-first-run/EP-0058-US-0001-ambush/EP-0058-US-0001-TK-0005-hitbox/EP-0058-US-0001-TK-0005-hitbox.md) | Перехватить нажатие по строке приказа | client | 2 | [EP-0058-US-0001-TK-0002](EP-0058-alpha-first-run/EP-0058-US-0001-ambush/EP-0058-US-0001-TK-0002-turn/EP-0058-US-0001-TK-0002-turn.md) | AC-02 |

### [EP-0058-US-0002 · Вернуться к управлению после смены героя](EP-0058-alpha-first-run/EP-0058-US-0002-freeport/EP-0058-US-0002-freeport.md)

Зависимости — [EP-0058-US-0001](EP-0058-alpha-first-run/EP-0058-US-0001-ambush/EP-0058-US-0001-ambush.md).

| Тикет | Результат | Слой | Файлов | Зависимость | AC |
|---|---|---|---:|---|---|
| [TK-0001](EP-0058-alpha-first-run/EP-0058-US-0002-freeport/EP-0058-US-0002-TK-0001-helm/EP-0058-US-0002-TK-0001-helm.md) | Развести роль героя и состояние полёта | content-data | 3 | [EP-0058-US-0001-TK-0003](EP-0058-alpha-first-run/EP-0058-US-0001-ambush/EP-0058-US-0001-TK-0003-outcome/EP-0058-US-0001-TK-0003-outcome.md) | AC-01 |
| [TK-0002](EP-0058-alpha-first-run/EP-0058-US-0002-freeport/EP-0058-US-0002-TK-0002-pilot/EP-0058-US-0002-TK-0002-pilot.md) | Исправить данные без повторного выбора героя | client | 3 | [EP-0058-US-0002-TK-0004](EP-0058-alpha-first-run/EP-0058-US-0002-freeport/EP-0058-US-0002-TK-0004-helm-content/EP-0058-US-0002-TK-0004-helm-content.md) | AC-02 |
| [TK-0003](EP-0058-alpha-first-run/EP-0058-US-0002-freeport/EP-0058-US-0002-TK-0003-dock/EP-0058-US-0002-TK-0003-dock.md) | Вернуть понятное действие после паузы и отказа | client | 4 | [EP-0058-US-0002-TK-0002](EP-0058-alpha-first-run/EP-0058-US-0002-freeport/EP-0058-US-0002-TK-0002-pilot/EP-0058-US-0002-TK-0002-pilot.md) | AC-03 |
| [TK-0004](EP-0058-alpha-first-run/EP-0058-US-0002-freeport/EP-0058-US-0002-TK-0004-helm-content/EP-0058-US-0002-TK-0004-helm-content.md) | Восстановить перевод и проверки формы | content-data | 4 | [EP-0058-US-0002-TK-0001](EP-0058-alpha-first-run/EP-0058-US-0002-freeport/EP-0058-US-0002-TK-0001-helm/EP-0058-US-0002-TK-0001-helm.md) | AC-01 |
| [TK-0005](EP-0058-alpha-first-run/EP-0058-US-0002-freeport/EP-0058-US-0002-TK-0005-overflow/EP-0058-US-0002-TK-0005-overflow.md) | Не отправлять остаток переполненного поля | client | 2 | [EP-0058-US-0002-TK-0002](EP-0058-alpha-first-run/EP-0058-US-0002-freeport/EP-0058-US-0002-TK-0002-pilot/EP-0058-US-0002-TK-0002-pilot.md) | AC-02 |
| [TK-0006](EP-0058-alpha-first-run/EP-0058-US-0002-freeport/EP-0058-US-0002-TK-0006-paste/EP-0058-US-0002-TK-0006-paste.md) | Передать сочетание вставки в анкету | client | 2 | [EP-0058-US-0002-TK-0005](EP-0058-alpha-first-run/EP-0058-US-0002-freeport/EP-0058-US-0002-TK-0005-overflow/EP-0058-US-0002-TK-0005-overflow.md) | AC-02 |

### [EP-0058-US-0003 · Найти действие для активного рейса](EP-0058-alpha-first-run/EP-0058-US-0003-journal/EP-0058-US-0003-journal.md)

Зависимости — [EP-0058-US-0002](EP-0058-alpha-first-run/EP-0058-US-0002-freeport/EP-0058-US-0002-freeport.md).

| Тикет | Результат | Слой | Файлов | Зависимость | AC |
|---|---|---|---:|---|---|
| [TK-0001](EP-0058-alpha-first-run/EP-0058-US-0003-journal/EP-0058-US-0003-TK-0001-journal/EP-0058-US-0003-TK-0001-journal.md) | Сформулировать шаги рейса | content-data | 3 | [EP-0058-US-0002-TK-0003](EP-0058-alpha-first-run/EP-0058-US-0002-freeport/EP-0058-US-0002-TK-0003-dock/EP-0058-US-0002-TK-0003-dock.md) | AC-01 |
| [TK-0002](EP-0058-alpha-first-run/EP-0058-US-0003-journal/EP-0058-US-0003-TK-0002-next/EP-0058-US-0003-TK-0002-next.md) | Собрать следующее действие из открытых обязательств | client | 3 | [EP-0058-US-0003-TK-0001](EP-0058-alpha-first-run/EP-0058-US-0003-journal/EP-0058-US-0003-TK-0001-journal/EP-0058-US-0003-TK-0001-journal.md) | AC-02 |
| [TK-0003](EP-0058-alpha-first-run/EP-0058-US-0003-journal/EP-0058-US-0003-TK-0003-course/EP-0058-US-0003-TK-0003-course.md) | Связать журнал с подтверждением маршрута | client | 7 | [EP-0058-US-0003-TK-0002](EP-0058-alpha-first-run/EP-0058-US-0003-journal/EP-0058-US-0003-TK-0002-next/EP-0058-US-0003-TK-0002-next.md) | AC-03 |
| [TK-0004](EP-0058-alpha-first-run/EP-0058-US-0003-journal/EP-0058-US-0003-TK-0004-paid/EP-0058-US-0003-TK-0004-paid.md) | Передать оплату текущего рейса | engine | 3 | [EP-0058-US-0003-TK-0002](EP-0058-alpha-first-run/EP-0058-US-0003-journal/EP-0058-US-0003-TK-0002-next/EP-0058-US-0003-TK-0002-next.md) | AC-02 |
| [TK-0005](EP-0058-alpha-first-run/EP-0058-US-0003-journal/EP-0058-US-0003-TK-0005-trip/EP-0058-US-0003-TK-0005-trip.md) | Отличить новый вылет от возвращения после оплаты | client | 4 | [EP-0058-US-0003-TK-0004](EP-0058-alpha-first-run/EP-0058-US-0003-journal/EP-0058-US-0003-TK-0004-paid/EP-0058-US-0003-TK-0004-paid.md) | AC-02 |
| [TK-0006](EP-0058-alpha-first-run/EP-0058-US-0003-journal/EP-0058-US-0003-TK-0006-waypoints/EP-0058-US-0003-TK-0006-waypoints.md) | Проверить дополнительные точки и сохранить предупреждения | client | 3 | [EP-0058-US-0003-TK-0003](EP-0058-alpha-first-run/EP-0058-US-0003-journal/EP-0058-US-0003-TK-0003-course/EP-0058-US-0003-TK-0003-course.md) | AC-03 |
| [TK-0007](EP-0058-alpha-first-run/EP-0058-US-0003-journal/EP-0058-US-0003-TK-0007-throttle/EP-0058-US-0003-TK-0007-throttle.md) | Задать пилотскую скорость при полёте к пирсу | engine | 1 | [EP-0058-US-0003-TK-0004](EP-0058-alpha-first-run/EP-0058-US-0003-journal/EP-0058-US-0003-TK-0004-paid/EP-0058-US-0003-TK-0004-paid.md) | AC-03 |
| [TK-0008](EP-0058-alpha-first-run/EP-0058-US-0003-journal/EP-0058-US-0003-TK-0008-depart/EP-0058-US-0003-TK-0008-depart.md) | Подсказать установку скорости после начала курса | content-data | 3 | [EP-0058-US-0003-TK-0001](EP-0058-alpha-first-run/EP-0058-US-0003-journal/EP-0058-US-0003-TK-0001-journal/EP-0058-US-0003-TK-0001-journal.md) | AC-01 |
| [TK-0009](EP-0058-alpha-first-run/EP-0058-US-0003-journal/EP-0058-US-0003-TK-0009-menu/EP-0058-US-0003-TK-0009-menu.md) | Проверить цель из контекстного меню | client | 3 | [EP-0058-US-0003-TK-0006](EP-0058-alpha-first-run/EP-0058-US-0003-journal/EP-0058-US-0003-TK-0006-waypoints/EP-0058-US-0003-TK-0006-waypoints.md) | AC-03 |

### [EP-0058-US-0004 · Увидеть конец доступной истории](EP-0058-alpha-first-run/EP-0058-US-0004-ending/EP-0058-US-0004-ending.md)

Зависимости — [EP-0058-US-0003](EP-0058-alpha-first-run/EP-0058-US-0003-journal/EP-0058-US-0003-journal.md).

| Тикет | Результат | Слой | Файлов | Зависимость | AC |
|---|---|---|---:|---|---|
| [TK-0001](EP-0058-alpha-first-run/EP-0058-US-0004-ending/EP-0058-US-0004-TK-0001-ending/EP-0058-US-0004-TK-0001-ending.md) | Отделить итог от продолжения истории | content-data | 3 | [EP-0058-US-0003-TK-0003](EP-0058-alpha-first-run/EP-0058-US-0003-journal/EP-0058-US-0003-TK-0003-course/EP-0058-US-0003-TK-0003-course.md) | AC-01 |
| [TK-0002](EP-0058-alpha-first-run/EP-0058-US-0004-ending/EP-0058-US-0004-TK-0002-closure/EP-0058-US-0004-TK-0002-closure.md) | Показать подтверждённый итог и сохранить доступ к журналу | client | 4 | [EP-0058-US-0004-TK-0001](EP-0058-alpha-first-run/EP-0058-US-0004-ending/EP-0058-US-0004-TK-0001-ending/EP-0058-US-0004-TK-0001-ending.md) | AC-02 |
| [TK-0003](EP-0058-alpha-first-run/EP-0058-US-0004-ending/EP-0058-US-0004-TK-0003-fixtures/EP-0058-US-0004-TK-0003-fixtures.md) | Дождаться окончания диалога в проверке скана | client | 2 | [EP-0058-US-0004-TK-0002](EP-0058-alpha-first-run/EP-0058-US-0004-ending/EP-0058-US-0004-TK-0002-closure/EP-0058-US-0004-TK-0002-closure.md) | AC-02 |
| [TK-0004](EP-0058-alpha-first-run/EP-0058-US-0004-ending/EP-0058-US-0004-TK-0004-shortcut/EP-0058-US-0004-TK-0004-shortcut.md) | Доставить Ctrl+J с клавиатуры на карту | client | 2 | [EP-0058-US-0004-TK-0002](EP-0058-alpha-first-run/EP-0058-US-0004-ending/EP-0058-US-0004-TK-0002-closure/EP-0058-US-0004-TK-0002-closure.md) | AC-02 |

### [EP-0058-US-0005 · Документация первого прохождения](EP-0058-alpha-first-run/EP-0058-US-0005-documentation/EP-0058-US-0005-documentation.md)

Зависимости — [EP-0058-US-0001](EP-0058-alpha-first-run/EP-0058-US-0001-ambush/EP-0058-US-0001-ambush.md), [EP-0058-US-0002](EP-0058-alpha-first-run/EP-0058-US-0002-freeport/EP-0058-US-0002-freeport.md), [EP-0058-US-0003](EP-0058-alpha-first-run/EP-0058-US-0003-journal/EP-0058-US-0003-journal.md), [EP-0058-US-0004](EP-0058-alpha-first-run/EP-0058-US-0004-ending/EP-0058-US-0004-ending.md).

| Тикет | Результат | Слой | Файлов | Зависимость | AC |
|---|---|---|---:|---|---|
| [TK-0001](EP-0058-alpha-first-run/EP-0058-US-0005-documentation/EP-0058-US-0005-TK-0001-guide/EP-0058-US-0005-TK-0001-guide.md) | Актуализировать правила первого прохождения | docs | 13 | [EP-0058-US-0004-TK-0004](EP-0058-alpha-first-run/EP-0058-US-0004-ending/EP-0058-US-0004-TK-0004-shortcut/EP-0058-US-0004-TK-0004-shortcut.md) | AC-01, AC-02 |
| [TK-0002](EP-0058-alpha-first-run/EP-0058-US-0005-documentation/EP-0058-US-0005-TK-0002-sync/EP-0058-US-0005-TK-0002-sync.md) | Сверить управление после исправления вставки | docs | 3 | [EP-0058-US-0005-TK-0001](EP-0058-alpha-first-run/EP-0058-US-0005-documentation/EP-0058-US-0005-TK-0001-guide/EP-0058-US-0005-TK-0001-guide.md), [EP-0058-US-0002-TK-0006](EP-0058-alpha-first-run/EP-0058-US-0002-freeport/EP-0058-US-0002-TK-0006-paste/EP-0058-US-0002-TK-0006-paste.md) | AC-01, AC-02 |

## [EP-0059 · Доходный рейс, понятный риск и покупка «Стрижа»](EP-0059-alpha-voyage/Documentation.md)

### [EP-0059-US-0001 · Сложить доходы двух заказов на один рейс](EP-0059-alpha-voyage/EP-0059-US-0001-shared-trip/EP-0059-US-0001-shared-trip.md)

Зависимости — [EP-0058-US-0003](EP-0058-alpha-first-run/EP-0058-US-0003-journal/EP-0058-US-0003-journal.md).

| Тикет | Результат | Слой | Файлов | Зависимость | AC |
|---|---|---|---:|---|---|
| [TK-0001](EP-0059-alpha-voyage/EP-0059-US-0001-shared-trip/EP-0059-US-0001-TK-0001-quote/EP-0059-US-0001-TK-0001-quote.md) | Описать общую оценку принятых перевозок | contracts | 3 | [EP-0058-US-0003-TK-0003](EP-0058-alpha-first-run/EP-0058-US-0003-journal/EP-0058-US-0003-TK-0003-course/EP-0058-US-0003-TK-0003-course.md) | AC-01 |
| [TK-0002](EP-0059-alpha-voyage/EP-0059-US-0001-shared-trip/EP-0059-US-0001-TK-0002-combine/EP-0059-US-0001-TK-0002-combine.md) | Оценить один вылет и возврат с разгрузкой | engine | 4 | [EP-0059-US-0001-TK-0001](EP-0059-alpha-voyage/EP-0059-US-0001-shared-trip/EP-0059-US-0001-TK-0001-quote/EP-0059-US-0001-TK-0001-quote.md) | AC-02 |
| [TK-0003](EP-0059-alpha-voyage/EP-0059-US-0001-shared-trip/EP-0059-US-0001-TK-0003-trip/EP-0059-US-0001-TK-0003-trip.md) | Развести оценку и фактическую оплату | content-data | 3 | [EP-0059-US-0001-TK-0002](EP-0059-alpha-voyage/EP-0059-US-0001-shared-trip/EP-0059-US-0001-TK-0002-combine/EP-0059-US-0001-TK-0002-combine.md) | AC-03 |
| [TK-0004](EP-0059-alpha-voyage/EP-0059-US-0001-shared-trip/EP-0059-US-0001-TK-0004-total/EP-0059-US-0001-TK-0004-total.md) | Показать общий расчёт рядом с активными заказами | client | 3 | [EP-0059-US-0001-TK-0003](EP-0059-alpha-voyage/EP-0059-US-0001-shared-trip/EP-0059-US-0001-TK-0003-trip/EP-0059-US-0001-TK-0003-trip.md) | AC-04 |
| [TK-0005](EP-0059-alpha-voyage/EP-0059-US-0001-shared-trip/EP-0059-US-0001-TK-0005-fraction/EP-0059-US-0001-TK-0005-fraction.md) | Согласовать оценку пути туда и обратно | engine | 4 | [EP-0059-US-0001-TK-0004](EP-0059-alpha-voyage/EP-0059-US-0001-shared-trip/EP-0059-US-0001-TK-0004-total/EP-0059-US-0001-TK-0004-total.md) | AC-02, AC-03 |

### [EP-0059-US-0002 · Отказаться от заказа осознанно](EP-0059-alpha-voyage/EP-0059-US-0002-penalty/EP-0059-US-0002-penalty.md)

Зависимости — [EP-0058-US-0003](EP-0058-alpha-first-run/EP-0058-US-0003-journal/EP-0058-US-0003-journal.md).

| Тикет | Результат | Слой | Файлов | Зависимость | AC |
|---|---|---|---:|---|---|
| [TK-0001](EP-0059-alpha-voyage/EP-0059-US-0002-penalty/EP-0059-US-0002-TK-0001-penalty/EP-0059-US-0002-TK-0001-penalty.md) | Передать разбивку штрафа отдельно от сохранённых обязательств | contracts | 4 | [EP-0058-US-0003-TK-0003](EP-0058-alpha-first-run/EP-0058-US-0003-journal/EP-0058-US-0003-TK-0003-course/EP-0058-US-0003-TK-0003-course.md) | AC-01 |
| [TK-0002](EP-0059-alpha-voyage/EP-0059-US-0002-penalty/EP-0059-US-0002-TK-0002-forecast/EP-0059-US-0002-TK-0002-forecast.md) | Использовать единый расчёт отказа и исполнения | engine | 4 | [EP-0059-US-0002-TK-0001](EP-0059-alpha-voyage/EP-0059-US-0002-penalty/EP-0059-US-0002-TK-0001-penalty/EP-0059-US-0002-TK-0001-penalty.md) | AC-02 |
| [TK-0003](EP-0059-alpha-voyage/EP-0059-US-0002-penalty/EP-0059-US-0002-TK-0003-cancel/EP-0059-US-0002-TK-0003-cancel.md) | Назвать необратимое действие и показать возврат | content-data | 3 | [EP-0059-US-0002-TK-0002](EP-0059-alpha-voyage/EP-0059-US-0002-penalty/EP-0059-US-0002-TK-0002-forecast/EP-0059-US-0002-TK-0002-forecast.md) | AC-03 |
| [TK-0004](EP-0059-alpha-voyage/EP-0059-US-0002-penalty/EP-0059-US-0002-TK-0004-confirm/EP-0059-US-0002-TK-0004-confirm.md) | Подтвердить расторжение для конкретного договора | client | 3 | [EP-0059-US-0002-TK-0003](EP-0059-alpha-voyage/EP-0059-US-0002-penalty/EP-0059-US-0002-TK-0003-cancel/EP-0059-US-0002-TK-0003-cancel.md) | AC-04 |
| [TK-0005](EP-0059-alpha-voyage/EP-0059-US-0002-penalty/EP-0059-US-0002-TK-0005-bounds/EP-0059-US-0002-TK-0005-bounds.md) | Разнести подтверждение и выбор нового заказа | client | 3 | [EP-0059-US-0002-TK-0004](EP-0059-alpha-voyage/EP-0059-US-0002-penalty/EP-0059-US-0002-TK-0004-confirm/EP-0059-US-0002-TK-0004-confirm.md) | AC-03, AC-04 |

### [EP-0059-US-0003 · Понять, когда хватает на корабль и сканер](EP-0059-alpha-voyage/EP-0059-US-0003-kit/EP-0059-US-0003-kit.md)

Зависимости — [EP-0059-US-0001](EP-0059-alpha-voyage/EP-0059-US-0001-shared-trip/EP-0059-US-0001-shared-trip.md), [EP-0059-US-0002](EP-0059-alpha-voyage/EP-0059-US-0002-penalty/EP-0059-US-0002-penalty.md).

| Тикет | Результат | Слой | Файлов | Зависимость | AC |
|---|---|---|---:|---|---|
| [TK-0001](EP-0059-alpha-voyage/EP-0059-US-0003-kit/EP-0059-US-0003-TK-0001-kit/EP-0059-US-0003-TK-0001-kit.md) | Разъяснить зачёт и назначение приборов | content-data | 3 | [EP-0059-US-0001-TK-0004](EP-0059-alpha-voyage/EP-0059-US-0001-shared-trip/EP-0059-US-0001-TK-0004-total/EP-0059-US-0001-TK-0004-total.md), [EP-0059-US-0002-TK-0004](EP-0059-alpha-voyage/EP-0059-US-0002-penalty/EP-0059-US-0002-TK-0004-confirm/EP-0059-US-0002-TK-0004-confirm.md) | AC-01 |
| [TK-0002](EP-0059-alpha-voyage/EP-0059-US-0003-kit/EP-0059-US-0003-TK-0002-basket/EP-0059-US-0003-TK-0002-basket.md) | Разделить стоимость комплекта и разрешение покупки | contracts | 2 | [EP-0059-US-0003-TK-0001](EP-0059-alpha-voyage/EP-0059-US-0003-kit/EP-0059-US-0003-TK-0001-kit/EP-0059-US-0003-TK-0001-kit.md) | AC-02 |
| [TK-0003](EP-0059-alpha-voyage/EP-0059-US-0003-kit/EP-0059-US-0003-TK-0003-threshold/EP-0059-US-0003-TK-0003-threshold.md) | Посчитать недостающую сумму из текущих предложений | engine | 2 | [EP-0059-US-0003-TK-0002](EP-0059-alpha-voyage/EP-0059-US-0003-kit/EP-0059-US-0003-TK-0002-basket/EP-0059-US-0003-TK-0002-basket.md) | AC-03 |
| [TK-0004](EP-0059-alpha-voyage/EP-0059-US-0003-kit/EP-0059-US-0003-TK-0004-compare/EP-0059-US-0003-TK-0004-compare.md) | Показать доплату и выбор полезного оснащения | client | 3 | [EP-0059-US-0003-TK-0003](EP-0059-alpha-voyage/EP-0059-US-0003-kit/EP-0059-US-0003-TK-0003-threshold/EP-0059-US-0003-TK-0003-threshold.md) | AC-04 |
| [TK-0005](EP-0059-alpha-voyage/EP-0059-US-0003-kit/EP-0059-US-0003-TK-0005-selection/EP-0059-US-0003-TK-0005-selection.md) | Подтвердить показанную платформу и цену | client | 5 | [EP-0059-US-0003-TK-0004](EP-0059-alpha-voyage/EP-0059-US-0003-kit/EP-0059-US-0003-TK-0004-compare/EP-0059-US-0003-TK-0004-compare.md) | AC-04 |

### [EP-0059-US-0004 · Дойти до скана на заработанные деньги](EP-0059-alpha-voyage/EP-0059-US-0004-economy/EP-0059-US-0004-economy.md)

Зависимости — [EP-0059-US-0003](EP-0059-alpha-voyage/EP-0059-US-0003-kit/EP-0059-US-0003-kit.md), [EP-0058-US-0004](EP-0058-alpha-first-run/EP-0058-US-0004-ending/EP-0058-US-0004-ending.md).

| Тикет | Результат | Слой | Файлов | Зависимость | AC |
|---|---|---|---:|---|---|
| [TK-0001](EP-0059-alpha-voyage/EP-0059-US-0004-economy/EP-0059-US-0004-TK-0001-ledger/EP-0059-US-0004-TK-0001-ledger.md) | Сверить стоимость двух реальных маршрутов по проводкам | engine | 3 | [EP-0059-US-0003-TK-0004](EP-0059-alpha-voyage/EP-0059-US-0003-kit/EP-0059-US-0003-TK-0004-compare/EP-0059-US-0003-TK-0004-compare.md), [EP-0058-US-0004-TK-0002](EP-0058-alpha-first-run/EP-0058-US-0004-ending/EP-0058-US-0004-TK-0002-closure/EP-0058-US-0004-TK-0002-closure.md) | AC-01 |
| [TK-0002](EP-0059-alpha-voyage/EP-0059-US-0004-economy/EP-0059-US-0004-TK-0002-detour/EP-0059-US-0004-TK-0002-detour.md) | Отличить ошибку игрока от тупика экономики | engine | 2 | [EP-0059-US-0004-TK-0001](EP-0059-alpha-voyage/EP-0059-US-0004-economy/EP-0059-US-0004-TK-0001-ledger/EP-0059-US-0004-TK-0001-ledger.md) | AC-02 |

### [EP-0059-US-0005 · Оставить топливо на обратный путь от маяка](EP-0059-alpha-voyage/EP-0059-US-0005-return-range/EP-0059-US-0005-return-range.md)

Зависимости — [EP-0059-US-0003](EP-0059-alpha-voyage/EP-0059-US-0003-kit/EP-0059-US-0003-kit.md), [EP-0058-US-0004](EP-0058-alpha-first-run/EP-0058-US-0004-ending/EP-0058-US-0004-ending.md).

| Тикет | Результат | Слой | Файлов | Зависимость | AC |
|---|---|---|---:|---|---|
| [TK-0001](EP-0059-alpha-voyage/EP-0059-US-0005-return-range/EP-0059-US-0005-TK-0001-range/EP-0059-US-0005-TK-0001-range.md) | Описать две оценки для одной открытой цели | contracts | 3 | [EP-0059-US-0003-TK-0004](EP-0059-alpha-voyage/EP-0059-US-0003-kit/EP-0059-US-0003-TK-0004-compare/EP-0059-US-0003-TK-0004-compare.md), [EP-0058-US-0004-TK-0002](EP-0058-alpha-first-run/EP-0058-US-0004-ending/EP-0058-US-0004-TK-0002-closure/EP-0058-US-0004-TK-0002-closure.md) | AC-01 |
| [TK-0002](EP-0059-alpha-voyage/EP-0059-US-0005-return-range/EP-0059-US-0005-TK-0002-estimate/EP-0059-US-0005-TK-0002-estimate.md) | Вычислить потребность для двух плеч без списания | engine | 4 | [EP-0059-US-0005-TK-0001](EP-0059-alpha-voyage/EP-0059-US-0005-return-range/EP-0059-US-0005-TK-0001-range/EP-0059-US-0005-TK-0001-range.md) | AC-02 |
| [TK-0003](EP-0059-alpha-voyage/EP-0059-US-0005-return-range/EP-0059-US-0005-TK-0003-reserve/EP-0059-US-0005-TK-0003-reserve.md) | Объяснить разницу между сканом и обратным рейсом | content-data | 3 | [EP-0059-US-0005-TK-0002](EP-0059-alpha-voyage/EP-0059-US-0005-return-range/EP-0059-US-0005-TK-0002-estimate/EP-0059-US-0005-TK-0002-estimate.md) | AC-03 |
| [TK-0004](EP-0059-alpha-voyage/EP-0059-US-0005-return-range/EP-0059-US-0005-TK-0004-warning/EP-0059-US-0005-TK-0004-warning.md) | Показать дефицит до выхода из магазина и перед курсом | client | 4 | [EP-0059-US-0005-TK-0003](EP-0059-alpha-voyage/EP-0059-US-0005-return-range/EP-0059-US-0005-TK-0003-reserve/EP-0059-US-0005-TK-0003-reserve.md) | AC-04 |
| [TK-0005](EP-0059-alpha-voyage/EP-0059-US-0005-return-range/EP-0059-US-0005-TK-0005-compact/EP-0059-US-0005-TK-0005-compact.md) | Сохранить прогноз длинного маршрута при масштабе 150% | client | 3 | [EP-0059-US-0005-TK-0004](EP-0059-alpha-voyage/EP-0059-US-0005-return-range/EP-0059-US-0005-TK-0004-warning/EP-0059-US-0005-TK-0004-warning.md) | AC-04 |
| [TK-0006](EP-0059-alpha-voyage/EP-0059-US-0005-return-range/EP-0059-US-0005-TK-0006-onepoint/EP-0059-US-0005-TK-0006-onepoint.md) | Различить одну точку и полную строку редактора | client | 1 | [EP-0059-US-0005-TK-0005](EP-0059-alpha-voyage/EP-0059-US-0005-return-range/EP-0059-US-0005-TK-0005-compact/EP-0059-US-0005-TK-0005-compact.md) | AC-04 |

### [EP-0059-US-0006 · Документация экономики рейса](EP-0059-alpha-voyage/EP-0059-US-0006-documentation/EP-0059-US-0006-documentation.md)

Зависимости — [EP-0059-US-0001](EP-0059-alpha-voyage/EP-0059-US-0001-shared-trip/EP-0059-US-0001-shared-trip.md), [EP-0059-US-0002](EP-0059-alpha-voyage/EP-0059-US-0002-penalty/EP-0059-US-0002-penalty.md), [EP-0059-US-0003](EP-0059-alpha-voyage/EP-0059-US-0003-kit/EP-0059-US-0003-kit.md), [EP-0059-US-0004](EP-0059-alpha-voyage/EP-0059-US-0004-economy/EP-0059-US-0004-economy.md), [EP-0059-US-0005](EP-0059-alpha-voyage/EP-0059-US-0005-return-range/EP-0059-US-0005-return-range.md).

| Тикет | Результат | Слой | Файлов | Зависимость | AC |
|---|---|---|---:|---|---|
| [TK-0001](EP-0059-alpha-voyage/EP-0059-US-0006-documentation/EP-0059-US-0006-TK-0001-guide/EP-0059-US-0006-TK-0001-guide.md) | Актуализировать правила экономики рейса | docs | 8 | [EP-0059-US-0001-TK-0005](EP-0059-alpha-voyage/EP-0059-US-0001-shared-trip/EP-0059-US-0001-TK-0005-fraction/EP-0059-US-0001-TK-0005-fraction.md), [EP-0059-US-0002-TK-0005](EP-0059-alpha-voyage/EP-0059-US-0002-penalty/EP-0059-US-0002-TK-0005-bounds/EP-0059-US-0002-TK-0005-bounds.md), [EP-0059-US-0003-TK-0005](EP-0059-alpha-voyage/EP-0059-US-0003-kit/EP-0059-US-0003-TK-0005-selection/EP-0059-US-0003-TK-0005-selection.md), [EP-0059-US-0004-TK-0002](EP-0059-alpha-voyage/EP-0059-US-0004-economy/EP-0059-US-0004-TK-0002-detour/EP-0059-US-0004-TK-0002-detour.md), [EP-0059-US-0005-TK-0006](EP-0059-alpha-voyage/EP-0059-US-0005-return-range/EP-0059-US-0005-TK-0006-onepoint/EP-0059-US-0005-TK-0006-onepoint.md) | AC-01, AC-02 |

## [EP-0060 · Продолжение после ошибки игрока или сбоя записи](EP-0060-alpha-recovery/Documentation.md)

### [EP-0060-US-0001 · Вернуться к началу самостоятельных рейсов](EP-0060-alpha-recovery/EP-0060-US-0001-harbour/EP-0060-US-0001-harbour.md)

Зависимости — [EP-0057-US-0002](EP-0057-alpha-build/EP-0057-US-0002-surface/EP-0057-US-0002-surface.md), [EP-0058-US-0002](EP-0058-alpha-first-run/EP-0058-US-0002-freeport/EP-0058-US-0002-freeport.md).

| Тикет | Результат | Слой | Файлов | Зависимость | AC |
|---|---|---|---:|---|---|
| [TK-0001](EP-0060-alpha-recovery/EP-0060-US-0001-harbour/EP-0060-US-0001-TK-0001-boundary/EP-0060-US-0001-TK-0001-boundary.md) | Выделить действие возврата к фрипорту | contracts | 2 | [EP-0057-US-0002-TK-0002](EP-0057-alpha-build/EP-0057-US-0002-surface/EP-0057-US-0002-TK-0002-owners/EP-0057-US-0002-TK-0002-owners.md), [EP-0058-US-0002-TK-0003](EP-0058-alpha-first-run/EP-0058-US-0002-freeport/EP-0058-US-0002-TK-0003-dock/EP-0058-US-0002-TK-0003-dock.md) | AC-01 |
| [TK-0002](EP-0060-alpha-recovery/EP-0060-US-0001-harbour/EP-0060-US-0001-TK-0002-pin/EP-0060-US-0001-TK-0002-pin.md) | Сохранить неизменяемое состояние первого визита | local-client | 4 | [EP-0060-US-0001-TK-0001](EP-0060-alpha-recovery/EP-0060-US-0001-harbour/EP-0060-US-0001-TK-0001-boundary/EP-0060-US-0001-TK-0001-boundary.md) | AC-02 |
| [TK-0003](EP-0060-alpha-recovery/EP-0060-US-0001-harbour/EP-0060-US-0001-TK-0003-return/EP-0060-US-0001-TK-0003-return.md) | Предупредить о цене возврата | content-data | 3 | [EP-0060-US-0001-TK-0002](EP-0060-alpha-recovery/EP-0060-US-0001-harbour/EP-0060-US-0001-TK-0002-pin/EP-0060-US-0001-TK-0002-pin.md) | AC-03 |
| [TK-0004](EP-0060-alpha-recovery/EP-0060-US-0001-harbour/EP-0060-US-0001-TK-0004-decision/EP-0060-US-0001-TK-0004-decision.md) | Спросить согласие на возврат и принять только проверенный мир | client | 5 | [EP-0060-US-0001-TK-0003](EP-0060-alpha-recovery/EP-0060-US-0001-harbour/EP-0060-US-0001-TK-0003-return/EP-0060-US-0001-TK-0003-return.md) | AC-04 |
| [TK-0005](EP-0060-alpha-recovery/EP-0060-US-0001-harbour/EP-0060-US-0001-TK-0005-pilot/EP-0060-US-0001-TK-0005-pilot.md) | Проверить личность в пределах одного запуска | client | 2 | [EP-0060-US-0001-TK-0002](EP-0060-alpha-recovery/EP-0060-US-0001-harbour/EP-0060-US-0001-TK-0002-pin/EP-0060-US-0001-TK-0002-pin.md) | AC-02 |
| [TK-0006](EP-0060-alpha-recovery/EP-0060-US-0001-harbour/EP-0060-US-0001-TK-0006-warning/EP-0060-US-0001-TK-0006-warning.md) | Дождаться отрисовки предупреждения | client | 2 | [EP-0060-US-0001-TK-0004](EP-0060-alpha-recovery/EP-0060-US-0001-harbour/EP-0060-US-0001-TK-0004-decision/EP-0060-US-0001-TK-0004-decision.md) | AC-04 |

### [EP-0060-US-0002 · Понять и исправить ошибку записи](EP-0060-alpha-recovery/EP-0060-US-0002-disk/EP-0060-US-0002-disk.md)

Зависимости — [EP-0060-US-0001](EP-0060-alpha-recovery/EP-0060-US-0001-harbour/EP-0060-US-0001-harbour.md), [EP-0058-US-0004](EP-0058-alpha-first-run/EP-0058-US-0004-ending/EP-0058-US-0004-ending.md), [EP-0059-US-0003](EP-0059-alpha-voyage/EP-0059-US-0003-kit/EP-0059-US-0003-kit.md).

| Тикет | Результат | Слой | Файлов | Зависимость | AC |
|---|---|---|---:|---|---|
| [TK-0001](EP-0060-alpha-recovery/EP-0060-US-0002-disk/EP-0060-US-0002-TK-0001-fault/EP-0060-US-0002-TK-0001-fault.md) | Проверить сохранность предыдущего файла на границах записи | local-client | 2 | [EP-0060-US-0001-TK-0004](EP-0060-alpha-recovery/EP-0060-US-0001-harbour/EP-0060-US-0001-TK-0004-decision/EP-0060-US-0001-TK-0004-decision.md), [EP-0058-US-0004-TK-0002](EP-0058-alpha-first-run/EP-0058-US-0004-ending/EP-0058-US-0004-TK-0002-closure/EP-0058-US-0004-TK-0002-closure.md), [EP-0059-US-0003-TK-0004](EP-0059-alpha-voyage/EP-0059-US-0003-kit/EP-0059-US-0003-TK-0004-compare/EP-0059-US-0003-TK-0004-compare.md) | AC-01 |
| [TK-0002](EP-0060-alpha-recovery/EP-0060-US-0002-disk/EP-0060-US-0002-TK-0002-storage/EP-0060-US-0002-TK-0002-storage.md) | Различить сохранение, повтор и потерю последних действий | content-data | 3 | [EP-0060-US-0002-TK-0001](EP-0060-alpha-recovery/EP-0060-US-0002-disk/EP-0060-US-0002-TK-0001-fault/EP-0060-US-0002-TK-0001-fault.md) | AC-02 |
| [TK-0003](EP-0060-alpha-recovery/EP-0060-US-0002-disk/EP-0060-US-0002-TK-0003-discard/EP-0060-US-0002-TK-0003-discard.md) | Безопасно завершить сессию с несохранённой операцией | local-client | 3 | [EP-0060-US-0002-TK-0002](EP-0060-alpha-recovery/EP-0060-US-0002-disk/EP-0060-US-0002-TK-0002-storage/EP-0060-US-0002-TK-0002-storage.md) | AC-03 |
| [TK-0004](EP-0060-alpha-recovery/EP-0060-US-0002-disk/EP-0060-US-0002-TK-0004-retry/EP-0060-US-0002-TK-0004-retry.md) | Дать повтор или безопасный выход при постоянной ошибке | client | 7 | [EP-0060-US-0002-TK-0003](EP-0060-alpha-recovery/EP-0060-US-0002-disk/EP-0060-US-0002-TK-0003-discard/EP-0060-US-0002-TK-0003-discard.md) | AC-04 |
| [TK-0005](EP-0060-alpha-recovery/EP-0060-US-0002-disk/EP-0060-US-0002-TK-0005-log/EP-0060-US-0002-TK-0005-log.md) | Сохранить выход при недоступном журнале | client | 2 | [EP-0060-US-0002-TK-0004](EP-0060-alpha-recovery/EP-0060-US-0002-disk/EP-0060-US-0002-TK-0004-retry/EP-0060-US-0002-TK-0004-retry.md) | AC-04 |
| [TK-0006](EP-0060-alpha-recovery/EP-0060-US-0002-disk/EP-0060-US-0002-TK-0006-status/EP-0060-US-0002-TK-0006-status.md) | Устранить ложные статусы при обязательной записи | client | 6 | [EP-0060-US-0002-TK-0004](EP-0060-alpha-recovery/EP-0060-US-0002-disk/EP-0060-US-0002-TK-0004-retry/EP-0060-US-0002-TK-0004-retry.md) | AC-04 |

### [EP-0060-US-0003 · Сохранить последствия при перезапуске клиента](EP-0060-alpha-recovery/EP-0060-US-0003-continuity/EP-0060-US-0003-continuity.md)

Зависимости — [EP-0060-US-0002](EP-0060-alpha-recovery/EP-0060-US-0002-disk/EP-0060-US-0002-disk.md), [EP-0057-US-0003](EP-0057-alpha-build/EP-0057-US-0003-inspect/EP-0057-US-0003-inspect.md), [EP-0059-US-0004](EP-0059-alpha-voyage/EP-0059-US-0004-economy/EP-0059-US-0004-economy.md), [EP-0059-US-0005](EP-0059-alpha-voyage/EP-0059-US-0005-return-range/EP-0059-US-0005-return-range.md).

| Тикет | Результат | Слой | Файлов | Зависимость | AC |
|---|---|---|---:|---|---|
| [TK-0001](EP-0060-alpha-recovery/EP-0060-US-0003-continuity/EP-0060-US-0003-TK-0001-boundaries/EP-0060-US-0003-TK-0001-boundaries.md) | Сравнить состояния на двух сторонах важных переходов | local-client | 2 | [EP-0060-US-0002-TK-0004](EP-0060-alpha-recovery/EP-0060-US-0002-disk/EP-0060-US-0002-TK-0004-retry/EP-0060-US-0002-TK-0004-retry.md), [EP-0057-US-0003-TK-0002](EP-0057-alpha-build/EP-0057-US-0003-inspect/EP-0057-US-0003-TK-0002-manifest/EP-0057-US-0003-TK-0002-manifest.md), [EP-0059-US-0004-TK-0002](EP-0059-alpha-voyage/EP-0059-US-0004-economy/EP-0059-US-0004-TK-0002-detour/EP-0059-US-0004-TK-0002-detour.md), [EP-0059-US-0005-TK-0004](EP-0059-alpha-voyage/EP-0059-US-0005-return-range/EP-0059-US-0005-TK-0004-warning/EP-0059-US-0005-TK-0004-warning.md) | AC-01 |
| [TK-0002](EP-0060-alpha-recovery/EP-0060-US-0003-continuity/EP-0060-US-0003-TK-0002-messages/EP-0060-US-0003-TK-0002-messages.md) | Сообщить о резервной записи даже без загруженного сценария | content-data | 3 | [EP-0060-US-0003-TK-0001](EP-0060-alpha-recovery/EP-0060-US-0003-continuity/EP-0060-US-0003-TK-0001-boundaries/EP-0060-US-0003-TK-0001-boundaries.md) | AC-02 |
| [TK-0003](EP-0060-alpha-recovery/EP-0060-US-0003-continuity/EP-0060-US-0003-TK-0003-fallback/EP-0060-US-0003-TK-0003-fallback.md) | Продолжить с предыдущего мира и объяснить выбор | client | 6 | [EP-0060-US-0003-TK-0002](EP-0060-alpha-recovery/EP-0060-US-0003-continuity/EP-0060-US-0003-TK-0002-messages/EP-0060-US-0003-TK-0002-messages.md) | AC-03 |
| [TK-0004](EP-0060-alpha-recovery/EP-0060-US-0003-continuity/EP-0060-US-0003-TK-0004-version/EP-0060-US-0003-TK-0004-version.md) | Загрузить выбранную версию слота | client | 5 | [EP-0060-US-0003-TK-0003](EP-0060-alpha-recovery/EP-0060-US-0003-continuity/EP-0060-US-0003-TK-0003-fallback/EP-0060-US-0003-TK-0003-fallback.md) | AC-03 |
| [TK-0005](EP-0060-alpha-recovery/EP-0060-US-0003-continuity/EP-0060-US-0003-TK-0005-shuttle/EP-0060-US-0003-TK-0005-shuttle.md) | Сравнить запасы шаттла до первой стоянки | client | 2 | [EP-0060-US-0003-TK-0001](EP-0060-alpha-recovery/EP-0060-US-0003-continuity/EP-0060-US-0003-TK-0001-boundaries/EP-0060-US-0003-TK-0001-boundaries.md) | AC-01 |

### [EP-0060-US-0004 · Описать восстановление и осмотр](EP-0060-alpha-recovery/EP-0060-US-0004-documentation/EP-0060-US-0004-documentation.md)

Зависимости — [EP-0060-US-0001](EP-0060-alpha-recovery/EP-0060-US-0001-harbour/EP-0060-US-0001-harbour.md), [EP-0060-US-0002](EP-0060-alpha-recovery/EP-0060-US-0002-disk/EP-0060-US-0002-disk.md), [EP-0060-US-0003](EP-0060-alpha-recovery/EP-0060-US-0003-continuity/EP-0060-US-0003-continuity.md).

| Тикет | Результат | Слой | Файлов | Зависимость | AC |
|---|---|---|---:|---|---|
| [TK-0001](EP-0060-alpha-recovery/EP-0060-US-0004-documentation/EP-0060-US-0004-TK-0001-guide/EP-0060-US-0004-TK-0001-guide.md) | Согласовать правила восстановления и проверить навигацию | docs | 14 | [EP-0060-US-0001-TK-0004](EP-0060-alpha-recovery/EP-0060-US-0001-harbour/EP-0060-US-0001-TK-0004-decision/EP-0060-US-0001-TK-0004-decision.md), [EP-0060-US-0001-TK-0005](EP-0060-alpha-recovery/EP-0060-US-0001-harbour/EP-0060-US-0001-TK-0005-pilot/EP-0060-US-0001-TK-0005-pilot.md), [EP-0060-US-0001-TK-0006](EP-0060-alpha-recovery/EP-0060-US-0001-harbour/EP-0060-US-0001-TK-0006-warning/EP-0060-US-0001-TK-0006-warning.md), [EP-0060-US-0002-TK-0004](EP-0060-alpha-recovery/EP-0060-US-0002-disk/EP-0060-US-0002-TK-0004-retry/EP-0060-US-0002-TK-0004-retry.md), [EP-0060-US-0002-TK-0005](EP-0060-alpha-recovery/EP-0060-US-0002-disk/EP-0060-US-0002-TK-0005-log/EP-0060-US-0002-TK-0005-log.md), [EP-0060-US-0002-TK-0006](EP-0060-alpha-recovery/EP-0060-US-0002-disk/EP-0060-US-0002-TK-0006-status/EP-0060-US-0002-TK-0006-status.md), [EP-0060-US-0003-TK-0003](EP-0060-alpha-recovery/EP-0060-US-0003-continuity/EP-0060-US-0003-TK-0003-fallback/EP-0060-US-0003-TK-0003-fallback.md), [EP-0060-US-0003-TK-0004](EP-0060-alpha-recovery/EP-0060-US-0003-continuity/EP-0060-US-0003-TK-0004-version/EP-0060-US-0003-TK-0004-version.md), [EP-0060-US-0003-TK-0005](EP-0060-alpha-recovery/EP-0060-US-0003-continuity/EP-0060-US-0003-TK-0005-shuttle/EP-0060-US-0003-TK-0005-shuttle.md) | AC-01, AC-02 |

## [EP-0061 · Решение о выдаче играбельной альфы](EP-0061-alpha-acceptance/Documentation.md)

### [EP-0061-US-0001 · Прислать воспроизводимое замечание без личных данных](EP-0061-alpha-acceptance/EP-0061-US-0001-report/EP-0061-US-0001-report.md)

Зависимости — [EP-0057-US-0003](EP-0057-alpha-build/EP-0057-US-0003-inspect/EP-0057-US-0003-inspect.md).

| Тикет | Результат | Слой | Файлов | Зависимость | AC |
|---|---|---|---:|---|---|
| [TK-0001](EP-0061-alpha-acceptance/EP-0061-US-0001-report/EP-0061-US-0001-TK-0001-identity/EP-0061-US-0001-TK-0001-identity.md) | Сделать номер кандидата доступным из меню паузы | client | 4 | [EP-0057-US-0003-TK-0002](EP-0057-alpha-build/EP-0057-US-0003-inspect/EP-0057-US-0003-TK-0002-manifest/EP-0057-US-0003-TK-0002-manifest.md) | AC-01 |
| [TK-0002](EP-0061-alpha-acceptance/EP-0061-US-0001-report/EP-0061-US-0001-TK-0002-report/EP-0061-US-0001-TK-0002-report.md) | Подготовить двуязычную карточку обратной связи | tooling | 3 | [EP-0061-US-0001-TK-0001](EP-0061-alpha-acceptance/EP-0061-US-0001-report/EP-0061-US-0001-TK-0001-identity/EP-0061-US-0001-TK-0001-identity.md) | AC-02 |

### [EP-0061-US-0002 · Измерить отклик на реальных экранах главы](EP-0061-alpha-acceptance/EP-0061-US-0002-native/EP-0061-US-0002-native.md)

Зависимости — [EP-0060-US-0003](EP-0060-alpha-recovery/EP-0060-US-0003-continuity/EP-0060-US-0003-continuity.md), [EP-0061-US-0001](EP-0061-alpha-acceptance/EP-0061-US-0001-report/EP-0061-US-0001-report.md).

| Тикет | Результат | Слой | Файлов | Зависимость | AC |
|---|---|---|---:|---|---|
| [TK-0001](EP-0061-alpha-acceptance/EP-0061-US-0002-native/EP-0061-US-0002-TK-0001-scenes/EP-0061-US-0002-TK-0001-scenes.md) | Различить сцены «Авроры» при сборе кадров | client | 5 | [EP-0060-US-0003-TK-0003](EP-0060-alpha-recovery/EP-0060-US-0003-continuity/EP-0060-US-0003-TK-0003-fallback/EP-0060-US-0003-TK-0003-fallback.md), [EP-0061-US-0001-TK-0002](EP-0061-alpha-acceptance/EP-0061-US-0001-report/EP-0061-US-0001-TK-0002-report/EP-0061-US-0001-TK-0002-report.md) | AC-01 |
| [TK-0002](EP-0061-alpha-acceptance/EP-0061-US-0002-native/EP-0061-US-0002-TK-0002-p99/EP-0061-US-0002-TK-0002-p99.md) | Пересчитать процентили и проверить пригодность дисплея | tooling | 4 | [EP-0061-US-0002-TK-0001](EP-0061-alpha-acceptance/EP-0061-US-0002-native/EP-0061-US-0002-TK-0001-scenes/EP-0061-US-0002-TK-0001-scenes.md) | AC-02 |

### [EP-0061-US-0003 · Различить действие, его подтверждение и звук](EP-0061-alpha-acceptance/EP-0061-US-0003-presentation/EP-0061-US-0003-presentation.md)

Зависимости — [EP-0060-US-0003](EP-0060-alpha-recovery/EP-0060-US-0003-continuity/EP-0060-US-0003-continuity.md), [EP-0061-US-0001](EP-0061-alpha-acceptance/EP-0061-US-0001-report/EP-0061-US-0001-report.md).

| Тикет | Результат | Слой | Файлов | Зависимость | AC |
|---|---|---|---:|---|---|
| [TK-0001](EP-0061-alpha-acceptance/EP-0061-US-0003-presentation/EP-0061-US-0003-TK-0001-layout/EP-0061-US-0003-TK-0001-layout.md) | Проверить видимость действий на двух языках | client | 2 | [EP-0060-US-0003-TK-0003](EP-0060-alpha-recovery/EP-0060-US-0003-continuity/EP-0060-US-0003-TK-0003-fallback/EP-0060-US-0003-TK-0003-fallback.md), [EP-0061-US-0001-TK-0002](EP-0061-alpha-acceptance/EP-0061-US-0001-report/EP-0061-US-0001-TK-0002-report/EP-0061-US-0001-TK-0002-report.md) | AC-01 |
| [TK-0002](EP-0061-alpha-acceptance/EP-0061-US-0003-presentation/EP-0061-US-0003-TK-0002-audio/EP-0061-US-0003-TK-0002-audio.md) | Проверить однократные сигналы и режим без устройства | client | 4 | [EP-0061-US-0003-TK-0001](EP-0061-alpha-acceptance/EP-0061-US-0003-presentation/EP-0061-US-0003-TK-0001-layout/EP-0061-US-0003-TK-0001-layout.md) | AC-02 |

### [EP-0061-US-0004 · Увидеть, на каком действии теряется новичок](EP-0061-alpha-acceptance/EP-0061-US-0004-pilot/EP-0061-US-0004-pilot.md)

Зависимости — [EP-0061-US-0002](EP-0061-alpha-acceptance/EP-0061-US-0002-native/EP-0061-US-0002-native.md), [EP-0061-US-0003](EP-0061-alpha-acceptance/EP-0061-US-0003-presentation/EP-0061-US-0003-presentation.md).

| Тикет | Результат | Слой | Файлов | Зависимость | AC |
|---|---|---|---:|---|---|
| [TK-0001](EP-0061-alpha-acceptance/EP-0061-US-0004-pilot/EP-0061-US-0004-TK-0001-protocol/EP-0061-US-0004-TK-0001-protocol.md) | Подготовить протокол первого прохождения | tooling | 4 | [EP-0061-US-0002-TK-0002](EP-0061-alpha-acceptance/EP-0061-US-0002-native/EP-0061-US-0002-TK-0002-p99/EP-0061-US-0002-TK-0002-p99.md), [EP-0061-US-0003-TK-0002](EP-0061-alpha-acceptance/EP-0061-US-0003-presentation/EP-0061-US-0003-TK-0002-audio/EP-0061-US-0003-TK-0002-audio.md) | AC-01 |
| [TK-0002](EP-0061-alpha-acceptance/EP-0061-US-0004-pilot/EP-0061-US-0004-TK-0002-cohort/EP-0061-US-0004-TK-0002-cohort.md) | Посчитать переходы и причины остановок без подмены выборки | tooling | 3 | [EP-0061-US-0004-TK-0001](EP-0061-alpha-acceptance/EP-0061-US-0004-pilot/EP-0061-US-0004-TK-0001-protocol/EP-0061-US-0004-TK-0001-protocol.md) | AC-02 |

### [EP-0061-US-0005 · Остановить выдачу проблемной версии](EP-0061-alpha-acceptance/EP-0061-US-0005-decision/EP-0061-US-0005-decision.md)

Зависимости — [EP-0061-US-0004](EP-0061-alpha-acceptance/EP-0061-US-0004-pilot/EP-0061-US-0004-pilot.md).

| Тикет | Результат | Слой | Файлов | Зависимость | AC |
|---|---|---|---:|---|---|
| [TK-0001](EP-0061-alpha-acceptance/EP-0061-US-0005-decision/EP-0061-US-0005-TK-0001-gates/EP-0061-US-0005-TK-0001-gates.md) | Разделить первый допуск и следующую волну | tooling | 4 | [EP-0061-US-0004-TK-0002](EP-0061-alpha-acceptance/EP-0061-US-0004-pilot/EP-0061-US-0004-TK-0002-cohort/EP-0061-US-0004-TK-0002-cohort.md) | AC-01 |
| [TK-0002](EP-0061-alpha-acceptance/EP-0061-US-0005-decision/EP-0061-US-0005-TK-0002-rollback/EP-0061-US-0005-TK-0002-rollback.md) | Проверить возврат к последнему пригодному архиву | tooling | 3 | [EP-0061-US-0005-TK-0001](EP-0061-alpha-acceptance/EP-0061-US-0005-decision/EP-0061-US-0005-TK-0001-gates/EP-0061-US-0005-TK-0001-gates.md) | AC-02 |

## Как распределить работу

Ниже сохранён исходный расчёт до пяти исправлений и двух тикетов документации EP-0057. Их фактический порядок указан в [реестре](EP-0057-alpha-build/Tickets.md). Это один возможный порядок при нескольких исполнителях. 57.1.2 означает EP-0057-US-0001-TK-0002. В одной строке нет одинаковых изменяемых файлов. Если исполнитель один, идти сверху вниз, внутри строки слева направо. Перед объединением перепроверить совместный результат. Вехи в правом столбце показывают назначение работ, их достижение нужно подтвердить отдельно.

Расчёт по 57 тикетам даёт самую длинную цепочку из 33 тикетов по явным зависимостям. Если при каждом пересечении файлов ждать окончания задачи с меньшим номером, получится цепочка из 41. Ниже общие файлы передаются в порядке готовности зависимостей, при равенстве по ID. Получается 35 последовательных уровней. Это оценка зависимостей без оценки длительности, загрузки специалистов и времени на наблюдение. Свободной задаче не нужно ждать всю предыдущую строку, достаточно её собственных зависимостей и освобождения общих файлов.

| Уровень | Тикеты, которые можно вести одновременно | Ближайшая проверка |
|---:|---|---|
| 1 | 57.1.1 | Сверить состав чистых выходов build и publish |
| 2 | 57.1.2 | Запустить только aurora/2 из меню альфы |
| 3 | 57.1.3 | Убедиться, что профиль альфы не затрагивает Demo |
| 4 | 57.2.1 · 58.1.1 | Закрыть служебные действия, подготовить пояснение первого хода |
| 5 | 57.2.2 · 58.1.2 | Отклонить чужое сохранение, показать подсказку текущей фазы боя |
| 6 | 57.3.1 · 58.1.3 | Проверить штатное продолжение и последствия проигрыша |
| 7 | 57.3.2 · 58.2.1 | Сверить архив, подготовить объяснение смены героя |
| 8 | 58.2.2 · 61.1.1 | Исправить данные анкеты, найти ту же версию в меню и на паузе |
| 9 | 58.2.3 · 61.1.2 | Добраться до фрипорта и подготовить памятку |
| 10 | 58.3.1 · 60.1.1 | Описать действия журнала и возможность вернуться в порт |
| 11 | 58.3.2 · 60.1.2 | Отобрать доступные действия, сохранить точку первого визита |
| 12 | 58.3.3 · 60.1.3 | Вернуться с первой оплатой, подготовить предупреждение о потере прогресса |
| 13 | 58.4.1 · 59.1.1 · 60.1.4 | Подтвердить возврат, подготовить финальные реплики и модель совместного рейса |
| 14 | 58.4.2 · 59.1.2 · 59.2.1 | Проверить конец главы, стоимость одного полёта и состав штрафа |
| 15 | 59.1.3 · 59.2.2 | Различить оценку и оплату, сверить фактический штраф |
| 16 | 59.1.4 · 59.2.3 | Показать общий расчёт рейса, объяснить последствия расторжения |
| 17 | 59.2.4 | Подтвердить цену отказа до списания |
| 18 | 59.3.1 | Разъяснить зачёт шаттла и назначение сканера |
| 19 | 59.3.2 | Разделить стоимость комплекта и доступность обмена |
| 20 | 59.3.3 | Пересчитать недостающую сумму из текущего предложения |
| 21 | 59.3.4 | Показать доплату за корпус и прибор |
| 22 | 59.4.1 · 59.5.1 · 60.2.1 | Сравнить прохождения, описать резерв топлива и проверить сохранность файла |
| 23 | 59.4.2 · 59.5.2 · 60.2.2 | Проверить ошибку в рейсе, расход в обе стороны и сообщения о записи |
| 24 | 59.5.3 · 60.2.3 | Отличить топливо до скана от обратного запаса, завершить сеанс при сбое |
| 25 | 59.5.4 | Показать дефицит до вылета и при выборе курса |
| 26 | 60.2.4 | Повторить запись или безопасно выйти |
| 27 | 60.3.1 | Сопоставить мир до и после загрузки на ключевых этапах |
| 28 | 60.3.2 | Подготовить предупреждение о резервной записи вне кампании |
| 29 | 60.3.3 | Загрузить предыдущий рабочий слот и объяснить выбор |
| 30 | 61.2.1 · 61.3.1 | Различить шесть сцен, сверить интерфейс на двух языках |
| 31 | 61.2.2 · 61.3.2 | Сверить P99 и поведение игры без звукового устройства |
| 32 | 61.4.1 | Проверить протокол наблюдения на вымышленных данных |
| 33 | 61.4.2 | Проверить подсчёт участников, повторов и подсказок |
| 34 | 61.5.1 | Проверить расчёт допуска для пилота и расширения |
| 35 | 61.5.2 | Провести репетицию отката или остановки выдачи |

После последнего уровня решения ещё нет. Нужны реальные свидетельства и решение владельца по [протоколу](AlphaChecks.md). После разрешения pilot провести наблюдения на выпущенном для группы архиве и повторить оценку в режиме wave.

## Порядок интеграции общих файлов

В таблице показаны только файлы, которые встречаются более одного раза. Порядок слева направо совместим с зависимостями. Независимые проверки и проектирование можно вести параллельно. Перед правкой общего файла сверять уже принятый результат предыдущей строки работы. После объединения повторить проверки затронутых соседей.

| Файл | Тикетов | Последовательность |
|---|---:|---|
| `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Locale/English.json` | 10 | 58.1.1 → 58.2.1 → 58.3.1 → 60.1.3 → 58.4.1 → 59.1.3 → 59.2.3 → 59.3.1 → 60.2.2 → 59.5.3 |
| `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Locale/Russian.json` | 10 | 58.1.1 → 58.2.1 → 58.3.1 → 60.1.3 → 58.4.1 → 59.1.3 → 59.2.3 → 59.3.1 → 60.2.2 → 59.5.3 |
| `src/DeepSpaceSaga.Client/UI/SkiaWindow.cs` | 10 | 57.1.2 → 57.1.3 → 57.2.1 → 58.1.3 → 58.3.3 → 60.1.4 → 58.4.2 → 60.2.4 → 60.3.3 → 61.2.1 |
| `src/DeepSpaceSaga.Client/UI/Screens/Station/AuroraShopScreen.cs` | 9 | 58.3.2 → 58.3.3 → 58.4.2 → 59.1.4 → 59.2.4 → 59.3.4 → 59.5.4 → 60.2.4 → 61.2.1 |
| `tools/DeepSpaceSaga.Performance/Program.cs` | 7 | 57.3.2 → 61.1.2 → 61.2.2 → 61.4.1 → 61.4.2 → 61.5.1 → 61.5.2 |
| `src/DeepSpaceSaga.Client/Program.cs` | 5 | 57.1.2 → 57.1.3 → 57.2.2 → 57.3.1 → 60.3.3 |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.cs` | 4 | 57.2.1 → 58.2.3 → 58.3.3 → 58.4.2 |
| `src/DeepSpaceSaga.Client/PublicDemoProfile.cs` | 3 | 57.1.2 → 57.1.3 → 57.3.1 |
| `src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DialogueScreen.cs` | 3 | 58.1.2 → 58.2.2 → 60.2.4 |
| `src/DeepSpaceSaga.Client/UI/Screens/MainMenu/MainMenuScreen.cs` | 3 | 57.1.2 → 61.1.1 → 60.3.3 |
| `src/DeepSpaceSaga.Client/ScenarioResources.cs` | 2 | 57.2.2 → 57.3.1 |
| `src/DeepSpaceSaga.Client/UI/Screens/Dialogue/LieutenantForm.cs` | 2 | 58.2.2 → 60.2.4 |
| `src/DeepSpaceSaga.Client/UI/Screens/GameMenu/GameMenuScreen.cs` | 2 | 61.1.1 → 60.1.4 |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.AuroraDock.cs` | 2 | 58.2.3 → 61.2.1 |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.RouteEditor.cs` | 2 | 58.3.3 → 59.5.4 |
| `src/DeepSpaceSaga.Contracts/AuroraOrders.cs` | 2 | 59.1.1 → 59.2.1 |
| `src/DeepSpaceSaga.Contracts/AuroraShop.cs` | 2 | 59.3.2 → 59.5.1 |
| `src/DeepSpaceSaga.Contracts/StationJobsContracts.cs` | 2 | 59.1.1 → 59.2.1 |
| `src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.cs` | 2 | 60.1.2 → 60.2.3 |
| `src/DeepSpaceSaga.Engine/SimulationEngine.AuroraOrders.cs` | 2 | 59.1.2 → 59.2.2 |
| `src/DeepSpaceSaga.Engine/SimulationEngine.AuroraShop.cs` | 2 | 59.3.3 → 59.5.2 |
| `tests/DeepSpaceSaga.Engine.Tests/Aurora/AlphaVoyageRoute.cs` | 2 | 59.4.1 → 59.4.2 |
