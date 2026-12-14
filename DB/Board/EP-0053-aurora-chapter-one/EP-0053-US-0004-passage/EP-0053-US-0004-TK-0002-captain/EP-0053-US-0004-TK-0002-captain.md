---
epic: EP-0053-aurora-chapter-one
story: EP-0053-US-0004-passage
ticket: EP-0053-US-0004-TK-0002-captain
title: "Привязать капитана А"
stage: implemented
approval_kind: workflow
layer: content-data
depends_on: [EP-0053-US-0004-TK-0001-protocol]
files_touched: 4
serves: [AC-2]
created: 2026-12-14T10:27:42Z
revision: 2
---

# Привязать капитана А

## Why

[Протокол 17б и два маяка](../EP-0053-US-0004-passage.md). Капитан А заканчивает рядовое сканирование сектора Республики. Игрок узнаёт о червоточине и сроке операции, оставляет входной маяк, проходит тоннель и получает подтверждение второго сигнала.

## Decisions

D1 · «Теперь корабль игрока будет исследовательским кораблем Республиканского Флота. Его задача - сканирование пространства в системах Республики.»

D2 · «Противник не выходит на связь несмотря на попытки капитана связаться с ним.»

D11 · «Редактор диалогов включи отдельной юзерстори.»

## Assumptions

40 минут определяют оценку риска. Отдельной игры на время здесь нет. См. [договорённости по реализации](../../Documentation.md#условия-реализации).

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/scenario.json` | Новый файл по плану | Привязать капитана А |
| `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Ships/research.json` | Новый файл по плану | Привязать капитана А |
| `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/ScenarioContent.json` | Новый файл по плану | Объявить только ресурсы и привязки текущего этапа v2 |
| `tests/DeepSpaceSaga.Client.Tests/Aurora/Ep0053Us0004Tk0002Tests.cs` | Новый файл по плану | Проверить AC-2 через CaptainAcceptance |

## Public API after the change

Пакет aurora v2. scenario.json, Ships/research.json, ScenarioContent.json. Ссылки и словари проверяет загрузчик пакета.

## Implementation steps

1. Описать исследовательскую версию носителя на основе исходной комплектации, закрепить профиль, портрет и навыки А.
2. Подключить контент только для новой версии.
3. Разрешить starterCarrierManifest от корня контента по пути Scenarios/AuroraV2/Ships/research.json. Сохранить исходный набор крыла и согласовать имя и навыки А с экипажем. Ввести версию 2 уже здесь. Сохранить рабочую геометрию из расчёта A12.

## Out of scope

40 минут определяют оценку риска. Отдельной игры на время здесь нет. Границы записи определяет таблица Code context.

## Invariants

Миром владеет Engine, UI читает подтверждённое состояние. Сбой и повтор не дублируют событие, новый пакет проверяется до подмены сессии. См. DB/Documentation/01-Requirements/EngineRequirements.md:13, :44, :156.

## Tests

**AC-2** На мостике и в стартовой конфигурации вылета у А совпадают ID, портрет и навыки. Исходное крыло доступно, шаблон Demo не изменён.

Проект `tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj`. Добавить одиночный тест `CaptainAcceptance` для AC-2. Выполнить после истории в [подготовленном окружении с лимитом 300000 мс](../../Documentation.md#проверки-при-исполнении).

~~~powershell
Invoke-AuroraCheck tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj DeepSpaceSaga.Client.Tests.Ep0053Us0004Tk0002Tests.CaptainAcceptance 'tests/DeepSpaceSaga.Client.Tests/Aurora/Ep0053Us0004Tk0002Tests.cs'
~~~

## Definition of Done

- Выполнены все шаги в пределах Code context и соблюдены инварианты.
- Подтверждён AC-2. На мостике и в стартовой конфигурации вылета у А совпадают ID, портрет и навыки. Исходное крыло доступно, шаблон Demo не изменён.
- Проверки функциональности, сборки и формата выполнены на версии истории. Отдельно указать исходные сбои и проверки оператора.
- Фактический результат и оставшиеся ограничения записаны в Board.

## Self-containment check

Условия и контрольные значения — [в эпике](../../Documentation.md#условия-реализации). Порядок указан в [карте истории](../EP-0053-US-0004-passage.md#approved-ticket-map). Результат проверяется по AC-2.

## Исполнение

Создан отдельный исследовательский носитель Horizon. Для капитана А выбраны Marek Havel, существующий портрет W10 и навыки 64, 58 и 61. Крыло взято из исходного манифеста без изменения Demo. Начальные координаты соответствуют A12. Пакет замыкается в TK-0005.

Сборка Debug прошла. Формат C# проверен. Проверка истории US-0004 пройдена на 8c221102d0c2d2dde99a2a9b75c2e8bb0706940f. Игра не запускалась.
