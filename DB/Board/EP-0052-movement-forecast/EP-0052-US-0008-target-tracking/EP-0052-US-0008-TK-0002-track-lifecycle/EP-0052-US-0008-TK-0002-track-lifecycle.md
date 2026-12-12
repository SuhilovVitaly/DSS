---
epic: EP-0052-movement-forecast
story: EP-0052-US-0008-target-tracking
ticket: EP-0052-US-0008-TK-0002-track-lifecycle
title: "Начислять сопровождение только за удержанную цель"
stage: implemented
approval_kind: workflow
layer: engine
depends_on: [EP-0052-US-0008-TK-0001-track-contract, EP-0052-US-0007-TK-0003-execute-aim]
files_touched: 5
serves: [AC-01, AC-02, AC-03, AC-04]
created: 2026-12-12T20:34:17Z
revision: 1
---

# Начислять сопровождение только за удержанную цель

## Why

[История](../EP-0052-US-0008-target-tracking.md) · Сопровождение цели вместо выстрела. Начислять сопровождение только за удержанную цель.

- AC-01 · D6, D11. В фазе огня только игрок может явно выбрать сопровождение доступной цели вместо выстрела. Сопровождение в ход N даёт +10 п.п. на N+1, повтор с той же целью даёт +20 на N+2, третий ход не увеличивает бонус. Сопровождение не тратит торпеду и не создаёт выстрел. Ловушка совместима и расходуется обычным порядком.
- AC-02 · При повороте ровно ±30° накопленный бонус сохраняется, при ±30,01° теряется. Проверить после движения обеих сторон, в том числе выход из сектора или дальности, пыль под стрелком, заклинивание, отключение цели более ранним стрелком. Просмотр другого пути или цели без подтверждения не сбрасывает бонус.
- AC-03 · Обычный отказ без выбора цели, пустой боезапас и отсутствие допустимой атаки не дают автоматической прибавки. Смена или потеря цели, уклонение и резкий поворот прерывают сопровождение с видимой причиной.
- AC-04 · Для другого противника и другого стрелка бонус отсутствует. При исходных 60% с одним ходом сопровождения обычный огонь даёт 70%, прицельный 75%. После двух ходов оба дают 80%, прицел всё равно снижает урон. Итог ограничивается только после модификаторов, затем учитываются ловушка и поглощение.

## Decisions

- 2026-12-12T20:18:40Z · D6 · По условиям прицела и сопровождения выше — «Принять, но применять только больший бонус, до +20 п.п.»
- 2026-12-12T20:18:40Z · D11 · «Только игроку дать прицел, сопровождение и возврат. Тактику ИИ сохранить, новое правило кормы действует для обеих сторон. Рекомендую для первого выпуска.»

## Assumptions

Применять правила экземпляра боя. Сценарии проверки строить с фиксированным начальным состоянием и воспроизводимой последовательностью команд.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| src/DeepSpaceSaga.Engine/TacticalBattle/TacticalBattleState.cs | src/DeepSpaceSaga.Engine/TacticalBattle/TacticalBattleState.cs:9–10,37–80,113–122 — Поля и активность дрона, привязка к носителю | Серия и причина по конкретному дрону |
| src/DeepSpaceSaga.Engine/TacticalBattle/TacticalBattleSession.cs | src/DeepSpaceSaga.Engine/TacticalBattle/TacticalBattleSession.cs:74–144,215–283,326–339 — Проверка обеих фаз, разрешение и снимок | Проверка выбора, контакт после движения и сбросы |
| src/DeepSpaceSaga.Engine/TacticalBattle/TacticalBattleSalvo.cs | src/DeepSpaceSaga.Engine/TacticalBattle/TacticalBattleSalvo.cs:13–34,43–72,104–191,226–271 — План, замораживание приказов, огонь и урон | Очередь без выстрела и бонус при последующей атаке |
| src/DeepSpaceSaga.Engine/TacticalBattle/TacticalBattleSnapshotBuilder.cs | src/DeepSpaceSaga.Engine/TacticalBattle/TacticalBattleSnapshotBuilder.cs:15–39,59–145 — Снимки единиц, список целей, угроз и правил | Текущая серия, причина и факторы для своего пилота |
| tests/DeepSpaceSaga.Engine.Tests/TacticalBattle/Ep0052Us0008Tk0002Tests.cs | Новый тестовый файл | TrackTurns, BreakMatrix |

## Public API after the change

No API change. Заполнять поля TrackingTargetId, TrackingBonus, TrackingBreak, причину Tracking и общий CommandBonus.

## Implementation steps

1. После движения проверить модуль фактического поворота и доступность прежней цели. При выборе Track валидировать доступный TargetId, исключить прицел и уклонение. Сохранить ловушку. Игрок без явной строки не начинает и не продлевает серию.
2. В своём слоте не стрелять и не привлекать вражескую ловушку ложным выстрелом. Начислить шаг только после залпа при сохранении контакта, отразить +10 со следующего хода, максимум +20. Смена пары начинает заново.
3. При реальном огне применять максимум накопленного и прицельного бонуса один раз. При поглощении и промахе тоже расходовать серию. Обработать пропуски, смену цели, уклонение, выбытие и потерю контакта с явной причиной. Не менять тактику ИИ. Определять срыв на фактической потере контакта. После срыва новое явное сопровождение по доступной цели начинает серию заново.

## Out of scope

Сопровождение для ИИ, бесплатное накопление за обычный отказ, перенос между боями. Другие слои и файлы не входят в этот тикет.

## Invariants

Серия принадлежит одной паре в текущем бою. Сопровождение не считается выстрелом. Бонусы прицела и сопровождения не суммируются. src/DeepSpaceSaga.Contracts/TacticalBattleRequests.cs:19–23 описывает строки залпа. src/DeepSpaceSaga.Engine/TacticalBattle/TacticalBattleSession.cs:116–144 проверяет весь пакет до расходов.

Прогноз не расходует RNG. Повтор команды не дублирует последствия. DB/Documentation/01-Requirements/EngineRequirements.md:44–51,132–148.

## Tests

Проект DeepSpaceSaga.Engine.Tests. Именованные проверки запланированы.

- Ep0052Us0008Tk0002Tests.TrackTurns — Явные последовательные ходы дают 10/20/20, без торпеды. Удержание ловушки корректно, другая цель и другой стрелок бонус не наследуют.
- Ep0052Us0008Tk0002Tests.BreakMatrix — Проверить ±30 и ±30,01, пыль, дистанцию, сектор, заклинивание, пустой боезапас, автоматический пропуск, выбывшую цель и выстрел с промахом или поглощением.

Из корня DSS в отдельной сессии PowerShell. Лимит 300000 мс на дерево каждого процесса с остановкой по таймауту. При ошибке завершить проверку и записать причину.

~~~powershell
$run = "D:/DeepSpaceSaga/artifacts/validation/ep-0052/8.2/$([guid]::NewGuid().ToString('N'))"
New-Item -ItemType Directory -Path $run -Force | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj -c Release -m:1 -nr:false --artifacts-path "$run/build"
dotnet format whitespace src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj --no-restore --verify-no-changes --include src/DeepSpaceSaga.Engine/TacticalBattle/TacticalBattleState.cs src/DeepSpaceSaga.Engine/TacticalBattle/TacticalBattleSession.cs src/DeepSpaceSaga.Engine/TacticalBattle/TacticalBattleSalvo.cs src/DeepSpaceSaga.Engine/TacticalBattle/TacticalBattleSnapshotBuilder.cs
dotnet format whitespace tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj --no-restore --verify-no-changes --include tests/DeepSpaceSaga.Engine.Tests/TacticalBattle/Ep0052Us0008Tk0002Tests.cs
$dll = "$run/build/bin/DeepSpaceSaga.Engine.Tests/release/DeepSpaceSaga.Engine.Tests.dll"
dotnet test $dll --filter 'FullyQualifiedName=DeepSpaceSaga.Engine.Tests.TacticalBattle.Ep0052Us0008Tk0002Tests.TrackTurns|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.TacticalBattle.Ep0052Us0008Tk0002Tests.BreakMatrix' --results-directory "$run" --logger "trx;LogFileName=case-0.trx"
~~~

## Definition of Done

- Выполнены все шаги в пределах 5 файлов таблицы. Выполнены проверки AC-01, AC-02, AC-03, AC-04 в части этого слоя.
- Проверить ±30 и ±30,01, пыль, дистанцию, сектор, заклинивание, пустой боезапас, автоматический пропуск, выбывшую цель и выстрел с промахом или поглощением. Результат воспроизводится именованным тестом.
- Сборка, форматирование и целевые тесты прошли либо исходное падение зафиксировано отдельно. Контракт, инварианты и ограничения проверены по diff.
- Все допущения записаны. Нет скрытых изменений, незакрытых блокирующих вопросов или неподтверждённых заявлений о приёмке.

## Self-containment check

Зависимости — [EP-0052-US-0008-TK-0001-track-contract](../EP-0052-US-0008-TK-0001-track-contract/EP-0052-US-0008-TK-0001-track-contract.md), [EP-0052-US-0007-TK-0003-execute-aim](../../EP-0052-US-0007-aimed-shot/EP-0052-US-0007-TK-0003-execute-aim/EP-0052-US-0007-TK-0003-execute-aim.md). Входы, разрешённые изменения, наблюдаемые границы и способ проверки перечислены выше. Новые имена обозначают планируемый контракт.

## Исполнение

Проверка после движения и всего залпа. Смена пары обнуляет накопление, выстрел расходует серию, явный Track не привлекает ловушку ИИ. Release build, scoped format и diff проверены. На момент публикации тесты NOT RUN до проверки US-0008.

Проверка US-0008 завершена. [Результаты по проектам, исправления и TRX](../../Tickets.md). Виза открыта.
