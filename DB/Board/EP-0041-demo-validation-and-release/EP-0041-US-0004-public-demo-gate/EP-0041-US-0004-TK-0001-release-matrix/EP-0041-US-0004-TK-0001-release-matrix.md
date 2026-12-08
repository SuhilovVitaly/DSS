---
epic: EP-0041-demo-validation-and-release
story: EP-0041-US-0004-public-demo-gate
ticket: EP-0041-US-0004-TK-0001-release-matrix
title: Полнота технической приёмки
stage: approved
approval_kind: workflow
implementation_status: implemented
layer: tooling
matching_test_project: tools/DeepSpaceSaga.Performance.Tests
depends_on: [EP-0041-US-0003-TK-0002-package-smoke, EP-0040-US-0003-TK-0001-independent-protocol, EP-0039-US-0004-TK-0004-client, EP-0032-US-0006-TK-0002-board-status, EP-0033-US-0006-TK-0002-board-status, EP-0034-US-0007-TK-0002-board-status, EP-0035-US-0006-TK-0002-board-status, EP-0036-US-0005-TK-0002-board-status, EP-0037-US-0005-TK-0002-board-status, EP-0038-US-0004-TK-0002-board-status, EP-0039-US-0006-TK-0002-board-status, EP-0040-US-0004-TK-0002-board-status]
files_touched: 4
serves: [AC-01, AC-02, AC-03, AC-04]
created: 2026-11-16T20:32:46.441Z
revision: 1
---

# Полнота технической приёмки

## Why

Приёмка демо на 60–120 минут. Тикет 1/3 даёт проверяемый результат своего слоя. [Story и полный пользовательский результат](../EP-0041-US-0004-public-demo-gate.md).

## Decisions

Поручение владельца: «пройди все эпики с 32 по 41 и наполни их сторисы тикетами. Если по мере прохождения эпика ты понимаешь что не хватает какой-то стори - ты можешь смело ее добавить уже вместе с тикетами. Реализация с 32 по 41 эпик должно привести нас к состоянию первого демо». Время записи 2026-11-16T20:32:46.441Z, не доказанное время отправки. Разрешены тикеты и необходимые дополнительные истории. Human approval технических деталей/баланса не заявляется; stage approved означает автоматическую готовность workflow планирования. Исполнение и публикация требуют отдельного поручения.

## Assumptions

- Используется сокращённая демо на 60–120 минут, один кластер, готовый Tetrarch; backlog полного продукта не включается.
- Технические имена/новые API ниже — планируемые, не утверждения о текущем коде. Численные A-решения в шагах — baseline для owning плейтеста, не доказанный баланс.
- Сначала prerequisites: EP-0041-US-0003-TK-0002-package-smoke, EP-0040-US-0003-TK-0001-independent-protocol, EP-0039-US-0004-TK-0004-client, EP-0032-US-0006-TK-0002-board-status, EP-0033-US-0006-TK-0002-board-status, EP-0034-US-0007-TK-0002-board-status, EP-0035-US-0006-TK-0002-board-status, EP-0036-US-0005-TK-0002-board-status, EP-0037-US-0005-TK-0002-board-status, EP-0038-US-0004-TK-0002-board-status, EP-0039-US-0006-TK-0002-board-status, EP-0040-US-0004-TK-0002-board-status. При drift исходников пересмотреть allowlist в Board до расширения diff.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `tools/DeepSpaceSaga.Performance/DemoReleaseAcceptance.cs` | Планируемый файл; создаётся в `EP-0041-US-0003-TK-0002-package-smoke`, не текущая реализация. | Только изменения, перечисленные в Implementation steps; прочие функции сохраняются. |
| `tools/DeepSpaceSaga.Performance/DemoContinuityAcceptance.cs` | Планируемый файл; создаётся в `EP-0041-US-0001-TK-0001-continuity-harness`, не текущая реализация. | Только изменения, перечисленные в Implementation steps; прочие функции сохраняются. |
| `tools/DeepSpaceSaga.Performance.Tests/Demo/DemoEp0041Us0004Tk0001Tests.cs` | Новый файл этого тикета; на момент grounding отсутствует. | Именованные проверки этого тикета; не менять production из тестов. |

CLI добавляет проверку на точный SHA кандидата через штатный Program. Дополнительные владельцы: `tools/DeepSpaceSaga.Performance/Program.cs`. Разрешены только эти 4 implementation/documentation files. Board evidence/status этого тикета обновляются отдельно как каноническая история исполнения; не дают разрешения править произвольный production. Read-only архитектурные источники: `DB/Documentation/00-Process/CLAUDE.md`, `DB/Documentation/01-Requirements/EngineRequirements.md` и [общая карта](../../TicketPlan.md).

## Public API after the change

No gameplay API change; явный acceptance protocol/CLI, результаты только в artifacts/validation.

## Implementation steps

1. Для exact RC hash сопоставить все functional story AC и required checks: no double pay, losses, autosave, contracts, encounters, progression, finale, RU/EN и audio. Не считать approve planning выполнением.
2. Отдельные статусы automated/native/audio/performance/product; любое BLOCKED/NOT RUN не превращать в PASS. P0/P1 дефекты закрываются повторной проверкой exact scenario.
3. Проверить финальный пакет после исправлений; старый report на другой hash не закрывает новый RC.

## Served acceptance criteria

- **AC-01:** Новый игрок достигает финала за целевые 60–120 минут без обязательного однообразного гринда и покупает полезное улучшение.
- **AC-02:** Native производительность измерена на согласованном оборудовании относительно требования 80 FPS; отклонения явно разрешены владельцем либо исправлены.
- **AC-03:** Подтверждены критические сохранения, локализация, звук, отсутствие тупиков и отдельная продуктовая приёмка.
- **AC-04:** Представление результата, причины отказа, учёт и сохранение проверены в применимых пользовательских путях; присутствие DTO или теста не считается доказательством приёмки.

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

- `DemoEp0041Us0004Tk0001Tests.ReleaseMatrix_RejectsMissingGate` — проверяет шаг 1 и соответствующие AC; fixture использует реальные typed receipts/state, не копию алгоритма в тесте.
- `DemoEp0041Us0004Tk0001Tests.Evidence_BindsExactBuild` — проверяет шаг 2 и соответствующие AC; fixture использует реальные typed receipts/state, не копию алгоритма в тесте.
- `DemoEp0041Us0004Tk0001Tests.OpenCriticalDefect_BlocksRelease` — проверяет шаг 3 и соответствующие AC; fixture использует реальные typed receipts/state, не копию алгоритма в тесте.

Запуск из `D:/DeepSpaceSaga/DSS`; создать уникальный run, ограничить **каждый process tree 300000 ms**, не продолжать после timeout/failure. Пример PowerShell для именованного test corpus:

```powershell
$run = 'D:/DeepSpaceSaga/artifacts/validation/EP-0041-US-0004-TK-0001-release-matrix/' + [DateTime]::UtcNow.ToString('yyyyMMddTHHmmssfffZ')
New-Item -ItemType Directory -Force -Path $run | Out-Null
$p = Start-Process dotnet -ArgumentList @('test','tools/DeepSpaceSaga.Performance.Tests/DeepSpaceSaga.Performance.Tests.csproj','-c','Release','--filter','FullyQualifiedName~DemoEp0041Us0004Tk0001Tests','--results-directory',($run + '/results'),'--artifacts-path',($run + '/build')) -PassThru -WindowStyle Hidden -RedirectStandardOutput ($run + '/test.log') -RedirectStandardError ($run + '/test.err')
if (-not $p.WaitForExit(300000)) { taskkill /PID $p.Id /T /F; throw 'test process-tree timeout' }
if ($p.ExitCode -ne 0) { throw 'focused tests failed' }
```

Owning build: `dotnet build tools/DeepSpaceSaga.Performance/DeepSpaceSaga.Performance.csproj -c Release --artifacts-path <absolute-run>/build`. Format: `dotnet format tools/DeepSpaceSaga.Performance/DeepSpaceSaga.Performance.csproj --verify-no-changes --include tools/DeepSpaceSaga.Performance/DemoReleaseAcceptance.cs tools/DeepSpaceSaga.Performance/DemoContinuityAcceptance.cs tools/DeepSpaceSaga.Performance.Tests/Demo/DemoEp0041Us0004Tk0001Tests.cs`; тот же timeout wrapper и абсолютные stdout/stderr. Не запускать format для content-only. Длительный corpus делить по указанным полным IDs, не увеличивать cap. Native/manual сценарий: AC-01: Новый игрок достигает финала за целевые 60–120 минут без обязательного однообразного гринда и покупает полезное улучшение. AC-02: Native производительность измерена на согласованном оборудовании относительно требования 80 FPS; отклонения явно разрешены владельцем либо исправлены. AC-03: Подтверждены критические сохранения, локализация, звук, отсутствие тупиков и отдельная продуктовая приёмка. AC-04: Представление результата, причины отказа, учёт и сохранение проверены в применимых пользовательских путях; присутствие DTO или теста не считается доказательством приёмки.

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

Матрица выделяет 13 ворот и критерии историй Board. Источники на другом коммите и пропущенные обязательные ворота отклоняются. Непроверенные измерения стартуют OPEN.
