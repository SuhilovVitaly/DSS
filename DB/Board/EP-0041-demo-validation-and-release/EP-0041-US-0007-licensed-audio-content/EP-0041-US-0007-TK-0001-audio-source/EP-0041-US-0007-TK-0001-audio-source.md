---
epic: EP-0041-demo-validation-and-release
story: EP-0041-US-0007-licensed-audio-content
ticket: EP-0041-US-0007-TK-0001-audio-source
title: Воспроизводимый исходный звуковой комплект
stage: approved
approval_kind: workflow
implementation_status: implemented
layer: tooling
matching_test_project: tools/DeepSpaceSaga.Performance.Tests
depends_on: []
files_touched: 3
serves: [AC-01, AC-02, AC-03, AC-04]
created: 2026-11-16T20:32:46.441Z
revision: 1
---

# Воспроизводимый исходный звуковой комплект

## Why

Звуковой комплект первого демо. Тикет 1/4 даёт проверяемый результат своего слоя. [Story и полный пользовательский результат](../EP-0041-US-0007-licensed-audio-content.md).

## Decisions

Поручение владельца: «пройди все эпики с 32 по 41 и наполни их сторисы тикетами. Если по мере прохождения эпика ты понимаешь что не хватает какой-то стори - ты можешь смело ее добавить уже вместе с тикетами. Реализация с 32 по 41 эпик должно привести нас к состоянию первого демо». Время записи 2026-11-16T20:32:46.441Z, не доказанное время отправки. Разрешены тикеты и необходимые дополнительные истории. Human approval технических деталей/баланса не заявляется; stage approved означает автоматическую готовность workflow планирования. Исполнение и публикация требуют отдельного поручения.

## Assumptions

- Используется сокращённая демо на 60–120 минут, один кластер, готовый Tetrarch; backlog полного продукта не включается.
- Технические имена/новые API ниже — планируемые, не утверждения о текущем коде. Численные A-решения в шагах — baseline для owning плейтеста, не доказанный баланс.
- Сначала prerequisites: . При drift исходников пересмотреть allowlist в Board до расширения diff.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `tools/DeepSpaceSaga.Performance/DemoAudioAssets.cs` | Новый файл этого тикета; на момент grounding отсутствует. | Только изменения, перечисленные в Implementation steps; прочие функции сохраняются. |
| `tools/DeepSpaceSaga.Performance/Program.cs` | `tools/DeepSpaceSaga.Performance/Program.cs:1` — using System.Diagnostics; | Только изменения, перечисленные в Implementation steps; прочие функции сохраняются. |
| `tools/DeepSpaceSaga.Performance.Tests/Demo/DemoEp0041Us0007Tk0001Tests.cs` | Новый файл этого тикета; на момент grounding отсутствует. | Именованные проверки этого тикета; не менять production из тестов. |

Разрешены только эти 3 implementation/documentation files. Board evidence/status этого тикета обновляются отдельно как каноническая история исполнения; не дают разрешения править произвольный production. Read-only архитектурные источники: `DB/Documentation/00-Process/CLAUDE.md`, `DB/Documentation/01-Requirements/EngineRequirements.md` и [общая карта](../../TicketPlan.md).

## Public API after the change

CLI demo-audio-assets --output <absolute path>.

## Implementation steps

1. A-01: исходный demo комплект синтезировать офлайн собственными осцилляторами/огибающими и оригинальными короткими мотивами; сторонние copyrighted samples/мелодии не использовать. Это стартовое художественное решение, ручное прослушивание обязательно.
2. Генератор создаёт PCM16 little-endian WAV, 48000 Hz stereo; normalize peak<=0.9, fade in/out без clicks, finite duration. UI/события 0.1–2 секунды; две оригинальные loop темы 30–60 секунд.
3. Команда demo-audio-assets --output <absolute validation run> не пишет в repo сама. Сохранить seed, recipe/version и SHA256; последующие content tickets принимают проверенные файлы в конкретные пути.

## Served acceptance criteria

- **AC-01:** Есть эффекты ui.confirm, dock.complete, encounter.warning, battle.fire, battle.hit, drone.destroyed, reward.paid и темы music.map, music.battle.
- **AC-02:** Для каждого файла известны автор, источник и разрешение на распространение; неопределённые лицензии блокируют включение в RC.
- **AC-03:** Проверены пути, форматы, длительность, отсутствие клиппинга и наличие всех файлов в publish; ручное прослушивание остаётся отдельным gate.
- **AC-04:** Отсутствующий файл даёт диагностируемую тишину, не падение; повтор одного eventId не проигрывает эффект повторно.

Вклад этого тикета ограничен слоем `tooling`; полный AC принимается после всей карты истории, включая реальный пользовательский путь. DTO/test scaffold сам по себе не закрывает AC.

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

- `DemoEp0041Us0007Tk0001Tests.WavHeader_IsValidPcm` — проверяет шаг 1 и соответствующие AC; fixture использует реальные typed receipts/state, не копию алгоритма в тесте.
- `DemoEp0041Us0007Tk0001Tests.PeakAndDuration_AreBounded` — проверяет шаг 2 и соответствующие AC; fixture использует реальные typed receipts/state, не копию алгоритма в тесте.
- `DemoEp0041Us0007Tk0001Tests.SameSeed_ProducesSameHashes` — проверяет шаг 3 и соответствующие AC; fixture использует реальные typed receipts/state, не копию алгоритма в тесте.

Запуск из `D:/DeepSpaceSaga/DSS`; создать уникальный run, ограничить **каждый process tree 300000 ms**, не продолжать после timeout/failure. Пример PowerShell для именованного test corpus:

```powershell
$run = 'D:/DeepSpaceSaga/artifacts/validation/EP-0041-US-0007-TK-0001-audio-source/' + [DateTime]::UtcNow.ToString('yyyyMMddTHHmmssfffZ')
New-Item -ItemType Directory -Force -Path $run | Out-Null
$p = Start-Process dotnet -ArgumentList @('test','tools/DeepSpaceSaga.Performance.Tests/DeepSpaceSaga.Performance.Tests.csproj','-c','Release','--filter','FullyQualifiedName~DemoEp0041Us0007Tk0001Tests','--results-directory',($run + '/results'),'--artifacts-path',($run + '/build')) -PassThru -WindowStyle Hidden -RedirectStandardOutput ($run + '/test.log') -RedirectStandardError ($run + '/test.err')
if (-not $p.WaitForExit(300000)) { taskkill /PID $p.Id /T /F; throw 'test process-tree timeout' }
if ($p.ExitCode -ne 0) { throw 'focused tests failed' }
```

Owning build: `dotnet build tools/DeepSpaceSaga.Performance/DeepSpaceSaga.Performance.csproj -c Release --artifacts-path <absolute-run>/build`. Format: `dotnet format tools/DeepSpaceSaga.Performance/DeepSpaceSaga.Performance.csproj --verify-no-changes --include tools/DeepSpaceSaga.Performance/DemoAudioAssets.cs tools/DeepSpaceSaga.Performance/Program.cs tools/DeepSpaceSaga.Performance.Tests/Demo/DemoEp0041Us0007Tk0001Tests.cs`; тот же timeout wrapper и абсолютные stdout/stderr. Не запускать format для content-only. Длительный corpus делить по указанным полным IDs, не увеличивать cap. Native/manual сценарий: AC-01: Есть эффекты ui.confirm, dock.complete, encounter.warning, battle.fire, battle.hit, drone.destroyed, reward.paid и темы music.map, music.battle. AC-02: Для каждого файла известны автор, источник и разрешение на распространение; неопределённые лицензии блокируют включение в RC. AC-03: Проверены пути, форматы, длительность, отсутствие клиппинга и наличие всех файлов в publish; ручное прослушивание остаётся отдельным gate. AC-04: Отсутствующий файл даёт диагностируемую тишину, не падение; повтор одного eventId не проигрывает эффект повторно.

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

В CLI demo-audio-assets создано девять независимых PCM16/48 кГц stereo дорожек; проверены пики, длина, нулевые граничные сэмплы и повторяемость хешей. Рецепт и хеши в D:/DeepSpaceSaga/artifacts/validation/ep-0041/20261202-1648/audio-source/recipe.json. Художественное прослушивание открыто.
