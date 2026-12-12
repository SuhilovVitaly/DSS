---
epic: EP-0052-movement-forecast
story: EP-0052-US-0007-aimed-shot
ticket: EP-0052-US-0007-TK-0001-aim-contract
title: "Передать выбор прицела и применённый бонус"
stage: implemented
approval_kind: workflow
layer: contracts
depends_on: [EP-0052-US-0006-TK-0003-compare-defense]
files_touched: 3
serves: [AC-01, AC-02, AC-03, AC-04]
created: 2026-12-12T20:34:17Z
revision: 1
---

# Передать выбор прицела и применённый бонус

## Why

[История](../EP-0052-US-0007-aimed-shot.md) · Прицельный выстрел после плавного манёвра. Передать выбор прицела и применённый бонус.

- AC-01 · D6, D11. Прицел выбирает только игрок. После применения ограничений движения скорость не превышает (минимум + максимум) / 2 для текущей комплектации и состояния, абсолютный поворот не превышает 15°. При пределах 50–110 проверить 80 и 80,01, повороты ±15° и ±15,01°. Для доступности использовать выполненный манёвр, включая ограничения при повреждении двигателя.
- AC-02 · Режим выбирается в карточке только для допустимой атаки текущей фазы. Без цели, с уклонением, сопровождением вместо огня или при возврате его выбрать нельзя. С ловушкой совместим. Неверное сочетание в одной строке отклоняет весь пакет без расходов.
- AC-03 · Для контрольного шанса 60% и урона 40–60 прицел даёт 75% и 30–45 до дополнительных эффектов. Возврат к обычному режиму восстанавливает значения.
- AC-04 · Прицельный режим не обходит запреты на огонь, защиту и ограничения шанса. Выстрел тратит одну торпеду, пропуск не тратит её. Режим виден в результате залпа.

## Decisions

- 2026-12-12T20:18:40Z · D6 · По условиям прицела и сопровождения выше — «Принять, но применять только больший бонус, до +20 п.п.»
- 2026-12-12T20:18:40Z · D10 · «Оставить все прежние диапазоны и исключить US-0011.»
- 2026-12-12T20:18:40Z · D11 · «Только игроку дать прицел, сопровождение и возврат. Тактику ИИ сохранить, новое правило кормы действует для обеих сторон. Рекомендую для первого выпуска.»

## Assumptions

Расширения добавляются через init-свойства. Отсутствующие значения при десериализации не включают новые режимы.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| src/DeepSpaceSaga.Contracts/TacticalBattleRequests.cs | src/DeepSpaceSaga.Contracts/TacticalBattleRequests.cs:19–24 — Пакеты движения и строки огня | Признак прицела строки Fire |
| src/DeepSpaceSaga.Contracts/TacticalBattleSnapshot.cs | src/DeepSpaceSaga.Contracts/TacticalBattleSnapshot.cs:6–26,51–125 — Состояния, параметры и строки выстрелов | Признаки доступности и результата режима |
| tests/DeepSpaceSaga.Contracts.Tests/TacticalBattle/Ep0052Us0007Tk0001Tests.cs | Новый тестовый файл | AimWire, AimSnapshot |

## Public API after the change

Предложены init-поля bool TacticalFireTarget.Aimed, bool TacticalUnitSnapshot.CanAim, bool TacticalShotSnapshot.Aimed, double TacticalHitFactors.CommandBonus (п.п.). По умолчанию false или 0.

## Implementation steps

1. Добавить поля без изменения позиционных конструкторов. Исключить значения по умолчанию из старой формы JSON.
2. Определить CanAim как допустимость по фактическому манёвру своего дрона, отдельно от наличия доступной цели. В результате показывать фактически применённый режим.

## Out of scope

Применение прицела ИИ, изменение каталожного диапазона или второе ограничение точности. Другие слои и файлы не входят в этот тикет.

## Invariants

Порог скорости включительный, поворот по модулю. Игрок получает только больший бонус, урон прицела всегда снижается. src/DeepSpaceSaga.Engine/TacticalBattle/TacticalBattleMovement.cs:11–33 фиксирует манёвр. src/DeepSpaceSaga.Motion/TacticalBattle/TacticalHitChance.cs:17–44 рассчитывает модификаторы, ограничение и ловушку.

Прогноз не расходует RNG. Повтор команды не дублирует последствия. DB/Documentation/01-Requirements/EngineRequirements.md:44–51,132–148.

## Tests

Проект DeepSpaceSaga.Contracts.Tests. Именованные проверки запланированы.

- Ep0052Us0007Tk0001Tests.AimWire — Проверить сериализацию запроса с ловушкой, старый пакет и различные данные для одной identity.
- Ep0052Us0007Tk0001Tests.AimSnapshot — Проверить режим в результате, ненулевой бонус и отсутствие ложной доступности в старом снимке.

Из корня DSS в отдельной сессии PowerShell. Лимит 300000 мс на дерево каждого процесса с остановкой по таймауту. При ошибке завершить проверку и записать причину.

~~~powershell
$run = "D:/DeepSpaceSaga/artifacts/validation/ep-0052/7.1/$([guid]::NewGuid().ToString('N'))"
New-Item -ItemType Directory -Path $run -Force | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Contracts.Tests/DeepSpaceSaga.Contracts.Tests.csproj -c Release -m:1 -nr:false --artifacts-path "$run/build"
dotnet format whitespace src/DeepSpaceSaga.Contracts/DeepSpaceSaga.Contracts.csproj --no-restore --verify-no-changes --include src/DeepSpaceSaga.Contracts/TacticalBattleRequests.cs src/DeepSpaceSaga.Contracts/TacticalBattleSnapshot.cs
dotnet format whitespace tests/DeepSpaceSaga.Contracts.Tests/DeepSpaceSaga.Contracts.Tests.csproj --no-restore --verify-no-changes --include tests/DeepSpaceSaga.Contracts.Tests/TacticalBattle/Ep0052Us0007Tk0001Tests.cs
$dll = "$run/build/bin/DeepSpaceSaga.Contracts.Tests/release/DeepSpaceSaga.Contracts.Tests.dll"
dotnet test $dll --filter 'FullyQualifiedName=DeepSpaceSaga.Contracts.Tests.TacticalBattle.Ep0052Us0007Tk0001Tests.AimWire|FullyQualifiedName=DeepSpaceSaga.Contracts.Tests.TacticalBattle.Ep0052Us0007Tk0001Tests.AimSnapshot' --results-directory "$run" --logger "trx;LogFileName=case-0.trx"
~~~

## Definition of Done

- Выполнены все шаги в пределах 3 файлов таблицы. Выполнены проверки AC-01, AC-02, AC-03, AC-04 в части этого слоя.
- Проверить режим в результате, ненулевой бонус и отсутствие ложной доступности в старом снимке. Результат воспроизводится именованным тестом.
- Сборка, форматирование и целевые тесты прошли либо исходное падение зафиксировано отдельно. Контракт, инварианты и ограничения проверены по diff.
- Все допущения записаны. Нет скрытых изменений, незакрытых блокирующих вопросов или неподтверждённых заявлений о приёмке.

## Self-containment check

Зависимости — [EP-0052-US-0006-TK-0003-compare-defense](../../EP-0052-US-0006-defense-comparison/EP-0052-US-0006-TK-0003-compare-defense/EP-0052-US-0006-TK-0003-compare-defense.md). Входы, разрешённые изменения, наблюдаемые границы и способ проверки перечислены выше. Новые имена обозначают планируемый контракт.

## Исполнение

Дополнительные init-поля не меняют прежнюю сериализацию. Release build, scoped format и diff проверены. На момент публикации тесты NOT RUN до проверки US-0007.

Проверка US-0007 завершена. [Результаты по проектам, исправления и TRX](../../Tickets.md). Виза открыта.
