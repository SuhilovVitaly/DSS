---
epic: EP-0051-scenario-debug-points
story: EP-0051-US-0005-aurora-points
ticket: EP-0051-US-0005-TK-0001-aurora-data
title: "Проверяемые рецепты и подписи семи точек"
stage: implemented
approval_kind: delegated-planning
current_review: complete
layer: content-data
depends_on: [EP-0051-US-0004-TK-0003-battle-console, EP-0049-US-0004-TK-0004-camera-reset, EP-0049-US-0007-TK-0002-view-run, EP-0050-US-0004-TK-0002-check-package, EP-0050-US-0003-TK-0005-story-views]
files_touched: 6
serves: [AC-01, AC-02]
created: 2026-12-12T08:43:58Z
revision: 1
---

# Проверяемые рецепты и подписи семи точек

## Why

Сравнить каждую из семи точек с допустимым состоянием пролога в рабочей поставке. Результат тикета — проверяемые рецепты и подписи семи точек. [История](../EP-0051-US-0005-aurora-points.md) · [Правила и таблица состояний](../../Documentation.md).

## Decisions

- «Любого одного из выживших. Все пилоты в этой засаде — андроиды, сцена учитывает выбор.»
- «12 пайков в отдельном аварийном запасе. Оба грузовых контейнера полностью свободны, потребуется новое правило хранения.»
- «По пройденному пути, включая манёвры. Топлива хватает с запасом на прямой маршрут, при долгом отклонении можно остаться без тяги.»
- «При передаче шаттла сохранить отдельную точку «После спасения». По выбору игрока повторить полёт с неё.»
- «это все. выполняй. разве что измени грузоподъемность шатла на 1 тонну двумя контейнерами по 500 кг»

Время записи в Board — 2026-12-12T08:43:58Z, UTC. Исходные решения и контекст ответов сохранены в журнале эпика.

## Assumptions

Контрольный маршрут использует заранее заданный прямой курс. Сопоставление обычной победы с эталоном проверяет структуру и инварианты, без требования повторить случайный урон. Все имена новых типов и методов ниже предложены для реализации. Предшествующие задачи — EP-0051-US-0004-TK-0003-battle-console, EP-0049-US-0004-TK-0004-camera-reset, EP-0049-US-0007-TK-0002-view-run, EP-0050-US-0004-TK-0002-check-package, EP-0050-US-0003-TK-0005-story-views.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/Scenarios/Aurora/ScenarioContent.json` | Целевой ресурс EP-0048/0050, дополнить по месту | Связать сценарий aurora с DebugPoints/points.json в рабочем пакете. Публичный профиль не содержит этого сценария. |
| `src/DeepSpaceSaga.Client/Scenarios/Aurora/DebugPoints/points.json` | Новый файл | Записать семь рецептов v1 с нумерацией, контрольным seed старта, nodeId из истории и ожидаемыми переходами по таблице эпика. |
| `src/DeepSpaceSaga.Client/Scenarios/Aurora/Locale/Russian.json` | Целевой ресурс EP-0048/0050, дополнить по месту | Добавить семь заголовков и коротких описаний с действиями после восстановления. Не включать авторские команды в игровой журнал. |
| `src/DeepSpaceSaga.Client/Scenarios/Aurora/Locale/English.json` | Целевой ресурс EP-0048/0050, дополнить по месту | Дать соответствующие английские строки с теми же ключами, ролями и номерами. |
| `tests/DeepSpaceSaga.Client.Tests/Ep0051Us0005Tk0001Tests.cs` | Новый тест в DeepSpaceSaga.Client.Tests | Проверить SevenRecipesAndLocales для AC-01, AC-02. |
| `src/DeepSpaceSaga.Client/Scenarios/Aurora/Story/opening.json` | Существующий файл | Зарегистрировать опциональную метку rescued для состояний 6 и 7 без продолжения истории |

Расширение до реализации. Зарегистрировать опциональную метку rescued для состояний 6 и 7 без продолжения истории.

## Public API after the change

Вложенный контракт `debugPoints: "DebugPoints/points.json"` версии 1 из US6. `seed` — эталонный masterSeed сценария aurora. `recipe` каждого рубежа содержит только приращение от предыдущего. В эталонном `capture` брать единственный источник escapePod, отказавшись от необязательной добычи, затем штатно подтвердить результаты. Последовательность приращений 1…7 — завершение подготовленной засады фиксированной победой, арест и вход в допрос, выборы допроса до доклада, подтверждение доклада до карты, ход до первого кадра, подтверждения трёх кадров до спасения, подход до первого входа в радиус. Для 6 использовать `when=nodeEntry`, для 7 — `when=arrivalReached` на узле rescued.

## Implementation steps

1. **ScenarioContent.json** — Связать сценарий aurora с DebugPoints/points.json в рабочем пакете. Публичный профиль не содержит этого сценария.
2. **points.json** — Записать семь рецептов v1 с нумерацией, контрольным seed старта, nodeId из истории и ожидаемыми переходами по таблице эпика.
3. **Russian.json** — Добавить семь заголовков и коротких описаний с действиями после восстановления. Не включать авторские команды в игровой журнал.
4. **English.json** — Дать соответствующие английские строки с теми же ключами, ролями и номерами.
5. Добавить `Ep0051Us0005Tk0001Tests.SevenRecipesAndLocales` в `tests/DeepSpaceSaga.Client.Tests/Ep0051Us0005Tk0001Tests.cs` и проверить границу этого слоя согласно сценарию ниже.

## Out of scope

Без новых заданий, автоматической стыковки и отладочного контента в публичной сборке. Не расширять изменения на другие слои и не менять штатное поведение прежнего Demo.

## Invariants

Сравнивать не только видимый кадр, но и сохранённые факты, следующий допустимый приказ и отсутствие повторных эффектов. Правила владения и повторов — `DB/Documentation/01-Requirements/EngineRequirements.md:13–19,44–51`. Условия сохранения — `DB/Documentation/01-Requirements/EngineRequirements.md:148–152`.

## Tests

Проект `DeepSpaceSaga.Client.Tests`. Именованная проверка `Ep0051Us0005Tk0001Tests.SevenRecipesAndLocales`. Сверить 7 номеров и локали с манифестом и таблицей. Проверить наличие рецептов и переводов в чистом выходном каталоге рабочей сборки. Не создавать точек или ключей в Demo.

Связанные критерии истории проверяются в части результата этого слоя. Полная проверка выполняется на собранной истории.

- **AC-01** В чистой рабочей сборке Aurora даёт ровно 7 точек, Demo — пустой список. Для 1…7 подтверждены состояние по таблице эпика, корректная локализация, повторная загрузка и ближайшее доступное действие.
- **AC-02** Пройти 4 → 5, дочитать сцену до 6, вернуться 6 → 1, перейти 1 → 7 и 7 → 6. Точки 2 и 3 читает игрок. Ветвь с другим пленником сохраняет его при next, next N возвращает эталон. Проверить также 6 → 1 → 6 без повторных эффектов.

План запуска из корня DSS после реализации истории. Изолировать профиль и данные теста в каталоге запуска. Лимит дерева процесса 300000 мс. Окно игры не запускать.

```powershell
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0051/0005-0001-' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
dotnet build src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj -c Release -m:1 -nr:false
if ($LASTEXITCODE) { throw 'Build failed' }
dotnet format tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --verify-no-changes --include tests/DeepSpaceSaga.Client.Tests/Ep0051Us0005Tk0001Tests.cs
if ($LASTEXITCODE) { throw 'Test format failed' }
foreach ($profile in @('false')) {
    $dir = Join-Path $run $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $test = Start-Process -FilePath dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj','-c','Release','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0051Us0005Tk0001Tests.SevenRecipesAndLocales','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx')
    if (-not $test.WaitForExit(300000)) { $test.Kill($true); throw 'Timeout' }
    if ($test.ExitCode) { throw 'Tests failed' }
    [xml]$trx = Get-Content -LiteralPath (Join-Path $dir 'focused.trx') -Raw
    if ([int]$trx.TestRun.ResultSummary.Counters.passed -lt 1) { throw 'Missing focused evidence' }
}
git diff --check HEAD -- src/DeepSpaceSaga.Client/Scenarios/Aurora/ScenarioContent.json src/DeepSpaceSaga.Client/Scenarios/Aurora/DebugPoints/points.json src/DeepSpaceSaga.Client/Scenarios/Aurora/Locale/Russian.json src/DeepSpaceSaga.Client/Scenarios/Aurora/Locale/English.json tests/DeepSpaceSaga.Client.Tests/Ep0051Us0005Tk0001Tests.cs
```

## Definition of Done

- Результат шагов воспроизводим в указанных файлах. Все AC-01, AC-02 имеют именованную проверку в границах этого слоя.
- Проходят профильные тесты, сборка, форматирование и проверка diff. Исходные сбои при наличии зафиксированы отдельно с командами и результатами.
- Соблюдены контракт, зависимости и границы. Нет скрытого объёма или незаписанных допущений. Игровая приёмка владельцем учитывается отдельно.

## Self-containment check

Вход — EP-0051-US-0004-TK-0003-battle-console, EP-0049-US-0004-TK-0004-camera-reset, EP-0049-US-0007-TK-0002-view-run, EP-0050-US-0004-TK-0002-check-package, EP-0050-US-0003-TK-0005-story-views и условия выше. Разрешено 5 файлов, один слой `content-data`. Ожидаемое поведение и способ проверки записаны в Tests. Изменения других слоёв распределены в карте истории.

## Реализация

Aurora содержит семь типизированных приращений и 14 пар строк RU/EN. rescued отмечает состояние переданного шаттла без добавления событий к финалу. Demo остаётся без каталога.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0005 по разделу Tests. [Реестр](../../Execution.md).
