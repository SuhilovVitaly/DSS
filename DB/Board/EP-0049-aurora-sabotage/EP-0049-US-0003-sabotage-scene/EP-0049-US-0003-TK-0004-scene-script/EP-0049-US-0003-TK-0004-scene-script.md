---
epic: EP-0049-aurora-sabotage
story: EP-0049-US-0003-sabotage-scene
ticket: EP-0049-US-0003-TK-0004-scene-script
title: "Переход к диверсии и локализованные реплики"
stage: implemented
approval_kind: delegated-planning
layer: content-data
depends_on: [EP-0049-US-0003-TK-0003-scene-frames]
files_touched: 5
serves: [AC-01, AC-02, AC-03]
created: 2026-12-12T08:43:25Z
revision: 1
---

# Переход к диверсии и локализованные реплики

## Why

После снятия паузы дать капитану время управлять носителем и показать причину его гибели. [История](../EP-0049-US-0003-sabotage-scene.md).

## Decisions

- D-9 · «Короткая сцена из нескольких иллюстраций с репликами. Видим андроида, взрыв изнутри и отделение шаттла.» Исходный журнал EP-0049, повторно зафиксировано 2026-12-12T08:43:25Z.

## Assumptions

A-3 · Засчитывать интервалы положительной линейной скорости относительно карты, в том числе дрейф. Вращение на месте исключить. Граница равна первому физическому миллисекундному отсчёту с накоплением 2 500 мс. Субмиллисекундный остаток хранить по часам движка. Задержка доставки кадра измеряется отдельно.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/Scenarios/Aurora/Story/opening.json` | план EP-0048 для начала истории | Указать правила ожидания в course, действие showSabotage с порогом 2500 и ручное завершение escape. Оставить безопасное ожидание последнего кадра до включения US-0004. |
| `src/DeepSpaceSaga.Client/Scenarios/Aurora/Locale/Russian.json` | локаль по схеме EP-0050 | Заполнить три реплики, подтверждение гибели всей оставшейся команды и действие продолжения. |
| `src/DeepSpaceSaga.Client/Scenarios/Aurora/Locale/English.json` | локаль по схеме EP-0050 | Воспроизвести факты, порядок и переменные на английском. |
| `tests/DeepSpaceSaga.Client.Tests/Aurora/Ep0049Us0003Tk0004Tests.cs` | Новый тест в DeepSpaceSaga.Client.Tests | `Ep0049Us0003Tk0004Tests.SceneGraph` — Из course в обеих локалях выполнить motionReached и пролистать до escape. Недопустимы потеря участника, отсутствие ресурса, автоматический пропуск и возврат к докладу. |
| `tests/DeepSpaceSaga.Client.Tests/Ep0048Us0004Tk0002PrologueTests.cs` | Существующий файл | Проверка достижимости пролога должна знать продолжение после установки курса. |

Расширение до реализации. Проверка достижимости пролога должна знать продолжение после установки курса..

## Public API after the change

Предлагаемый контракт или граница изменения. Схема TK-0002. Сценарный диалог TK-0003 с локальными ключами Aurora.Sabotage.* и прежним участником.

## Implementation steps

1. Указать правила ожидания в course, действие showSabotage с порогом 2500 и ручное завершение escape. Оставить безопасное ожидание последнего кадра до включения US-0004.
2. Заполнить три реплики, подтверждение гибели всей оставшейся команды и действие продолжения.
3. Воспроизвести факты, порядок и переменные на английском.
4. Проверить `Ep0049Us0003Tk0004Tests.SceneGraph` по случаям ниже.

## Out of scope

Управление новым кораблём до завершения сцены, пропуск сцены, спасение дополнительных людей. Изменения вне указанного слоя и таблицы исключены.

## Invariants

Ограничить новые правила сценарием aurora в рабочей сборке. Хранить состояние в Engine, не применять эффект повторно при доставке команды или загрузке. Проверять кандидата до замены мира (`DB/Documentation/01-Requirements/EngineRequirements.md:13–19,43–51,150–152`).

## Tests

План для `DeepSpaceSaga.Client.Tests` из корня DSS. Новый тест `Ep0049Us0003Tk0004Tests.SceneGraph` — Из course в обеих локалях выполнить motionReached и пролистать до escape. Недопустимы потеря участника, отсутствие ресурса, автоматический пропуск и возврат к докладу.

Запускать по завершении истории с внешним ограничением дерева каждого тестового процесса 300000 мс. При таймауте остановить дерево, записать ошибку. Проверить формат затронутых файлов C# в соответствующем проекте. Тесты и сборка при планировании не выполнялись.

```powershell
$r = 'D:/DeepSpaceSaga/artifacts/validation/ep-0049/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $r -ErrorAction Stop | Out-Null
$env:TEMP = $env:TMP = $env:DSS_VALIDATION_ROOT = $r
dotnet build tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -m:1 -nr:false
if ($LASTEXITCODE) { throw 'build' }
dotnet format whitespace tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Client.Tests/Aurora/Ep0049Us0003Tk0004Tests.cs
if ($LASTEXITCODE) { throw 'format' }
foreach ($profile in @('false')) {
    $dir = Join-Path $r $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $p = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0049Us0003Tk0004Tests.SceneGraph','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx') -RedirectStandardOutput "$dir/test.log" -RedirectStandardError "$dir/test.err"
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
- **AC-03** Три разных иллюстрированных кадра идут по порядку. На первом узнаваем именно выбранный андроид. На последнем один шаттл, подтверждена гибель остальных. На паузе закрыты команды мира, автопролистывания нет.

- Вклад тикета проверен указанным тестом. Для совместных критериев целое проверяется по карте истории.
- Все шаги, границы файлов, контракт и инварианты соблюдены. Сборка и проверка формата прошли либо исходное падение выделено отдельно. Проверки, фактический diff и допущения отражены в Board.

## Self-containment check

Входы — `EP-0049-US-0003-TK-0003-scene-frames`. Состав работы задан таблицей файлов, проверяемый результат — `Ep0049Us0003Tk0004Tests.SceneGraph`. При расхождении поставленного контракта и плана сначала синхронизировать карточку с фактическим владельцем.

## Реализация

Порог движения и прежний участник заданы в course. Последнее ручное подтверждение ожидает передачи мира. Проверка EP-0048 проходит новый хвост графа.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0003 по разделу Tests. [Реестр](../../Execution.md).
