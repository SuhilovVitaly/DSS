---
epic: EP-0050-scenario-content
story: EP-0050-US-0004-packaged-scenarios
ticket: EP-0050-US-0004-TK-0001-publish-content
title: "Копирование только разрешённого содержимого"
stage: implemented
approval_kind: delegated-planning
layer: client
depends_on: [EP-0050-US-0002-TK-0005-old-story, EP-0050-US-0003-TK-0005-story-views]
files_touched: 4
serves: [AC-01, AC-02, AC-03]
created: 2026-12-12T08:43:45Z
revision: 1
---

# Копирование только разрешённого содержимого

## Why

[Сценарии в чистой установке](../EP-0050-US-0004-packaged-scenarios.md). Проверить вложенные файлы в фактической поставке без доступа к исходному дереву.

## Decisions

D. «Все диалоги и сценарные скрипты нужно перенести в папку сценария». По уникальным ресурсам — «да переносим. если они уникальные. подумай некоторые возможно можно будет переиспользовать». Время записи см. в [журнале эпика](../../Documentation.md).

## Assumptions

A. Рабочий пакет включает весь разрешённый локальный контент. Публичный получает только Demo и необходимые общие данные. Проверки выполняются на чистом выходе отдельно от исходников.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj` | `src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj:317` · `<None Update="Scenarios\**\scenario.json">` | Правила поставки по профилю |
| `src/DeepSpaceSaga.Client/PublicDemoProfile.cs` | `src/DeepSpaceSaga.Client/PublicDemoProfile.cs:30` · `Prepare(install, profile);` | Настройки старого профиля и проверка установки |
| `src/DeepSpaceSaga.Client/Program.cs` | `src/DeepSpaceSaga.Client/Program.cs:72` · `public IGameSessionConnection CreateSessionFromScenario(string scenarioPath)` | Пути к установленным ресурсам |
| `tests/DeepSpaceSaga.Client.Tests/Ep0050Us0004Tk0001PublishContentTests.cs` | Новый набор DeepSpaceSaga.Client.Tests | из чистого рабочего выхода доступны два пакета, из public только Demo. Кэш настроек из старого профиля не подменяет содержимое установки. |

## Public API after the change

No API change.

## Implementation steps

1. Включить вложенные JSON, локали и иллюстрации в build и publish. Применить список поставки для публичной конфигурации и исключить файлы отладки.
2. Проверить открытие из установки при ранее созданном профиле, используя корень пакета для статических данных.

## Out of scope

Фактическая публикация, запуск игры и включение Авроры в публичный профиль.

## Invariants

Активен ровно один сценарный контекст. Невалидный кандидат не меняет мир, язык, кэши или слоты. Без приватных зависимостей между сценариями. Engine применяет эффекты. Требования к авторитету состояния, валидации до замены сессии и повторам команд заданы в `DB/Documentation/01-Requirements/EngineRequirements.md:13–19,44–51`.

## Tests

Проект `DeepSpaceSaga.Client.Tests`, новый набор `Ep0050Us0004Tk0001PublishContentTests`. Проверка `Ep0050Us0004Tk0001PublishContentTests.VerifyPublishContent` — из чистого рабочего выхода доступны два пакета, из public только Demo. Кэш настроек из старого профиля не подменяет содержимое установки.

План после реализации истории из корня DSS. Для долгих наборов запускать по одному методу, лимит процесса 300000 мс с остановкой дерева. Проверить состав TRX и охват всех заявленных случаев.

```powershell
$r = 'D:/DeepSpaceSaga/artifacts/validation/ep-0050/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $r -ErrorAction Stop | Out-Null
$env:TEMP = $env:TMP = $env:DSS_VALIDATION_ROOT = $r
dotnet build tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -m:1 -nr:false
if ($LASTEXITCODE) { throw 'build' }
dotnet format whitespace src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Client/PublicDemoProfile.cs src/DeepSpaceSaga.Client/Program.cs
if ($LASTEXITCODE) { throw 'format' }
dotnet format whitespace tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Client.Tests/Ep0050Us0004Tk0001PublishContentTests.cs
if ($LASTEXITCODE) { throw 'format' }
foreach ($profile in @('false','true')) {
    $dir = Join-Path $r $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $p = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0050Us0004Tk0001PublishContentTests.','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx') -RedirectStandardOutput "$dir/test.log" -RedirectStandardError "$dir/test.err"
    if (!$p.WaitForExit(300000)) { $p.Kill($true); throw 'timeout' }
    if ($p.ExitCode) { throw 'test' }
    [xml]$trx = Get-Content -LiteralPath "$dir/focused.trx" -Raw
    if ([int]$trx.TestRun.ResultSummary.Counters.passed -lt 1) { throw 'No passing tests' }
}
git diff --check
```

## Definition of Done

- **AC-01.** В рабочем выходе Demo и контрольный пакет запускаются без исходных каталогов. Загрузить диалог из слота, переключить язык, перейти дальше и сверить кадр.
- **AC-02.** В публичном выходе нет второго сценария, DebugPoints и приватных тестовых файлов. Старый пользовательский профиль продолжает запускать прежнее Demo.
- **AC-03.** Сравнить манифесты и все транзитивные зависимости в build и publish. Удаление обязательного вложенного файла приводит к диагностируемому отказу проверки.

- Наблюдаемый вклад тикета подтверждён именованной проверкой выше. Смежные части тех же критериев сверены по карте истории при интеграции.
- Все шаги выполнены в пределах таблицы. Сборка, формат, целевой тест и diff проверены, исходные сбои выделены отдельно. Границы API и инварианты соблюдены, новых скрытых зависимостей нет.

## Self-containment check

Вход — EP-0050-US-0002-TK-0005-old-story, EP-0050-US-0003-TK-0005-story-views. Результат — копирование только разрешённого содержимого. В таблице перечислены все разрешённые файлы, ожидаемый эффект указан в Tests. Статус относится только к плану.

## Реализация

Установка задаёт статические настройки отдельно от изменяемого профиля. Добавлены исключения тестовых файлов и точек в public. Проверены чистые Debug build и publish в dev4, pub4 и одноимённых каталогах с суффиксом -publish, в public только Demo и _Shared. Игра не запускалась.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0004 по разделу Tests. [Реестр](../../Execution.md).
