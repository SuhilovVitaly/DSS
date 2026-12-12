---
epic: EP-0048-aurora-system
story: EP-0048-US-0001-scenario-selection
ticket: EP-0048-US-0001-TK-0001-catalog
title: "Список и разрешение старта"
stage: implemented
approval_kind: delegated-planning
layer: local-client
depends_on: [EP-0048-US-0004-TK-0005-opening-only]
files_touched: 2
serves: [AC-01, AC-02]
created: 2026-12-12T08:48:30Z
revision: 1
---

# Список и разрешение старта

## Why

[Рабочая новая игра и явный выбор Demo](../EP-0048-US-0001-scenario-selection.md). В рабочей сборке дать прямой старт в Авроре и возможность явно выбрать прежнее демо.

## Decisions

D. «Сделать отдельный одностанционный сценарий по умолчанию, прежний оставить доступным для выбора.» Уточнение — «Пока только в рабочей сборке. Публичное демо сохранить без изменений.» Замер — «100×, максимальная скорость времени на карте.» Время записи решений см. в [журнале эпика](../../Documentation.md).

## Assumptions

A. Существующий профиль development сохраняет свои служебные возможности. Профиль обычной рабочей сборки выставляет defaultScenario Aurora. Публичный пакет использует отдельную настройку Demo, включая старые пользовательские профили.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine.LocalClient/ScenarioRepository.cs` | `src/DeepSpaceSaga.Engine.LocalClient/ScenarioRepository.cs:24` · `public static ScenarioInfo[] ListScenarios(string scenariosDirectory, bool demoProfile = false)` | Политика выдачи и пути |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0048Us0001Tk0001CatalogTests.cs` | Новый набор DeepSpaceSaga.Engine.Tests | восемь исходных каталогов плюс Aurora → два игровых выбора в рабочем профиле. Невалидный default не превращает Tutorial в новую игру. |

## Public API after the change

Проектируемый контракт — ScenarioRepository.ListScenarios и FindTutorialScenarioPath — отдельная политика запуска рабочей сборки при сохранении совместимых вызовов.

## Implementation steps

1. Разделить явный перечень разрешённых ID и разрешение default. Фильтровать hidden, дубли и битые пакеты независимо.
2. Сохранить технические вызовы development и доступ к demo при неисправном aurora.

## Out of scope

Изменение командной строки, прямой технический запуск тестовых миров, вмешательство в чужие сохранения.

## Invariants

Только профиль aurora рабочей сборки использует мир с единственной станцией и вступление без межстанционной экономики. Demo сохраняет прежние правила и пять станций. Требования к авторитету состояния, валидации до замены сессии и повторам команд заданы в `DB/Documentation/01-Requirements/EngineRequirements.md:13–19,44–51`.

## Tests

Проект `DeepSpaceSaga.Engine.Tests`, новый набор `Ep0048Us0001Tk0001CatalogTests`. Проверка `Ep0048Us0001Tk0001CatalogTests.VerifyCatalog` — восемь исходных каталогов плюс Aurora → два игровых выбора в рабочем профиле. Невалидный default не превращает Tutorial в новую игру.

План после реализации истории из корня DSS. Для долгих наборов запускать по одному методу, лимит процесса 300000 мс с остановкой дерева. Проверить состав TRX и охват всех заявленных случаев.

```powershell
$r = 'D:/DeepSpaceSaga/artifacts/validation/ep-0048/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $r -ErrorAction Stop | Out-Null
$env:TEMP = $env:TMP = $env:DSS_VALIDATION_ROOT = $r
dotnet build tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj -m:1 -nr:false
if ($LASTEXITCODE) { throw 'build' }
dotnet format whitespace src/DeepSpaceSaga.Engine.LocalClient/DeepSpaceSaga.Engine.LocalClient.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Engine.LocalClient/ScenarioRepository.cs
if ($LASTEXITCODE) { throw 'format' }
dotnet format whitespace tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Engine.Tests/Ep0048Us0001Tk0001CatalogTests.cs
if ($LASTEXITCODE) { throw 'format' }
foreach ($profile in @('false')) {
    $dir = Join-Path $r $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $p = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0048Us0001Tk0001CatalogTests.','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx') -RedirectStandardOutput "$dir/test.log" -RedirectStandardError "$dir/test.err"
    if (!$p.WaitForExit(300000)) { $p.Kill($true); throw 'timeout' }
    if ($p.ExitCode) { throw 'test' }
    [xml]$trx = Get-Content -LiteralPath "$dir/focused.trx" -Raw
    if ([int]$trx.TestRun.ResultSummary.Counters.passed -lt 1) { throw 'No passing tests' }
}
git diff --check
```

## Definition of Done

- **AC-01.** С пустым и заполненным каталогом слотов «Новая игра» в рабочем профиле открывает aurora. В списке ровно два выбора, явный Demo запускает пять станций и исходную засаду.
- **AC-02.** Скрытые и служебные каталоги не появляются. Отмена выбора сохраняет прежнюю сессию и слоты. Ошибка загрузки возвращает понятное сообщение, доступен исправный другой сценарий.

- Наблюдаемый вклад тикета подтверждён именованной проверкой выше. Смежные части тех же критериев сверены по карте истории при интеграции.
- Все шаги выполнены в пределах таблицы. Сборка, формат, целевой тест и diff проверены, исходные сбои выделены отдельно. Границы API и инварианты соблюдены, новых скрытых зависимостей нет.

## Self-containment check

Вход — EP-0048-US-0004-TK-0005-opening-only. Результат — список и разрешение старта. В таблице перечислены все разрешённые файлы, ожидаемый эффект указан в Tests. Статус относится только к плану.

## Реализация

Отдельный режим working проверяет пакет кандидата до выдачи. Старые вызовы каталога и Tutorial доступны инструментам.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0001 по разделу Tests. [Реестр](../../Execution.md).
