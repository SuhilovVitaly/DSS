---
epic: EP-0052-movement-forecast
story: EP-0052-US-0005-salvo-outcomes
ticket: EP-0052-US-0005-TK-0002-forecast-rules
title: "Передавать версию правил расчёта и параметры прогноза"
stage: implemented
approval_kind: workflow
layer: contracts
depends_on: []
files_touched: 2
serves: [AC-01, AC-06, AC-07]
created: 2026-12-12T20:34:17Z
revision: 1
---

# Передавать версию правил расчёта и параметры прогноза

## Why

[История](../EP-0052-US-0005-salvo-outcomes.md) · Три исхода залпа по дрону. Передавать версию правил расчёта и параметры прогноза.

- AC-01 · Для выбранного активного дрона исходы определяются по остатку корпуса. Порог отключения равен целой части произведения максимального корпуса на долю из правил. Для 55 и 30% порог равен 16, при 17 цель остаётся в строю.
- AC-06 · Подпись явно оговаривает, что назначенные стрелки могут действовать в своих слотах, бой продолжается, скрытая защита врага не включена. Промах и поглощение сохраняют состояние цели. Ни один исход не подглядывается из ленты результатов.
- AC-07 · Смена порядка с разным пробитием меняет распределение согласно оставшейся броне. После включения US-0007/0008/0010 повторить с изменённой точностью и уроном. В каждой ветви использовать состояние непосредственно перед выстрелом.

## Decisions

- 2026-12-12T20:18:40Z · D10 · «Оставить все прежние диапазоны и исключить US-0011.»

## Assumptions

Расширения добавляются через init-свойства. Отсутствующие значения при десериализации не включают новые режимы.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| src/DeepSpaceSaga.Contracts/TacticalBattleSnapshot.cs | src/DeepSpaceSaga.Contracts/TacticalBattleSnapshot.cs:6–26,51–125 — Состояния, параметры и строки выстрелов | Дополнить правила снимка без изменения позиционных конструкторов |
| tests/DeepSpaceSaga.Contracts.Tests/TacticalBattle/Ep0052Us0005Tk0002Tests.cs | Новый тестовый файл | RulesRoundTrip, LegacyForecast |

## Public API after the change

Предложены TacticalForecastRules.Modifiers: TacticalModifierRules? и RearWeighted: bool = false. TacticalModifierRules содержит double RearKillWeight, RearDisableWeight, AimSpeedFraction, AimTurn, AimBonus, AimDamageFactor, TrackTurn, TrackStep, TrackCap, RecoveryRadius.

## Implementation steps

1. Добавить неизменяемые параметры без зависимостей на Engine и Motion. Задокументировать доли, градусы, процентные пункты и единицы дистанции.
2. Различать наличие параметров и включение нового кормового распределения. Для отсутствующих полей сохранить чтение старой записи и прежний смысл RearKillChance. Значения по умолчанию не добавлять в старый JSON.

## Out of scope

Смена базового урона и раскрытие вражеской защиты. Новые режимы начинают влиять на прогноз только вместе с соответствующими историями. Другие слои и файлы не входят в этот тикет.

## Invariants

Шансы дают единицу до округления. Выбывшая ветвь сохраняет вес, дальнейшие атаки по ней исключены. src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalSalvoForecast.cs:8–66 объединяет выбытия. src/DeepSpaceSaga.Motion/TacticalBattle/TacticalDamageMath.cs:3–14 определяет порог и броню.

Прогноз не расходует RNG. Повтор команды не дублирует последствия. DB/Documentation/01-Requirements/EngineRequirements.md:44–51,132–148.

## Tests

Проект DeepSpaceSaga.Contracts.Tests. Именованные проверки запланированы.

- Ep0052Us0005Tk0002Tests.RulesRoundTrip — Перенести набор параметров и флаг через JSON в обе стороны, проверить значения и сохранность прочих полей.
- Ep0052Us0005Tk0002Tests.LegacyForecast — Загрузить прежнюю запись без расширений и подтвердить отсутствие выдуманного нового режима.

Из корня DSS в отдельной сессии PowerShell. Лимит 300000 мс на дерево каждого процесса с остановкой по таймауту. При ошибке завершить проверку и записать причину.

~~~powershell
$run = "D:/DeepSpaceSaga/artifacts/validation/ep-0052/5.2/$([guid]::NewGuid().ToString('N'))"
New-Item -ItemType Directory -Path $run -Force | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Contracts.Tests/DeepSpaceSaga.Contracts.Tests.csproj -c Release -m:1 -nr:false --artifacts-path "$run/build"
dotnet format whitespace src/DeepSpaceSaga.Contracts/DeepSpaceSaga.Contracts.csproj --no-restore --verify-no-changes --include src/DeepSpaceSaga.Contracts/TacticalBattleSnapshot.cs
dotnet format whitespace tests/DeepSpaceSaga.Contracts.Tests/DeepSpaceSaga.Contracts.Tests.csproj --no-restore --verify-no-changes --include tests/DeepSpaceSaga.Contracts.Tests/TacticalBattle/Ep0052Us0005Tk0002Tests.cs
$dll = "$run/build/bin/DeepSpaceSaga.Contracts.Tests/release/DeepSpaceSaga.Contracts.Tests.dll"
dotnet test $dll --filter 'FullyQualifiedName=DeepSpaceSaga.Contracts.Tests.TacticalBattle.Ep0052Us0005Tk0002Tests.RulesRoundTrip|FullyQualifiedName=DeepSpaceSaga.Contracts.Tests.TacticalBattle.Ep0052Us0005Tk0002Tests.LegacyForecast' --results-directory "$run" --logger "trx;LogFileName=case-0.trx"
~~~

## Definition of Done

- Выполнены все шаги в пределах 2 файлов таблицы. Выполнены проверки AC-01, AC-06, AC-07 в части этого слоя.
- Загрузить прежнюю запись без расширений и подтвердить отсутствие выдуманного нового режима. Результат воспроизводится именованным тестом.
- Сборка, форматирование и целевые тесты прошли либо исходное падение зафиксировано отдельно. Контракт, инварианты и ограничения проверены по diff.
- Все допущения записаны. Нет скрытых изменений, незакрытых блокирующих вопросов или неподтверждённых заявлений о приёмке.

## Self-containment check

Зависимости — none. Входы, разрешённые изменения, наблюдаемые границы и способ проверки перечислены выше. Новые имена обозначают планируемый контракт.

## Исполнение

Поля Modifiers и RearWeighted разделяют данные и активацию. Значения по умолчанию опускаются в JSON. Release build, scoped format и diff проверены. На момент публикации тесты NOT RUN до проверки US-0005.

Проверка US-0005 завершена. [Результаты по проектам, исправления и TRX](../../Tickets.md). Виза открыта.
