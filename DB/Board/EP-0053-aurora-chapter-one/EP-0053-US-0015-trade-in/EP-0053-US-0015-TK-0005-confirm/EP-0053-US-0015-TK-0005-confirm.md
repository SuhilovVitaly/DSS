---
epic: EP-0053-aurora-chapter-one
story: EP-0053-US-0015-trade-in
ticket: EP-0053-US-0015-TK-0005-confirm
title: "Оформить встречу и подтверждение"
stage: implemented
approval_kind: workflow
layer: client
depends_on: [EP-0053-US-0015-TK-0004-transfer]
files_touched: 9
serves: [AC-5]
created: 2026-12-14T10:27:42Z
revision: 2
---

# Оформить встречу и подтверждение

## Why

[Покупатели шаттла и пересадка](../EP-0053-US-0015-trade-in.md). После первого рейса герой встречает покупателя республиканского шаттла. Он может отказаться, получить предложение позже и доплатить остаток за малый корабль при обмене.

## Decisions

D8 · «Добавим интеракции - к игроку будут переодически приходить люди на "Авроре" с предложением куить шаттл»

D9 · «Свободная платформа под сканер - да.»

## Assumptions

A8. Первый контакт при первом возвращении после выполненного рейса, интервал последующих визитов задаёт контент. См. [договорённости по реализации](../../Documentation.md#условия-реализации).

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/Screens/Station/StationScreen.cs` | `src/DeepSpaceSaga.Client/UI/Screens/Station/StationScreen.cs:37` · internal GameSessionHandle? OpenedForHandle => _session; | Оформить встречу и подтверждение |
| `src/DeepSpaceSaga.Client/UI/Screens/Station/AuroraShopScreen.cs` | Вводится в US-0014-TK-0004 | Оформить встречу и подтверждение |
| `src/DeepSpaceSaga.Client/UI/SkiaWindow.cs` | `src/DeepSpaceSaga.Client/UI/SkiaWindow.cs:40` · private readonly ScreenStack _screens = new(); | Оформить встречу и подтверждение |
| `src/DeepSpaceSaga.Client/SnapshotBuffer.cs` | `src/DeepSpaceSaga.Client/SnapshotBuffer.cs:104` · Смена активного корабля | Оформить встречу и подтверждение |
| `src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DialogueScreen.cs` | Существующий файл | Определить закрытие портового диалога и перевести камеру на новый борт в владельце карты. Локализовать имена, итог и повтор записи. |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.cs` | Существующий файл | Определить закрытие портового диалога и перевести камеру на новый борт в владельце карты. Локализовать имена, итог и повтор записи. |
| `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Locale/Russian.json` | Существующий файл | Определить закрытие портового диалога и перевести камеру на новый борт в владельце карты. Локализовать имена, итог и повтор записи. |
| `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Locale/English.json` | Существующий файл | Определить закрытие портового диалога и перевести камеру на новый борт в владельце карты. Локализовать имена, итог и повтор записи. |
| `tests/DeepSpaceSaga.Client.Tests/Aurora/Ep0053Us0015Tk0005Tests.cs` | Новый файл по плану | Проверить AC-5 через ConfirmAcceptance |

## Public API after the change

Внешний API не меняется.

## Implementation steps

1. Открыть обращение после возвращения, связать согласие с подтверждением полной сделки, отобразить итог и новую вместимость.
2. Проверить SnapshotBuffer.cs:104 при смене PlayerShipObjectId, сбросить старую интерполяцию и выбор. Обновить штатную панель корабля из того же снимка.

## Out of scope

A8. Первый контакт при первом возвращении после выполненного рейса, интервал последующих визитов задаёт контент. Границы записи определяет таблица Code context.

## Invariants

Миром владеет Engine, UI читает подтверждённое состояние. Сбой и повтор не дублируют событие, новый пакет проверяется до подмены сессии. См. DB/Documentation/01-Requirements/EngineRequirements.md:13, :44, :156.

## Tests

**AC-5** Отказ сохраняет заработок. После обмена карта, панель корабля и магазин согласованы по владельцу и балансу, кадры старого борта не возвращаются.

Проект `tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj`. Добавить одиночный тест `ConfirmAcceptance` для AC-5. Выполнить после истории в [подготовленном окружении с лимитом 300000 мс](../../Documentation.md#проверки-при-исполнении).

~~~powershell
Invoke-AuroraCheck tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj DeepSpaceSaga.Client.Tests.Ep0053Us0015Tk0005Tests.ConfirmAcceptance 'src/DeepSpaceSaga.Client/UI/Screens/Station/StationScreen.cs','src/DeepSpaceSaga.Client/UI/Screens/Station/AuroraShopScreen.cs','src/DeepSpaceSaga.Client/UI/SkiaWindow.cs','src/DeepSpaceSaga.Client/SnapshotBuffer.cs','tests/DeepSpaceSaga.Client.Tests/Aurora/Ep0053Us0015Tk0005Tests.cs'
~~~

## Definition of Done

- Выполнены все шаги в пределах Code context и соблюдены инварианты.
- Подтверждён AC-5. Отказ сохраняет заработок. После обмена карта, панель корабля и магазин согласованы по владельцу и балансу, кадры старого борта не возвращаются.
- Проверки функциональности, сборки и формата выполнены на версии истории. Отдельно указать исходные сбои и проверки оператора.
- Фактический результат и оставшиеся ограничения записаны в Board.

## Self-containment check

Условия и контрольные значения — [в эпике](../../Documentation.md#условия-реализации). Порядок указан в [карте истории](../EP-0053-US-0015-trade-in.md#approved-ticket-map). Результат проверяется по AC-5.

## Уточнение перед реализацией

Определить закрытие портового диалога и перевести камеру на новый борт в владельце карты. Локализовать имена, итог и повтор записи.

## Исполнение

Приглашение показывает участника, зачёт и доплату. Смена ID очищает выбор и интерполяцию, возвращает привязку камеры. Есть повтор записи.

Сборка Debug прошла. Формат C# проверен. Проверка истории US-0015 пройдена на 21bf8989ff57c5a391ede5ae7563b4d18ba2acea. Игра не запускалась.
