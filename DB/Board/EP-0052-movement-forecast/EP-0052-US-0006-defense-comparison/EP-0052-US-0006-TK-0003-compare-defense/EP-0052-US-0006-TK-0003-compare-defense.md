---
epic: EP-0052-movement-forecast
story: EP-0052-US-0006-defense-comparison
ticket: EP-0052-US-0006-TK-0003-compare-defense
title: "Сравнить риски для пилота без переключения приказов"
stage: implemented
approval_kind: workflow
layer: client
depends_on: [EP-0052-US-0005-TK-0005-outcome-card, EP-0052-US-0006-TK-0002-incoming-values]
files_touched: 7
serves: [AC-01, AC-02, AC-03, AC-04, AC-05, AC-06, AC-07]
created: 2026-12-12T20:34:17Z
revision: 1
---

# Сравнить риски для пилота без переключения приказов

## Why

[История](../EP-0052-US-0006-defense-comparison.md) · Сравнение риска при выборе защиты. Сравнить риски для пилота без переключения приказов.

- AC-01 · Для одной и двух входящих угроз показаны итоговые риски по каждому варианту с учётом очереди, брони, направления и теплового поглощения. При отсутствии возможных атак нет ложного риска.
- AC-02 · Ловушка влияет на первый фактический выстрел. Если первый стрелок пропустил очередь, эффект переходит к следующему. Заряд при подтверждении расходуется и при отсутствии выстрелов.
- AC-03 · Уклонение влияет на все атаки, исключает собственный огонь и ловушку. При сознании 9 и 10 различается доступность, при нуле зарядов видна причина недоступности ловушки.
- AC-04 · Если первый выстрел поглощён или промахнулся, эффект ловушки уже израсходован. Если первый стрелок выбыл или его оружие заклинило до слота, пересчитать эффект для следующего, даже если в первоначальном списке для него нет готовой оценки.
- AC-05 · При исходных 60% до поглощения и поглощении 20% сравнить первый выстрел без защиты (48%), с ловушкой (32%) и при уклонении (32%). На втором выстреле при тех же условиях ловушка даёт уже 48%, уклонение сохраняет 32%. При отсутствии модуля не предлагать пуск.
- AC-06 · Показать отдельно отключение и уничтожение, общий риск равен их сумме. Уклонение требует и расходует 10 сознания при подтверждении даже при последующем выбытии. Для возвращающегося дрона сравнение не предлагает огонь.
- AC-07 · Сравнение не меняет приказ и не списывает ресурсы. Возможные вражеские атаки отмечены как условие расчёта.

## Decisions

Отдельных решений по тикету нет. Основание — [выбранный объём эпика](../../Documentation.md).

## Assumptions

Проверять штатную проекцию экрана на подтверждённой ревизии. Для локальных проверок использовать headless-фикстуру без запуска окна.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/DefenseComparison.cs | Новый файл | Сценарии угроз с выбытием и с пропуском |
| src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalSalvoForecast.cs | src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalSalvoForecast.cs:8–66 — Условная очередь попаданий и состояния брони | Общая сборка входящего и исходящего распределения |
| src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/PilotCardFireBlock.Slim.cs | src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/PilotCardFireBlock.Slim.cs:11–23,65–82 — Высота и вывод прогноза компактной карточки | Строки риска, доступности и цены |
| src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/PilotCardFireBlock.cs | src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/PilotCardFireBlock.cs:18–56 — Выбор и отрисовка блока огня | Размеры, полная и компактная карточки |
| tests/DeepSpaceSaga.Client.Tests/TacticalBattle/Ep0052Us0006Tk0003Tests.cs | Новый тестовый файл | FirstActual, DefenseCost |
| src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/PilotCardColumn.cs | стр. 1 | Измерять расширенную панель по строкам защиты и проверить прежние границы кнопок |
| tests/DeepSpaceSaga.Client.Tests/TacticalBattle/PilotCardFireBlockTests.cs | стр. 1 | Измерять расширенную панель по строкам защиты и проверить прежние границы кнопок |

Расширение по §3. Измерять расширенную панель по строкам защиты и проверить прежние границы кнопок.

## Public API after the change

No API change. Три варианта защиты по одному набору Incoming выбранного дрона, отдельно отключение, уничтожение и их сумма.

## Implementation steps

1. Разобрать угрозы по очереди. Для обычного режима использовать Chance, для уклонения ChanceIfEvading, для ловушки ChanceAsFirstWithDecoy только у первого фактического. После пропущенного слота сдвинуть эффект, после промаха и поглощения не сдвигать.
2. Выполнить общий расчёт залпа для каждого варианта. Отдельно показать условный сценарий пропуска без присваивания ему частоты. Не удваивать поглощение или учитывать встречный огонь как известное событие.
3. Вывести цену и запреты по зарядам и сознанию. Различать отсутствие атак и неизвестную оценку. Не менять выбор, не тратить ресурсы.

## Out of scope

Автовыбор защиты, угадывание реального приказа ИИ и пересмотр стоимости уклонения. Другие слои и файлы не входят в этот тикет.

## Invariants

Пропуск сохраняет эффект. Промах и поглощение расходуют его. Заряд списывается при принятии пуска. src/DeepSpaceSaga.Engine/TacticalBattle/TacticalBattleSnapshotBuilder.cs:107–133 публикует эффект ловушки для первой строки. В src/DeepSpaceSaga.Engine/TacticalBattle/TacticalBattleSalvo.cs:153–186 его снимает фактический выстрел.

Прогноз не расходует RNG. Повтор команды не дублирует последствия. DB/Documentation/01-Requirements/EngineRequirements.md:44–51,132–148.

## Tests

Проект DeepSpaceSaga.Client.Tests. Именованные проверки запланированы.

- Ep0052Us0006Tk0003Tests.FirstActual — Сравнить одного и двух стрелков, поглощение, пропуск, промах и досрочное отключение. Для второго обычный шанс 48%, с уклонением 32%.
- Ep0052Us0006Tk0003Tests.DefenseCost — Проверить 9/10 сознания, ноль зарядов, отсутствие угроз и неизменность BuildTargets, подсказки о расходе при фиксации.

Из корня DSS в отдельной сессии PowerShell. Лимит 300000 мс на дерево каждого процесса с остановкой по таймауту. При ошибке завершить проверку и записать причину.

~~~powershell
$run = "D:/DeepSpaceSaga/artifacts/validation/ep-0052/6.3/$([guid]::NewGuid().ToString('N'))"
New-Item -ItemType Directory -Path $run -Force | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -c Release -m:1 -nr:false --artifacts-path "$run/build"
dotnet format whitespace src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj --no-restore --verify-no-changes --include src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/DefenseComparison.cs src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalSalvoForecast.cs src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/PilotCardFireBlock.Slim.cs src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/PilotCardFireBlock.cs
dotnet format whitespace tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --no-restore --verify-no-changes --include tests/DeepSpaceSaga.Client.Tests/TacticalBattle/Ep0052Us0006Tk0003Tests.cs
$dll = "$run/build/bin/DeepSpaceSaga.Client.Tests/release/DeepSpaceSaga.Client.Tests.dll"
dotnet test $dll --filter 'FullyQualifiedName=DeepSpaceSaga.Client.Tests.TacticalBattle.Ep0052Us0006Tk0003Tests.FirstActual|FullyQualifiedName=DeepSpaceSaga.Client.Tests.TacticalBattle.Ep0052Us0006Tk0003Tests.DefenseCost' --results-directory "$run" --logger "trx;LogFileName=case-0.trx"
~~~

## Definition of Done

- Выполнены все шаги в пределах 5 файлов таблицы. Выполнены проверки AC-01, AC-02, AC-03, AC-04, AC-05, AC-06, AC-07 в части этого слоя.
- Проверить 9/10 сознания, ноль зарядов, отсутствие угроз и неизменность BuildTargets, подсказки о расходе при фиксации. Результат воспроизводится именованным тестом.
- Сборка, форматирование и целевые тесты прошли либо исходное падение зафиксировано отдельно. Контракт, инварианты и ограничения проверены по diff.
- Все допущения записаны. Нет скрытых изменений, незакрытых блокирующих вопросов или неподтверждённых заявлений о приёмке.

## Self-containment check

Зависимости — [EP-0052-US-0005-TK-0005-outcome-card](../../EP-0052-US-0005-salvo-outcomes/EP-0052-US-0005-TK-0005-outcome-card/EP-0052-US-0005-TK-0005-outcome-card.md), [EP-0052-US-0006-TK-0002-incoming-values](../EP-0052-US-0006-TK-0002-incoming-values/EP-0052-US-0006-TK-0002-incoming-values.md). Входы, разрешённые изменения, наблюдаемые границы и способ проверки перечислены выше. Новые имена обозначают планируемый контракт.

## Исполнение

Условные строки Incoming идут по инициативе. Пропуск отдельно от промаха. Расчёт по состояниям брони и корпуса не меняет BuildTargets. Release build, scoped format и diff проверены. На момент публикации тесты NOT RUN до проверки US-0006.

Проверка US-0006 завершена. [Результаты по проектам, исправления и TRX](../../Tickets.md). Виза открыта.
