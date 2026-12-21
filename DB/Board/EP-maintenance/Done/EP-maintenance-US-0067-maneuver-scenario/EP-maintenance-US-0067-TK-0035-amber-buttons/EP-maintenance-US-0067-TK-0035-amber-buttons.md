---
ticket: EP-maintenance-US-0067-TK-0035
story: EP-maintenance-US-0067
epic: EP-maintenance
stage: done
layer: Client
depends_on: [EP-maintenance-US-0067-TK-0029]
files_touched: 9
---

# Квадратные кнопки «Янтарь»

[История](../EP-maintenance-US-0067-maneuver-scenario.md) · [Панель](../EP-maintenance-US-0067-TK-0029-navigation-dashboard/EP-maintenance-US-0067-TK-0029-navigation-dashboard.md) · [Навигация](../../../../EP-0055-navigation-commands/Documentation.md)

На нижней панели и в блоках автопилота и ручного управления использовать выбранные квадратные кнопки «Янтарь». Сохранить ApproachTo 08, для перехвата свести острия двух прямых стрелок под 90°. Визуальная кнопка и область нажатия совпадают. Сохранить подсказки, команды, шкалы, анимацию прогноза и размеры панели.

## Code context

| Файлы | Изменение |
|---|---|
| src/DeepSpaceSaga.Client/Skins/tabletop/assets/ui/navigation-amber.png | Атлас из квадратных кнопок |
| src/DeepSpaceSaga.Client/UI/Screens/GameSession/Controls/NavigationButtons.cs и CommandsPanel.cs | Состояния кнопок, боковые блоки |
| GameSessionScreen.NavigationDashboard.cs, GameSessionScreen.NavigationSpeed.cs, GameSessionScreen.NavigationCourse.cs и GameSessionScreen.cs в UI/Screens/GameSession | Раскладка, вывод и сброс нажатия |
| tests/DeepSpaceSaga.Client.Tests/NavigationDashboardTests.cs и CommandsPanelSkeletonTests.cs | Геометрия кнопок, состояния и отрисовка |

## Приёмка

Проверить расположение при нескольких масштабах, подсказки, одиночную отправку приказов, работу регуляторов и показ кнопок на кадре Skia. Физику и управление полётом не менять.

## Результат

В атласе 19 значков по 5 состояний. Внизу 12 кнопок 42×42, в группах слева кнопки 48×48 до масштабирования. Геометрия отрисовки и кликов общая. Перехват обозначен прямой жёлтой стрелкой вверх и серой вправо. Физика и правила команд сохранены.

Проверки NavigationDashboardTests и CommandsPanelSkeletonTests охватывают квадратные области нажатия, интервалы, состояния и подсказки. Проверены разрешения 1280×720, 1920×1080 и 2560×1440, в том числе масштаб 1,5 при 1280×720. В целевом прогоне прошёл 211 тест из 211. В расширенном прошли 373 из 375. Ошибки создания мира и доступности Dock из PoiMapSelectionTests повторились с библиотеками от 17 декабря. Игровое окно не запускалось.

[Команды и результаты](D:/DeepSpaceSaga/artifacts/validation/amber-navigation/20261218-1122/checks.md) · [Панель Skia](D:/DeepSpaceSaga/artifacts/validation/amber-navigation/20261218-1122/Panel.png) · [Карта](D:/DeepSpaceSaga/artifacts/validation/amber-navigation/20261218-1122/Map.png)
