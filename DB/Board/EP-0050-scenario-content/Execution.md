# EP-0050 · Исполнение

Ветка `origin/feature/ep-0050-scenario-content` от `origin/main` (`9a5fba890eb295eb9673fb8f47b2a6861edab8f9`). Локальные изменения промта исключены. Виза открыта. Игра и ручные проверки — NOT RUN, оператор.

Порядок 1 → 5 → 6 → 9 → 7 → 8 → 2 → 3 → 4 → 10 следует depends_on. Исходные механики EP-0043-US-0002…0005 и EP-0039-US-0005 присутствуют в Demo, SimulationEngine и данных. Ссылки на ещё не опубликованные эпики доступны в локальном Board. Для каждого AC ниже указаны целевые тесты. Ожидаемый результат приведён в критериях соответствующей истории. До записи прогона статус NOT RUN.

При осмотре в development чередовать явный выбор, новую игру и загрузку двух слотов, сменить RU/EN, проверить стыковку, первое сообщение, захват и допрос в Demo, задания и финал. В public проверить новый старт и продолжение Demo. Чужой текст или изображение, повторный эффект, пропавшая цель или замена мира после ошибки означают отказ.

## Покрытие

| История | Критерии | Тикет | Проверка |
|---|---|---|---|
| [US-0001](EP-0050-US-0001-scenario-scope/EP-0050-US-0001-scenario-scope.md) | [AC-01, AC-02] | [TK-0001](EP-0050-US-0001-scenario-scope/EP-0050-US-0001-TK-0001-manifest/EP-0050-US-0001-TK-0001-manifest.md) | Ep0050Us0001Tk0001ManifestTests.VerifyManifest |
| [US-0001](EP-0050-US-0001-scenario-scope/EP-0050-US-0001-scenario-scope.md) | [AC-01, AC-02, AC-03] | [TK-0002](EP-0050-US-0001-scenario-scope/EP-0050-US-0001-TK-0002-load-scope/EP-0050-US-0001-TK-0002-load-scope.md) | Ep0050Us0001Tk0002LoadScopeTests.VerifyLoadScope |
| [US-0001](EP-0050-US-0001-scenario-scope/EP-0050-US-0001-scenario-scope.md) | [AC-01, AC-02, AC-03] | [TK-0003](EP-0050-US-0001-scenario-scope/EP-0050-US-0001-TK-0003-switch-worlds/EP-0050-US-0001-TK-0003-switch-worlds.md) | Ep0050Us0001Tk0003SwitchWorldsTests.VerifySwitchWorlds |
| [US-0001](EP-0050-US-0001-scenario-scope/EP-0050-US-0001-scenario-scope.md) | [AC-03] | [TK-0004](EP-0050-US-0001-scenario-scope/EP-0050-US-0001-TK-0004-output/EP-0050-US-0001-TK-0004-output.md) | Ep0050Us0001Tk0004OutputTests.VerifyOutput |
| [US-0005](EP-0050-US-0005-scenario-save/EP-0050-US-0005-scenario-save.md) | [AC-01] | [TK-0001](EP-0050-US-0005-scenario-save/EP-0050-US-0005-TK-0001-scope-view/EP-0050-US-0005-TK-0001-scope-view.md) | Ep0050Us0005Tk0001ScopeViewTests.VerifyScopeView |
| [US-0005](EP-0050-US-0005-scenario-save/EP-0050-US-0005-scenario-save.md) | [AC-01, AC-02] | [TK-0002](EP-0050-US-0005-scenario-save/EP-0050-US-0005-TK-0002-save-owner/EP-0050-US-0005-TK-0002-save-owner.md) | Ep0050Us0005Tk0002SaveOwnerTests.VerifySaveOwner |
| [US-0005](EP-0050-US-0005-scenario-save/EP-0050-US-0005-scenario-save.md) | [AC-01, AC-02, AC-03] | [TK-0003](EP-0050-US-0005-scenario-save/EP-0050-US-0005-TK-0003-resolve-save/EP-0050-US-0005-TK-0003-resolve-save.md) | Ep0050Us0005Tk0003ResolveSaveTests.VerifyResolveSave |
| [US-0005](EP-0050-US-0005-scenario-save/EP-0050-US-0005-scenario-save.md) | [AC-01, AC-02, AC-03] | [TK-0004](EP-0050-US-0005-scenario-save/EP-0050-US-0005-TK-0004-continue-owner/EP-0050-US-0005-TK-0004-continue-owner.md) | Ep0050Us0005Tk0004ContinueOwnerTests.VerifyContinueOwner |
| [US-0006](EP-0050-US-0006-event-flow/EP-0050-US-0006-event-flow.md) | [AC-01, AC-02] | [TK-0001](EP-0050-US-0006-event-flow/EP-0050-US-0006-TK-0001-flow-schema/EP-0050-US-0006-TK-0001-flow-schema.md) | Ep0050Us0006Tk0001FlowSchemaTests.VerifyFlowSchema |
| [US-0006](EP-0050-US-0006-event-flow/EP-0050-US-0006-event-flow.md) | [AC-01, AC-03] | [TK-0002](EP-0050-US-0006-event-flow/EP-0050-US-0006-TK-0002-dispatch/EP-0050-US-0006-TK-0002-dispatch.md) | Ep0050Us0006Tk0002DispatchTests.VerifyDispatch |
| [US-0006](EP-0050-US-0006-event-flow/EP-0050-US-0006-event-flow.md) | [AC-01, AC-02, AC-03] | [TK-0003](EP-0050-US-0006-event-flow/EP-0050-US-0006-TK-0003-author-check/EP-0050-US-0006-TK-0003-author-check.md) | Ep0050Us0006Tk0003AuthorCheckTests.VerifyAuthorCheck |
| [US-0009](EP-0050-US-0009-content-regression/EP-0050-US-0009-content-regression.md) | [AC-01, AC-03] | [TK-0001](EP-0050-US-0009-content-regression/EP-0050-US-0009-TK-0001-dock-fixture/EP-0050-US-0009-TK-0001-dock-fixture.md) | Ep0050Us0009Tk0001DockFixtureTests.VerifyDockFixture |
| [US-0009](EP-0050-US-0009-content-regression/EP-0050-US-0009-content-regression.md) | [AC-01, AC-03] | [TK-0002](EP-0050-US-0009-content-regression/EP-0050-US-0009-TK-0002-opening-fixtures/EP-0050-US-0009-TK-0002-opening-fixtures.md) | Ep0050Us0009Tk0002OpeningFixturesTests.VerifyOpeningFixtures |
| [US-0009](EP-0050-US-0009-content-regression/EP-0050-US-0009-content-regression.md) | [AC-02, AC-03] | [TK-0003](EP-0050-US-0009-content-regression/EP-0050-US-0009-TK-0003-job-fixtures/EP-0050-US-0009-TK-0003-job-fixtures.md) | Ep0050Us0009Tk0003JobFixturesTests.VerifyJobFixtures |
| [US-0009](EP-0050-US-0009-content-regression/EP-0050-US-0009-content-regression.md) | [AC-02, AC-03] | [TK-0004](EP-0050-US-0009-content-regression/EP-0050-US-0009-TK-0004-ending-fixtures/EP-0050-US-0009-TK-0004-ending-fixtures.md) | Ep0050Us0009Tk0004EndingFixturesTests.VerifyEndingFixtures |
| [US-0007](EP-0050-US-0007-common-events/EP-0050-US-0007-common-events.md) | [AC-01, AC-02] | [TK-0001](EP-0050-US-0007-common-events/EP-0050-US-0007-TK-0001-shared-import/EP-0050-US-0007-TK-0001-shared-import.md) | Ep0050Us0007Tk0001SharedImportTests.VerifySharedImport |
| [US-0007](EP-0050-US-0007-common-events/EP-0050-US-0007-common-events.md) | [AC-01, AC-03] | [TK-0002](EP-0050-US-0007-common-events/EP-0050-US-0007-TK-0002-port-dialogue/EP-0050-US-0007-TK-0002-port-dialogue.md) | Ep0050Us0007Tk0002PortDialogueTests.VerifyPortDialogue |
| [US-0007](EP-0050-US-0007-common-events/EP-0050-US-0007-common-events.md) | [AC-01, AC-02, AC-03] | [TK-0003](EP-0050-US-0007-common-events/EP-0050-US-0007-TK-0003-contact-dialogue/EP-0050-US-0007-TK-0003-contact-dialogue.md) | Ep0050Us0007Tk0003ContactDialogueTests.VerifyContactDialogue |
| [US-0008](EP-0050-US-0008-demo-package/EP-0050-US-0008-demo-package.md) | [AC-01, AC-02] | [TK-0001](EP-0050-US-0008-demo-package/EP-0050-US-0008-TK-0001-move-intro/EP-0050-US-0008-TK-0001-move-intro.md) | Ep0050Us0008Tk0001MoveIntroTests.VerifyMoveIntro |
| [US-0008](EP-0050-US-0008-demo-package/EP-0050-US-0008-demo-package.md) | [AC-01, AC-02] | [TK-0002](EP-0050-US-0008-demo-package/EP-0050-US-0008-TK-0002-move-jobs/EP-0050-US-0008-TK-0002-move-jobs.md) | Ep0050Us0008Tk0002MoveJobsTests.VerifyMoveJobs |
| [US-0008](EP-0050-US-0008-demo-package/EP-0050-US-0008-demo-package.md) | [AC-01, AC-02] | [TK-0003](EP-0050-US-0008-demo-package/EP-0050-US-0008-TK-0003-move-radio/EP-0050-US-0008-TK-0003-move-radio.md) | Ep0050Us0008Tk0003MoveRadioTests.VerifyMoveRadio |
| [US-0008](EP-0050-US-0008-demo-package/EP-0050-US-0008-demo-package.md) | [AC-01, AC-02] | [TK-0004](EP-0050-US-0008-demo-package/EP-0050-US-0008-TK-0004-move-quests/EP-0050-US-0008-TK-0004-move-quests.md) | Ep0050Us0008Tk0004MoveQuestsTests.VerifyMoveQuests |
| [US-0008](EP-0050-US-0008-demo-package/EP-0050-US-0008-demo-package.md) | [AC-01, AC-02, AC-03] | [TK-0005](EP-0050-US-0008-demo-package/EP-0050-US-0008-TK-0005-activate-demo/EP-0050-US-0008-TK-0005-activate-demo.md) | Ep0050Us0008Tk0005ActivateDemoTests.VerifyActivateDemo |
| [US-0002](EP-0050-US-0002-script-migration/EP-0050-US-0002-script-migration.md) | [AC-01, AC-02] | [TK-0001](EP-0050-US-0002-script-migration/EP-0050-US-0002-TK-0001-opening-hooks/EP-0050-US-0002-TK-0001-opening-hooks.md) | Ep0050Us0002Tk0001OpeningHooksTests.VerifyOpeningHooks |
| [US-0002](EP-0050-US-0002-script-migration/EP-0050-US-0002-script-migration.md) | [AC-01, AC-02, AC-03] | [TK-0002](EP-0050-US-0002-script-migration/EP-0050-US-0002-TK-0002-campaign-hooks/EP-0050-US-0002-TK-0002-campaign-hooks.md) | Ep0050Us0002Tk0002CampaignHooksTests.VerifyCampaignHooks |
| [US-0002](EP-0050-US-0002-script-migration/EP-0050-US-0002-script-migration.md) | [AC-02, AC-03] | [TK-0003](EP-0050-US-0002-script-migration/EP-0050-US-0002-TK-0003-world-hooks/EP-0050-US-0002-TK-0003-world-hooks.md) | Ep0050Us0002Tk0003WorldHooksTests.VerifyWorldHooks |
| [US-0002](EP-0050-US-0002-script-migration/EP-0050-US-0002-script-migration.md) | [AC-01, AC-02, AC-03] | [TK-0004](EP-0050-US-0002-script-migration/EP-0050-US-0002-TK-0004-demo-graph/EP-0050-US-0002-TK-0004-demo-graph.md) | Ep0050Us0002Tk0004DemoGraphTests.VerifyDemoGraph |
| [US-0002](EP-0050-US-0002-script-migration/EP-0050-US-0002-script-migration.md) | [AC-01, AC-02, AC-03] | [TK-0005](EP-0050-US-0002-script-migration/EP-0050-US-0002-TK-0005-old-story/EP-0050-US-0002-TK-0005-old-story.md) | Ep0050Us0002Tk0005OldStoryTests.VerifyOldStory |
| [US-0003](EP-0050-US-0003-local-assets/EP-0050-US-0003-local-assets.md) | [AC-01, AC-03] | [TK-0001](EP-0050-US-0003-local-assets/EP-0050-US-0003-TK-0001-locale/EP-0050-US-0003-TK-0001-locale.md) | Ep0050Us0003Tk0001LocaleTests.VerifyLocale |
| [US-0003](EP-0050-US-0003-local-assets/EP-0050-US-0003-local-assets.md) | [AC-01, AC-02] | [TK-0002](EP-0050-US-0003-local-assets/EP-0050-US-0003-TK-0002-asset-map/EP-0050-US-0003-TK-0002-asset-map.md) | Ep0050Us0003Tk0002AssetMapTests.VerifyAssetMap |
| [US-0003](EP-0050-US-0003-local-assets/EP-0050-US-0003-local-assets.md) | [AC-02, AC-03] | [TK-0003](EP-0050-US-0003-local-assets/EP-0050-US-0003-TK-0003-asset-check/EP-0050-US-0003-TK-0003-asset-check.md) | Ep0050Us0003Tk0003AssetCheckTests.VerifyAssetCheck |
| [US-0003](EP-0050-US-0003-local-assets/EP-0050-US-0003-local-assets.md) | [AC-01, AC-02, AC-03] | [TK-0004](EP-0050-US-0003-local-assets/EP-0050-US-0003-TK-0004-active-art/EP-0050-US-0003-TK-0004-active-art.md) | Ep0050Us0003Tk0004ActiveArtTests.VerifyActiveArt |
| [US-0003](EP-0050-US-0003-local-assets/EP-0050-US-0003-local-assets.md) | [AC-01, AC-02] | [TK-0005](EP-0050-US-0003-local-assets/EP-0050-US-0003-TK-0005-story-views/EP-0050-US-0003-TK-0005-story-views.md) | Ep0050Us0003Tk0005StoryViewsTests.VerifyStoryViews |
| [US-0004](EP-0050-US-0004-packaged-scenarios/EP-0050-US-0004-packaged-scenarios.md) | [AC-01, AC-02, AC-03] | [TK-0001](EP-0050-US-0004-packaged-scenarios/EP-0050-US-0004-TK-0001-publish-content/EP-0050-US-0004-TK-0001-publish-content.md) | Ep0050Us0004Tk0001PublishContentTests.VerifyPublishContent |
| [US-0004](EP-0050-US-0004-packaged-scenarios/EP-0050-US-0004-packaged-scenarios.md) | [AC-01, AC-02, AC-03] | [TK-0002](EP-0050-US-0004-packaged-scenarios/EP-0050-US-0004-TK-0002-check-package/EP-0050-US-0004-TK-0002-check-package.md) | Ep0050Us0004Tk0002CheckPackageTests.VerifyCheckPackage |
| [US-0010](EP-0050-US-0010-documentation/EP-0050-US-0010-documentation.md) | [AC-01, AC-02] | [TK-0001](EP-0050-US-0010-documentation/EP-0050-US-0010-TK-0001-contracts/EP-0050-US-0010-TK-0001-contracts.md) | Сверка по карточке |
| [US-0010](EP-0050-US-0010-documentation/EP-0050-US-0010-documentation.md) | [AC-02, AC-03] | [TK-0002](EP-0050-US-0010-documentation/EP-0050-US-0010-TK-0002-board/EP-0050-US-0010-TK-0002-board.md) | Сверка по карточке |
| US-0005 | AC-02 | [TK-0005](EP-0050-US-0005-scenario-save/EP-0050-US-0005-TK-0005-legacy-market/EP-0050-US-0005-TK-0005-legacy-market.md) | Ep0050Us0005Tk0005LegacyMarketTests, SaveFixturesTests |
| US-0005 | AC-02 | [TK-0006](EP-0050-US-0005-scenario-save/EP-0050-US-0005-TK-0006-legacy-observations/EP-0050-US-0005-TK-0006-legacy-observations.md) | VerifyLegacyMarket |
| US-0005 | AC-02 | [TK-0007](EP-0050-US-0005-scenario-save/EP-0050-US-0005-TK-0007-legacy-income/EP-0050-US-0005-TK-0007-legacy-income.md) | MigratedSave19WithStationDialogueAndIncidentLoadsWithoutReferencesToTheRemovedHostile |
| EP-0050-US-0009 | AC-01, AC-03 | [EP-0050-US-0009-TK-0005-dock-path](EP-0050-US-0009-content-regression/EP-0050-US-0009-TK-0005-dock-path/EP-0050-US-0009-TK-0005-dock-path.md) | VerifyDockFixture и DialogueTests |
| EP-0050-US-0002 | AC-01, AC-02 | [EP-0050-US-0002-TK-0006-fixture](EP-0050-US-0002-script-migration/EP-0050-US-0002-TK-0006-fixture/EP-0050-US-0002-TK-0006-fixture.md) | Ep0050Us0002, DemoEp0043, DemoEp0039 и связанные регрессии |
| EP-0050-US-0002 | AC-02 | [EP-0050-US-0002-TK-0007-opening-cursor](EP-0050-US-0002-script-migration/EP-0050-US-0002-TK-0007-opening-cursor/EP-0050-US-0002-TK-0007-opening-cursor.md) | Ep0050Us0002Tk0005OldStoryTests плюс все регрессии истории |
| EP-0050-US-0003 | AC-01 | [EP-0050-US-0003-TK-0006-continue-slot](EP-0050-US-0003-local-assets/EP-0050-US-0003-TK-0006-continue-slot/EP-0050-US-0003-TK-0006-continue-slot.md) | DemoEp0043Us0002Tk0004Tests и полный набор US-0003 |
| EP-0050-US-0006 | AC-01, AC-03 | [EP-0050-US-0006-TK-0004-battle-event](EP-0050-US-0006-event-flow/EP-0050-US-0006-TK-0004-battle-event/EP-0050-US-0006-TK-0004-battle-event.md) | Ep0050Us0006, Ep0050Us0002, DemoEp0043 |
| EP-0050-US-0005 | AC-03 | [EP-0050-US-0005-TK-0008-continue-images](EP-0050-US-0005-scenario-save/EP-0050-US-0005-TK-0008-continue-images/EP-0050-US-0005-TK-0008-continue-images.md) | VerifyContinueOwner и VerifyActiveArt |

## Публикации

### EP-0050-US-0001

AC-01…03 подтверждены. A и B переключают реплики и переходы через фабрики и поток LocalClient. Невалидный B не влияет на A. Самопроверка diff от 3bf98761 — данные локальны, изменяемого глобального реестра нет. Раздельные сборки DssPublicDemo=false и true проверены по спискам и байтам. В исходниках пока восемь scenario.json. Повторить проверку вложенных реплик после US-0007 и US-0008.

Проверено на `8864bf2e730c2f98672b4254593230866b6e4baf` в Debug. Игра NOT RUN, оператор. Команды и TRX сохранены в каталогах прогонов.

- us1-Engine — 3/3, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0050/20261212-01a2697f/build/bin/DeepSpaceSaga.Engine.Tests/debug/DeepSpaceSaga.Engine.Tests.dll --filter FullyQualifiedName~Ep0050Us0001 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0050\20261212-01a2697f\us1-Engine --logger trx;LogFileName=us1-Engine.trx`.
- us1-Client — 1/1, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0050/20261212-01a2697f/build/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0050Us0001 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0050\20261212-01a2697f\us1-Client --logger trx;LogFileName=us1-Client.trx`.
- us1-public — 1/1, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0050/20261212-01a2697f/public/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0050Us0001 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0050\20261212-01a2697f\us1-public --logger trx;LogFileName=us1-public.trx`.

### EP-0050-US-0005

AC-01…03. Слот A восстановил исходные run ID, узел, участника и ревизию при выбранном B, повтор не сдвинул диалог. Проверены старое Demo, архивы Save18/19, преобразования 20/21, Save22 и отказ несовместимому B. На тестовой паре нет активных заданий, содержимое реального журнала дополнительно проверяется в US-0002. Самопроверка от 3c2b2f0a выявила три последовательные причины отказа архивной стыковки. В D:/DeepSpaceSaga/artifacts/validation/ep-0050/20261212-01a2697f сохранены прогоны us5-Engine (07049104, 7/8, отпечаток), us5-fix-engine (89ff7b05, 7/13, наблюдения), us5-obs-engine (d8167d79, 12/13, нестабильный GrossMarketSales). На каждой версии Contracts 1/1. После TK-0005…0007 сохранены старые проверки, включая равенство JSON. Исправления не выдают товар или скрытые данные, отрицательные проверки проходят.

Проверено на `27f0f657653d374713f347fd4e1509aedc64b53b` в Debug. Игра NOT RUN, оператор. Команды и TRX сохранены в каталогах прогонов.

- us5-final-engine — 13/13, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0050/20261212-01a2697f/build/bin/DeepSpaceSaga.Engine.Tests/debug/DeepSpaceSaga.Engine.Tests.dll --filter FullyQualifiedName~Ep0050Us0005|FullyQualifiedName~SaveMigration20Tests.MigratedSave19WithStationDialogue|FullyQualifiedName~Ep0050Us0001|FullyQualifiedName~SaveFixturesTests.HistoricalWriterFixtures --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0050\20261212-01a2697f\us5-final-engine --logger trx;LogFileName=us5-final-engine.trx`.
- us5-final-contracts — 1/1, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0050/20261212-01a2697f/build/bin/DeepSpaceSaga.Contracts.Tests/debug/DeepSpaceSaga.Contracts.Tests.dll --filter FullyQualifiedName~Ep0050Us0005 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0050\20261212-01a2697f\us5-final-contracts --logger trx;LogFileName=us5-final-contracts.trx`.

### EP-0050-US-0006

AC-01…03. Две цепочки, изменение next без пересборки, отрицательный guard, отказ второго действия, проверка повторного события и конфликта после загрузки. Сессионные тесты дополнены проверками схемы и смены скорости. Самопроверка от ae361c29 — проверка перехода идёт до изменения состояния, immediate не требует дополнительного кадра. Привязка событий боя и кампании следует в US-0002.

Проверено на `e83335e9dbce963e3843267ce377774ca243b551` в Debug. Игра NOT RUN, оператор. Команды и TRX сохранены в каталогах прогонов.

- us6-engine — 17/17, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0050/20261212-01a2697f/build/bin/DeepSpaceSaga.Engine.Tests/debug/DeepSpaceSaga.Engine.Tests.dll --filter FullyQualifiedName~Ep0050Us0006|FullyQualifiedName~Ep0050Us0005|FullyQualifiedName~SaveMigration20Tests.MigratedSave19WithStationDialogue|FullyQualifiedName~Ep0050Us0001|FullyQualifiedName~SaveFixturesTests.HistoricalWriterFixtures --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0050\20261212-01a2697f\us6-engine --logger trx;LogFileName=us6-engine.trx`.

### EP-0050-US-0009

AC-01 и AC-02. Стыковка, вступление, допрос, заправка, два заказа, радио и финал проверены с исходными ограничениями. AC-03 — отрицательные случаи отсутствия обязательного ID прошли. Повтор на поставке без Data/Dialogues и Data/Quests зависит от US-0008 и входит в её проверку. Самопроверка от 1eb2729a. Первый прогон на 7fa6728d (D:/DeepSpaceSaga/artifacts/validation/ep-0050/20261212-01a2697f/us9-Engine, us9-Client) дал 12/13 и 14/14. Исправлен разделитель пути через TK-0005. Изменение касается только Engine.Tests, сборка Client.Tests идентична.

Проверено на `b1bb1ba24ae3481a1e81a604e7b44d0a4e39305e` в Debug. Игра NOT RUN, оператор. Команды и TRX сохранены в каталогах прогонов.

- us9-fix-Engine — 13/13, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0050/20261212-01a2697f/build/bin/DeepSpaceSaga.Engine.Tests/debug/DeepSpaceSaga.Engine.Tests.dll --filter FullyQualifiedName~Ep0050Us0009|FullyQualifiedName~Engine.Tests.DialogueTests. --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0050\20261212-01a2697f\us9-fix-Engine --logger trx;LogFileName=us9-fix-Engine.trx`.
- us9-fix-Client — 14/14, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0050/20261212-01a2697f/build/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0050Us0009|FullyQualifiedName~DemoEp0043Us0002Tk0002Tests|FullyQualifiedName~DemoEp0043Us0004Tk0001Tests|FullyQualifiedName~DemoEp0043Us0004Tk0003Tests.InterrogationUsesBothLocales|FullyQualifiedName~DemoEp0043Us0005Tk0002Tests|FullyQualifiedName~DemoEp0039Us0001Tk0002Tests|FullyQualifiedName~DemoEp0039Us0002Tk0002Tests|FullyQualifiedName~DemoEp0039Us0003Tk0002Tests|FullyQualifiedName~DemoEp0039Us0004Tk0002Tests|FullyQualifiedName~DemoEp0039Us0005Tk0002Tests --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0050\20261212-01a2697f\us9-fix-Client --logger trx;LogFileName=us9-fix-Client.trx`.

### EP-0050-US-0007

AC-01…03. Проверены восемь фактических сценариев и наборы явных импортов. Стыковка, оплата и отказы, восстановление радиосводки, очередь диалогов и старые слоты покрыты. Самопроверка от 63da1d66 — общие файлы перемещены без изменения байтов, _Shared не имеет старта. Engine.Tests собран после TK-0001, последующие изменения касаются только данных и Client.Tests. Данные читаются из текущего checkout.

Проверено на `6f29284d24327a09812ae05cbe6dfb8694c4561d` в Debug. Игра NOT RUN, оператор. Команды и TRX сохранены в каталогах прогонов.

- us7-Engine — 31/31, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0050/20261212-01a2697f/build/bin/DeepSpaceSaga.Engine.Tests/debug/DeepSpaceSaga.Engine.Tests.dll --filter FullyQualifiedName~Ep0050Us0009|FullyQualifiedName~Engine.Tests.DialogueTests.|FullyQualifiedName~Ep0050Us0007|FullyQualifiedName~DemoEp0035Us0010Tk0003Tests|FullyQualifiedName~Ep0050Us0005|FullyQualifiedName~SaveMigration20Tests.MigratedSave19WithStationDialogue|FullyQualifiedName~Ep0050Us0001|FullyQualifiedName~SaveFixturesTests.HistoricalWriterFixtures --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0050\20261212-01a2697f\us7-Engine --logger trx;LogFileName=us7-Engine.trx`.
- us7-Client — 17/17, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0050/20261212-01a2697f/build/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0050Us0009|FullyQualifiedName~DemoEp0043Us0002Tk0002Tests|FullyQualifiedName~DemoEp0043Us0004Tk0001Tests|FullyQualifiedName~DemoEp0043Us0004Tk0003Tests.InterrogationUsesBothLocales|FullyQualifiedName~DemoEp0043Us0005Tk0002Tests|FullyQualifiedName~DemoEp0039Us0001Tk0002Tests|FullyQualifiedName~DemoEp0039Us0002Tk0002Tests|FullyQualifiedName~DemoEp0039Us0003Tk0002Tests|FullyQualifiedName~DemoEp0039Us0004Tk0002Tests|FullyQualifiedName~DemoEp0039Us0005Tk0002Tests|FullyQualifiedName~Ep0050Us0007|FullyQualifiedName~Ep0050Us0001 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0050\20261212-01a2697f\us7-Client --logger trx;LogFileName=us7-Client.trx`.

### EP-0050-US-0008

AC-01…03, включая отложенное подтверждение US-0009 AC-03 и копирование из US-0001. Сравнение с 9a5fba89 до удаления исходников сохранило девять приватных диалогов и две цепочки. В совокупности 11 и 3 с общими импортами, включая ссылку encounters. Прогон clean8 без глобальных каталогов, затем повтор в выходе тестов с одними Demo и _Shared. Самопроверка от 1d49873e — переходное чтение удалено, сохранены прежние ID, порядок, условия и действия.

Проверено на `7cd4ffeb2823681ec70c6093e36ff900ba7e240c` в Debug. Игра NOT RUN, оператор. Команды и TRX сохранены в каталогах прогонов.

- us8-Engine — 35/35, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0050/20261212-01a2697f/build/bin/DeepSpaceSaga.Engine.Tests/debug/DeepSpaceSaga.Engine.Tests.dll --filter FullyQualifiedName~Ep0050Us0009|FullyQualifiedName~Engine.Tests.DialogueTests.|FullyQualifiedName~Ep0050Us0007|FullyQualifiedName~DemoEp0035Us0010Tk0003Tests|FullyQualifiedName~Ep0050Us0005|FullyQualifiedName~SaveMigration20Tests.MigratedSave19WithStationDialogue|FullyQualifiedName~Ep0050Us0001|FullyQualifiedName~SaveFixturesTests.HistoricalWriterFixtures|FullyQualifiedName~Ep0050Us0006 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0050\20261212-01a2697f\us8-Engine --logger trx;LogFileName=us8-Engine.trx`.
- us8-Client — 22/22, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0050/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0050Us0009|FullyQualifiedName~DemoEp0043Us0002Tk0002Tests|FullyQualifiedName~DemoEp0043Us0004Tk0001Tests|FullyQualifiedName~DemoEp0043Us0004Tk0003Tests.InterrogationUsesBothLocales|FullyQualifiedName~DemoEp0043Us0005Tk0002Tests|FullyQualifiedName~DemoEp0039Us0001Tk0002Tests|FullyQualifiedName~DemoEp0039Us0002Tk0002Tests|FullyQualifiedName~DemoEp0039Us0003Tk0002Tests|FullyQualifiedName~DemoEp0039Us0004Tk0002Tests|FullyQualifiedName~DemoEp0039Us0005Tk0002Tests|FullyQualifiedName~Ep0050Us0007|FullyQualifiedName~Ep0050Us0001|FullyQualifiedName~Ep0050Us0008 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0050\20261212-01a2697f\us8-Client --logger trx;LogFileName=us8-Client.trx`.
- us8-alone — 5/5, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0050/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0050Us0008 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0050\20261212-01a2697f\us8-alone --logger trx;LogFileName=us8-alone.trx`.

### EP-0050-US-0002

AC-01 — данные двух миров, смена next и отключение freight при сохранении bounty. AC-02 — DemoEp0043, DemoEp0039 и VerifyOldStory покрывают капсулу, победу, допрос со слотом обоих форматов, невозможность покупки, реальную заправку, оба заказа и решения двух вызовов, победу и утрату носителя. AC-03 — DockCommandTests, DialogueTests и DemoEp0035 проверяют синхронизацию, оплату и защиту контакта. Сверены имена, изменения 38e6b14e..5d106cf1, границы графа, восстановление без повторных эффектов. На b21ebb77 Debug us2-Engine 83/87 (4 ошибки фикстур), us2-Client 23/23. После TK-0006 b2acf495 us2b-Engine 87/87 и us2b-Client 23/23. Пропусков нет, команды и TRX всех попыток в D:/DeepSpaceSaga/artifacts/validation/ep-0050/20261212-01a2697f/<имя прогона>/. Ревью выявило подмену позиции в известном графе, TK-0007 добавил отказ и повторную проверку.

Проверено на `5d106cf1446dd5dd01135189c07406311e893bf9` в Debug. Игра NOT RUN, оператор. Команды и TRX сохранены в каталогах прогонов.

- us2c-Engine — 87/87, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0050/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Engine.Tests/debug/DeepSpaceSaga.Engine.Tests.dll --filter FullyQualifiedName~Ep0050Us0009|FullyQualifiedName~Engine.Tests.DialogueTests.|FullyQualifiedName~Ep0050Us0007|FullyQualifiedName~DemoEp0035Us0010Tk0003Tests|FullyQualifiedName~Ep0050Us0005|FullyQualifiedName~SaveMigration20Tests.MigratedSave19WithStationDialogue|FullyQualifiedName~Ep0050Us0001|FullyQualifiedName~SaveFixturesTests.HistoricalWriterFixtures|FullyQualifiedName~Ep0050Us0006|FullyQualifiedName~Ep0050Us0002|FullyQualifiedName~DemoEp0043|FullyQualifiedName~DemoEp0039|FullyQualifiedName~Engine.Tests.DockCommandTests. --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0050\20261212-01a2697f\us2c-Engine --logger trx;LogFileName=us2c-Engine.trx`.
- us2c-Client — 23/23, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0050/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0050Us0009|FullyQualifiedName~DemoEp0043Us0002Tk0002Tests|FullyQualifiedName~DemoEp0043Us0004Tk0001Tests|FullyQualifiedName~DemoEp0043Us0004Tk0003Tests.InterrogationUsesBothLocales|FullyQualifiedName~DemoEp0043Us0005Tk0002Tests|FullyQualifiedName~DemoEp0039Us0001Tk0002Tests|FullyQualifiedName~DemoEp0039Us0002Tk0002Tests|FullyQualifiedName~DemoEp0039Us0003Tk0002Tests|FullyQualifiedName~DemoEp0039Us0004Tk0002Tests|FullyQualifiedName~DemoEp0039Us0005Tk0002Tests|FullyQualifiedName~Ep0050Us0007|FullyQualifiedName~Ep0050Us0001|FullyQualifiedName~Ep0050Us0008|FullyQualifiedName~Ep0050Us0002 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0050\20261212-01a2697f\us2c-Client --logger trx;LogFileName=us2c-Client.trx`.

### EP-0050-US-0003

AC-01 — две реплики и указатель меняют язык и владельца A → B → A. AC-02 — четыре роли, общий W10 и независимые x.png, освобождение буферов, регрессии DialogueScreenTests и EP-0043 без окна. AC-03 — отказ при несовместимых подстановках, пропуске, выходе за каталог и повреждении картинки до замены. Сверены имена проверок, граница Contracts, новая игра, продолжение и освобождение ресурсов по diff от 4069df14. На aba60f83 Debug us3-Engine 88/88, us3-Client 103/106 (три вызова проверки слота без isSave, пропусков нет, D:/DeepSpaceSaga/artifacts/validation/ep-0050/20261212-01a2697f/us3-Client и us3-Engine). После TK-0006 повторены оба набора.

Проверено на `3558377a528206ea3af4110d6e3b68c1393a2e66` в Debug. Игра NOT RUN, оператор. Команды и TRX сохранены в каталогах прогонов.

- us3b-Engine — 88/88, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0050/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Engine.Tests/debug/DeepSpaceSaga.Engine.Tests.dll --filter FullyQualifiedName~Ep0050Us0009|FullyQualifiedName~Engine.Tests.DialogueTests.|FullyQualifiedName~Ep0050Us0007|FullyQualifiedName~DemoEp0035Us0010Tk0003Tests|FullyQualifiedName~Ep0050Us0005|FullyQualifiedName~SaveMigration20Tests.MigratedSave19WithStationDialogue|FullyQualifiedName~Ep0050Us0001|FullyQualifiedName~SaveFixturesTests.HistoricalWriterFixtures|FullyQualifiedName~Ep0050Us0006|FullyQualifiedName~Ep0050Us0002|FullyQualifiedName~DemoEp0043|FullyQualifiedName~DemoEp0039|FullyQualifiedName~Engine.Tests.DockCommandTests.|FullyQualifiedName~Ep0050Us0003 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0050\20261212-01a2697f\us3b-Engine --logger trx;LogFileName=us3b-Engine.trx`.
- us3b-Client — 106/106, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0050/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0050Us0009|FullyQualifiedName~DemoEp0043Us0002Tk0002Tests|FullyQualifiedName~DemoEp0043Us0004Tk0001Tests|FullyQualifiedName~DemoEp0043Us0004Tk0003Tests.InterrogationUsesBothLocales|FullyQualifiedName~DemoEp0043Us0005Tk0002Tests|FullyQualifiedName~DemoEp0039Us0001Tk0002Tests|FullyQualifiedName~DemoEp0039Us0002Tk0002Tests|FullyQualifiedName~DemoEp0039Us0003Tk0002Tests|FullyQualifiedName~DemoEp0039Us0004Tk0002Tests|FullyQualifiedName~DemoEp0039Us0005Tk0002Tests|FullyQualifiedName~Ep0050Us0007|FullyQualifiedName~Ep0050Us0001|FullyQualifiedName~Ep0050Us0008|FullyQualifiedName~Ep0050Us0002|FullyQualifiedName~Ep0050Us0003|FullyQualifiedName~DemoEp0043|FullyQualifiedName~DemoEp0039|FullyQualifiedName~DemoEp0040Us0003Tk0001Tests|FullyQualifiedName~Client.Tests.DialogueScreenTests.|FullyQualifiedName~Client.Tests.LocalizationTests. --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0050\20261212-01a2697f\us3b-Client --logger trx;LogFileName=us3b-Client.trx`.

### EP-0050-US-0004

AC-01/02/03 — для каждого режима проверены содержимое сборки и старый профиль, смена локалей, распаковка портрета, совпадение хешей со статикой publish, реальная сессия с двумя восстановлениями и переходом scanner → captain. В dev также PlayerShipOnly между сохранением и загрузкой. Удаление opening.json во временной установке выявлено. Регрессия EP-0041 проверяет запасной слот. Проверены имена тестов и diff от cb191817, без вызова RunPackage или игры. Выходы dev4 и pub4 созданы через dotnet build tests/DeepSpaceSaga.Client.Tests и dotnet publish src/DeepSpaceSaga.Client -c Debug с DssPublicDemo=false/true. В Performance задан DSS_CLIENT_OUTPUT на bin/DeepSpaceSaga.Client/debug соответствующей сборки, DSS_PACKAGE_PUBLISH на соседний каталог с суффиксом -publish, DSS_PACKAGE_PUBLIC 0/1. Код клиента с dd25403a неизменён.

Проверено на `91796b203d9dbe994df907794557118a130e67d8` в Debug. Игра NOT RUN, оператор. Команды и TRX сохранены в каталогах прогонов.

- us4-dev-Client — 11/11, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0050/20261212-01a2697f/dev4/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0050Us0004|FullyQualifiedName~Ep0050Us0001Tk0004|FullyQualifiedName~Ep0050Us0003|FullyQualifiedName~Ep0050Us0008 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0050\20261212-01a2697f\us4-dev-Client --logger trx;LogFileName=us4-dev-Client.trx`.
- us4-dev-Performance — 3/3, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0050/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Performance.Tests/debug/DeepSpaceSaga.Performance.Tests.dll --filter FullyQualifiedName~Ep0050Us0004|FullyQualifiedName~DemoEp0041Us0003Tk0002Tests --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0050\20261212-01a2697f\us4-dev-Performance --logger trx;LogFileName=us4-dev-Performance.trx`.
- us4-public-Client — 11/11, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0050/20261212-01a2697f/pub4/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0050Us0004|FullyQualifiedName~Ep0050Us0001Tk0004|FullyQualifiedName~Ep0050Us0003|FullyQualifiedName~Ep0050Us0008 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0050\20261212-01a2697f\us4-public-Client --logger trx;LogFileName=us4-public-Client.trx`.
- us4-public-Performance — 3/3, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0050/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Performance.Tests/debug/DeepSpaceSaga.Performance.Tests.dll --filter FullyQualifiedName~Ep0050Us0004|FullyQualifiedName~DemoEp0041Us0003Tk0002Tests --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0050\20261212-01a2697f\us4-public-Performance --logger trx;LogFileName=us4-public-Performance.trx`.

### EP-0050-US-0010

AC-01–03. Проверены действующие документы, JSON и ссылки, diff, порядок, числа, критические зависимости, хеши и свидетельства Graphify. Десять историй и 44 отдельных коммита тикетов, циклов нет. Сверка на `ce9f211bc1c7cd13eecaccad291db4c40612ffd9`. Только Markdown, программные тесты неприменимы. Окно NOT RUN, оператор.

### EP-0050-US-0006

После независимого ревью проверен реальный переход settlement → results в Demo. Квитанция battleResolved одна, восстановление её не дублирует. Проверены все прежние случаи графа, Save/Load и экрана.

Проверено на `944e92c0b3387530238d10e96d91df6704764668` в Debug. Игра NOT RUN, оператор. Команды и TRX сохранены в каталогах прогонов.

- review6-Client — 106/106, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0050/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0050Us0009|FullyQualifiedName~DemoEp0043Us0002Tk0002Tests|FullyQualifiedName~DemoEp0043Us0004Tk0001Tests|FullyQualifiedName~DemoEp0043Us0004Tk0003Tests.InterrogationUsesBothLocales|FullyQualifiedName~DemoEp0043Us0005Tk0002Tests|FullyQualifiedName~DemoEp0039Us0001Tk0002Tests|FullyQualifiedName~DemoEp0039Us0002Tk0002Tests|FullyQualifiedName~DemoEp0039Us0003Tk0002Tests|FullyQualifiedName~DemoEp0039Us0004Tk0002Tests|FullyQualifiedName~DemoEp0039Us0005Tk0002Tests|FullyQualifiedName~Ep0050Us0007|FullyQualifiedName~Ep0050Us0001|FullyQualifiedName~Ep0050Us0008|FullyQualifiedName~Ep0050Us0002|FullyQualifiedName~Ep0050Us0003|FullyQualifiedName~DemoEp0043|FullyQualifiedName~DemoEp0039|FullyQualifiedName~DemoEp0040Us0003Tk0001Tests|FullyQualifiedName~Client.Tests.DialogueScreenTests.|FullyQualifiedName~Client.Tests.LocalizationTests. --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0050\20261212-01a2697f\review6-Client --logger trx;LogFileName=review6-Client.trx`.
- review6-Engine — 89/89, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0050/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Engine.Tests/debug/DeepSpaceSaga.Engine.Tests.dll --filter FullyQualifiedName~Ep0050Us0009|FullyQualifiedName~Engine.Tests.DialogueTests.|FullyQualifiedName~Ep0050Us0007|FullyQualifiedName~DemoEp0035Us0010Tk0003Tests|FullyQualifiedName~Ep0050Us0005|FullyQualifiedName~SaveMigration20Tests.MigratedSave19WithStationDialogue|FullyQualifiedName~Ep0050Us0001|FullyQualifiedName~SaveFixturesTests.HistoricalWriterFixtures|FullyQualifiedName~Ep0050Us0006|FullyQualifiedName~Ep0050Us0002|FullyQualifiedName~DemoEp0043|FullyQualifiedName~DemoEp0039|FullyQualifiedName~Engine.Tests.DockCommandTests.|FullyQualifiedName~Ep0050Us0003 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0050\20261212-01a2697f\review6-Engine --logger trx;LogFileName=review6-Engine.trx`.

| Изменение | SHA, подтверждённый на origin |
|---|---|
| EP-0050 Board | `3bf9876193aafac9a25621cdc9bb22525167bfec` |
| EP-0050-US-0001-TK-0001 Validate scenario manifests and scoped definitions | `417d068ae5cba31d2eb82e6b8cf9a10f90beda67` |
| EP-0050-US-0001-TK-0002 Resolve selected package before creating the registry | `11f58a43379fa00142cf488482a38a7b47e0cbf2` |
| EP-0050-US-0001-TK-0003 Exercise isolated transitions through local sessions | `6565d23f6f9a4054bedc46021861ffe41852899a` |
| EP-0050-US-0001-TK-0004 Copy package resources by build profile | `8864bf2e730c2f98672b4254593230866b6e4baf` |
| EP-0050-US-0001 Record story checks and review | `3c2b2f0a06c90c3fb1c3cc0fa1827e43235d963f` |
| EP-0050-US-0005-TK-0001 Expose accepted scenario identity without private paths | `f8c32c5a77b0ee5ebba303bd1c99cd2b4583f441` |
| EP-0050-US-0005-TK-0002 Persist package identity and validated event receipts | `8da7ba16a674c6ae999fabd674d790d712fe021a` |
| EP-0050-US-0005-TK-0003 Resolve saved owner before constructing the world | `e72eaa22978a511e72594a041e8af7eafb9a5046` |
| EP-0050-US-0005-TK-0004 Check Continue against incompatible package versions | `070491046c5b0b56568b6fd10b9de754c5785cb2` |
| EP-0050-US-0005-TK-0005 Restore exact pre-service market profiles without free stock | `89ff7b050881f443f7d3f7f7f986ba2c599afbdd` |
| EP-0050-US-0005-TK-0006 Migrate historical stock observations without revealing current inventory | `d8167d7910165e9a3f9450872d639c1d509ee55f` |
| EP-0050-US-0005-TK-0007 Keep non-campaign income absent across reloads | `27f0f657653d374713f347fd4e1509aedc64b53b` |
| EP-0050-US-0005 Record story checks and review | `ae361c298a58fda25cc3fb3042c1145f7d90961a` |
| EP-0050-US-0006-TK-0001 Validate declared story graph and automatic transitions | `d796da7e1460467a8f19c17275d418a7d21a19e4` |
| EP-0050-US-0006-TK-0002 Stage story effects before committing the cursor | `d65e93b626d94721c45975870f651eb2747733f6` |
| EP-0050-US-0006-TK-0003 Drive registered story events through sessions and paused ticks | `e83335e9dbce963e3843267ce377774ca243b551` |
| EP-0050-US-0006 Record story checks and review | `1eb2729a2e9e2cc64610f9054acfafcf5847c062` |
| EP-0050-US-0009-TK-0001 Resolve docking fixture by dialogue ID | `a885eec428c9820d2bd573598ef2d587bd76c129` |
| EP-0050-US-0009-TK-0002 Select prologue fixtures by owner and stable ID | `5045ca21ba0b7ad3489300071bd5cad155890aaf` |
| EP-0050-US-0009-TK-0003 Bind campaign job tests to dialogue and quest identities | `fbad53c9ded0b82ae20f5aca588436933dc60cba` |
| EP-0050-US-0009-TK-0004 Verify radio and ending scenes independently of file layout | `7fa6728da1f4187d4652ce54f037cb9b47d69fc0` |
| EP-0050-US-0009-TK-0005 Normalize the resolved docking fixture path | `b1bb1ba24ae3481a1e81a604e7b44d0a4e39305e` |
| EP-0050-US-0009 Record story checks and review | `63da1d669506b27c1bbc0541da1876f2cc3bbd46` |
| EP-0050-US-0007-TK-0001 Constrain explicit shared imports and legacy docking scope | `12624f4048a6ee54623f3a8fa60d3a03abe54842` |
| EP-0050-US-0007-TK-0002 Move shared docking dialogue and arrival quest intact | `2302e1f1ddd75a55cbd82ae902d1f58e3cb30475` |
| EP-0050-US-0007-TK-0003 Declare shared content for all eight installed scenarios | `6f29284d24327a09812ae05cbe6dfb8694c4561d` |
| EP-0050-US-0007 Record story checks and review | `1d49873eb64ca9a9543862470ec20f83dbb805c1` |
| EP-0050-US-0008-TK-0001 Move Demo Intro definitions into the package | `b5830fddd9ebfaf6001b3939f63aa30935fb30b1` |
| EP-0050-US-0008-TK-0002 Move Demo Jobs definitions into the package | `aa84bd123000747df884264b349d36f0c298ce64` |
| EP-0050-US-0008-TK-0003 Move Demo Radio definitions into the package | `f85b0d16dbcf9974dd6588540b8b6adb896fb3ce` |
| EP-0050-US-0008-TK-0004 Move Demo Quests definitions into the package | `6c7d2b6b7f560e774ab36ea0939c3e6d55fde905` |
| EP-0050-US-0008-TK-0005 Activate complete Demo package without global story directories | `7cd4ffeb2823681ec70c6093e36ff900ba7e240c` |
| EP-0050-US-0008 Record story checks and review | `38e6b14e929409c3b748ed729f78d32202bba4e8` |
| EP-0050-US-0002-TK-0001 Bind opening decisions and recovery to story actions | `412154aa3d7a82f14f7faf55d798100c067e6635` |
| EP-0050-US-0002-TK-0002 Drive campaign briefing objectives and radio from package bindings | `2f77fee2773a0d51ffb143bffa2ef2da230a9b76` |
| EP-0050-US-0002-TK-0003 Resolve docking contact and finale through validated world events | `f1ea88ab6e4fc030b371b78de3198a8f853c0a2b` |
| EP-0050-US-0002-TK-0004 Activate Demo opening and campaign graph | `a483437834c5d03e44725320690fe26ca4805a76` |
| EP-0050-US-0002-TK-0005 Exercise Demo save recovery rejection and replay | `b21ebb7715b0062908afbcb5ee64f42b38266be2` |
| EP-0050-US-0002-TK-0006 Resolve Demo fixture from repository and finish alternate scene | `b2acf4959091794d3aaee0799440bd13c9bc1102` |
| EP-0050-US-0002-TK-0007 Reject mismatched opening cursor and participant before load | `5d106cf1446dd5dd01135189c07406311e893bf9` |
| EP-0050-US-0002 Record story checks and review | `4069df142e360a9853ae27de033a90e283b4f553` |
| EP-0050-US-0003-TK-0001 Separate private Demo translations from common UI | `87d8ae0b1f23edac4aac52854865fb8b3f90be64` |
| EP-0050-US-0003-TK-0002 Declare Demo languages and reusable storyboard frames | `1e61e9c7d2bec835196794381d8351b64e838b87` |
| EP-0050-US-0003-TK-0003 Validate locale pairs dialogue keys and packed image references | `c22374f159fd3e0e790ef4d25d38d202f3f9ce07` |
| EP-0050-US-0003-TK-0004 Stage scenario artwork and translations before session adoption | `b49219a92e26c4b98d98a5d05be3ea2f8ea13571` |
| EP-0050-US-0003-TK-0005 Use accepted world for storyboard dialogue and guidance captions | `aba60f838eae2ee2a84a9b16f5269f446feb9d1c` |
| EP-0050-US-0003-TK-0006 Read continuation checkpoints with strict save validation | `3558377a528206ea3af4110d6e3b68c1393a2e66` |
| EP-0050-US-0003 Record story checks and review | `cb191817b33cbee921c36b7a2f17fe94ec990d9a` |
| EP-0050-US-0004-TK-0001 Separate installation settings and public scenario content | `dd25403a82d2486e2064a0ed75e98141470aaf0c` |
| EP-0050-US-0004-TK-0002 Check installed package dependencies and replay through local sessions | `91796b203d9dbe994df907794557118a130e67d8` |
| EP-0050-US-0004 Record story checks and review | `a7b375e0b9ddff7de710f35328e7290f82749804` |
| EP-0050-US-0010-TK-0001 Document package authoring recovery and installation checks | `1704d86ee9fec4a02c79bb978b29d2bfdc8df8d8` |
| EP-0050-US-0010-TK-0002 Synchronize requirements Board and graph evidence | `ce9f211bc1c7cd13eecaccad291db4c40612ffd9` |
| EP-0050-US-0010 Verify documentation and publication coverage | `fd5f86d0f2c7059ba32ac691143ffb027cb59603` |
| EP-0050-US-0006-TK-0004 Dispatch battle resolution from actual frozen results | `944e92c0b3387530238d10e96d91df6704764668` |
| EP-0050-US-0006 Record story checks and review | `fbf4da41ca06c40203afd70b054d55d63f4f9187` |
