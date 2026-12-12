---
epic: EP-0049-aurora-sabotage
story: EP-0049-US-0003-sabotage-scene
ticket: EP-0049-US-0003-TK-0003-scene-frames
title: "Уникальные иллюстрации катастрофы"
stage: implemented
approval_kind: delegated-planning
layer: content-data
depends_on: [EP-0049-US-0003-TK-0002-scene-state]
files_touched: 4
serves: [AC-03]
created: 2026-12-12T08:43:25Z
revision: 1
---

# Уникальные иллюстрации катастрофы

## Why

После снятия паузы дать капитану время управлять носителем и показать причину его гибели. [История](../EP-0049-US-0003-sabotage-scene.md).

## Decisions

- D-9 · «Короткая сцена из нескольких иллюстраций с репликами. Видим андроида, взрыв изнутри и отделение шаттла.» Исходный журнал EP-0049, повторно зафиксировано 2026-12-12T08:43:25Z.

## Assumptions

A-3 · Засчитывать интервалы положительной линейной скорости относительно карты, в том числе дрейф. Вращение на месте исключить. Граница равна первому физическому миллисекундному отсчёту с накоплением 2 500 мс. Субмиллисекундный остаток хранить по часам движка. Задержка доставки кадра измеряется отдельно.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/Scenarios/Aurora/ScenarioContent.json` | каталог EP-0050 и профиль EP-0048 | Зарегистрировать asset:sabotage и локальный диалог Dialogues/sabotage.json в манифесте Aurora. Раздельно адресовать портрет пленника по текущему участнику. |
| `src/DeepSpaceSaga.Client/Scenarios/Aurora/Images/sabotage.png` | Планируемый файл или результат предшествующего тикета | Поставить оригинальный лист из трёх равных панелей 1280×720 по горизонтали. В первом кадре предусмотреть область под портрет, во втором показать взрыв изнутри, в третьем только один шаттл. Не встраивать текст. |
| `src/DeepSpaceSaga.Client/Scenarios/Aurora/Dialogues/sabotage.json` | Планируемый файл или результат предшествующего тикета | Создать три неперескакиваемых узла и переходы штатного диалога, ручной запуск и отмена закрыты. Привязать завершение к evacuationConfirmed. |
| `tests/DeepSpaceSaga.Client.Tests/Aurora/Ep0049Us0003Tk0003Tests.cs` | Новый тест в DeepSpaceSaga.Client.Tests | `Ep0049Us0003Tk0003Tests.SceneBundle` — По манифесту прочитать лист и JSON вне исходных папок. Проверить геометрию, различные изображения, ручной порядок трёх узлов. Визуальную проверку делает владелец отдельно. |

## Public API after the change

Предлагаемый контракт или граница изменения. Изображение 3840×720 в assets.sabotage, порядок индексов 0, 1, 2 для captive, explosion, escape. Текстовые ключи Aurora.Sabotage.Captive, Explosion и Escape с общим префиксом.

## Implementation steps

1. Зарегистрировать asset:sabotage и локальный диалог Dialogues/sabotage.json в манифесте Aurora. Раздельно адресовать портрет пленника по текущему участнику.
2. Поставить оригинальный лист из трёх равных панелей 1280×720 по горизонтали. В первом кадре предусмотреть область под портрет, во втором показать взрыв изнутри, в третьем только один шаттл. Не встраивать текст.
3. Создать три неперескакиваемых узла и переходы штатного диалога, ручной запуск и отмена закрыты. Привязать завершение к evacuationConfirmed.
4. Проверить `Ep0049Us0003Tk0003Tests.SceneBundle` по случаям ниже.

## Out of scope

Управление новым кораблём до завершения сцены, пропуск сцены, спасение дополнительных людей. Изменения вне указанного слоя и таблицы исключены.

## Invariants

Ограничить новые правила сценарием aurora в рабочей сборке. Хранить состояние в Engine, не применять эффект повторно при доставке команды или загрузке. Проверять кандидата до замены мира (`DB/Documentation/01-Requirements/EngineRequirements.md:13–19,43–51,150–152`).

## Tests

План для `DeepSpaceSaga.Client.Tests` из корня DSS. Новый тест `Ep0049Us0003Tk0003Tests.SceneBundle` — По манифесту прочитать лист и JSON вне исходных папок. Проверить геометрию, различные изображения, ручной порядок трёх узлов. Визуальную проверку делает владелец отдельно.

Запускать по завершении истории с внешним ограничением дерева каждого тестового процесса 300000 мс. При таймауте остановить дерево, записать ошибку. Проверить формат затронутых файлов C# в соответствующем проекте. Тесты и сборка при планировании не выполнялись.

```powershell
$r = 'D:/DeepSpaceSaga/artifacts/validation/ep-0049/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $r -ErrorAction Stop | Out-Null
$env:TEMP = $env:TMP = $env:DSS_VALIDATION_ROOT = $r
dotnet build tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -m:1 -nr:false
if ($LASTEXITCODE) { throw 'build' }
dotnet format whitespace tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Client.Tests/Aurora/Ep0049Us0003Tk0003Tests.cs
if ($LASTEXITCODE) { throw 'format' }
foreach ($profile in @('false')) {
    $dir = Join-Path $r $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $p = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0049Us0003Tk0003Tests.SceneBundle','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx') -RedirectStandardOutput "$dir/test.log" -RedirectStandardError "$dir/test.err"
    if (!$p.WaitForExit(300000)) { $p.Kill($true); throw 'timeout' }
    if ($p.ExitCode) { throw 'test' }
    [xml]$trx = Get-Content -LiteralPath "$dir/focused.trx" -Raw
    if ([int]$trx.TestRun.ResultSummary.Counters.passed -lt 1) { throw 'No passing tests' }
}
git diff --check
```

## Definition of Done

- **AC-03** Три разных иллюстрированных кадра идут по порядку. На первом узнаваем именно выбранный андроид. На последнем один шаттл, подтверждена гибель остальных. На паузе закрыты команды мира, автопролистывания нет.

- Вклад тикета проверен указанным тестом. Для совместных критериев целое проверяется по карте истории.
- Все шаги, границы файлов, контракт и инварианты соблюдены. Сборка и проверка формата прошли либо исходное падение выделено отдельно. Проверки, фактический diff и допущения отражены в Board.

## Self-containment check

Входы — `EP-0049-US-0003-TK-0002-scene-state`. Состав работы задан таблицей файлов, проверяемый результат — `Ep0049Us0003Tk0003Tests.SceneBundle`. При расхождении поставленного контракта и плана сначала синхронизировать карточку с фактическим владельцем.

## Реализация

Оригинальные три иллюстрации imagegen упакованы в полосу без надписей. Область слева зарезервирована под фактического пленника. Переходы обязательны, последний узел закрывает штатное подтверждение.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0003 по разделу Tests. [Реестр](../../Execution.md).
