---
epic: EP-0049-aurora-sabotage
story: EP-0049-US-0003-sabotage-scene
ticket: EP-0049-US-0003-TK-0002-scene-state
title: "Обязательная сцена с сохранением кадра"
stage: implemented
approval_kind: delegated-planning
layer: engine
depends_on: [EP-0049-US-0003-TK-0001-motion-cut]
files_touched: 7
serves: [AC-02, AC-03]
created: 2026-12-12T08:43:25Z
revision: 1
---

# Обязательная сцена с сохранением кадра

## Why

После снятия паузы дать капитану время управлять носителем и показать причину его гибели. [История](../EP-0049-US-0003-sabotage-scene.md).

## Decisions

- D-9 · «Короткая сцена из нескольких иллюстраций с репликами. Видим андроида, взрыв изнутри и отделение шаттла.» Исходный журнал EP-0049, повторно зафиксировано 2026-12-12T08:43:25Z.

## Assumptions

A-3 · Засчитывать интервалы положительной линейной скорости относительно карты, в том числе дрейф. Вращение на месте исключить. Граница равна первому физическому миллисекундному отсчёту с накоплением 2 500 мс. Субмиллисекундный остаток хранить по часам движка. Задержка доставки кадра измеряется отдельно.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.AuroraOpening.cs` | Планируемый файл или результат предшествующего тикета | Расширить обработчик US-0002 событием motionReached и действием showSabotage. Сопоставить участника с OpeningPrisonerId, открыть кадр 1 на паузе и транслировать FrameId. |
| `src/DeepSpaceSaga.Engine/Dialogue/SimulationEngine.Dialogue.cs` | `src/DeepSpaceSaga.Engine/Dialogue/SimulationEngine.Dialogue.cs:115` доступ к раскрытию аванпоста зависит от BuildOpeningInvestigation | Для модального диалога принимать только штатный выбор следующего узла с текущей ревизией. На финальном подтверждении передать событие evacuationConfirmed. Пока обработчик передачи отсутствует, оставлять последний кадр на паузе. |
| `src/DeepSpaceSaga.Engine/SimulationEngine.OpeningInvestigation.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.OpeningInvestigation.cs:13` проверка фазы, координат и участника при загрузке | Проверять согласованность фазы, ID кадра, счётчика, победы и пленного перед заменой мира. Отказать при невозможной комбинации. |
| `src/DeepSpaceSaga.Engine/SimulationEngine.TacticalBattle.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.TacticalBattle.cs:60` вход в подготовленный бой initial | Закрыть повторный запуск боя во время course и sabotage через публичную команду движка. |
| `tests/DeepSpaceSaga.Engine.Tests/Aurora/Ep0049Us0003Tk0002Tests.cs` | Новый тест в DeepSpaceSaga.Engine.Tests | `Ep0049Us0003Tk0002Tests.RestoreFrame` — Открыть каждый узел, повторить доставку выбора и загрузить. На повторной доставке ревизия не растёт, кадр не перепрыгивает, ускорение и бой недоступны. Подменённый пленник отвергается. |
| `src/DeepSpaceSaga.Engine/SimulationEngine.StoryFlow.cs` | Существующий файл | Зарегистрировать узел и привязку к выбранному участнику в графе. |
| `src/DeepSpaceSaga.Engine/Content/StoryGraph.cs` | Существующий файл | Зарегистрировать узел и привязку к выбранному участнику в графе. |

Расширение до реализации. Зарегистрировать узел и привязку к выбранному участнику в графе..

## Public API after the change

Предлагаемый контракт или граница изменения. EP-0050, when=motionReached → type=showSabotage args={movingMs:2500,dialogueId,participant:"openingPrisoner"}. FrameId ∈ {captive,explosion,escape}. Финальный сигнал evacuationConfirmed после escape.

## Implementation steps

1. Расширить обработчик US-0002 событием motionReached и действием showSabotage. Сопоставить участника с OpeningPrisonerId, открыть кадр 1 на паузе и транслировать FrameId.
2. Для модального диалога принимать только штатный выбор следующего узла с текущей ревизией. На финальном подтверждении передать событие evacuationConfirmed. Пока обработчик передачи отсутствует, оставлять последний кадр на паузе.
3. Проверять согласованность фазы, ID кадра, счётчика, победы и пленного перед заменой мира. Отказать при невозможной комбинации.
4. Закрыть повторный запуск боя во время course и sabotage через публичную команду движка.
5. Проверить `Ep0049Us0003Tk0002Tests.RestoreFrame` по случаям ниже.

## Out of scope

Управление новым кораблём до завершения сцены, пропуск сцены, спасение дополнительных людей. Изменения вне указанного слоя и таблицы исключены.

## Invariants

Ограничить новые правила сценарием aurora в рабочей сборке. Хранить состояние в Engine, не применять эффект повторно при доставке команды или загрузке. Проверять кандидата до замены мира (`DB/Documentation/01-Requirements/EngineRequirements.md:13–19,43–51,150–152`).

## Tests

План для `DeepSpaceSaga.Engine.Tests` из корня DSS. Новый тест `Ep0049Us0003Tk0002Tests.RestoreFrame` — Открыть каждый узел, повторить доставку выбора и загрузить. На повторной доставке ревизия не растёт, кадр не перепрыгивает, ускорение и бой недоступны. Подменённый пленник отвергается.

Запускать по завершении истории с внешним ограничением дерева каждого тестового процесса 300000 мс. При таймауте остановить дерево, записать ошибку. Проверить формат затронутых файлов C# в соответствующем проекте. Тесты и сборка при планировании не выполнялись.

```powershell
$r = 'D:/DeepSpaceSaga/artifacts/validation/ep-0049/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $r -ErrorAction Stop | Out-Null
$env:TEMP = $env:TMP = $env:DSS_VALIDATION_ROOT = $r
dotnet build tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj -m:1 -nr:false
if ($LASTEXITCODE) { throw 'build' }
dotnet format whitespace src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Engine/SimulationEngine.AuroraOpening.cs src/DeepSpaceSaga.Engine/Dialogue/SimulationEngine.Dialogue.cs src/DeepSpaceSaga.Engine/SimulationEngine.OpeningInvestigation.cs src/DeepSpaceSaga.Engine/SimulationEngine.TacticalBattle.cs
if ($LASTEXITCODE) { throw 'format' }
dotnet format whitespace tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Engine.Tests/Aurora/Ep0049Us0003Tk0002Tests.cs
if ($LASTEXITCODE) { throw 'format' }
foreach ($profile in @('false')) {
    $dir = Join-Path $r $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $p = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0049Us0003Tk0002Tests.RestoreFrame','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx') -RedirectStandardOutput "$dir/test.log" -RedirectStandardError "$dir/test.err"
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

Входы — `EP-0049-US-0003-TK-0001-motion-cut`. Состав работы задан таблицей файлов, проверяемый результат — `Ep0049Us0003Tk0002Tests.RestoreFrame`. При расхождении поставленного контракта и плана сначала синхронизировать карточку с фактическим владельцем.

## Реализация

Проверяются источник, кадр, ревизия и граница движения. Параллельный бой запрещён. До включения передачи последняя реплика блокирует продолжение.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0003 по разделу Tests. [Реестр](../../Execution.md).
