---
epic: EP-0052-movement-forecast
story: EP-0052-US-0012-battle-tempo
ticket: EP-0052-US-0012-TK-0003-approach-input
title: "Подключить запуск и остановку к обычной отправке движения"
stage: implemented
approval_kind: workflow
layer: client
depends_on: [EP-0052-US-0012-TK-0002-approach-state]
files_touched: 5
serves: [AC-01, AC-02, AC-03, AC-04]
created: 2026-12-12T20:34:17Z
revision: 1
---

# Подключить запуск и остановку к обычной отправке движения

## Why

[История](../EP-0052-US-0012-battle-tempo.md) · Ускоренное сближение. Подключить запуск и остановку к обычной отправке движения.

- AC-01 · Запуск доступен только при планировании движения. Сравнить несколько ходов с ручным подтверждением тех же предложений при одинаковом начальном состоянии. Позиции, инициатива, восстановление сознания, журнал боевых событий, расход, исход и последовательность случайных чисел совпадают.
- AC-02 · После каждого подтверждённого движения проверить фазу. Есть выстрел своего дрона или угроза своему дрону — остановиться до выбора огня, в том числе если доступна только защита. Не выбирать цель, защиту, сопровождение или прицел за игрока.
- AC-03 · Если возможен только обстрел своего носителя, разрешить штатный автоматический залп, показать результат и остановиться до следующего движения, даже при промахе или поглощении. Пустой автоматический залп без выстрелов сам по себе сближение не прерывает.
- AC-04 · При ручной остановке дождаться ответа на уже отправленный ход, не отправлять следующий. Проверить двойной запуск, отказ команды, запоздалый ответ, потерю фокуса, смену боя и завершение по лимиту ходов. Повторный запуск требует действия игрока.

## Decisions

- 2026-12-12T20:18:40Z · D8 · «После движения при первой фазе выбора огня. Разрешить автоматический обстрел носителя по действующим правилам, затем остановиться.»
- 2026-12-12T20:18:40Z · D9 · «Убрать отход и сдачу из эпика. Оставить только ускоренное сближение.»

## Assumptions

Проверять штатную проекцию экрана на подтверждённой ревизии. Для локальных проверок использовать headless-фикстуру без запуска окна.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/PhasePanel.cs | src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/PhasePanel.cs:7–52 — Области кнопок и состояние фазы | Кнопки, предупреждение и причина недоступности |
| src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalBattleScreen.cs | src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalBattleScreen.cs:115–154,300–343,445–457 — Подготовка кадра, запросов и принятого ответа, сброс ввода | Приём действия, отмена и выдача события движения |
| src/DeepSpaceSaga.Client/UI/SkiaWindow.cs | src/DeepSpaceSaga.Client/UI/SkiaWindow.cs:432,643–670,852,1159–1176 — Ввод, потеря фокуса и отправка боевого события | Подача события через существующую очередь ввода |
| src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalBattleScreen.Overlay.cs | src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalBattleScreen.Overlay.cs:91–158 — Обработка команд карточки и перетаскивания | Обработать действие запуска и остановки в панели фазы |
| tests/DeepSpaceSaga.Client.Tests/TacticalBattle/Ep0052Us0012Tk0003Tests.cs | Новый тестовый файл | ApproachControls, CarrierAttackStops |

## Public API after the change

No API change. Для одного шага повторно использовать ScreenEvent.MoveTacticalBattle.

## Implementation steps

1. На панели фазы показать пуск, риск и кнопку остановки. Сохранить возможность остановить режим при ожидании ответа и анимации. Блокировать повторный старт и параллельное ручное подтверждение. Кнопка остановки должна оставаться доступной даже при Pending, не снимая блокировку прочих действий.
2. В обработке событий вне рисования получить разрешение на один шаг и выполнить тот же маршрут, что для ручного движения. Не отправлять запросы из Draw или CaptureFrame. Дождаться ответа и окончания текущего показа.
3. Гасить режим перед открытием модального окна и при смене текущего экрана. Не инициировать подтверждение залпа, результатов или команд отладки.

## Out of scope

Отход, капитуляция, изменение скорости мира, отладочная победа и самостоятельный выбор огня. Другие слои и файлы не входят в этот тикет.

## Invariants

Одновременно отправлено максимум одно движение. Обстрел только носителя останавливает режим после разрешения, даже если урона нет. src/DeepSpaceSaga.Engine/TacticalBattle/TacticalBattleSession.cs:100–115 разрешает залп автоматически без своего выстрела и угрозы своему дрону. Движение направляется через src/DeepSpaceSaga.Client/UI/SkiaWindow.cs:1159–1176.

Прогноз не расходует RNG. Повтор команды не дублирует последствия. DB/Documentation/01-Requirements/EngineRequirements.md:44–51,132–148.

## Tests

Проект DeepSpaceSaga.Client.Tests. Именованные проверки запланированы.

- Ep0052Us0012Tk0003Tests.ApproachControls — Проверить реальный маршрут команды и отмены, отсутствие лишней отправки при нескольких отрисовках и недоступность при особых приказах.
- Ep0052Us0012Tk0003Tests.CarrierAttackStops — После автоматического залпа показать результат и остаться в ручном режиме. Проверить поглощение, промах и завершение боя.

Из корня DSS в отдельной сессии PowerShell. Лимит 300000 мс на дерево каждого процесса с остановкой по таймауту. При ошибке завершить проверку и записать причину.

~~~powershell
$run = "D:/DeepSpaceSaga/artifacts/validation/ep-0052/12.3/$([guid]::NewGuid().ToString('N'))"
New-Item -ItemType Directory -Path $run -Force | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -c Release -m:1 -nr:false --artifacts-path "$run/build"
dotnet format whitespace src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj --no-restore --verify-no-changes --include src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/PhasePanel.cs src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalBattleScreen.cs src/DeepSpaceSaga.Client/UI/SkiaWindow.cs src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalBattleScreen.Overlay.cs
dotnet format whitespace tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --no-restore --verify-no-changes --include tests/DeepSpaceSaga.Client.Tests/TacticalBattle/Ep0052Us0012Tk0003Tests.cs
$dll = "$run/build/bin/DeepSpaceSaga.Client.Tests/release/DeepSpaceSaga.Client.Tests.dll"
dotnet test $dll --filter 'FullyQualifiedName=DeepSpaceSaga.Client.Tests.TacticalBattle.Ep0052Us0012Tk0003Tests.ApproachControls|FullyQualifiedName=DeepSpaceSaga.Client.Tests.TacticalBattle.Ep0052Us0012Tk0003Tests.CarrierAttackStops' --results-directory "$run" --logger "trx;LogFileName=case-0.trx"
~~~

## Definition of Done

- Выполнены все шаги в пределах 5 файлов таблицы. Выполнены проверки AC-01, AC-02, AC-03, AC-04 в части этого слоя.
- После автоматического залпа показать результат и остаться в ручном режиме. Проверить поглощение, промах и завершение боя. Результат воспроизводится именованным тестом.
- Сборка, форматирование и целевые тесты прошли либо исходное падение зафиксировано отдельно. Контракт, инварианты и ограничения проверены по diff.
- Все допущения записаны. Нет скрытых изменений, незакрытых блокирующих вопросов или неподтверждённых заявлений о приёмке.

## Self-containment check

Зависимости — [EP-0052-US-0012-TK-0002-approach-state](../EP-0052-US-0012-TK-0002-approach-state/EP-0052-US-0012-TK-0002-approach-state.md). Входы, разрешённые изменения, наблюдаемые границы и способ проверки перечислены выше. Новые имена обозначают планируемый контракт.

## Исполнение

Штатный обработчик Move через Update. CaptureFrame и рисование не отправляют приказов. Escape, сброс ввода, потеря фокуса, деактивация и ошибка гасят продолжение. Release build, scoped format и diff проверены. На момент публикации тесты NOT RUN до проверки US-0012.

Проверка US-0012 завершена. [Результаты по проектам, исправления и TRX](../../Tickets.md). Виза открыта.
