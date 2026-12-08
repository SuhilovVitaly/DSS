---
epic: EP-0041-demo-validation-and-release
story: EP-0041-US-0003-release-candidate
ticket: EP-0041-US-0003-TK-0001-public-profile
title: Публичный профиль и корректный выход
stage: approved
approval_kind: workflow
implementation_status: implemented
layer: client
matching_test_project: tests/DeepSpaceSaga.Client.Tests
depends_on: [EP-0041-US-0002-TK-0001-first-playtest, EP-0041-US-0005-TK-0003-audio-settings]
files_touched: 11
serves: [AC-01, AC-02, AC-03, AC-04]
created: 2026-11-16T20:32:46.441Z
revision: 2
---

# Публичный профиль и корректный выход

## Why

Устойчивая сборка для внешнего игрока. Тикет 1/2 даёт проверяемый результат своего слоя. [Story и полный пользовательский результат](../EP-0041-US-0003-release-candidate.md).

## Decisions

Поручение владельца: «пройди все эпики с 32 по 41 и наполни их сторисы тикетами. Если по мере прохождения эпика ты понимаешь что не хватает какой-то стори - ты можешь смело ее добавить уже вместе с тикетами. Реализация с 32 по 41 эпик должно привести нас к состоянию первого демо». Время записи 2026-11-16T20:32:46.441Z, не доказанное время отправки. Разрешены тикеты и необходимые дополнительные истории. Human approval технических деталей/баланса не заявляется; stage approved означает автоматическую готовность workflow планирования. Исполнение и публикация требуют отдельного поручения.

## Assumptions

- Используется сокращённая демо на 60–120 минут, один кластер, готовый Tetrarch; backlog полного продукта не включается.
- Технические имена/новые API ниже — планируемые, не утверждения о текущем коде. Численные A-решения в шагах — baseline для owning плейтеста, не доказанный баланс.
- Сначала prerequisites: EP-0041-US-0002-TK-0001-first-playtest, EP-0041-US-0005-TK-0003-audio-settings. При drift исходников пересмотреть allowlist в Board до расширения diff.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/SkiaWindow.cs` | `src/DeepSpaceSaga.Client/UI/SkiaWindow.cs:35` — public sealed class SkiaWindow; экраны и их typed transport создаются в `Open*Async` (например `OpenShipAsync` :1540, `OpenContractsAsync` :1649) и маршрутизируются по `ScreenEvent` | Только изменения, перечисленные в Implementation steps; прочие функции сохраняются. |
| `src/DeepSpaceSaga.Client/UI/Screens/MainMenu/MainMenuScreen.cs` | `src/DeepSpaceSaga.Client/UI/Screens/MainMenu/MainMenuScreen.cs:8` — public sealed class MainMenuScreen : IScreen | Только изменения, перечисленные в Implementation steps; прочие функции сохраняются. |
| `src/DeepSpaceSaga.Client/GameSessionHandle.cs` | `src/DeepSpaceSaga.Client/GameSessionHandle.cs:12` — public sealed partial class GameSessionHandle : IAsyncDisposable | Только изменения, перечисленные в Implementation steps; прочие функции сохраняются. |
| `src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj` | `src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj:1` — <Project Sdk="Microsoft.NET.Sdk"> | Только изменения, перечисленные в Implementation steps; прочие функции сохраняются. |
| `tests/DeepSpaceSaga.Client.Tests/Demo/DemoEp0041Us0003Tk0001Tests.cs` | Новый файл этого тикета; на момент grounding отсутствует. | Именованные проверки этого тикета; не менять production из тестов. |

Program, профиль путей, точки ввода карты, журнал и отдельный tactical transport являются фактическими владельцами границы public/dev. Дополнительные владельцы: `src/DeepSpaceSaga.Client/Program.cs`, `src/DeepSpaceSaga.Client/PublicDemoProfile.cs`, `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.MapView.cs`, `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.DebugTuning.cs`, `src/DeepSpaceSaga.Client/GameSessionHandle.TacticalBattle.cs`, `src/DeepSpaceSaga.Client/UI/InterfaceLog.cs`. Разрешены только эти 11 implementation/documentation files. Board evidence/status этого тикета обновляются отдельно как каноническая история исполнения; не дают разрешения править произвольный production. Read-only архитектурные источники: `DB/Documentation/00-Process/CLAUDE.md`, `DB/Documentation/01-Requirements/EngineRequirements.md` и [общая карта](../../TicketPlan.md).

## Public API after the change

Public demo profile switch; developer profile remains explicit.

## Implementation steps

1. A-01: public demo profile выбирается явно при package build; default New Game ведёт в Demo. Служебный scenario picker, F8/debug console и destructive debug commands выключены в public profile, сохранены в development.
2. Включить Demo/Audio/Locale/content в publish с относительными путями. Чистый профиль без dev install запускается, сохраняет writable settings/slots отдельно от read-only package.
3. Обычное закрытие дождётся разрешённых save/metrics/audio disposal; ошибка выводит безопасный локальный diagnostic path. Не логировать секреты или весь environment.

## Served acceptance criteria

- **AC-01:** Проверены чистый профиль, доставка ассетов, настройки, обычное завершение и повторный запуск.
- **AC-02:** Сохранения защищены от частичной записи; сообщение об ошибке позволяет найти локальную диагностику без раскрытия секретов.
- **AC-03:** Звук ключевых действий и регулировка громкости работают; отладочные входы не доступны случайно в публичном профиле.
- **AC-04:** Представление результата, причины отказа, учёт и сохранение проверены в применимых пользовательских путях; присутствие DTO или теста не считается доказательством приёмки.

Вклад этого тикета ограничен слоем `client`; полный AC принимается после всей карты истории, включая реальный пользовательский путь. DTO/test scaffold сам по себе не закрывает AC.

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

- `DemoEp0041Us0003Tk0001Tests.PublicProfile_HidesDebugEntry` — проверяет шаг 1 и соответствующие AC; fixture использует реальные typed receipts/state, не копию алгоритма в тесте.
- `DemoEp0041Us0003Tk0001Tests.PublishedContent_HasDemoAssets` — проверяет шаг 2 и соответствующие AC; fixture использует реальные typed receipts/state, не копию алгоритма в тесте.
- `DemoEp0041Us0003Tk0001Tests.Shutdown_FlushesPendingWork` — проверяет шаг 3 и соответствующие AC; fixture использует реальные typed receipts/state, не копию алгоритма в тесте.

Запуск из `D:/DeepSpaceSaga/DSS`; создать уникальный run, ограничить **каждый process tree 300000 ms**, не продолжать после timeout/failure. Пример PowerShell для именованного test corpus:

```powershell
$run = 'D:/DeepSpaceSaga/artifacts/validation/EP-0041-US-0003-TK-0001-public-profile/' + [DateTime]::UtcNow.ToString('yyyyMMddTHHmmssfffZ')
New-Item -ItemType Directory -Force -Path $run | Out-Null
$p = Start-Process dotnet -ArgumentList @('test','tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj','-c','Release','--filter','FullyQualifiedName~DemoEp0041Us0003Tk0001Tests','--results-directory',($run + '/results'),'--artifacts-path',($run + '/build')) -PassThru -WindowStyle Hidden -RedirectStandardOutput ($run + '/test.log') -RedirectStandardError ($run + '/test.err')
if (-not $p.WaitForExit(300000)) { taskkill /PID $p.Id /T /F; throw 'test process-tree timeout' }
if ($p.ExitCode -ne 0) { throw 'focused tests failed' }
```

Owning build: `dotnet build src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj -c Release --artifacts-path <absolute-run>/build`. Format: `dotnet format src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj --verify-no-changes --include src/DeepSpaceSaga.Client/UI/SkiaWindow.cs src/DeepSpaceSaga.Client/UI/Screens/MainMenu/MainMenuScreen.cs src/DeepSpaceSaga.Client/GameSessionHandle.cs tests/DeepSpaceSaga.Client.Tests/Demo/DemoEp0041Us0003Tk0001Tests.cs`; тот же timeout wrapper и абсолютные stdout/stderr. Не запускать format для content-only. Длительный corpus делить по указанным полным IDs, не увеличивать cap. Native/manual сценарий: AC-01: Проверены чистый профиль, доставка ассетов, настройки, обычное завершение и повторный запуск. AC-02: Сохранения защищены от частичной записи; сообщение об ошибке позволяет найти локальную диагностику без раскрытия секретов. AC-03: Звук ключевых действий и регулировка громкости работают; отладочные входы не доступны случайно в публичном профиле. AC-04: Представление результата, причины отказа, учёт и сохранение проверены в применимых пользовательских путях; присутствие DTO или теста не считается доказательством приёмки.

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

## Revision log

- 2026-11-17 — ревизия 2 по ревью декомпозиции: `src/DeepSpaceSaga.Client/Program.cs` заменён в allowlist на `src/DeepSpaceSaga.Client/UI/SkiaWindow.cs`. `Program.cs` только создаёт `SkiaWindow` и главное меню; открытие экранов, передача transport-делегатов и обработка `ScreenEvent` находятся в `SkiaWindow.Open*Async`. Число файлов и шаги по существу не изменились.

## Исполнение

Public build включается флагом DssPublicDemo=true. Настройки и слоты находятся в профиле, мир читает неизменяемые данные пакета; F8, F12, консоль и debug-destroy ограничены. Development сохраняет прежние команды.
