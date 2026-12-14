---
epic: EP-0053-aurora-chapter-one
story: EP-0053-US-0022-release
ticket: EP-0053-US-0022-TK-0003-package
title: "Прочитать правку редактора штатным загрузчиком"
stage: implemented
approval_kind: workflow
layer: client
depends_on: [EP-0053-US-0022-TK-0002-matrix]
files_touched: 6
serves: [AC-3]
created: 2026-12-14T10:27:42Z
revision: 2
---

# Прочитать правку редактора штатным загрузчиком

## Why

[Проверка главы от новой игры до обломков](../EP-0053-US-0022-release.md). Владелец проверяет обе языковые версии, альтернативы прохождения и продолжение после загрузки. Сценарист открывает сохранённый редактором диалог в поставляемом пакете.

## Decisions

D1 · «Теперь корабль игрока будет исследовательским кораблем Республиканского Флота. Его задача - сканирование пространства в системах Республики.»

D10 · «Установка сканера и путешествия до маяка республиканского корабля»

D11 · «Редактор диалогов включи отдельной юзерстори.»

## Assumptions

G2, G3. Автоматические проверки и осмотр владельцем фиксируются раздельно. См. [договорённости по реализации](../../Documentation.md#условия-реализации).

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj` | `src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj:316` · Правила упаковки сценариев | Прочитать правку редактора штатным загрузчиком |
| `src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DialogueScreen.cs` | `src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DialogueScreen.cs:22` · private OptionalEventSnapshot? Radio => _buffer.Latest?.Snapshot.DemoCampaign?.Story?.OptionalEvents | Прочитать правку редактора штатным загрузчиком |
| `src/DeepSpaceSaga.Client/PublicDemoProfile.cs` | `src/DeepSpaceSaga.Client/PublicDemoProfile.cs:14` · Старт публичного и рабочего профилей | Прочитать правку редактора штатным загрузчиком |
| `src/DeepSpaceSaga.Client/Program.cs` | `src/DeepSpaceSaga.Client/Program.cs:71` · Выбор и проверка стартового пути | Прочитать правку редактора штатным загрузчиком |
| `tools/DeepSpaceSaga.DialogueEditor.Tests/Aurora/Ep0053Us0022ExportTests.cs` | Новый файл | Проверить экспорт фактической главы в отдельном проекте редактора без зависимости игрового клиента от инструмента. |
| `tests/DeepSpaceSaga.Client.Tests/Aurora/Ep0053Us0022Tk0003Tests.cs` | Новый файл по плану | Проверить AC-3 через PackageAcceptance |

## Public API after the change

Внешний API не меняется.

## Implementation steps

1. Проверить раздельные чистые каталоги рабочей и публичной поставки, список ресурсов, профили старта и отсутствие авторских файлов в игре. Использовать предварительную конфигурацию v2 в тестовой сессии. Брать рабочий и публичный каталоги из DSS_EP0053_PACKAGES по инструкции эпика. Проверить повторно после TK-0005.
2. Прочитать экспорт с ролью и возвратом штатным загрузчиком, сравнить подготовленные кадры и ответы на двух размерах. Реальное отображение оставить оператору. Переключение рабочего профиля принадлежит TK-0005.

## Out of scope

G2, G3. Автоматические проверки и осмотр владельцем фиксируются раздельно. Границы записи определяет таблица Code context.

## Invariants

Миром владеет Engine, UI читает подтверждённое состояние. Сбой и повтор не дублируют событие, новый пакет проверяется до подмены сессии. См. DB/Documentation/01-Requirements/EngineRequirements.md:13, :44, :156.

## Tests

**AC-3** В рабочем комплекте доступны две кампании, в публичном только Demo без обеих Aurora, редактора и каталога next. Загрузчик читает экспорт редактора, кадр совпадает с предпросмотром.

Проект `tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj`. Добавить одиночный тест `PackageAcceptance` для AC-3. Выполнить после истории в [подготовленном окружении с лимитом 300000 мс](../../Documentation.md#проверки-при-исполнении).

~~~powershell
Invoke-AuroraCheck tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj DeepSpaceSaga.Client.Tests.Ep0053Us0022Tk0003Tests.PackageAcceptance 'src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DialogueScreen.cs','src/DeepSpaceSaga.Client/PublicDemoProfile.cs','src/DeepSpaceSaga.Client/Program.cs','tests/DeepSpaceSaga.Client.Tests/Aurora/Ep0053Us0022Tk0003Tests.cs'
~~~

## Definition of Done

- Выполнены все шаги в пределах Code context и соблюдены инварианты.
- Подтверждён AC-3. В рабочем комплекте доступны две кампании, в публичном только Demo без обеих Aurora, редактора и каталога next. Загрузчик читает экспорт редактора, кадр совпадает с предпросмотром.
- Проверки функциональности, сборки и формата выполнены на версии истории. Отдельно указать исходные сбои и проверки оператора.
- Фактический результат и оставшиеся ограничения записаны в Board.

## Self-containment check

Условия и контрольные значения — [в эпике](../../Documentation.md#условия-реализации). Порядок указан в [карте истории](../EP-0053-US-0022-release.md#approved-ticket-map). Результат проверяется по AC-3.

## Уточнение перед реализацией

Проверить экспорт фактической главы в отдельном проекте редактора без зависимости игрового клиента от инструмента.

## Исполнение

Добавлена проверка двух каталогов поставки, границ кадра и трёх ответов. Проект редактора отдельно проверяет сохранение возврата на К1 и повторное чтение обеих локалей в копии поставки.

Сборка Debug прошла. Формат C# проверен. Проверка истории US-0022 пройдена на bc004e535d122dca4e2a99b245539e86fe1ad049. Игра не запускалась.
