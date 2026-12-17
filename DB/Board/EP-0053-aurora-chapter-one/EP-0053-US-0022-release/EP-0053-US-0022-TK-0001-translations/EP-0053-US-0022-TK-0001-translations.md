---
epic: EP-0053-aurora-chapter-one
story: EP-0053-US-0022-release
ticket: EP-0053-US-0022-TK-0001-translations
title: "Довести обе локали и связи сцен"
stage: implemented
approval_kind: workflow
layer: content-data
depends_on: [EP-0053-US-0003-TK-0005-save, EP-0053-US-0018-TK-0004-show, EP-0053-US-0020-TK-0003-proof, EP-0053-US-0021-TK-0003-isolate]
files_touched: 5
serves: [AC-1]
created: 2026-12-14T10:27:42Z
revision: 2
---

# Довести обе локали и связи сцен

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
| `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Locale/Russian.json` | Вводится в US-0004-TK-0003 | Согласовать ключи и подстановки RU для этой истории |
| `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Locale/English.json` | Вводится в US-0004-TK-0003 | Согласовать ключи и подстановки EN для этой истории |
| `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/ScenarioContent.json` | Вводится в US-0004-TK-0002 | Объявить только ресурсы и привязки текущего этапа v2 |
| `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Story/opening.json` | Вводится в US-0004-TK-0005 | Довести обе локали и связи сцен |
| `tests/DeepSpaceSaga.Client.Tests/Aurora/Ep0053Us0022Tk0001Tests.cs` | Новый файл по плану | Проверить AC-1 через TranslationsAcceptance |

## Public API after the change

Пакет aurora v2. Locale/Russian.json, Locale/English.json, ScenarioContent.json, Story/opening.json. Ссылки и словари проверяет загрузчик пакета.

## Implementation steps

1. Сверить ключи всех экранов, предметов, целей, уведомлений и ответов.
2. Проверить доступность пяти сцен, итоговые переходы и отсутствие исходного раскрытия пленной.
3. Проверить пять сюжетных сцен в итоговом редакторе отдельно от переговоров при стыковке и покупателей. Убедиться, что временные окончания предыдущих историй и ссылки на снятые диалоги отсутствуют.

## Out of scope

G2, G3. Автоматические проверки и осмотр владельцем фиксируются раздельно. Границы записи определяет таблица Code context.

## Invariants

Миром владеет Engine, UI читает подтверждённое состояние. Сбой и повтор не дублируют событие, новый пакет проверяется до подмены сессии. См. DB/Documentation/01-Requirements/EngineRequirements.md:13, :44, :156.

## Tests

**AC-1** Пять основных сцен содержат по порядку 4/4/3/4/4 кадра. Служебные диалоги считаются отдельно. Обход всех веток RU и EN не показывает сырых ключей, «Авроры Х» или преждевременного раскрытия.

Проект `tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj`. Добавить одиночный тест `TranslationsAcceptance` для AC-1. Выполнить после истории в [подготовленном окружении с лимитом 300000 мс](../../Documentation.md#проверки-при-исполнении).

~~~powershell
Invoke-AuroraCheck tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj DeepSpaceSaga.Client.Tests.Ep0053Us0022Tk0001Tests.TranslationsAcceptance 'tests/DeepSpaceSaga.Client.Tests/Aurora/Ep0053Us0022Tk0001Tests.cs'
~~~

## Definition of Done

- Выполнены все шаги в пределах Code context и соблюдены инварианты.
- Подтверждён AC-1. Пять основных сцен содержат по порядку 4/4/3/4/4 кадра. Служебные диалоги считаются отдельно. Обход всех веток RU и EN не показывает сырых ключей, «Авроры Х» или преждевременного раскрытия.
- Проверки функциональности, сборки и формата выполнены на версии истории. Отдельно указать исходные сбои и проверки оператора.
- Фактический результат и оставшиеся ограничения записаны в Board.

## Self-containment check

Условия и контрольные значения — [в эпике](../../Documentation.md#условия-реализации). Порядок указан в [карте истории](../EP-0053-US-0022-release.md#approved-ticket-map). Результат проверяется по AC-1.

## Исполнение

Проверены пять основных и три служебных диалога. Добавлена локализация заголовка обращения, исправлено описание невыполненного задания.

Сборка Debug прошла. Формат C# проверен. Проверка истории US-0022 пройдена на bc004e535d122dca4e2a99b245539e86fe1ad049. Игра не запускалась.
