---
ticket: EP-maintenance-US-0034-TK-0002
story: EP-maintenance-US-0034
stage: done
layer: Client
files_touched: 5
---

# Единая область лица в карточках пилотов

Бой, наём и мемориал используют портрет экипажа или PNG из каталога с общей областью кадрирования.

## Code context

- `src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/PilotPortraitCatalog.cs`
- `src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/PilotCardColumn.cs`
- `src/DeepSpaceSaga.Client/UI/Screens/Ship/ShipScreen.Memorial.cs`
- `src/DeepSpaceSaga.Client/UI/Screens/Hire/HireScreen.Recruitment.cs`
- `tests/DeepSpaceSaga.Client.Tests/TacticalBattle/PilotPortraitCatalogTests.cs`

## Проверка

Проверить PNG всех четырёх пилотов и приоритет личного портрета.

Выполнено. Общий прогон четырёх групп тестов клиента: 25/25. Чистая Release-публикация содержит W4/M4; каталог ModularCrew и таблица назначений отсутствуют.
