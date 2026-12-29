# Тактическая карта и маневрирование

A/← и D/→ поворачивают; W/↑ и S/↓ разгоняют и тормозят. Shift задаёт разгон до максимума. [Ручные оси](../../04-Engineering/ManualManeuver.md) и [панель F12 рабочей сборки](../../04-Engineering/DebugTuningPanel.md) принадлежат карте мира. В рабочей сборке F8 открывает [подготовку тактического боя](../Screens/TacticalBattleSetup.md), где [свой набор управления](../Screens/TacticalBattle.md).

Карта рисует принятые объекты, орбиты, trail, selection/hover и локальные слои.
Панорамирование, Follow, масштаб и selection не меняют авторитетный мир.
Колесо над прокручиваемой панелью прокручивает её, а не карту. При перекрытии
маркеров выбор циклически перебирает допустимых кандидатов.
Ctrl+ЛКМ по свободной карте задаёт одиночный пролёт через неподвижную точку. ПКМ открывает меню координат или доступного контакта. Выберите остановку, пролёт, добавление в маршрут либо направление. Для известной цели доступны действия из [панели](CommandPanels.md). Наблюдение за NPC ограничено доступными данными. Настройки масштаба/LOD берутся из Settings.gameSettings.tacticalMap.
Local/Region/Cluster/System определяются охватом короткой стороны при опорной
скорости мира с hysteresis, а не номером preset. +/- и колесо меняют zoom,
End показывает систему, Home возвращает Follow. Station local доступен для
выбранной станции; выбор для осмотра не меняет полёт.
Детали: [дизайн карты](../../03-Design/TacticalMapSpecification.md) и
[NPC-прогноз](../../04-Engineering/NpcObservedTrajectories.md).

Источники: [Settings.json](../../../../src/DeepSpaceSaga.Client/Settings.json), [GameSessionScreen.MapView.cs](../../../../src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.MapView.cs).
