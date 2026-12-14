---
epic: EP-0052-movement-forecast
story: EP-0052-US-0008-target-tracking
ticket: EP-0052-US-0008-TK-0004-track-replay
title: "Согласовать сопровождение с лентой выстрелов и результатом"
stage: implemented
approval_kind: workflow
layer: client
depends_on: [EP-0052-US-0008-TK-0003-track-card]
files_touched: 9
serves: [AC-01, AC-02, AC-03, AC-04]
created: 2026-12-12T20:34:17Z
revision: 1
---

# Согласовать сопровождение с лентой выстрелов и результатом

## Why

[История](../EP-0052-US-0008-target-tracking.md) · Сопровождение цели вместо выстрела. Согласовать сопровождение с лентой выстрелов и результатом.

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
| src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalSalvoForecast.cs | src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalSalvoForecast.cs:8–66 — Условная очередь попаданий и состояния брони | Исключить сопровождение при сохранённой цели |
| src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/BattleMapRenderer.FireTemplates.cs | src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/BattleMapRenderer.FireTemplates.cs:323–336 — Отбор назначенных атак Tabletop | Не рисовать выстрел или расход |
| src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/BattleLogFormatter.cs | src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/BattleLogFormatter.cs:31–36 — Формат результатов и кормового события | Вывести причину Tracking и срыв |
| src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/PilotCardSalvoBlock.cs | src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/PilotCardSalvoBlock.cs:7–22 — Вывод факторов подтверждённого выстрела | Показать фактический режим и применённый бонус |
| tests/DeepSpaceSaga.Client.Tests/TacticalBattle/Ep0052Us0008Tk0004Tests.cs | Новый тестовый файл | TrackingIsNotShot, TrackReplay |
| src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/BattleMapRenderer.Fire.cs | стр. 1 | Отфильтровать Track во всех представлениях и показать подтверждённый пропуск без выстрелов |
| src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/PilotCardModel.cs | стр. 1 | Отфильтровать Track во всех представлениях и показать подтверждённый пропуск без выстрелов |
| src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalBattleForecastTab.cs | стр. 1 | Отфильтровать Track во всех представлениях и показать подтверждённый пропуск без выстрелов |
| src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalBattleResults.cs | стр. 1 | Отфильтровать Track во всех представлениях и показать подтверждённый пропуск без выстрелов |

Расширение по §3. Отфильтровать Track во всех представлениях и показать подтверждённый пропуск без выстрелов.

## Public API after the change

No API change.

## Implementation steps

1. Отфильтровать Track из расчёта и шаблонов обычного огня при наличии TargetId. Если других стрелков нет, снять прогноз залпа.
2. В карточке результата и журнале различить сопровождение, отказ, сорванное действие и реальный прицельный выстрел. Отобразить CommandBonus из подтверждённого шага.
3. Сверить обычный путь через локальную сессию и повтор без показа будущих шагов.

## Out of scope

Сопровождение для ИИ, бесплатное накопление за обычный отказ, перенос между боями. Другие слои и файлы не входят в этот тикет.

## Invariants

Серия принадлежит одной паре в текущем бою. Сопровождение не считается выстрелом. Бонусы прицела и сопровождения не суммируются. src/DeepSpaceSaga.Contracts/TacticalBattleRequests.cs:19–23 описывает строки залпа. src/DeepSpaceSaga.Engine/TacticalBattle/TacticalBattleSession.cs:116–144 проверяет весь пакет до расходов.

Прогноз не расходует RNG. Повтор команды не дублирует последствия. DB/Documentation/01-Requirements/EngineRequirements.md:44–51,132–148.

## Tests

Проект DeepSpaceSaga.Client.Tests. Именованные проверки запланированы.

- Ep0052Us0008Tk0004Tests.TrackingIsNotShot — Проверить отсутствие лишнего выстрела, расхода и ленты при сопровождении, в том числе вместе с ловушкой.
- Ep0052Us0008Tk0004Tests.TrackReplay — Повторить два сопровождения и выстрел, сравнить подписи, расходы и отсутствие второго начисления.

Из корня DSS в отдельной сессии PowerShell. Лимит 300000 мс на дерево каждого процесса с остановкой по таймауту. При ошибке завершить проверку и записать причину.

~~~powershell
$run = "D:/DeepSpaceSaga/artifacts/validation/ep-0052/8.4/$([guid]::NewGuid().ToString('N'))"
New-Item -ItemType Directory -Path $run -Force | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -c Release -m:1 -nr:false --artifacts-path "$run/build"
dotnet format whitespace src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj --no-restore --verify-no-changes --include src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalSalvoForecast.cs src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/BattleMapRenderer.FireTemplates.cs src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/BattleLogFormatter.cs src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/PilotCardSalvoBlock.cs
dotnet format whitespace tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --no-restore --verify-no-changes --include tests/DeepSpaceSaga.Client.Tests/TacticalBattle/Ep0052Us0008Tk0004Tests.cs
$dll = "$run/build/bin/DeepSpaceSaga.Client.Tests/release/DeepSpaceSaga.Client.Tests.dll"
dotnet test $dll --filter 'FullyQualifiedName=DeepSpaceSaga.Client.Tests.TacticalBattle.Ep0052Us0008Tk0004Tests.TrackingIsNotShot|FullyQualifiedName=DeepSpaceSaga.Client.Tests.TacticalBattle.Ep0052Us0008Tk0004Tests.TrackReplay' --results-directory "$run" --logger "trx;LogFileName=case-0.trx"
~~~

## Definition of Done

- Выполнены все шаги в пределах 5 файлов таблицы. Выполнены проверки AC-01, AC-02, AC-03, AC-04 в части этого слоя.
- Повторить два сопровождения и выстрел, сравнить подписи, расходы и отсутствие второго начисления. Результат воспроизводится именованным тестом.
- Сборка, форматирование и целевые тесты прошли либо исходное падение зафиксировано отдельно. Контракт, инварианты и ограничения проверены по diff.
- Все допущения записаны. Нет скрытых изменений, незакрытых блокирующих вопросов или неподтверждённых заявлений о приёмке.

## Self-containment check

Зависимости — [EP-0052-US-0008-TK-0003-track-card](../EP-0052-US-0008-TK-0003-track-card/EP-0052-US-0008-TK-0003-track-card.md). Входы, разрешённые изменения, наблюдаемые границы и способ проверки перечислены выше. Новые имена обозначают планируемый контракт.

## Исполнение

Планы и линия залпа исключают Track. Итог чётко различает подтверждённый пропуск и модифицированный выстрел, включая промах. Release build, scoped format и diff проверены. На момент публикации тесты NOT RUN до проверки US-0008.

Проверка US-0008 завершена. [Результаты по проектам, исправления и TRX](../../Tickets.md). Виза открыта.
