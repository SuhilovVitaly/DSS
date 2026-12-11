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

Стартовые пилоты Demo, Tutorial и Default получили W10 в манифестах носителя. Эвелин использует Eleanor Pike в IVORYFLIGHT, Одри — Haruka Senda в ONYXWING, Клэр — Milagros Vidal в IVORYFLIGHT, Рэйчел — Eleanor Pike в OXBLOODAEGIS. Те же назначения используются в каталоге карточек. Область лица масштабируется по размеру PNG, включая старые портреты из сохранений. В Demo обновлён пул портретов для найма пилотов.

Проверены назначения всех четырёх пилотов при старте засады, загрузка PNG в карточках, кадрирование W10 и W4 и приоритет личного портрета. Прошли [33 проверки клиента](D:/DeepSpaceSaga/artifacts/validation/drone-pilot-portraits/1796731299291/portraits.trx).
