---
epic: EP-0052-movement-forecast
story: EP-0052-US-0006-defense-comparison
ticket: EP-0052-US-0006-TK-0001-decoy-alternatives
title: "Описать эффект ловушки при пропуске более ранних угроз"
stage: implemented
approval_kind: workflow
layer: contracts
depends_on: [EP-0052-US-0005-TK-0002-forecast-rules, EP-0052-US-0005-TK-0005-outcome-card]
files_touched: 2
serves: [AC-01, AC-02, AC-04, AC-05, AC-07]
created: 2026-12-12T20:34:17Z
revision: 1
---

# Описать эффект ловушки при пропуске более ранних угроз

## Why

[История](../EP-0052-US-0006-defense-comparison.md) · Сравнение риска при выборе защиты. Описать эффект ловушки при пропуске более ранних угроз.

- AC-01 · Для одной и двух входящих угроз показаны итоговые риски по каждому варианту с учётом очереди, брони, направления и теплового поглощения. При отсутствии возможных атак нет ложного риска.
- AC-02 · Ловушка влияет на первый фактический выстрел. Если первый стрелок пропустил очередь, эффект переходит к следующему. Заряд при подтверждении расходуется и при отсутствии выстрелов.
- AC-04 · Если первый выстрел поглощён или промахнулся, эффект ловушки уже израсходован. Если первый стрелок выбыл или его оружие заклинило до слота, пересчитать эффект для следующего, даже если в первоначальном списке для него нет готовой оценки.
- AC-05 · При исходных 60% до поглощения и поглощении 20% сравнить первый выстрел без защиты (48%), с ловушкой (32%) и при уклонении (32%). На втором выстреле при тех же условиях ловушка даёт уже 48%, уклонение сохраняет 32%. При отсутствии модуля не предлагать пуск.
- AC-07 · Сравнение не меняет приказ и не списывает ресурсы. Возможные вражеские атаки отмечены как условие расчёта.

## Decisions

Отдельных решений по тикету нет. Основание — [выбранный объём эпика](../../Documentation.md).

## Assumptions

Расширения добавляются через init-свойства. Отсутствующие значения при десериализации не включают новые режимы.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| src/DeepSpaceSaga.Contracts/TacticalBattleSnapshot.cs | src/DeepSpaceSaga.Contracts/TacticalBattleSnapshot.cs:6–26,51–125 — Состояния, параметры и строки выстрелов | Дополнительная условная оценка входящего выстрела |
| tests/DeepSpaceSaga.Contracts.Tests/TacticalBattle/Ep0052Us0006Tk0001Tests.cs | Новый тестовый файл | TwoRows, OldRow |

## Public API after the change

Предложено TacticalIncomingShotSnapshot.ChanceAsFirstWithDecoy: double? в диапазоне [0,1]. Null означает отсутствие оценки. ChanceIfDecoy сохраняет прежнее значение.

## Implementation steps

1. Задокументировать итоговый шанс после поглощения при условии, что этот выстрел стал первым фактическим. Не включать в него факт будущего пуска.
2. Добавить чтение старого снимка без поля, не сериализовать null. Отличать числовой ноль от пропуска.

## Out of scope

Автовыбор защиты, угадывание реального приказа ИИ и пересмотр стоимости уклонения. Другие слои и файлы не входят в этот тикет.

## Invariants

Пропуск сохраняет эффект. Промах и поглощение расходуют его. Заряд списывается при принятии пуска. src/DeepSpaceSaga.Engine/TacticalBattle/TacticalBattleSnapshotBuilder.cs:107–133 публикует эффект ловушки для первой строки. В src/DeepSpaceSaga.Engine/TacticalBattle/TacticalBattleSalvo.cs:153–186 его снимает фактический выстрел.

Прогноз не расходует RNG. Повтор команды не дублирует последствия. DB/Documentation/01-Requirements/EngineRequirements.md:44–51,132–148.

## Tests

Проект DeepSpaceSaga.Contracts.Tests. Именованные проверки запланированы.

- Ep0052Us0006Tk0001Tests.TwoRows — Две строки одной цели сохраняют отдельный шанс для каждой и только одну старую отметку первого.
- Ep0052Us0006Tk0001Tests.OldRow — Сравнить round-trip старого JSON, пустого поля и полного поглощения.

Из корня DSS в отдельной сессии PowerShell. Лимит 300000 мс на дерево каждого процесса с остановкой по таймауту. При ошибке завершить проверку и записать причину.

~~~powershell
$run = "D:/DeepSpaceSaga/artifacts/validation/ep-0052/6.1/$([guid]::NewGuid().ToString('N'))"
New-Item -ItemType Directory -Path $run -Force | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Contracts.Tests/DeepSpaceSaga.Contracts.Tests.csproj -c Release -m:1 -nr:false --artifacts-path "$run/build"
dotnet format whitespace src/DeepSpaceSaga.Contracts/DeepSpaceSaga.Contracts.csproj --no-restore --verify-no-changes --include src/DeepSpaceSaga.Contracts/TacticalBattleSnapshot.cs
dotnet format whitespace tests/DeepSpaceSaga.Contracts.Tests/DeepSpaceSaga.Contracts.Tests.csproj --no-restore --verify-no-changes --include tests/DeepSpaceSaga.Contracts.Tests/TacticalBattle/Ep0052Us0006Tk0001Tests.cs
$dll = "$run/build/bin/DeepSpaceSaga.Contracts.Tests/release/DeepSpaceSaga.Contracts.Tests.dll"
dotnet test $dll --filter 'FullyQualifiedName=DeepSpaceSaga.Contracts.Tests.TacticalBattle.Ep0052Us0006Tk0001Tests.TwoRows|FullyQualifiedName=DeepSpaceSaga.Contracts.Tests.TacticalBattle.Ep0052Us0006Tk0001Tests.OldRow' --results-directory "$run" --logger "trx;LogFileName=case-0.trx"
~~~

## Definition of Done

- Выполнены все шаги в пределах 2 файлов таблицы. Выполнены проверки AC-01, AC-02, AC-04, AC-05, AC-07 в части этого слоя.
- Сравнить round-trip старого JSON, пустого поля и полного поглощения. Результат воспроизводится именованным тестом.
- Сборка, форматирование и целевые тесты прошли либо исходное падение зафиксировано отдельно. Контракт, инварианты и ограничения проверены по diff.
- Все допущения записаны. Нет скрытых изменений, незакрытых блокирующих вопросов или неподтверждённых заявлений о приёмке.

## Self-containment check

Зависимости — [EP-0052-US-0005-TK-0002-forecast-rules](../../EP-0052-US-0005-salvo-outcomes/EP-0052-US-0005-TK-0002-forecast-rules/EP-0052-US-0005-TK-0002-forecast-rules.md), [EP-0052-US-0005-TK-0005-outcome-card](../../EP-0052-US-0005-salvo-outcomes/EP-0052-US-0005-TK-0005-outcome-card/EP-0052-US-0005-TK-0005-outcome-card.md). Входы, разрешённые изменения, наблюдаемые границы и способ проверки перечислены выше. Новые имена обозначают планируемый контракт.

## Исполнение

Nullable ChanceAsFirstWithDecoy позволяет отличить полное поглощение от отсутствия оценки. Release build, scoped format и diff проверены. На момент публикации тесты NOT RUN до проверки US-0006.

Проверка US-0006 завершена. [Результаты по проектам, исправления и TRX](../../Tickets.md). Виза открыта.
