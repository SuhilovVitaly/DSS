---
epic: EP-0049-aurora-sabotage
story: EP-0049-US-0003-sabotage-scene
ticket: EP-0049-US-0003-TK-0001-motion-cut
title: "Остановка мира точно на границе движения"
stage: implemented
approval_kind: delegated-planning
layer: engine
depends_on: [EP-0049-US-0002-TK-0004-map-goal]
files_touched: 6
serves: [AC-01, AC-02]
created: 2026-12-12T08:43:25Z
revision: 1
---

# Остановка мира точно на границе движения

## Why

После снятия паузы дать капитану время управлять носителем и показать причину его гибели. [История](../EP-0049-US-0003-sabotage-scene.md).

## Decisions

- D-8 · «10 реальных секунд на 1×, на 2× — 5 секунд и так далее, курс любой.» Исходный журнал EP-0049, повторно зафиксировано 2026-12-12T08:43:25Z.

## Assumptions

A-3 · Засчитывать интервалы положительной линейной скорости относительно карты, в том числе дрейф. Вращение на месте исключить. Граница равна первому физическому миллисекундному отсчёту с накоплением 2 500 мс. Субмиллисекундный остаток хранить по часам движка. Задержка доставки кадра измеряется отдельно.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.AuroraMotion.cs` | Планируемый файл или результат предшествующего тикета | Разбить фактический путь по смене движения, остановке и циклам управления. Считать движущиеся интервалы в course, вычислить раннюю границу события до продвижения мира. |
| `src/DeepSpaceSaga.Engine/SimulationEngine.EconomyTime.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.EconomyTime.cs:62` обработка событий на границе движения | Ограничить календарную и физическую цель до рынков и движения, обработать события на границе один раз и отбросить превышение. Согласовать оба пути вызова AdvanceMotionTo. |
| `src/DeepSpaceSaga.Engine/SimulationEngine.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.cs:551` запуск вступления при создании мира | Учесть быстрый путь AdvanceMotionTo и нормальный цикл. При срабатывании зафиксировать позу, часы Speed0 и событие только один раз. Исключить неподтверждённые клиентские часы. |
| `src/DeepSpaceSaga.Engine/Scenario/DemoCampaignData.cs` | `src/DeepSpaceSaga.Engine/Scenario/DemoCampaignData.cs:147` проверка личности допрашиваемого | Сохранить прогресс, проверить диапазон и принадлежность фазе. У старых миров поле отсутствует. |
| `tests/DeepSpaceSaga.Engine.Tests/Aurora/Ep0049Us0003Tk0001Tests.cs` | Новый тест в DeepSpaceSaga.Engine.Tests | `Ep0049Us0003Tk0001Tests.MotionBoundary` — Пройти 4 с на 1×, остановку без движения, загрузку и 3 с на 2×. Отдельно проверить 100× и перескок с 2499 на 3000 мс. Сравнить обе шкалы, позу и одиночное событие с разбитым шагом. |
| `src/DeepSpaceSaga.Engine/SimulationEngine.StoryFlow.cs` | Существующий файл | Инициализация счётчика входит в подтверждённый переход setRescueCourse. |

Расширение до реализации. Инициализация счётчика входит в подтверждённый переход setRescueCourse..

## Public API after the change

Предлагаемый контракт или граница изменения. Предлагается DemoCampaignData.AuroraMotionMs (long?, 0…2500), порог задаёт аргумент movingMs. Внутреннее событие motionReached, без публичной передачи таймера.

## Implementation steps

1. Разбить фактический путь по смене движения, остановке и циклам управления. Считать движущиеся интервалы в course, вычислить раннюю границу события до продвижения мира.
2. Ограничить календарную и физическую цель до рынков и движения, обработать события на границе один раз и отбросить превышение. Согласовать оба пути вызова AdvanceMotionTo.
3. Учесть быстрый путь AdvanceMotionTo и нормальный цикл. При срабатывании зафиксировать позу, часы Speed0 и событие только один раз. Исключить неподтверждённые клиентские часы.
4. Сохранить прогресс, проверить диапазон и принадлежность фазе. У старых миров поле отсутствует.
5. Проверить `Ep0049Us0003Tk0001Tests.MotionBoundary` по случаям ниже.

## Out of scope

Управление новым кораблём до завершения сцены, пропуск сцены, спасение дополнительных людей. Изменения вне указанного слоя и таблицы исключены.

## Invariants

Ограничить новые правила сценарием aurora в рабочей сборке. Хранить состояние в Engine, не применять эффект повторно при доставке команды или загрузке. Проверять кандидата до замены мира (`DB/Documentation/01-Requirements/EngineRequirements.md:13–19,43–51,150–152`).

## Tests

План для `DeepSpaceSaga.Engine.Tests` из корня DSS. Новый тест `Ep0049Us0003Tk0001Tests.MotionBoundary` — Пройти 4 с на 1×, остановку без движения, загрузку и 3 с на 2×. Отдельно проверить 100× и перескок с 2499 на 3000 мс. Сравнить обе шкалы, позу и одиночное событие с разбитым шагом.

Запускать по завершении истории с внешним ограничением дерева каждого тестового процесса 300000 мс. При таймауте остановить дерево, записать ошибку. Проверить формат затронутых файлов C# в соответствующем проекте. Тесты и сборка при планировании не выполнялись.

```powershell
$r = 'D:/DeepSpaceSaga/artifacts/validation/ep-0049/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $r -ErrorAction Stop | Out-Null
$env:TEMP = $env:TMP = $env:DSS_VALIDATION_ROOT = $r
dotnet build tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj -m:1 -nr:false
if ($LASTEXITCODE) { throw 'build' }
dotnet format whitespace src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Engine/SimulationEngine.AuroraMotion.cs src/DeepSpaceSaga.Engine/SimulationEngine.EconomyTime.cs src/DeepSpaceSaga.Engine/SimulationEngine.cs src/DeepSpaceSaga.Engine/Scenario/DemoCampaignData.cs
if ($LASTEXITCODE) { throw 'format' }
dotnet format whitespace tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Engine.Tests/Aurora/Ep0049Us0003Tk0001Tests.cs
if ($LASTEXITCODE) { throw 'format' }
foreach ($profile in @('false')) {
    $dir = Join-Path $r $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $p = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0049Us0003Tk0001Tests.MotionBoundary','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx') -RedirectStandardOutput "$dir/test.log" -RedirectStandardError "$dir/test.err"
    if (!$p.WaitForExit(300000)) { $p.Kill($true); throw 'timeout' }
    if ($p.ExitCode) { throw 'test' }
    [xml]$trx = Get-Content -LiteralPath "$dir/focused.trx" -Raw
    if ([int]$trx.TestRun.ResultSummary.Counters.passed -lt 1) { throw 'No passing tests' }
}
git diff --check
```

## Definition of Done

- **AC-01** При непрерывном движении 2 500 мс физического времени достигаются через 10 с на 1×, 5 с на 2×, 0,1 с на 100×. После 4 с на 1×, паузы и 3 с на 2× возникает ровно одна сцена. Смена курса не обнуляет накопление, стоянка и пауза ничего не добавляют.
- **AC-02** На 2 499 мс сцены нет. При переходе порога крупным шагом остановить мир в той же позиции и в то же время, что при малых шагах. Загрузка на границе и внутри сцены восстанавливает остаток или конкретный кадр.

- Вклад тикета проверен указанным тестом. Для совместных критериев целое проверяется по карте истории.
- Все шаги, границы файлов, контракт и инварианты соблюдены. Сборка и проверка формата прошли либо исходное падение выделено отдельно. Проверки, фактический diff и допущения отражены в Board.

## Self-containment check

Входы — `EP-0049-US-0002-TK-0004-map-goal`. Состав работы задан таблицей файлов, проверяемый результат — `Ep0049Us0003Tk0001Tests.MotionBoundary`. При расхождении поставленного контракта и плана сначала синхронизировать карточку с фактическим владельцем.

## Реализация

Таймер запускается только при закрытии доклада. Часы обрезаются до первого порога перед движением и расчётом экономики, отдельно обрабатываются границы управления и торможение.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0003 по разделу Tests. [Реестр](../../Execution.md).
