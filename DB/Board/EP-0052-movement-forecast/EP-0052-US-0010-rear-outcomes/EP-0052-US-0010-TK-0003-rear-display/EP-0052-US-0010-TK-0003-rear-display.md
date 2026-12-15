---
epic: EP-0052-movement-forecast
story: EP-0052-US-0010-rear-outcomes
ticket: EP-0052-US-0010-TK-0003-rear-display
title: "Синхронизировать оценку кормы, карточку и повтор"
stage: implemented
approval_kind: workflow
layer: client
depends_on: [EP-0052-US-0010-TK-0002-resolve-rear, EP-0052-US-0009-TK-0005-on-board]
files_touched: 7
serves: [AC-01, AC-02, AC-03, AC-04, AC-05, AC-06, AC-07]
created: 2026-12-12T20:34:17Z
revision: 1
---

# Синхронизировать оценку кормы, карточку и повтор

## Why

[История](../EP-0052-US-0010-rear-outcomes.md) · Распределение исходов попадания в корму. Синхронизировать оценку кормы, карточку и повтор.

- AC-01 · При базовых 20% уничтожения и 30% отключения итог составляет соответственно 25%, 48% и 27% сохранения боеспособности.
- AC-02 · При базовых 40% и 40% получаются веса 50 и 64. После деления обоих весов на их сумму результат равен 43,86%, 56,14% и 0%. Округление только при отображении.
- AC-03 · Проверить нулевые вероятности, сумму ровно 100% после умножения, полностью определённый исход и переход через границу кормового сектора. Коэффициенты не меняют шанс попадания, промах или поглощение.
- AC-04 · «Копьё I», обычный выстрел, целый лёгкий дрон 55/55. Порог 16. Урон 40–54 отключает, 55–60 уничтожает. После взвешивания уничтожение 7,5 / 31,5 ≈ 23,81%, отключение 24 / 31,5 ≈ 76,19%. При 60% итогового шанса попасть для всего выстрела получаем 14,29%, 45,71%, 40%. Броня неизменна.
- AC-05 · Проверить попадание в корму при K = D = 0, в том числе с системным повреждением у оставшегося в строю дрона. При любом уроне, гарантирующем уничтожение, итог K′ = 1. Носитель не получает эффектов кормы дрона.
- AC-06 · В карточке, деталях выстрела, журнале, статистике и повторе нет старой независимой вероятности мгновенной гибели. Реальное уничтожение с кормы учтено ровно один раз. Одинаковый подтверждённый залп воспроизводим, просмотр распределения не меняет последовательность случайных чисел.
- AC-07 · Одинаковая ситуация даёт одинаковое распределение для обеих сторон. При повторной атаке используются оставшиеся броня и корпус. Прогноз и результаты серий согласуются, один дрон не учитывается дважды.

## Decisions

- 2026-12-12T20:04:48Z · D2 · «Умножить обычные вероятности исходов на 1,25 и 1,60»
- 2026-12-12T20:05:39Z · D3 · «Сохранить пропорцию, в примере 43,86% и 56,14%»
- 2026-12-12T20:18:40Z · D5 · «Убрать отдельный бросок. Считать от урона прямо по корпусу, сохранить обход брони и щитов. Больше отключённых дронов.»
- 2026-12-12T20:18:40Z · D10 · «Оставить все прежние диапазоны и исключить US-0011.»
- 2026-12-12T20:18:40Z · D11 · «Только игроку дать прицел, сопровождение и возврат. Тактику ИИ сохранить, новое правило кормы действует для обеих сторон. Рекомендую для первого выпуска.»

## Assumptions

Проверять штатную проекцию экрана на подтверждённой ревизии. Для локальных проверок использовать headless-фикстуру без запуска окна.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalSalvoForecast.cs | src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalSalvoForecast.cs:8–66 — Условная очередь попаданий и состояния брони | Общий выбор распределения для исходящих и входящих |
| src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalBattleFirePanel.cs | src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalBattleFirePanel.cs:176 — Подпись фиксированной кормовой вероятности | Заменить показ фиксированной вероятности |
| src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/BattleLogFormatter.cs | src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/BattleLogFormatter.cs:31–36 — Формат результатов и кормового события | Различать старые записи и реальные уничтожения |
| src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalBattleResults.cs | src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalBattleResults.cs:94–120 — Проекция результатов во времени | Воспроизводить принятые шаги без повторного розыгрыша |
| tests/DeepSpaceSaga.Client.Tests/TacticalBattle/Ep0052Us0010Tk0003Tests.cs | Новый тестовый файл | SpearCard, ReplayAndLegacy |
| src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/DefenseComparison.cs | стр. 1 | Одна модель для входящего и исходящего риска. Для журнала брать применённую потерю с учётом остатка |
| src/DeepSpaceSaga.Engine/TacticalBattle/TacticalBattleSession.cs | стр. 1 | Одна модель для входящего и исходящего риска. Для журнала брать применённую потерю с учётом остатка |

Расширение по §3. Одна модель для входящего и исходящего риска. Для журнала брать применённую потерю с учётом остатка.

## Public API after the change

No API change.

## Implementation steps

1. При RearWeighted использовать RearDistribution для каждой ветви входящего и исходящего прогноза, не домножать на прежний RearKillChance. Удалить обещание фиксированной вероятности в подсказке.
2. Различить шансы условного попадания и исходы всего выстрела. У носителя не рисовать кормовые эффекты. Отразить только подтверждённые результаты текущего шага.
3. Сравнить журнал, подпись и повтор с полученной потерей корпуса. Сохранить чтение старой записи без флага.

## Out of scope

Изменение дальности, точности, порогов систем, базовых диапазонов и правил носителей. Другие слои и файлы не входят в этот тикет.

## Invariants

Один выбор урона после попадания. Веса 1,25 и 1,60 относятся к разным исходам, при переполнении нормируются вместе. src/DeepSpaceSaga.Engine/TacticalBattle/TacticalBattleSalvo.cs:177–241 содержит отдельный бросок кормового уничтожения. tests/DeepSpaceSaga.Engine.Tests/TacticalBattle/SalvoTests.cs:120–133 проверяет его эффект.

Прогноз не расходует RNG. Повтор команды не дублирует последствия. DB/Documentation/01-Requirements/EngineRequirements.md:44–51,132–148.

## Tests

Проект DeepSpaceSaga.Client.Tests. Именованные проверки запланированы.

- Ep0052Us0010Tk0003Tests.SpearCard — Для 60% попадания получить 14,29% уничтожения, 45,71% отключения и 40% сохранения боеспособности. Проверить второй выстрел, обе стороны и носитель.
- Ep0052Us0010Tk0003Tests.ReplayAndLegacy — Обойти анимацию дважды, сравнить итог и старый журнал, убедиться в отсутствии прежнего процента у новой цели.

Из корня DSS в отдельной сессии PowerShell. Лимит 300000 мс на дерево каждого процесса с остановкой по таймауту. При ошибке завершить проверку и записать причину.

~~~powershell
$run = "D:/DeepSpaceSaga/artifacts/validation/ep-0052/10.3/$([guid]::NewGuid().ToString('N'))"
New-Item -ItemType Directory -Path $run -Force | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -c Release -m:1 -nr:false --artifacts-path "$run/build"
dotnet format whitespace src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj --no-restore --verify-no-changes --include src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalSalvoForecast.cs src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalBattleFirePanel.cs src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/BattleLogFormatter.cs src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalBattleResults.cs
dotnet format whitespace tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --no-restore --verify-no-changes --include tests/DeepSpaceSaga.Client.Tests/TacticalBattle/Ep0052Us0010Tk0003Tests.cs
$dll = "$run/build/bin/DeepSpaceSaga.Client.Tests/release/DeepSpaceSaga.Client.Tests.dll"
dotnet test $dll --filter 'FullyQualifiedName=DeepSpaceSaga.Client.Tests.TacticalBattle.Ep0052Us0010Tk0003Tests.SpearCard|FullyQualifiedName=DeepSpaceSaga.Client.Tests.TacticalBattle.Ep0052Us0010Tk0003Tests.ReplayAndLegacy' --results-directory "$run" --logger "trx;LogFileName=case-0.trx"
~~~

## Definition of Done

- Выполнены все шаги в пределах 5 файлов таблицы. Выполнены проверки AC-01, AC-02, AC-03, AC-04, AC-05, AC-06, AC-07 в части этого слоя.
- Обойти анимацию дважды, сравнить итог и старый журнал, убедиться в отсутствии прежнего процента у новой цели. Результат воспроизводится именованным тестом.
- Сборка, форматирование и целевые тесты прошли либо исходное падение зафиксировано отдельно. Контракт, инварианты и ограничения проверены по diff.
- Все допущения записаны. Нет скрытых изменений, незакрытых блокирующих вопросов или неподтверждённых заявлений о приёмке.

## Self-containment check

Зависимости — [EP-0052-US-0010-TK-0002-resolve-rear](../EP-0052-US-0010-TK-0002-resolve-rear/EP-0052-US-0010-TK-0002-resolve-rear.md), [EP-0052-US-0009-TK-0005-on-board](../../EP-0052-US-0009-drone-recovery/EP-0052-US-0009-TK-0005-on-board/EP-0052-US-0009-TK-0005-on-board.md). Входы, разрешённые изменения, наблюдаемые границы и способ проверки перечислены выше. Новые имена обозначают планируемый контракт.

## Исполнение

Новая ветвь сверяется с 40…60 по 55 корпуса, 60% попадания, включая входящие угрозы. Старая подпись только без RearWeighted. Журнал получает реальную потерю. Release build, scoped format и diff проверены. На момент публикации тесты NOT RUN до проверки US-0010.

Проверка US-0010 завершена. [Результаты по проектам, исправления и TRX](../../Tickets.md). Виза открыта.
