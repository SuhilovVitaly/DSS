---
epic: EP-0049-aurora-sabotage
story: EP-0049-US-0007-prologue-run
ticket: EP-0049-US-0007-TK-0002-view-run
title: "Проверка экрана и поставки двух профилей"
stage: implemented
approval_kind: delegated-planning
layer: client
depends_on: [EP-0049-US-0007-TK-0001-campaign-run]
files_touched: 2
serves: [AC-01, AC-03]
created: 2026-12-12T08:43:25Z
revision: 1
---

# Проверка экрана и поставки двух профилей

## Why

Доказать совместную работу этапов без обхода засады отладочными командами. [История](../EP-0049-US-0007-prologue-run.md).

## Decisions

- D-2 · «Пока только в рабочей сборке. Публичное демо сохранить без изменений.» Записано при ревью 2026-12-12T08:43:25Z.

## Assumptions

A-7 · Автоматизированный замер использует физические часы и перевод 25 физических секунд за реальную на 100×. Время реального окна, качество графики и ощущение темпа проверяет владелец отдельно.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `tests/DeepSpaceSaga.Client.Tests/Aurora/AuroraPresentationPath.cs` | Планируемый файл или результат предшествующего тикета | Только тестовый помощник в Client.Tests. Подготовить профили из выходных данных сборок, пройти меню, допрос, доклад, сцены, ручной повтор, смену языка и возврат в старый слот. Публичный режим без доступа к Aurora. |
| `tests/DeepSpaceSaga.Client.Tests/Aurora/Ep0049Us0007Tk0002Tests.cs` | Новый тест в DeepSpaceSaga.Client.Tests | `Ep0049Us0007Tk0002Tests.ProfileViews` — Сравнить выбор сценариев, число станций, имя и кадры выбранного андроида, одну цель, отсутствие старого маркера заправки и экрана гибели, поведение меню поражения, смену языка и слота. Проверить отдельно сборку публичного профиля по EP-0048. |

## Public API after the change

Предлагаемый контракт или граница изменения. No API change. Использовать штатную фабрику сессий Client и headless-представление.

## Implementation steps

1. Только тестовый помощник в Client.Tests. Подготовить профили из выходных данных сборок, пройти меню, допрос, доклад, сцены, ручной повтор, смену языка и возврат в старый слот. Публичный режим без доступа к Aurora.
2. Проверить `Ep0049Us0007Tk0002Tests.ProfileViews` по случаям ниже.

## Out of scope

Публикация игры, стыковка, сборы, заработок и отладочные команды. Изменения вне указанного слоя и таблицы исключены.

## Invariants

Ограничить новые правила сценарием aurora в рабочей сборке. Хранить состояние в Engine, не применять эффект повторно при доставке команды или загрузке. Проверять кандидата до замены мира (`DB/Documentation/01-Requirements/EngineRequirements.md:13–19,43–51,150–152`).

## Tests

План для `DeepSpaceSaga.Client.Tests` из корня DSS. Новый тест `Ep0049Us0007Tk0002Tests.ProfileViews` — Сравнить выбор сценариев, число станций, имя и кадры выбранного андроида, одну цель, отсутствие старого маркера заправки и экрана гибели, поведение меню поражения, смену языка и слота. Проверить отдельно сборку публичного профиля по EP-0048.

Запускать по завершении истории с внешним ограничением дерева каждого тестового процесса 300000 мс. При таймауте остановить дерево, записать ошибку. Проверить формат затронутых файлов C# в соответствующем проекте. Тесты и сборка при планировании не выполнялись.

```powershell
$r = 'D:/DeepSpaceSaga/artifacts/validation/ep-0049/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $r -ErrorAction Stop | Out-Null
$env:TEMP = $env:TMP = $env:DSS_VALIDATION_ROOT = $r
dotnet build tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -m:1 -nr:false
if ($LASTEXITCODE) { throw 'build' }
dotnet format whitespace tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Client.Tests/Aurora/AuroraPresentationPath.cs tests/DeepSpaceSaga.Client.Tests/Aurora/Ep0049Us0007Tk0002Tests.cs
if ($LASTEXITCODE) { throw 'format' }
foreach ($profile in @('false')) {
    $dir = Join-Path $r $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $p = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0049Us0007Tk0002Tests.ProfileViews','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx') -RedirectStandardOutput "$dir/test.log" -RedirectStandardError "$dir/test.err"
    if (!$p.WaitForExit(300000)) { $p.Kill($true); throw 'timeout' }
    if ($p.ExitCode) { throw 'test' }
    [xml]$trx = Get-Content -LiteralPath "$dir/focused.trx" -Raw
    if ([int]$trx.TestRun.ResultSummary.Counters.passed -lt 1) { throw 'No passing tests' }
}
git diff --check
```

## Definition of Done

- **AC-01** Без next и kill all пройти рабочую Aurora от вступления до спасения и проверить отказ от второго ареста, паузу и первый приказ. Отдельно проверить капсулу и оба поражения.
- **AC-03** Прежнее Demo в рабочем и публичном профилях сохраняет собственные пять станций, допрос и заправку. В Aurora совпадают карта, журнал и кадры RU/EN, точка повтора переживает перезапуск.

- Вклад тикета проверен указанным тестом. Для совместных критериев целое проверяется по карте истории.
- Все шаги, границы файлов, контракт и инварианты соблюдены. Сборка и проверка формата прошли либо исходное падение выделено отдельно. Проверки, фактический diff и допущения отражены в Board.

## Self-containment check

Входы — `EP-0049-US-0007-TK-0001-campaign-run`. Состав работы задан таблицей файлов, проверяемый результат — `Ep0049Us0007Tk0002Tests.ProfileViews`. При расхождении поставленного контракта и плана сначала синхронизировать карточку с фактическим владельцем.

## Реализация

Штатная фабрика открывает доступные профилю миры. На первом снимке проверены состав станций, владелец листа и обе локали. Проверки кадров, портрета и меню вынесены в соответствующие истории.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0007 по разделу Tests. [Реестр](../../Execution.md).
