---
epic: EP-0052-movement-forecast
story: EP-0052-US-0012-battle-tempo
ticket: EP-0052-US-0012-TK-0001-tempo-labels
title: "Подписать ускорение и риск автоматического обстрела"
stage: implemented
approval_kind: workflow
layer: content-data
depends_on: [EP-0052-US-0005-TK-0003-forecast-content]
files_touched: 3
serves: [AC-01, AC-02, AC-03, AC-04]
created: 2026-12-12T20:34:17Z
revision: 1
---

# Подписать ускорение и риск автоматического обстрела

## Why

[История](../EP-0052-US-0012-battle-tempo.md) · Ускоренное сближение. Подписать ускорение и риск автоматического обстрела.

- AC-01 · Запуск доступен только при планировании движения. Сравнить несколько ходов с ручным подтверждением тех же предложений при одинаковом начальном состоянии. Позиции, инициатива, восстановление сознания, журнал боевых событий, расход, исход и последовательность случайных чисел совпадают.
- AC-02 · После каждого подтверждённого движения проверить фазу. Есть выстрел своего дрона или угроза своему дрону — остановиться до выбора огня, в том числе если доступна только защита. Не выбирать цель, защиту, сопровождение или прицел за игрока.
- AC-03 · Если возможен только обстрел своего носителя, разрешить штатный автоматический залп, показать результат и остановиться до следующего движения, даже при промахе или поглощении. Пустой автоматический залп без выстрелов сам по себе сближение не прерывает.
- AC-04 · При ручной остановке дождаться ответа на уже отправленный ход, не отправлять следующий. Проверить двойной запуск, отказ команды, запоздалый ответ, потерю фокуса, смену боя и завершение по лимиту ходов. Повторный запуск требует действия игрока.

## Decisions

- 2026-12-12T20:18:40Z · D8 · «После движения при первой фазе выбора огня. Разрешить автоматический обстрел носителя по действующим правилам, затем остановиться.»
- 2026-12-12T20:18:40Z · D9 · «Убрать отход и сдачу из эпика. Оставить только ускоренное сближение.»

## Assumptions

Проверять строки по ключам и наборам подстановок в обеих локалях. Данные читать из каталога поставки.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| src/DeepSpaceSaga.Client/Data/Locale/Russian.json | src/DeepSpaceSaga.Client/Data/Locale/Russian.json:182,241 — Русские тексты тактического боя | Управление сближением и риск для носителя |
| src/DeepSpaceSaga.Client/Data/Locale/English.json | src/DeepSpaceSaga.Client/Data/Locale/English.json:182,241 — Английские тексты тактического боя | Английские подсказки и доступность |
| tests/DeepSpaceSaga.Client.Tests/TacticalBattle/Ep0052Us0012Tk0001Tests.cs | Новый тестовый файл | ApproachLocales, NoSkip |

## Public API after the change

Ключи TacticalBattle.Approach.* в RU и EN.

## Implementation steps

1. Подготовить Start, Stop, Waiting, CarrierRisk, ManualPlan, ReturnActive, TrackingActive и Stopped. До запуска показать возможность автоматического обстрела носителя.
2. Описать ожидание уже отправленного шага отдельно от готовности к следующему. Не обещать безопасное движение, автоматическую стрельбу игрока или изменение исхода.

## Out of scope

Отход, капитуляция, изменение скорости мира, отладочная победа и самостоятельный выбор огня. Другие слои и файлы не входят в этот тикет.

## Invariants

Одновременно отправлено максимум одно движение. Обстрел только носителя останавливает режим после разрешения, даже если урона нет. src/DeepSpaceSaga.Engine/TacticalBattle/TacticalBattleSession.cs:100–115 разрешает залп автоматически без своего выстрела и угрозы своему дрону. Движение направляется через src/DeepSpaceSaga.Client/UI/SkiaWindow.cs:1159–1176.

Прогноз не расходует RNG. Повтор команды не дублирует последствия. DB/Documentation/01-Requirements/EngineRequirements.md:44–51,132–148.

## Tests

Проект DeepSpaceSaga.Client.Tests. Именованные проверки запланированы.

- Ep0052Us0012Tk0001Tests.ApproachLocales — Проверить оба языка, риск для носителя и все причины запрета.
- Ep0052Us0012Tk0001Tests.NoSkip — Подписи не предлагают автоматическую победу, отступление или сдачу.

Из корня DSS в отдельной сессии PowerShell. Лимит 300000 мс на дерево каждого процесса с остановкой по таймауту. При ошибке завершить проверку и записать причину.

~~~powershell
$run = "D:/DeepSpaceSaga/artifacts/validation/ep-0052/12.1/$([guid]::NewGuid().ToString('N'))"
New-Item -ItemType Directory -Path $run -Force | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -c Release -m:1 -nr:false --artifacts-path "$run/build"
dotnet format whitespace tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --no-restore --verify-no-changes --include tests/DeepSpaceSaga.Client.Tests/TacticalBattle/Ep0052Us0012Tk0001Tests.cs
$dll = "$run/build/bin/DeepSpaceSaga.Client.Tests/release/DeepSpaceSaga.Client.Tests.dll"
dotnet test $dll --filter 'FullyQualifiedName=DeepSpaceSaga.Client.Tests.TacticalBattle.Ep0052Us0012Tk0001Tests.ApproachLocales|FullyQualifiedName=DeepSpaceSaga.Client.Tests.TacticalBattle.Ep0052Us0012Tk0001Tests.NoSkip' --results-directory "$run" --logger "trx;LogFileName=case-0.trx"
~~~

## Definition of Done

- Выполнены все шаги в пределах 3 файлов таблицы. Выполнены проверки AC-01, AC-02, AC-03, AC-04 в части этого слоя.
- Подписи не предлагают автоматическую победу, отступление или сдачу. Результат воспроизводится именованным тестом.
- Сборка, форматирование и целевые тесты прошли либо исходное падение зафиксировано отдельно. Контракт, инварианты и ограничения проверены по diff.
- Все допущения записаны. Нет скрытых изменений, незакрытых блокирующих вопросов или неподтверждённых заявлений о приёмке.

## Self-containment check

Зависимости — [EP-0052-US-0005-TK-0003-forecast-content](../../EP-0052-US-0005-salvo-outcomes/EP-0052-US-0005-TK-0003-forecast-content/EP-0052-US-0005-TK-0003-forecast-content.md). Входы, разрешённые изменения, наблюдаемые границы и способ проверки перечислены выше. Новые имена обозначают планируемый контракт.

## Исполнение

Оба языка различают риск до остановки, ожидание ответа, готовность и запреты особых приказов. Release build, scoped format и diff проверены. На момент публикации тесты NOT RUN до проверки US-0012.

Проверка US-0012 завершена. [Результаты по проектам, исправления и TRX](../../Tickets.md). Виза открыта.
