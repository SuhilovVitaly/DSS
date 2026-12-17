---
epic: EP-0055-navigation-commands
story: EP-0055-US-0001-orders
ticket: EP-0055-US-0001-TK-0002-flight-catalog
title: "Зарегистрировать приказ на двигателе"
stage: implemented
layer: content-data
test_project: DeepSpaceSaga.Client.Tests
depends_on: [EP-0055-US-0001-TK-0001-flight-dto]
files_touched: 5
serves: [AC-1, AC-3, AC-4]
created: 2026-12-14T16:13:12Z
previous_approval: workflow
revision: 4
approval: workflow
updated: 2026-12-17T08:47:24Z
---

# Зарегистрировать приказ на двигателе

## Why

[US-0001](../EP-0055-US-0001-orders.md) · [EP-0055](../../Documentation.md) · Входные тикеты — [EP-0055/US-0001/TK-0001](../EP-0055-US-0001-TK-0001-flight-dto/EP-0055-US-0001-TK-0001-flight-dto.md).

Как капитан, я получаю один и тот же приказ из карточки, карты или журнала при одинаковых параметрах. Я вижу текущую команду, её цель, состояние и ожидаемое завершение. Я могу снять автоматическое управление и продолжить полёт с фактической позиции. Если новый приказ отклонён, прежний сохраняется. Я различаю черновик и принятый приказ.

Оставить один вход flightOrder, без отдельных ID для быстрых действий, подменю и переходов. Проверить паритет названий семейств в RU и EN.

## Decisions

Историческое утверждение US-0001 от 2026-12-14T15:30:36Z — «подтверждаю».

[Поручение D-4](../../Documentation.md#сокращение-команд) — сократить и оптимизировать команды.

2026-12-16T07:35:30Z · «Создай все без моего утверждения и дай мне результат как саммари сторис с пояснением того что в них». Поручение относится к подготовке полного плана. Индивидуального согласования содержания не было.

2026-12-17T08:47:24Z · D-5. «Давай переделаем эпик 55 по твоим рекомендациям. Обнови все сторисы и тикеты и проверь, что нужно изменить в эпике 56 с учетом новых команд.»

## Assumptions

Граница текущей истории. У каждого игрового результата один тип приказа и один активный экземпляр. Проверить, что отказ, повтор и вызов через другой вход не порождают параллельных обработчиков. Старый Approach доступен только при загрузке ранее начатого полёта. Внутренний сценарный вызов перевести на общий автодок в US-0014 до отключения прежнего пути.

A-1. Для каждой подписи использовать общий ключ Flight.* и совпадающие аргументы в обоих словарях. Схема данных приведена в [US-0001/TK-0001](../../EP-0055-US-0001-orders/EP-0055-US-0001-TK-0001-flight-dto/EP-0055-US-0001-TK-0001-flight-dto.md).

## Code context

Пути от корня DSS. Исходные ориентиры сверены по рабочему дереву при HEAD `cb376a7fd`. Новые файлы зависимостей должны появиться к началу тикета.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/Data/Commands/Engine/commands.json` | `src/DeepSpaceSaga.Client/Data/Commands/Engine/commands.json:94` · Определения команд двигателя и Orbit | Внести единственную запись engine.flightOrder по схеме speedHold с target none для конверта |
| `src/DeepSpaceSaga.Client/Data/module-types.json` | `src/DeepSpaceSaga.Client/Data/module-types.json:20` · Список действий module.engine | Разрешить engine.flightOrder только на module.engine |
| `src/DeepSpaceSaga.Client/Data/Locale/Russian.json` | `src/DeepSpaceSaga.Client/Data/Locale/Russian.json:1` · Словарь RU | Добавить Flight.* для статусов, осей, отмены, общего отказа и недоступной цели |
| `src/DeepSpaceSaga.Client/Data/Locale/English.json` | `src/DeepSpaceSaga.Client/Data/Locale/English.json:1` · Словарь EN | Добавить тот же набор ключей и мест подстановки |
| `tests/DeepSpaceSaga.Client.Tests/Ep0055Us0001Tk0002Tests.cs` | Новый файл в этом тикете | Именованные тесты результата |

## Public API after the change

Запись commandDefinitions типа module.engine и строка в commandTypeIds. Технический ID не является отдельной кнопкой.

## Implementation steps

1. `commands.json` — Внести единственную запись engine.flightOrder по схеме speedHold с target none для конверта. Фактическая цель задаётся выбранным режимом. Сохранить старые параметры циклов. Использовать активацию без отдельного расхода энергии по образцу `src/DeepSpaceSaga.Client/Data/Commands/Engine/commands.json:122–131`, не подменяя фактический расход топлива.
2. `module-types.json` — Разрешить engine.flightOrder только на module.engine. Проверить все ссылки категории на определения и отсутствие дубликатов. Не предлагать navigation.approach для нового вызова. Сохранить определение для чтения старого слота.
3. `Russian.json` — Добавить Flight.* для статусов, осей, отмены, общего отказа и недоступной цели. Для кнопок и единиц использовать русские названия.
4. `English.json` — Добавить тот же набор ключей и мест подстановки. Сопоставить каталоги из данных Client без запуска игры.
5. `Ep0055Us0001Tk0002Tests.cs` — Добавить проверки `EngineOwnsFlightOrder`, `LegacyIdsOnce`, `LocaleKeysPaired`.
6. В пределах перечисленных файлов выполнить проверку D-5. Оставить один вход flightOrder, без отдельных ID для быстрых действий, подменю и переходов. Проверить паритет названий семейств в RU и EN. В Ep0055Us0001Tk0002Tests.cs добавить отдельный [Fact] SingleIntentLabels.

## Out of scope

Не менять правила торможения, выбора целей или сюжетных блокировок. Не изменять файлы других слоёв и нормативные документы.

## Invariants

Ключи и аргументы подстановок должны совпадать в RU и EN. Не нарушать идентичность сохранённых команд. Источник — `DB/Documentation/01-Requirements/EngineRequirements.md:157–161`.

Отмена снимает автоматическое управление. Чтобы погасить скорость, капитан использует Stop.

## Tests

Целевые критерии истории для проверки своей части результата

- **AC-1.** Выбрать объект Б, пока идёт манёвр к А. Простая смена выделения не переводит корабль на Б. Отказ по Б оставляет приказ к А. Попытка запустить снятый с панели Approach также отклоняется без замены А.
- **AC-3.** Повтор доставки того же приказа не добавляет эффекта. Новый осознанный приказ получает собственный результат. Отдельно различимы ожидание, исполнение, завершение, отмена и причина отказа.

Добавить отдельные методы [Fact] без параметров в `DeepSpaceSaga.Client.Tests.Ep0055Us0001Tk0002Tests`. Загрузить реальные JSON как данные. Проверить уникальность ключей, совпадение аргументов RU и EN и отсутствие необработанных ключей в ожидаемых строках. Ориентир для тестовой среды — `tests/DeepSpaceSaga.Client.Tests/VoyageFuelContentTests.cs:8–13`.

- **AC-4.** `SingleIntentLabels` — Оставить один вход flightOrder, без отдельных ID для быстрых действий, подменю и переходов. Проверить паритет названий семейств в RU и EN.

**Общий сценарий.** Выбрать «Встречу» в меню корабля и в «Перехвате». При одинаковой цели и параметрах запросы эквивалентны. У одного приказа один ID даже при переходе от маршрута к финальному действию. Новая попытка с несовместимым финишем не снимает принятый приказ.

Будущая проверка из корня DSS. Предел дерева процесса 300000 мс.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0055-us0001-tk0002/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:ArtifactsPath = "$run/build"
$env:UseArtifactsOutput = "true"
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -c Release --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
Get-Content -Raw -LiteralPath 'src/DeepSpaceSaga.Client/Data/Commands/Engine/commands.json' | ConvertFrom-Json -ErrorAction Stop | Out-Null
Get-Content -Raw -LiteralPath 'src/DeepSpaceSaga.Client/Data/module-types.json' | ConvertFrom-Json -ErrorAction Stop | Out-Null
Get-Content -Raw -LiteralPath 'src/DeepSpaceSaga.Client/Data/Locale/Russian.json' | ConvertFrom-Json -ErrorAction Stop | Out-Null
Get-Content -Raw -LiteralPath 'src/DeepSpaceSaga.Client/Data/Locale/English.json' | ConvertFrom-Json -ErrorAction Stop | Out-Null
dotnet format tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Client.Tests/Ep0055Us0001Tk0002Tests.cs --report "$run/format-1"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
$dll = "$run/build/bin/DeepSpaceSaga.Client.Tests/release/DeepSpaceSaga.Client.Tests.dll"
$filter = 'FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0055Us0001Tk0002Tests.EngineOwnsFlightOrder|FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0055Us0001Tk0002Tests.LegacyIdsOnce|FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0055Us0001Tk0002Tests.LocaleKeysPaired|FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0055Us0001Tk0002Tests.SingleIntentLabels'
$proc = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test',$dll,'--filter',$filter,'--results-directory',$run,'--logger','trx;LogFileName=focused.trx')
if (-not $proc.WaitForExit(300000)) { $proc.Kill($true); $proc.WaitForExit(); throw 'Timeout 300000 ms' }
if ($proc.ExitCode -ne 0) { throw 'Tests failed' }
$trx = [xml](Get-Content -Raw -LiteralPath "$run/focused.trx")
if ([int]$trx.TestRun.ResultSummary.Counters.passed -ne 4) { throw 'Missing or skipped test' }
```

## Definition of Done

- Изменения ограничены файлами из Code context. Выполнены все шаги, сохранены границы API и инварианты.
- Для AC-1, AC-3, AC-4 в пределах content-data зафиксированы ожидаемый и фактический результаты. Все именованные тесты обнаружены и прошли без пропусков.
- Сборка и проверка форматирования проходят. Исходные сбои воспроизведены и описаны отдельно, если они есть.
- Нет скрытых правок или открытых блокирующих решений. Приложены diff и путь к TRX. Проверка в игре оформляется отдельно владельцем.

## Self-containment check

Цель, исходные точки кода, разрешённые файлы, границы изменений и команды проверки перечислены выше. Входы предыдущих тикетов перечислены в зависимостях. При несовпадении базы сверить указанные символы и зафиксировать расхождение в Board.

## Исполнение

Единый конверт зарегистрирован только для двигателя. Старые идентификаторы оставлены для совместимости, доступность новых вызовов проверяется отдельно.

Release DeepSpaceSaga.Client.Tests, dotnet format whitespace --folder --include (изменённые C#), git diff --check — PASS. Тесты NOT RUN до общего прогона US-0001. Игра — оператор.

Проверка истории на 7f548998fa7e27719e091648dca991765016e2bf — PASS для 4 именованных методов. См. [реестр](../../Tickets.md). Игровая проверка открыта.

Проверка истории на 7e48b9578a1d1ac789d105df9eb557bdbb053323 — PASS для 4 именованных методов. См. [реестр](../../Tickets.md). Игровая проверка открыта.

Проверка истории на 59bc5f25b6c08671daa10a0e3212cf0e9a632192 — PASS для 4 именованных методов. См. [реестр](../../Tickets.md). Игровая проверка открыта.
