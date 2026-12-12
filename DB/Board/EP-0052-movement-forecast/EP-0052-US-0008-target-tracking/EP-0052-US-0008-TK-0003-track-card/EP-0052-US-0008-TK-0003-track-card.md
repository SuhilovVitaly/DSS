---
epic: EP-0052-movement-forecast
story: EP-0052-US-0008-target-tracking
ticket: EP-0052-US-0008-TK-0003-track-card
title: "Управлять сопровождением и видеть срыв до подтверждения"
stage: implemented
approval_kind: workflow
layer: client
depends_on: [EP-0052-US-0008-TK-0002-track-lifecycle, EP-0052-US-0007-TK-0005-aim-controls]
files_touched: 10
serves: [AC-01, AC-02, AC-03, AC-04]
created: 2026-12-12T20:34:17Z
revision: 1
---

# Управлять сопровождением и видеть срыв до подтверждения

## Why

[История](../EP-0052-US-0008-target-tracking.md) · Сопровождение цели вместо выстрела. Управлять сопровождением и видеть срыв до подтверждения.

- AC-01 · D6, D11. В фазе огня только игрок может явно выбрать сопровождение доступной цели вместо выстрела. Сопровождение в ход N даёт +10 п.п. на N+1, повтор с той же целью даёт +20 на N+2, третий ход не увеличивает бонус. Сопровождение не тратит торпеду и не создаёт выстрел. Ловушка совместима и расходуется обычным порядком.
- AC-02 · При повороте ровно ±30° накопленный бонус сохраняется, при ±30,01° теряется. Проверить после движения обеих сторон, в том числе выход из сектора или дальности, пыль под стрелком, заклинивание, отключение цели более ранним стрелком. Просмотр другого пути или цели без подтверждения не сбрасывает бонус.
- AC-03 · Обычный отказ без выбора цели, пустой боезапас и отсутствие допустимой атаки не дают автоматической прибавки. Смена или потеря цели, уклонение и резкий поворот прерывают сопровождение с видимой причиной.
- AC-04 · Для другого противника и другого стрелка бонус отсутствует. При исходных 60% с одним ходом сопровождения обычный огонь даёт 70%, прицельный 75%. После двух ходов оба дают 80%, прицел всё равно снижает урон. Итог ограничивается только после модификаторов, затем учитываются ловушка и поглощение.

## Decisions

- 2026-12-12T20:18:40Z · D6 · По условиям прицела и сопровождения выше — «Принять, но применять только больший бонус, до +20 п.п.»
- 2026-12-12T20:18:40Z · D11 · «Только игроку дать прицел, сопровождение и возврат. Тактику ИИ сохранить, новое правило кормы действует для обеих сторон. Рекомендую для первого выпуска.»

## Assumptions

Проверять штатную проекцию экрана на подтверждённой ревизии. Для локальных проверок использовать headless-фикстуру без запуска окна.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalBattleFireOrders.cs | src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalBattleFireOrders.cs:10–55,93–119 — Строки, кэш и BuildTargets | Режим Track и построение строк |
| src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalBattleScreen.Overlay.cs | src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalBattleScreen.Overlay.cs:91–158 — Обработка команд карточки и перетаскивания | Привязка действия к выбранной карточке |
| src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/PilotCardFireBlock.Slim.cs | src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/PilotCardFireBlock.Slim.cs:11–23,65–82 — Высота и вывод прогноза компактной карточки | Накопленный бонус, причины и режим |
| src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/MovementContacts.cs | src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/MovementContacts.cs:9–32 — Проверки запретов, конечная поза, доступность | Предупреждение о срыве при правке манёвра |
| tests/DeepSpaceSaga.Client.Tests/TacticalBattle/Ep0052Us0008Tk0003Tests.cs | Новый тестовый файл | TrackDraft, MaxBonus |
| src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/PilotCardFireBlock.cs | стр. 1 | Показать состояние и причины в обеих темах и локалях |
| src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/PilotCardModel.cs | стр. 1 | Показать состояние и причины в обеих темах и локалях |
| tests/DeepSpaceSaga.Client.Tests/TacticalBattle/PilotCardFireBlockTests.cs | стр. 1 | Показать состояние и причины в обеих темах и локалях |
| src/DeepSpaceSaga.Client/Data/Locale/Russian.json | стр. 1 | Показать состояние и причины в обеих темах и локалях |
| src/DeepSpaceSaga.Client/Data/Locale/English.json | стр. 1 | Показать состояние и причины в обеих темах и локалях |

Расширение по §3. Показать состояние и причины в обеих темах и локалях.

## Public API after the change

No API change.

## Implementation steps

1. В Move подсветить гарантированный срыв при повороте выше порога или невозможности атаки. Для неопределённого контакта показать риск без обещания. Не изменять серию при просмотре.
2. В Fire различить явное сопровождение, выстрел и отказ. Сохранить TargetId для команды Track, исключив такую строку из стрелков прогноза. Ловушку разрешить, прицел и уклонение исключить.
3. Показать имя цели, накопленный бонус и потерю контакта. При переключении между режимами исключить повторное добавление уже опубликованного бонуса.

## Out of scope

Сопровождение для ИИ, бесплатное накопление за обычный отказ, перенос между боями. Другие слои и файлы не входят в этот тикет.

## Invariants

Серия принадлежит одной паре в текущем бою. Сопровождение не считается выстрелом. Бонусы прицела и сопровождения не суммируются. src/DeepSpaceSaga.Contracts/TacticalBattleRequests.cs:19–23 описывает строки залпа. src/DeepSpaceSaga.Engine/TacticalBattle/TacticalBattleSession.cs:116–144 проверяет весь пакет до расходов.

Прогноз не расходует RNG. Повтор команды не дублирует последствия. DB/Documentation/01-Requirements/EngineRequirements.md:44–51,132–148.

## Tests

Проект DeepSpaceSaga.Client.Tests. Именованные проверки запланированы.

- Ep0052Us0008Tk0003Tests.TrackDraft — Просмотр, смена дрона и отмена не меняют подтверждённый бонус. Сопровождение не рисует план выстрела.
- Ep0052Us0008Tk0003Tests.MaxBonus — Для базы 60% сравнить 70/75 после одного хода и 80/80 после двух, включая снижение урона при прицеле.

Из корня DSS в отдельной сессии PowerShell. Лимит 300000 мс на дерево каждого процесса с остановкой по таймауту. При ошибке завершить проверку и записать причину.

~~~powershell
$run = "D:/DeepSpaceSaga/artifacts/validation/ep-0052/8.3/$([guid]::NewGuid().ToString('N'))"
New-Item -ItemType Directory -Path $run -Force | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -c Release -m:1 -nr:false --artifacts-path "$run/build"
dotnet format whitespace src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj --no-restore --verify-no-changes --include src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalBattleFireOrders.cs src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalBattleScreen.Overlay.cs src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/PilotCardFireBlock.Slim.cs src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/MovementContacts.cs
dotnet format whitespace tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --no-restore --verify-no-changes --include tests/DeepSpaceSaga.Client.Tests/TacticalBattle/Ep0052Us0008Tk0003Tests.cs
$dll = "$run/build/bin/DeepSpaceSaga.Client.Tests/release/DeepSpaceSaga.Client.Tests.dll"
dotnet test $dll --filter 'FullyQualifiedName=DeepSpaceSaga.Client.Tests.TacticalBattle.Ep0052Us0008Tk0003Tests.TrackDraft|FullyQualifiedName=DeepSpaceSaga.Client.Tests.TacticalBattle.Ep0052Us0008Tk0003Tests.MaxBonus' --results-directory "$run" --logger "trx;LogFileName=case-0.trx"
~~~

## Definition of Done

- Выполнены все шаги в пределах 5 файлов таблицы. Выполнены проверки AC-01, AC-02, AC-03, AC-04 в части этого слоя.
- Для базы 60% сравнить 70/75 после одного хода и 80/80 после двух, включая снижение урона при прицеле. Результат воспроизводится именованным тестом.
- Сборка, форматирование и целевые тесты прошли либо исходное падение зафиксировано отдельно. Контракт, инварианты и ограничения проверены по diff.
- Все допущения записаны. Нет скрытых изменений, незакрытых блокирующих вопросов или неподтверждённых заявлений о приёмке.

## Self-containment check

Зависимости — [EP-0052-US-0008-TK-0002-track-lifecycle](../EP-0052-US-0008-TK-0002-track-lifecycle/EP-0052-US-0008-TK-0002-track-lifecycle.md), [EP-0052-US-0007-TK-0005-aim-controls](../../EP-0052-US-0007-aimed-shot/EP-0052-US-0007-TK-0005-aim-controls/EP-0052-US-0007-TK-0005-aim-controls.md). Входы, разрешённые изменения, наблюдаемые границы и способ проверки перечислены выше. Новые имена обозначают планируемый контракт.

## Исполнение

В Move отдельно отмечены поворот, риск и потеря цели. В Fire выбор Track исключает прицел, разрешает ловушку и сохраняет ID до отправки. Release build, scoped format и diff проверены. На момент публикации тесты NOT RUN до проверки US-0008.

Проверка US-0008 завершена. [Результаты по проектам, исправления и TRX](../../Tickets.md). Виза открыта.
