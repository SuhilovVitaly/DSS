---
epic: EP-0048-aurora-system
story: EP-0048-US-0003-shuttle-approach
ticket: EP-0048-US-0003-TK-0004-measure
title: "Проверка через локальную сессию"
stage: implemented
approval_kind: delegated-planning
layer: local-client
depends_on: [EP-0048-US-0003-TK-0003-flight-clock]
files_touched: 2
serves: [AC-01, AC-02, AC-03]
created: 2026-12-12T08:48:32Z
revision: 1
---

# Проверка через локальную сессию

## Why

[Сорок секунд до границы зоны Авроры](../EP-0048-US-0003-shuttle-approach.md). Проверить дальность и время из расчётной точки спасения.

## Decisions

D. «Сделать отдельный одностанционный сценарий по умолчанию, прежний оставить доступным для выбора.» Уточнение — «Пока только в рабочей сборке. Публичное демо сохранить без изменений.» Замер — «100×, максимальная скорость времени на карте.» Время записи решений см. в [журнале эпика](../../Documentation.md).

## Assumptions

A. На 0° за 2500 мс при 0,7 км/с носитель смещается на 17,5 единицы вверх. Шаттл при передаче ориентирован на центр базы, приказ задаёт игрок.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.cs` | `src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.cs:76` · `public static LocalGameSessionConnection CreateFromScenarioFile(` | Прогон штатной сессии без нового пользовательского старта |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0048Us0003Tk0004MeasureTests.cs` | Новый набор DeepSpaceSaga.Engine.Tests | 40000 мс активного времени, 1000000 мс движения, 300000000 мс календаря, 25 кг и 6 пайков. Ошибка более шага или стыковка считаются провалом. |

## Public API after the change

No API change.

## Implementation steps

1. Подать контролируемые шаги на 100× после задания Approach. Сравнить фиксированные шаги, рваный график и паузу.
2. Измерять активное время отдельно от реального окна. Сопоставить первое пересечение с расходом и календарём.

## Out of scope

Стыковка, оплата, синхронизация скорости и фактическая передача управления в катастрофе.

## Invariants

Только профиль aurora рабочей сборки использует мир с единственной станцией и вступление без межстанционной экономики. Demo сохраняет прежние правила и пять станций. Требования к авторитету состояния, валидации до замены сессии и повторам команд заданы в `DB/Documentation/01-Requirements/EngineRequirements.md:13–19,44–51`.

## Tests

Проект `DeepSpaceSaga.Engine.Tests`, новый набор `Ep0048Us0003Tk0004MeasureTests`. Проверка `Ep0048Us0003Tk0004MeasureTests.VerifyMeasure` — 40000 мс активного времени, 1000000 мс движения, 300000000 мс календаря, 25 кг и 6 пайков. Ошибка более шага или стыковка считаются провалом.

План после реализации истории из корня DSS. Для долгих наборов запускать по одному методу, лимит процесса 300000 мс с остановкой дерева. Проверить состав TRX и охват всех заявленных случаев.

```powershell
$r = 'D:/DeepSpaceSaga/artifacts/validation/ep-0048/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $r -ErrorAction Stop | Out-Null
$env:TEMP = $env:TMP = $env:DSS_VALIDATION_ROOT = $r
dotnet build tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj -m:1 -nr:false
if ($LASTEXITCODE) { throw 'build' }
dotnet format whitespace src/DeepSpaceSaga.Engine.LocalClient/DeepSpaceSaga.Engine.LocalClient.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.cs
if ($LASTEXITCODE) { throw 'format' }
dotnet format whitespace tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Engine.Tests/Ep0048Us0003Tk0004MeasureTests.cs
if ($LASTEXITCODE) { throw 'format' }
foreach ($profile in @('false')) {
    $dir = Join-Path $r $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $p = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0048Us0003Tk0004MeasureTests.','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx') -RedirectStandardOutput "$dir/test.log" -RedirectStandardError "$dir/test.err"
    if (!$p.WaitForExit(300000)) { $p.Kill($true); throw 'timeout' }
    if ($p.ExitCode) { throw 'test' }
    [xml]$trx = Get-Content -LiteralPath "$dir/focused.trx" -Raw
    if ([int]$trx.TestRun.ResultSummary.Counters.passed -lt 1) { throw 'No passing tests' }
}
git diff --check
```

## Definition of Done

- **AC-01.** Старт (10000,19982.5), до неподвижной SPC-0002 1200 км. На паузе линейная скорость 1000 м/с, 125 кг из 150 кг. До входа в радиус 200 км пройдено 1000 км без стыковки.
- **AC-02.** На 100× первый вход через 1 000 000 мс движения или 40 с активного времени с погрешностью до одного шага. Остаток 25 кг. При начальном GameTimeMs=750000 остаётся 6 из 12 пайков.
- **AC-03.** Пауза, мелкие и крупные шаги и загрузка на полпути эквивалентны. Проверить обратный курс носителя, поворот на 90° и предельное удаление за 2,5 с. Топлива хватает в каждом случае, точное время требуется только в эталоне.

- Наблюдаемый вклад тикета подтверждён именованной проверкой выше. Смежные части тех же критериев сверены по карте истории при интеграции.
- Все шаги выполнены в пределах таблицы. Сборка, формат, целевой тест и diff проверены, исходные сбои выделены отдельно. Границы API и инварианты соблюдены, новых скрытых зависимостей нет.

## Self-containment check

Вход — EP-0048-US-0003-TK-0003-flight-clock. Результат — проверка через локальную сессию. В таблице перечислены все разрешённые файлы, ожидаемый эффект указан в Tests. Статус относится только к плану.

## Реализация

Подаётся Approach. Настоящие SimulationClock с управляемым источником и двигатель симуляции проверены в трёх режимах шага с отдельной паузой.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0003 по разделу Tests. [Реестр](../../Execution.md).
