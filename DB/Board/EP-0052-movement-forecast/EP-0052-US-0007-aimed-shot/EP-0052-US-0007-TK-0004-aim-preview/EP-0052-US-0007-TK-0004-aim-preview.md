---
epic: EP-0052-movement-forecast
story: EP-0052-US-0007-aimed-shot
ticket: EP-0052-US-0007-TK-0004-aim-preview
title: "Показать доступность прицела и оценить преобразованный урон"
stage: implemented
approval_kind: workflow
layer: client
depends_on: [EP-0052-US-0007-TK-0003-execute-aim]
files_touched: 5
serves: [AC-01, AC-03, AC-04]
created: 2026-12-12T20:34:17Z
revision: 1
---

# Показать доступность прицела и оценить преобразованный урон

## Why

[История](../EP-0052-US-0007-aimed-shot.md) · Прицельный выстрел после плавного манёвра. Показать доступность прицела и оценить преобразованный урон.

- AC-01 · D6, D11. Прицел выбирает только игрок. После применения ограничений движения скорость не превышает (минимум + максимум) / 2 для текущей комплектации и состояния, абсолютный поворот не превышает 15°. При пределах 50–110 проверить 80 и 80,01, повороты ±15° и ±15,01°. Для доступности использовать выполненный манёвр, включая ограничения при повреждении двигателя.
- AC-03 · Для контрольного шанса 60% и урона 40–60 прицел даёт 75% и 30–45 до дополнительных эффектов. Возврат к обычному режиму восстанавливает значения.
- AC-04 · Прицельный режим не обходит запреты на огонь, защиту и ограничения шанса. Выстрел тратит одну торпеду, пропуск не тратит её. Режим виден в результате залпа.

## Decisions

- 2026-12-12T20:18:40Z · D6 · По условиям прицела и сопровождения выше — «Принять, но применять только больший бонус, до +20 п.п.»
- 2026-12-12T20:18:40Z · D10 · «Оставить все прежние диапазоны и исключить US-0011.»
- 2026-12-12T20:18:40Z · D11 · «Только игроку дать прицел, сопровождение и возврат. Тактику ИИ сохранить, новое правило кормы действует для обеих сторон. Рекомендую для первого выпуска.»

## Assumptions

Проверять штатную проекцию экрана на подтверждённой ревизии. Для локальных проверок использовать headless-фикстуру без запуска окна.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/MovementContacts.cs | src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/MovementContacts.cs:9–32 — Проверки запретов, конечная поза, доступность | Предварительная оценка допустимости прицела в Move |
| src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalSalvoForecast.cs | src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalSalvoForecast.cs:8–66 — Условная очередь попаданий и состояния брони | Перенос весов и точности режима в залп |
| src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/PilotCardSalvoBlock.cs | src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/PilotCardSalvoBlock.cs:7–22 — Вывод факторов подтверждённого выстрела | Фактический режим выстрела в результате |
| src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/BattleFormat.cs | src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/BattleFormat.cs:11–43 — Локализация и форматирование факторов | Вывод единственного применённого бонуса |
| tests/DeepSpaceSaga.Client.Tests/TacticalBattle/Ep0052Us0007Tk0004Tests.cs | Новый тестовый файл | AimMovement, AimedWeights |

## Public API after the change

No API change. Внутренняя функция прогноза получает режим выстрела и неизменённые факторы кандидата.

## Implementation steps

1. При движении оценить ограниченные скорость и поворот выбранного пути через FireModifiers, показать причину запрета в существующей подсказке контактов.
2. Для прогноза принять режим как отдельный параметр с обычным значением по умолчанию. До ограничения шанса учесть выбранный бонус, пересчитать итог с поглощением. Для урона сгруппировать одинаковые преобразованные значения с сохранением весов.
3. При подтверждении отобразить применённый режим и CommandBonus после прилёта выстрела. Не изменять базовый урон модели.

## Out of scope

Применение прицела ИИ, изменение каталожного диапазона или второе ограничение точности. Другие слои и файлы не входят в этот тикет.

## Invariants

Порог скорости включительный, поворот по модулю. Игрок получает только больший бонус, урон прицела всегда снижается. src/DeepSpaceSaga.Engine/TacticalBattle/TacticalBattleMovement.cs:11–33 фиксирует манёвр. src/DeepSpaceSaga.Motion/TacticalBattle/TacticalHitChance.cs:17–44 рассчитывает модификаторы, ограничение и ловушку.

Прогноз не расходует RNG. Повтор команды не дублирует последствия. DB/Documentation/01-Requirements/EngineRequirements.md:44–51,132–148.

## Tests

Проект DeepSpaceSaga.Client.Tests. Именованные проверки запланированы.

- Ep0052Us0007Tk0004Tests.AimMovement — Сравнить подсказку и CanAim для пограничных движений в обе стороны.
- Ep0052Us0007Tk0004Tests.AimedWeights — Проверить распределение для 40…60, отдельный бонус в разборе, условия при броне и корме.

Из корня DSS в отдельной сессии PowerShell. Лимит 300000 мс на дерево каждого процесса с остановкой по таймауту. При ошибке завершить проверку и записать причину.

~~~powershell
$run = "D:/DeepSpaceSaga/artifacts/validation/ep-0052/7.4/$([guid]::NewGuid().ToString('N'))"
New-Item -ItemType Directory -Path $run -Force | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -c Release -m:1 -nr:false --artifacts-path "$run/build"
dotnet format whitespace src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj --no-restore --verify-no-changes --include src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/MovementContacts.cs src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalSalvoForecast.cs src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/PilotCardSalvoBlock.cs src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/BattleFormat.cs
dotnet format whitespace tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --no-restore --verify-no-changes --include tests/DeepSpaceSaga.Client.Tests/TacticalBattle/Ep0052Us0007Tk0004Tests.cs
$dll = "$run/build/bin/DeepSpaceSaga.Client.Tests/release/DeepSpaceSaga.Client.Tests.dll"
dotnet test $dll --filter 'FullyQualifiedName=DeepSpaceSaga.Client.Tests.TacticalBattle.Ep0052Us0007Tk0004Tests.AimMovement|FullyQualifiedName=DeepSpaceSaga.Client.Tests.TacticalBattle.Ep0052Us0007Tk0004Tests.AimedWeights' --results-directory "$run" --logger "trx;LogFileName=case-0.trx"
~~~

## Definition of Done

- Выполнены все шаги в пределах 5 файлов таблицы. Выполнены проверки AC-01, AC-03, AC-04 в части этого слоя.
- Проверить распределение для 40…60, отдельный бонус в разборе, условия при броне и корме. Результат воспроизводится именованным тестом.
- Сборка, форматирование и целевые тесты прошли либо исходное падение зафиксировано отдельно. Контракт, инварианты и ограничения проверены по diff.
- Все допущения записаны. Нет скрытых изменений, незакрытых блокирующих вопросов или неподтверждённых заявлений о приёмке.

## Self-containment check

Зависимости — [EP-0052-US-0007-TK-0003-execute-aim](../EP-0052-US-0007-TK-0003-execute-aim/EP-0052-US-0007-TK-0003-execute-aim.md). Входы, разрешённые изменения, наблюдаемые границы и способ проверки перечислены выше. Новые имена обозначают планируемый контракт.

## Исполнение

Пределы по двигателю, применённый приказ, единый clamp до поглощения. Равные результаты сохраняют исходные веса, бонус и режим показаны после прилёта. Release build, scoped format и diff проверены. На момент публикации тесты NOT RUN до проверки US-0007.

Проверка US-0007 завершена. [Результаты по проектам, исправления и TRX](../../Tickets.md). Виза открыта.
