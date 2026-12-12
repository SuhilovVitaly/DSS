---
epic: EP-0051-scenario-debug-points
story: EP-0051-US-0004-skip-ambush
ticket: EP-0051-US-0004-TK-0003-battle-console
title: "Вход в результаты из тактического экрана"
stage: implemented
approval_kind: delegated-planning
current_review: complete
layer: client
depends_on: [EP-0051-US-0004-TK-0002-battle-transition]
files_touched: 4
serves: [AC-01, AC-02, AC-03]
created: 2026-12-12T08:43:58Z
revision: 1
---

# Вход в результаты из тактического экрана

## Why

Из любого стабильного хода первой засады попасть в одинаковые результаты и продолжить без повторного боя. Результат тикета — вход в результаты из тактического экрана. [История](../EP-0051-US-0004-skip-ambush.md) · [Правила и таблица состояний](../../Documentation.md).

## Decisions

- «первый бой. я не хочу каждый раз его проходить. в сценарии должна быть команда некст для консоли которая доводит сценарий до новой точки. в нашем случае первый некст - все дроны врага уничтожены доступен 1 пленный. Эти точки сценария нужно продумать и хранить в сценарии»
- «ты прав вопрос 2 ответ не 2 а 3 повреждения минимальные. Вопрос 3 - реализуй все варианты мне нравится»
- «Любого одного из выживших. Все пилоты в этой засаде — андроиды, сцена учитывает выбор.»
- «Закончить прохождение с возможностью загрузки или новой игры.»

Время записи в Board — 2026-12-12T08:43:58Z, UTC. Исходные решения и контекст ответов сохранены в журнале эпика.

## Assumptions

Сценарий задаёт урон и расход относительно стартового состава. При изменении состава валидация рецепта требует обновления эталона. Все имена новых типов и методов ниже предложены для реализации. Предшествующие задачи — EP-0051-US-0004-TK-0002-battle-transition.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/SkiaWindow.cs` | `src/DeepSpaceSaga.Client/UI/SkiaWindow.cs:953` | Принять запрос только от текущей засады. Во время setup, Pending, занятого хода или анимации залпа вернуть Busy. Заменять старый экран без штатной команды выхода. |
| `src/DeepSpaceSaga.Client/UI/DebugConsole/NextDebugCommand.cs` | Планируется в EP-0051-US-0003-TK-0002-number-command | Поддержать обе формы из боя. После подтверждения показывать целевой номер. Новый экран должен принять управление без повторной команды открытия результатов. |
| `tests/DeepSpaceSaga.Client.Tests/Ep0051Us0004Tk0003Tests.cs` | Новый тест в DeepSpaceSaga.Client.Tests | Проверить BattleInputAndRecovery для AC-01, AC-02, AC-03. |
| `src/DeepSpaceSaga.Client/GameSessionHandle.cs` | Существующий файл | Передать снимок и ревизию показанного боя в запрос |

Расширение до реализации. Передать снимок и ревизию показанного боя в запрос.

## Public API after the change

Команды `next`, `next 1` и `next N` из активной засады используют контракт US2. На завершённом поражении допустим только просмотр списка. Публичная сборка не получает команду.

## Implementation steps

1. **SkiaWindow.cs** — Принять запрос только от текущей засады. Во время setup, Pending, занятого хода или анимации залпа вернуть Busy. Заменять старый экран без штатной команды выхода.
2. **NextDebugCommand.cs** — Поддержать обе формы из боя. После подтверждения показывать целевой номер. Новый экран должен принять управление без повторной команды открытия результатов.
3. Добавить `Ep0051Us0004Tk0003Tests.BattleInputAndRecovery` в `tests/DeepSpaceSaga.Client.Tests/Ep0051Us0004Tk0003Tests.cs` и проверить границу этого слоя согласно сценарию ниже.

## Out of scope

Без изменения kill all, обычной победы, наград и правил других сражений. Не расширять изменения на другие слои и не менять штатное поведение прежнего Demo.

## Invariants

Запрещено записывать активный тактический бой. Публикуются только стабильные результаты отдельной завершённой сессии. Правила владения и повторов — `DB/Documentation/01-Requirements/EngineRequirements.md:13–19,44–51`. Условия сохранения — `DB/Documentation/01-Requirements/EngineRequirements.md:148–152`.

## Tests

Проект `DeepSpaceSaga.Client.Tests`. Именованная проверка `Ep0051Us0004Tk0003Tests.BattleInputAndRecovery`. Проверить занятый ход и свободные фазы подготовки после старта хода, результат с арестом и первый кадр более поздней сцены. Убедиться, что при ошибке старый ход управляем и kill all не изменён.

Связанные критерии истории проверяются в части результата этого слоя. Полная проверка выполняется на собранной истории.

- **AC-01** В начале засады и после разных потерь команды next и next 1 дают одинаковый итог. Собственный корпус потерял 1 HP, без отказов. Четыре пилота и дрона сохранены, израсходована одна единица боезапаса каждого дрона. Других своих потерь нет.
- **AC-02** Вражеские дроны уничтожены, доступен один живой андроид в капсуле. Он ещё не пленник, выход закрыт. Арест, закрытие результатов и загрузка сохраняют выбранную личность. Добыча, опыт и потери применяются единожды.
- **AC-03** Переход из активного боя в точку 1 или прямо в разрешённую более позднюю точку не сериализует бой. Ошибка сохраняет активный ход, запоздалый старый исход ничего не меняет. Завершённое поражение и посторонний бой не превращаются в победу.

План запуска из корня DSS после реализации истории. Изолировать профиль и данные теста в каталоге запуска. Лимит дерева процесса 300000 мс. Окно игры не запускать.

```powershell
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0051/0004-0003-' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
dotnet build src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj -c Release -m:1 -nr:false
if ($LASTEXITCODE) { throw 'Build failed' }
dotnet format tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --verify-no-changes --include tests/DeepSpaceSaga.Client.Tests/Ep0051Us0004Tk0003Tests.cs
if ($LASTEXITCODE) { throw 'Test format failed' }
dotnet format src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj --verify-no-changes --include src/DeepSpaceSaga.Client/UI/SkiaWindow.cs src/DeepSpaceSaga.Client/UI/DebugConsole/NextDebugCommand.cs
if ($LASTEXITCODE) { throw 'Format failed' }
foreach ($profile in @('false')) {
    $dir = Join-Path $run $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $test = Start-Process -FilePath dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj','-c','Release','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0051Us0004Tk0003Tests.BattleInputAndRecovery','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx')
    if (-not $test.WaitForExit(300000)) { $test.Kill($true); throw 'Timeout' }
    if ($test.ExitCode) { throw 'Tests failed' }
    [xml]$trx = Get-Content -LiteralPath (Join-Path $dir 'focused.trx') -Raw
    if ([int]$trx.TestRun.ResultSummary.Counters.passed -lt 1) { throw 'Missing focused evidence' }
}
git diff --check HEAD -- src/DeepSpaceSaga.Client/UI/SkiaWindow.cs src/DeepSpaceSaga.Client/UI/DebugConsole/NextDebugCommand.cs tests/DeepSpaceSaga.Client.Tests/Ep0051Us0004Tk0003Tests.cs
```

## Definition of Done

- Результат шагов воспроизводим в указанных файлах. Все AC-01, AC-02, AC-03 имеют именованную проверку в границах этого слоя.
- Проходят профильные тесты, сборка, форматирование и проверка diff. Исходные сбои при наличии зафиксированы отдельно с командами и результатами.
- Соблюдены контракт, зависимости и границы. Нет скрытого объёма или незаписанных допущений. Игровая приёмка владельцем учитывается отдельно.

## Self-containment check

Вход — EP-0051-US-0004-TK-0002-battle-transition и условия выше. Разрешено 3 файлов, один слой `client`. Ожидаемое поведение и способ проверки записаны в Tests. Изменения других слоёв распределены в карте истории.

## Реализация

Клиент передаёт ID и ревизию показанного боя. Setup, другая битва, ход, залп и исход исключены. Переход не вызывает обычный выход.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0004 по разделу Tests. [Реестр](../../Execution.md).
