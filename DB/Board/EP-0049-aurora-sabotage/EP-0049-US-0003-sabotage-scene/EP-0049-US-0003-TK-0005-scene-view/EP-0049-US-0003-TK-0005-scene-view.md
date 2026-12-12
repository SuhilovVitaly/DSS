---
epic: EP-0049-aurora-sabotage
story: EP-0049-US-0003-sabotage-scene
ticket: EP-0049-US-0003-TK-0005-scene-view
title: "Пленный узнаваем при любом выборе"
stage: implemented
approval_kind: delegated-planning
layer: client
depends_on: [EP-0049-US-0003-TK-0004-scene-script]
files_touched: 3
serves: [AC-02, AC-03]
created: 2026-12-12T08:43:25Z
revision: 1
---

# Пленный узнаваем при любом выборе

## Why

После снятия паузы дать капитану время управлять носителем и показать причину его гибели. [История](../EP-0049-US-0003-sabotage-scene.md).

## Decisions

- D-9 · «Короткая сцена из нескольких иллюстраций с репликами. Видим андроида, взрыв изнутри и отделение шаттла.» Исходный журнал EP-0049, повторно зафиксировано 2026-12-12T08:43:25Z.

## Assumptions

A-3 · Засчитывать интервалы положительной линейной скорости относительно карты, в том числе дрейф. Вращение на месте исключить. Граница равна первому физическому миллисекундному отсчёту с накоплением 2 500 мс. Субмиллисекундный остаток хранить по часам движка. Задержка доставки кадра измеряется отдельно.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DialogueScreen.cs` | `src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DialogueScreen.cs:205` AddressedPrisoner связан с прежним ID допроса | Открывать представление по принятому FrameId из Aurora, удерживать ввод до подтверждения. Привязать портрет к ParticipantId как при допросе. |
| `src/DeepSpaceSaga.Client/UI/Screens/Dialogue/SabotageStoryboard.cs` | Планируемый файл или результат предшествующего тикета | Скомпоновать панель из локального ресурса с текущим портретом, именем, репликой и кнопкой продолжения. Вписывать и переносить RU/EN. Освободить картинки при смене сессии. |
| `tests/DeepSpaceSaga.Client.Tests/Aurora/Ep0049Us0003Tk0005Tests.cs` | Новый тест в DeepSpaceSaga.Client.Tests | `Ep0049Us0003Tk0005Tests.FrameIdentity` — В headless-отрисовке сравнить двух разных пленных и капсулу. Текст читается при 1280×720 и 1920×1080, последний кадр не меняется от времени. Два нажатия до receipt дают один запрос. |

## Public API after the change

Предлагаемый контракт или граница изменения. No API change. Сопоставление Aurora.FrameId с панелью TK-0003, использование фактического PrisonerSnapshot.

## Implementation steps

1. Открывать представление по принятому FrameId из Aurora, удерживать ввод до подтверждения. Привязать портрет к ParticipantId как при допросе.
2. Скомпоновать панель из локального ресурса с текущим портретом, именем, репликой и кнопкой продолжения. Вписывать и переносить RU/EN. Освободить картинки при смене сессии.
3. Проверить `Ep0049Us0003Tk0005Tests.FrameIdentity` по случаям ниже.

## Out of scope

Управление новым кораблём до завершения сцены, пропуск сцены, спасение дополнительных людей. Изменения вне указанного слоя и таблицы исключены.

## Invariants

Ограничить новые правила сценарием aurora в рабочей сборке. Хранить состояние в Engine, не применять эффект повторно при доставке команды или загрузке. Проверять кандидата до замены мира (`DB/Documentation/01-Requirements/EngineRequirements.md:13–19,43–51,150–152`).

## Tests

План для `DeepSpaceSaga.Client.Tests` из корня DSS. Новый тест `Ep0049Us0003Tk0005Tests.FrameIdentity` — В headless-отрисовке сравнить двух разных пленных и капсулу. Текст читается при 1280×720 и 1920×1080, последний кадр не меняется от времени. Два нажатия до receipt дают один запрос.

Запускать по завершении истории с внешним ограничением дерева каждого тестового процесса 300000 мс. При таймауте остановить дерево, записать ошибку. Проверить формат затронутых файлов C# в соответствующем проекте. Тесты и сборка при планировании не выполнялись.

```powershell
$r = 'D:/DeepSpaceSaga/artifacts/validation/ep-0049/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $r -ErrorAction Stop | Out-Null
$env:TEMP = $env:TMP = $env:DSS_VALIDATION_ROOT = $r
dotnet build tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -m:1 -nr:false
if ($LASTEXITCODE) { throw 'build' }
dotnet format whitespace src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DialogueScreen.cs src/DeepSpaceSaga.Client/UI/Screens/Dialogue/SabotageStoryboard.cs
if ($LASTEXITCODE) { throw 'format' }
dotnet format whitespace tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Client.Tests/Aurora/Ep0049Us0003Tk0005Tests.cs
if ($LASTEXITCODE) { throw 'format' }
foreach ($profile in @('false')) {
    $dir = Join-Path $r $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $p = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0049Us0003Tk0005Tests.FrameIdentity','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx') -RedirectStandardOutput "$dir/test.log" -RedirectStandardError "$dir/test.err"
    if (!$p.WaitForExit(300000)) { $p.Kill($true); throw 'timeout' }
    if ($p.ExitCode) { throw 'test' }
    [xml]$trx = Get-Content -LiteralPath "$dir/focused.trx" -Raw
    if ([int]$trx.TestRun.ResultSummary.Counters.passed -lt 1) { throw 'No passing tests' }
}
git diff --check
```

## Definition of Done

- **AC-02** На 2 499 мс сцены нет. При переходе порога крупным шагом остановить мир в той же позиции и в то же время, что при малых шагах. Загрузка на границе и внутри сцены восстанавливает остаток или конкретный кадр.
- **AC-03** Три разных иллюстрированных кадра идут по порядку. На первом узнаваем именно выбранный андроид. На последнем один шаттл, подтверждена гибель остальных. На паузе закрыты команды мира, автопролистывания нет.

- Вклад тикета проверен указанным тестом. Для совместных критериев целое проверяется по карте истории.
- Все шаги, границы файлов, контракт и инварианты соблюдены. Сборка и проверка формата прошли либо исходное падение выделено отдельно. Проверки, фактический diff и допущения отражены в Board.

## Self-containment check

Входы — `EP-0049-US-0003-TK-0004-scene-script`. Состав работы задан таблицей файлов, проверяемый результат — `Ep0049Us0003Tk0005Tests.FrameIdentity`. При расхождении поставленного контракта и плана сначала синхронизировать карточку с фактическим владельцем.

## Реализация

Атлас и портрет принадлежат экрану. Область нажатия повторяет геометрию кнопки, повторные клики блокирует действующий механизм ожидания ответа. Сравниваем кадры на двух разрешениях.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0003 по разделу Tests. [Реестр](../../Execution.md).
