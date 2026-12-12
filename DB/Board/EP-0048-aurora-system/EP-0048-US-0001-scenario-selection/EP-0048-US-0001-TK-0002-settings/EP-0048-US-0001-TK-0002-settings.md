---
epic: EP-0048-aurora-system
story: EP-0048-US-0001-scenario-selection
ticket: EP-0048-US-0001-TK-0002-settings
title: "Два профиля настроек запуска"
stage: implemented
approval_kind: delegated-planning
layer: content-data
depends_on: [EP-0048-US-0001-TK-0001-catalog]
files_touched: 3
serves: [AC-01, AC-03]
created: 2026-12-12T08:48:30Z
revision: 1
---

# Два профиля настроек запуска

## Why

[Рабочая новая игра и явный выбор Demo](../EP-0048-US-0001-scenario-selection.md). В рабочей сборке дать прямой старт в Авроре и возможность явно выбрать прежнее демо.

## Decisions

D. «Сделать отдельный одностанционный сценарий по умолчанию, прежний оставить доступным для выбора.» Уточнение — «Пока только в рабочей сборке. Публичное демо сохранить без изменений.» Замер — «100×, максимальная скорость времени на карте.» Время записи решений см. в [журнале эпика](../../Documentation.md).

## Assumptions

A. Существующий профиль development сохраняет свои служебные возможности. Профиль обычной рабочей сборки выставляет defaultScenario Aurora. Публичный пакет использует отдельную настройку Demo, включая старые пользовательские профили.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/Settings.json` | `src/DeepSpaceSaga.Client/Settings.json:23` · `"defaultScenario": "Scenarios/Demo/scenario.json",` | Рабочий вариант |
| `src/DeepSpaceSaga.Client/Settings.Public.json` | Предлагаемый файл, создать к этому шагу или расширить результат предшественника | Публичный вариант |
| `tests/DeepSpaceSaga.Client.Tests/Ep0048Us0001Tk0002SettingsTests.cs` | Новый набор DeepSpaceSaga.Client.Tests | оба файла настроек разрешают нужный ID из чистой установки соответствующего профиля. |

## Public API after the change

Проектируемый контракт — Settings.json.defaultScenario=Scenarios/Aurora/scenario.json для рабочей сборки. Settings.Public.json закрепляет Demo.

## Implementation steps

1. Развести значения старта, сохранив пути общей библиотеки после миграции.
2. Проверить одинаковые пользовательские настройки и отсутствие влияния на выбранные ранее слоты.

## Out of scope

Изменение командной строки, прямой технический запуск тестовых миров, вмешательство в чужие сохранения.

## Invariants

Только профиль aurora рабочей сборки использует мир с единственной станцией и вступление без межстанционной экономики. Demo сохраняет прежние правила и пять станций. Требования к авторитету состояния, валидации до замены сессии и повторам команд заданы в `DB/Documentation/01-Requirements/EngineRequirements.md:13–19,44–51`.

## Tests

Проект `DeepSpaceSaga.Client.Tests`, новый набор `Ep0048Us0001Tk0002SettingsTests`. Проверка `Ep0048Us0001Tk0002SettingsTests.VerifySettings` — оба файла настроек разрешают нужный ID из чистой установки соответствующего профиля.

План после реализации истории из корня DSS. Для долгих наборов запускать по одному методу, лимит процесса 300000 мс с остановкой дерева. Проверить состав TRX и охват всех заявленных случаев.

```powershell
$r = 'D:/DeepSpaceSaga/artifacts/validation/ep-0048/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $r -ErrorAction Stop | Out-Null
$env:TEMP = $env:TMP = $env:DSS_VALIDATION_ROOT = $r
dotnet build tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -m:1 -nr:false
if ($LASTEXITCODE) { throw 'build' }
dotnet format whitespace tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Client.Tests/Ep0048Us0001Tk0002SettingsTests.cs
if ($LASTEXITCODE) { throw 'format' }
foreach ($profile in @('false')) {
    $dir = Join-Path $r $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $p = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0048Us0001Tk0002SettingsTests.','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx') -RedirectStandardOutput "$dir/test.log" -RedirectStandardError "$dir/test.err"
    if (!$p.WaitForExit(300000)) { $p.Kill($true); throw 'timeout' }
    if ($p.ExitCode) { throw 'test' }
    [xml]$trx = Get-Content -LiteralPath "$dir/focused.trx" -Raw
    if ([int]$trx.TestRun.ResultSummary.Counters.passed -lt 1) { throw 'No passing tests' }
}
git diff --check
```

## Definition of Done

- **AC-01.** С пустым и заполненным каталогом слотов «Новая игра» в рабочем профиле открывает aurora. В списке ровно два выбора, явный Demo запускает пять станций и исходную засаду.
- **AC-03.** В public как с чистым, так и со старым профилем доступны только прежние запуск и продолжение. Выбор Aurora через явный путь отклонён.

- Наблюдаемый вклад тикета подтверждён именованной проверкой выше. Смежные части тех же критериев сверены по карте истории при интеграции.
- Все шаги выполнены в пределах таблицы. Сборка, формат, целевой тест и diff проверены, исходные сбои выделены отдельно. Границы API и инварианты соблюдены, новых скрытых зависимостей нет.

## Self-containment check

Вход — EP-0048-US-0001-TK-0001-catalog. Результат — два профиля настроек запуска. В таблице перечислены все разрешённые файлы, ожидаемый эффект указан в Tests. Статус относится только к плану.

## Реализация

Настройки различаются ровно путём пакета. Пользовательские слоты не изменяются.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0001 по разделу Tests. [Реестр](../../Execution.md).
