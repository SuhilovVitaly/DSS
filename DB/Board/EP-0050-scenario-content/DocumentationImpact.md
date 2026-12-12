# Влияние EP-0050

Сверка от 9a5fba89 до a7b375e0 и текущей правки. Просмотрены README, действующие документы, исходники, контракты, тестовые фикстуры и статические данные. Прежний прототип моддинга оставлен явно архивным. История других эпиков не менялась. Ссылки и JSON-примеры проверены. Индекс и требования синхронизируются в TK-0002.

| Путь | Решение и проверка |
|---|---|
| `DB/Documentation/02-FirstRelease/Mechanics/DemoStory.md` | Сверено с реализацией и ссылками |
| `DB/Documentation/02-FirstRelease/Screens/Dialog.md` | Сверено с реализацией и ссылками |
| `DB/Documentation/04-Engineering/DemoLocalization.md` | Сверено с реализацией и ссылками |
| `DB/Documentation/04-Engineering/DemoStory.md` | Сверено с реализацией и ссылками |
| `DB/Documentation/04-Engineering/Modding.md` | Сверено с реализацией и ссылками |
| `DB/Documentation/04-Engineering/SaveFormat.md` | Сверено с реализацией и ссылками |
| `DB/Documentation/06-Tooling/DemoRelease.md` | Сверено с реализацией и ссылками |
| `src/DeepSpaceSaga.Client/Scenarios/Default/ScenarioContent.json` | Проверено по diff и связанным наборам из Execution.md |
| `src/DeepSpaceSaga.Client/Scenarios/Default_500/ScenarioContent.json` | Проверено по diff и связанным наборам из Execution.md |
| `src/DeepSpaceSaga.Client/Scenarios/Demo/ScenarioContent.json` | Проверено по diff и связанным наборам из Execution.md |
| `src/DeepSpaceSaga.Client/Scenarios/Docked/ScenarioContent.json` | Проверено по diff и связанным наборам из Execution.md |
| `src/DeepSpaceSaga.Client/Scenarios/MarketProfiles/ScenarioContent.json` | Проверено по diff и связанным наборам из Execution.md |
| `src/DeepSpaceSaga.Client/Scenarios/PlayerShipOnly/ScenarioContent.json` | Проверено по diff и связанным наборам из Execution.md |
| `src/DeepSpaceSaga.Client/Scenarios/Tutorial/ScenarioContent.json` | Проверено по diff и связанным наборам из Execution.md |
| `src/DeepSpaceSaga.Client/Scenarios/Undocked/ScenarioContent.json` | Проверено по diff и связанным наборам из Execution.md |
| `src/DeepSpaceSaga.Contracts/ScenarioView.cs` | Проверено по diff и связанным наборам из Execution.md |
| `src/DeepSpaceSaga.Engine/Content/CampaignHooks.cs` | Проверено по diff и связанным наборам из Execution.md |
| `src/DeepSpaceSaga.Engine/Content/DialogueContentLoader.cs` | Проверено по diff и связанным наборам из Execution.md |
| `src/DeepSpaceSaga.Engine/Content/EngineContentLoader.cs` | Проверено по diff и связанным наборам из Execution.md |
| `src/DeepSpaceSaga.Engine/Content/GameDataRegistry.cs` | Проверено по diff и связанным наборам из Execution.md |
| `src/DeepSpaceSaga.Engine/Content/ScenarioContent.cs` | Проверено по diff и связанным наборам из Execution.md |
| `src/DeepSpaceSaga.Engine/Content/ScenarioResources.cs` | Проверено по diff и связанным наборам из Execution.md |
| `src/DeepSpaceSaga.Engine/Content/StoryGraph.cs` | Проверено по diff и связанным наборам из Execution.md |
| `src/DeepSpaceSaga.Engine/Scenario/DemoCampaignData.cs` | Совместимость прежнего формата или независимое поле, изменения не требуются |
| `src/DeepSpaceSaga.Engine/Scenario/ScenarioContext.cs` | Проверено по diff и связанным наборам из Execution.md |
| `src/DeepSpaceSaga.Engine/Scenario/ScenarioData.cs` | Проверено по diff и связанным наборам из Execution.md |
| `src/DeepSpaceSaga.Engine/Scenario/ScenarioLoader.cs` | Проверено по diff и связанным наборам из Execution.md |
| `src/DeepSpaceSaga.Engine/SimulationEngine.DemoCampaign.cs` | Проверено по diff и связанным наборам из Execution.md |
| `src/DeepSpaceSaga.Engine/SimulationEngine.OpeningInvestigation.cs` | Проверено по diff и связанным наборам из Execution.md |
| `src/DeepSpaceSaga.Engine/SimulationEngine.StoryFlow.cs` | Проверено по diff и связанным наборам из Execution.md |
| `src/DeepSpaceSaga.Engine/SimulationEngine.cs` | Проверено по diff и связанным наборам из Execution.md |
| `tests/DeepSpaceSaga.Client.Tests/DemoContentProbe.cs` | Проверено по diff и связанным наборам из Execution.md |
| `tests/DeepSpaceSaga.Client.Tests/DemoEp0043Us0002Tk0004Tests.cs` | Проверено по diff и связанным наборам из Execution.md |
| `tests/DeepSpaceSaga.Client.Tests/Ep0050Us0002Tk0004DemoGraphTests.cs` | Проверено по diff и связанным наборам из Execution.md |
| `tests/DeepSpaceSaga.Client.Tests/Ep0050Us0003Tk0002AssetMapTests.cs` | Проверено по diff и связанным наборам из Execution.md |
| `tests/DeepSpaceSaga.Client.Tests/Ep0050Us0007Tk0003ContactDialogueTests.cs` | Проверено по diff и связанным наборам из Execution.md |
| `tests/DeepSpaceSaga.Client.Tests/Ep0050Us0008Tk0005ActivateDemoTests.cs` | Проверено по diff и связанным наборам из Execution.md |
| `tests/DeepSpaceSaga.Contracts.Tests/Ep0050Us0005Tk0001ScopeViewTests.cs` | Проверено по diff и связанным наборам из Execution.md |
| `tests/DeepSpaceSaga.Engine.Tests/Carrier/Ep0029Us0007Tk0001Tests.cs` | Совместимость прежнего формата или независимое поле, изменения не требуются |
| `tests/DeepSpaceSaga.Engine.Tests/Demo/DemoEp0032Us0007Tk0002Tests.cs` | Совместимость прежнего формата или независимое поле, изменения не требуются |
| `tests/DeepSpaceSaga.Engine.Tests/Demo/DemoEp0039Us0001Tk0003Tests.cs` | Совместимость прежнего формата или независимое поле, изменения не требуются |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0050Us0001Tk0001ManifestTests.cs` | Проверено по diff и связанным наборам из Execution.md |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0050Us0001Tk0002LoadScopeTests.cs` | Проверено по diff и связанным наборам из Execution.md |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0050Us0002Tk0001OpeningHooksTests.cs` | Проверено по diff и связанным наборам из Execution.md |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0050Us0002Tk0002CampaignHooksTests.cs` | Проверено по diff и связанным наборам из Execution.md |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0050Us0002Tk0003WorldHooksTests.cs` | Проверено по diff и связанным наборам из Execution.md |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0050Us0002Tk0005OldStoryTests.cs` | Проверено по diff и связанным наборам из Execution.md |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0050Us0003Tk0003AssetCheckTests.cs` | Проверено по diff и связанным наборам из Execution.md |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0050Us0005Tk0002SaveOwnerTests.cs` | Проверено по diff и связанным наборам из Execution.md |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0050Us0005Tk0003ResolveSaveTests.cs` | Проверено по diff и связанным наборам из Execution.md |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0050Us0005Tk0004ContinueOwnerTests.cs` | Проверено по diff и связанным наборам из Execution.md |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0050Us0006Tk0001FlowSchemaTests.cs` | Проверено по diff и связанным наборам из Execution.md |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0050Us0006Tk0002DispatchTests.cs` | Проверено по diff и связанным наборам из Execution.md |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0050Us0006Tk0003AuthorCheckTests.cs` | Проверено по diff и связанным наборам из Execution.md |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0050Us0007Tk0001SharedImportTests.cs` | Проверено по diff и связанным наборам из Execution.md |
| `tools/DeepSpaceSaga.Performance/ScenarioPackageCheck.cs` | Проверено по diff и связанным наборам из Execution.md |

## Сверка после ревью

Обработку боя и выбор финала сверили с DemoStory, обязательные пары переводов с DemoLocalization, пропуск кандидата при ошибке декодирования с SaveFormat. Во всех трёх документах уточнён действующий контракт. API данных и формат слота сохранились. Ссылки и граф проверены повторно.
