---
epic: EP-maintenance
story: EP-maintenance-US-0104-tactical-guard
ticket: EP-maintenance-US-0104-TK-0001-operations
title: "Восстановить соблюдение правил операций TacticalBattle"
stage: implemented
approval: workflow
layer: motion
test_project: tests/DeepSpaceSaga.Motion.Tests/DeepSpaceSaga.Motion.Tests.csproj
files_touched: 45
depends_on: []
serves: [AC-01, AC-02]
---
# Восстановить соблюдение правил операций TacticalBattle

## Why

На 615f6b4c7 падает ProductionTacticalBattleSourceUsesOnlyApprovedOperations. Из 19 тестов класса проходят 18. Сканер находит 110 запрещённых математических вызовов, 141 деление без явного double и 5 применений HashSet. [Исходный контракт](../../../../EP-0015-tactical-carrier-battle/EP-0015-US-0002-deterministic-core/EP-0015-US-0002-TK-0001-py-math/EP-0015-US-0002-TK-0001-py-math.md).

## Decisions

Пользователь поручил отдельный тикет, коммит и push. Один тест проверяет все три слоя. Область исправления ограничена файлами с диагностикой на исходной версии.

## Assumptions

Проверка охватывает также графический код. Пример применения [в Client](../../../../EP-0015-tactical-carrier-battle/EP-0015-US-0019-bugs/EP-0015-US-0019-TK-0018-fix-ci-operation-guard/EP-0015-US-0019-TK-0018-fix-ci-operation-guard.md).

## Code context

| File | Findings | Allowed change |
|---|---:|---|
| `src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/BattleMapRenderer.cs` | 7 | Выбор границ, double |
| `src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/BattleMapRenderer.Fire.cs` | 5 | Выбор границ, double |
| `src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/BattleMapRenderer.FireTemplates.cs` | 59 | Выбор границ, double |
| `src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/BattleMapRenderer.IdleBob.cs` | 1 | double |
| `src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/BattleMapRenderer.Movement.cs` | 2 | Выбор границ, double |
| `src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/BattleMapRenderer.Plates.cs` | 13 | Выбор границ, double |
| `src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/BattleMapRenderer.Templates.cs` | 5 | double |
| `src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/BattleResultsScreen.cs` | 4 | Выбор границ, double |
| `src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/BattleResultsScreen.Exit.cs` | 2 | Выбор границ |
| `src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/BattleResultsScreen.LootProgress.cs` | 4 | Выбор границ, double |
| `src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/BattleResultsScreen.LootRows.cs` | 2 | Выбор границ |
| `src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/BattleResultsScreen.Sources.cs` | 3 | Выбор границ |
| `src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/CampaignFinaleScreen.cs` | 8 | Выбор границ, double |
| `src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/CapturedEncounterScreen.cs` | 2 | Выбор границ |
| `src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/HoverCard.cs` | 8 | Выбор границ, double |
| `src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/ManeuverEnvelope.cs` | 12 | Выбор границ, double |
| `src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/MovementContacts.cs` | 1 | Упорядоченное множество |
| `src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/PaintedCloudLayer.cs` | 5 | double |
| `src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/PaintedCloudLayer.Gpu.cs` | 3 | Выбор границ, double |
| `src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/PhasePanel.Outcome.cs` | 1 | Выбор границ |
| `src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/PilotCardColumn.cs` | 9 | Выбор границ, double |
| `src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/PilotCardFireBlock.cs` | 5 | Выбор границ, double |
| `src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/PilotCardFireBlock.Slim.cs` | 10 | Выбор границ, double |
| `src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/PilotCardMoveBlock.cs` | 6 | Выбор границ, double |
| `src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/PilotCardSalvoBlock.cs` | 1 | Выбор границ |
| `src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/PilotColumnLayout.cs` | 9 | Выбор границ |
| `src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/PilotPortraitCatalog.cs` | 3 | Выбор границ, double |
| `src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalBattleCamera.cs` | 4 | Выбор границ, double |
| `src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalBattleMetrics.cs` | 1 | double |
| `src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalBattleMinimap.cs` | 9 | Выбор границ, double |
| `src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalBattleScreen.cs` | 3 | Упорядоченное множество, Выбор границ |
| `src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalBattleScreen.Overlay.cs` | 3 | Выбор границ |
| `src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalBattleSkinRenderScope.cs` | 2 | double |
| `src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalFireBlocker.cs` | 4 | Выбор границ, double |
| `src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalSalvoForecast.cs` | 5 | Выбор границ, double |
| `src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalShipSprites.cs` | 14 | Выбор границ, double |
| `src/DeepSpaceSaga.Engine/TacticalBattle/TacticalAnomalyGenerator.cs` | 4 | Выбор границ, double |
| `src/DeepSpaceSaga.Engine/TacticalBattle/TacticalBattleSalvo.cs` | 1 | Выбор границ |
| `src/DeepSpaceSaga.Engine/TacticalBattle/TacticalBattleSession.cs` | 1 | Упорядоченное множество |
| `src/DeepSpaceSaga.Engine/TacticalBattle/TacticalBattleState.cs` | 1 | Упорядоченное множество |
| `src/DeepSpaceSaga.Engine/TacticalBattle/Content/TacticalBattleContentLoader.cs` | 2 | Упорядоченное множество, double |
| `src/DeepSpaceSaga.Motion/TacticalBattle/FireModifiers.cs` | 1 | Выбор границ |
| `src/DeepSpaceSaga.Motion/TacticalBattle/RearDistribution.cs` | 7 | Выбор границ, double |
| `src/DeepSpaceSaga.Motion/TacticalBattle/SalvoDistribution.cs` | 1 | Выбор границ |
| `src/DeepSpaceSaga.Motion/TacticalBattle/TacticalDamageMath.cs` | 3 | Выбор границ |

## Public API after the change

No API change

## Implementation steps

Применить PyMath для выбора границ. Сохранить целочисленные сроки, явно усекать индексы и возвращаться к float на границе отрисовки. Сохранить проверку уникальности и независимое состояние клавиш Shift.

## Out of scope

Изменения в тесте, исключения из сканирования и обновление эталонов.

## Invariants

При равенстве остаётся первый операнд. Порядок событий, выбор целей и число обращений к RNG сохраняются. Идентификаторы сравниваются с StringComparer.Ordinal.

## Tests

Из корня DSS выполнить ForbiddenCallsTests, Motion, проверки TacticalBattle в Client и Engine и регрессию самоуничтожения. Лимит дерева процесса 300000 мс. Каталог прогона `D:/DeepSpaceSaga/artifacts/validation/forbidden-calls/1798612674226`.

## Definition of Done

AC-01 и AC-02 проверены, результаты записаны, подготовленный diff проверен.

## Self-containment check

Все файлы и типы исправлений перечислены в таблице. Сканер остаётся без изменений.

## Проверка

Исходная сборка 615f6b4c7 и сборка с исправлением. Исходники проверяет прежний ForbiddenCallsTests. В производственном коде осталось 0 из 256 нарушений. Для целых сроков использован long.Min, для координат сохранено приведение к float, для индексов сохранено усечение. Множества идентификаторов используют порядковое сравнение, кэш поз сравнивает три компонента.

В каталоге `D:/DeepSpaceSaga/artifacts/validation/forbidden-calls/1798612674226` сохранены результаты.

| Проверка | До | После |
|---|---|---|
| ForbiddenCallsTests | 18/19 в before.trx | 19/19 в motion.trx |
| Motion целиком | — | 1493/1493 в motion.trx |
| Engine, 12 классов TacticalBattle | 239/241 в engine-focus-pre.trx | 239/241 в engine-focus-post.trx |
| DemoEp0036Us0007Tk0002Tests | — | 2/2 в engine-focus-post.trx |
| Client, 25 классов TacticalBattle | 121/136 в client-pre.trx | 121/136 в client-post.trx |

Для сравнения Engine использованы прежние сборки Engine и Motion из исходной сборки Client и один набор тестов. Дополнительные два теста самоуничтожения собраны под обновлённый внутренний тип множества и учитываются только на новой версии. Для 377 общих проверок совпали имена, статусы и сообщения об ошибках. Прежние сбои Engine связаны с контрольной суммой боя и отсутствием player_ship_only. В Client совпали сбои BattleKey, BattleMetrics, HoverCard, MapFire, PilotCardColumn, PilotCardFireBlock, PilotCardSalvoBlock и TabletopColumnLayout. Общие запуски TacticalBattle в Client и Engine достигли лимита 300000 мс. Полный результат для них не заявляется.

Фильтры для повторения из корня DSS через dotnet test соответствующей тестовой сборки с --results-directory в новом каталоге проверки.

- Engine, общая часть `FullyQualifiedName~TacticalBattle.AnomalyGeneratorTests|FullyQualifiedName~TacticalBattle.AnomalySalvoTests|FullyQualifiedName~TacticalBattle.ContentLoaderTests|FullyQualifiedName~TacticalBattle.SalvoTests|FullyQualifiedName~TacticalBattle.FireOrderTests|FullyQualifiedName~TacticalBattle.OutcomeTests|FullyQualifiedName~TacticalBattle.JournalEventsTests|FullyQualifiedName~TacticalBattle.AssemblyTests|FullyQualifiedName~TacticalBattle.InitiativeFireTests|FullyQualifiedName~TacticalBattle.DecoyTests|FullyQualifiedName~TacticalBattle.Ep0052Us0005Tk0004Tests|FullyQualifiedName~TacticalBattle.Ep0052Us0006Tk0002Tests`
- Client `FullyQualifiedName~TacticalBattle.BattleKeyTests|FullyQualifiedName~TacticalBattle.BattleMapRenderTests|FullyQualifiedName~TacticalBattle.BattleMetricsTests|FullyQualifiedName~TacticalBattle.EnemyReachTests|FullyQualifiedName~TacticalBattle.FireForecastTests|FullyQualifiedName~TacticalBattle.HoverCardTests|FullyQualifiedName~TacticalBattle.IdleDroneBobTests|FullyQualifiedName~TacticalBattle.MapFireTests|FullyQualifiedName~TacticalBattle.MapMovementTests|FullyQualifiedName~TacticalBattle.OverlayCameraInteractionTests|FullyQualifiedName~TacticalBattle.PhaseOutcomeTests|FullyQualifiedName~TacticalBattle.PilotCardColumnTests|FullyQualifiedName~TacticalBattle.PilotCardFireBlockTests|FullyQualifiedName~TacticalBattle.PilotCardMoveBlockTests|FullyQualifiedName~TacticalBattle.PilotCardSalvoBlockTests|FullyQualifiedName~TacticalBattle.PilotPortraitCatalogTests|FullyQualifiedName~TacticalBattle.RearExposureTests|FullyQualifiedName~TacticalBattle.TabletopCameraTests|FullyQualifiedName~TacticalBattle.TabletopColumnLayoutTests|FullyQualifiedName~TacticalBattle.TabletopFireTests|FullyQualifiedName~TacticalBattle.TabletopPlateTests|FullyQualifiedName~TacticalBattle.TabletopSpriteTests|FullyQualifiedName~TacticalBattle.TabletopSlimCardTests|FullyQualifiedName~TacticalBattle.TabletopSalvoTests|FullyQualifiedName~TacticalBattle.Ep0052Us0012Tk0004Tests`

Проверка выполнялась без запуска игры. Тикет закрывает сбой ForbiddenCallsTests. Перечисленные независимые падения остаются открытыми.
