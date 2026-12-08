---
ticket: EP-maintenance-US-0034-TK-0003
story: EP-maintenance-US-0034
stage: done
layer: Client
files_touched: 3
---

# Портрет выбранного пленного

До и после ареста виден исходный PNG персонажа. Отсутствующий или недопустимый путь даёт пустую карточку.

## Code context

- `src/DeepSpaceSaga.Client/UI/Portraits/PrisonerPortraits.cs`
- `src/DeepSpaceSaga.Client/UI/Demo/BattleLootWindow.cs`
- `tests/DeepSpaceSaga.Client.Tests/Demo/DemoEp0036Us0009Tk0006Tests.cs`

## Проверка

Проверить выбор, переключение и отсутствие исходного PNG.

Выполнено. Общий прогон четырёх групп тестов клиента: 25/25. Чистая Release-публикация содержит W4/M4; каталог ModularCrew и таблица назначений отсутствуют.
