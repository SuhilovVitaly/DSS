---
epic: EP-0052-movement-forecast
story: EP-0052-US-0005-salvo-outcomes
ticket: EP-0052-US-0005-TK-0004-load-modifiers
title: "Проверить параметры при загрузке и передать их в снимок"
stage: implemented
approval_kind: workflow
layer: engine
depends_on: [EP-0052-US-0005-TK-0003-forecast-content]
files_touched: 4
serves: [AC-01, AC-06, AC-07]
created: 2026-12-12T20:34:17Z
revision: 1
---

# Проверить параметры при загрузке и передать их в снимок

## Why

[История](../EP-0052-US-0005-salvo-outcomes.md) · Три исхода залпа по дрону. Проверить параметры при загрузке и передать их в снимок.

- AC-01 · Для выбранного активного дрона исходы определяются по остатку корпуса. Порог отключения равен целой части произведения максимального корпуса на долю из правил. Для 55 и 30% порог равен 16, при 17 цель остаётся в строю.
- AC-06 · Подпись явно оговаривает, что назначенные стрелки могут действовать в своих слотах, бой продолжается, скрытая защита врага не включена. Промах и поглощение сохраняют состояние цели. Ни один исход не подглядывается из ленты результатов.
- AC-07 · Смена порядка с разным пробитием меняет распределение согласно оставшейся броне. После включения US-0007/0008/0010 повторить с изменённой точностью и уроном. В каждой ветви использовать состояние непосредственно перед выстрелом.

## Decisions

- 2026-12-12T20:18:40Z · D10 · «Оставить все прежние диапазоны и исключить US-0011.»

## Assumptions

Применять правила экземпляра боя. Сценарии проверки строить с фиксированным начальным состоянием и воспроизводимой последовательностью команд.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| src/DeepSpaceSaga.Engine/TacticalBattle/Content/TacticalBattleContentLoader.cs | src/DeepSpaceSaga.Engine/TacticalBattle/Content/TacticalBattleContentLoader.cs:22–34,166–185,223–248 — Строгая загрузка и проверки каталога | Чтение соседнего TacticalForecast.json и строгая проверка |
| src/DeepSpaceSaga.Engine/TacticalBattle/Content/TacticalBattleDefinitions.cs | src/DeepSpaceSaga.Engine/TacticalBattle/Content/TacticalBattleDefinitions.cs:5–22 — Схемы боевых правил | Хранение параметров в загруженных правилах |
| src/DeepSpaceSaga.Engine/TacticalBattle/TacticalBattleSnapshotBuilder.cs | src/DeepSpaceSaga.Engine/TacticalBattle/TacticalBattleSnapshotBuilder.cs:15–39,59–145 — Снимки единиц, список целей, угроз и правил | Перенос в TacticalForecastRules |
| tests/DeepSpaceSaga.Engine.Tests/TacticalBattle/Ep0052Us0005Tk0004Tests.cs | Новый тестовый файл | RejectBadTuning, PublishModifiers |

## Public API after the change

No API change. Производитель Modifiers в снимке. До подключения US-0010 RearWeighted остаётся false.

## Implementation steps

1. Загрузить ровно соседний Data/TacticalForecast.json по пути каталога без поиска в текущем рабочем каталоге. Сохранить прежнюю строгую форму rules.json. Проверить регистр ключей, пропуски, дубликаты, неизвестные поля и конечность.
2. Проверить положительность весов, радиуса и шага, доли в 0…1, углы в 0…180, бонусы в 0…100 и cap ≥ step. При ошибке вернуть диагностику файла и поля до начала боя.
3. Закрепить проверенные значения за каталогом и передавать их без пересчёта. Изолированная старая фикстура без файла остаётся читаемой с отсутствующим расширением. Для поставляемого каталога проверить наличие файла тестом.

## Out of scope

Смена базового урона и раскрытие вражеской защиты. Новые режимы начинают влиять на прогноз только вместе с соответствующими историями. Другие слои и файлы не входят в этот тикет.

## Invariants

Шансы дают единицу до округления. Выбывшая ветвь сохраняет вес, дальнейшие атаки по ней исключены. src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalSalvoForecast.cs:8–66 объединяет выбытия. src/DeepSpaceSaga.Motion/TacticalBattle/TacticalDamageMath.cs:3–14 определяет порог и броню.

Прогноз не расходует RNG. Повтор команды не дублирует последствия. DB/Documentation/01-Requirements/EngineRequirements.md:44–51,132–148.

## Tests

Проект DeepSpaceSaga.Engine.Tests. Именованные проверки запланированы.

- Ep0052Us0005Tk0004Tests.RejectBadTuning — Испорченный и неполный объект, неверные единицы и неизвестный ключ отвергаются. Исходный каталог и состояние боя не изменяются.
- Ep0052Us0005Tk0004Tests.PublishModifiers — Проверить значения реального каталога через снимок, отсутствие активации нового урона, совместимость изолированного V4 и отсутствие чтений из рендера.

Из корня DSS в отдельной сессии PowerShell. Лимит 300000 мс на дерево каждого процесса с остановкой по таймауту. При ошибке завершить проверку и записать причину.

~~~powershell
$run = "D:/DeepSpaceSaga/artifacts/validation/ep-0052/5.4/$([guid]::NewGuid().ToString('N'))"
New-Item -ItemType Directory -Path $run -Force | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj -c Release -m:1 -nr:false --artifacts-path "$run/build"
dotnet format whitespace src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj --no-restore --verify-no-changes --include src/DeepSpaceSaga.Engine/TacticalBattle/Content/TacticalBattleContentLoader.cs src/DeepSpaceSaga.Engine/TacticalBattle/Content/TacticalBattleDefinitions.cs src/DeepSpaceSaga.Engine/TacticalBattle/TacticalBattleSnapshotBuilder.cs
dotnet format whitespace tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj --no-restore --verify-no-changes --include tests/DeepSpaceSaga.Engine.Tests/TacticalBattle/Ep0052Us0005Tk0004Tests.cs
$dll = "$run/build/bin/DeepSpaceSaga.Engine.Tests/release/DeepSpaceSaga.Engine.Tests.dll"
dotnet test $dll --filter 'FullyQualifiedName=DeepSpaceSaga.Engine.Tests.TacticalBattle.Ep0052Us0005Tk0004Tests.RejectBadTuning|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.TacticalBattle.Ep0052Us0005Tk0004Tests.PublishModifiers' --results-directory "$run" --logger "trx;LogFileName=case-0.trx"
~~~

## Definition of Done

- Выполнены все шаги в пределах 4 файлов таблицы. Выполнены проверки AC-01, AC-06, AC-07 в части этого слоя.
- Проверить значения реального каталога через снимок, отсутствие активации нового урона, совместимость изолированного V4 и отсутствие чтений из рендера. Результат воспроизводится именованным тестом.
- Сборка, форматирование и целевые тесты прошли либо исходное падение зафиксировано отдельно. Контракт, инварианты и ограничения проверены по diff.
- Все допущения записаны. Нет скрытых изменений, незакрытых блокирующих вопросов или неподтверждённых заявлений о приёмке.

## Self-containment check

Зависимости — [EP-0052-US-0005-TK-0003-forecast-content](../EP-0052-US-0005-TK-0003-forecast-content/EP-0052-US-0005-TK-0003-forecast-content.md). Входы, разрешённые изменения, наблюдаемые границы и способ проверки перечислены выше. Новые имена обозначают планируемый контракт.

## Исполнение

Загрузка из соседнего файла, строгие ключи, диапазоны и публикация неизменяемого набора. Старые изолированные каталоги допускают отсутствие файла. Release build, scoped format и diff проверены. На момент публикации тесты NOT RUN до проверки US-0005.

Проверка US-0005 завершена. [Результаты по проектам, исправления и TRX](../../Tickets.md). Виза открыта.
