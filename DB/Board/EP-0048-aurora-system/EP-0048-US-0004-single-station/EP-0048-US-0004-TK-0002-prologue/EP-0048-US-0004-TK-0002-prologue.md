---
epic: EP-0048-aurora-system
story: EP-0048-US-0004-single-station
ticket: EP-0048-US-0004-TK-0002-prologue
title: "Локальный вход в засаду"
stage: implemented
approval_kind: delegated-planning
layer: content-data
depends_on: [EP-0048-US-0004-TK-0001-world]
files_touched: 5
serves: [AC-02, AC-03]
created: 2026-12-12T08:48:29Z
revision: 1
---

# Локальный вход в засаду

## Why

[Одностанционный мир с доступной засадой](../EP-0048-US-0004-single-station.md). Для новой кампании оставить только «Аврору Х» и сохранить знакомый старт на носителе.

## Decisions

D. «Сделать отдельный одностанционный сценарий по умолчанию, прежний оставить доступным для выбора.» Уточнение — «Пока только в рабочей сборке. Публичное демо сохранить без изменений.» Замер — «100×, максимальная скорость времени на карте.» Время записи решений см. в [журнале эпика](../../Documentation.md).

## Assumptions

A. Отдельный профиль статической стартовой сцены без tradingMapGeneration и процедурной дорисовки. Для независимого прогона после победы оставить исходный захват и допрос, затем нейтральную реплику штурмана на паузе. Финальные правила подменяет EP-0049.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/Scenarios/Aurora/Story/opening.json` | Предлагаемый файл, создать к этому шагу или расширить результат предшественника | Граф пролога |
| `src/DeepSpaceSaga.Client/Scenarios/Aurora/Dialogues/ambush.json` | Предлагаемый файл, создать к этому шагу или расширить результат предшественника | Мостик и бой |
| `src/DeepSpaceSaga.Client/Scenarios/Aurora/Dialogues/interrogation.json` | Предлагаемый файл, создать к этому шагу или расширить результат предшественника | Допрос |
| `src/DeepSpaceSaga.Client/Scenarios/Aurora/Dialogues/navigator.json` | Предлагаемый файл, создать к этому шагу или расширить результат предшественника | Реплика навигации |
| `tests/DeepSpaceSaga.Client.Tests/Ep0048Us0004Tk0002PrologueTests.cs` | Новый набор DeepSpaceSaga.Client.Tests | обход графа по победе и поражению. Ссылки не требуют папки Demo, номинальный путь заканчивается на карте. |

## Public API after the change

Проектируемый контракт — Story/opening.json, Dialogues/{ambush,interrogation,navigator}.json. Вступление и допрос сохраняют ID диалогов прежнего запуска в изолированной области.

## Implementation steps

1. Скопировать только локальные сценарные определения стартовых реплик и допроса с сохранением выбора на мостике. Общие изображения адресовать через манифест.
2. Определить переходы вступления через подтверждённый исход и допрос к паузе. Без ветки продажи топлива. Для проигрыша до EP-0049 использовать завершение без перехода к заказам.

## Out of scope

Финальная диверсия, исправление старых миров, новые тарифы, экономика и развязка после прибытия.

## Invariants

Только профиль aurora рабочей сборки использует мир с единственной станцией и вступление без межстанционной экономики. Demo сохраняет прежние правила и пять станций. Требования к авторитету состояния, валидации до замены сессии и повторам команд заданы в `DB/Documentation/01-Requirements/EngineRequirements.md:13–19,44–51`.

## Tests

Проект `DeepSpaceSaga.Client.Tests`, новый набор `Ep0048Us0004Tk0002PrologueTests`. Проверка `Ep0048Us0004Tk0002PrologueTests.VerifyPrologue` — обход графа по победе и поражению. Ссылки не требуют папки Demo, номинальный путь заканчивается на карте.

План после реализации истории из корня DSS. Для долгих наборов запускать по одному методу, лимит процесса 300000 мс с остановкой дерева. Проверить состав TRX и охват всех заявленных случаев.

```powershell
$r = 'D:/DeepSpaceSaga/artifacts/validation/ep-0048/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $r -ErrorAction Stop | Out-Null
$env:TEMP = $env:TMP = $env:DSS_VALIDATION_ROOT = $r
dotnet build tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -m:1 -nr:false
if ($LASTEXITCODE) { throw 'build' }
dotnet format whitespace tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Client.Tests/Ep0048Us0004Tk0002PrologueTests.cs
if ($LASTEXITCODE) { throw 'format' }
foreach ($profile in @('false')) {
    $dir = Join-Path $r $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $p = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0048Us0004Tk0002PrologueTests.','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx') -RedirectStandardOutput "$dir/test.log" -RedirectStandardError "$dir/test.err"
    if (!$p.WaitForExit(300000)) { $p.Kill($true); throw 'timeout' }
    if ($p.ExitCode) { throw 'test' }
    [xml]$trx = Get-Content -LiteralPath "$dir/focused.trx" -Raw
    if ([int]$trx.TestRun.ResultSummary.Counters.passed -lt 1) { throw 'No passing tests' }
}
git diff --check
```

## Definition of Done

- **AC-02.** Видны «Тетрарх», семь человек, четыре пилота с дронами, доступен штатный старт засады с сохранением до боя. Пройти до результатов, допроса и управляемой карты на паузе.
- **AC-03.** Перемещение времени и загрузка не добавляют станций, направлений, радиособытий, старой кампании или случайной встречи. Зарегистрированные обязательные сцены проходят без требования приобрести топливо.

- Наблюдаемый вклад тикета подтверждён именованной проверкой выше. Смежные части тех же критериев сверены по карте истории при интеграции.
- Все шаги выполнены в пределах таблицы. Сборка, формат, целевой тест и diff проверены, исходные сбои выделены отдельно. Границы API и инварианты соблюдены, новых скрытых зависимостей нет.

## Self-containment check

Вход — EP-0048-US-0004-TK-0001-world. Результат — локальный вход в засаду. В таблице перечислены все разрешённые файлы, ожидаемый эффект указан в Tests. Статус относится только к плану.

## Реализация

Начало и допрос используют локальные определения. Граф подтверждает расчёт, при наличии пленного переходит к навигатору, в ином случае завершается. В роли обработчика доклада используется существующее событие без операции покупки.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0004 по разделу Tests. [Реестр](../../Execution.md).
