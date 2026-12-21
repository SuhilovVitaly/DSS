---
ticket: EP-maintenance-US-0067-TK-0036
story: EP-maintenance-US-0067
epic: EP-maintenance
stage: done
layer: Client
depends_on: [EP-maintenance-US-0067-TK-0029]
files_touched: 5
---

# Шаттл игрока в навигации

[История](../EP-maintenance-US-0067-maneuver-scenario.md) · [Панель](../EP-maintenance-US-0067-TK-0029-navigation-dashboard/EP-maintenance-US-0067-TK-0029-navigation-dashboard.md)

Игрок видит в своей карточке навигации выбранный тип 1 «Аврора». Типы 4 «Атлас» и 6 «Скат» доступны как игровые ассеты. Номера обозначают варианты оформления. Сохранить класс корабля, сохранения, изображение цели и маркер траектории.

## Code context

| Файлы | Изменение |
|---|---|
| src/DeepSpaceSaga.Client/Images/CelestialObjects/Spacecraft/shuttle-01-aurora.png, shuttle-04-atlas.png, shuttle-06-manta.png | Выбранные прозрачные PNG 292 × 292 |
| src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.NavigationDashboard.cs | В DrawDashboard использовать тип 1 только для карточки игрока. При отсутствии ресурса сохранить обычный выбор картинки. |
| tests/DeepSpaceSaga.Client.Tests/NavigationDashboardTests.cs | Проверить отрисовку шаттла в карточке игрока |

## Приёмка

Сверить три PNG с выбранными исходниками в выходном каталоге клиента. Запустить NavigationDashboardTests и проверить кадр Skia с разными изображениями игрока и цели.

## Проверка

Тип 1 выровнен по целым пикселям при масштабе 1. На [кадре Skia](D:/DeepSpaceSaga/artifacts/validation/player-shuttle/1797586397687/Panel.png) видны «Аврора» и отдельный корабль цели. SHA-256 трёх PNG в сборке совпадают с исходниками. Игру вручную не запускали.

[Прошли 10 тестов](D:/DeepSpaceSaga/artifacts/validation/player-shuttle/1797586397687/Dashboard.trx), включая PlayerCardShowsAuroraAndContactKeepsItsOwnImage. Для этого запуска существующее замечание xUnit2031 в Ep0055Us0016Tk0003Tests.cs:60 оставлено предупреждением. Обычная сборка тестов останавливается на нём. git diff --check прошёл.

    dotnet test tests/DeepSpaceSaga.Client.Tests -c Release --artifacts-path "D:/DeepSpaceSaga/artifacts/validation/player-shuttle/1797586397687/build" -m:1 -nr:false --no-restore -p:WarningsNotAsErrors=xUnit2031 --filter "FullyQualifiedName~NavigationDashboardTests" --results-directory "D:/DeepSpaceSaga/artifacts/validation/player-shuttle/1797586397687" --logger 'trx;LogFileName=Dashboard.trx'
