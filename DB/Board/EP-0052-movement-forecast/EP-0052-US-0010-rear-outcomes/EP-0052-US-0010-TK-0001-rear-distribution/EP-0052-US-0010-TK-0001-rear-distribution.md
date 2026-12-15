---
epic: EP-0052-movement-forecast
story: EP-0052-US-0010-rear-outcomes
ticket: EP-0052-US-0010-TK-0001-rear-distribution
title: "Взвесить исходы кормового попадания с сохранением значений урона"
stage: implemented
approval_kind: workflow
layer: motion
depends_on: [EP-0052-US-0005-TK-0001-salvo-kernel]
files_touched: 3
serves: [AC-01, AC-02, AC-03, AC-04, AC-05, AC-07]
created: 2026-12-12T20:34:17Z
revision: 1
---

# Взвесить исходы кормового попадания с сохранением значений урона

## Why

[История](../EP-0052-US-0010-rear-outcomes.md) · Распределение исходов попадания в корму. Взвесить исходы кормового попадания с сохранением значений урона.

- AC-01 · При базовых 20% уничтожения и 30% отключения итог составляет соответственно 25%, 48% и 27% сохранения боеспособности.
- AC-02 · При базовых 40% и 40% получаются веса 50 и 64. После деления обоих весов на их сумму результат равен 43,86%, 56,14% и 0%. Округление только при отображении.
- AC-03 · Проверить нулевые вероятности, сумму ровно 100% после умножения, полностью определённый исход и переход через границу кормового сектора. Коэффициенты не меняют шанс попадания, промах или поглощение.
- AC-04 · «Копьё I», обычный выстрел, целый лёгкий дрон 55/55. Порог 16. Урон 40–54 отключает, 55–60 уничтожает. После взвешивания уничтожение 7,5 / 31,5 ≈ 23,81%, отключение 24 / 31,5 ≈ 76,19%. При 60% итогового шанса попасть для всего выстрела получаем 14,29%, 45,71%, 40%. Броня неизменна.
- AC-05 · Проверить попадание в корму при K = D = 0, в том числе с системным повреждением у оставшегося в строю дрона. При любом уроне, гарантирующем уничтожение, итог K′ = 1. Носитель не получает эффектов кормы дрона.
- AC-07 · Одинаковая ситуация даёт одинаковое распределение для обеих сторон. При повторной атаке используются оставшиеся броня и корпус. Прогноз и результаты серий согласуются, один дрон не учитывается дважды.

## Decisions

- 2026-12-12T20:04:48Z · D2 · «Умножить обычные вероятности исходов на 1,25 и 1,60»
- 2026-12-12T20:05:39Z · D3 · «Сохранить пропорцию, в примере 43,86% и 56,14%»
- 2026-12-12T20:18:40Z · D5 · «Убрать отдельный бросок. Считать от урона прямо по корпусу, сохранить обход брони и щитов. Больше отключённых дронов.»
- 2026-12-12T20:18:40Z · D10 · «Оставить все прежние диапазоны и исключить US-0011.»
- 2026-12-12T20:18:40Z · D11 · «Только игроку дать прицел, сопровождение и возврат. Тактику ИИ сохранить, новое правило кормы действует для обеих сторон. Рекомендую для первого выпуска.»

## Assumptions

Чистые вычисления получают исходные значения аргументами, без доступа к сессии и без округления промежуточных вероятностей.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| src/DeepSpaceSaga.Motion/TacticalBattle/RearDistribution.cs | Новый файл | Нормировка классов и выбор по единственному числу |
| src/DeepSpaceSaga.Motion/TacticalBattle/SalvoDistribution.cs | Результат EP-0052-US-0005-TK-0001-salvo-kernel | Подключение распределения к каждой ветви очереди |
| tests/DeepSpaceSaga.Motion.Tests/TacticalBattle/Ep0052Us0010Tk0001Tests.cs | Новый тестовый файл | Normalize, SpearOracle |

## Public API after the change

Предлагается RearDistribution.Build для текущего корпуса, порога, взвешенного целого урона, коэффициентов K и D → список (damage, probability). Select(double u) принимает u в [0,1).

## Implementation steps

1. Разнести урон по остатку 0, 1…порог, выше порога. Суммировать вероятности K и D. Z = max(1, wK × K + wD × D). Взять wK × K / Z, wD × D / Z и остаток.
2. Распределить каждую массу пропорционально исходным значениям внутри класса, не создавать отсутствующие классы. Сгруппировать равные значения, нормировать численный хвост и выбрать по накопленной вероятности в порядке возрастания урона.
3. Для прогноза заново вычислять массы на каждом текущем корпусе. Не изменять внешнюю вероятность попадания и не вызывать RNG.

## Out of scope

Изменение дальности, точности, порогов систем, базовых диапазонов и правил носителей. Другие слои и файлы не входят в этот тикет.

## Invariants

Один выбор урона после попадания. Веса 1,25 и 1,60 относятся к разным исходам, при переполнении нормируются вместе. src/DeepSpaceSaga.Engine/TacticalBattle/TacticalBattleSalvo.cs:177–241 содержит отдельный бросок кормового уничтожения. tests/DeepSpaceSaga.Engine.Tests/TacticalBattle/SalvoTests.cs:120–133 проверяет его эффект.

Прогноз не расходует RNG. Повтор команды не дублирует последствия. DB/Documentation/01-Requirements/EngineRequirements.md:44–51,132–148.

## Tests

Проект DeepSpaceSaga.Motion.Tests. Именованные проверки запланированы.

- Ep0052Us0010Tk0001Tests.Normalize — Сверить 20/30 → 25/48/27, 40/40 → 43,86/56,14/0, сумму ровно 1, пустые классы и гарантированную гибель.
- Ep0052Us0010Tk0001Tests.SpearOracle — Для 55/55 и 40…60 проверить 6 значений уничтожения и 15 отключения, 23,81/76,19. Перебрать границы интервалов выбора и вторую атаку.

Из корня DSS в отдельной сессии PowerShell. Лимит 300000 мс на дерево каждого процесса с остановкой по таймауту. При ошибке завершить проверку и записать причину.

~~~powershell
$run = "D:/DeepSpaceSaga/artifacts/validation/ep-0052/10.1/$([guid]::NewGuid().ToString('N'))"
New-Item -ItemType Directory -Path $run -Force | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Motion.Tests/DeepSpaceSaga.Motion.Tests.csproj -c Release -m:1 -nr:false --artifacts-path "$run/build"
dotnet format whitespace src/DeepSpaceSaga.Motion/DeepSpaceSaga.Motion.csproj --no-restore --verify-no-changes --include src/DeepSpaceSaga.Motion/TacticalBattle/RearDistribution.cs src/DeepSpaceSaga.Motion/TacticalBattle/SalvoDistribution.cs
dotnet format whitespace tests/DeepSpaceSaga.Motion.Tests/DeepSpaceSaga.Motion.Tests.csproj --no-restore --verify-no-changes --include tests/DeepSpaceSaga.Motion.Tests/TacticalBattle/Ep0052Us0010Tk0001Tests.cs
$dll = "$run/build/bin/DeepSpaceSaga.Motion.Tests/release/DeepSpaceSaga.Motion.Tests.dll"
dotnet test $dll --filter 'FullyQualifiedName=DeepSpaceSaga.Motion.Tests.TacticalBattle.Ep0052Us0010Tk0001Tests.Normalize|FullyQualifiedName=DeepSpaceSaga.Motion.Tests.TacticalBattle.Ep0052Us0010Tk0001Tests.SpearOracle' --results-directory "$run" --logger "trx;LogFileName=case-0.trx"
~~~

## Definition of Done

- Выполнены все шаги в пределах 3 файлов таблицы. Выполнены проверки AC-01, AC-02, AC-03, AC-04, AC-05, AC-07 в части этого слоя.
- Для 55/55 и 40…60 проверить 6 значений уничтожения и 15 отключения, 23,81/76,19. Перебрать границы интервалов выбора и вторую атаку. Результат воспроизводится именованным тестом.
- Сборка, форматирование и целевые тесты прошли либо исходное падение зафиксировано отдельно. Контракт, инварианты и ограничения проверены по diff.
- Все допущения записаны. Нет скрытых изменений, незакрытых блокирующих вопросов или неподтверждённых заявлений о приёмке.

## Self-containment check

Зависимости — [EP-0052-US-0005-TK-0001-salvo-kernel](../../EP-0052-US-0005-salvo-outcomes/EP-0052-US-0005-TK-0001-salvo-kernel/EP-0052-US-0005-TK-0001-salvo-kernel.md). Входы, разрешённые изменения, наблюдаемые границы и способ проверки перечислены выше. Новые имена обозначают планируемый контракт.

## Исполнение

Группировка одинаковых целых значений, классы по текущему корпусу, выбор в возрастающем порядке. Для повтора используется OnHit с новым остатком. Release build, scoped format и diff проверены. На момент публикации тесты NOT RUN до проверки US-0010.

Проверка US-0010 завершена. [Результаты по проектам, исправления и TRX](../../Tickets.md). Виза открыта.
