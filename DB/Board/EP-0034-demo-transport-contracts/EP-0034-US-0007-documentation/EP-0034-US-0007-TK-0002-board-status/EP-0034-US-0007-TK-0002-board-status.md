---
epic: EP-0034-demo-transport-contracts
story: EP-0034-US-0007-documentation
ticket: EP-0034-US-0007-TK-0002-board-status
title: Board, реестр и состояние демо
stage: approved
approval_kind: workflow
implementation_status: implemented
layer: tooling
matching_test_project: tools/DeepSpaceSaga.Performance.Tests
depends_on: [EP-0034-US-0007-TK-0001-current-contracts]
files_touched: 7
serves: [AC-01, AC-03, AC-04]
created: 2026-11-16T20:32:46.441Z
revision: 2
---

# Board, реестр и состояние демо

## Why

Документация проекта по итогам эпика. Тикет 2/2 даёт проверяемый результат своего слоя. [Story и полный пользовательский результат](../EP-0034-US-0007-documentation.md).

## Decisions

Поручение владельца: «пройди все эпики с 32 по 41 и наполни их сторисы тикетами. Если по мере прохождения эпика ты понимаешь что не хватает какой-то стори - ты можешь смело ее добавить уже вместе с тикетами. Реализация с 32 по 41 эпик должно привести нас к состоянию первого демо». Время записи 2026-11-16T20:32:46.441Z, не доказанное время отправки. Разрешены тикеты и необходимые дополнительные истории. Human approval технических деталей/баланса не заявляется; stage approved означает автоматическую готовность workflow планирования. Исполнение и публикация требуют отдельного поручения.

## Assumptions

- Используется сокращённая демо на 60–120 минут, один кластер, готовый Tetrarch; backlog полного продукта не включается.
- Технические имена/новые API ниже — планируемые, не утверждения о текущем коде. Численные A-решения в шагах — baseline для owning плейтеста, не доказанный баланс.
- Сначала prerequisites: EP-0034-US-0007-TK-0001-current-contracts. При drift исходников пересмотреть allowlist в Board до расширения diff.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `DB/Board/EP-0034-demo-transport-contracts/Documentation.md` | `DB/Board/EP-0034-demo-transport-contracts/Documentation.md:18` — # EP-0034 — Контракты пассажирских и грузовых перевозок | Только актуальные описания/ссылки по шагам ниже. |
| `DB/Board/README.md` | `DB/Board/README.md:1` — # Board: реестр эпиков | Только актуальные описания/ссылки по шагам ниже. |
| `DB/Board/EP-0031-board-and-demo-scope/DemoPlan.md` | `DB/Board/EP-0031-board-and-demo-scope/DemoPlan.md:1` — # Сокращённый план первой демо — ревизия 2 | Только актуальные описания/ссылки по шагам ниже. |

**Расширение scope 2026-11-17 (исполнение, EpicExecutionPrompt §6 п.5):** синхронизация Board требует также `DB/Board/EP-0034-demo-transport-contracts/ExecutionStatus.md` (ticket → SHA, итоговые проверки, ограничения, merge watch), `DB/Board/EP-0041-demo-validation-and-release/TicketPlan.md` (раздел EP-0034, добавленный TK-0006), карточку истории US-0007 и карточку этого тикета; итого 7 Markdown-файлов Board, production-код и `tools/graphify/rebuild.py` не меняются.

Исходный план: разрешены только эти 3 implementation/documentation files. Board evidence/status этого тикета обновляются отдельно как каноническая история исполнения; не дают разрешения править произвольный production. Read-only архитектурные источники: `DB/Documentation/00-Process/CLAUDE.md`, `DB/Documentation/01-Requirements/EngineRequirements.md` и [общая карта](../../../EP-0041-demo-validation-and-release/TicketPlan.md).

## Public API after the change

No API change.

## Implementation steps

1. Сверить завершение всех story/ticket IDs эпика, проверки и фактический dependency order; сохранить честные OPEN/NOT RUN/BLOCKED без наследования старых PASS.
2. Синхронизировать README и DemoPlan с количеством/результатами; ссылки на evidence только в workspace artifacts или canonical Board. Исторические решения не переписывать.
3. Graphify обновить штатным процессом после implementation либо явно NOT RUN с причиной. Отсутствие графа не подменяет source review; не генерировать его в Documentation.

## Served acceptance criteria

- **AC-01:** Инвентаризация влияния: по итоговому diff, контрактам, командам, конфигурации и версиям схем перечислены все затронутые документы с результатом проверки.
- **AC-03:** Board эпика, реестр DB/Board/README.md и DemoPlan синхронизированы; ссылки, ID и количества проверены; Graphify перестроен либо помечен NOT RUN с причиной.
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

Проверки: BoardIdsMatch, DependencyGraphIsAcyclic, EvidencePathsAreCanonical. Это документационный tooling ticket: production/test API не меняются, matching project `tools/DeepSpaceSaga.Performance.Tests` указан для классификации; build/test запуск не требуется. Проверить существование Markdown links, совпадение ID, актуальные signatures и `git diff --check`. Новые незатреканные файлы дополнительно проверять на trailing whitespace, поскольку обычный diff их не видит.

## Definition of Done

- Все шаги выполнены только в allowlist, тесты проверяют указанные исходы и ошибки.
- Served AC имеют evidence вклада этого слоя; story end-to-end/native/product gates не закрыты автоматически.
- Focused checks и owning build/format проходят либо конкретное исходное падение записано как блокер; timeout не PASS.
- Public API, units, persistence, idempotency и ограничения соблюдены; нет скрытого follow-up вне Board.
- Evidence в `D:/DeepSpaceSaga/artifacts/validation/<ticket>/<unique-run>/`, status/решения в Board, актуальные контракты в Documentation.
- Удалены только собственные disposable scripts/caches/results; сохранены необходимые ссылки evidence, нет мусора в корнях workspace/repo.

## Self-containment check

Prerequisites, allowlist, новые схемы/команды, concrete steps, критерии и named tests перечислены здесь. Для новых файлов указан создатель; их наличие до исполнения dependency не предполагается. Чтение источников допустимо для проверки drift, но новый продуктовый выбор или расширение files требует явной правки Board.

## Результат исполнения (2026-11-17)

Implementation: выполнено; только Markdown Board. Изменено:

| Документ | Изменение |
|---|---|
| `DB/Board/EP-0034-demo-transport-contracts/Documentation.md` | `implementation_status: implemented`; раздел «Итог исполнения (2026-11-17)» с 7/27, ссылками на контракты; прежние «NOT STARTED» и grounding «заглушка» помечены как заменённая история |
| `DB/Board/EP-0034-demo-transport-contracts/ExecutionStatus.md` | SHA TK-0006 `1396e7c3`, коррекция `e65bd5df` для US-0006-TK-0003, строки US-0007; итоговый статус, baseline-падения, ограничения, merge watch с EP-0033 (22 общих файла + 3 Board-файла), Graphify |
| `DB/Board/README.md` | Строка EP-0034: 38 коммитов с ID эпика (включая этот), «Реализован; приёмка OPEN», 7 историй / 27 тикетов, evidence |
| `DB/Board/EP-0041-demo-validation-and-release/TicketPlan.md` | TK-0006 добавлен в пункт 13; раздел «Исполнение EP-0034 — 2026-11-17» (фактический порядок, API для зависящих историй); итоги планирования не переписаны |
| `DB/Board/EP-0031-board-and-demo-scope/DemoPlan.md` | «Delivery update — EP-0034» с пометкой о замене строк до исполнения («ContractsScreen — заглушка», gap «Контракты: штрафы…») |
| Карточки US-0007 и TK-0001/TK-0002 | Статусы `implemented`, scope, evidence |

Проверки (скрипты и вывод в `D:/DeepSpaceSaga/artifacts/validation/EP-0034/us0007-20261117T161504/`):

- BoardIdsMatch / DependencyGraphIsAcyclic (`check_board.py`): 7 историй, 27 тикетов, ID папок = frontmatter, все `depends_on` внутри эпика существуют, циклов нет; все 27 тикетов `implemented`.
- LinksResolve (`check_links.py`): все относительные ссылки 60 изменённых/новых `.md` (Board + Documentation, diff от `83782f77`) резолвятся: 801 ссылка, 0 битых; 28 якорей заголовков, 0 битых (`tk0002-links.log`).
- EvidencePathsAreCanonical: evidence только в Board и `D:/DeepSpaceSaga/artifacts/validation/EP-0034/...`; в `DB/Documentation` нет отчётов/JSON; `git diff --check` чисто.
- Graphify: offline rebuild `tools/graphify/rebuild.py` (штатный процесс `GraphifyRebuild.md`) после финальных изменений Documentation на рабочем дереве поверх `58f13691`, с новым host-semantic фрагментом EP-0034 (`graph-semantics/graph-semantic-ep0034.json`: 11 узлов, 13 INFERRED-рёбер, 11 input hashes проверены). Результат `graph/`: 28 556 узлов, 76 974 рёбер, 929 сообществ, 1060 code / 904 Markdown файлов; missing sources 0, dangling edges 0; parser warning — `ModulePanelLocalizationTests.cs` извлечён частично. Ограничения: корпус extractor не включает папку Board EP-0034 (изменение `rebuild.py` — код, вне этой документационной истории), Documentation и `src` включены; граф — навигация, не доказательство runtime-поведения. AST-кэш удалён.
- Build/test не запускались (документационный тикет); полный прогон solution — запись оркестратора.

Native window, плейтест и продуктовая приёмка: NOT RUN / OPEN. Только self-review; независимое review не заявляется. SHA этого коммита проверяется `git log` после создания и здесь не записан.

## Сверка 9 декабря 2026 года

[Отчёт продолжения](../../ExecutionStatus.md) содержит связи тикетов с SHA, ссылки на исходное воспроизведение, итоговый Engine TRX, граф и сценарий владельца. Количество исходных карточек сохранилось: 7 историй и 27 тикетов.
