---
epic: EP-0052-movement-forecast
story: EP-0052-US-0010-rear-outcomes
ticket: EP-0052-US-0010-TK-0002-resolve-rear
title: "Заменить мгновенное уничтожение единым выбором урона"
stage: implemented
approval_kind: workflow
layer: engine
depends_on: [EP-0052-US-0010-TK-0001-rear-distribution, EP-0052-US-0009-TK-0003-return-orders]
files_touched: 6
serves: [AC-01, AC-02, AC-03, AC-04, AC-05, AC-06, AC-07]
created: 2026-12-12T20:34:17Z
revision: 1
---

# Заменить мгновенное уничтожение единым выбором урона

## Why

[История](../EP-0052-US-0010-rear-outcomes.md) · Распределение исходов попадания в корму. Заменить мгновенное уничтожение единым выбором урона.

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

Применять правила экземпляра боя. Сценарии проверки строить с фиксированным начальным состоянием и воспроизводимой последовательностью команд.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| src/DeepSpaceSaga.Engine/TacticalBattle/TacticalBattleSalvo.cs | src/DeepSpaceSaga.Engine/TacticalBattle/TacticalBattleSalvo.cs:13–34,43–72,104–191,226–271 — План, замораживание приказов, огонь и урон | Разрешить кормовое попадание по новому распределению |
| src/DeepSpaceSaga.Engine/TacticalBattle/TacticalBattleSnapshotBuilder.cs | src/DeepSpaceSaga.Engine/TacticalBattle/TacticalBattleSnapshotBuilder.cs:15–39,59–145 — Снимки единиц, список целей, угроз и правил | Отметить версию расчёта и передать реальный исход |
| src/DeepSpaceSaga.Engine/TacticalBattle/TacticalBattleSession.cs | src/DeepSpaceSaga.Engine/TacticalBattle/TacticalBattleSession.cs:74–144,215–283,326–339 — Проверка обеих фаз, разрешение и снимок | Согласовать события журнала и исход |
| tests/DeepSpaceSaga.Engine.Tests/TacticalBattle/SalvoTests.cs | tests/DeepSpaceSaga.Engine.Tests/TacticalBattle/SalvoTests.cs:120–133 — Ожидание прежнего отдельного броска | Заменить ожидания старого броска на проверку D5 |
| tests/DeepSpaceSaga.Engine.Tests/TacticalBattle/Ep0052Us0010Tk0002Tests.cs | Новый тестовый файл | RearDrawOrder, RearAccounting |
| src/DeepSpaceSaga.Engine/TacticalBattle/Content/TacticalBattleContentLoader.cs | стр. 1 | При весе меньше единицы возникала бы масса в отсутствующем активном классе. Проверить усиление при загрузке |

Расширение по §3. При весе меньше единицы возникала бы масса в отсутствующем активном классе. Проверить усиление при загрузке.

## Public API after the change

No API change. RearWeighted = true для новой конфигурации. В новых результатах Kill означает фактическое уничтожение с кормы, LethalImpact — любое уничтожение, старые записи остаются историческими.

## Implementation steps

1. После успешного попадания с кормы в дрон построить распределение по текущему корпусу и параметрам Modifiers. Один Random вместо RandInt и прежнего броска RearKillChance. Зафиксировать один выбор даже для вырожденного урона. Вне кормы и для носителя оставить обычную ветвь. Для прицела перед взвешиванием применить FireModifiers.Damage к каждому базовому значению.
2. Обойти броню, ограничить потерю остатком корпуса, затем применить отключение и штатное системное повреждение активного выжившего. Считать уничтожение, статистику модели и журнал ровно один раз. Сохранить последовательность пропусков и проверку победы.
3. Исключить применение старого поля ко всем моделям нового боя. Изолированный V4 без параметров использовать только как совместимую фикстуру. Проверить новые идентичные приказы обеих сторон.

## Out of scope

Изменение дальности, точности, порогов систем, базовых диапазонов и правил носителей. Другие слои и файлы не входят в этот тикет.

## Invariants

Один выбор урона после попадания. Веса 1,25 и 1,60 относятся к разным исходам, при переполнении нормируются вместе. src/DeepSpaceSaga.Engine/TacticalBattle/TacticalBattleSalvo.cs:177–241 содержит отдельный бросок кормового уничтожения. tests/DeepSpaceSaga.Engine.Tests/TacticalBattle/SalvoTests.cs:120–133 проверяет его эффект.

Прогноз не расходует RNG. Повтор команды не дублирует последствия. DB/Documentation/01-Requirements/EngineRequirements.md:44–51,132–148.

## Tests

Проект DeepSpaceSaga.Engine.Tests. Именованные проверки запланированы.

- Ep0052Us0010Tk0002Tests.RearDrawOrder — Проверить 45° и выход за предел, поглощение, промах, выжившего, гарантированное уничтожение, отключение и число RNG. Изменение старого поля не влияет на новый исход.
- Ep0052Us0010Tk0002Tests.RearAccounting — Сопоставить Damage, фактическую потерю, броню, Kill, журнал, статистику, обе стороны и раннюю победу.

Из корня DSS в отдельной сессии PowerShell. Лимит 300000 мс на дерево каждого процесса с остановкой по таймауту. При ошибке завершить проверку и записать причину.

~~~powershell
$run = "D:/DeepSpaceSaga/artifacts/validation/ep-0052/10.2/$([guid]::NewGuid().ToString('N'))"
New-Item -ItemType Directory -Path $run -Force | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj -c Release -m:1 -nr:false --artifacts-path "$run/build"
dotnet format whitespace src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj --no-restore --verify-no-changes --include src/DeepSpaceSaga.Engine/TacticalBattle/TacticalBattleSalvo.cs src/DeepSpaceSaga.Engine/TacticalBattle/TacticalBattleSnapshotBuilder.cs src/DeepSpaceSaga.Engine/TacticalBattle/TacticalBattleSession.cs
dotnet format whitespace tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj --no-restore --verify-no-changes --include tests/DeepSpaceSaga.Engine.Tests/TacticalBattle/SalvoTests.cs tests/DeepSpaceSaga.Engine.Tests/TacticalBattle/Ep0052Us0010Tk0002Tests.cs
$dll = "$run/build/bin/DeepSpaceSaga.Engine.Tests/release/DeepSpaceSaga.Engine.Tests.dll"
dotnet test $dll --filter 'FullyQualifiedName=DeepSpaceSaga.Engine.Tests.TacticalBattle.Ep0052Us0010Tk0002Tests.RearDrawOrder|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.TacticalBattle.Ep0052Us0010Tk0002Tests.RearAccounting' --results-directory "$run" --logger "trx;LogFileName=case-0.trx"
~~~

## Definition of Done

- Выполнены все шаги в пределах 5 файлов таблицы. Выполнены проверки AC-01, AC-02, AC-03, AC-04, AC-05, AC-06, AC-07 в части этого слоя.
- Сопоставить Damage, фактическую потерю, броню, Kill, журнал, статистику, обе стороны и раннюю победу. Результат воспроизводится именованным тестом.
- Сборка, форматирование и целевые тесты прошли либо исходное падение зафиксировано отдельно. Контракт, инварианты и ограничения проверены по diff.
- Все допущения записаны. Нет скрытых изменений, незакрытых блокирующих вопросов или неподтверждённых заявлений о приёмке.

## Self-containment check

Зависимости — [EP-0052-US-0010-TK-0001-rear-distribution](../EP-0052-US-0010-TK-0001-rear-distribution/EP-0052-US-0010-TK-0001-rear-distribution.md), [EP-0052-US-0009-TK-0003-return-orders](../../EP-0052-US-0009-drone-recovery/EP-0052-US-0009-TK-0003-return-orders/EP-0052-US-0009-TK-0003-return-orders.md). Входы, разрешённые изменения, наблюдаемые границы и способ проверки перечислены выше. Новые имена обозначают планируемый контракт.

## Исполнение

Один выбор урона после попадания, Kill при исчерпании корпуса. V4 проверяется без Modifiers. Допущение для конфигурации усиления — оба множителя от 1, чтобы не создавать активный класс из пустого. Release build, scoped format и diff проверены. На момент публикации тесты NOT RUN до проверки US-0010.

Проверка US-0010 завершена. [Результаты по проектам, исправления и TRX](../../Tickets.md). Виза открыта.
