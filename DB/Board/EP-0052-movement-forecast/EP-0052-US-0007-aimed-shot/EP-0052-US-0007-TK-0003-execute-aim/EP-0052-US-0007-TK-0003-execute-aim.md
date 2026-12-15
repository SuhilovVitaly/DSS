---
epic: EP-0052-movement-forecast
story: EP-0052-US-0007-aimed-shot
ticket: EP-0052-US-0007-TK-0003-execute-aim
title: "Проверить прицел и исполнить его в очереди"
stage: implemented
approval_kind: workflow
layer: engine
depends_on: [EP-0052-US-0007-TK-0001-aim-contract, EP-0052-US-0007-TK-0002-aim-math, EP-0052-US-0006-TK-0003-compare-defense]
files_touched: 5
serves: [AC-01, AC-02, AC-03, AC-04]
created: 2026-12-12T20:34:17Z
revision: 1
---

# Проверить прицел и исполнить его в очереди

## Why

[История](../EP-0052-US-0007-aimed-shot.md) · Прицельный выстрел после плавного манёвра. Проверить прицел и исполнить его в очереди.

- AC-01 · D6, D11. Прицел выбирает только игрок. После применения ограничений движения скорость не превышает (минимум + максимум) / 2 для текущей комплектации и состояния, абсолютный поворот не превышает 15°. При пределах 50–110 проверить 80 и 80,01, повороты ±15° и ±15,01°. Для доступности использовать выполненный манёвр, включая ограничения при повреждении двигателя.
- AC-02 · Режим выбирается в карточке только для допустимой атаки текущей фазы. Без цели, с уклонением, сопровождением вместо огня или при возврате его выбрать нельзя. С ловушкой совместим. Неверное сочетание в одной строке отклоняет весь пакет без расходов.
- AC-03 · Для контрольного шанса 60% и урона 40–60 прицел даёт 75% и 30–45 до дополнительных эффектов. Возврат к обычному режиму восстанавливает значения.
- AC-04 · Прицельный режим не обходит запреты на огонь, защиту и ограничения шанса. Выстрел тратит одну торпеду, пропуск не тратит её. Режим виден в результате залпа.

## Decisions

- 2026-12-12T20:18:40Z · D6 · По условиям прицела и сопровождения выше — «Принять, но применять только больший бонус, до +20 п.п.»
- 2026-12-12T20:18:40Z · D10 · «Оставить все прежние диапазоны и исключить US-0011.»
- 2026-12-12T20:18:40Z · D11 · «Только игроку дать прицел, сопровождение и возврат. Тактику ИИ сохранить, новое правило кормы действует для обеих сторон. Рекомендую для первого выпуска.»

## Assumptions

Применять правила экземпляра боя. Сценарии проверки строить с фиксированным начальным состоянием и воспроизводимой последовательностью команд.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| src/DeepSpaceSaga.Engine/TacticalBattle/TacticalBattleSession.cs | src/DeepSpaceSaga.Engine/TacticalBattle/TacticalBattleSession.cs:74–144,215–283,326–339 — Проверка обеих фаз, разрешение и снимок | Валидация пакета и передача режима |
| src/DeepSpaceSaga.Engine/TacticalBattle/TacticalBattleSalvo.cs | src/DeepSpaceSaga.Engine/TacticalBattle/TacticalBattleSalvo.cs:13–34,43–72,104–191,226–271 — План, замораживание приказов, огонь и урон | Применить бонус, урон и расход |
| src/DeepSpaceSaga.Engine/TacticalBattle/TacticalBattleSnapshotBuilder.cs | src/DeepSpaceSaga.Engine/TacticalBattle/TacticalBattleSnapshotBuilder.cs:15–39,59–145 — Снимки единиц, список целей, угроз и правил | Доступность своего дрона, факторы и режим выстрела |
| src/DeepSpaceSaga.Engine/TacticalBattle/TacticalBattleMovement.cs | src/DeepSpaceSaga.Engine/TacticalBattle/TacticalBattleMovement.cs:11–34 — Применение ограничений скорости и поворота | Вычисление разрешённого манёвра для проверки прицела без изменения траектории |
| tests/DeepSpaceSaga.Engine.Tests/TacticalBattle/Ep0052Us0007Tk0003Tests.cs | Новый тестовый файл | AtomicAim, AimResolution |

## Public API after the change

No API change. Реализовать Aimed, CanAim и CommandBonus. Внутренний TacticalFirePlan сохраняет режим при копировании плана для ловушек.

## Implementation steps

1. Использовать ограниченные Speed, PreviousTurn и текущие Limits через FireModifiers. Отклонить прицел без допустимой цели, при уклонении, пыли, заклинивании и отсутствии боеприпасов до фиксации всего залпа. Значение доступности вычислять на стороне движения из ограниченного манёвра, без второго источника порогов.
2. Передать режим до очереди, сохранить его при пуске ловушки. Преобразовать урон до пробития, не менять действующий порядок кормовых эффектов до US-0010. Скрытые действия противника заранее не публиковать.
3. Проверить повтор команды, другой пакет с тем же ID, отказ устаревшей ревизии и пропуск после выбытия. Оставить противнику прежнюю тактику.

## Out of scope

Применение прицела ИИ, изменение каталожного диапазона или второе ограничение точности. Другие слои и файлы не входят в этот тикет.

## Invariants

Порог скорости включительный, поворот по модулю. Игрок получает только больший бонус, урон прицела всегда снижается. src/DeepSpaceSaga.Engine/TacticalBattle/TacticalBattleMovement.cs:11–33 фиксирует манёвр. src/DeepSpaceSaga.Motion/TacticalBattle/TacticalHitChance.cs:17–44 рассчитывает модификаторы, ограничение и ловушку.

Прогноз не расходует RNG. Повтор команды не дублирует последствия. DB/Documentation/01-Requirements/EngineRequirements.md:44–51,132–148.

## Tests

Проект DeepSpaceSaga.Engine.Tests. Именованные проверки запланированы.

- Ep0052Us0007Tk0003Tests.AtomicAim — Вторая ошибочная строка отменяет все расходы, включая ловушку первой. Повтор не создаёт новый выстрел.
- Ep0052Us0007Tk0003Tests.AimResolution — Проверить доступность по ограниченному манёвру, поглощение, промах, пропуск, броню, корму и точный расход одной торпеды.

Из корня DSS в отдельной сессии PowerShell. Лимит 300000 мс на дерево каждого процесса с остановкой по таймауту. При ошибке завершить проверку и записать причину.

~~~powershell
$run = "D:/DeepSpaceSaga/artifacts/validation/ep-0052/7.3/$([guid]::NewGuid().ToString('N'))"
New-Item -ItemType Directory -Path $run -Force | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj -c Release -m:1 -nr:false --artifacts-path "$run/build"
dotnet format whitespace src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj --no-restore --verify-no-changes --include src/DeepSpaceSaga.Engine/TacticalBattle/TacticalBattleSession.cs src/DeepSpaceSaga.Engine/TacticalBattle/TacticalBattleSalvo.cs src/DeepSpaceSaga.Engine/TacticalBattle/TacticalBattleSnapshotBuilder.cs src/DeepSpaceSaga.Engine/TacticalBattle/TacticalBattleMovement.cs
dotnet format whitespace tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj --no-restore --verify-no-changes --include tests/DeepSpaceSaga.Engine.Tests/TacticalBattle/Ep0052Us0007Tk0003Tests.cs
$dll = "$run/build/bin/DeepSpaceSaga.Engine.Tests/release/DeepSpaceSaga.Engine.Tests.dll"
dotnet test $dll --filter 'FullyQualifiedName=DeepSpaceSaga.Engine.Tests.TacticalBattle.Ep0052Us0007Tk0003Tests.AtomicAim|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.TacticalBattle.Ep0052Us0007Tk0003Tests.AimResolution' --results-directory "$run" --logger "trx;LogFileName=case-0.trx"
~~~

## Definition of Done

- Выполнены все шаги в пределах 5 файлов таблицы. Выполнены проверки AC-01, AC-02, AC-03, AC-04 в части этого слоя.
- Проверить доступность по ограниченному манёвру, поглощение, промах, пропуск, броню, корму и точный расход одной торпеды. Результат воспроизводится именованным тестом.
- Сборка, форматирование и целевые тесты прошли либо исходное падение зафиксировано отдельно. Контракт, инварианты и ограничения проверены по diff.
- Все допущения записаны. Нет скрытых изменений, незакрытых блокирующих вопросов или неподтверждённых заявлений о приёмке.

## Self-containment check

Зависимости — [EP-0052-US-0007-TK-0001-aim-contract](../EP-0052-US-0007-TK-0001-aim-contract/EP-0052-US-0007-TK-0001-aim-contract.md), [EP-0052-US-0007-TK-0002-aim-math](../EP-0052-US-0007-TK-0002-aim-math/EP-0052-US-0007-TK-0002-aim-math.md), [EP-0052-US-0006-TK-0003-compare-defense](../../EP-0052-US-0006-defense-comparison/EP-0052-US-0006-TK-0003-compare-defense/EP-0052-US-0006-TK-0003-compare-defense.md). Входы, разрешённые изменения, наблюдаемые границы и способ проверки перечислены выше. Новые имена обозначают планируемый контракт.

## Исполнение

Проверка до списания. Доступность только для своей стороны Fire, ограниченный манёвр и фактический режим в результате. Сохранены инициатива, расход и обработка повторов. Release build, scoped format и diff проверены. На момент публикации тесты NOT RUN до проверки US-0007.

Проверка US-0007 завершена. [Результаты по проектам, исправления и TRX](../../Tickets.md). Виза открыта.
