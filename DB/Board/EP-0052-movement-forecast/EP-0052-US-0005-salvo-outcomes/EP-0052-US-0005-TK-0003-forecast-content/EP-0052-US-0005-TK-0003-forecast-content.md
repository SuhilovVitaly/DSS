---
epic: EP-0052-movement-forecast
story: EP-0052-US-0005-salvo-outcomes
ticket: EP-0052-US-0005-TK-0003-forecast-content
title: "Задать параметры прогнозов и подписи исходов и команд"
stage: implemented
approval_kind: workflow
layer: content-data
depends_on: [EP-0052-US-0005-TK-0002-forecast-rules]
files_touched: 4
serves: [AC-01, AC-02, AC-04, AC-06, AC-07]
created: 2026-12-12T20:34:17Z
revision: 1
---

# Задать параметры прогнозов и подписи исходов и команд

## Why

[История](../EP-0052-US-0005-salvo-outcomes.md) · Три исхода залпа по дрону. Задать параметры прогнозов и подписи исходов и команд.

- AC-01 · Для выбранного активного дрона исходы определяются по остатку корпуса. Порог отключения равен целой части произведения максимального корпуса на долю из правил. Для 55 и 30% порог равен 16, при 17 цель остаётся в строю.
- AC-02 · Три взаимоисключающих исхода вместе дают 100% с учётом округления. При корпусе 40 из 40 остаток 13 означает боеспособность, 12 или 1 отключение, 0 уничтожение при пороге 30%.
- AC-04 · При изменении цели, отказе от выстрела и уклонении прогноз пересчитывается. Для носителя отсутствует неприменимый исход отключения дрона.
- AC-06 · Подпись явно оговаривает, что назначенные стрелки могут действовать в своих слотах, бой продолжается, скрытая защита врага не включена. Промах и поглощение сохраняют состояние цели. Ни один исход не подглядывается из ленты результатов.
- AC-07 · Смена порядка с разным пробитием меняет распределение согласно оставшейся броне. После включения US-0007/0008/0010 повторить с изменённой точностью и уроном. В каждой ветви использовать состояние непосредственно перед выстрелом.

## Decisions

- 2026-12-12T20:18:40Z · D6 · По условиям прицела и сопровождения выше — «Принять, но применять только больший бонус, до +20 п.п.»
- 2026-12-12T20:18:40Z · D7 · По условиям возврата выше — «После залпа, до посадки доступны только защитные действия. Остальное как предложено.»
- 2026-12-12T20:18:40Z · D10 · «Оставить все прежние диапазоны и исключить US-0011.»

## Assumptions

Файл рядом с каталогом TacticalBattle сохраняет экспортируемый набор V4. Проверки его точного состава находятся в tests/DeepSpaceSaga.Engine.Tests/TacticalBattle/ContentSyncTests.cs:22–48,100–101. Копирование JSON задано в src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj:310–313.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| src/DeepSpaceSaga.Client/Data/TacticalForecast.json | Новый файл | Новый соседний файл параметров тактического боя |
| src/DeepSpaceSaga.Client/Data/Locale/Russian.json | src/DeepSpaceSaga.Client/Data/Locale/Russian.json:182,241 — Русские тексты тактического боя | Названия исходов и защиты |
| src/DeepSpaceSaga.Client/Data/Locale/English.json | src/DeepSpaceSaga.Client/Data/Locale/English.json:182,241 — Английские тексты тактического боя | Названия исходов и защиты |
| tests/DeepSpaceSaga.Client.Tests/TacticalBattle/Ep0052Us0005Tk0003Tests.cs | Новый тестовый файл | ForecastValues, OutcomeLabels, CommandLocales, CommandReasons |

## Public API after the change

Новый Data/TacticalForecast.json, плоский объект camelCase по TacticalModifierRules. Строки TacticalBattle.Outcomes.* в RU и EN. Ключи TacticalBattle.Command.* для прицела, сопровождения и возврата.

## Implementation steps

1. Задать rearKillWeight 1.25, rearDisableWeight 1.60, aimSpeedFraction 0.5, aimTurn 15, aimBonus 15, aimDamageFactor 0.75, trackTurn 30, trackStep 10, trackCap 20, recoveryRadius 30. Не изменять диапазоны в Modules/Weapons.
2. Задать ключи Active, Disabled, Destroyed, Conditional, NoHiddenDefense, Defense, Risk, FirstActual, Skipped, RearWeighted, NoThreat и форматы стоимости для US-0005/0006/0010. Сохранить старые строки для истории.
3. Проверить доступность нового файла в выходном Data и одинаковую размерность значений в обоих языках.
4. Добавить Aim, Normal, SpeedLimit, TurnLimit, Bonus, Damage, Track, Tracking, Lost, BreakTurn, NoContact, Return, CancelReturn, OnBoard, DefenseOnly, LastDrone, OriginLost, TooFar, Arriving.
5. Не закреплять числа баланса в строках. Передавать пороги, имя, причину и изменение урона параметрами. Обеспечить компактные подписи и явное предупреждение о поражении.
6. Названия остальных команд нужны следующим историям. Они не вводят новых команд в текущую фазу.

## Out of scope

Смена базового урона и раскрытие вражеской защиты. Новые режимы начинают влиять на прогноз только вместе с соответствующими историями. Другие слои и файлы не входят в этот тикет.

## Invariants

Шансы дают единицу до округления. Выбывшая ветвь сохраняет вес, дальнейшие атаки по ней исключены. src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalSalvoForecast.cs:8–66 объединяет выбытия. src/DeepSpaceSaga.Motion/TacticalBattle/TacticalDamageMath.cs:3–14 определяет порог и броню.

Прогноз не расходует RNG. Повтор команды не дублирует последствия. DB/Documentation/01-Requirements/EngineRequirements.md:44–51,132–148.

## Tests

Проект DeepSpaceSaga.Client.Tests. Именованные проверки запланированы.

- Ep0052Us0005Tk0003Tests.ForecastValues — Проверить точный набор полей, положительные множители, диапазоны, присутствие в сборке и неизменные базовые диапазоны всех пяти моделей.
- Ep0052Us0005Tk0003Tests.OutcomeLabels — Проверить локализованные форматы, отдельное отключение и отсутствие обещания пленения.
- Ep0052Us0005Tk0003Tests.CommandLocales — Проверить паритет ключей, подстановок и отдельные подписи обычного и прицельного режимов.
- Ep0052Us0005Tk0003Tests.CommandReasons — Проверить видимые непустые причины отказа, недоступный манёвр, потерю контакта и последний возврат.

Из корня DSS в отдельной сессии PowerShell. Лимит 300000 мс на дерево каждого процесса с остановкой по таймауту. При ошибке завершить проверку и записать причину.

~~~powershell
$run = "D:/DeepSpaceSaga/artifacts/validation/ep-0052/5.3/$([guid]::NewGuid().ToString('N'))"
New-Item -ItemType Directory -Path $run -Force | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -c Release -m:1 -nr:false --artifacts-path "$run/build"
dotnet format whitespace tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --no-restore --verify-no-changes --include tests/DeepSpaceSaga.Client.Tests/TacticalBattle/Ep0052Us0005Tk0003Tests.cs
$dll = "$run/build/bin/DeepSpaceSaga.Client.Tests/release/DeepSpaceSaga.Client.Tests.dll"
dotnet test $dll --filter 'FullyQualifiedName=DeepSpaceSaga.Client.Tests.TacticalBattle.Ep0052Us0005Tk0003Tests.ForecastValues|FullyQualifiedName=DeepSpaceSaga.Client.Tests.TacticalBattle.Ep0052Us0005Tk0003Tests.OutcomeLabels|FullyQualifiedName=DeepSpaceSaga.Client.Tests.TacticalBattle.Ep0052Us0005Tk0003Tests.CommandLocales|FullyQualifiedName=DeepSpaceSaga.Client.Tests.TacticalBattle.Ep0052Us0005Tk0003Tests.CommandReasons' --results-directory "$run" --logger "trx;LogFileName=case-0.trx"
~~~

## Definition of Done

- Выполнены все шаги в пределах 4 файлов таблицы. Выполнены проверки AC-01, AC-02, AC-04, AC-06, AC-07 в части этого слоя.
- Проверить видимые непустые причины отказа, недоступный манёвр, потерю контакта и последний возврат. Результат воспроизводится именованным тестом.
- Сборка, форматирование и целевые тесты прошли либо исходное падение зафиксировано отдельно. Контракт, инварианты и ограничения проверены по diff.
- Все допущения записаны. Нет скрытых изменений, незакрытых блокирующих вопросов или неподтверждённых заявлений о приёмке.

## Self-containment check

Зависимости — [EP-0052-US-0005-TK-0002-forecast-rules](../EP-0052-US-0005-TK-0002-forecast-rules/EP-0052-US-0005-TK-0002-forecast-rules.md). Входы, разрешённые изменения, наблюдаемые границы и способ проверки перечислены выше. Новые имена обозначают планируемый контракт.

## Исполнение

Добавлены Data/TacticalForecast.json и RU/EN форматы, каталог оружия не менялся. Release build, scoped format и diff проверены. На момент публикации тесты NOT RUN до проверки US-0005.

Проверка US-0005 завершена. [Результаты по проектам, исправления и TRX](../../Tickets.md). Виза открыта.
