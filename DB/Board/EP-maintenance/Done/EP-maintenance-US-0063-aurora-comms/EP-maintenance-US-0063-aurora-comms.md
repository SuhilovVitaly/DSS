---
epic: EP-maintenance
story: EP-maintenance-US-0063-aurora-comms
title: Связь при стыковке и форма фрипорта
stage: done
dependencies: [EP-maintenance-US-0056-aurora-docking, EP-maintenance-US-0061-docking-zone]
---

# Связь при стыковке и форма фрипорта

## Входное техническое задание
17 декабря 2026. Обучение как в тактическом бою с тем же персонажем. У представителей станции третий вариант скафандров. Уточнение владельца «сделай рафаэля из новой партии мужских портретов».

Уточнение владельца «добавь так же подсказку про то что скорость нужно увеличить до максимума».

## User story
Я узнаю Веру по панели связи и прохожу подлёт к Авроре и стыковку по её подсказкам. Бордовая форма отличает представителей фрипорта от экипажа и пиратов.

## Acceptance criteria
- AC1. Марина, Рафаэль, Абриль и Айко в OXBLOODAEGIS. Рафаэль Ибарра сохраняет имя и роль сотрудника безопасности.
- AC2. На обоих языках реплики помещаются в две строки боевой панели.
- AC3. Подсказка и подсветка следуют состоянию полёта, доступны подтверждение, отключение и журнал. Диалог и стыковка скрывают панель.
- AC4. Сохранённый разговор с прежним портретом продолжается с тем же персонажем. Изменённые посторонние поля кадра по-прежнему отклоняются.
- AC5. До первого контакта Вера предлагает ускорить время до 100× и выделяет эту кнопку. На максимуме она объясняет зону стыковки. После контакта подсказки о ручных манёврах сохраняют 1×.
- AC6. При одинаковом размере окна панель подсказки и портрет Веры на карте совпадают по размеру в пикселях с тактическим боем. Смена масштаба интерфейса карты сохраняет совпадение и доступность кнопок.

## Non-goals
Новые рисунки, изменение физики, прав доступа, сюжетных развилок, состава экипажа и механики боя.

## Dependencies
[Первая стыковка](../EP-maintenance-US-0056-aurora-docking/EP-maintenance-US-0056-aurora-docking.md) и [зона стыковки](../EP-maintenance-US-0061-docking-zone/EP-maintenance-US-0061-docking-zone.md).

## Approved ticket map
- AC1. [EP-maintenance-US-0063-TK-0001-station](EP-maintenance-US-0063-TK-0001-station/EP-maintenance-US-0063-TK-0001-station.md) — Бордовые скафандры фрипорта и портрет Рафаэля M10.
- AC2. [EP-maintenance-US-0063-TK-0002-lines](EP-maintenance-US-0063-TK-0002-lines/EP-maintenance-US-0063-TK-0002-lines.md) — Подсказки Веры на русском и английском.
- AC3. [EP-maintenance-US-0063-TK-0003-tutorial](EP-maintenance-US-0063-TK-0003-tutorial/EP-maintenance-US-0063-TK-0003-tutorial.md) — Обучение стыковке через боевую панель связи.
- AC4. [EP-maintenance-US-0063-TK-0004-restore](EP-maintenance-US-0063-TK-0004-restore/EP-maintenance-US-0063-TK-0004-restore.md) — Совместимость портретов при загрузке.

- AC5. TK-0002 и TK-0003 охватывают подсказку 100× и её подсветку.
- AC6. TK-0003 отвечает за масштаб панели, портрета и областей нажатия.

## Gaps and backlog
Лицо Étienne Morel выбрано по сходству с прежним портретом. Для Рафаэля поставляется отдельный кадр M10 под прежним ключом asset:officer. Нативная приёмка отдельно.

## Результат
AC1–AC5 выполнены. В Release прошли [47 проверок клиента](D:/DeepSpaceSaga/artifacts/validation/aurora-comms-push/20261217-082207/staged/tests.trx) и [8 проверок движка](D:/DeepSpaceSaga/artifacts/validation/aurora-comms-push/20261217-082207/engine/tests.trx). Повторная проверка собранного клиента использовала JSON из индекса Git без пакета M10. Проверены [знакомство с Рафаэлем](D:/DeepSpaceSaga/artifacts/validation/aurora-comms-push/20261217-082207/staged/rafael.png), [подсказка 100×](D:/DeepSpaceSaga/artifacts/validation/aurora-comms-push/20261217-082207/staged/approach-1280-100.png), [стыковка](D:/DeepSpaceSaga/artifacts/validation/aurora-comms-push/20261217-082207/staged/dock-1280-100.png), журнал, настройки и продолжение диалогов. Нативный запуск не выполнялся.

AC6 выполнен. [44 проверки Release](D:/DeepSpaceSaga/artifacts/validation/dock-panel-size/20261217-083521/client/tests.trx) прошли. В семи сочетаниях разрешения и масштаба от 80% до 200% размеры панели, портрета и кнопок совпали с боевым обучением. В окне 1920 × 1080 панель занимает 690 × 150 пикселей, портрет 108 × 108. Кадры Skia [1920 × 1080](D:/DeepSpaceSaga/artifacts/validation/dock-panel-size/20261217-083521/client/dock-1920-100.png) и [1280 × 720](D:/DeepSpaceSaga/artifacts/validation/dock-panel-size/20261217-083521/client/approach-1280-100.png). Нативный запуск не выполнялся.
