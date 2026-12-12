---
epic: EP-0052-movement-forecast
story: EP-0052-US-0005-salvo-outcomes
ticket: EP-0052-US-0005-TK-0005-outcome-card
title: "Развести отключение, уничтожение и сохранение боеспособности в карточке"
stage: implemented
approval_kind: workflow
layer: client
depends_on: [EP-0052-US-0005-TK-0001-salvo-kernel, EP-0052-US-0005-TK-0004-load-modifiers]
files_touched: 8
serves: [AC-01, AC-02, AC-03, AC-04, AC-05, AC-06, AC-07]
created: 2026-12-12T20:34:17Z
revision: 1
---

# Развести отключение, уничтожение и сохранение боеспособности в карточке

## Why

[История](../EP-0052-US-0005-salvo-outcomes.md) · Три исхода залпа по дрону. Развести отключение, уничтожение и сохранение боеспособности в карточке.

- AC-01 · Для выбранного активного дрона исходы определяются по остатку корпуса. Порог отключения равен целой части произведения максимального корпуса на долю из правил. Для 55 и 30% порог равен 16, при 17 цель остаётся в строю.
- AC-02 · Три взаимоисключающих исхода вместе дают 100% с учётом округления. При корпусе 40 из 40 остаток 13 означает боеспособность, 12 или 1 отключение, 0 уничтожение при пороге 30%.
- AC-03 · В залпе из двух стрелков второй учитывает остаток брони после первого. В ветви, где цель уже выбыла, второй выстрел по ней не выполняется.
- AC-04 · При изменении цели, отказе от выстрела и уклонении прогноз пересчитывается. Для носителя отсутствует неприменимый исход отключения дрона.
- AC-05 · Контрольный пример без брони и кормового эффекта. При 20 из 40, пороге 12, двух выстрелах с шансом 50% каждый и уроном ровно 10 первый успех отключает цель. В строю остаётся 25%, отключено 75%, уничтожено 0%. При уроне второго 20 вместо 10 получаем 25%, 50%, 25%.
- AC-06 · Подпись явно оговаривает, что назначенные стрелки могут действовать в своих слотах, бой продолжается, скрытая защита врага не включена. Промах и поглощение сохраняют состояние цели. Ни один исход не подглядывается из ленты результатов.
- AC-07 · Смена порядка с разным пробитием меняет распределение согласно оставшейся броне. После включения US-0007/0008/0010 повторить с изменённой точностью и уроном. В каждой ветви использовать состояние непосредственно перед выстрелом.

## Decisions

- 2026-12-12T20:18:40Z · D10 · «Оставить все прежние диапазоны и исключить US-0011.»

## Assumptions

Проверять штатную проекцию экрана на подтверждённой ревизии. Для локальных проверок использовать headless-фикстуру без запуска окна.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalSalvoForecast.cs | src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalSalvoForecast.cs:8–66 — Условная очередь попаданий и состояния брони | Собрать очередь для SalvoDistribution |
| src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/PilotCardFireBlock.Slim.cs | src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/PilotCardFireBlock.Slim.cs:11–23,65–82 — Высота и вывод прогноза компактной карточки | Отдельные исходы, стоимость и условие |
| src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/PilotCardFireBlock.cs | src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/PilotCardFireBlock.cs:18–56 — Выбор и отрисовка блока огня | Поддержать размеры и полный вид |
| src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalBattleFireOrders.cs | src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalBattleFireOrders.cs:10–55,93–119 — Строки, кэш и BuildTargets | Пересчёт при изменениях плана |
| tests/DeepSpaceSaga.Client.Tests/TacticalBattle/Ep0052Us0005Tk0005Tests.cs | Новый тестовый файл | CardOutcomes, PlanInvalidation |
| src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/PilotCardColumn.cs | стр. 1 | Передать прогноз в классическую карточку и проверить новую высоту и отдельную гибель |
| tests/DeepSpaceSaga.Client.Tests/TacticalBattle/FireForecastTests.cs | стр. 1 | Передать прогноз в классическую карточку и проверить новую высоту и отдельную гибель |
| tests/DeepSpaceSaga.Client.Tests/TacticalBattle/PilotCardFireBlockTests.cs | стр. 1 | Передать прогноз в классическую карточку и проверить новую высоту и отдельную гибель |

Расширение по §3. Передать прогноз в классическую карточку и проверить новую высоту и отдельную гибель.

## Public API after the change

No API change. Внутренний результат сохраняет прежнюю сумму выбытия для совместимости и добавляет три отдельные вероятности.

## Implementation steps

1. В Fire взять только выбранную активную цель и назначенных на неё стрелков по FireQueue.Index. Пропустить отказавшихся, уклоняющихся и недоступных. Не читать FireSteps. До активации D5 воспроизводить старый вес мгновенного уничтожения ровно один раз.
2. Показать три взаимоисключающих исхода, для носителя два. Сохранить диапазон потерь. Округлить только при показе, дополнив наибольшие дробные остатки до 100%. Указать условие доступности стрелков и отсутствие скрытой защиты.
3. Снять прогноз при отсутствии назначения. Инвалидировать при смене ревизии, цели, защиты и режима. Уместить подписи в выбранной карточке.

## Out of scope

Смена базового урона и раскрытие вражеской защиты. Новые режимы начинают влиять на прогноз только вместе с соответствующими историями. Другие слои и файлы не входят в этот тикет.

## Invariants

Шансы дают единицу до округления. Выбывшая ветвь сохраняет вес, дальнейшие атаки по ней исключены. src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalSalvoForecast.cs:8–66 объединяет выбытия. src/DeepSpaceSaga.Motion/TacticalBattle/TacticalDamageMath.cs:3–14 определяет порог и броню.

Прогноз не расходует RNG. Повтор команды не дублирует последствия. DB/Documentation/01-Requirements/EngineRequirements.md:44–51,132–148.

## Tests

Проект DeepSpaceSaga.Client.Tests. Именованные проверки запланированы.

- Ep0052Us0005Tk0005Tests.CardOutcomes — Сверить границы корпуса, броню, две очереди из AC и сумму подписей 100%. Проверить оба вида карточки и носитель.
- Ep0052Us0005Tk0005Tests.PlanInvalidation — Сменить цель, снять стрелка, включить уклонение, подменить будущую ленту. Сверить вывод и отсутствие чтения скрытых приказов.

Из корня DSS в отдельной сессии PowerShell. Лимит 300000 мс на дерево каждого процесса с остановкой по таймауту. При ошибке завершить проверку и записать причину.

~~~powershell
$run = "D:/DeepSpaceSaga/artifacts/validation/ep-0052/5.5/$([guid]::NewGuid().ToString('N'))"
New-Item -ItemType Directory -Path $run -Force | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -c Release -m:1 -nr:false --artifacts-path "$run/build"
dotnet format whitespace src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj --no-restore --verify-no-changes --include src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalSalvoForecast.cs src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/PilotCardFireBlock.Slim.cs src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/PilotCardFireBlock.cs src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalBattleFireOrders.cs
dotnet format whitespace tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --no-restore --verify-no-changes --include tests/DeepSpaceSaga.Client.Tests/TacticalBattle/Ep0052Us0005Tk0005Tests.cs
$dll = "$run/build/bin/DeepSpaceSaga.Client.Tests/release/DeepSpaceSaga.Client.Tests.dll"
dotnet test $dll --filter 'FullyQualifiedName=DeepSpaceSaga.Client.Tests.TacticalBattle.Ep0052Us0005Tk0005Tests.CardOutcomes|FullyQualifiedName=DeepSpaceSaga.Client.Tests.TacticalBattle.Ep0052Us0005Tk0005Tests.PlanInvalidation' --results-directory "$run" --logger "trx;LogFileName=case-0.trx"
~~~

## Definition of Done

- Выполнены все шаги в пределах 5 файлов таблицы. Выполнены проверки AC-01, AC-02, AC-03, AC-04, AC-05, AC-06, AC-07 в части этого слоя.
- Сменить цель, снять стрелка, включить уклонение, подменить будущую ленту. Сверить вывод и отсутствие чтения скрытых приказов. Результат воспроизводится именованным тестом.
- Сборка, форматирование и целевые тесты прошли либо исходное падение зафиксировано отдельно. Контракт, инварианты и ограничения проверены по diff.
- Все допущения записаны. Нет скрытых изменений, незакрытых блокирующих вопросов или неподтверждённых заявлений о приёмке.

## Self-containment check

Зависимости — [EP-0052-US-0005-TK-0001-salvo-kernel](../EP-0052-US-0005-TK-0001-salvo-kernel/EP-0052-US-0005-TK-0001-salvo-kernel.md), [EP-0052-US-0005-TK-0004-load-modifiers](../EP-0052-US-0005-TK-0004-load-modifiers/EP-0052-US-0005-TK-0004-load-modifiers.md). Входы, разрешённые изменения, наблюдаемые границы и способ проверки перечислены выше. Новые имена обозначают планируемый контракт.

## Исполнение

Карточки показывают округлённые исходы с остатком по наибольшей дроби. Старый суммарный DisableChance сохранён, до US-0010 применяется прежняя модель кормы. Release build, scoped format и diff проверены. На момент публикации тесты NOT RUN до проверки US-0005.

Проверка US-0005 завершена. [Результаты по проектам, исправления и TRX](../../Tickets.md). Виза открыта.
