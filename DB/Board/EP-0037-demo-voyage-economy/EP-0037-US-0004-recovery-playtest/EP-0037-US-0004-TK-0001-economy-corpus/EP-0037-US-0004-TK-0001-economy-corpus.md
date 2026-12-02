---
epic: EP-0037-demo-voyage-economy
story: EP-0037-US-0004-recovery-playtest
ticket: EP-0037-US-0004-TK-0001-economy-corpus
title: Мирный доход и восстановление крыла
stage: approved
approval_kind: workflow
implementation_status: implemented
layer: engine
matching_test_project: tests/DeepSpaceSaga.Engine.Tests
depends_on: [EP-0037-US-0002-TK-0003-client, EP-0037-US-0003-TK-0002-upgrade-comparison, EP-0033-US-0004-TK-0004-client]
files_touched: 6
serves: [AC-01, AC-02, AC-03, AC-04]
created: 2026-11-16T20:32:46.441Z
revision: 1
---

# Мирный доход и восстановление крыла

## Why

Компания восстанавливается после обычной неудачи. Тикет 1/2 даёт проверяемый результат своего слоя. [Story и полный пользовательский результат](../EP-0037-US-0004-recovery-playtest.md).

## Decisions

Поручение владельца: «пройди все эпики с 32 по 41 и наполни их сторисы тикетами. Если по мере прохождения эпика ты понимаешь что не хватает какой-то стори - ты можешь смело ее добавить уже вместе с тикетами. Реализация с 32 по 41 эпик должно привести нас к состоянию первого демо». Время записи 2026-11-16T20:32:46.441Z, не доказанное время отправки. Разрешены тикеты и необходимые дополнительные истории. Human approval технических деталей/баланса не заявляется; stage approved означает автоматическую готовность workflow планирования. Исполнение и публикация требуют отдельного поручения.

## Assumptions

- Используется сокращённая демо на 60–120 минут, один кластер, готовый Tetrarch; backlog полного продукта не включается.
- Технические имена/новые API ниже — планируемые, не утверждения о текущем коде. Численные A-решения в шагах — baseline для owning плейтеста, не доказанный баланс.
- Сначала prerequisites: EP-0037-US-0002-TK-0003-client, EP-0037-US-0003-TK-0002-upgrade-comparison, EP-0033-US-0004-TK-0004-client. При drift исходников пересмотреть allowlist в Board до расширения diff.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.VoyageProfit.cs` | Планируемый файл; создаётся в `EP-0037-US-0002-TK-0002-engine`, не текущая реализация. | Только изменения, перечисленные в Implementation steps; прочие функции сохраняются. |
| `tests/DeepSpaceSaga.Engine.Tests/Demo/DemoEp0034Us0005Tk0001Tests.cs` | Открыть существующий командный полёт для корпуса EP-0037 без подмены движения и расчётов. |
| `src/DeepSpaceSaga.Engine/SimulationEngine.StationJobs.cs` | Планируемый файл; создаётся в `EP-0034-US-0006-TK-0003-engine`, не текущая реализация. | Только изменения, перечисленные в Implementation steps; прочие функции сохраняются. |
| `src/DeepSpaceSaga.Engine/SimulationEngine.DroneReplacement.cs` | Планируемый файл; создаётся в `EP-0033-US-0003-TK-0003-engine`, не текущая реализация. | Только изменения, перечисленные в Implementation steps; прочие функции сохраняются. |
| `tests/DeepSpaceSaga.Engine.Tests/Demo/DemoEp0037Us0004Tk0001Tests.cs` | Новый файл этого тикета; на момент grounding отсутствует. | Именованные проверки этого тикета; не менять production из тестов. |

Разрешены эти 6 implementation/documentation files. Board evidence/status этого тикета обновляются отдельно как каноническая история исполнения; не дают разрешения править произвольный production. Read-only архитектурные источники: `DB/Documentation/00-Process/CLAUDE.md`, `DB/Documentation/01-Requirements/EngineRequirements.md` и [общая карта](../../../EP-0041-demo-validation-and-release/TicketPlan.md).

Во время прогона восстановления выявлена необходимость включить `src/DeepSpaceSaga.Engine/SimulationEngine.Rearm.cs`: перевод оплаченных торпед из трюма в магазин должен одновременно вычитать груз и фиксировать расход его себестоимости. Непроданные торпеды до оснащения остаются товарным запасом.

## Public API after the change

No API change.

## Implementation steps

1. Fixture от реального demo scenario: торговый, пассажирский и смешанный маршрут на baseline seed; измерять все costs/cash/debt и не подменять рынок бесконечными запасами.
2. После потери всего крыла и одного пилота при живом носителе выполнить мирные заказы → оплатить топливо/питание → купить дрон → нанять нового пилота → rearm; никаких подаренных items или обязательной победы без крыла.
3. Проверить zero fuel/low cash/empty stock: доступный локальный заказ и возможность продать имущество/лом либо явный terminal economic failure без бесконечно недоступных действий. G-01: абсолютное банкротство не обязано быть спасаемым; нормальное восстановление на принятом сценарии обязательно.

## Served acceptance criteria

- **AC-01:** Проверены торговый, перевозочный и смешанный маршруты после всех расходов.
- **AC-02:** Показан путь восстановления после потери крыла без подаренного боезапаса и без необходимости сначала победить без крыла.
- **AC-03:** Первый плейтест включает пассажиров и собственный товар, уход/бой и покупку улучшения; фактические длительности и тупики записаны отдельно.
- **AC-04:** Представление результата, причины отказа, учёт и сохранение проверены в применимых пользовательских путях; присутствие DTO или теста не считается доказательством приёмки.

Вклад этого тикета ограничен слоем `engine`; полный AC принимается после всей карты истории, включая реальный пользовательский путь. DTO/test scaffold сам по себе не закрывает AC.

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

- `DemoEp0037Us0004Tk0001Tests.PeacefulRoutes_NetAfterAllCosts` — проверяет шаг 1 и соответствующие AC; fixture использует реальные typed receipts/state, не копию алгоритма в тесте.
- `DemoEp0037Us0004Tk0001Tests.LostWing_CanRecoverWithoutBattle` — проверяет шаг 2 и соответствующие AC; fixture использует реальные typed receipts/state, не копию алгоритма в тесте.
- `DemoEp0037Us0004Tk0001Tests.LowCash_ExplainsAvailableRecoveryOrTerminalState` — проверяет шаг 3 и соответствующие AC; fixture использует реальные typed receipts/state, не копию алгоритма в тесте.

Запуск из `D:/DeepSpaceSaga/DSS`; создать уникальный run, ограничить **каждый process tree 300000 ms**, не продолжать после timeout/failure. Пример PowerShell для именованного test corpus:

```powershell
$run = 'D:/DeepSpaceSaga/artifacts/validation/EP-0037-US-0004-TK-0001-economy-corpus/' + [DateTime]::UtcNow.ToString('yyyyMMddTHHmmssfffZ')
New-Item -ItemType Directory -Force -Path $run | Out-Null
$p = Start-Process dotnet -ArgumentList @('test','tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj','-c','Release','--filter','FullyQualifiedName~DemoEp0037Us0004Tk0001Tests','--results-directory',($run + '/results'),'--artifacts-path',($run + '/build')) -PassThru -WindowStyle Hidden -RedirectStandardOutput ($run + '/test.log') -RedirectStandardError ($run + '/test.err')
if (-not $p.WaitForExit(300000)) { taskkill /PID $p.Id /T /F; throw 'test process-tree timeout' }
if ($p.ExitCode -ne 0) { throw 'focused tests failed' }
```

Owning build: `dotnet build src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj -c Release --artifacts-path <absolute-run>/build`. Format: `dotnet format src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj --verify-no-changes --include src/DeepSpaceSaga.Engine/SimulationEngine.VoyageProfit.cs src/DeepSpaceSaga.Engine/SimulationEngine.StationJobs.cs src/DeepSpaceSaga.Engine/SimulationEngine.DroneReplacement.cs tests/DeepSpaceSaga.Engine.Tests/Demo/DemoEp0037Us0004Tk0001Tests.cs`; тот же timeout wrapper и абсолютные stdout/stderr. Не запускать format для content-only. Длительный corpus делить по указанным полным IDs, не увеличивать cap. Native/manual сценарий: AC-01: Проверены торговый, перевозочный и смешанный маршруты после всех расходов. AC-02: Показан путь восстановления после потери крыла без подаренного боезапаса и без необходимости сначала победить без крыла. AC-03: Первый плейтест включает пассажиров и собственный товар, уход/бой и покупку улучшения; фактические длительности и тупики записаны отдельно. AC-04: Представление результата, причины отказа, учёт и сохранение проверены в применимых пользовательских путях; присутствие DTO или теста не считается доказательством приёмки.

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

На seed 320032 выполнены три полёта SPC-0002 → SPC-0005 с прибылью 279 (24 сплава), 273 (пассажиры), 662 (вместе). Время прибытия 4287600 календарных мс, расходы 10 за топливо и 100 за причал. При потере крыла и пилота после двух полётов, покупки дрона за 1500, найма за 300, топлива, еды и торпеды осталось 332 жетона. Две торпеды переведены из трюма в новый дрон, стоимость изъятого боезапаса и остатки сохраняются однократно. При пустом баке и балансе 0 доступна продажа собственного товара. Корпус 5/5, квитанции в `tk1-corpus-final-Engine/result.trx`.
