---
epic: EP-0050-scenario-content
story: EP-0050-US-0004-packaged-scenarios
ticket: EP-0050-US-0004-TK-0002-check-package
title: "Проверка комплекта без запуска окна"
stage: implemented
approval_kind: delegated-planning
layer: tooling
depends_on: [EP-0050-US-0004-TK-0001-publish-content]
files_touched: 3
serves: [AC-01, AC-02, AC-03]
created: 2026-12-12T08:43:45Z
revision: 1
---

# Проверка комплекта без запуска окна

## Why

[Сценарии в чистой установке](../EP-0050-US-0004-packaged-scenarios.md). Проверить вложенные файлы в фактической поставке без доступа к исходному дереву.

## Decisions

D. «Все диалоги и сценарные скрипты нужно перенести в папку сценария». По уникальным ресурсам — «да переносим. если они уникальные. подумай некоторые возможно можно будет переиспользовать». Время записи см. в [журнале эпика](../../Documentation.md).

## Assumptions

A. Рабочий пакет включает весь разрешённый локальный контент. Публичный получает только Demo и необходимые общие данные. Проверки выполняются на чистом выходе отдельно от исходников.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `tools/DeepSpaceSaga.Performance/DemoReleaseAcceptance.cs` | `tools/DeepSpaceSaga.Performance/DemoReleaseAcceptance.cs:109` · `internal static readonly string[] Required = ["DeepSpaceSaga.Client.exe", "DeepSpaceSaga.Client` | Список и проверка пакета |
| `tools/DeepSpaceSaga.Performance/ScenarioPackageCheck.cs` | Предлагаемый файл, создать к этому шагу или расширить результат предшественника | Проверка графа установки и штатных сессий |
| `tools/DeepSpaceSaga.Performance.Tests/Ep0050Us0004Tk0002CheckPackageTests.cs` | Новый набор DeepSpaceSaga.Performance.Tests | битый комплект отклоняется с именем файла. В рабочем A → B → A реплика верна, публичный комплект не содержит альтернативного старта и точек. |

## Public API after the change

No API change.

## Implementation steps

1. В проверке комплекта пройти граф ссылок с учётом общих ресурсов W10. Открыть настоящую локальную сессию и дважды восстановить диалог.
2. Сопоставить развёрнутые комплекты, воспроизвести удаление одного приватного файла на временной копии.

## Out of scope

Фактическая публикация, запуск игры и включение Авроры в публичный профиль.

## Invariants

Активен ровно один сценарный контекст. Невалидный кандидат не меняет мир, язык, кэши или слоты. Без приватных зависимостей между сценариями. Engine применяет эффекты. Требования к авторитету состояния, валидации до замены сессии и повторам команд заданы в `DB/Documentation/01-Requirements/EngineRequirements.md:13–19,44–51`.

## Tests

Проект `DeepSpaceSaga.Performance.Tests`, новый набор `Ep0050Us0004Tk0002CheckPackageTests`. Проверка `Ep0050Us0004Tk0002CheckPackageTests.VerifyCheckPackage` — битый комплект отклоняется с именем файла. В рабочем A → B → A реплика верна, публичный комплект не содержит альтернативного старта и точек.

План после реализации истории из корня DSS. Для долгих наборов запускать по одному методу, лимит процесса 300000 мс с остановкой дерева. Проверить состав TRX и охват всех заявленных случаев.

```powershell
$r = 'D:/DeepSpaceSaga/artifacts/validation/ep-0050/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $r -ErrorAction Stop | Out-Null
$env:TEMP = $env:TMP = $env:DSS_VALIDATION_ROOT = $r
dotnet build tools/DeepSpaceSaga.Performance.Tests/DeepSpaceSaga.Performance.Tests.csproj -m:1 -nr:false
if ($LASTEXITCODE) { throw 'build' }
dotnet format whitespace tools/DeepSpaceSaga.Performance/DeepSpaceSaga.Performance.csproj --verify-no-changes --no-restore --include tools/DeepSpaceSaga.Performance/DemoReleaseAcceptance.cs tools/DeepSpaceSaga.Performance/ScenarioPackageCheck.cs
if ($LASTEXITCODE) { throw 'format' }
dotnet format whitespace tools/DeepSpaceSaga.Performance.Tests/DeepSpaceSaga.Performance.Tests.csproj --verify-no-changes --no-restore --include tools/DeepSpaceSaga.Performance.Tests/Ep0050Us0004Tk0002CheckPackageTests.cs
if ($LASTEXITCODE) { throw 'format' }
foreach ($profile in @('false')) {
    $dir = Join-Path $r $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $p = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tools/DeepSpaceSaga.Performance.Tests/DeepSpaceSaga.Performance.Tests.csproj','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0050Us0004Tk0002CheckPackageTests.','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx') -RedirectStandardOutput "$dir/test.log" -RedirectStandardError "$dir/test.err"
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

Вход — EP-0050-US-0004-TK-0001-publish-content. Результат — проверка комплекта без запуска окна. В таблице перечислены все разрешённые файлы, ожидаемый эффект указан в Tests. Статус относится только к плану.

## Реализация

Добавлена отдельная проверка без окон. Сравнивает хеши build и publish, проверяет транзитивные ссылки, реальную смену мира и двукратное продолжение с переходом к капитану. Повреждение моделируется на временных данных установки. Проверен diff, вызов внешнего executable не входит в тестовый путь.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0004 по разделу Tests. [Реестр](../../Execution.md).
