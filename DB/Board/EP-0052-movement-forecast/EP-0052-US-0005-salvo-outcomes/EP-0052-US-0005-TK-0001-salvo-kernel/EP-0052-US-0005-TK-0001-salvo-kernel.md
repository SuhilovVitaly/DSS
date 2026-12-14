---
epic: EP-0052-movement-forecast
story: EP-0052-US-0005-salvo-outcomes
ticket: EP-0052-US-0005-TK-0001-salvo-kernel
title: "Рассчитать три исхода последовательного залпа"
stage: implemented
approval_kind: workflow
layer: motion
depends_on: []
files_touched: 3
serves: [AC-01, AC-02, AC-03, AC-04, AC-05, AC-07]
created: 2026-12-12T20:34:17Z
revision: 1
---

# Рассчитать три исхода последовательного залпа

## Why

[История](../EP-0052-US-0005-salvo-outcomes.md) · Три исхода залпа по дрону. Рассчитать три исхода последовательного залпа.

- AC-01 · Для выбранного активного дрона исходы определяются по остатку корпуса. Порог отключения равен целой части произведения максимального корпуса на долю из правил. Для 55 и 30% порог равен 16, при 17 цель остаётся в строю.
- AC-02 · Три взаимоисключающих исхода вместе дают 100% с учётом округления. При корпусе 40 из 40 остаток 13 означает боеспособность, 12 или 1 отключение, 0 уничтожение при пороге 30%.
- AC-03 · В залпе из двух стрелков второй учитывает остаток брони после первого. В ветви, где цель уже выбыла, второй выстрел по ней не выполняется.
- AC-04 · При изменении цели, отказе от выстрела и уклонении прогноз пересчитывается. Для носителя отсутствует неприменимый исход отключения дрона.
- AC-05 · Контрольный пример без брони и кормового эффекта. При 20 из 40, пороге 12, двух выстрелах с шансом 50% каждый и уроном ровно 10 первый успех отключает цель. В строю остаётся 25%, отключено 75%, уничтожено 0%. При уроне второго 20 вместо 10 получаем 25%, 50%, 25%.
- AC-07 · Смена порядка с разным пробитием меняет распределение согласно оставшейся броне. После включения US-0007/0008/0010 повторить с изменённой точностью и уроном. В каждой ветви использовать состояние непосредственно перед выстрелом.

## Decisions

- 2026-12-12T20:18:40Z · D10 · «Оставить все прежние диапазоны и исключить US-0011.»

## Assumptions

Чистые вычисления получают исходные значения аргументами, без доступа к сессии и без округления промежуточных вероятностей.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| src/DeepSpaceSaga.Motion/TacticalBattle/SalvoDistribution.cs | Новый файл | Переходы состояний и распределение урона |
| src/DeepSpaceSaga.Motion/TacticalBattle/TacticalDamageMath.cs | src/DeepSpaceSaga.Motion/TacticalBattle/TacticalDamageMath.cs:3–14 — Порог отключения и распределение пробития | Общий порог и применение пробития |
| tests/DeepSpaceSaga.Motion.Tests/TacticalBattle/Ep0052Us0005Tk0001Tests.cs | Новый тестовый файл | ThreeStates, QueueOracle |

## Public API after the change

Предлагается SalvoDistribution.Evaluate для начальных Hull, MaxHull, Armor, признака дрона, доли отключения и упорядоченных выстрелов → Active, Disabled, Destroyed, MinLoss, MaxLoss. Выстрел несёт итоговый шанс, пробитие, признак кормы и распределение целых значений урона для текущего остатка.

## Implementation steps

1. Передавать вероятности по парам остатка корпуса и брони, складывая веса одинаковых состояний. Промах и поглощение уже входят в 1 − итоговый шанс. Выбывшую ветвь переносить без повторной атаки.
2. Разделять нулевой корпус и положительный остаток до floor(MaxHull × доля). Для носителя отключение неприменимо. В обычном попадании вызывать Split. Для кормы принять распределение прямого урона с возможностью зависимости от остатка.
3. Считать потери по двум пулам. Не округлять вероятности между выстрелами, исключить ветви нулевого веса.

## Out of scope

Смена базового урона и раскрытие вражеской защиты. Новые режимы начинают влиять на прогноз только вместе с соответствующими историями. Другие слои и файлы не входят в этот тикет.

## Invariants

Шансы дают единицу до округления. Выбывшая ветвь сохраняет вес, дальнейшие атаки по ней исключены. src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalSalvoForecast.cs:8–66 объединяет выбытия. src/DeepSpaceSaga.Motion/TacticalBattle/TacticalDamageMath.cs:3–14 определяет порог и броню.

Прогноз не расходует RNG. Повтор команды не дублирует последствия. DB/Documentation/01-Requirements/EngineRequirements.md:44–51,132–148.

## Tests

Проект DeepSpaceSaga.Motion.Tests. Именованные проверки запланированы.

- Ep0052Us0005Tk0001Tests.ThreeStates — Проверить границы 0, 1, 12, 13 для 40 и 16, 17 для 55. Для носителя два исхода.
- Ep0052Us0005Tk0001Tests.QueueOracle — Полный перебор двух попаданий по 50% при 20/40, урон 10+10 и 10+20 даёт 25/75/0 и 25/50/25. Поменять порядок пробития и проверить броню.

Из корня DSS в отдельной сессии PowerShell. Лимит 300000 мс на дерево каждого процесса с остановкой по таймауту. При ошибке завершить проверку и записать причину.

~~~powershell
$run = "D:/DeepSpaceSaga/artifacts/validation/ep-0052/5.1/$([guid]::NewGuid().ToString('N'))"
New-Item -ItemType Directory -Path $run -Force | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Motion.Tests/DeepSpaceSaga.Motion.Tests.csproj -c Release -m:1 -nr:false --artifacts-path "$run/build"
dotnet format whitespace src/DeepSpaceSaga.Motion/DeepSpaceSaga.Motion.csproj --no-restore --verify-no-changes --include src/DeepSpaceSaga.Motion/TacticalBattle/SalvoDistribution.cs src/DeepSpaceSaga.Motion/TacticalBattle/TacticalDamageMath.cs
dotnet format whitespace tests/DeepSpaceSaga.Motion.Tests/DeepSpaceSaga.Motion.Tests.csproj --no-restore --verify-no-changes --include tests/DeepSpaceSaga.Motion.Tests/TacticalBattle/Ep0052Us0005Tk0001Tests.cs
$dll = "$run/build/bin/DeepSpaceSaga.Motion.Tests/release/DeepSpaceSaga.Motion.Tests.dll"
dotnet test $dll --filter 'FullyQualifiedName=DeepSpaceSaga.Motion.Tests.TacticalBattle.Ep0052Us0005Tk0001Tests.ThreeStates|FullyQualifiedName=DeepSpaceSaga.Motion.Tests.TacticalBattle.Ep0052Us0005Tk0001Tests.QueueOracle' --results-directory "$run" --logger "trx;LogFileName=case-0.trx"
~~~

## Definition of Done

- Выполнены все шаги в пределах 3 файлов таблицы. Выполнены проверки AC-01, AC-02, AC-03, AC-04, AC-05, AC-07 в части этого слоя.
- Полный перебор двух попаданий по 50% при 20/40, урон 10+10 и 10+20 даёт 25/75/0 и 25/50/25. Поменять порядок пробития и проверить броню. Результат воспроизводится именованным тестом.
- Сборка, форматирование и целевые тесты прошли либо исходное падение зафиксировано отдельно. Контракт, инварианты и ограничения проверены по diff.
- Все допущения записаны. Нет скрытых изменений, незакрытых блокирующих вопросов или неподтверждённых заявлений о приёмке.

## Self-containment check

Зависимости — none. Входы, разрешённые изменения, наблюдаемые границы и способ проверки перечислены выше. Новые имена обозначают планируемый контракт.

## Исполнение

Введены SalvoAttack, DamageRoll и SalvoDistribution.Evaluate. Перебор пар остатка не обращается к RNG. Release build, scoped format и diff проверены. На момент публикации тесты NOT RUN до проверки US-0005.

Проверка US-0005 завершена. [Результаты по проектам, исправления и TRX](../../Tickets.md). Виза открыта.
