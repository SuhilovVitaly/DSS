---
ticket: EP-maintenance-US-0067-TK-0001
story: EP-maintenance-US-0067
stage: done
---

# Вернуть Default_500 в рабочий список сценариев

[История](../EP-maintenance-US-0067-maneuver-scenario.md) · [Выбор сценария](../../../../EP-0048-aurora-system/EP-0048-US-0001-scenario-selection/EP-0048-US-0001-scenario-selection.md) · [Манёвры](../../../../EP-0055-navigation-commands/Documentation.md)

Рабочий каталог и фабрика допускали только две кампании. При выборе полигона открывать обычную карту с кораблём вне дока и 500 астероидами. Проверить доступность полётной команды в локальной сессии. Сохранить старты обеих кампаний, проверку владельца сценария и ограничение публичной версии.

## Проверка

Рабочее меню открывает 500 Asteroids Stress Test напрямую на карте, сохраняя Аврору для новой игры. Проверка `ManeuverScenarioTests.WorkingPickerStartsAnUndockedShipWithFiveHundredOrbitingTargets` подтверждает старт на паузе вне дока, 500 отдельных орбитальных целей и принятый приказ SetSpeed. В публичном пакете доступна только Demo.

Сборки Release и `dotnet publish` для обоих профилей прошли. В `D:/DeepSpaceSaga/artifacts/validation/ep55-maneuvers/1797525816229/` сохранены результаты `dotnet test` без запуска игры. Пройдены Client.trx (47), Engine.trx (1), Packages.trx (1). Проверка `git diff --check` прошла. Ручную приёмку проводит владелец.
