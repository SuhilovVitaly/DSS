---
epic: EP-0052-movement-forecast
story: EP-0052-US-0007-aimed-shot
ticket: EP-0052-US-0007-TK-0005-aim-controls
title: "Дать выбор режима в карточке и пересчитать прогноз"
stage: implemented
approval_kind: workflow
layer: client
depends_on: [EP-0052-US-0007-TK-0004-aim-preview]
files_touched: 8
serves: [AC-01, AC-02, AC-03, AC-04]
created: 2026-12-12T20:34:17Z
revision: 1
---

# Дать выбор режима в карточке и пересчитать прогноз

## Why

[История](../EP-0052-US-0007-aimed-shot.md) · Прицельный выстрел после плавного манёвра. Дать выбор режима в карточке и пересчитать прогноз.

- AC-01 · D6, D11. Прицел выбирает только игрок. После применения ограничений движения скорость не превышает (минимум + максимум) / 2 для текущей комплектации и состояния, абсолютный поворот не превышает 15°. При пределах 50–110 проверить 80 и 80,01, повороты ±15° и ±15,01°. Для доступности использовать выполненный манёвр, включая ограничения при повреждении двигателя.
- AC-02 · Режим выбирается в карточке только для допустимой атаки текущей фазы. Без цели, с уклонением, сопровождением вместо огня или при возврате его выбрать нельзя. С ловушкой совместим. Неверное сочетание в одной строке отклоняет весь пакет без расходов.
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
| src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalBattleFireOrders.cs | src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalBattleFireOrders.cs:10–55,93–119 — Строки, кэш и BuildTargets | Переключение, BuildTargets и согласованный пересчёт строк |
| src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalBattleScreen.Overlay.cs | src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalBattleScreen.Overlay.cs:91–158 — Обработка команд карточки и перетаскивания | Обработка действия карточки |
| src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/PilotCardFireBlock.Slim.cs | src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/PilotCardFireBlock.Slim.cs:11–23,65–82 — Высота и вывод прогноза компактной карточки | Выбор режима, причина и подтверждённый бонус |
| src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalSalvoForecast.cs | src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalSalvoForecast.cs:8–66 — Условная очередь попаданий и состояния брони | Связать выбранный Aimed с готовой оценкой без повторного бонуса |
| tests/DeepSpaceSaga.Client.Tests/TacticalBattle/Ep0052Us0007Tk0005Tests.cs | Новый тестовый файл | AimToggle, AimForecast |
| src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/PilotCardFireBlock.cs | стр. 1 | Согласовать выбранный урон с вкладкой и геометрией classic |
| src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalBattleForecastTab.cs | стр. 1 | Согласовать выбранный урон с вкладкой и геометрией classic |
| tests/DeepSpaceSaga.Client.Tests/TacticalBattle/PilotCardFireBlockTests.cs | стр. 1 | Согласовать выбранный урон с вкладкой и геометрией classic |

Расширение по §3. Согласовать выбранный урон с вкладкой и геометрией classic.

## Public API after the change

No API change. Внутренний выбор Aimed относится только к текущей строке и фазе.

## Implementation steps

1. В Fire показывать доступный режим по CanAim и фактической цели. Уклонение и отказ снимают режим, ловушка сохраняет.
2. В карточке зарегистрировать действие переключения, сравнить шанс и урон с обычным режимом. Передать Aimed через BuildTargets. При переключении пересчитывать оценку от исходных факторов, не накапливать поправку.
3. Передать режим в подготовленный расчёт залпа. Проверить соответствие показанного режима результату и его сброс на следующем ходу.

## Out of scope

Применение прицела ИИ, изменение каталожного диапазона или второе ограничение точности. Другие слои и файлы не входят в этот тикет.

## Invariants

Порог скорости включительный, поворот по модулю. Игрок получает только больший бонус, урон прицела всегда снижается. src/DeepSpaceSaga.Engine/TacticalBattle/TacticalBattleMovement.cs:11–33 фиксирует манёвр. src/DeepSpaceSaga.Motion/TacticalBattle/TacticalHitChance.cs:17–44 рассчитывает модификаторы, ограничение и ловушку.

Прогноз не расходует RNG. Повтор команды не дублирует последствия. DB/Documentation/01-Requirements/EngineRequirements.md:44–51,132–148.

## Tests

Проект DeepSpaceSaga.Client.Tests. Именованные проверки запланированы.

- Ep0052Us0007Tk0005Tests.AimToggle — Сопоставить пределы в Move и Fire, повторное переключение, блокировку, сочетание с ловушкой и содержимое пакета.
- Ep0052Us0007Tk0005Tests.AimForecast — Для 60% и 40…60 сравнить обычный и прицельный залпы, дробное округление, пропуск и возврат к обычному режиму.

Из корня DSS в отдельной сессии PowerShell. Лимит 300000 мс на дерево каждого процесса с остановкой по таймауту. При ошибке завершить проверку и записать причину.

~~~powershell
$run = "D:/DeepSpaceSaga/artifacts/validation/ep-0052/7.5/$([guid]::NewGuid().ToString('N'))"
New-Item -ItemType Directory -Path $run -Force | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -c Release -m:1 -nr:false --artifacts-path "$run/build"
dotnet format whitespace src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj --no-restore --verify-no-changes --include src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalBattleFireOrders.cs src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalBattleScreen.Overlay.cs src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/PilotCardFireBlock.Slim.cs src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalSalvoForecast.cs
dotnet format whitespace tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --no-restore --verify-no-changes --include tests/DeepSpaceSaga.Client.Tests/TacticalBattle/Ep0052Us0007Tk0005Tests.cs
$dll = "$run/build/bin/DeepSpaceSaga.Client.Tests/release/DeepSpaceSaga.Client.Tests.dll"
dotnet test $dll --filter 'FullyQualifiedName=DeepSpaceSaga.Client.Tests.TacticalBattle.Ep0052Us0007Tk0005Tests.AimToggle|FullyQualifiedName=DeepSpaceSaga.Client.Tests.TacticalBattle.Ep0052Us0007Tk0005Tests.AimForecast' --results-directory "$run" --logger "trx;LogFileName=case-0.trx"
~~~

## Definition of Done

- Выполнены все шаги в пределах 5 файлов таблицы. Выполнены проверки AC-01, AC-02, AC-03, AC-04 в части этого слоя.
- Для 60% и 40…60 сравнить обычный и прицельный залпы, дробное округление, пропуск и возврат к обычному режиму. Результат воспроизводится именованным тестом.
- Сборка, форматирование и целевые тесты прошли либо исходное падение зафиксировано отдельно. Контракт, инварианты и ограничения проверены по diff.
- Все допущения записаны. Нет скрытых изменений, незакрытых блокирующих вопросов или неподтверждённых заявлений о приёмке.

## Self-containment check

Зависимости — [EP-0052-US-0007-TK-0004-aim-preview](../EP-0052-US-0007-TK-0004-aim-preview/EP-0052-US-0007-TK-0004-aim-preview.md). Входы, разрешённые изменения, наблюдаемые границы и способ проверки перечислены выше. Новые имена обозначают планируемый контракт.

## Исполнение

У каждой строки собственный режим. Карта, вкладка и карточка получают единую оценку. Переключение всегда от исходных факторов. Release build, scoped format и diff проверены. На момент публикации тесты NOT RUN до проверки US-0007.

Проверка US-0007 завершена. [Результаты по проектам, исправления и TRX](../../Tickets.md). Виза открыта.
