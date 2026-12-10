# EP-0004 — отчёт исполнения

## Проверка 9 декабря 2026

На ветке `feature/ep-0043-demo-sequence` завершены самостоятельные проверки оптимизации. Публикации US-0008-TK-0003 — `6cc224ea`, `9fc6350d`, `d27183f2`. Контракт и метод сравнения опубликованы в `a32c62ae` (US-0009-TK-0001). Эпик содержит 9 историй и 26 тикетов. 25 закрыты. Для US-0008-TK-0003 остаётся оконная приёмка производительности.

Сравнивались DLL клиента из `0eeb08bf` и итоговой реализации с одинаковыми тестовой сборкой и библиотекой Motion. В шести отдельных процессах использованы один seed, максимум карты (1 053 объекта), все слои, SKBitmap 1280×720 и одинаковые часы модели. На каждую скорость приходится 120 кадров прогрева, отдельный диагностический кадр и 600 измерений. В таблице — медианы результатов трёх процессов каждой версии. Выделения измерены на потоке отрисовки.

| Режим | Байт на кадр, до → после | P50, мс | P99, мс |
|---|---:|---:|---:|
| Пауза | 1 049 390 → 86 760 | 4,003 → 3,563 | 6,487 → 7,208 |
| Ход 1× | 1 054 857 → 91 813 | 4,163 → 4,951 | 10,588 → 10,791 |

Память на кадр снизилась на 91,7% на паузе и на 91,3% на ходу. Конечные кадры для каждой скорости совпали по SHA-256 во всех парах. Устойчивого ускорения P99 не получено. Три результата P99 на ходу после изменения — 19,656, 10,791 и 10,700 мс. [Все измерения, хеши DLL, хеши кадров и пути к TRX](D:/DeepSpaceSaga/artifacts/validation/ep-0004/20261209-01a25ba5/comparison.json).

Тематические проверки Release прошли без пропусков: [153 клиентских](D:/DeepSpaceSaga/artifacts/validation/ep-0004/20261209-01a25ba5/client-release/result.trx), [25 движковых](D:/DeepSpaceSaga/artifacts/validation/ep-0004/20261209-01a25ba5/engine-final/result.trx), [4 математических](D:/DeepSpaceSaga/artifacts/validation/ep-0004/20261209-01a25ba5/motion/result.trx). Два режима сравнительного теста проверены дополнительно. Проверены точные прогнозные позы и метаданные орбит, ненулевое смещение при паузе между снимками, новый мир, ранжирование подписей, поля, POI и выбор каждой из 60 станций. Старая карта содержит более 500 ресурсных привязок, актуальная — 60 астероидов и 300 фабрик. При сравнении версий сохранены результаты [исходной ошибки фикстуры](D:/DeepSpaceSaga/artifacts/validation/ep-0004/20261209-01a25ba5/station-baseline/result.trx). Сборки и scoped format прошли. Независимый просмотр охватил итоговые изменения и проверил исправления выбора координат и повторного кадра паузы.

**Проверка владельцем.** В изолированном профиле выбрать подтверждённый меньший монитор с явным индексом и `DSS_VALIDATION_SMALL_MONITOR=1`. На максимальной карте включить POI, переключить паузу и ход, выбрать станцию, поле и POI, поменять масштаб и повторить переход к станции. Для приёмки повторить восемь конфигураций оконного стенда, 120 кадров прогрева и 600 интервалов swap на конфигурацию. Нужны P99 ≤ 12,5 мс и дисплей, способный показать 80 FPS. Игра в этой сессии не запускалась. [Матрица конфигураций](evidence/us8-native-summary.json).

Дата начала: 2026-10-08. Функциональная реализация/evidence поставлены; native80FPS FAILED и приёмка OPEN. Итоговый состав9 историй/26 тикетов;25 done после последней публикации, US8 TK3 in_progress по FPS. Ниже хронологические записи и финальный реестр.

## База и изоляция

- Исходная ветка DSS: `base-fight`; опубликованный upstream `origin/base-fight` проверен через `git ls-remote`: `4233f52346b7d77edc4e04d677f52d7328353fda`.
- Отдельная рабочая копия: `D:/DeepSpaceSaga/DSS-EP-0004`, ветка `codex/ep-0004-ai-territories`, база `4233f52`.
- Remote: `origin`, `https://github.com/SuhilovVitaly/DSS`. Публикация только новой ветки; `push --dry-run` прошёл.
- Чужой неопубликованный `02c89d4`, изменения EP-0008 и untracked `DB/Board/EP-0001-trading-system/ImplementationStatus.md` / `DB/Board/EpicExecutionPrompt.md` остались в исходной рабочей копии и исключены.

## Порядок

US-0001 → US-0002 → US-0003 → US-0004 → US-0005 → US-0006 → US-0007 → US-0008 → US-0009. В каждой истории — порядок зависимостей TK; отдельная проверка/review/коммит/push до следующего тикета. Всего 9 историй, 26 тикетов.

## Подготовительные проверки

- `dotnet restore DeepSpaceSaga.sln --ignore-failed-sources`: PASS после разрешённого запуска вне sandbox (в sandbox чтение пользовательского NuGet.Config недоступно).
- `dotnet test tests/DeepSpaceSaga.Engine.Tests --no-restore --filter "FullyQualifiedName~FullCluster|FullyQualifiedName~KnownMap" --logger "trx;LogFileName=ep4-dependencies.trx"`: 3/3 PASS. Это узкая проверка зависимостей, не приёмка EP-0004.
- Native EP-0004: NOT RUN; функциональных слоёв ещё нет.

## Публикации

Публикация каждого завершённого тикета проверяется через remote SHA. История Git ветки codex/ep-0004-ai-territories содержит отдельные коммиты; полная таблица SHA синхронизируется последней историей.

## Технические допущения

Текущие требования имеют приоритет над историческими planning-only ограничениями. Поля и территории не создают gameplay effects; базы ИИ не становятся человеческими рынками. Конкретные API сверяются с текущим кодом; необходимые изменения scope фиксируются в карточке до реализации. Граф — навигация, не runtime evidence.

## US-0001 / TK-0001

Контракт AiMap реализован, Contracts 167/167 PASS, scoped format PASS. Подготовительный commit 20ea959 опубликован; remote SHA проверен. Первый auto-review отказ снят после read-only проверки public origin и явного разрешения в промте. Dependency probes: Engine 7/7, Client 11/11 PASS. Native не требуется для DTO. Graphify документации: 150 nodes/166 edges; 3 обратные пары объединены undirected graph, dangling endpoints 0; граф не является runtime evidence.

## Проверка внешних зависимостей

Полностью прочитаны карточки непосредственно используемых EP-0002 US-0006/US-0008 и EP-0003 US-0002/US-0003/US-0004/US-0006/US-0008, их тикеты; внешние входы прослежены до EP-0001 resource/trade/save и EP-0002 orbital contracts. Коммиты поставок EP-0002 являются ancestors базы; код, именованные тесты и итоговые отчёты EP-0002/EP-0003 сверены. Свежие узкие dependency tests: Engine 7/7, Client 11/11 PASS. Исторические native/corpus цифры не считаются EP-0004 acceptance.

Расхождения планов учтены: текущий SaveFormat=15; шесть сценариев с PlayerShipOnly; BeltMapData.DecorationSamples optional; ClusterResourceBinding является поставленным именем; continuation хранит revision high-water и следующий календарный час, а не новый allocator. Открытая география не раскрывает удалённые котировки и не заменяет scan; открытые cluster-resource данные ограничены cluster mode. Финальные native EP-0003 результаты scripted, human playthrough не заявлен.

## US-0001 / TK-0002

Генерация баз и materialized Save/Load wiring завершены. Targeted 5/5; Engine full 1765/1765 PASS (12m12s); scoped format и diff check PASS. TK-0001 опубликован 798226f. Геометрия территорий и доступ к базам — следующие тикеты.

## US-0001 / TK-0003

AI dock/trade gates завершены; Engine без correctness corpus 1669/1669 PASS, format/diff PASS. TK-0002 опубликован 580e9e6. Legacy/quoted/quote/forged dock/dialogue grant paths проверены.

## US-0001 / TK-0004

Штатные базы включены во всех шести сценариях. Content matrix 36 миров с control без AI; targeted 42/42 и Client full 1737/1737 PASS. TK-0003 опубликован a35f101.

## US-0001 / TK-0005 и review истории

Distinct AI glyph/label, owner/type panel, selection, Dock gate завершены. Client full 1740/1740 PASS; scoped format/diff PASS. Review US1 не выявил оставшихся подтверждённых дефектов в её scope. Native для всех слоёв OPEN/US8. TK-0004 опубликован ceefaf0. Территории/поля/POI ещё не реализованы.

## US-0002 / TK-0001

Контракт территорий завершён, Contracts169/169 PASS. US1 TK5 опубликован 17f5be4.

## US-0002 / TK-0002

Движущиеся territory descriptors, start network segment exclusion, AI-only bounded retry и no-effects контроль завершены. Engine1672/1672 (без unchanged corpora), content2/2, focused30/30 PASS. TK-0001 опубликован a014eeb; исправление content bootstrap assertion6fad865 опубликовано отдельно. Temporal365d validation ещё OPEN/US3.

## US-0002 / TK-0003 and story review

Territory rendering: targeted 2/2, Client full 1742/1742 PASS; build/scoped format/diff PASS. Story self-review: AC покрыты совокупностью DTO, generation, pause/continuation и реальных render/input tests. Native NOT RUN до US-0008. TK-0002 опубликован b7c476b.

## US-0003 / TK-0001

Temporal placement implemented. Engine full 1774/1774 PASS; final diagnostic refinement Release non-corpus 1675/1675 PASS, content 2/2, build/format/diff PASS. Critical epochs + conservative local intervals + visibility graph within Sun/system bounds. Finite horizon 365d; uncertainty rejects. US-0002 TK-0003 published 846d0d2.

Publication note: финальный append Board после проверок TK-0001 добавил пустую строку EOF; diff check сообщил её. Исправлено отдельным documentation commit без изменения runtime; повторный diff check PASS.

## US-0003 / TK-0002 and story review

Tooling 6/6 PASS; 600-world max report exits 0: 6044448 checks, 492 critical epochs, component count 1 throughout. Streaming repaired reproduced OOM and Windows handle failure. Compact evidence in evidence/us3-placement-max-summary.json. Story AC covered, finite horizon stated. TK-0001 published 30608e6 with evidence correction 86c022e.

## US-0004 / TK-0001–0003

Fields DTO, seeded generation, strict atomic ingress and shipped content complete. Contracts 171/171; Engine non-corpus 1678/1678 plus final focused 3/3; Client 1744/1744 PASS. All speeds/365d and 48h moving ship plus real market-event no-effects comparison passed. Published: DTO 6bb5e7e, Engine aa419ae; US-0003 report 2667134. UI rendering is next.

## US-0004 / TK-0004 and story review

Client rendering/input complete: full 1747/1747, final angular-edge regression 3/3, build/format/diff PASS. Two reproduced UI defects fixed. All story AC automated coverage complete; native NOT RUN before US-0008. Content published 1b9fe22.

## US-0005 / TK-0001–0004 and story review

POI contract/generation/content/rendering complete. Contracts 173/173; Engine non-corpus 1682/1682; Client full 1752/1752 PASS. No effects, canonical resource identity, local selection/no session action verified. Self-review no remaining finding in story scope; native NOT RUN before US8. Published TK1 32bcfcc, TK2 ae4856b, TK3 87ddcb6; US4 rendering ba3be06.

## US-0006 / TK-0001 and story review

Layer flags/cycling/adaptive controls complete. Full Client1755/1755 PASS after UI150 panel/toolbar regression repairs; build/scoped format/diff PASS. Native NOT RUN before US8. US5 TK4 published70491f4.

## US-0007 / TK-0001–0002 and story review

Complete map JSON/local-file restoration and continuation passed. Engine non-corpus1689/1689; named persistence3/3 and local4/4. Territory-link namespace fixed. No regeneration, atomic invalid ingress and legacy absence proved. US6 published1bdb14d; US7 TK1 ae5d953. Full corpus/native/performance next US8.

## US-0008 / TK-0001

Final Engine Release1803/1803 PASS (12m33s), including 10800 primary generated worlds across three corpora. Full-map1200 worlds add independent geometry, deterministic repetition, JSON restoration/continuation. Combined namespace repair rejects AI-base/trade-link collisions. Fresh Contracts173/173, Motion141/141, Client1755/1755 PASS. Full raw Engine TRX hash and counters: evidence/us8-correctness-summary.json. US7 TK2 publisheddb657ea. Native/performance still pending.

## US-0008 / TK-0002

Tooling9/9 PASS; matched fresh baseline/full600+600 worlds and18+18 raster views complete. Every matched world adds only4 AI entities. Full generation median44.62ms, snapshot1.28ms, save6.51ms; raster p997.37–19.47ms. Hardware/config/provenance/complete distributions: evidence/us8-performance-summary.json. Native80FPS not inferred; next TK3. TK1 published8421ea4.

## US-0008 / TK-0003 and story review

Client final1758/1758; combined validated projects3884/3884 PASS. Native scripted interaction8/8 PASS with all8 PNGs inspected after overlap/selection/close repairs. Native FPS target FAILED: p9950.5839–54.4007ms, target12.5ms. Fresh baseline and empty-window controls also fail; root cause not proven. Durable evidence: [native summary](evidence/us8-native-summary.json). GPU execution/physical scanout unmeasured, human playthrough NOT RUN. Implementation/evidence complete, ticket/story performance acceptance OPEN; continue independent documentation under execution prompt. TK2 publishede94f469.

## US-0009 / TK-0001 — документационная инвентаризация

Native ticket published3b435693273bdda96ef16d650e15134bb8ff6505. Its OPEN FPS gate remains visible; independent documentation continues. Entire baseline Documentation corpus71 Markdown files was read before code; final inventory follows touched contracts, names, schema and input behavior.

| Документ | Влияние | Изменение | Проверка |
|---|---|---|---|
| `DB/Documentation/README.md` | current contract and integration | current behavior/handoff; preserve dated history | source/evidence cross-check; link/diff validation |
| `DB/Documentation/04-Engineering/AiMapEnvironment.md` | current contract and integration | new canonical implementation/evidence report | source/evidence cross-check; link/diff validation |
| `DB/Documentation/01-Requirements/EngineRequirements.md` | current contract and integration | current behavior/handoff; preserve dated history | source/evidence cross-check; link/diff validation |
| `DB/Documentation/02-FirstRelease/Mechanics/SolarSystemMapConcept.md` | current contract and integration | current behavior/handoff; preserve dated history | source/evidence cross-check; link/diff validation |
| `DB/Documentation/03-Design/TacticalMapSpecification.md` | current contract and integration | current behavior/handoff; preserve dated history | source/evidence cross-check; link/diff validation |
| `DB/Documentation/02-FirstRelease/Screens/GameSession.md` | current contract and integration | current behavior/handoff; preserve dated history | source/evidence cross-check; link/diff validation |
| `DB/Documentation/02-FirstRelease/Screens/Save.md` | current contract and integration | current behavior/handoff; preserve dated history | source/evidence cross-check; link/diff validation |
| `DB/Documentation/02-FirstRelease/Screens/Load.md` | current contract and integration | current behavior/handoff; preserve dated history | source/evidence cross-check; link/diff validation |
| `DB/Documentation/02-FirstRelease/Mechanics/Docking.md` | current contract and integration | current behavior/handoff; preserve dated history | source/evidence cross-check; link/diff validation |
| `DB/Documentation/02-FirstRelease/Mechanics/Trading.md` | current contract and integration | current behavior/handoff; preserve dated history | source/evidence cross-check; link/diff validation |
| `DB/Documentation/02-FirstRelease/Mechanics/TacticalMapAndManeuvering.md` | current contract and integration | current behavior/handoff; preserve dated history | source/evidence cross-check; link/diff validation |
| `DB/Documentation/00-Process/CLAUDE.md` | current contract and integration | current behavior/handoff; preserve dated history | source/evidence cross-check; link/diff validation |
| `tools/DeepSpaceSaga.Performance/README.md` | current contract and integration | current behavior/handoff; preserve dated history | source/evidence cross-check; link/diff validation |
| `DB/Documentation/04-Engineering/EP-0002-Implementation.md` | current contract and integration | current behavior/handoff; preserve dated history | source/evidence cross-check; link/diff validation |
| `DB/Documentation/Validation/EP-0003-Implementation.md` | current contract and integration | current behavior/handoff; preserve dated history | source/evidence cross-check; link/diff validation |
| `DB/Documentation/06-Tooling/CountermeasureGraphify.md` | current contract and integration | current behavior/handoff; preserve dated history | source/evidence cross-check; link/diff validation |
| `DB/Board/EP-0002-procedural-solar-system/Documentation.md` | dependency handoff | current behavior/handoff; preserve dated history | source/evidence cross-check; link/diff validation |
| `DB/Board/EP-0003-station-clusters-and-trade-geography/Documentation.md` | dependency handoff | current behavior/handoff; preserve dated history | source/evidence cross-check; link/diff validation |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.cs` | current contract and integration | comments only: descriptor/cycle priority and unique-player Follow | source/evidence cross-check; link/diff validation |
| Root AGENTS.md / CLAUDE.md and DB/Documentation/00-Process/AGENTS.md / DocumentationSystem.md | workflow wrappers | no change; current links/rules remain valid | read and link check |
| Remaining Documentation and asset-workflow Markdown | no affected current EP4 contract | no unrelated rewrite; dated evidence retained | initial full reading + final symbol/diff search |
| EP-0004 Documentation.md / Tickets.md / all story and ticket cards | final statuses, API resolution, coverage and SHA registry | deferred to next dedicated TK-0002 | final graph built after their final text |

Confirmed documentation contradictions repaired: Save15 vs historical11, six scenarios, Sun static sector, authoritative AI gate, current economy implementation, overlap cycle and engine.orbit, compact scrolling, absolute-path tooling and honest native failures. Old Countermeasure graph links now explicitly historical local paths rather than broken clickable references. No gameplay changes in this ticket.

## Финальный реестр публикаций

Ветка `codex/ep-0004-ai-territories`, remote `origin` = `https://github.com/SuhilovVitaly/DSS`. Каждый предыдущий коммит опубликован немедленно, remote SHA проверен перед следующим тикетом. Собственный SHA заключительного коммита не предсказывается; проверяется Git после создания.

| Тикет | Commit SHA | Push |
|---|---|---|
| [EP-0004-US-0001-TK-0001](EP-0004-US-0001-hostile-ai-bases/EP-0004-US-0001-TK-0001-ai-base-contract/EP-0004-US-0001-TK-0001-ai-base-contract.md) | `798226fe46129f093e653629f57837ad887b8b99` | verified remote |
| [EP-0004-US-0001-TK-0002](EP-0004-US-0001-hostile-ai-bases/EP-0004-US-0001-TK-0002-seeded-ai-bases/EP-0004-US-0001-TK-0002-seeded-ai-bases.md) | `580e9e6d3f23eaf21b8d2bd596ea1a04acda3b49` | verified remote |
| [EP-0004-US-0001-TK-0003](EP-0004-US-0001-hostile-ai-bases/EP-0004-US-0001-TK-0003-authoritative-hostile-access/EP-0004-US-0001-TK-0003-authoritative-hostile-access.md) | `a35f101c96f5ffa092dc831bf7a7a4b87541e6e5` | verified remote |
| [EP-0004-US-0001-TK-0004](EP-0004-US-0001-hostile-ai-bases/EP-0004-US-0001-TK-0004-ai-base-content/EP-0004-US-0001-TK-0004-ai-base-content.md) | `ceefaf0d21cff716f005ef8b538b0a247ab8c1ec` | verified remote |
| [EP-0004-US-0001-TK-0005](EP-0004-US-0001-hostile-ai-bases/EP-0004-US-0001-TK-0005-ai-base-presentation/EP-0004-US-0001-TK-0005-ai-base-presentation.md) | `17f5be4fffc31e24397c34d502f5567bd5f6b2d3` | verified remote |
| [EP-0004-US-0002-TK-0001](EP-0004-US-0002-moving-ai-territories/EP-0004-US-0002-TK-0001-territory-radii-contract/EP-0004-US-0002-TK-0001-territory-radii-contract.md) | `a014eeb7c5078e7c7aa5bb8dc66a4e918ab4e380` | verified remote |
| [EP-0004-US-0002-TK-0002](EP-0004-US-0002-moving-ai-territories/EP-0004-US-0002-TK-0002-moving-territory-data/EP-0004-US-0002-TK-0002-moving-territory-data.md) | `b7c476ba24caac139259bbef7a28a11175013dc4` | verified remote |
| [EP-0004-US-0002-TK-0003](EP-0004-US-0002-moving-ai-territories/EP-0004-US-0002-TK-0003-territory-rendering/EP-0004-US-0002-TK-0003-territory-rendering.md) | `846d0d264a690abd124e8de368fbd177f5472760` | verified remote |
| [EP-0004-US-0003-TK-0001](EP-0004-US-0003-trade-compatible-ai-placement/EP-0004-US-0003-TK-0001-temporal-placement-validation/EP-0004-US-0003-TK-0001-temporal-placement-validation.md) | `30608e6586259db4bb054308fa2f722d510b552c` | verified remote |
| [EP-0004-US-0003-TK-0002](EP-0004-US-0003-trade-compatible-ai-placement/EP-0004-US-0003-TK-0002-placement-evidence-report/EP-0004-US-0003-TK-0002-placement-evidence-report.md) | `26671348b66e37675b66fdf9dd084bda51d4e372` | verified remote |
| [EP-0004-US-0004-TK-0001](EP-0004-US-0004-informational-environment-fields/EP-0004-US-0004-TK-0001-environment-field-contract/EP-0004-US-0004-TK-0001-environment-field-contract.md) | `6bb5e7e65d001b31c09a6982f4a3d4c3d5a0cc7b` | verified remote |
| [EP-0004-US-0004-TK-0002](EP-0004-US-0004-informational-environment-fields/EP-0004-US-0004-TK-0002-seeded-environment-fields/EP-0004-US-0004-TK-0002-seeded-environment-fields.md) | `aa419ae65ca68d90cba48d283cd990c53461375d` | verified remote |
| [EP-0004-US-0004-TK-0003](EP-0004-US-0004-informational-environment-fields/EP-0004-US-0004-TK-0003-environment-field-content/EP-0004-US-0004-TK-0003-environment-field-content.md) | `1b9fe220b9b1a6ca468957e406c6727289c72d82` | verified remote |
| [EP-0004-US-0004-TK-0004](EP-0004-US-0004-informational-environment-fields/EP-0004-US-0004-TK-0004-environment-field-rendering/EP-0004-US-0004-TK-0004-environment-field-rendering.md) | `ba3be0691805504ada3624b1e63c3925c3ff8d9d` | verified remote |
| [EP-0004-US-0005-TK-0001](EP-0004-US-0005-known-points-of-interest/EP-0004-US-0005-TK-0001-poi-contract/EP-0004-US-0005-TK-0001-poi-contract.md) | `32bcfcc61a14fef703e85d9980dfda4c546926f6` | verified remote |
| [EP-0004-US-0005-TK-0002](EP-0004-US-0005-known-points-of-interest/EP-0004-US-0005-TK-0002-seeded-abandoned-objects/EP-0004-US-0005-TK-0002-seeded-abandoned-objects.md) | `ae4856b5b809578dd6eff38465848b6ae7a8543d` | verified remote |
| [EP-0004-US-0005-TK-0003](EP-0004-US-0005-known-points-of-interest/EP-0004-US-0005-TK-0003-abandoned-object-content/EP-0004-US-0005-TK-0003-abandoned-object-content.md) | `87ddcb6c609162c4abac4ba2d2723264abf6fe01` | verified remote |
| [EP-0004-US-0005-TK-0004](EP-0004-US-0005-known-points-of-interest/EP-0004-US-0005-TK-0004-poi-map-selection/EP-0004-US-0005-TK-0004-poi-map-selection.md) | `70491f40e509d1abf80d3f6c20237b6c4b94f030` | verified remote |
| [EP-0004-US-0006-TK-0001](EP-0004-US-0006-readable-map-layers/EP-0004-US-0006-TK-0001-map-layer-controls/EP-0004-US-0006-TK-0001-map-layer-controls.md) | `1bdb14dcd1388d4c428486649163ece04412bd2b` | verified remote |
| [EP-0004-US-0007-TK-0001](EP-0004-US-0007-resume-territories-and-fields/EP-0004-US-0007-TK-0001-map-environment-save/EP-0004-US-0007-TK-0001-map-environment-save.md) | `ae5d953c4d1cf0f0e9b9894d2ea5ff00b501b913` | verified remote |
| [EP-0004-US-0007-TK-0002](EP-0004-US-0007-resume-territories-and-fields/EP-0004-US-0007-TK-0002-full-map-local-load/EP-0004-US-0007-TK-0002-full-map-local-load.md) | `db657ea44a0abad6f2b54ddd59a409f90498e463` | verified remote |
| [EP-0004-US-0008-TK-0001](EP-0004-US-0008-complete-map-evidence/EP-0004-US-0008-TK-0001-full-map-correctness-corpus/EP-0004-US-0008-TK-0001-full-map-correctness-corpus.md) | `8421ea4d675ab099794953439b8c1f4434546238` | verified remote |
| [EP-0004-US-0008-TK-0002](EP-0004-US-0008-complete-map-evidence/EP-0004-US-0008-TK-0002-full-map-performance-report/EP-0004-US-0008-TK-0002-full-map-performance-report.md) | `e94f4699ce24bd8a0ce818ff374635bb1959c327` | verified remote |
| [EP-0004-US-0008-TK-0003](EP-0004-US-0008-complete-map-evidence/EP-0004-US-0008-TK-0003-full-map-render-evidence/EP-0004-US-0008-TK-0003-full-map-render-evidence.md) | `3b435693273bdda96ef16d650e15134bb8ff6505` | verified remote |
| [EP-0004-US-0009-TK-0001](EP-0004-US-0009-project-documentation/EP-0004-US-0009-TK-0001-sync-project-docs/EP-0004-US-0009-TK-0001-sync-project-docs.md) | `6f9a666983e2b01b6860d088bf711567c1a6cd2c` | verified remote |
| [EP-0004-US-0009-TK-0002](EP-0004-US-0009-project-documentation/EP-0004-US-0009-TK-0002-final-evidence-and-graph/EP-0004-US-0009-TK-0002-final-evidence-and-graph.md) | `own SHA verified after commit; see Git subject/final reply` | verify immediately after commit |

Отдельные опубликованные исправления:

- `EP-0004-US-0001-TK-0004` — `6fad865c7ee1664f807811eebb2cc5ea91c8e834`: EP-0004-US-0001-TK-0004: account for AI in bootstrap regression
- `EP-0004-US-0003-TK-0001` — `86c022e80ac95478516f1af410fcf02d167f8009`: EP-0004-US-0003-TK-0001: correct final evidence whitespace

Подготовительная публикация: `20ea9593c93d076356c8999444347e32651e1079`.

## Итоговое review и остаточная работа

US1–US7 functional AC проверены; US8 correctness/performance/native evidence записаны. Automated3884/3884 PASS; corpus10800 primary worlds; native interactions8/8 PASS. No confirmed remaining functional defect in epic scope. Единственный незакрытый измеренный gate — native FPS80: p9950.5839–54.4007ms против12.5ms. Остаток US8 TK3: определить presentation pacing cause на целевой среде, исправить подтверждённую причину и повторить native matrix. Baseline/empty-window controls также не достигают цели; не доказана конкретная driver/OS причина. GPU execution/scanout unmeasured, human playthrough NOT RUN. Balance не переоценивался.

US9 документация/evidence не превращают этот результат в полную приёмку. После финальной graph verification/push статус25 done/1 in_progress; US8 и эпик остаются in_progress. Все review в этом исполнении — self-review, не независимое APPROVED. Исторические cloned API в карточках уточнены текущим каноническим контрактом, portable links ведут в эту checkout.

## US-0009 / TK-0002 — финальная проверка

Graph10376 nodes/32530 edges/320 communities built from692 hashed inputs after final code/text;0 dangling/missing endpoints,0 self-loops. Health limits:1077 collapsed parallel/reverse edges and2144 unlocated AST reference nodes, retained and explained in [Graphify report](https://github.com/SuhilovVitaly/DSS/blob/aa8750dbac35f25b82b3ec44cbe5011fc02740a0/Documentation/06-Tooling/AiMapGraphify.md). All320 labels reviewed, source paths/line bounds and CLI traversal checked. Four self-referential run/status documents explicitly outside graph hash inputs.

Board9 stories/26 unique tickets;25 done, US8 TK3 in_progress (native FPS OPEN). All25 predecessor ticket commits verified ancestors of remote6f9a666; final own SHA checked after publication in Git and final response. Documentation links and diff check PASS. Original DSS HEAD02c89d4 and its pre-existing four status entries unchanged. No new runtime code in final docs/graph ticket. Overall result remains partial acceptance: all functional implementation/evidence delivered, native80FPS criterion unmet.


## Повторная проверка 2026-12-02

Исправлено создание проверочных миров v1 после перехода основного контента на масштаб v2. Обе конфигурации требуют масштаба 1 для версии генератора 1. Запись полного минимального мира показала P99 40,38 мс на меньшем мониторе 1920×1080, 59 Гц; цель 12,5 мс остаётся открытой. При проверке выбора на карте совпадающие экранные позиции привели к выбору SYS-PLANET-2. Тематический прогон 2/3, FullMapInteractionMatrix требует дальнейшего разбора. Тикет остаётся в работе. [Артефакты обоих запусков](D:/DeepSpaceSaga/artifacts/validation/ep-0004/20261202-1756), [TRX](D:/DeepSpaceSaga/artifacts/validation/ep-0004/20261202-1756/map.trx).

### Проверка 2026-12-02 на общей ветке

В сборке d317b0b4 все 8 нативных сценариев подтвердили точный выбор видимой станции, радиационного поля и POI, скрытие баз ИИ, выключение и включение слоёв, паузу и продолжение времени. 600 кадров после 120 кадров прогрева в каждом сценарии. P99 от 10,7493 до 39,6849 мс, максимальная карта Solar System — 33,387 мс. Монитор 1920×1080, 59 Гц. Порог 12,5 мс и физический показ 80 FPS остаются открытыми. Независимое ревью исправило точность выбора и ограничение памяти (16 МиБ). После корректировки устаревшего ожидания на перекрытии территорий в 3c64dc06 прошли 41 клиентский, 11 движковых и 4 контрактных теста эпика. Нативные JSON и скриншоты: D:/DeepSpaceSaga/artifacts/validation/ep-0004/20261202191001918-resume/published-d317b0b4.
