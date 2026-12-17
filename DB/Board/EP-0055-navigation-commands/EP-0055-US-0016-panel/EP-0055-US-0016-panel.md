---
epic: EP-0055-navigation-commands
story: EP-0055-US-0016-panel
title: "Управлять полётом из двух блоков и меню карты"
stage: implemented
dependencies: [EP-0055-US-0009-intercept, EP-0055-US-0012-follow, EP-0055-US-0013-circle, EP-0055-US-0014-dock, EP-0055-US-0015-waypoints, EP-0055-US-0020-escape, EP-0055-US-0021-fuel-preview, EP-0055-US-0022-time-assist, EP-0055-US-0023-cruise-limit]
created: 2026-12-14T15:23:35Z
source_request: "Сделай эпик для добавления недостающих команд из твоего списка и рефакторинг старых навигационных команд. Они написаны давно и наверняка не идеально"
current_review: complete
revision: 6
ticket_plan: approved
ticket_plan_approval: workflow
ticket_plan_utc: 2026-12-17T08:47:24Z
approval: workflow
approval_basis: "Подготовка без индивидуального утверждения по поручению владельца"
updated: 2026-12-17T08:47:24Z
---

# Управлять полётом из двух блоков и меню карты

## Входное техническое задание

Объединение команд в одном понятном интерфейсе. Сверка доступности, прогноза и реального результата.

[Эпик EP-0055 и исходные данные](../Documentation.md) · F2, F3, F11, G1.

**Сохраняемое поведение.** Два блока по пять постоянных элементов. Удалённые команды исключены также из контекстного меню, клавиш, карточек и вложенных режимов. Старое исполнение показывать только при восстановлении.

**D-5.** Сопоставить меню и панель по запросу и прогнозу. Проверить смену фокуса, подсказки урока и доступность стопа.

## User story

Как капитан, я нахожу доступные команды по выбранной точке, объекту или станции. До подтверждения вижу траекторию, итоговую скорость или режим удержания, а для недоступного действия — причину. На экране можно сразу отменить приказ. Для редких действий я использую меню цели.

## Состав панелей

| Блок | Пять постоянных элементов |
|---|---|
| Автопилот | Маршрут · Перехват · Сопровождение · Синхронизация · Стыковка |
| Ручное управление | Влево · Вправо · Замедлить · Ускорить · Регулятор скорости |

1. Маршрут начинается с одной точки, по умолчанию с остановкой. Редактор списка открывать по запросу. До 16 точек, обычный Ctrl+ЛКМ даёт один пролёт. Последний слот допускает остановку, пролёт, сближение, стыковку у порта или следование за ведущим. У подхода доступны дальность задания и ручное значение, у координаты можно явно выбрать центр.
2. В «Перехвате» различать быстрый проход и встречу с согласованием движения. В «Сопровождении» три положения — свободное на дистанции, за кормой и облёт с радиусом и стороной. Показывать относительную скорость, текущую и заданную дистанции.
3. Обычная синхронизация меняет курс и скорость. Частичные варианты открываются по выбору, на первом уроке оба видны сразу. Для станции показывать доступное действие по этапу, включая ручной запрос и автодок только после разблокировки. Условия принимает капитан. Отстыковка доступна на станции.
4. У поворотов есть шаг и удержание, у тяги — удержание. Сохранить Shift, назначенные клавиши и независимое отпускание осей. Регулятор даёт ввод м/с, 0/25/50/75/100%, Стоп и MAX. Это один элемент. Отмена отпускает управление, Стоп тормозит. Скорость мира ×1…×100 обозначается отдельно.
5. Карточка показывает принятые цель, режим, фазу, скорость, ограничение, первую непосещённую точку, прогноз времени и топлива до указанного события, причину отказа. Изменить параметры, приостановить и продолжить маршрут либо отменить по ID. Черновик до подтверждения не меняет полёт. Настройки темпа не изменяют тягу.

| Контекст | Доступные действия при выполнении условий |
|---|---|
| Точка | Лететь сюда, пролететь, добавить в маршрут, взять курс |
| Станция | Лететь к станции, стыковка, синхронизация, взять курс, добавить в маршрут, сведения |
| Транспорт | Встретиться, быстро перехватить, сопровождать, синхронизироваться, взять курс, сведения |
| Наблюдаемая угроза | Перехватить, держать дистанцию, оторваться, взять курс, сведения |
| Последняя известная позиция | Только действия с известной координатой, без отслеживания скрытого объекта |
| Индикатор курса | Задать угол 0…360° |

Видимые недоступные действия объясняют причину. «Взять курс» не занимает отдельного места. Все меню используют те же параметры и проверку, что основные блоки.

## Non-goals

Не добавлять Stations List, новые виды команд или скрытые сведения NPC.

## Dependencies

- [US-0009](../EP-0055-US-0009-intercept/EP-0055-US-0009-intercept.md) — Выполнить быстрый перехват без торможения.
- [US-0012](../EP-0055-US-0012-follow/EP-0055-US-0012-follow.md) — Удерживать место за кормой в режиме сопровождения.
- [US-0013](../EP-0055-US-0013-circle/EP-0055-US-0013-circle.md) — Выбрать облёт внутри сопровождения.
- [US-0014](../EP-0055-US-0014-dock/EP-0055-US-0014-dock.md) — Подойти к станции и запросить стыковку автоматически.
- [US-0015](../EP-0055-US-0015-waypoints/EP-0055-US-0015-waypoints.md) — Составить маршрут и выбрать действие по прибытии.
- [US-0020](../EP-0055-US-0020-escape/EP-0055-US-0020-escape.md) — Попытаться оторваться от наблюдаемого преследователя.
- [US-0021](../EP-0055-US-0021-fuel-preview/EP-0055-US-0021-fuel-preview.md) — Оценить время и запас топлива до подтверждения.
- [US-0022](../EP-0055-US-0022-time-assist/EP-0055-US-0022-time-assist.md) — Успеть отреагировать на прибытие и потерю управления.
- [US-0023](../EP-0055-US-0023-cruise-limit/EP-0055-US-0023-cruise-limit.md) — Ограничить скорость автопилота.

## Acceptance criteria

- **AC-1.** На свободной карте, при выборе корабля, станции и недоступной метки различаются набор и доступность действий. RU и EN при 1280×720 позволяют задать параметры, подтвердить и отменить без перекрытия основных кнопок.
- **AC-2.** До подтверждения видна прогнозируемая траектория, после него — траектория выполняемого приказа. После смены цели, масштаба и загрузки мира не видны старый прогноз, скрытые объекты или неизвестные манёвры NPC. При неизменных наблюдаемых условиях контрольные точки прогноза совпадают с исполнением в пределах допусков. Для 1 и 16 точек повторная отрисовка без изменения входов не запускает расчёт пути заново.
- **AC-3.** Различить расчётную встречу, удержание дальности и позицию за ведущим. Для неизвестного срока и режима без конца не выводить ложное время прибытия. Проверить все 10 элементов и вложенные режимы.
- **AC-4.** Проверить 10 основных элементов (5 + 5), доступность всех оставшихся режимов и карточку активного приказа. Во всех точках входа исключить повторный запуск Approach, отход до порога и дубли остановки и маршрута. В уроке «Авроры» обе частичные синхронизации видны без дополнительного раскрытия. Проверить ручной Dock до разблокировки и оба режима после неё. Один жест вызывает только выбранное действие. Для перехвата показать маркер встречи, для облёта и удержания дистанции — заданный радиус, для маршрута — нумерацию точек. Показать время прибытия, если оно известно, и причину недоступности заблокированной команды.
- **AC-5.** На 1280×720 в RU и EN проверить пять действий автопилота и пять ручных элементов. Меню точки, станции, транспорта и угрозы открывают общие действия. На потерянном контакте доступны только известные координаты. Повторное открытие меню и наведение не отдают приказ.

## Completion evidence

Пройти матрицу типов целей на двух языках. Сопоставить выбранный режим с показанным результатом и фактическим приказом по AC-1–AC-4. Для проверки на разных ускорениях сравнивать одинаковое время движения.

Сопоставить меню и панель по запросу и прогнозу. Проверить смену фокуса, подсказки урока и доступность стопа. Зафиксировать также результат AC-5.

## Invariants

Каждая ранняя история должна предоставлять доступ к своему действию сразу. Здесь проверяется общий выбор и согласованность интерфейса. Новый экран Stations List не входит.

## Approved ticket map

Порядок сверху вниз. Каждый слой проверяет свою часть указанного критерия.

| ID | Результат | Слой | Прямые зависимости | Критерии |
|---|---|---|---|---|
| [TK-0001](EP-0055-US-0016-TK-0001-layout/EP-0055-US-0016-TK-0001-layout.md) | Собрать два блока без дублирующих действий | client | [EP-0055/US-0009/TK-0004](../EP-0055-US-0009-intercept/EP-0055-US-0009-TK-0004-show-intercept/EP-0055-US-0009-TK-0004-show-intercept.md), [EP-0055/US-0012/TK-0004](../EP-0055-US-0012-follow/EP-0055-US-0012-TK-0004-show-follow/EP-0055-US-0012-TK-0004-show-follow.md), [EP-0055/US-0013/TK-0005](../EP-0055-US-0013-circle/EP-0055-US-0013-TK-0005-show-orbitobject/EP-0055-US-0013-TK-0005-show-orbitobject.md), [EP-0055/US-0014/TK-0005](../EP-0055-US-0014-dock/EP-0055-US-0014-TK-0005-aurora-bridge/EP-0055-US-0014-TK-0005-aurora-bridge.md), [EP-0055/US-0015/TK-0005](../EP-0055-US-0015-waypoints/EP-0055-US-0015-TK-0005-route-preview/EP-0055-US-0015-TK-0005-route-preview.md), [EP-0055/US-0020/TK-0004](../EP-0055-US-0020-escape/EP-0055-US-0020-TK-0004-view/EP-0055-US-0020-TK-0004-view.md), [EP-0055/US-0021/TK-0005](../EP-0055-US-0021-fuel-preview/EP-0055-US-0021-TK-0005-view/EP-0055-US-0021-TK-0005-view.md), [EP-0055/US-0022/TK-0004](../EP-0055-US-0022-time-assist/EP-0055-US-0022-TK-0004-view/EP-0055-US-0022-TK-0004-view.md), [EP-0055/US-0023/TK-0004](../EP-0055-US-0023-cruise-limit/EP-0055-US-0023-TK-0004-view/EP-0055-US-0023-TK-0004-view.md) | AC-1, AC-3, AC-4, AC-5 |
| [TK-0002](EP-0055-US-0016-TK-0002-forecast/EP-0055-US-0016-TK-0002-forecast.md) | Сопоставить прогноз до и после подтверждения | client | [EP-0055/US-0016/TK-0001](EP-0055-US-0016-TK-0001-layout/EP-0055-US-0016-TK-0001-layout.md) | AC-2, AC-3, AC-4, AC-5 |
| [TK-0003](EP-0055-US-0016-TK-0003-bilingual/EP-0055-US-0016-TK-0003-bilingual.md) | Проверить параметры и карточку в RU и EN на 1280×720 | client | [EP-0055/US-0016/TK-0002](EP-0055-US-0016-TK-0002-forecast/EP-0055-US-0016-TK-0002-forecast.md) | AC-1, AC-3, AC-4, AC-5 |
| [TK-0004](EP-0055-US-0016-TK-0004-locales/EP-0055-US-0016-TK-0004-locales.md) | Проверить полноту словарей навигации | content-data | [EP-0055/US-0016/TK-0003](EP-0055-US-0016-TK-0003-bilingual/EP-0055-US-0016-TK-0003-bilingual.md) | AC-1, AC-3, AC-4, AC-5 |
| [TK-0005](EP-0055-US-0016-TK-0005-panel-compatibility/EP-0055-US-0016-TK-0005-panel-compatibility.md) | Согласовать проверку адресации, удержаний и геометрии с двумя блоками | client | EP-0055-US-0016-TK-0001-layout | [AC-4] |
| [TK-0006](EP-0055-US-0016-TK-0006-connected-panel/EP-0055-US-0016-TK-0006-connected-panel.md) | Проверять удержания при открытом соединении | client | EP-0055-US-0016-TK-0001-layout | [AC-4] |
| [TK-0007](EP-0055-US-0016-TK-0007-contact-controls/EP-0055-US-0016-TK-0007-contact-controls.md) | Разделить предложение сопровождения и действия маршрута, исключить недопустимые цели | client | EP-0055-US-0016-TK-0001-layout | [AC-1, AC-5] |
| [TK-0008](EP-0055-US-0016-TK-0008-map-only-actions/EP-0055-US-0016-TK-0008-map-only-actions.md) | Оставить выбор координат для объектов с известной географией без контакта | client | EP-0055-US-0016-TK-0007-contact-controls, EP-0055-US-0001-TK-0007-map-only | [AC-1, AC-5] |

## Gaps and backlog

Проверить удобство обеих локалей на 1280×720. Границы прогноза карты и боя уточнены в G1 эпика. Исключения собраны в разделе «Backlog и исключения» [эпика](../Documentation.md).

## Decisions and assumptions

D-1. Утверждение истории от 2026-12-14T15:52:53Z — «утверждаю». Первоначальная раскладка уточнена решением D-2.

D-2. 2026-12-16T06:55:35Z · Уточнение пользователя «сократи.» к предложению сократить 25 элементов до 15. Изменена группировка действий. Состав и порядок историй сохранены.

A-1. Для разбивки приняты общий контракт приказа из [US-0001/TK-0001](../EP-0055-US-0001-orders/EP-0055-US-0001-TK-0001-flight-dto/EP-0055-US-0001-TK-0001-flight-dto.md) и отдельные проверки каждого слоя. Все новые имена файлов и интерфейсов в тикетах являются проектными решениями.

## Review log

2026-12-14T15:52:53Z · Пользователь утвердил US-0016 сообщением «утверждаю». Реализация и приёмка остаются открытыми.

2026-12-14T16:05:06Z · Запрос пользователя на декомпозицию всех историй EP-0055 — «сделай».

2026-12-14T16:13:12Z · Карта из 4 тикетов принята автоматически по правилам epic-writer. Пользователь отдельно не утверждал техническое разбиение. Реализация и проверки предстоят.

2026-12-16T06:55:35Z · Уточнение пользователя «сократи.» к предложению сократить 25 элементов до 15. Изменена группировка действий. Состав и порядок историй сохранены. Реализация и приёмка остаются открытыми.

2026-12-16T07:05:39Z · Пересмотр по [D-4 эпика](../Documentation.md#сокращение-команд). Предыдущее утверждение относится к исходной редакции.

2026-12-16T07:35:30Z · «Создай все без моего утверждения и дай мне результат как саммари сторис с пояснением того что в них». Поручение относится к подготовке полного плана. Индивидуального согласования содержания не было. Карта тикетов подготовлена по автоматическому процессу.

2026-12-17T08:47:24Z · D-5. «Давай переделаем эпик 55 по твоим рекомендациям. Обнови все сторисы и тикеты и проверь, что нужно изменить в эпике 56 с учетом новых команд.» Обновление по поручению, карта принята автоматически. Отдельного утверждения редакции и приёмки реализации нет.

## Проверка истории

64ddd2358ff3f20907b01c171f1529193be704b6 · Ревью 8d67bef2d…64ddd2358. Проверены адресация, нажатия и отпускание, геометрия обеих локалей, данные карты, реакция на смену цели, маркировка неизвестного будущего и кэш для 1/16 точек. Первые 55 смежных тестов Client по полным именам из TK-0006 повторены 55/55, без ошибок и пропусков, D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/a82758785a/DeepSpaceSaga.Client.Tests0.trx. Ручной осмотр карты и читаемость остаются оператору. Дополнительно на той же сборке пройдены 28/28 без пропусков и ошибок, фильтр FullyQualifiedName=DeepSpaceSaga.Client.Tests.GameSessionNavigationTests.Ctrl_click_does_not_change_camera_focus|FullyQualifiedName=DeepSpaceSaga.Client.Tests.GameSessionNavigationTests.Ctrl_click_on_object_or_panel_sends_no_command|FullyQualifiedName=DeepSpaceSaga.Client.Tests.GameSessionNavigationTests.Navigation_trajectory_projection_shows_wait_turn_then_straight_to_target|FullyQualifiedName=DeepSpaceSaga.Client.Tests.GameSessionNavigationTests.Navigation_trajectory_arrives_for_lateral_miss_target|FullyQualifiedName=DeepSpaceSaga.Client.Tests.GameSessionNavigationTests.Navigation_trajectory_projects_escape_turn_for_close_target|FullyQualifiedName=DeepSpaceSaga.Client.Tests.GameSessionNavigationTests.Navigation_trajectory_completes_in_under_horizon|FullyQualifiedName=DeepSpaceSaga.Client.Tests.GameSessionNavigationTests.Approach_prediction_holds_current_target_point_until_next_snapshot|FullyQualifiedName=DeepSpaceSaga.Client.Tests.GameSessionNavigationTests.Approach_trajectory_projection_turns_toward_the_current_fixed_aim_point|FullyQualifiedName=DeepSpaceSaga.Client.Tests.GameSessionNavigationTests.Approach_trajectory_projection_runs_past_the_old_200s_cap_to_reach_the_aim_point|FullyQualifiedName=DeepSpaceSaga.Client.Tests.GameSessionNavigationTests.Approach_trajectory_projection_stops_at_closest_approach_when_the_target_cannot_be_caught|FullyQualifiedName=DeepSpaceSaga.Client.Tests.GameSessionNavigationTests.Approach_trajectory_projection_stops_at_the_target_when_arrival_happens_in_the_initial_phase|FullyQualifiedName=DeepSpaceSaga.Client.Tests.GameSessionNavigationTests.Approach_initial_phase_near_pass_ends_on_the_exact_aim_point|FullyQualifiedName=DeepSpaceSaga.Client.Tests.GameSessionNavigationTests.Approach_trail_phase_continues_from_behind_waypoint_to_the_target|FullyQualifiedName=DeepSpaceSaga.Client.Tests.GameSessionNavigationTests.Default_scenario_paused_start_asteroid_route_ends_at_the_confirmed_intercept|FullyQualifiedName=DeepSpaceSaga.Client.Tests.GameSessionNavigationTests.Approach_preview_uses_confirmed_intercept_solve_when_achievable|FullyQualifiedName=DeepSpaceSaga.Client.Tests.GameSessionNavigationTests.Approach_preview_resumes_a_persisted_confirmed_intercept_plan_and_completes_immediately|FullyQualifiedName=DeepSpaceSaga.Client.Tests.GameSessionNavigationTests.Approach_preview_after_a_full_loop_reorientation_ends_without_a_visible_kink|FullyQualifiedName=DeepSpaceSaga.Client.Tests.GameSessionNavigationTests.Legacy_approach_snapshot_without_route_uses_the_compatibility_fallback|FullyQualifiedName=DeepSpaceSaga.Client.Tests.GameSessionNavigationTests.Future_trajectory_projector_does_not_reference_engine|FullyQualifiedName=DeepSpaceSaga.Client.Tests.GameSessionNavigationTests.Navigation_trajectory_test_seam_is_empty_without_authoritative_target|FullyQualifiedName=DeepSpaceSaga.Client.Tests.GameSessionNavigationTests.Ctrl_click_then_ctrl_release_then_plain_click_and_drag_pans_without_second_navigation|FullyQualifiedName=DeepSpaceSaga.Client.Tests.GameSessionNavigationTests.Ctrl_click_with_ctrl_right_then_release_then_plain_click_does_not_pan_alone|FullyQualifiedName=DeepSpaceSaga.Client.Tests.GameSessionNavigationTests.Drag_after_plain_click_pans_camera_by_mouse_delta_in_real_time|FullyQualifiedName=DeepSpaceSaga.Client.Tests.GameSessionNavigationTests.Drag_stops_panning_after_mouse_up|FullyQualifiedName=DeepSpaceSaga.Client.Tests.GameSessionNavigationTests.Drag_starting_on_object_or_panel_does_not_pan_map|FullyQualifiedName=DeepSpaceSaga.Client.Tests.ModulePanelHealthTests.Native_regressions_keep_all_captions_reachable_and_panel_symbols_supported|FullyQualifiedName=DeepSpaceSaga.Client.Tests.ModulePanelHealthTests.Render_explains_ordinary_module_structure|FullyQualifiedName=DeepSpaceSaga.Client.Tests.ModulePanelHealthTests.Warm_actual_panel_render_allocates_nothing_and_invalidates_on_data_change · D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/c6f29028e5/DeepSpaceSaga.Client.Tests0.trx. Проверки и пути TRX в [реестре](../Tickets.md). Виза оператора открыта.

## Проверка истории · 8cfcaf8ce

8cfcaf8ce4a7ba6a504aba432c1aeed3b537012a · После независимого ревью R3 и R6. Проверены взаимное расположение кнопок и выбор допустимых целей. Физический клик остаётся оператору. Проверки и пути TRX в [реестре](../Tickets.md). Виза оператора открыта.

## Проверка истории · 10c19de11

10c19de11ca3c7be3a2bc767b479de9a61fd7517 · Повтор R6 с IsMapOnly. Подтверждена доступность объекта только после идентификации. Проверки и пути TRX в [реестре](../Tickets.md). Виза оператора открыта.
