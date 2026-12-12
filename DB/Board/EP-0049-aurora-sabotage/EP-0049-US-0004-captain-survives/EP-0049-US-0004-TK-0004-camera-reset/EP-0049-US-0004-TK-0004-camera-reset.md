---
epic: EP-0049-aurora-sabotage
story: EP-0049-US-0004-captain-survives
ticket: EP-0049-US-0004-TK-0004-camera-reset
title: "Передать камеру и ввод шаттлу"
stage: implemented
approval_kind: delegated-planning
layer: client
depends_on: [EP-0049-US-0004-TK-0003-rescue-node]
files_touched: 5
serves: [AC-01, AC-02, AC-03]
created: 2026-12-12T08:43:25Z
revision: 1
---

# Передать камеру и ввод шаттлу

## Why

После подтверждения последней реплики передать управление шаттлом в районе катастрофы без ложного поражения. [История](../EP-0049-US-0004-captain-survives.md).

## Decisions

- D-12 · «Сразу после взрыва. Капитан получает управление шаттлом и цель долететь до базы.» Исходный журнал EP-0049, повторно зафиксировано 2026-12-12T08:43:25Z.

## Assumptions

A-4 · Движок собирает кандидат целиком до единственной публикации. События боя и катастрофы имеют разные ключи. Новое судно имеет другой ObjectId, начальный курс и скорость определяются EP-0048. Отложенная цель остаётся в журнале.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/SnapshotBuffer.cs` | `src/DeepSpaceSaga.Client/SnapshotBuffer.cs:137` согласование скорости при принятии снимка | Разделить историю представления по смене PlayerShipObjectId и sequence. Не интерполировать новый корабль из носителя. |
| `src/DeepSpaceSaga.Client/UI/SkiaWindow.cs` | `src/DeepSpaceSaga.Client/UI/SkiaWindow.cs:1625` выбор терминального экрана | Заменить модальное окно картой после подтверждённого rescued. Исключить промежуточный экран гибели, закрыть устаревшие окна. |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.cs` | `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.cs:14` экран карты | Сбросить выбранные модули, захват ввода и команды старого корабля, привязать камеру и правую панель к новому. |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.MapView.cs` | `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.MapView.cs:493` подписи аванпоста и заправки | Отключить запуск боя со спасательного шаттла, оставить активной единственную цель и навигацию. |
| `tests/DeepSpaceSaga.Client.Tests/Aurora/Ep0049Us0004Tk0004Tests.cs` | Новый тест в DeepSpaceSaga.Client.Tests | `Ep0049Us0004Tk0004Tests.FirstOrder` — Применить поздний снимок носителя после смены ID. На карте сохраняется шаттл, пауза, доступен первый приказ к базе. Смена курса и загрузка не вызывают повторного перехода. |

## Public API after the change

Предлагаемый контракт или граница изменения. No API change. Единый принятый snapshot с новым PlayerShipObjectId и фазой rescued.

## Implementation steps

1. Разделить историю представления по смене PlayerShipObjectId и sequence. Не интерполировать новый корабль из носителя.
2. Заменить модальное окно картой после подтверждённого rescued. Исключить промежуточный экран гибели, закрыть устаревшие окна.
3. Сбросить выбранные модули, захват ввода и команды старого корабля, привязать камеру и правую панель к новому.
4. Отключить запуск боя со спасательного шаттла, оставить активной единственную цель и навигацию.
5. Проверить `Ep0049Us0004Tk0004Tests.FirstOrder` по случаям ниже.

## Out of scope

Экономика после прибытия, назначение следующего экипажа, распространение спасения на прочие бои. Изменения вне указанного слоя и таблицы исключены.

## Invariants

Ограничить новые правила сценарием aurora в рабочей сборке. Хранить состояние в Engine, не применять эффект повторно при доставке команды или загрузке. Проверять кандидата до замены мира (`DB/Documentation/01-Requirements/EngineRequirements.md:13–19,43–51,150–152`).

## Tests

План для `DeepSpaceSaga.Client.Tests` из корня DSS. Новый тест `Ep0049Us0004Tk0004Tests.FirstOrder` — Применить поздний снимок носителя после смены ID. На карте сохраняется шаттл, пауза, доступен первый приказ к базе. Смена курса и загрузка не вызывают повторного перехода.

Запускать по завершении истории с внешним ограничением дерева каждого тестового процесса 300000 мс. При таймауте остановить дерево, записать ошибку. Проверить формат затронутых файлов C# в соответствующем проекте. Тесты и сборка при планировании не выполнялись.

```powershell
$r = 'D:/DeepSpaceSaga/artifacts/validation/ep-0049/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $r -ErrorAction Stop | Out-Null
$env:TEMP = $env:TMP = $env:DSS_VALIDATION_ROOT = $r
dotnet build tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -m:1 -nr:false
if ($LASTEXITCODE) { throw 'build' }
dotnet format whitespace src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Client/SnapshotBuffer.cs src/DeepSpaceSaga.Client/UI/SkiaWindow.cs src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.cs src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.MapView.cs
if ($LASTEXITCODE) { throw 'format' }
dotnet format whitespace tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Client.Tests/Aurora/Ep0049Us0004Tk0004Tests.cs
if ($LASTEXITCODE) { throw 'format' }
foreach ($profile in @('false')) {
    $dir = Join-Path $r $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $p = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0049Us0004Tk0004Tests.FirstOrder','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx') -RedirectStandardOutput "$dir/test.log" -RedirectStandardError "$dir/test.err"
    if (!$p.WaitForExit(300000)) { $p.Kill($true); throw 'timeout' }
    if ($p.ExitCode) { throw 'test' }
    [xml]$trx = Get-Content -LiteralPath "$dir/focused.trx" -Raw
    if ([int]$trx.TestRun.ResultSummary.Counters.passed -lt 1) { throw 'No passing tests' }
}
git diff --check
```

## Definition of Done

- **AC-01** После escape ровно один новый корабль под управлением игрока в точке события, старый недоступен. Нет экрана поражения или нового доклада. Переносится прежний капитан, деньги равны нулю, остальные потери зарегистрированы однократно.
- **AC-02** Одно свободное кресло, два пустых контейнера по 500 кг, 12 отдельных пайков, 125 кг топлива. Камера и первый приказ относятся к шаттлу. Старые команды не затрагивают его. Маркер станции остаётся единственной основной целью.
- **AC-03** Загрузка перед финальным выбором, после него и повтор команды не дублируют потери, запасы или корабль. Обычная гибель носителя не открывает спасение. В штатном контрольном полёте первый вход в зону наступает за 40 с на 100×, при отклонении носителя сохраняется достижимость.

- Вклад тикета проверен указанным тестом. Для совместных критериев целое проверяется по карте истории.
- Все шаги, границы файлов, контракт и инварианты соблюдены. Сборка и проверка формата прошли либо исходное падение выделено отдельно. Проверки, фактический diff и допущения отражены в Board.

## Self-containment check

Входы — `EP-0049-US-0004-TK-0003-rescue-node`. Состав работы задан таблицей файлов, проверяемый результат — `Ep0049Us0004Tk0004Tests.FirstOrder`. При расхождении поставленного контракта и плана сначала синхронизировать карточку с фактическим владельцем.

## Реализация

Смена судна разрывает прогноз, очищает старый ввод и заменяет карту при выходе из сцены. Новая карта следует за шаттлом и выбирает станцию.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0004 по разделу Tests. [Реестр](../../Execution.md).
