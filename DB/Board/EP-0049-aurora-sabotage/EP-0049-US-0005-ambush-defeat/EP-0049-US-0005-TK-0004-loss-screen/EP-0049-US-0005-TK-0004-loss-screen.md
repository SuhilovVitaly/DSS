---
epic: EP-0049-aurora-sabotage
story: EP-0049-US-0005-ambush-defeat
ticket: EP-0049-US-0005-TK-0004-loss-screen
title: "Загрузить слот или начать заново"
stage: implemented
approval_kind: delegated-planning
layer: client
depends_on: [EP-0049-US-0005-TK-0003-loss-node]
files_touched: 3
serves: [AC-01, AC-02]
created: 2026-12-12T08:43:25Z
revision: 1
---

# Загрузить слот или начать заново

## Why

Закрыть прежний путь к межстанционной кампании после неудачи в засаде. [История](../EP-0049-US-0005-ambush-defeat.md).

## Decisions

- D-6 · «Закончить прохождение с возможностью загрузки или новой игры.» Записано при ревью 2026-12-12T08:43:25Z.

## Assumptions

A-5 · Неуспешная команда входа в бой, закрытие программы и отсутствие завершённого результата не считаются проигрышем. Предбоевой checkpoint сохраняется до новой кампании или загрузки игроком.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/SkiaWindow.cs` | `src/DeepSpaceSaga.Client/UI/SkiaWindow.cs:1625` выбор терминального экрана | После обработки результата выбрать терминальный экран также для живого корабля. Разрешить загрузку и новую игру через замену сессии, не закрывать экран до успешной проверки. |
| `src/DeepSpaceSaga.Client/UI/Screens/ShipDestroyed/ShipDestroyedScreen.cs` | `src/DeepSpaceSaga.Client/UI/Screens/ShipDestroyed/ShipDestroyedScreen.cs:90` раскладка кнопок выбора | Показать причину поражения и доступные действия без неверного сообщения о разрушении. Не предлагать продолжение проигранной ветки. |
| `tests/DeepSpaceSaga.Client.Tests/Aurora/Ep0049Us0005Tk0004Tests.cs` | Новый тест в DeepSpaceSaga.Client.Tests | `Ep0049Us0005Tk0004Tests.LossActions` — В двух локалях проверить направления клавиатуры и кнопки для обоих исходов, затем ошибку загрузки и успешный старт. Прежний экран гибели в иных мирах сохраняется. |

## Public API after the change

Предлагаемый контракт или граница изменения. No API change. Основание показа — подтверждённое Aurora.Terminal после вывода обязательных результатов.

## Implementation steps

1. После обработки результата выбрать терминальный экран также для живого корабля. Разрешить загрузку и новую игру через замену сессии, не закрывать экран до успешной проверки.
2. Показать причину поражения и доступные действия без неверного сообщения о разрушении. Не предлагать продолжение проигранной ветки.
3. Проверить `Ep0049Us0005Tk0004Tests.LossActions` по случаям ниже.

## Out of scope

Изменение правил победы, поражения других сценариев и создание отладочных исходов. Изменения вне указанного слоя и таблицы исключены.

## Invariants

Ограничить новые правила сценарием aurora в рабочей сборке. Хранить состояние в Engine, не применять эффект повторно при доставке команды или загрузке. Проверять кандидата до замены мира (`DB/Documentation/01-Requirements/EngineRequirements.md:13–19,43–51,150–152`).

## Tests

План для `DeepSpaceSaga.Client.Tests` из корня DSS. Новый тест `Ep0049Us0005Tk0004Tests.LossActions` — В двух локалях проверить направления клавиатуры и кнопки для обоих исходов, затем ошибку загрузки и успешный старт. Прежний экран гибели в иных мирах сохраняется.

Запускать по завершении истории с внешним ограничением дерева каждого тестового процесса 300000 мс. При таймауте остановить дерево, записать ошибку. Проверить формат затронутых файлов C# в соответствующем проекте. Тесты и сборка при планировании не выполнялись.

```powershell
$r = 'D:/DeepSpaceSaga/artifacts/validation/ep-0049/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $r -ErrorAction Stop | Out-Null
$env:TEMP = $env:TMP = $env:DSS_VALIDATION_ROOT = $r
dotnet build tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -m:1 -nr:false
if ($LASTEXITCODE) { throw 'build' }
dotnet format whitespace src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Client/UI/SkiaWindow.cs src/DeepSpaceSaga.Client/UI/Screens/ShipDestroyed/ShipDestroyedScreen.cs
if ($LASTEXITCODE) { throw 'format' }
dotnet format whitespace tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Client.Tests/Aurora/Ep0049Us0005Tk0004Tests.cs
if ($LASTEXITCODE) { throw 'format' }
foreach ($profile in @('false')) {
    $dir = Join-Path $r $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $p = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0049Us0005Tk0004Tests.LossActions','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx') -RedirectStandardOutput "$dir/test.log" -RedirectStandardError "$dir/test.err"
    if (!$p.WaitForExit(300000)) { $p.Kill($true); throw 'timeout' }
    if ($p.ExitCode) { throw 'test' }
    [xml]$trx = Get-Content -LiteralPath "$dir/focused.trx" -Raw
    if ([int]$trx.TestRun.ResultSummary.Counters.passed -lt 1) { throw 'No passing tests' }
}
git diff --check
```

## Definition of Done

- **AC-01** Зафиксированный исход без победы при целых и при уничтоженных корпусах приводит к терминальному экрану. Недоступны старый доклад диспетчера, добыча для победителя, движение и спасение.
- **AC-02** Загрузка валидного предбоевого слота или новая игра начинают соответствующую сессию. Ошибка загрузки сохраняет экран. Повтор обработки исхода и перезапуск не дают свободного полёта.

- Вклад тикета проверен указанным тестом. Для совместных критериев целое проверяется по карте истории.
- Все шаги, границы файлов, контракт и инварианты соблюдены. Сборка и проверка формата прошли либо исходное падение выделено отдельно. Проверки, фактический diff и допущения отражены в Board.

## Self-containment check

Входы — `EP-0049-US-0005-TK-0003-loss-node`. Состав работы задан таблицей файлов, проверяемый результат — `Ep0049Us0005Tk0004Tests.LossActions`. При расхождении поставленного контракта и плана сначала синхронизировать карточку с фактическим владельцем.

## Реализация

Терминальный экран следует за обязательными итогами. Ветка с уцелевшим корпусом получает нейтральный заголовок и прежние действия восстановления. Ошибка загрузки отображается на том же экране.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0005 по разделу Tests. [Реестр](../../Execution.md).
