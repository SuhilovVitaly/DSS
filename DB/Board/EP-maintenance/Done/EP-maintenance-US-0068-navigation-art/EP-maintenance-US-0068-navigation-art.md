---
story: EP-maintenance-US-0068
epic: EP-maintenance
stage: done
---

# Корабли и астероиды в карточках навигации

[Эпик](../../Documentation.md)

Игрок видит каменные и ледяные астероиды в стиле выбранной серии кораблей. Корабли 01, 02, 03, 05, 07, 08, 09, 10 доступны в ресурсах клиента. Сохраняем прежние имена астероидов из SimulationEngine.RegularAsteroidImages и IceAsteroidImages, выбор цели и назначение кораблей. Клиент копирует PNG из Images при сборке и публикации.
- [Корабли 01, 02, 03, 05](EP-maintenance-US-0068-TK-0001-raiders/EP-maintenance-US-0068-TK-0001-raiders.md)
- [Корабли 07–10](EP-maintenance-US-0068-TK-0002-raiders/EP-maintenance-US-0068-TK-0002-raiders.md)
- [Каменные астероиды 1–4](EP-maintenance-US-0068-TK-0003-rock/EP-maintenance-US-0068-TK-0003-rock.md)
- [Каменные астероиды 5–8](EP-maintenance-US-0068-TK-0004-rock/EP-maintenance-US-0068-TK-0004-rock.md)
- [Каменные астероиды 9–12](EP-maintenance-US-0068-TK-0005-rock/EP-maintenance-US-0068-TK-0005-rock.md)
- [Ледяные астероиды 1–5](EP-maintenance-US-0068-TK-0006-ice/EP-maintenance-US-0068-TK-0006-ice.md)

## Проверка

Добавлено 8 кораблей серии Pirate-Ships-Realistic и заменены все 17 изображений по прежним путям двух пулов. Никому не назначали новые корабли. Сверены 25 SHA-256 в изолированной сборке Release. Размеры, прозрачность и поля проверены для всех файлов. Картинки астероидов просмотрены на тёмном и светлом фоне при ширине 73 px и в [сравнении](D:/DeepSpaceSaga/DSS-Images/GameAssets/Asteroids-Realistic/Comparison.png) при 200 × 150. Превью навигации собраны из макета, ручной запуск не выполнялся.

Прошли [11 проверок движка](D:/DeepSpaceSaga/artifacts/validation/dss-game-assets/asteroids-1797588208277/Engine.trx) и [54 проверки клиента](D:/DeepSpaceSaga/artifacts/validation/dss-game-assets/asteroids-1797588208277/Client.trx). В тестах клиента существующая диагностика xUnit2031 в Ep0055Us0016Tk0003Tests.cs:60 оставлена предупреждением для этого запуска. git diff --check прошёл.

    dotnet test tests/DeepSpaceSaga.Engine.Tests -c Release --artifacts-path "D:/DeepSpaceSaga/artifacts/validation/dss-game-assets/asteroids-1797588208277/build" -m:1 -nr:false -p:NuGetAudit=false  --filter 'FullyQualifiedName~ObjectImageResolutionTests|FullyQualifiedName~SnapshotRenderMetadataTests' --results-directory "D:/DeepSpaceSaga/artifacts/validation/dss-game-assets/asteroids-1797588208277" --logger 'trx;LogFileName=Engine.trx'

    dotnet test tests/DeepSpaceSaga.Client.Tests -c Release --artifacts-path "D:/DeepSpaceSaga/artifacts/validation/dss-game-assets/asteroids-1797588208277/build" -m:1 -nr:false -p:NuGetAudit=false -p:WarningsNotAsErrors=xUnit2031 --filter 'FullyQualifiedName~ObjectInfoPanelTests|FullyQualifiedName~NavigationDashboardTests' --results-directory "D:/DeepSpaceSaga/artifacts/validation/dss-game-assets/asteroids-1797588208277" --logger 'trx;LogFileName=Client.trx'
