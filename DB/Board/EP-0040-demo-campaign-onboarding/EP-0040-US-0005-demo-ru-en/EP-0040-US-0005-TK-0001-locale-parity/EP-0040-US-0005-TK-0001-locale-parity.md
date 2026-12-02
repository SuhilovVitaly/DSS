---
epic: EP-0040-demo-campaign-onboarding
story: EP-0040-US-0005-demo-ru-en
ticket: EP-0040-US-0005-TK-0001-locale-parity
title: Полные RU/EN ключи демо
stage: approved
approval_kind: workflow
implementation_status: implemented
layer: content-data
matching_test_project: tests/DeepSpaceSaga.Client.Tests
depends_on: [EP-0040-US-0001-TK-0002-guidance-text, EP-0040-US-0002-TK-0002-guidance-text, EP-0039-US-0003-TK-0004-client]
files_touched: 10
serves: [AC-01, AC-02, AC-03, AC-04]
created: 2026-11-16T20:32:46.441Z
revision: 1
---

# Полные RU/EN ключи демо

## Why

Демо полностью доступно на русском и английском. Тикет 1/2 даёт проверяемый результат своего слоя. [Story и полный пользовательский результат](../EP-0040-US-0005-demo-ru-en.md).

## Decisions

Поручение владельца: «пройди все эпики с 32 по 41 и наполни их сторисы тикетами. Если по мере прохождения эпика ты понимаешь что не хватает какой-то стори - ты можешь смело ее добавить уже вместе с тикетами. Реализация с 32 по 41 эпик должно привести нас к состоянию первого демо». Время записи 2026-11-16T20:32:46.441Z, не доказанное время отправки. Разрешены тикеты и необходимые дополнительные истории. Human approval технических деталей/баланса не заявляется; stage approved означает автоматическую готовность workflow планирования. Исполнение и публикация требуют отдельного поручения.

## Assumptions

- Используется сокращённая демо на 60–120 минут, один кластер, готовый Tetrarch; backlog полного продукта не включается.
- Технические имена/новые API ниже — планируемые, не утверждения о текущем коде. Численные A-решения в шагах — baseline для owning плейтеста, не доказанный баланс.
- Сначала prerequisites: EP-0040-US-0001-TK-0002-guidance-text, EP-0040-US-0002-TK-0002-guidance-text, EP-0039-US-0003-TK-0004-client. При drift исходников пересмотреть allowlist в Board до расширения diff.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/Data/Locale/Russian.json` | `src/DeepSpaceSaga.Client/Data/Locale/Russian.json:1` — существующий словарь локализации. | Только изменения, перечисленные в Implementation steps; прочие функции сохраняются. |
| `src/DeepSpaceSaga.Client/Data/Locale/English.json` | `src/DeepSpaceSaga.Client/Data/Locale/English.json:1` — существующий словарь локализации. | Только изменения, перечисленные в Implementation steps; прочие функции сохраняются. |
| `tests/DeepSpaceSaga.Client.Tests/Demo/DemoEp0040Us0005Tk0001Tests.cs` | Новый файл этого тикета; на момент grounding отсутствует. | Именованные проверки этого тикета; не менять production из тестов. |

Нативные снимки подтвердили смешение языков в дате, ресурсах и кнопках дока. Связываем действующих владельцев и уточняем прежние языковые ожидания тестов. Дополнительные владельцы: `src/DeepSpaceSaga.Client/UI/Controls/StationToolbar.cs`, `src/DeepSpaceSaga.Client/UI/Screens/Station/StationScreen.cs`, `src/DeepSpaceSaga.Client/UI/Screens/Station/StationRoutePresentation.cs`, `src/DeepSpaceSaga.Client/UI/Controls/GameTimeDisplay.cs`, `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.cs`, `tests/DeepSpaceSaga.Client.Tests/GameTimeDisplayTests.cs`, `tests/DeepSpaceSaga.Client.Tests/StationScreenTests.cs`. Разрешены только эти 10 implementation/documentation files. Board evidence/status этого тикета обновляются отдельно как каноническая история исполнения; не дают разрешения править произвольный production. Read-only архитектурные источники: `DB/Documentation/00-Process/CLAUDE.md`, `DB/Documentation/01-Requirements/EngineRequirements.md` и [общая карта](../../../EP-0041-demo-validation-and-release/TicketPlan.md).

## Public API after the change

Существующие locale dictionaries.

## Implementation steps

1. Инвентаризировать все demo.* ключи из экранов/contract reason codes/сюжета/настроек; заполнить обе локали, согласовать Tokens, пилот, каюта, срок, долг.
2. Проверить отсутствие missing keys/placeholders и одинаковые format arguments; сюжетный текст внутри JSON также должен иметь RU/EN пары.
3. Даты/числа/единицы не менять игровые значения; не переводить stable IDs в persistence.

## Served acceptance criteria

- **AC-01:** RU/EN покрывают обязательства, услуги, угрозы, сюжет, обучение, финал, звук и причины отказа; технические ключи не видны игроку.
- **AC-02:** Длинные строки и числовые значения не закрывают действие в меню, журнале и итогах; скролл и клавиатура позволяют прочитать полный текст.
- **AC-03:** Выбор языка сохраняется; после перезапуска и загрузки используются те же ключи и форматирование единиц.
- **AC-04:** Автоматический parity ключей и ручное прохождение обеих локализаций фиксируются раздельно.

Вклад этого тикета ограничен слоем `content-data`; полный AC принимается после всей карты истории, включая реальный пользовательский путь. DTO/test scaffold сам по себе не закрывает AC.

## Out of scope

Полная верфь, другие носители, фракционная симуляция, пленные, тактическое отступление, сохранение внутри боя, универсальный квестовый движок и публикация. Не переписывать поставленный EP-0029, не ремонтировать несвязанные файлы и не расширять лимит пяти файлов молча.

## Invariants

- `DB/Documentation/01-Requirements/EngineRequirements.md`, «Архитектура и авторитет» / «Команды, события и воспроизводимость»: Engine владеет исходами/временем/RNG/деньгами; render не мутирует мир.
- `src/DeepSpaceSaga.Contracts/IGameSessionConnection.cs:10`: асинхронный transport. `src/DeepSpaceSaga.Engine/SimulationEngine.SortieSettlement.cs:17`: использовать единый settlement, не создавать второй inventory.
- `src/DeepSpaceSaga.Engine/Scenario/ScenarioData.cs:40`: на grounding writer Save21; переход к Save22 принадлежит EP-0032-US-0007. Последующие тикеты не назначают конкурирующие версии writer.
- Reject/duplicate не даёт частичных денег, груза, награды, опыта или повторного звука. Pause не двигает deadlines; calendar и motion units не смешиваются.
- Реализация gameplay-инвариантов — в owning engine ticket; клиентский/content/tooling тикет их не дублирует.

## Tests

Будущие тесты (ещё не реализованы/не запущены):

- `DemoEp0040Us0005Tk0001Tests.DemoKeys_HaveBothLocales` — проверяет шаг 1 и соответствующие AC; fixture использует реальные typed receipts/state, не копию алгоритма в тесте.
- `DemoEp0040Us0005Tk0001Tests.FormatArguments_Match` — проверяет шаг 2 и соответствующие AC; fixture использует реальные typed receipts/state, не копию алгоритма в тесте.
- `DemoEp0040Us0005Tk0001Tests.NoTechnicalKey_ReachesUser` — проверяет шаг 3 и соответствующие AC; fixture использует реальные typed receipts/state, не копию алгоритма в тесте.

Запуск из `D:/DeepSpaceSaga/DSS`; создать уникальный run, ограничить **каждый process tree 300000 ms**, не продолжать после timeout/failure. Пример PowerShell для именованного test corpus:

```powershell
$run = 'D:/DeepSpaceSaga/artifacts/validation/EP-0040-US-0005-TK-0001-locale-parity/' + [DateTime]::UtcNow.ToString('yyyyMMddTHHmmssfffZ')
New-Item -ItemType Directory -Force -Path $run | Out-Null
$p = Start-Process dotnet -ArgumentList @('test','tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj','-c','Release','--filter','FullyQualifiedName~DemoEp0040Us0005Tk0001Tests','--results-directory',($run + '/results'),'--artifacts-path',($run + '/build')) -PassThru -WindowStyle Hidden -RedirectStandardOutput ($run + '/test.log') -RedirectStandardError ($run + '/test.err')
if (-not $p.WaitForExit(300000)) { taskkill /PID $p.Id /T /F; throw 'test process-tree timeout' }
if ($p.ExitCode -ne 0) { throw 'focused tests failed' }
```

Owning build: `dotnet build src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj -c Release --artifacts-path <absolute-run>/build`. Format: `dotnet format src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj --verify-no-changes --include tests/DeepSpaceSaga.Client.Tests/Demo/DemoEp0040Us0005Tk0001Tests.cs`; тот же timeout wrapper и абсолютные stdout/stderr. Не запускать format для content-only. Длительный corpus делить по указанным полным IDs, не увеличивать cap. Native/manual сценарий: AC-01: RU/EN покрывают обязательства, услуги, угрозы, сюжет, обучение, финал, звук и причины отказа; технические ключи не видны игроку. AC-02: Длинные строки и числовые значения не закрывают действие в меню, журнале и итогах; скролл и клавиатура позволяют прочитать полный текст. AC-03: Выбор языка сохраняется; после перезапуска и загрузки используются те же ключи и форматирование единиц. AC-04: Автоматический parity ключей и ручное прохождение обеих локализаций фиксируются раздельно.

Native запуск — только после проверки display layout, на меньшем мониторе с isolated profile/explicit index и `DSS_VALIDATION_SMALL_MONITOR=1`; иначе NOT RUN. Автотест не закрывает native, слуховую, независимую или продуктовую приёмку.

## Definition of Done

- Все шаги выполнены только в allowlist, тесты проверяют указанные исходы и ошибки.
- Served AC имеют evidence вклада этого слоя; story end-to-end/native/product gates не закрыты автоматически.
- Focused checks и owning build/format проходят либо конкретное исходное падение записано как блокер; timeout не PASS.
- Public API, units, persistence, idempotency и ограничения соблюдены; нет скрытого follow-up вне Board.
- Evidence в `D:/DeepSpaceSaga/artifacts/validation/<ticket>/<unique-run>/`, status/решения в Board, актуальные контракты в Documentation.
- Удалены только собственные disposable scripts/caches/results; сохранены необходимые ссылки evidence, нет мусора в корнях workspace/repo.

## Self-containment check

Prerequisites, allowlist, новые схемы/команды, concrete steps, критерии и named tests перечислены здесь. Для новых файлов указан создатель; их наличие до исполнения dependency не предполагается. Чтение источников допустимо для проверки drift, но новый продуктовый выбор или расширение files требует явной правки Board.

## Исполнение

Проверены все поставляемые ключи RU/EN, совпадение индексов аргументов и ссылки из Demo, Dialogues и Quests. Исправлены общие часы, секции порта, предупреждения и подсказки ресурсов. Технический идентификатор неизвестной причины сохранён только в диагностической панели. Финальная регрессия тикета: 172/172.
