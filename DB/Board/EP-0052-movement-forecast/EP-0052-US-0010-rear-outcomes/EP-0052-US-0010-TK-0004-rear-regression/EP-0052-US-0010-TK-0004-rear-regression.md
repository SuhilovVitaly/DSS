---
epic: EP-0052-movement-forecast
story: EP-0052-US-0010-rear-outcomes
ticket: EP-0052-US-0010-TK-0004-rear-regression
title: "Проверить повторяемость серий и отличия от старой модели"
stage: implemented
approval_kind: workflow
layer: engine
depends_on: [EP-0052-US-0010-TK-0002-resolve-rear]
files_touched: 4
serves: [AC-03, AC-04, AC-05, AC-06, AC-07]
created: 2026-12-12T20:34:17Z
revision: 1
---

# Проверить повторяемость серий и отличия от старой модели

## Why

[История](../EP-0052-US-0010-rear-outcomes.md) · Распределение исходов попадания в корму. Проверить повторяемость серий и отличия от старой модели.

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
| tests/DeepSpaceSaga.Engine.Tests/TacticalBattle/SeriesParityTests.cs | tests/DeepSpaceSaga.Engine.Tests/TacticalBattle/SeriesParityTests.cs:12–47 — Точные ID пяти тактик и сравнение сигнатур | Раздельные метрики серий и первого расхождения |
| tests/DeepSpaceSaga.Engine.Tests/TacticalBattle/GoldenBattleTests.cs | tests/DeepSpaceSaga.Engine.Tests/TacticalBattle/GoldenBattleTests.cs:55–66 — Контрольный прогон боя | Сопоставление двух способов исполнения |
| tests/DeepSpaceSaga.Engine.Tests/TacticalBattle/OutcomeTests.cs | tests/DeepSpaceSaga.Engine.Tests/TacticalBattle/OutcomeTests.cs:110–133 — Итоговая статистика и уничтожения с кормы | Проверки статистики по фактическим исходам |
| tests/DeepSpaceSaga.Engine.Tests/TacticalBattle/Ep0052Us0010Tk0004Tests.cs | Новый тестовый файл | SameSeedReplay, VersionDelta |

## Public API after the change

No API change. Только тесты Engine.

## Implementation steps

1. Сравнить для одной версии прямой и явный путь исполнения по ходам, потерям, статистике и счётчику RNG. Отдельно сопоставить старую контрольную конфигурацию и новую при одинаковых начальных данных. Проверить также последнее состояние сразу после решающего выстрела.
2. Для тактик Dogfight, Raid, Defence, Balanced, Commander на зернах 1…1000 выводить победы, длительность, расход, отключения и уничтожения. Разбирать первое расхождение, не заменять эталоны слепо.
3. Для повторных одинаковых приказов требовать равенства результатов с просмотром и без него. Разницу между версиями после кормового попадания фиксировать отдельно.

## Out of scope

Изменение дальности, точности, порогов систем, базовых диапазонов и правил носителей. Другие слои и файлы не входят в этот тикет.

## Invariants

Один выбор урона после попадания. Веса 1,25 и 1,60 относятся к разным исходам, при переполнении нормируются вместе. src/DeepSpaceSaga.Engine/TacticalBattle/TacticalBattleSalvo.cs:177–241 содержит отдельный бросок кормового уничтожения. tests/DeepSpaceSaga.Engine.Tests/TacticalBattle/SalvoTests.cs:120–133 проверяет его эффект.

Прогноз не расходует RNG. Повтор команды не дублирует последствия. DB/Documentation/01-Requirements/EngineRequirements.md:44–51,132–148.

## Tests

Проект DeepSpaceSaga.Engine.Tests. Именованные проверки запланированы.

- Ep0052Us0010Tk0004Tests.SameSeedReplay — Для контрольного боя сравнить два исполнения, обе стороны и отсечение очереди после выбытия.
- Ep0052Us0010Tk0004Tests.VersionDelta — При одинаковом входе проверить первый изменившийся кормовой исход или число RNG. До него последовательности совпадают.

Из корня DSS в отдельной сессии PowerShell. Лимит 300000 мс на дерево каждого процесса с остановкой по таймауту. При ошибке завершить проверку и записать причину.

~~~powershell
$run = "D:/DeepSpaceSaga/artifacts/validation/ep-0052/10.4/$([guid]::NewGuid().ToString('N'))"
New-Item -ItemType Directory -Path $run -Force | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj -c Release -m:1 -nr:false --artifacts-path "$run/build"
dotnet format whitespace tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj --no-restore --verify-no-changes --include tests/DeepSpaceSaga.Engine.Tests/TacticalBattle/SeriesParityTests.cs tests/DeepSpaceSaga.Engine.Tests/TacticalBattle/GoldenBattleTests.cs tests/DeepSpaceSaga.Engine.Tests/TacticalBattle/OutcomeTests.cs tests/DeepSpaceSaga.Engine.Tests/TacticalBattle/Ep0052Us0010Tk0004Tests.cs
$dll = "$run/build/bin/DeepSpaceSaga.Engine.Tests/release/DeepSpaceSaga.Engine.Tests.dll"
dotnet test $dll --filter 'FullyQualifiedName=DeepSpaceSaga.Engine.Tests.TacticalBattle.Ep0052Us0010Tk0004Tests.SameSeedReplay|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.TacticalBattle.Ep0052Us0010Tk0004Tests.VersionDelta' --results-directory "$run" --logger "trx;LogFileName=case-0.trx"
dotnet test $dll --filter 'FullyQualifiedName=DeepSpaceSaga.Engine.Tests.TacticalBattle.SeriesParityTests.Dogfight' --results-directory "$run" --logger "trx;LogFileName=case-1.trx"
dotnet test $dll --filter 'FullyQualifiedName=DeepSpaceSaga.Engine.Tests.TacticalBattle.SeriesParityTests.Raid' --results-directory "$run" --logger "trx;LogFileName=case-2.trx"
dotnet test $dll --filter 'FullyQualifiedName=DeepSpaceSaga.Engine.Tests.TacticalBattle.SeriesParityTests.Defence' --results-directory "$run" --logger "trx;LogFileName=case-3.trx"
dotnet test $dll --filter 'FullyQualifiedName=DeepSpaceSaga.Engine.Tests.TacticalBattle.SeriesParityTests.Balanced' --results-directory "$run" --logger "trx;LogFileName=case-4.trx"
dotnet test $dll --filter 'FullyQualifiedName=DeepSpaceSaga.Engine.Tests.TacticalBattle.SeriesParityTests.Commander' --results-directory "$run" --logger "trx;LogFileName=case-5.trx"
~~~

## Definition of Done

- Выполнены все шаги в пределах 4 файлов таблицы. Выполнены проверки AC-03, AC-04, AC-05, AC-06, AC-07 в части этого слоя.
- При одинаковом входе проверить первый изменившийся кормовой исход или число RNG. До него последовательности совпадают. Результат воспроизводится именованным тестом.
- Сборка, форматирование и целевые тесты прошли либо исходное падение зафиксировано отдельно. Контракт, инварианты и ограничения проверены по diff.
- Все допущения записаны. Нет скрытых изменений, незакрытых блокирующих вопросов или неподтверждённых заявлений о приёмке.

## Self-containment check

Зависимости — [EP-0052-US-0010-TK-0002-resolve-rear](../EP-0052-US-0010-TK-0002-resolve-rear/EP-0052-US-0010-TK-0002-resolve-rear.md). Входы, разрешённые изменения, наблюдаемые границы и способ проверки перечислены выше. Новые имена обозначают планируемый контракт.

## Исполнение

Два исполнения новой версии и V4 для каждого seed, отдельный контроль равенства без кормовых попаданий. Длительность и расход суммарно, состояния на конец боя. Release build, scoped format и diff проверены. На момент публикации тесты NOT RUN до проверки US-0010.

Проверка US-0010 завершена. [Результаты по проектам, исправления и TRX](../../Tickets.md). Виза открыта.
