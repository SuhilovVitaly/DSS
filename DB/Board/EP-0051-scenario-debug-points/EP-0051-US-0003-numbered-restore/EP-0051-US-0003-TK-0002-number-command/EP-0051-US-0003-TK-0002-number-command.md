---
epic: EP-0051-scenario-debug-points
story: EP-0051-US-0003-numbered-restore
ticket: EP-0051-US-0003-TK-0002-number-command
title: "Строгий разбор номера и повторное открытие этапа"
stage: implemented
approval_kind: delegated-planning
current_review: complete
layer: client
depends_on: [EP-0051-US-0003-TK-0001-replay-number]
files_touched: 3
serves: [AC-01, AC-02, AC-03]
created: 2026-12-12T08:43:58Z
revision: 1
---

# Строгий разбор номера и повторное открытие этапа

## Why

Дать автору воспроизводимое начальное состояние любой заданной точки даже после последующих событий. Результат тикета — строгий разбор номера и повторное открытие этапа. [История](../EP-0051-US-0003-numbered-restore.md) · [Правила и таблица состояний](../../Documentation.md).

## Decisions

- «бой да диалог нет»
- «ты прав вопрос 2 ответ не 2 а 3 повреждения минимальные. Вопрос 3 - реализуй все варианты мне нравится»

Время записи в Board — 2026-12-12T08:43:58Z, UTC. Исходные решения и контекст ответов сохранены в журнале эпика.

## Assumptions

Эталон строится в изолированном мире из заданного зерна и последовательности разрешённых операций сценария. Первая реплика целевого этапа может оставаться открытой. Все имена новых типов и методов ниже предложены для реализации. Предшествующие задачи — EP-0051-US-0003-TK-0001-replay-number.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/DebugConsole/NextDebugCommand.cs` | Планируется в EP-0051-US-0002-TK-0004-next-console | Принимать только один номер из ASCII-цифр без знака и ведущих нулей в диапазоне 1…Int32.MaxValue. Отличать list и отсутствие аргумента. Зарезервировать новый commandId на каждое явное действие. |
| `src/DeepSpaceSaga.Client/UI/SkiaWindow.cs` | `src/DeepSpaceSaga.Client/UI/SkiaWindow.cs:2366` | Проверить смену экрана в обе стороны с тем же механизмом фиксации US2, убрать поздние уведомления и ввод прежней сессии. |
| `tests/DeepSpaceSaga.Client.Tests/Ep0051Us0003Tk0002Tests.cs` | Новый тест в DeepSpaceSaga.Client.Tests | Проверить NumberSyntaxAndReturn для AC-01, AC-02, AC-03. |

## Public API after the change

`next N` в том же обработчике, что и `next list`. Лексическая ошибка не вызывает транспорт, отсутствующий номер отклоняет Engine. Вход в диалог не эмулирует нажатие по его первой реплике.

## Implementation steps

1. **NextDebugCommand.cs** — Принимать только один номер из ASCII-цифр без знака и ведущих нулей в диапазоне 1…Int32.MaxValue. Отличать list и отсутствие аргумента. Зарезервировать новый commandId на каждое явное действие.
2. **SkiaWindow.cs** — Проверить смену экрана в обе стороны с тем же механизмом фиксации US2, убрать поздние уведомления и ввод прежней сессии.
3. Добавить `Ep0051Us0003Tk0002Tests.NumberSyntaxAndReturn` в `tests/DeepSpaceSaga.Client.Tests/Ep0051Us0003Tk0002Tests.cs` и проверить границу этого слоя согласно сценарию ниже.

## Out of scope

Без перемотки произвольных сохранений и редактирования исходной кампании. Не расширять изменения на другие слои и не менять штатное поведение прежнего Demo.

## Invariants

Повторная доставка commandId не создаёт новое поколение. Явный повтор номера новой командой восстанавливает эталон. Правила владения и повторов — `DB/Documentation/01-Requirements/EngineRequirements.md:13–19,44–51`. Условия сохранения — `DB/Documentation/01-Requirements/EngineRequirements.md:148–152`.

## Tests

Проект `DeepSpaceSaga.Client.Tests`. Именованная проверка `Ep0051Us0003Tk0002Tests.NumberSyntaxAndReturn`. Сравнить 2 → 1, 1 → 1 с разными commandId. Проверить `0`, `01`, `+1`, `-1`, `1.5`, `2147483648`, `list 1` и `1 2`. Неверный ввод сохраняет оба слота и не открывает другой экран.

Связанные критерии истории проверяются в части результата этого слоя. Полная проверка выполняется на собранной истории.

- **AC-01** Из разрешённого состояния переходы вперёд, назад и в тот же номер дают один эталон мира для номера. Совпадают персонажи, журнал, груз, часы, таймеры, результаты, RNG и доступные команды. Отсутствуют последствия более поздних этапов.
- **AC-02** В новой сессии не действуют старые команды и ответы. Сравнение эталона исключает только техническую идентичность запуска, запроса и публикации. Повтор того же запроса безопасен, новый запрос на текущий номер восстанавливает исходное состояние.
- **AC-03** Ноль, знак, дробь, переполнение, лишний аргумент, неизвестный номер и попытка смены этапа внутри диалога дают объяснение без изменений. Ошибка восстановления сохраняет предыдущий этап.

План запуска из корня DSS после реализации истории. Изолировать профиль и данные теста в каталоге запуска. Лимит дерева процесса 300000 мс. Окно игры не запускать.

```powershell
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0051/0003-0002-' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
dotnet build src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj -c Release -m:1 -nr:false
if ($LASTEXITCODE) { throw 'Build failed' }
dotnet format tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --verify-no-changes --include tests/DeepSpaceSaga.Client.Tests/Ep0051Us0003Tk0002Tests.cs
if ($LASTEXITCODE) { throw 'Test format failed' }
dotnet format src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj --verify-no-changes --include src/DeepSpaceSaga.Client/UI/DebugConsole/NextDebugCommand.cs src/DeepSpaceSaga.Client/UI/SkiaWindow.cs
if ($LASTEXITCODE) { throw 'Format failed' }
foreach ($profile in @('false')) {
    $dir = Join-Path $run $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $test = Start-Process -FilePath dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj','-c','Release','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0051Us0003Tk0002Tests.NumberSyntaxAndReturn','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx')
    if (-not $test.WaitForExit(300000)) { $test.Kill($true); throw 'Timeout' }
    if ($test.ExitCode) { throw 'Tests failed' }
    [xml]$trx = Get-Content -LiteralPath (Join-Path $dir 'focused.trx') -Raw
    if ([int]$trx.TestRun.ResultSummary.Counters.passed -lt 1) { throw 'Missing focused evidence' }
}
git diff --check HEAD -- src/DeepSpaceSaga.Client/UI/DebugConsole/NextDebugCommand.cs src/DeepSpaceSaga.Client/UI/SkiaWindow.cs tests/DeepSpaceSaga.Client.Tests/Ep0051Us0003Tk0002Tests.cs
```

## Definition of Done

- Результат шагов воспроизводим в указанных файлах. Все AC-01, AC-02, AC-03 имеют именованную проверку в границах этого слоя.
- Проходят профильные тесты, сборка, форматирование и проверка diff. Исходные сбои при наличии зафиксированы отдельно с командами и результатами.
- Соблюдены контракт, зависимости и границы. Нет скрытого объёма или незаписанных допущений. Игровая приёмка владельцем учитывается отдельно.

## Self-containment check

Вход — EP-0051-US-0003-TK-0001-replay-number и условия выше. Разрешено 3 файлов, один слой `client`. Ожидаемое поведение и способ проверки записаны в Tests. Изменения других слоёв распределены в карте истории.

## Реализация

Только целые ASCII без знака и начального нуля. Контекст подтверждённой смены сбрасывает ввод и отложенные действия.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0003 по разделу Tests. [Реестр](../../Execution.md).
