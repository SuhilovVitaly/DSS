---
epic: EP-0048-aurora-system
story: EP-0048-US-0005-profile-regression
ticket: EP-0048-US-0005-TK-0001-profile-check
title: "Сквозная проверка профиля старта"
stage: implemented
approval_kind: delegated-planning
layer: client
depends_on: [EP-0048-US-0002-TK-0003-alternate, EP-0048-US-0003-TK-0004-measure]
files_touched: 3
serves: [AC-01, AC-02, AC-03]
created: 2026-12-12T08:48:32Z
revision: 1
---

# Сквозная проверка профиля старта

## Why

[Проверка двух вариантов поставки](../EP-0048-US-0005-profile-regression.md). Проверить границу рабочей и публичной игры с обеих сторон.

## Decisions

D. «Сделать отдельный одностанционный сценарий по умолчанию, прежний оставить доступным для выбора.» Уточнение — «Пока только в рабочей сборке. Публичное демо сохранить без изменений.» Замер — «100×, максимальная скорость времени на карте.» Время записи решений см. в [журнале эпика](../../Documentation.md).

## Assumptions

A. Эта проверка охватывает готовность профиля до финальной постановки. Полное прохождение с катастрофой повторяет EP-0049.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/Program.cs` | `src/DeepSpaceSaga.Client/Program.cs:80` · `public ScenarioInfo[] ListScenarios()` | Путь меню и выбора |
| `src/DeepSpaceSaga.Client/PublicDemoProfile.cs` | `src/DeepSpaceSaga.Client/PublicDemoProfile.cs:20` · `internal static async Task VerifyInstallation(string output)` | Сохранить проверку прежнего публичного мира |
| `tests/DeepSpaceSaga.Client.Tests/Ep0048Us0005Tk0001ProfileCheckTests.cs` | Новый набор DeepSpaceSaga.Client.Tests | рабочий профиль с пустым и старым каталогом, public со старым Demo. Ошибка во втором сценарии не меняет первый. |

## Public API after the change

No API change.

## Implementation steps

1. Подготовить отдельные корни установки и настроек для каждого профиля.
2. Проверить доступные кнопки, смену языка, загрузку и отказ при повреждении ресурса в копии.

## Out of scope

Публикация игры и включение нового сценария в публичный релиз.

## Invariants

Только профиль aurora рабочей сборки использует мир с единственной станцией и вступление без межстанционной экономики. Demo сохраняет прежние правила и пять станций. Требования к авторитету состояния, валидации до замены сессии и повторам команд заданы в `DB/Documentation/01-Requirements/EngineRequirements.md:13–19,44–51`.

## Tests

Проект `DeepSpaceSaga.Client.Tests`, новый набор `Ep0048Us0005Tk0001ProfileCheckTests`. Проверка `Ep0048Us0005Tk0001ProfileCheckTests.VerifyProfileCheck` — рабочий профиль с пустым и старым каталогом, public со старым Demo. Ошибка во втором сценарии не меняет первый.

План после реализации истории из корня DSS. Для долгих наборов запускать по одному методу, лимит процесса 300000 мс с остановкой дерева. Проверить состав TRX и охват всех заявленных случаев.

```powershell
$r = 'D:/DeepSpaceSaga/artifacts/validation/ep-0048/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $r -ErrorAction Stop | Out-Null
$env:TEMP = $env:TMP = $env:DSS_VALIDATION_ROOT = $r
dotnet build tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -m:1 -nr:false
if ($LASTEXITCODE) { throw 'build' }
dotnet format whitespace src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Client/Program.cs src/DeepSpaceSaga.Client/PublicDemoProfile.cs
if ($LASTEXITCODE) { throw 'format' }
dotnet format whitespace tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Client.Tests/Ep0048Us0005Tk0001ProfileCheckTests.cs
if ($LASTEXITCODE) { throw 'format' }
foreach ($profile in @('false','true')) {
    $dir = Join-Path $r $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $p = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0048Us0005Tk0001ProfileCheckTests.','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx') -RedirectStandardOutput "$dir/test.log" -RedirectStandardError "$dir/test.err"
    if (!$p.WaitForExit(300000)) { $p.Kill($true); throw 'timeout' }
    if ($p.ExitCode) { throw 'test' }
    [xml]$trx = Get-Content -LiteralPath "$dir/focused.trx" -Raw
    if ([int]$trx.TestRun.ResultSummary.Counters.passed -lt 1) { throw 'No passing tests' }
}
git diff --check
```

## Definition of Done

- **AC-01.** В чистой рабочей поставке от настройки до первого диалога работают default, выбор Demo и продолжение обоих слотов. Проверить RU и EN.
- **AC-02.** В публичной поставке остались прежние старт, меню и продолжение. Нет каталога Aurora, её точек или приватных материалов. Удаление исходных каталогов не влияет на пакет.
- **AC-03.** Повреждение одной локальной сцены в копии рабочей поставки блокирует только её сценарий. Остальной мир, активный слот и ранее настроенный язык сохраняются.

- Наблюдаемый вклад тикета подтверждён именованной проверкой выше. Смежные части тех же критериев сверены по карте истории при интеграции.
- Все шаги выполнены в пределах таблицы. Сборка, формат, целевой тест и diff проверены, исходные сбои выделены отдельно. Границы API и инварианты соблюдены, новых скрытых зависимостей нет.

## Self-containment check

Вход — EP-0048-US-0002-TK-0003-alternate, EP-0048-US-0003-TK-0004-measure. Результат — сквозная проверка профиля старта. В таблице перечислены все разрешённые файлы, ожидаемый эффект указан в Tests. Статус относится только к плану.

## Реализация

Отдельный каталог настроек и повреждённая копия сцены. Проверка текущей реплики в двух языках без окна.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0005 по разделу Tests. [Реестр](../../Execution.md).
