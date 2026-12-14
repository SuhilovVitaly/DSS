---
epic: EP-0052-movement-forecast
story: EP-0052-US-0012-battle-tempo
ticket: EP-0052-US-0012-TK-0002-approach-state
title: "Остановить сближение по первому решению или обстрелу носителя"
stage: implemented
approval_kind: workflow
layer: client
depends_on: [EP-0052-US-0012-TK-0001-tempo-labels, EP-0052-US-0010-TK-0003-rear-display]
files_touched: 4
serves: [AC-01, AC-02, AC-03, AC-04, AC-05]
created: 2026-12-12T20:34:17Z
revision: 1
---

# Остановить сближение по первому решению или обстрелу носителя

## Why

[История](../EP-0052-US-0012-battle-tempo.md) · Ускоренное сближение. Остановить сближение по первому решению или обстрелу носителя.

- AC-01 · Запуск доступен только при планировании движения. Сравнить несколько ходов с ручным подтверждением тех же предложений при одинаковом начальном состоянии. Позиции, инициатива, восстановление сознания, журнал боевых событий, расход, исход и последовательность случайных чисел совпадают.
- AC-02 · После каждого подтверждённого движения проверить фазу. Есть выстрел своего дрона или угроза своему дрону — остановиться до выбора огня, в том числе если доступна только защита. Не выбирать цель, защиту, сопровождение или прицел за игрока.
- AC-03 · Если возможен только обстрел своего носителя, разрешить штатный автоматический залп, показать результат и остановиться до следующего движения, даже при промахе или поглощении. Пустой автоматический залп без выстрелов сам по себе сближение не прерывает.
- AC-04 · При ручной остановке дождаться ответа на уже отправленный ход, не отправлять следующий. Проверить двойной запуск, отказ команды, запоздалый ответ, потерю фокуса, смену боя и завершение по лимиту ходов. Повторный запуск требует действия игрока.
- AC-05 · На двух вражеских носителях и в сюжетной засаде действуют штатные исходы, самоуничтожение, результаты, выбор пленного и награды. Ускорение не вызывает отладочный пропуск и не подтверждает результаты.

## Decisions

- 2026-12-12T20:18:40Z · D8 · «После движения при первой фазе выбора огня. Разрешить автоматический обстрел носителя по действующим правилам, затем остановиться.»
- 2026-12-12T20:18:40Z · D9 · «Убрать отход и сдачу из эпика. Оставить только ускоренное сближение.»

## Assumptions

Проверять штатную проекцию экрана на подтверждённой ревизии. Для локальных проверок использовать headless-фикстуру без запуска окна.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/ApproachController.cs | Новый файл | Автомат состояний запуска, ожидания ответа и остановки |
| src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalBattleScreen.cs | src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalBattleScreen.cs:115–154,300–343,445–457 — Подготовка кадра, запросов и принятого ответа, сброс ввода | Привязка к принятому ходу, отмене и сбросу |
| src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalBattleOrders.cs | src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalBattleOrders.cs:43–67,93–120,154–168 — Черновики выбранного крыла и EditedOrders | Проверить отличие от исходных предложений |
| tests/DeepSpaceSaga.Client.Tests/TacticalBattle/Ep0052Us0012Tk0002Tests.cs | Новый тестовый файл | StopMatrix, LateResponse |

## Public API after the change

No API change. Внутренние переходы Idle → Ready → Waiting → Ready либо Idle, при отмене в ожидании запретить следующую отправку.

## Implementation steps

1. Разрешить старт только для текущего Move без ручных отличий, возврата и сопровождения. Один запрос на принятую ревизию. Сопоставлять ответ по бою, ID команды и ревизии.
2. Остановить при Fire, Over, ошибке или фактической стрельбе по носителю, включая промах и поглощение. Для Move → Move смотреть выстрелы именно этого автоматического залпа. Пустой залп пропускать.
3. При сбросе, смене экрана или остановке запрещать продолжение. Уже отправленный запрос обрабатывается обычным путём. Не принимать старый ответ за разрешение следующего шага.

## Out of scope

Отход, капитуляция, изменение скорости мира, отладочная победа и самостоятельный выбор огня. Другие слои и файлы не входят в этот тикет.

## Invariants

Одновременно отправлено максимум одно движение. Обстрел только носителя останавливает режим после разрешения, даже если урона нет. src/DeepSpaceSaga.Engine/TacticalBattle/TacticalBattleSession.cs:100–115 разрешает залп автоматически без своего выстрела и угрозы своему дрону. Движение направляется через src/DeepSpaceSaga.Client/UI/SkiaWindow.cs:1159–1176.

Прогноз не расходует RNG. Повтор команды не дублирует последствия. DB/Documentation/01-Requirements/EngineRequirements.md:44–51,132–148.

## Tests

Проект DeepSpaceSaga.Client.Tests. Именованные проверки запланированы.

- Ep0052Us0012Tk0002Tests.StopMatrix — Сравнить Fire только с защитой, пустой автоматический залп, выстрелы по носителю с нулевым уроном, победу и лимит ходов.
- Ep0052Us0012Tk0002Tests.LateResponse — Двойной старт, остановка до и после отправки, потеря фокуса и ответ старой сессии не отправляют следующий ход.

Из корня DSS в отдельной сессии PowerShell. Лимит 300000 мс на дерево каждого процесса с остановкой по таймауту. При ошибке завершить проверку и записать причину.

~~~powershell
$run = "D:/DeepSpaceSaga/artifacts/validation/ep-0052/12.2/$([guid]::NewGuid().ToString('N'))"
New-Item -ItemType Directory -Path $run -Force | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -c Release -m:1 -nr:false --artifacts-path "$run/build"
dotnet format whitespace src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj --no-restore --verify-no-changes --include src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/ApproachController.cs src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalBattleScreen.cs src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalBattleOrders.cs
dotnet format whitespace tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --no-restore --verify-no-changes --include tests/DeepSpaceSaga.Client.Tests/TacticalBattle/Ep0052Us0012Tk0002Tests.cs
$dll = "$run/build/bin/DeepSpaceSaga.Client.Tests/release/DeepSpaceSaga.Client.Tests.dll"
dotnet test $dll --filter 'FullyQualifiedName=DeepSpaceSaga.Client.Tests.TacticalBattle.Ep0052Us0012Tk0002Tests.StopMatrix|FullyQualifiedName=DeepSpaceSaga.Client.Tests.TacticalBattle.Ep0052Us0012Tk0002Tests.LateResponse' --results-directory "$run" --logger "trx;LogFileName=case-0.trx"
~~~

## Definition of Done

- Выполнены все шаги в пределах 4 файлов таблицы. Выполнены проверки AC-01, AC-02, AC-03, AC-04, AC-05 в части этого слоя.
- Двойной старт, остановка до и после отправки, потеря фокуса и ответ старой сессии не отправляют следующий ход. Результат воспроизводится именованным тестом.
- Сборка, форматирование и целевые тесты прошли либо исходное падение зафиксировано отдельно. Контракт, инварианты и ограничения проверены по diff.
- Все допущения записаны. Нет скрытых изменений, незакрытых блокирующих вопросов или неподтверждённых заявлений о приёмке.

## Self-containment check

Зависимости — [EP-0052-US-0012-TK-0001-tempo-labels](../EP-0052-US-0012-TK-0001-tempo-labels/EP-0052-US-0012-TK-0001-tempo-labels.md), [EP-0052-US-0010-TK-0003-rear-display](../../EP-0052-US-0010-rear-outcomes/EP-0052-US-0010-TK-0003-rear-display/EP-0052-US-0010-TK-0003-rear-display.md). Входы, разрешённые изменения, наблюдаемые границы и способ проверки перечислены выше. Новые имена обозначают планируемый контракт.

## Исполнение

Переход разрешён только после принятого Move с пустым автоматическим залпом. Нулевая потеря при попадании, поглощении или промахе не даёт права продолжать. Release build, scoped format и diff проверены. На момент публикации тесты NOT RUN до проверки US-0012.

Проверка US-0012 завершена. [Результаты по проектам, исправления и TRX](../../Tickets.md). Виза открыта.
