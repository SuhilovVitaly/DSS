---
epic: EP-0062-aurora-manual-docking
title: "Аврора — ручная стыковка через «Визир»"
stage: implemented
created: 2026-12-29T17:18:12Z
source_request: "сделай эпик для реализации этой системы стыковки в игре"
current_review: complete
epic_approval: "Утверждаю эпик. Выполни все тикеты EP-0062 в автономном режиме."
epic_approval_utc: 2026-12-29T17:39:57Z
stories_approval: "утверждаю все истории. сделай для них тикеты. в автономном режиме"
stories_approval_utc: 2026-12-29T17:21:15Z
ticket_plan: approved
ticket_plan_approval: workflow
implementation: implemented
operator_acceptance: pending
---

# Аврора — ручная стыковка через «Визир»

**Цель игрока.** После разговора с диспетчером я понимаю, как запросить док, самостоятельно подвожу шаттл к нужному шлюзу и вижу, почему замки сработали или что поправить на следующем заходе. При возвращении я могу поручить манёвр совместимому стыковочному компьютеру.

## Исходное задание и границы

> сделай эпик для реализации этой системы стыковки в игре

Продуктовый материал — последовательность решений владельца игры в обсуждении «Авроры» и последняя версия «Визира». Последние уточнения заменяют прежние эксперименты с разгоном, удержанием клавиш, учебными паузами и таблицей скоростей. Эталон для сравнения — `D:/DeepSpaceSaga/Prototypes/AuroraDockingLab/AuroraDockingLab.html`, SHA-256 `465E69009130BADFD815CA4D0CD9F8898E1335EA4B972DCC16A657CB23D858A6`. Ниже приведены все необходимые правила, чтобы план читался и без локального файла.

На этапе составления плана поручение относилось к планированию в Board. Последующее поручение на исполнение зафиксировано в конце документа. Реплики, инструкции пилоту и кнопки перезапуска из лаборатории описывают поведение прототипа. Они не разрешают менять кампанию, публиковать сборку или перезаписывать сохранения. В объёме первой поставки предлагается Aurora v2, станция SPC-0002, от первого вызова порта до возврата в него. «Фарватер», «Карусель», выбор корабля внутри мини-игры и перезапуск рейса из лаборатории исключены.

## Grounding — проверенные факты

Срез DSS `006eb0d12`. Пути ниже даны от корня DSS, ссылки на прототип — от `D:/DeepSpaceSaga/Prototypes/AuroraDockingLab/`.

| Область | Что уже происходит | Основание |
|---|---|---|
| Подход | Достижение радиуса и сближение сами по себе не дают допуск. Базы ИИ исключены. При вызове порта мир останавливается, открывается arrival. | `DB/Documentation/01-Requirements/EngineRequirements.md:70,110,212`, `src/DeepSpaceSaga.Engine/SimulationEngine.AuroraDock.cs:12-29` |
| Первый контакт | Шаттл не понимает протокол. Игроку обещают автоматический подхват после запроса. Подсказка зависит от дальности, выбранной цели, скорости, направления, текущей команды и наличия тяги. | `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Locale/Russian.json:125-134`, `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.AuroraDock.cs:25-54` |
| Разрешение | Сейчас accept_fee сразу переводит сбор и выполняет DockPlayerToStation. Отказ закрывает диалог. У «Авроры» сбор равен нулю, поэтому одного сравнения баланса недостаточно. | `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Dialogues/freeport.json:10-38`, `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/scenario.json:35-45`, `src/DeepSpaceSaga.Engine/Dialogue/DialogueEffectTransaction.cs:108-119` |
| Продолжение | Для первого сюжетного перехода проверяется пришвартованный корабль игрока у нужной станции. После первой стыковки различаются security и freeport. Контрольная точка сценария сразу после accept_fee ожидает IsDocked. | `src/DeepSpaceSaga.Engine/SimulationEngine.StoryFlow.cs:74-80`, `src/DeepSpaceSaga.Engine/SimulationEngine.AuroraOpening.cs:11-25`, `src/DeepSpaceSaga.Engine/ScenarioPointChapter.cs:56-68` |
| Повторный заход | До первой стоянки AutoDock отклоняется с first_manual. Позже автоподход запрашивает разрешение и проверяет факт стоянки после закрытия диалога. | `src/DeepSpaceSaga.Engine/SimulationEngine.AutoDock.cs:14-24,45-64`, `DB/Documentation/04-Engineering/NavigationCommands.md:22` |
| Владение состоянием | Движок владеет миром и случайностью. Клиент отвечает за ввод и представление. Профили, прежние слоты и первая стоянка имеют отдельные правила продолжения. | `DB/Documentation/00-Process/CLAUDE.md:10-23`, `DB/Documentation/01-Requirements/EngineRequirements.md:7-18,167` |
| «Визир» | Назначение дока, угловые скорости, импульсы, допуски, захват и авария. Полноэкранная камера с показаниями по осям и подсказками. | `flight.js:3-45,55-87,108-150,177-201,227`, `scenes.js:20-51,130-140`, `controls.js:42-90,137-145,310-331`, `lab.css:83-111`, `layout.html:24-31` |

Связанные результаты Board используются для проверки совместимости. [Первый заход и отказ](../EP-0058-alpha-first-run/EP-0058-US-0002-freeport/EP-0058-US-0002-freeport.md), [первая стоянка](../EP-0060-alpha-recovery/EP-0060-US-0001-harbour/EP-0060-US-0001-harbour.md) и [возобновление сессии](../EP-0060-alpha-recovery/EP-0060-US-0003-continuity/EP-0060-US-0003-continuity.md) остаются в своих эпиках. [Решение о выпуске альфы](../EP-0061-alpha-acceptance/Documentation.md) отдельно от этой работы.

## Требования игрока и параметры эталона

- **D1.** Отдельные действия на карте и вблизи шлюза. Диспетчер называет назначенный док. В кадре шесть доков 01–06, два заняты видимыми кораблями, три закрыты для игрока. Смена выделения или вызов соседнего дока не меняет назначения. Только свой свободный шлюз открывается.
- **D2.** Единый непрерывный «Визир». Перед стартом камера неподвижна, вращение скрыто, маневрировать нельзя. Новая попытка получает случайный угол в диапазоне от 0° включительно до 360° исключительно и одну из скоростей −3, −2, −1, +1, +2, +3 °/с. Случайные значения могут повториться. Старт с 26 м, боковое смещение ±2,4 м и вертикальное ∓1,6 м, боковые скорости и креновая скорость нулевые. После старта сближение 1,8 м/с.
- **D3.** Один физический нажим меняет текущую скорость сразу. Отпускание сохраняет её, удержание не повторяет команду, встречное нажатие компенсирует ровно один шаг. Масса и тяга не создают задержки. Управление работает клавишами и экранными кнопками, в том числе при русской раскладке. Ввод не меняет параллельно полёт на карте.
- **D4.** Расстояние, крен и скорость рядом сверху. Слева X и справа Y с отклонением в метрах, скоростью в м/с и стрелкой движения корабля, при нуле точка. На экране видны вращение станции и корабля, их разница, назначенный шлюз, допустимая скорость, время до контакта и состояние допусков. При остановке или отходе вместо времени ставится прочерк. Панели связи и управления внизу по краям. Без правой таблицы, заданных скоростей и учебных пауз.
- **D5.** Захват требует точного входа. При неудачном контакте виден взрыв в доке и понятна причина. Последствия для кампании выделены в A2 и G2.

| Управление | Эффект одного нажатия | Предел |
|---|---|---|
| A / D, W / S | X влево / вправо, Y вверх / вниз, шаг 0,1 м/с | По каждой оси от −2,5 до +2,5 м/с |
| Q / E | Вращение против часовой / по часовой, шаг 1°/с | От −24 до +24°/с |
| C | Сравнять угловые скорости, сохранив ошибку угла. При уже равных скоростях остановить вращение корабля | Синхронизация вручную даёт тот же результат |
| B / F, − / + | Уменьшить / увеличить сближение на 0,1 м/с. Ползунок выбирает значение с тем же шагом | От −1 до +3 м/с |
| Пробел, кнопка 0,5 м/с | Пробел до старта начинает манёвр, в полёте останавливает только сближение. Кнопка устанавливает +0,5 м/с | Отрицательная скорость увеличивает дистанцию |

**Контакт.** При достижении плоскости шлюза в ходе сближения проверяются одновременно действующий допуск к этому открытому свободному доку, продольная скорость до 0,65 м/с включительно, длина вектора смещения ≤ 0,42 м, длина вектора сноса < 0,24 м/с, равные угловые скорости и ошибка до ближайшего из трёх замков ≤ 6° по модулю с периодом 120°. Остановка перед шлюзом не означает захват. Нельзя принимать решение по округлённым цифрам или независимым пределам X и Y.

## Предположения этапа планирования

В реализации A1–A6 и G1–G4 разрешены следующим образом. У станции SPC-0002 действует сценарная занятость. Допуск хранится в диалоге. Манёвр идёт при остановленном мире. Отправленный журнал проверяет движок. Оплата и сюжет следуют за захватом. Повтор сохраняет назначение без ущерба. Загрузка до захвата возвращает к готовности. Протокол доступен после первого визита. [Текущий контракт](../../Documentation/02-FirstRelease/Mechanics/Docking.md).

Исходные вопросы планирования сохранены ниже.

- **A1.** Оставить подготовку на карте и обязательную ручную первую стыковку. Диспетчер подсказывает одно доступное действие за раз. Согласие открывает «Визир» в готовности. Оплата по принятому тарифу, первая стоянка и сюжет наступают однократно после фиксации замков. Требуется согласовать изменение момента расчёта.
- **A2 / G2.** Предлагается считать взрыв неудачей попытки. Повтор с тем же доком не возвращает игрока к началу главы. Потеря корабля, повреждения, штраф и списание груза требуют самостоятельного решения. Не принимать их по умолчанию.
- **A3 / G3.** Для первого варианта изолировать секунды манёвра от календаря кампании и ускорения карты. При прерывании до захвата предлагается возвращать к безопасной готовности с прежним назначением и исходными параметрами. Уточнить допустимость сохранения посреди манёвра и судьбу сроков рейсов. Не допускать одновременного активного диалога и управления кораблём.
- **A4 / G4.** Предлагается разрешить делегирование после первой стоянки при совместимом протоколе. Уточнить, откуда берётся совместимость. Уже существующий автоподход не доказывает наличия отдельного покупаемого компьютера. Согласие капитана и проверка допуска сохраняются.
- **G1.** Лаборатория сама расставляет занятые доки. Для первого порта предлагается сценарная расстановка без изменения реального трафика. Уточнить источник занятости при повторном заходе. Нельзя назначать занятый шлюз или создавать новые торговые корабли ради декорации.
- **Риск.** Старый сюжетный переход, отладочная точка и автоподход рассчитаны на немедленный результат переговоров. Проверять также отказ, повторную команду, смену цели, старый слот до подхода и старый слот после захвата. Для нулевого тарифа сверять факт и число стоянок, для ненулевого — обе стороны расчёта.

## Утверждённые истории и зависимости

| История | Результат для игрока | Зависит от |
|---|---|---|
| [US-0001](EP-0062-US-0001-port-guidance/EP-0062-US-0001-port-guidance.md) | Понять, как запросить стыковку после разговора | нет |
| [US-0002](EP-0062-US-0002-assigned-airlock/EP-0062-US-0002-assigned-airlock.md) | Получить свой шлюз и осмотреть станцию до старта | US-0001 |
| [US-0003](EP-0062-US-0003-translation/EP-0062-US-0003-translation.md) | Подвести корабль к оси и остановиться перед шлюзом | US-0002 |
| [US-0004](EP-0062-US-0004-roll-match/EP-0062-US-0004-roll-match.md) | Совместить замки вращающегося шлюза | US-0002 |
| [US-0005](EP-0062-US-0005-flight-guidance/EP-0062-US-0005-flight-guidance.md) | Заранее увидеть опасный вход и исправить заход | US-0003, US-0004 |
| [US-0006](EP-0062-US-0006-capture/EP-0062-US-0006-capture.md) | Завершить ручную стыковку и попасть на «Аврору» | US-0003, US-0004 |
| [US-0007](EP-0062-US-0007-failed-approach/EP-0062-US-0007-failed-approach.md) | Понять причину столкновения и повторить заход | US-0006 |
| [US-0008](EP-0062-US-0008-return-assist/EP-0062-US-0008-return-assist.md) | Передать повторный заход стыковочному компьютеру | US-0006 |
| [US-0009](EP-0062-US-0009-resume/EP-0062-US-0009-resume.md) | Продолжить игру без потери допуска или двойной стоянки | US-0006, US-0007, US-0008 |
| [US-0010](EP-0062-US-0010-documentation/EP-0062-US-0010-documentation.md) | Согласовать документацию, граф и реестр проверок | US-0001–0009 |

Допустимый порядок подготовки по зависимостям — US-0001 → US-0002 → {US-0003, US-0004} → {US-0005, US-0006} → {US-0007, US-0008} → US-0009 → US-0010. Дополнительные подсказки US-0005 не являются условием захвата. Для приёмки всего эпика нужны все истории.

## Сквозная проверка результата

1. Начать с обычного спасённого шаттла до разговора. Игрок без подсказки проверяющего выбирает следующую команду, отказывается от первого запроса и возвращается к нему. До старта движение заблокировано.
2. Подтвердить свой шлюз, остановиться, отойти, вручную погасить снос и выровнять вращение. Намеренно превысить скорость. Проверить причину столкновения и отсутствие стоянки. Повторить без перезапуска главы.
3. Довести вторую попытку до фиксации и оперативника. Сопоставить состояние до и после загрузки, получить первую стоянку ровно один раз. На повторном визите сравнить оба способа входа и отказ. Отдельно проверить недоступную станцию и отсутствие тяги.
4. В будущих автоматизированных проверках охватить границы допусков и повтор команд. Для каждого запуска ограничить дерево процессов 300000 мс, длинные наборы делить по точным ID тестов. Для проверки интерфейса нужны отдельные проходы в игровом клиенте. Для продуктовой оценки записать время от старта до захвата, число попыток и место, где новичок запросил помощь. Порог длительности пока не согласован.

## Backlog

- Расширение на другие порты, реальный поток судов, очередь и смена дока при занятости.
- Покупка и развитие стыковочного компьютера, разные протоколы портов.
- Дополнительные режимы лаборатории, экспериментальная инерция и отличия управляемости тяжёлых корпусов.

## Тикеты и порядок выполнения

Девять функциональных историй утверждены владельцем. К исходным 25 тикетам добавлены четыре исправления и отдельный тикет документации. [Выполнение и результаты](Tickets.md). В карточках историй приведены критерии и их покрытие.

Сначала завершить путь до переговоров, затем выдачу доступа и управление. Применение стоянки подключать после подготовки клиентской отправки и проверочных маршрутов. Обработать аварию и повторный визит до проверки продолжения. Таблица даёт один допустимый порядок. Если два тикета меняют один файл, выполнять их последовательно в этом порядке.

| Тикет | Результат | Слой | Файлы | Зависит от |
|---|---|---|---:|---|
| [EP-0062-US-0001-TK-0001-arrival-lines](EP-0062-US-0001-port-guidance/EP-0062-US-0001-TK-0001-arrival-lines/EP-0062-US-0001-TK-0001-arrival-lines.md) | Объяснить ручной заход в репликах диспетчера | content-data | 3 | нет |
| [EP-0062-US-0001-TK-0002-map-cue](EP-0062-US-0001-port-guidance/EP-0062-US-0001-TK-0002-map-cue/EP-0062-US-0001-TK-0002-map-cue.md) | Вести пилота по доступным командам карты | client | 4 | US-0001-TK-0001 |
| [EP-0062-US-0002-TK-0001-permit-contract](EP-0062-US-0002-assigned-airlock/EP-0062-US-0002-TK-0001-permit-contract/EP-0062-US-0002-TK-0001-permit-contract.md) | Передать разрешение и действия пилота без клиентского результата | contracts | 4 | US-0001-TK-0002 |
| [EP-0062-US-0002-TK-0002-berth](EP-0062-US-0002-assigned-airlock/EP-0062-US-0002-TK-0002-berth/EP-0062-US-0002-TK-0002-berth.md) | Выдать свободный док без оплаты стоянки | engine | 3 | US-0001-TK-0002, US-0002-TK-0001 |
| [EP-0062-US-0002-TK-0003-ready-view](EP-0062-US-0002-assigned-airlock/EP-0062-US-0002-TK-0003-ready-view/EP-0062-US-0002-TK-0003-ready-view.md) | Показать назначенный док на неподвижной станции | client | 4 | US-0001-TK-0002, US-0002-TK-0001 |
| [EP-0062-US-0003-TK-0001-linear-motion](EP-0062-US-0003-translation/EP-0062-US-0003-TK-0001-linear-motion/EP-0062-US-0003-TK-0001-linear-motion.md) | Рассчитать мгновенные импульсы и свободное движение | motion | 2 | US-0002-TK-0001, US-0002-TK-0002, US-0002-TK-0003 |
| [EP-0062-US-0003-TK-0002-one-press](EP-0062-US-0003-translation/EP-0062-US-0003-TK-0002-one-press/EP-0062-US-0003-TK-0002-one-press.md) | Изолировать клавиши и экранные кнопки от карты | client | 4 | US-0002-TK-0003, US-0003-TK-0001 |
| [EP-0062-US-0003-TK-0003-translation-hud](EP-0062-US-0003-translation/EP-0062-US-0003-TK-0003-translation-hud/EP-0062-US-0003-TK-0003-translation-hud.md) | Показать движение корабля относительно оси шлюза | client | 4 | US-0003-TK-0002, US-0002-TK-0002 |
| [EP-0062-US-0004-TK-0001-relative-roll](EP-0062-US-0004-roll-match/EP-0062-US-0004-TK-0001-relative-roll/EP-0062-US-0004-TK-0001-relative-roll.md) | Рассчитать относительный крен и положение замков | motion | 2 | US-0003-TK-0001, US-0002-TK-0002, US-0003-TK-0003 |
| [EP-0062-US-0004-TK-0002-roll-display](EP-0062-US-0004-roll-match/EP-0062-US-0004-TK-0002-roll-display/EP-0062-US-0004-TK-0002-roll-display.md) | Совместить вращающийся шлюз с тремя метками прицела | client | 5 | US-0004-TK-0001, US-0003-TK-0003 |
| [EP-0062-US-0005-TK-0001-pilot-lexicon](EP-0062-US-0005-flight-guidance/EP-0062-US-0005-TK-0001-pilot-lexicon/EP-0062-US-0005-TK-0001-pilot-lexicon.md) | Подготовить двуязычные подписи и советы диспетчера | content-data | 3 | US-0003-TK-0003, US-0004-TK-0002 |
| [EP-0062-US-0005-TK-0002-approach-cues](EP-0062-US-0005-flight-guidance/EP-0062-US-0005-TK-0002-approach-cues/EP-0062-US-0005-TK-0002-approach-cues.md) | Предупредить о скорости и вывести прогноз контакта | client | 4 | US-0005-TK-0001 |
| [EP-0062-US-0005-TK-0003-live-help](EP-0062-US-0005-flight-guidance/EP-0062-US-0005-TK-0003-live-help/EP-0062-US-0005-TK-0003-live-help.md) | Подсказывать одну поправку без остановки полёта | client | 5 | US-0005-TK-0002 |
| [EP-0062-US-0006-TK-0001-contact](EP-0062-US-0006-capture/EP-0062-US-0006-TK-0001-contact/EP-0062-US-0006-TK-0001-contact.md) | Проверить первый контакт по журналу команд | motion | 3 | US-0004-TK-0001, US-0003-TK-0003, US-0004-TK-0002 |
| [EP-0062-US-0006-TK-0002-seal-report](EP-0062-US-0006-capture/EP-0062-US-0006-TK-0002-seal-report/EP-0062-US-0006-TK-0002-seal-report.md) | Показать мягкий захват и дождаться ответа порта | client | 4 | US-0006-TK-0001, US-0004-TK-0002, US-0005-TK-0001 |
| [EP-0062-US-0006-TK-0003-chapter-route](EP-0062-US-0006-capture/EP-0062-US-0006-TK-0003-chapter-route/EP-0062-US-0006-TK-0003-chapter-route.md) | Провести контрольный маршрут через реальный захват | engine | 5 | US-0006-TK-0001, US-0002-TK-0002 |
| [EP-0062-US-0006-TK-0004-alpha-route](EP-0062-US-0006-capture/EP-0062-US-0006-TK-0004-alpha-route/EP-0062-US-0006-TK-0004-alpha-route.md) | Сохранить путь первой стоянки в проверках клиента | client | 3 | US-0006-TK-0001, US-0006-TK-0002 |
| [EP-0062-US-0006-TK-0005-commit](EP-0062-US-0006-capture/EP-0062-US-0006-TK-0005-commit/EP-0062-US-0006-TK-0005-commit.md) | Применить расчёт и сюжет только после принятого входа | engine | 5 | US-0006-TK-0003, US-0006-TK-0004, US-0006-TK-0002 |
| [EP-0062-US-0007-TK-0001-reset-permit](EP-0062-US-0007-failed-approach/EP-0062-US-0007-TK-0001-reset-permit/EP-0062-US-0007-TK-0001-reset-permit.md) | Повторить заход или отозвать разрешение без расчёта | engine | 3 | US-0006-TK-0005 |
| [EP-0062-US-0007-TK-0002-impact](EP-0062-US-0007-failed-approach/EP-0062-US-0007-TK-0002-impact/EP-0062-US-0007-TK-0002-impact.md) | Показать удар у ворот и конкретный способ исправления | client | 5 | US-0007-TK-0001, US-0006-TK-0002, US-0005-TK-0001 |
| [EP-0062-US-0008-TK-0001-protocol](EP-0062-US-0008-return-assist/EP-0062-US-0008-TK-0001-protocol/EP-0062-US-0008-TK-0001-protocol.md) | Разрешить делегирование только после первого визита | engine | 5 | US-0006-TK-0005, US-0007-TK-0001, US-0007-TK-0002 |
| [EP-0062-US-0008-TK-0002-mode-choice](EP-0062-US-0008-return-assist/EP-0062-US-0008-TK-0002-mode-choice/EP-0062-US-0008-TK-0002-mode-choice.md) | Дать капитану выбор способа повторного захода | client | 4 | US-0008-TK-0001, US-0007-TK-0002 |
| [EP-0062-US-0009-TK-0001-restore-permit](EP-0062-US-0009-resume/EP-0062-US-0009-TK-0001-restore-permit/EP-0062-US-0009-TK-0001-restore-permit.md) | Проверить допуск при загрузке мира | engine | 4 | US-0008-TK-0001, US-0007-TK-0001, US-0008-TK-0002 |
| [EP-0062-US-0009-TK-0002-durable-result](EP-0062-US-0009-resume/EP-0062-US-0009-TK-0002-durable-result/EP-0062-US-0009-TK-0002-durable-result.md) | Повторять запись результата без повторного расчёта | local-client | 2 | US-0009-TK-0001, US-0008-TK-0002 |
| [EP-0062-US-0009-TK-0003-resume-ui](EP-0062-US-0009-resume/EP-0062-US-0009-TK-0003-resume-ui/EP-0062-US-0009-TK-0003-resume-ui.md) | Вернуть пилота в согласованное состояние при продолжении | client | 4 | US-0009-TK-0002, US-0005-TK-0003, US-0007-TK-0002, US-0008-TK-0002 |
| [EP-0062-US-0003-TK-0004-projection-scale](EP-0062-US-0003-translation/EP-0062-US-0003-TK-0004-projection-scale/EP-0062-US-0003-TK-0004-projection-scale.md) | Сравнить проекции на одной дальности | client | 1 | EP-0062-US-0003-TK-0003-translation-hud |
| [EP-0062-US-0006-TK-0006-capture-boundary](EP-0062-US-0006-capture/EP-0062-US-0006-TK-0006-capture-boundary/EP-0062-US-0006-TK-0006-capture-boundary.md) | Зафиксировать включённый радиус на пересечении | motion | 2 | EP-0062-US-0006-TK-0005-commit |
| [EP-0062-US-0009-TK-0004-sight-layout](EP-0062-US-0009-resume/EP-0062-US-0009-TK-0004-sight-layout/EP-0062-US-0009-TK-0004-sight-layout.md) | Вернуть обзор шлюзов после загрузки | client | 4 | EP-0062-US-0009-TK-0003-resume-ui |
| [EP-0062-US-0009-TK-0005-storage-input](EP-0062-US-0009-resume/EP-0062-US-0009-TK-0005-storage-input/EP-0062-US-0009-TK-0005-storage-input.md) | Блокировать управление при записи | client | 3 | EP-0062-US-0009-TK-0004-sight-layout |
| [EP-0062-US-0010-TK-0001-sync](EP-0062-US-0010-documentation/EP-0062-US-0010-TK-0001-sync/EP-0062-US-0010-TK-0001-sync.md) | Документация и реестр | documentation | 24 | US-0001–0009 |

### Рабочие решения для автономного планирования

- **A5.** Для незавершённого захода использовать разрешение в текущей сессии переговоров. Сам диалог скрыт, действует только ввод визира. Текущее чтение снимка и проверка выбора разделены в `src/DeepSpaceSaga.Engine/Dialogue/SimulationEngine.Dialogue.cs:214-241,325-413`. Обновление экрана по ревизии см. `src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DialogueScreen.cs:97-137`.
- **A6.** Клиент ведёт журнал импульсов с монотонным временем, показывает прогноз и передаёт журнал после фиксации. Движок воспроизводит заход до первого контакта и принимает итог самостоятельно. В рабочей схеме нет доверенного клиентского флага победы. До отправки результата после загрузки восстанавливается готовность с прежним разрешением. Путь контрольной записи см. `src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.cs:475-541`.
- **G1–G4.** Для планирования приняты сценарная занятость, повтор без потери корабля, остановка календаря и привязка протокола к первой стоянке на этой станции. Вопросы дальнейшего развития оставлены в backlog. Новых блокирующих вопросов для подготовки тикетов нет.

<details>
<summary>Абсолютные пути карточек в рабочей копии</summary>

```text
D:/DeepSpaceSaga/DSS/DB/Board/EP-0062-aurora-manual-docking/EP-0062-US-0001-port-guidance/EP-0062-US-0001-port-guidance.md
D:/DeepSpaceSaga/DSS/DB/Board/EP-0062-aurora-manual-docking/EP-0062-US-0002-assigned-airlock/EP-0062-US-0002-assigned-airlock.md
D:/DeepSpaceSaga/DSS/DB/Board/EP-0062-aurora-manual-docking/EP-0062-US-0003-translation/EP-0062-US-0003-translation.md
D:/DeepSpaceSaga/DSS/DB/Board/EP-0062-aurora-manual-docking/EP-0062-US-0004-roll-match/EP-0062-US-0004-roll-match.md
D:/DeepSpaceSaga/DSS/DB/Board/EP-0062-aurora-manual-docking/EP-0062-US-0005-flight-guidance/EP-0062-US-0005-flight-guidance.md
D:/DeepSpaceSaga/DSS/DB/Board/EP-0062-aurora-manual-docking/EP-0062-US-0006-capture/EP-0062-US-0006-capture.md
D:/DeepSpaceSaga/DSS/DB/Board/EP-0062-aurora-manual-docking/EP-0062-US-0007-failed-approach/EP-0062-US-0007-failed-approach.md
D:/DeepSpaceSaga/DSS/DB/Board/EP-0062-aurora-manual-docking/EP-0062-US-0008-return-assist/EP-0062-US-0008-return-assist.md
D:/DeepSpaceSaga/DSS/DB/Board/EP-0062-aurora-manual-docking/EP-0062-US-0009-resume/EP-0062-US-0009-resume.md
D:/DeepSpaceSaga/DSS/DB/Board/EP-0062-aurora-manual-docking/EP-0062-US-0001-port-guidance/EP-0062-US-0001-TK-0001-arrival-lines/EP-0062-US-0001-TK-0001-arrival-lines.md
D:/DeepSpaceSaga/DSS/DB/Board/EP-0062-aurora-manual-docking/EP-0062-US-0001-port-guidance/EP-0062-US-0001-TK-0002-map-cue/EP-0062-US-0001-TK-0002-map-cue.md
D:/DeepSpaceSaga/DSS/DB/Board/EP-0062-aurora-manual-docking/EP-0062-US-0002-assigned-airlock/EP-0062-US-0002-TK-0001-permit-contract/EP-0062-US-0002-TK-0001-permit-contract.md
D:/DeepSpaceSaga/DSS/DB/Board/EP-0062-aurora-manual-docking/EP-0062-US-0002-assigned-airlock/EP-0062-US-0002-TK-0002-berth/EP-0062-US-0002-TK-0002-berth.md
D:/DeepSpaceSaga/DSS/DB/Board/EP-0062-aurora-manual-docking/EP-0062-US-0002-assigned-airlock/EP-0062-US-0002-TK-0003-ready-view/EP-0062-US-0002-TK-0003-ready-view.md
D:/DeepSpaceSaga/DSS/DB/Board/EP-0062-aurora-manual-docking/EP-0062-US-0003-translation/EP-0062-US-0003-TK-0001-linear-motion/EP-0062-US-0003-TK-0001-linear-motion.md
D:/DeepSpaceSaga/DSS/DB/Board/EP-0062-aurora-manual-docking/EP-0062-US-0003-translation/EP-0062-US-0003-TK-0002-one-press/EP-0062-US-0003-TK-0002-one-press.md
D:/DeepSpaceSaga/DSS/DB/Board/EP-0062-aurora-manual-docking/EP-0062-US-0003-translation/EP-0062-US-0003-TK-0003-translation-hud/EP-0062-US-0003-TK-0003-translation-hud.md
D:/DeepSpaceSaga/DSS/DB/Board/EP-0062-aurora-manual-docking/EP-0062-US-0004-roll-match/EP-0062-US-0004-TK-0001-relative-roll/EP-0062-US-0004-TK-0001-relative-roll.md
D:/DeepSpaceSaga/DSS/DB/Board/EP-0062-aurora-manual-docking/EP-0062-US-0004-roll-match/EP-0062-US-0004-TK-0002-roll-display/EP-0062-US-0004-TK-0002-roll-display.md
D:/DeepSpaceSaga/DSS/DB/Board/EP-0062-aurora-manual-docking/EP-0062-US-0005-flight-guidance/EP-0062-US-0005-TK-0001-pilot-lexicon/EP-0062-US-0005-TK-0001-pilot-lexicon.md
D:/DeepSpaceSaga/DSS/DB/Board/EP-0062-aurora-manual-docking/EP-0062-US-0005-flight-guidance/EP-0062-US-0005-TK-0002-approach-cues/EP-0062-US-0005-TK-0002-approach-cues.md
D:/DeepSpaceSaga/DSS/DB/Board/EP-0062-aurora-manual-docking/EP-0062-US-0005-flight-guidance/EP-0062-US-0005-TK-0003-live-help/EP-0062-US-0005-TK-0003-live-help.md
D:/DeepSpaceSaga/DSS/DB/Board/EP-0062-aurora-manual-docking/EP-0062-US-0006-capture/EP-0062-US-0006-TK-0001-contact/EP-0062-US-0006-TK-0001-contact.md
D:/DeepSpaceSaga/DSS/DB/Board/EP-0062-aurora-manual-docking/EP-0062-US-0006-capture/EP-0062-US-0006-TK-0002-seal-report/EP-0062-US-0006-TK-0002-seal-report.md
D:/DeepSpaceSaga/DSS/DB/Board/EP-0062-aurora-manual-docking/EP-0062-US-0006-capture/EP-0062-US-0006-TK-0003-chapter-route/EP-0062-US-0006-TK-0003-chapter-route.md
D:/DeepSpaceSaga/DSS/DB/Board/EP-0062-aurora-manual-docking/EP-0062-US-0006-capture/EP-0062-US-0006-TK-0004-alpha-route/EP-0062-US-0006-TK-0004-alpha-route.md
D:/DeepSpaceSaga/DSS/DB/Board/EP-0062-aurora-manual-docking/EP-0062-US-0006-capture/EP-0062-US-0006-TK-0005-commit/EP-0062-US-0006-TK-0005-commit.md
D:/DeepSpaceSaga/DSS/DB/Board/EP-0062-aurora-manual-docking/EP-0062-US-0007-failed-approach/EP-0062-US-0007-TK-0001-reset-permit/EP-0062-US-0007-TK-0001-reset-permit.md
D:/DeepSpaceSaga/DSS/DB/Board/EP-0062-aurora-manual-docking/EP-0062-US-0007-failed-approach/EP-0062-US-0007-TK-0002-impact/EP-0062-US-0007-TK-0002-impact.md
D:/DeepSpaceSaga/DSS/DB/Board/EP-0062-aurora-manual-docking/EP-0062-US-0008-return-assist/EP-0062-US-0008-TK-0001-protocol/EP-0062-US-0008-TK-0001-protocol.md
D:/DeepSpaceSaga/DSS/DB/Board/EP-0062-aurora-manual-docking/EP-0062-US-0008-return-assist/EP-0062-US-0008-TK-0002-mode-choice/EP-0062-US-0008-TK-0002-mode-choice.md
D:/DeepSpaceSaga/DSS/DB/Board/EP-0062-aurora-manual-docking/EP-0062-US-0009-resume/EP-0062-US-0009-TK-0001-restore-permit/EP-0062-US-0009-TK-0001-restore-permit.md
D:/DeepSpaceSaga/DSS/DB/Board/EP-0062-aurora-manual-docking/EP-0062-US-0009-resume/EP-0062-US-0009-TK-0002-durable-result/EP-0062-US-0009-TK-0002-durable-result.md
D:/DeepSpaceSaga/DSS/DB/Board/EP-0062-aurora-manual-docking/EP-0062-US-0009-resume/EP-0062-US-0009-TK-0003-resume-ui/EP-0062-US-0009-TK-0003-resume-ui.md
D:/DeepSpaceSaga/DSS/DB/Board/EP-0062-aurora-manual-docking/EP-0062-US-0003-translation/EP-0062-US-0003-TK-0004-projection-scale/EP-0062-US-0003-TK-0004-projection-scale.md
D:/DeepSpaceSaga/DSS/DB/Board/EP-0062-aurora-manual-docking/EP-0062-US-0006-capture/EP-0062-US-0006-TK-0006-capture-boundary/EP-0062-US-0006-TK-0006-capture-boundary.md
D:/DeepSpaceSaga/DSS/DB/Board/EP-0062-aurora-manual-docking/EP-0062-US-0009-resume/EP-0062-US-0009-TK-0004-sight-layout/EP-0062-US-0009-TK-0004-sight-layout.md
D:/DeepSpaceSaga/DSS/DB/Board/EP-0062-aurora-manual-docking/EP-0062-US-0009-resume/EP-0062-US-0009-TK-0005-storage-input/EP-0062-US-0009-TK-0005-storage-input.md
D:/DeepSpaceSaga/DSS/DB/Board/EP-0062-aurora-manual-docking/EP-0062-US-0010-documentation/EP-0062-US-0010-TK-0001-sync/EP-0062-US-0010-TK-0001-sync.md
```

</details>

## Review log

2026-12-29T17:21:15Z · Зарегистрировано общее утверждение US-0001–US-0009. Исходное сообщение владельца

> утверждаю все истории. сделай для них тикеты. в автономном режиме

2026-12-29T17:28:41Z · Планы и карты тикетов согласованы автоматически в рамках автономного поручения. Одобрение каждой технической детали пользователю не приписывается.

## Epic review log

2026-12-29T17:39:57Z · Получено утверждение эпика и поручение на исполнение.

> Утверждаю эпик. Выполни все тикеты EP-0062 в автономном режиме.

[Реестр исполнения](Tickets.md) · [Обязательная завершающая история](EP-0062-US-0010-documentation/EP-0062-US-0010-documentation.md). Всего 10 историй, 30 тикетов с учётом исправлений и документации. Визирование результата открыто.
