---
epic: EP-0051-scenario-debug-points
story: EP-0051-US-0005-aurora-points
ticket: EP-0051-US-0005-TK-0005-console-acceptance
title: "Проверка команд в рабочей сборке и изоляции публичной"
stage: implemented
approval_kind: delegated-planning
current_review: complete
layer: client
depends_on: [EP-0051-US-0005-TK-0004-branch-roundtrip]
files_touched: 2
serves: [AC-01, AC-02, AC-03]
created: 2026-12-12T08:43:58Z
revision: 1
---

# Проверка команд в рабочей сборке и изоляции публичной

## Why

Сравнить каждую из семи точек с допустимым состоянием пролога в рабочей поставке. Результат тикета — проверка команд в рабочей сборке и изоляции публичной. [История](../EP-0051-US-0005-aurora-points.md) · [Правила и таблица состояний](../../Documentation.md).

## Decisions

- «Любого одного из выживших. Все пилоты в этой засаде — андроиды, сцена учитывает выбор.»
- «12 пайков в отдельном аварийном запасе. Оба грузовых контейнера полностью свободны, потребуется новое правило хранения.»
- «По пройденному пути, включая манёвры. Топлива хватает с запасом на прямой маршрут, при долгом отклонении можно остаться без тяги.»
- «При передаче шаттла сохранить отдельную точку «После спасения». По выбору игрока повторить полёт с неё.»
- «это все. выполняй. разве что измени грузоподъемность шатла на 1 тонну двумя контейнерами по 500 кг»

Время записи в Board — 2026-12-12T08:43:58Z, UTC. Исходные решения и контекст ответов сохранены в журнале эпика.

## Assumptions

Контрольный маршрут использует заранее заданный прямой курс. Сопоставление обычной победы с эталоном проверяет структуру и инварианты, без требования повторить случайный урон. Все имена новых типов и методов ниже предложены для реализации. Предшествующие задачи — EP-0051-US-0005-TK-0004-branch-roundtrip.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj` | `src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj:317` | Проверить рекурсивное правило поставки EP-0050. Уточнить фильтры debug-материалов только при необходимости, исключить дублирование файлов и попадание Aurora в публичный пакет. |
| `tests/DeepSpaceSaga.Client.Tests/Ep0051Us0005Tk0005Tests.cs` | Новый тест в DeepSpaceSaga.Client.Tests | Проверить WorkingPackageAndPublicBoundary для AC-01, AC-02, AC-03. |

## Public API after the change

No API change. Проверяется путь от ввода в DebugConsole до подтверждения на карте, в результатах и диалоге через штатную фабрику.

## Implementation steps

1. **DeepSpaceSaga.Client.csproj** — Проверить рекурсивное правило поставки EP-0050. Уточнить фильтры debug-материалов только при необходимости, исключить дублирование файлов и попадание Aurora в публичный пакет.
2. Добавить `Ep0051Us0005Tk0005Tests.WorkingPackageAndPublicBoundary` в `tests/DeepSpaceSaga.Client.Tests/Ep0051Us0005Tk0005Tests.cs` и проверить границу этого слоя согласно сценарию ниже.

## Out of scope

Без новых заданий, автоматической стыковки и отладочного контента в публичной сборке. Не расширять изменения на другие слои и не менять штатное поведение прежнего Demo.

## Invariants

Сравнивать не только видимый кадр, но и сохранённые факты, следующий допустимый приказ и отсутствие повторных эффектов. Правила владения и повторов — `DB/Documentation/01-Requirements/EngineRequirements.md:13–19,44–51`. Условия сохранения — `DB/Documentation/01-Requirements/EngineRequirements.md:148–152`.

## Tests

Проект `DeepSpaceSaga.Client.Tests`. Именованная проверка `Ep0051Us0005Tk0005Tests.WorkingPackageAndPublicBoundary`. В чистом рабочем выводе без исходных каталогов через контроллер проверить next list и все N из разрешённых состояний, прочитать диалоги вручную и сравнить повтор с реальным полётом. В Demo нет точек. При DssPublicDemo=true сценарий, debug-команда и debug-слоты недоступны. Запуск окна остаётся владельцу.

Связанные критерии истории проверяются в части результата этого слоя. Полная проверка выполняется на собранной истории.

- **AC-01** В чистой рабочей сборке Aurora даёт ровно 7 точек, Demo — пустой список. Для 1…7 подтверждены состояние по таблице эпика, корректная локализация, повторная загрузка и ближайшее доступное действие.
- **AC-02** Пройти 4 → 5, дочитать сцену до 6, вернуться 6 → 1, перейти 1 → 7 и 7 → 6. Точки 2 и 3 читает игрок. Ветвь с другим пленником сохраняет его при next, next N возвращает эталон. Проверить также 6 → 1 → 6 без повторных эффектов.
- **AC-03** При полёте 6 → 7 состояние совпадает с контрольным маршрутом. Вход в зону не открывает стыковку. Маршрут после отклонения учитывает реальный расход, при невозможности достичь цели next не создаёт топливо. Ни один переход не меняет обычное продолжение и точку повтора.

План запуска из корня DSS после реализации истории. Изолировать профиль и данные теста в каталоге запуска. Лимит дерева процесса 300000 мс. Окно игры не запускать.

```powershell
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0051/0005-0005-' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
dotnet build src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj -c Release -m:1 -nr:false
if ($LASTEXITCODE) { throw 'Build failed' }
dotnet format tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --verify-no-changes --include tests/DeepSpaceSaga.Client.Tests/Ep0051Us0005Tk0005Tests.cs
if ($LASTEXITCODE) { throw 'Test format failed' }
foreach ($profile in @('false','true')) {
    $dir = Join-Path $run $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $test = Start-Process -FilePath dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj','-c','Release','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0051Us0005Tk0005Tests.WorkingPackageAndPublicBoundary','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx')
    if (-not $test.WaitForExit(300000)) { $test.Kill($true); throw 'Timeout' }
    if ($test.ExitCode) { throw 'Tests failed' }
    [xml]$trx = Get-Content -LiteralPath (Join-Path $dir 'focused.trx') -Raw
    if ([int]$trx.TestRun.ResultSummary.Counters.passed -lt 1) { throw 'Missing focused evidence' }
}
git diff --check HEAD -- src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj tests/DeepSpaceSaga.Client.Tests/Ep0051Us0005Tk0005Tests.cs
```

## Definition of Done

- Результат шагов воспроизводим в указанных файлах. Все AC-01, AC-02, AC-03 имеют именованную проверку в границах этого слоя.
- Проходят профильные тесты, сборка, форматирование и проверка diff. Исходные сбои при наличии зафиксированы отдельно с командами и результатами.
- Соблюдены контракт, зависимости и границы. Нет скрытого объёма или незаписанных допущений. Игровая приёмка владельцем учитывается отдельно.

## Self-containment check

Вход — EP-0051-US-0005-TK-0004-branch-roundtrip и условия выше. Разрешено 2 файлов, один слой `client`. Ожидаемое поведение и способ проверки записаны в Tests. Изменения других слоёв распределены в карте истории.

## Реализация

Проверяется реальный контроллер и безоконный SkiaWindow, включая принятие результатов, карты и сцены. Действующее рекурсивное правило csproj достаточно. Проверены границы профиля.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0005 по разделу Tests. [Реестр](../../Execution.md).
