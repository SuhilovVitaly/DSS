---
epic: EP-0053-aurora-chapter-one
story: EP-0053-US-0009-flight
ticket: EP-0053-US-0009-TK-0003-settings
title: "Настроить геометрию и расход"
stage: implemented
approval_kind: workflow
layer: content-data
depends_on: [EP-0053-US-0009-TK-0002-supplies]
files_touched: 6
serves: [AC-3]
created: 2026-12-14T10:27:42Z
revision: 2
---

# Настроить геометрию и расход

## Why

[Учебный перелёт на три дня](../EP-0053-US-0009-flight.md). Лейтенант выбирает сигнал станции и учится менять скорость времени. Прямой полёт на максимуме проходит спокойно и приводит к границе зоны стыковки.

## Decisions

D4 · «Планеты и малые планеты. Они сразу будут отображаться на карте.»

D5 · «Думаю сам полет на максимальной скорости должен занять 30-40 секунд и пройти без проишествий.»

## Assumptions

A1. Скорость времени и тяга двигателя различаются. Отклонение от курса меняет остаток и время. См. [договорённости по реализации](../../Documentation.md#условия-реализации).

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/scenario.json` | Вводится в US-0004-TK-0002 | Настроить геометрию и расход |
| `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/ScenarioContent.json` | Вводится в US-0004-TK-0002 | Объявить только ресурсы и привязки текущего этапа v2 |
| `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Story/opening.json` | Вводится в US-0004-TK-0005 | Настроить геометрию и расход |
| `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Images/shuttle.png` | Новый файл по плану | Подготовить кадр и проверить отображение в границах сцены |
| `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Dialogues/shuttle.json` | Существующий файл | Привязать фон новой кабины ко всем четырём кадрам. |
| `tests/DeepSpaceSaga.Client.Tests/Aurora/Ep0053Us0009Tk0003Tests.cs` | Новый файл по плану | Проверить AC-3 через SettingsAcceptance |

## Public API after the change

Пакет aurora v2. scenario.json, ScenarioContent.json, Story/opening.json, Images/shuttle.png. Ссылки и словари проверяет загрузчик пакета.

## Implementation steps

1. Задать согласованные стартовые координаты, запас, фон кабины и переход к свободному курсу после Ш4.
2. Исключить случайные встречи до порта.
3. Проверить версию 2, координаты A12, ресурсы и нулевой баланс В после эвакуации. Задать 0 за стыковку в профиле A11. Сохранить обычное согласие на стыковку. Заменить промежуточный фон Ш1–Ш4.

## Out of scope

A1. Скорость времени и тяга двигателя различаются. Отклонение от курса меняет остаток и время. Границы записи определяет таблица Code context.

## Invariants

Миром владеет Engine, UI читает подтверждённое состояние. Сбой и повтор не дублируют событие, новый пакет проверяется до подмены сессии. См. DB/Documentation/01-Requirements/EngineRequirements.md:13, :44, :156.

## Tests

**AC-3** После потери корабля у В 0 токенов, 125 кг топлива и нет торгового груза. При прямом перелёте без происшествий на границе остаётся 38,6 кг и 9 человеко-дней.

Проект `tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj`. Добавить одиночный тест `SettingsAcceptance` для AC-3. Выполнить после истории в [подготовленном окружении с лимитом 300000 мс](../../Documentation.md#проверки-при-исполнении).

~~~powershell
Invoke-AuroraCheck tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj DeepSpaceSaga.Client.Tests.Ep0053Us0009Tk0003Tests.SettingsAcceptance 'tests/DeepSpaceSaga.Client.Tests/Aurora/Ep0053Us0009Tk0003Tests.cs'
~~~

## Definition of Done

- Выполнены все шаги в пределах Code context и соблюдены инварианты.
- Подтверждён AC-3. После потери корабля у В 0 токенов, 125 кг топлива и нет торгового груза. При прямом перелёте без происшествий на границе остаётся 38,6 кг и 9 человеко-дней.
- Проверки функциональности, сборки и формата выполнены на версии истории. Отдельно указать исходные сбои и проверки оператора.
- Фактический результат и оставшиеся ограничения записаны в Board.

## Self-containment check

Условия и контрольные значения — [в эпике](../../Documentation.md#условия-реализации). Порядок указан в [карте истории](../EP-0053-US-0009-flight.md#approved-ticket-map). Результат проверяется по AC-3.

## Уточнение перед реализацией

Привязать фон новой кабины ко всем четырём кадрам.

## Исполнение

Подключена оригинальная кабина для Ш1–Ш4. Проверены координаты, профиль шаттла и нулевой сбор. Сценарий и граф уже задавали старт и выход в полёт.

Сборка Debug прошла. Формат C# проверен. Проверка истории US-0009 пройдена на a183ce1058e543c98788c14e0f9cb2988b209032. Игра не запускалась.
