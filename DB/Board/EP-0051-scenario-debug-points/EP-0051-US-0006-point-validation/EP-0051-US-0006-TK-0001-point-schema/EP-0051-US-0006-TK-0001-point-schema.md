---
epic: EP-0051-scenario-debug-points
story: EP-0051-US-0006-point-validation
ticket: EP-0051-US-0006-TK-0001-point-schema
title: "Чтение и проверка локальных рецептов"
stage: implemented
approval_kind: delegated-planning
current_review: complete
layer: engine
depends_on: [EP-0050-US-0006-TK-0003-author-check]
files_touched: 3
serves: [AC-01, AC-02]
created: 2026-12-12T08:43:58Z
revision: 1
---

# Чтение и проверка локальных рецептов

## Why

Сценарист хранит точки вместе с выбранным сценарием и понимает причину отказа до переключения мира. Результат тикета — чтение и проверка локальных рецептов. [История](../EP-0051-US-0006-point-validation.md) · [Правила и таблица состояний](../../Documentation.md).

## Decisions

- «первый бой. я не хочу каждый раз его проходить. в сценарии должна быть команда некст для консоли которая доводит сценарий до новой точки. в нашем случае первый некст - все дроны врага уничтожены доступен 1 пленный. Эти точки сценария нужно продумать и хранить в сценарии»
- «Все диалоги и сценарные скрипты нужно перенести в папку сценария»

Время записи в Board — 2026-12-12T08:43:58Z, UTC. Исходные решения и контекст ответов сохранены в журнале эпика.

## Assumptions

Формат v1 поддерживает линейную последовательность контрольных рубежей. Возврат по номеру является новой командой, не ребром сценарного графа. Все имена новых типов и методов ниже предложены для реализации. Предшествующие задачи — EP-0050-US-0006-TK-0003-author-check.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/Content/ScenarioPointCatalog.cs` | Новый файл | Определить неизменяемую модель v1 и проверять номер, тип рецепта, аргументы, границы маршрута и локальные ссылки. |
| `src/DeepSpaceSaga.Engine/Content/ScenarioPointReader.cs` | Новый файл | Разрешить относительный путь внутри каталога сценария, исключить соседние папки и дубликаты полей. Возвращать путь, индекс и ошибочное поле. |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0051Us0006Tk0001Tests.cs` | Новый тест в DeepSpaceSaga.Engine.Tests | Проверить ValidAndMalformedCatalog для AC-01, AC-02. |

## Public API after the change

Внутри Engine `ScenarioPointReader.Read(root, manifest, story, locales) → ScenarioPointCatalog`. В `ScenarioContent.json` необязательная `debugPoints` ведёт к JSON `{version:1,scenarioId,storyVersion,seed,points:[{number,nodeId,when,titleKey,descriptionKey,recipe:[{op,args}]}]}`. Разрешить только операции `victory`, `capture`, `dialogue`, `advanceMotion`, `approach`. Аргументы типизированы, очередность этапов линейна. В тестовой истории допустим переход по локальному ребру через `dialogue`. В каждый элемент добавить `when` со значением `nodeEntry`, `resultsOpen` или `arrivalReached`. Уникален составной ключ `(nodeId, when)`. Узлы входа на шаттл и прибытия могут совпасть. Номер, способ входа и подписи должны различаться. Цикл запрещён в зависимостях воспроизведения, штатные ожидающие выбора циклы в истории остаются допустимыми.

## Implementation steps

1. **ScenarioPointCatalog.cs** — Определить неизменяемую модель v1 и проверять номер, тип рецепта, аргументы, границы маршрута и локальные ссылки.
2. **ScenarioPointReader.cs** — Разрешить относительный путь внутри каталога сценария, исключить соседние папки и дубликаты полей. Возвращать путь, индекс и ошибочное поле.
3. Добавить `Ep0051Us0006Tk0001Tests.ValidAndMalformedCatalog` в `tests/DeepSpaceSaga.Engine.Tests/Ep0051Us0006Tk0001Tests.cs` и проверить границу этого слоя согласно сценарию ниже.

## Out of scope

Без редактирования из игры и сохранения произвольного кода в рецептах. Не расширять изменения на другие слои и не менять штатное поведение прежнего Demo.

## Invariants

Ошибки каталога обнаруживаются до замены мира. Данные соседа не могут исправить отсутствующую ссылку. Правила владения и повторов — `DB/Documentation/01-Requirements/EngineRequirements.md:13–19,44–51`. Условия сохранения — `DB/Documentation/01-Requirements/EngineRequirements.md:148–152`.

## Tests

Проект `DeepSpaceSaga.Engine.Tests`. Именованная проверка `Ep0051Us0006Tk0001Tests.ValidAndMalformedCatalog`. Таблица валидного набора, отсутствующей ссылки, пропущенного номера, двух одинаковых номеров, неизвестного op, цикла, чужого пути и неверной локали. Проверить порядок и точный источник ошибки.

Связанные критерии истории проверяются в части результата этого слоя. Полная проверка выполняется на собранной истории.

- **AC-01** В сценарии без ссылки список пуст. Ссылка на валидный локальный файл открывает только свои точки в порядке 1…N, включая локализованные названия и описания.
- **AC-02** Дубликат, пропуск, неизвестные узел, рецепт или версия, выход из корня, цикл, отсутствующая локализация либо файл отклоняются с диагностикой пути и поля. Действующая сессия и слоты не заменены.

План запуска из корня DSS после реализации истории. Изолировать профиль и данные теста в каталоге запуска. Лимит дерева процесса 300000 мс. Окно игры не запускать.

```powershell
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0051/0006-0001-' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
dotnet build src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj -c Release -m:1 -nr:false
if ($LASTEXITCODE) { throw 'Build failed' }
dotnet format tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj --verify-no-changes --include tests/DeepSpaceSaga.Engine.Tests/Ep0051Us0006Tk0001Tests.cs
if ($LASTEXITCODE) { throw 'Test format failed' }
dotnet format src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj --verify-no-changes --include src/DeepSpaceSaga.Engine/Content/ScenarioPointCatalog.cs src/DeepSpaceSaga.Engine/Content/ScenarioPointReader.cs
if ($LASTEXITCODE) { throw 'Format failed' }
foreach ($profile in @('false')) {
    $dir = Join-Path $run $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $test = Start-Process -FilePath dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj','-c','Release','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0051Us0006Tk0001Tests.ValidAndMalformedCatalog','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx')
    if (-not $test.WaitForExit(300000)) { $test.Kill($true); throw 'Timeout' }
    if ($test.ExitCode) { throw 'Tests failed' }
    [xml]$trx = Get-Content -LiteralPath (Join-Path $dir 'focused.trx') -Raw
    if ([int]$trx.TestRun.ResultSummary.Counters.passed -lt 1) { throw 'Missing focused evidence' }
}
git diff --check HEAD -- src/DeepSpaceSaga.Engine/Content/ScenarioPointCatalog.cs src/DeepSpaceSaga.Engine/Content/ScenarioPointReader.cs tests/DeepSpaceSaga.Engine.Tests/Ep0051Us0006Tk0001Tests.cs
```

## Definition of Done

- Результат шагов воспроизводим в указанных файлах. Все AC-01, AC-02 имеют именованную проверку в границах этого слоя.
- Проходят профильные тесты, сборка, форматирование и проверка diff. Исходные сбои при наличии зафиксированы отдельно с командами и результатами.
- Соблюдены контракт, зависимости и границы. Нет скрытого объёма или незаписанных допущений. Игровая приёмка владельцем учитывается отдельно.

## Self-containment check

Вход — EP-0050-US-0006-TK-0003-author-check и условия выше. Разрешено 3 файлов, один слой `engine`. Ожидаемое поведение и способ проверки записаны в Tests. Изменения других слоёв распределены в карте истории.

## Реализация

Чтение локального каталога проверяет тип операции и аргументы, индексы, уникальность пары события и узла, обе локали и границы каталога. Рецепты выполняются линейно, произвольные переходы и циклы не представлены.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0006 по разделу Tests. [Реестр](../../Execution.md).
