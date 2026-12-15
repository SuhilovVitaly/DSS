---
epic: EP-0052-movement-forecast
story: EP-0052-US-0007-aimed-shot
ticket: EP-0052-US-0007-TK-0002-aim-math
title: "Рассчитать плавность манёвра, точность и снижение урона"
stage: implemented
approval_kind: workflow
layer: motion
depends_on: [EP-0052-US-0005-TK-0001-salvo-kernel]
files_touched: 3
serves: [AC-01, AC-03, AC-04]
created: 2026-12-12T20:34:17Z
revision: 1
---

# Рассчитать плавность манёвра, точность и снижение урона

## Why

[История](../EP-0052-US-0007-aimed-shot.md) · Прицельный выстрел после плавного манёвра. Рассчитать плавность манёвра, точность и снижение урона.

- AC-01 · D6, D11. Прицел выбирает только игрок. После применения ограничений движения скорость не превышает (минимум + максимум) / 2 для текущей комплектации и состояния, абсолютный поворот не превышает 15°. При пределах 50–110 проверить 80 и 80,01, повороты ±15° и ±15,01°. Для доступности использовать выполненный манёвр, включая ограничения при повреждении двигателя.
- AC-03 · Для контрольного шанса 60% и урона 40–60 прицел даёт 75% и 30–45 до дополнительных эффектов. Возврат к обычному режиму восстанавливает значения.
- AC-04 · Прицельный режим не обходит запреты на огонь, защиту и ограничения шанса. Выстрел тратит одну торпеду, пропуск не тратит её. Режим виден в результате залпа.

## Decisions

- 2026-12-12T20:18:40Z · D6 · По условиям прицела и сопровождения выше — «Принять, но применять только больший бонус, до +20 п.п.»
- 2026-12-12T20:18:40Z · D10 · «Оставить все прежние диапазоны и исключить US-0011.»
- 2026-12-12T20:18:40Z · D11 · «Только игроку дать прицел, сопровождение и возврат. Тактику ИИ сохранить, новое правило кормы действует для обеих сторон. Рекомендую для первого выпуска.»

## Assumptions

Чистые вычисления получают исходные значения аргументами, без доступа к сессии и без округления промежуточных вероятностей.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| src/DeepSpaceSaga.Motion/TacticalBattle/TacticalHitChance.cs | src/DeepSpaceSaga.Motion/TacticalBattle/TacticalHitChance.cs:3–46 — Вход, разбивка модификаторов и пределы | Добавить единый бонус к сумме до ограничения |
| src/DeepSpaceSaga.Motion/TacticalBattle/FireModifiers.cs | Новый файл | Проверка порогов и преобразование базового урона |
| tests/DeepSpaceSaga.Motion.Tests/TacticalBattle/Ep0052Us0007Tk0002Tests.cs | Новый тестовый файл | InclusiveLimits, BonusAndDamage |

## Public API after the change

Предложены FireModifiers.CanAim(min, max, speed, turn, fraction, turnCap), Bonus(aim, tracked) и Damage(int baseDamage, double factor). TacticalShotInput и TacticalHitTerms получают CommandBonus в п.п. с нулевым значением по умолчанию.

## Implementation steps

1. Сравнивать применённую скорость с min + fraction × (max − min) и модуль поворота с пределом, обе границы включены.
2. Взять максимум бонусов до единственного ограничения точности. Сохранить составляющие щитов, уклонения, первой ловушки и поглощения.
3. Преобразовать каждое целое значение урона до пробития и кормовой классификации, округлять половины вверх. Два исходных значения с одним результатом сохраняют оба веса.

## Out of scope

Применение прицела ИИ, изменение каталожного диапазона или второе ограничение точности. Другие слои и файлы не входят в этот тикет.

## Invariants

Порог скорости включительный, поворот по модулю. Игрок получает только больший бонус, урон прицела всегда снижается. src/DeepSpaceSaga.Engine/TacticalBattle/TacticalBattleMovement.cs:11–33 фиксирует манёвр. src/DeepSpaceSaga.Motion/TacticalBattle/TacticalHitChance.cs:17–44 рассчитывает модификаторы, ограничение и ловушку.

Прогноз не расходует RNG. Повтор команды не дублирует последствия. DB/Documentation/01-Requirements/EngineRequirements.md:44–51,132–148.

## Tests

Проект DeepSpaceSaga.Motion.Tests. Именованные проверки запланированы.

- Ep0052Us0007Tk0002Tests.InclusiveLimits — При 50…110 проверить 80/80,01 и оба знака 15/15,01, повреждённый двигатель и равные пределы.
- Ep0052Us0007Tk0002Tests.BonusAndDamage — 60 → 75, 40…60 → 30…45, 45/46/47 → 34/35/35. Сравнить с +10 и +20, ограничением 5…95 и ловушкой.

Из корня DSS в отдельной сессии PowerShell. Лимит 300000 мс на дерево каждого процесса с остановкой по таймауту. При ошибке завершить проверку и записать причину.

~~~powershell
$run = "D:/DeepSpaceSaga/artifacts/validation/ep-0052/7.2/$([guid]::NewGuid().ToString('N'))"
New-Item -ItemType Directory -Path $run -Force | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Motion.Tests/DeepSpaceSaga.Motion.Tests.csproj -c Release -m:1 -nr:false --artifacts-path "$run/build"
dotnet format whitespace src/DeepSpaceSaga.Motion/DeepSpaceSaga.Motion.csproj --no-restore --verify-no-changes --include src/DeepSpaceSaga.Motion/TacticalBattle/TacticalHitChance.cs src/DeepSpaceSaga.Motion/TacticalBattle/FireModifiers.cs
dotnet format whitespace tests/DeepSpaceSaga.Motion.Tests/DeepSpaceSaga.Motion.Tests.csproj --no-restore --verify-no-changes --include tests/DeepSpaceSaga.Motion.Tests/TacticalBattle/Ep0052Us0007Tk0002Tests.cs
$dll = "$run/build/bin/DeepSpaceSaga.Motion.Tests/release/DeepSpaceSaga.Motion.Tests.dll"
dotnet test $dll --filter 'FullyQualifiedName=DeepSpaceSaga.Motion.Tests.TacticalBattle.Ep0052Us0007Tk0002Tests.InclusiveLimits|FullyQualifiedName=DeepSpaceSaga.Motion.Tests.TacticalBattle.Ep0052Us0007Tk0002Tests.BonusAndDamage' --results-directory "$run" --logger "trx;LogFileName=case-0.trx"
~~~

## Definition of Done

- Выполнены все шаги в пределах 3 файлов таблицы. Выполнены проверки AC-01, AC-03, AC-04 в части этого слоя.
- 60 → 75, 40…60 → 30…45, 45/46/47 → 34/35/35. Сравнить с +10 и +20, ограничением 5…95 и ловушкой. Результат воспроизводится именованным тестом.
- Сборка, форматирование и целевые тесты прошли либо исходное падение зафиксировано отдельно. Контракт, инварианты и ограничения проверены по diff.
- Все допущения записаны. Нет скрытых изменений, незакрытых блокирующих вопросов или неподтверждённых заявлений о приёмке.

## Self-containment check

Зависимости — [EP-0052-US-0005-TK-0001-salvo-kernel](../../EP-0052-US-0005-salvo-outcomes/EP-0052-US-0005-TK-0001-salvo-kernel/EP-0052-US-0005-TK-0001-salvo-kernel.md). Входы, разрешённые изменения, наблюдаемые границы и способ проверки перечислены выше. Новые имена обозначают планируемый контракт.

## Исполнение

Общая функция FireModifiers сравнивает включительные границы и округляет отдельный бросок. Release build, scoped format и diff проверены. На момент публикации тесты NOT RUN до проверки US-0007.

Проверка US-0007 завершена. [Результаты по проектам, исправления и TRX](../../Tickets.md). Виза открыта.
