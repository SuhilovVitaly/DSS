---
epic: EP-0050-scenario-content
story: EP-0050-US-0001-scenario-scope
ticket: EP-0050-US-0001-TK-0001-manifest
title: "Чтение и проверка владельца"
stage: implemented
approval_kind: delegated-planning
layer: engine
depends_on: []
files_touched: 4
serves: [AC-01, AC-02]
created: 2026-12-12T08:52:15Z
revision: 1
---

# Чтение и проверка владельца

## Why

[Изолированный каталог сценария](../EP-0050-US-0001-scenario-scope.md). Автор должен менять реплики и задания одного мира, не затрагивая другой.

## Decisions

D. «Все диалоги и сценарные скрипты нужно перенести в папку сценария». По уникальным ресурсам — «да переносим. если они уникальные. подумай некоторые возможно можно будет переиспользовать». Время записи см. в [журнале эпика](../../Documentation.md).

## Assumptions

A. Использовать ScenarioContent.json рядом с scenario.json. До переключения поставки отсутствие манифеста в прежних сценариях допускает старый загрузчик. Существующий, но битый манифест всегда отклонять.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/Content/ScenarioContent.cs` | Предлагаемый файл, создать к этому шагу или расширить результат предшественника | Тип описания и разрешение путей |
| `src/DeepSpaceSaga.Engine/Content/DialogueContentLoader.cs` | `src/DeepSpaceSaga.Engine/Content/DialogueContentLoader.cs:47` · `public static QuestDefinition[] LoadQuests(string path)` | Агрегация файлов без глобального поиска |
| `src/DeepSpaceSaga.Engine/Content/GameDataRegistry.cs` | `src/DeepSpaceSaga.Engine/Content/GameDataRegistry.cs:34` · `Dialogues = dialogues ?? TypeRegistry<DialogueDefinition>.Empty;` | Локальные таблицы |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0050Us0001Tk0001ManifestTests.cs` | Новый набор DeepSpaceSaga.Engine.Tests | два пакета с ID x, одинаковые ID внутри одного, пустой пакет, ../, чужая ссылка и пропущенный файл. Только первые два отдельных мира и пустой пакет валидны. |

## Public API after the change

Проектируемый контракт — ScenarioContent.json v1 {schemaVersion,scenarioId,storyVersion,story?,dialogues:string[],quests:string[],locales:{ru,en}?,assets:{key:path}?,debugPoints?,capabilities?:string[]}.

## Implementation steps

1. Сверить id с метаданными. Нормализовать относительные пути, запретить выход через ссылки, пустые и конфликтующие ID.
2. Собрать только перечисленные определения, включая пустые наборы, и проверить уникальность внутри типа. Оборачивать ошибки с путём и полем.

## Out of scope

Перенос готовых файлов и обработка старых сохранений относятся к следующим историям.

## Invariants

Активен ровно один сценарный контекст. Невалидный кандидат не меняет мир, язык, кэши или слоты. Без приватных зависимостей между сценариями. Engine применяет эффекты. Требования к авторитету состояния, валидации до замены сессии и повторам команд заданы в `DB/Documentation/01-Requirements/EngineRequirements.md:13–19,44–51`.

## Tests

Проект `DeepSpaceSaga.Engine.Tests`, новый набор `Ep0050Us0001Tk0001ManifestTests`. Проверка `Ep0050Us0001Tk0001ManifestTests.VerifyManifest` — два пакета с ID x, одинаковые ID внутри одного, пустой пакет, ../, чужая ссылка и пропущенный файл. Только первые два отдельных мира и пустой пакет валидны.

План после реализации истории из корня DSS. Для долгих наборов запускать по одному методу, лимит процесса 300000 мс с остановкой дерева. Проверить состав TRX и охват всех заявленных случаев.

```powershell
$r = 'D:/DeepSpaceSaga/artifacts/validation/ep-0050/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $r -ErrorAction Stop | Out-Null
$env:TEMP = $env:TMP = $env:DSS_VALIDATION_ROOT = $r
dotnet build tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj -m:1 -nr:false
if ($LASTEXITCODE) { throw 'build' }
dotnet format whitespace src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Engine/Content/ScenarioContent.cs src/DeepSpaceSaga.Engine/Content/DialogueContentLoader.cs src/DeepSpaceSaga.Engine/Content/GameDataRegistry.cs
if ($LASTEXITCODE) { throw 'format' }
dotnet format whitespace tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Engine.Tests/Ep0050Us0001Tk0001ManifestTests.cs
if ($LASTEXITCODE) { throw 'format' }
foreach ($profile in @('false')) {
    $dir = Join-Path $r $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $p = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0050Us0001Tk0001ManifestTests.','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx') -RedirectStandardOutput "$dir/test.log" -RedirectStandardError "$dir/test.err"
    if (!$p.WaitForExit(300000)) { $p.Kill($true); throw 'timeout' }
    if ($p.ExitCode) { throw 'test' }
    [xml]$trx = Get-Content -LiteralPath "$dir/focused.trx" -Raw
    if ([int]$trx.TestRun.ResultSummary.Counters.passed -lt 1) { throw 'No passing tests' }
}
git diff --check
```

## Definition of Done

- **AC-01.** Загрузить A, затем B с одинаковым dialogueId. Видны разные первые реплики и разные корректные переходы, без перезапуска процесса.
- **AC-02.** Пустые списки допустимы. Несовпадение scenarioId, повтор определения, абсолютный путь, выход за корень и отсутствующий файл дают диагностику с владельцем до смены сессии.

- Наблюдаемый вклад тикета подтверждён именованной проверкой выше. Смежные части тех же критериев сверены по карте истории при интеграции.
- Все шаги выполнены в пределах таблицы. Сборка, формат, целевой тест и diff проверены, исходные сбои выделены отдельно. Границы API и инварианты соблюдены, новых скрытых зависимостей нет.

## Self-containment check

Вход — текущие источники таблицы. Результат — чтение и проверка владельца. В таблице перечислены все разрешённые файлы, ожидаемый эффект указан в Tests. Статус относится только к плану.

## Реализация

ScenarioContent читает только явные списки. Проверяются версия, владелец, уникальность, путь каждого файла и отсутствие reparse points. Повреждённые определения дают ContentException. Подключение к фабрикам следует в TK-0002.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0001 по разделу Tests. [Реестр](../../Execution.md).
