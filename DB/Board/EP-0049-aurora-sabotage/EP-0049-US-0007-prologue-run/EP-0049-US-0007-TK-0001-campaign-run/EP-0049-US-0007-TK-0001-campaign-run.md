---
epic: EP-0049-aurora-sabotage
story: EP-0049-US-0007-prologue-run
ticket: EP-0049-US-0007-TK-0001-campaign-run
title: "Штатная сессия от боя до зоны"
stage: implemented
approval_kind: delegated-planning
layer: local-client
depends_on: [EP-0049-US-0005-TK-0004-loss-screen, EP-0049-US-0006-TK-0005-retry-menu, EP-0048-US-0005-TK-0002-matrix]
files_touched: 2
serves: [AC-01, AC-02, AC-03]
created: 2026-12-12T08:43:25Z
revision: 1
---

# Штатная сессия от боя до зоны

## Why

Доказать совместную работу этапов без обхода засады отладочными командами. [История](../EP-0049-US-0007-prologue-run.md).

## Decisions

- D-4 · «По пройденному пути, включая манёвры. Топлива хватает с запасом на прямой маршрут, при долгом отклонении можно остаться без тяги.» Записано при ревью 2026-12-12T08:43:25Z.

## Assumptions

A-7 · Автоматизированный замер использует физические часы и перевод 25 физических секунд за реальную на 100×. Время реального окна, качество графики и ощущение темпа проверяет владелец отдельно.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `tests/DeepSpaceSaga.Engine.Tests/Aurora/AuroraCampaignPath.cs` | Планируемый файл или результат предшествующего тикета | Только тестовый помощник. Проходить установленный сценарий через LocalGameSessionConnection и публичные команды обоих этапов боя, регистрацию выбора и реальные слоты в изолированном каталоге. Отдельные исходы воспроизвести штатными детерминированными приказами. |
| `tests/DeepSpaceSaga.Engine.Tests/Aurora/Ep0049Us0007Tk0001Tests.cs` | Новый тест в DeepSpaceSaga.Engine.Tests | `Ep0049Us0007Tk0001Tests.CampaignPath` — Старт, победа, арест, допрос, 4 с на 1×, пауза и загрузка, 3 с на 2×, три кадра, передача, повтор, подход. Сопоставить координаты и остаток по обоим курсам. Для Demo проверить старый путь, для поражений — отсутствие перехода. |

## Public API after the change

Предлагаемый контракт или граница изменения. No API change. Тесты интеграции LocalClient. Сопоставить motion time, ID, количество людей, массу, расстояние и расход с эталоном EP-0048.

## Implementation steps

1. Только тестовый помощник. Проходить установленный сценарий через LocalGameSessionConnection и публичные команды обоих этапов боя, регистрацию выбора и реальные слоты в изолированном каталоге. Отдельные исходы воспроизвести штатными детерминированными приказами.
2. Проверить `Ep0049Us0007Tk0001Tests.CampaignPath` по случаям ниже.

## Out of scope

Публикация игры, стыковка, сборы, заработок и отладочные команды. Изменения вне указанного слоя и таблицы исключены.

## Invariants

Ограничить новые правила сценарием aurora в рабочей сборке. Хранить состояние в Engine, не применять эффект повторно при доставке команды или загрузке. Проверять кандидата до замены мира (`DB/Documentation/01-Requirements/EngineRequirements.md:13–19,43–51,150–152`).

## Tests

План для `DeepSpaceSaga.Engine.Tests` из корня DSS. Новый тест `Ep0049Us0007Tk0001Tests.CampaignPath` — Старт, победа, арест, допрос, 4 с на 1×, пауза и загрузка, 3 с на 2×, три кадра, передача, повтор, подход. Сопоставить координаты и остаток по обоим курсам. Для Demo проверить старый путь, для поражений — отсутствие перехода.

Запускать по завершении истории с внешним ограничением дерева каждого тестового процесса 300000 мс. При таймауте остановить дерево, записать ошибку. Проверить формат затронутых файлов C# в соответствующем проекте. Тесты и сборка при планировании не выполнялись.

```powershell
$r = 'D:/DeepSpaceSaga/artifacts/validation/ep-0049/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $r -ErrorAction Stop | Out-Null
$env:TEMP = $env:TMP = $env:DSS_VALIDATION_ROOT = $r
dotnet build tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj -m:1 -nr:false
if ($LASTEXITCODE) { throw 'build' }
dotnet format whitespace tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Engine.Tests/Aurora/AuroraCampaignPath.cs tests/DeepSpaceSaga.Engine.Tests/Aurora/Ep0049Us0007Tk0001Tests.cs
if ($LASTEXITCODE) { throw 'format' }
foreach ($profile in @('false')) {
    $dir = Join-Path $r $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $p = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0049Us0007Tk0001Tests.CampaignPath','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx') -RedirectStandardOutput "$dir/test.log" -RedirectStandardError "$dir/test.err"
    if (!$p.WaitForExit(300000)) { $p.Kill($true); throw 'timeout' }
    if ($p.ExitCode) { throw 'test' }
    [xml]$trx = Get-Content -LiteralPath "$dir/focused.trx" -Raw
    if ([int]$trx.TestRun.ResultSummary.Counters.passed -lt 1) { throw 'No passing tests' }
}
git diff --check
```

## Definition of Done

- **AC-01** Без next и kill all пройти рабочую Aurora от вступления до спасения и проверить отказ от второго ареста, паузу и первый приказ. Отдельно проверить капсулу и оба поражения.
- **AC-02** На эталонном курсе при 100× первый вход в радиус 200 км через 1 000 000 мс движения с допуском одного физического шага, остаток 25 кг. После противоположного курса носителя прямой путь достижим без гарантии 40 с. Загрузка и пауза не меняют остаток на том же пути.
- **AC-03** Прежнее Demo в рабочем и публичном профилях сохраняет собственные пять станций, допрос и заправку. В Aurora совпадают карта, журнал и кадры RU/EN, точка повтора переживает перезапуск.

- Вклад тикета проверен указанным тестом. Для совместных критериев целое проверяется по карте истории.
- Все шаги, границы файлов, контракт и инварианты соблюдены. Сборка и проверка формата прошли либо исходное падение выделено отдельно. Проверки, фактический diff и допущения отражены в Board.

## Self-containment check

Входы — EP-0049-US-0005-TK-0004-loss-screen, EP-0049-US-0006-TK-0005-retry-menu, EP-0048-US-0005-TK-0002-matrix. Состав работы задан таблицей файлов, проверяемый результат — `Ep0049Us0007Tk0001Tests.CampaignPath`. При расхождении поставленного контракта и плана сначала синхронизировать карточку с фактическим владельцем.

## Реализация

Сквозной путь использует LocalClient и публичные команды движения и выбора целей без отладочных действий. На границе времени задаём физические часы в тесте, сохраняем через реальные слоты и проверяем возврат к тому же кораблю.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0007 по разделу Tests. [Реестр](../../Execution.md).
