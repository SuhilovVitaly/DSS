---
ticket: EP-maintenance-US-0034-TK-0004
story: EP-maintenance-US-0034
stage: done
layer: Client
files_touched: 5
---

# Исключение старого пакета из поставки

Сборка, публикация и тесты карточек обходятся без удалённого пакета и его таблицы назначений.

## Code context

- `src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj`
- `src/DeepSpaceSaga.Client/UI/Portraits/ModularCrewPortraits.cs`
- `src/DeepSpaceSaga.Client/Data/UI/modular-portraits.json`
- `tests/DeepSpaceSaga.Client.Tests/ModularCrewPortraitTests.cs`
- `tests/DeepSpaceSaga.Client.Tests/Carrier/Ep0029Us0010Tk0001Tests.cs`

## Проверка

Собрать и опубликовать клиент в чистые каталоги, проверить содержимое и тесты.

Выполнено. Общий прогон четырёх групп тестов клиента: 25/25. Чистая Release-публикация содержит W4/M4; каталог ModularCrew и таблица назначений отсутствуют.
