---
epic: EP-0052-movement-forecast
story: EP-0052-US-0008-target-tracking
ticket: EP-0052-US-0008-TK-0001-track-contract
title: "Различить сопровождение, пропуск и обычный огонь"
stage: implemented
approval_kind: workflow
layer: contracts
depends_on: [EP-0052-US-0007-TK-0001-aim-contract, EP-0052-US-0007-TK-0005-aim-controls]
files_touched: 3
serves: [AC-01, AC-02, AC-03, AC-04]
created: 2026-12-12T20:34:17Z
revision: 1
---

# Различить сопровождение, пропуск и обычный огонь

## Why

[История](../EP-0052-US-0008-target-tracking.md) · Сопровождение цели вместо выстрела. Различить сопровождение, пропуск и обычный огонь.

- AC-01 · D6, D11. В фазе огня только игрок может явно выбрать сопровождение доступной цели вместо выстрела. Сопровождение в ход N даёт +10 п.п. на N+1, повтор с той же целью даёт +20 на N+2, третий ход не увеличивает бонус. Сопровождение не тратит торпеду и не создаёт выстрел. Ловушка совместима и расходуется обычным порядком.
- AC-02 · При повороте ровно ±30° накопленный бонус сохраняется, при ±30,01° теряется. Проверить после движения обеих сторон, в том числе выход из сектора или дальности, пыль под стрелком, заклинивание, отключение цели более ранним стрелком. Просмотр другого пути или цели без подтверждения не сбрасывает бонус.
- AC-03 · Обычный отказ без выбора цели, пустой боезапас и отсутствие допустимой атаки не дают автоматической прибавки. Смена или потеря цели, уклонение и резкий поворот прерывают сопровождение с видимой причиной.
- AC-04 · Для другого противника и другого стрелка бонус отсутствует. При исходных 60% с одним ходом сопровождения обычный огонь даёт 70%, прицельный 75%. После двух ходов оба дают 80%, прицел всё равно снижает урон. Итог ограничивается только после модификаторов, затем учитываются ловушка и поглощение.

## Decisions

- 2026-12-12T20:18:40Z · D6 · По условиям прицела и сопровождения выше — «Принять, но применять только больший бонус, до +20 п.п.»
- 2026-12-12T20:18:40Z · D11 · «Только игроку дать прицел, сопровождение и возврат. Тактику ИИ сохранить, новое правило кормы действует для обеих сторон. Рекомендую для первого выпуска.»

## Assumptions

Расширения добавляются через init-свойства. Отсутствующие значения при десериализации не включают новые режимы.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| src/DeepSpaceSaga.Contracts/TacticalBattleRequests.cs | src/DeepSpaceSaga.Contracts/TacticalBattleRequests.cs:19–24 — Пакеты движения и строки огня | Явный выбор Track с TargetId |
| src/DeepSpaceSaga.Contracts/TacticalBattleSnapshot.cs | src/DeepSpaceSaga.Contracts/TacticalBattleSnapshot.cs:6–26,51–125 — Состояния, параметры и строки выстрелов | Состояние пары и причина прерывания |
| tests/DeepSpaceSaga.Contracts.Tests/TacticalBattle/Ep0052Us0008Tk0001Tests.cs | Новый тестовый файл | TrackRoundTrip, TrackBreak |

## Public API after the change

Новые init-поля TacticalFireTarget.Track: bool, TacticalUnitSnapshot.TrackingTargetId: string?, TrackingBonus: double, TrackingBreak: string?. Новый TacticalFireSkipReason.Tracking с новым числом после NoAmmo.

## Implementation steps

1. Разделить сопровождение по TargetId и обычное воздержание. При отсутствии Track старое поведение неизменно.
2. Задать коды причины Turn, Contact, Changed, Evade, Hold, Recovery, Removed, Fired. Не переносить серию в постоянные данные пилота.

## Out of scope

Сопровождение для ИИ, бесплатное накопление за обычный отказ, перенос между боями. Другие слои и файлы не входят в этот тикет.

## Invariants

Серия принадлежит одной паре в текущем бою. Сопровождение не считается выстрелом. Бонусы прицела и сопровождения не суммируются. src/DeepSpaceSaga.Contracts/TacticalBattleRequests.cs:19–23 описывает строки залпа. src/DeepSpaceSaga.Engine/TacticalBattle/TacticalBattleSession.cs:116–144 проверяет весь пакет до расходов.

Прогноз не расходует RNG. Повтор команды не дублирует последствия. DB/Documentation/01-Requirements/EngineRequirements.md:44–51,132–148.

## Tests

Проект DeepSpaceSaga.Contracts.Tests. Именованные проверки запланированы.

- Ep0052Us0008Tk0001Tests.TrackRoundTrip — Сериализовать цель с Track и ловушкой, обычное воздержание и старый запрос.
- Ep0052Us0008Tk0001Tests.TrackBreak — Сравнить идентификаторы пары, бонус в п.п., причины, прежние числовые коды и старые результаты.

Из корня DSS в отдельной сессии PowerShell. Лимит 300000 мс на дерево каждого процесса с остановкой по таймауту. При ошибке завершить проверку и записать причину.

~~~powershell
$run = "D:/DeepSpaceSaga/artifacts/validation/ep-0052/8.1/$([guid]::NewGuid().ToString('N'))"
New-Item -ItemType Directory -Path $run -Force | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Contracts.Tests/DeepSpaceSaga.Contracts.Tests.csproj -c Release -m:1 -nr:false --artifacts-path "$run/build"
dotnet format whitespace src/DeepSpaceSaga.Contracts/DeepSpaceSaga.Contracts.csproj --no-restore --verify-no-changes --include src/DeepSpaceSaga.Contracts/TacticalBattleRequests.cs src/DeepSpaceSaga.Contracts/TacticalBattleSnapshot.cs
dotnet format whitespace tests/DeepSpaceSaga.Contracts.Tests/DeepSpaceSaga.Contracts.Tests.csproj --no-restore --verify-no-changes --include tests/DeepSpaceSaga.Contracts.Tests/TacticalBattle/Ep0052Us0008Tk0001Tests.cs
$dll = "$run/build/bin/DeepSpaceSaga.Contracts.Tests/release/DeepSpaceSaga.Contracts.Tests.dll"
dotnet test $dll --filter 'FullyQualifiedName=DeepSpaceSaga.Contracts.Tests.TacticalBattle.Ep0052Us0008Tk0001Tests.TrackRoundTrip|FullyQualifiedName=DeepSpaceSaga.Contracts.Tests.TacticalBattle.Ep0052Us0008Tk0001Tests.TrackBreak' --results-directory "$run" --logger "trx;LogFileName=case-0.trx"
~~~

## Definition of Done

- Выполнены все шаги в пределах 3 файлов таблицы. Выполнены проверки AC-01, AC-02, AC-03, AC-04 в части этого слоя.
- Сравнить идентификаторы пары, бонус в п.п., причины, прежние числовые коды и старые результаты. Результат воспроизводится именованным тестом.
- Сборка, форматирование и целевые тесты прошли либо исходное падение зафиксировано отдельно. Контракт, инварианты и ограничения проверены по diff.
- Все допущения записаны. Нет скрытых изменений, незакрытых блокирующих вопросов или неподтверждённых заявлений о приёмке.

## Self-containment check

Зависимости — [EP-0052-US-0007-TK-0001-aim-contract](../../EP-0052-US-0007-aimed-shot/EP-0052-US-0007-TK-0001-aim-contract/EP-0052-US-0007-TK-0001-aim-contract.md), [EP-0052-US-0007-TK-0005-aim-controls](../../EP-0052-US-0007-aimed-shot/EP-0052-US-0007-TK-0005-aim-controls/EP-0052-US-0007-TK-0005-aim-controls.md). Входы, разрешённые изменения, наблюдаемые границы и способ проверки перечислены выше. Новые имена обозначают планируемый контракт.

## Исполнение

Track, пара, накопленный бонус и код срыва опциональны. Прежние номера причин пропуска сохранены. Release build, scoped format и diff проверены. На момент публикации тесты NOT RUN до проверки US-0008.

Проверка US-0008 завершена. [Результаты по проектам, исправления и TRX](../../Tickets.md). Виза открыта.
