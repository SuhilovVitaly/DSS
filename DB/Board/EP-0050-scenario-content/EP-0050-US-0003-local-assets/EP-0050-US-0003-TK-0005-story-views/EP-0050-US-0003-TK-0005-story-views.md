---
epic: EP-0050-scenario-content
story: EP-0050-US-0003-local-assets
ticket: EP-0050-US-0003-TK-0005-story-views
title: "Карта и диалоги по привязкам владельца"
stage: implemented
approval_kind: delegated-planning
layer: client
depends_on: [EP-0050-US-0003-TK-0004-active-art]
files_touched: 28
serves: [AC-01, AC-02]
created: 2026-12-12T08:52:18Z
revision: 1
---

# Карта и диалоги по привязкам владельца

## Why

[Локальные иллюстрации и переводы без дублирования общего фонда](../EP-0050-US-0003-local-assets.md). Отделить уникальные ресурсы от пригодных для нескольких историй.

## Decisions

D. «Все диалоги и сценарные скрипты нужно перенести в папку сценария». По уникальным ресурсам — «да переносим. если они уникальные. подумай некоторые возможно можно будет переиспользовать». Время записи см. в [журнале эпика](../../Documentation.md).

## Assumptions

A. Сначала инвентаризация потребителей. Мостик, сканер и используемые обоими вступлениями портреты общие. Уникальные реплики и кадры приватные. Диалоговые ключи могут перекрываться, системные подписи интерфейса зарезервированы.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/Screens/Dialogue/BeaconStoryboard.cs` | `src/DeepSpaceSaga.Client/UI/Screens/Dialogue/BeaconStoryboard.cs:22` · `public static bool AppliesTo(DialogueState state) =>` | Привязки сцен |
| `src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DialogueScreen.cs` | `src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DialogueScreen.cs:205` · `internal PrisonerSnapshot? AddressedPrisoner => _state.DialogueDefinitionId == "dialogue.demo-o` | Роль и локализация |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.MapView.cs` | `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.MapView.cs:481` · `private void DrawOffscreenTargets(SKCanvas canvas, OpeningInvestigationSnapshot? investigation)` | Подпись и цель |
| `src/DeepSpaceSaga.Client/UI/Screens/Contracts/ContractsScreen.cs` | `src/DeepSpaceSaga.Client/UI/Screens/Contracts/ContractsScreen.cs:152` · `internal (string Goal, string NextStep)? OpeningJournal => Campaign?.Story?.OpeningInvestigatio` | Локализованная запись |
| `tests/DeepSpaceSaga.Client.Tests/Ep0050Us0003Tk0005StoryViewsTests.cs` | Новый набор DeepSpaceSaga.Client.Tests | сравнить участника допроса, две соседние реплики и подпись указателя по данным текущего слота, общее изображение совпадает. |
| `tests/DeepSpaceSaga.Client.Tests/DemoEp0043Us0001Tk0003Tests.cs` | Существующий файл | Персонажи нужны и за пределами вступления. Возвращаем имена в общий словарь, подключаем реальный пакет в тестах экранов и проверяем общее форматирование подписей |
| `tests/DeepSpaceSaga.Client.Tests/Demo/DemoEp0039Us0001Tk0005Tests.cs` | Существующий файл | Персонажи нужны и за пределами вступления. Возвращаем имена в общий словарь, подключаем реальный пакет в тестах экранов и проверяем общее форматирование подписей |
| `tests/DeepSpaceSaga.Client.Tests/Demo/DemoEp0039Us0001Tk0004Tests.cs` | Существующий файл | Персонажи нужны и за пределами вступления. Возвращаем имена в общий словарь, подключаем реальный пакет в тестах экранов и проверяем общее форматирование подписей |
| `tests/DeepSpaceSaga.Client.Tests/Demo/DemoEp0039Us0003Tk0004Tests.cs` | Существующий файл | Персонажи нужны и за пределами вступления. Возвращаем имена в общий словарь, подключаем реальный пакет в тестах экранов и проверяем общее форматирование подписей |
| `tests/DeepSpaceSaga.Client.Tests/Demo/DemoEp0039Us0002Tk0004Tests.cs` | Существующий файл | Персонажи нужны и за пределами вступления. Возвращаем имена в общий словарь, подключаем реальный пакет в тестах экранов и проверяем общее форматирование подписей |
| `tests/DeepSpaceSaga.Client.Tests/Demo/DemoEp0039Us0004Tk0004Tests.cs` | Существующий файл | Персонажи нужны и за пределами вступления. Возвращаем имена в общий словарь, подключаем реальный пакет в тестах экранов и проверяем общее форматирование подписей |
| `tests/DeepSpaceSaga.Client.Tests/Demo/DemoEp0039Us0003Tk0005Tests.cs` | Существующий файл | Персонажи нужны и за пределами вступления. Возвращаем имена в общий словарь, подключаем реальный пакет в тестах экранов и проверяем общее форматирование подписей |
| `tests/DeepSpaceSaga.Client.Tests/Demo/DemoEp0039Us0002Tk0005Tests.cs` | Существующий файл | Персонажи нужны и за пределами вступления. Возвращаем имена в общий словарь, подключаем реальный пакет в тестах экранов и проверяем общее форматирование подписей |
| `tests/DeepSpaceSaga.Client.Tests/Demo/DemoEp0039Us0005Tk0002Tests.cs` | Существующий файл | Персонажи нужны и за пределами вступления. Возвращаем имена в общий словарь, подключаем реальный пакет в тестах экранов и проверяем общее форматирование подписей |
| `tests/DeepSpaceSaga.Client.Tests/Demo/DemoEp0039Us0004Tk0005Tests.cs` | Существующий файл | Персонажи нужны и за пределами вступления. Возвращаем имена в общий словарь, подключаем реальный пакет в тестах экранов и проверяем общее форматирование подписей |
| `tests/DeepSpaceSaga.Client.Tests/Demo/DemoEp0040Us0003Tk0001Tests.cs` | Существующий файл | Персонажи нужны и за пределами вступления. Возвращаем имена в общий словарь, подключаем реальный пакет в тестах экранов и проверяем общее форматирование подписей |
| `tests/DeepSpaceSaga.Client.Tests/Demo/DemoEp0039Us0005Tk0004Tests.cs` | Существующий файл | Персонажи нужны и за пределами вступления. Возвращаем имена в общий словарь, подключаем реальный пакет в тестах экранов и проверяем общее форматирование подписей |
| `tests/DeepSpaceSaga.Client.Tests/DemoEp0043Us0005Tk0004Tests.cs` | Существующий файл | Персонажи нужны и за пределами вступления. Возвращаем имена в общий словарь, подключаем реальный пакет в тестах экранов и проверяем общее форматирование подписей |
| `tests/DeepSpaceSaga.Client.Tests/Demo/DemoEp0039Us0005Tk0005Tests.cs` | Существующий файл | Персонажи нужны и за пределами вступления. Возвращаем имена в общий словарь, подключаем реальный пакет в тестах экранов и проверяем общее форматирование подписей |
| `tests/DeepSpaceSaga.Client.Tests/DemoContentProbe.cs` | Существующий файл | Персонажи нужны и за пределами вступления. Возвращаем имена в общий словарь, подключаем реальный пакет в тестах экранов и проверяем общее форматирование подписей |
| `tests/DeepSpaceSaga.Client.Tests/DialogueScreenTests.cs` | Существующий файл | Персонажи нужны и за пределами вступления. Возвращаем имена в общий словарь, подключаем реальный пакет в тестах экранов и проверяем общее форматирование подписей |
| `tests/DeepSpaceSaga.Client.Tests/DemoEp0043Us0004Tk0003Tests.cs` | Существующий файл | Персонажи нужны и за пределами вступления. Возвращаем имена в общий словарь, подключаем реальный пакет в тестах экранов и проверяем общее форматирование подписей |
| `src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DialogueCrewCaption.cs` | Существующий файл | Персонажи нужны и за пределами вступления. Возвращаем имена в общий словарь, подключаем реальный пакет в тестах экранов и проверяем общее форматирование подписей |
| `src/DeepSpaceSaga.Client/Localization.cs` | Существующий файл | Персонажи нужны и за пределами вступления. Возвращаем имена в общий словарь, подключаем реальный пакет в тестах экранов и проверяем общее форматирование подписей |
| `src/DeepSpaceSaga.Client/Data/Locale/English.json` | Существующий файл | Персонажи нужны и за пределами вступления. Возвращаем имена в общий словарь, подключаем реальный пакет в тестах экранов и проверяем общее форматирование подписей |
| `src/DeepSpaceSaga.Client/Scenarios/Demo/Locale/English.json` | Существующий файл | Персонажи нужны и за пределами вступления. Возвращаем имена в общий словарь, подключаем реальный пакет в тестах экранов и проверяем общее форматирование подписей |
| `src/DeepSpaceSaga.Client/Data/Locale/Russian.json` | Существующий файл | Персонажи нужны и за пределами вступления. Возвращаем имена в общий словарь, подключаем реальный пакет в тестах экранов и проверяем общее форматирование подписей |
| `src/DeepSpaceSaga.Client/Scenarios/Demo/Locale/Russian.json` | Существующий файл | Персонажи нужны и за пределами вступления. Возвращаем имена в общий словарь, подключаем реальный пакет в тестах экранов и проверяем общее форматирование подписей |

Расширение до реализации. Персонажи нужны и за пределами вступления. Возвращаем имена в общий словарь, подключаем реальный пакет в тестах экранов и проверяем общее форматирование подписей.

## Public API after the change

No API change.

## Implementation steps

1. Передавать ресурсы принятого мира в раскадровку, допрос и указатели. Заменить выбор особой сцены по фиксированному ID на привязку из данных.
2. Проверить прежний вид на RU/EN с переключением A → B → A.

## Out of scope

Перерисовка существующих кадров, изменение формата W10 и автогенерация переводов.

## Invariants

Активен ровно один сценарный контекст. Невалидный кандидат не меняет мир, язык, кэши или слоты. Без приватных зависимостей между сценариями. Engine применяет эффекты. Требования к авторитету состояния, валидации до замены сессии и повторам команд заданы в `DB/Documentation/01-Requirements/EngineRequirements.md:13–19,44–51`.

## Tests

Проект `DeepSpaceSaga.Client.Tests`, новый набор `Ep0050Us0003Tk0005StoryViewsTests`. Проверка `Ep0050Us0003Tk0005StoryViewsTests.VerifyStoryViews` — сравнить участника допроса, две соседние реплики и подпись указателя по данным текущего слота, общее изображение совпадает.

План после реализации истории из корня DSS. Для долгих наборов запускать по одному методу, лимит процесса 300000 мс с остановкой дерева. Проверить состав TRX и охват всех заявленных случаев.

```powershell
$r = 'D:/DeepSpaceSaga/artifacts/validation/ep-0050/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $r -ErrorAction Stop | Out-Null
$env:TEMP = $env:TMP = $env:DSS_VALIDATION_ROOT = $r
dotnet build tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -m:1 -nr:false
if ($LASTEXITCODE) { throw 'build' }
dotnet format whitespace src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Client/UI/Screens/Dialogue/BeaconStoryboard.cs src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DialogueScreen.cs src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.MapView.cs src/DeepSpaceSaga.Client/UI/Screens/Contracts/ContractsScreen.cs
if ($LASTEXITCODE) { throw 'format' }
dotnet format whitespace tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Client.Tests/Ep0050Us0003Tk0005StoryViewsTests.cs
if ($LASTEXITCODE) { throw 'format' }
foreach ($profile in @('false')) {
    $dir = Join-Path $r $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $p = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0050Us0003Tk0005StoryViewsTests.','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx') -RedirectStandardOutput "$dir/test.log" -RedirectStandardError "$dir/test.err"
    if (!$p.WaitForExit(300000)) { $p.Kill($true); throw 'timeout' }
    if ($p.ExitCode) { throw 'test' }
    [xml]$trx = Get-Content -LiteralPath "$dir/focused.trx" -Raw
    if ([int]$trx.TestRun.ResultSummary.Counters.passed -lt 1) { throw 'No passing tests' }
}
git diff --check
```

## Definition of Done

- **AC-01.** Для одинакового ключа в двух сценариях вывести разные тексты на RU и EN. После переключения слота и языка не остаётся текста старого мира, включая предыдущую реплику.
- **AC-02.** В обоих мирах один общий портрет W10 декодируется из пакета, локальные иллюстрации с одинаковым именем различаются. Повторный запуск освобождает предыдущие ресурсы.

- Наблюдаемый вклад тикета подтверждён именованной проверкой выше. Смежные части тех же критериев сверены по карте истории при интеграции.
- Все шаги выполнены в пределах таблицы. Сборка, формат, целевой тест и diff проверены, исходные сбои выделены отдельно. Границы API и инварианты соблюдены, новых скрытых зависимостей нет.

## Self-containment check

Вход — EP-0050-US-0003-TK-0004-active-art. Результат — карта и диалоги по привязкам владельца. В таблице перечислены все разрешённые файлы, ожидаемый эффект указан в Tests. Статус относится только к плану.

## Реализация

Экран выбирает раскадровку и участника по данным. Фон asset разрешается в активном мире. Подпись станции для карты и журнала формируется из NextStepKey. Имена двух членов экипажа нужны и вне вступления, поэтому перенесены в общие Dialogue.Name, в пакете осталось 52 пары. Проверены обе реплики, выбор слушателя, освобождение копий и diff. Прежние тесты явно подключают локали Demo.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0003 по разделу Tests. [Реестр](../../Execution.md).
