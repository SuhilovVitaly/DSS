---
epic: EP-0048-aurora-system
story: EP-0048-US-0001-scenario-selection
ticket: EP-0048-US-0001-TK-0003-public-default
title: "Загрузка настроек по профилю"
stage: implemented
approval_kind: delegated-planning
layer: client
depends_on: [EP-0048-US-0001-TK-0002-settings]
files_touched: 6
serves: [AC-01, AC-03]
created: 2026-12-12T08:48:30Z
revision: 1
---

# Загрузка настроек по профилю

## Why

[Рабочая новая игра и явный выбор Demo](../EP-0048-US-0001-scenario-selection.md). В рабочей сборке дать прямой старт в Авроре и возможность явно выбрать прежнее демо.

## Decisions

D. «Сделать отдельный одностанционный сценарий по умолчанию, прежний оставить доступным для выбора.» Уточнение — «Пока только в рабочей сборке. Публичное демо сохранить без изменений.» Замер — «100×, максимальная скорость времени на карте.» Время записи решений см. в [журнале эпика](../../Documentation.md).

## Assumptions

A. Существующий профиль development сохраняет свои служебные возможности. Профиль обычной рабочей сборки выставляет defaultScenario Aurora. Публичный пакет использует отдельную настройку Demo, включая старые пользовательские профили.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj` | `src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj:317` · `<None Update="Scenarios\**\scenario.json">` | Различить настройки поставки |
| `src/DeepSpaceSaga.Client/PublicDemoProfile.cs` | `src/DeepSpaceSaga.Client/PublicDemoProfile.cs:30` · `Prepare(install, profile);` | Сохранить поведение старого профиля |
| `src/DeepSpaceSaga.Client/Program.cs` | `src/DeepSpaceSaga.Client/Program.cs:85` · `public string? GetTutorialScenarioPath()` | Выбор профиля для фабрик |
| `src/DeepSpaceSaga.Client/IGameSessionFactory.cs` | `src/DeepSpaceSaga.Client/IGameSessionFactory.cs:5` · `public interface IGameSessionFactory` | Доступ к явному выбору |
| `tests/DeepSpaceSaga.Client.Tests/Ep0048Us0001Tk0003PublicDefaultTests.cs` | Новый набор DeepSpaceSaga.Client.Tests | проверка чистой public установки и старого профиля с чужим default, запрещён прямой путь Aurora. Рабочая сборка запускает Aurora. |
| `src/DeepSpaceSaga.Engine.LocalClient/ScenarioRepository.cs` | Существующий файл | Обработать ContentException проверяемого пакета для отказа по одному кандидату. |

Расширение до реализации. Обработать ContentException проверяемого пакета для отказа по одному кандидату..

## Public API after the change

No API change.

## Implementation steps

1. Выбирать Settings.Public.json как Settings.json только при сборке публичного профиля. Не раздавать рабочие настройки вторым файлом.
2. Явно разделить публичную и рабочую фабрики запуска и загрузки старых настроек. Проверить прежнюю установку, не переписывать настройки пользователя.

## Out of scope

Изменение командной строки, прямой технический запуск тестовых миров, вмешательство в чужие сохранения.

## Invariants

Только профиль aurora рабочей сборки использует мир с единственной станцией и вступление без межстанционной экономики. Demo сохраняет прежние правила и пять станций. Требования к авторитету состояния, валидации до замены сессии и повторам команд заданы в `DB/Documentation/01-Requirements/EngineRequirements.md:13–19,44–51`.

## Tests

Проект `DeepSpaceSaga.Client.Tests`, новый набор `Ep0048Us0001Tk0003PublicDefaultTests`. Проверка `Ep0048Us0001Tk0003PublicDefaultTests.VerifyPublicDefault` — проверка чистой public установки и старого профиля с чужим default, запрещён прямой путь Aurora. Рабочая сборка запускает Aurora.

План после реализации истории из корня DSS. Для долгих наборов запускать по одному методу, лимит процесса 300000 мс с остановкой дерева. Проверить состав TRX и охват всех заявленных случаев.

```powershell
$r = 'D:/DeepSpaceSaga/artifacts/validation/ep-0048/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $r -ErrorAction Stop | Out-Null
$env:TEMP = $env:TMP = $env:DSS_VALIDATION_ROOT = $r
dotnet build tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -m:1 -nr:false
if ($LASTEXITCODE) { throw 'build' }
dotnet format whitespace src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Client/PublicDemoProfile.cs src/DeepSpaceSaga.Client/Program.cs src/DeepSpaceSaga.Client/IGameSessionFactory.cs
if ($LASTEXITCODE) { throw 'format' }
dotnet format whitespace tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Client.Tests/Ep0048Us0001Tk0003PublicDefaultTests.cs
if ($LASTEXITCODE) { throw 'format' }
foreach ($profile in @('false','true')) {
    $dir = Join-Path $r $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $p = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0048Us0001Tk0003PublicDefaultTests.','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx') -RedirectStandardOutput "$dir/test.log" -RedirectStandardError "$dir/test.err"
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

Вход — EP-0048-US-0001-TK-0002-settings. Результат — загрузка настроек по профилю. В таблице перечислены все разрешённые файлы, ожидаемый эффект указан в Tests. Статус относится только к плану.

## Реализация

Старт учитывает тип поставки, пользовательский каталог хранит предпочтения. Ошибки контента одного владельца локальны.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0001 по разделу Tests. [Реестр](../../Execution.md).
