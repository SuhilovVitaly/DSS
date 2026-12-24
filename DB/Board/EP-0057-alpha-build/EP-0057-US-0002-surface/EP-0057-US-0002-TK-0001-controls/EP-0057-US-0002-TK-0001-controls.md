---
epic: EP-0057-alpha-build
story: EP-0057-US-0002-surface
ticket: EP-0057-US-0002-TK-0001-controls
title: "Различить запуск боя и песочницу"
stage: implemented
approval_kind: workflow
layer: client
depends_on: ["EP-0057-US-0001-TK-0003-isolate"]
files_touched: 5
serves: ["AC-01"]
created: 2026-12-24T06:54:11Z
revision: 2
---

# Различить запуск боя и песочницу

[История](../EP-0057-US-0002-surface.md) · [Эпик](../../Documentation.md) · [Проверки](../../../AlphaChecks.md)

## Why

Я вижу только игровые способы открыть бой. Могу пройти засаду и при желании вызвать бой у базы с оснащённого носителя. Команды разработчика и чужие сохранения недоступны.

**AC-01**. Ctrl+Alt+P, F12, F8 вне сюжетного контекста и debug.* не дают служебного действия. Засада и доступный заказ базы запускаются.

## Decisions

D-01. «Ты работаешь сам». [Полный запрос](../../Documentation.md). Отдельного продуктового решения по этому тикету нет.

## Assumptions

A2. Общий флаг ограниченного клиента охватывает обе внешние поставки. Отдельная проверка принадлежности нужна даже при разных папках.

Зависимости — [EP-0057-US-0001-TK-0003](../../EP-0057-US-0001-package/EP-0057-US-0001-TK-0003-isolate/EP-0057-US-0001-TK-0003-isolate.md).

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/SkiaWindow.cs` | Клавиатурная консоль проверяет публичный профиль. `src/DeepSpaceSaga.Client/UI/SkiaWindow.cs:941` | Проверить маршруты событий и запуск из заказа |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.cs` | Быстрая клавиша боя зависит от профиля. `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.cs:750` | Убрать входы в песочницу и портретную мастерскую |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.MapView.cs` | Доступ к бою зависит от корабля, заказа и фазы вступления. `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.MapView.cs:21` | Согласовать видимость и активную область боевой кнопки |
| `src/DeepSpaceSaga.Client/GameSessionHandle.cs` | Ограничения команд отладки привязаны к публичному профилю. `src/DeepSpaceSaga.Client/GameSessionHandle.cs:170` | Удержать границу команд debug.* |
| `tests/DeepSpaceSaga.Client.Tests/Alpha/Alpha5721.cs` | Новый файл проверок | Проверить AC-01 методами ниже |

## Public API after the change

No API change

## Implementation steps

1. Провести события через публичные ограничения клавиш, мыши и сеанса. Скрытая кнопка не оставляет активную область.
2. Разрешить штатные переходы ReadyForAmbush и CanLaunch, проверить блокировку на шаттле и отсутствие повторного боя при двойном клике. Проверить dev с прежними командами.

## Out of scope

Не убирать инструменты из разработки, обязательный бой и добровольный заказ. Не запрещать ручные слоты игрока.

## Invariants

Показывать только подтверждённое состояние. Не блокировать рендер запросом мира. `DB/Documentation/01-Requirements/EngineRequirements.md:20`.

Защита от отладки не перекрывает вход в сюжетный бой. Установку читают, личный профиль не используют. См. `src/DeepSpaceSaga.Client/Program.cs:84` и `src/DeepSpaceSaga.Client/UI/SkiaWindow.cs:1284`.

## Tests

Будущие проверки для AC-01. Проект `tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj`. Каждый метод ниже запускать отдельно. Наблюдаемый результат указан в Why.

- `DeepSpaceSaga.Client.Tests.Alpha5721.NoDebugEntry`
- `DeepSpaceSaga.Client.Tests.Alpha5721.AmbushAndBaseRemain`
- `DeepSpaceSaga.Client.Tests.Alpha5721.NoInvisibleHit`

Из корня DSS, после загрузки функции из [регламента проверки](../../../AlphaChecks.md). Функция задаёт абсолютный --results-directory и ограничивает дерево процесса 300000 мс.

```powershell
Invoke-DssAlphaChecks -Case 5721 -Project 'tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj' -Methods @('DeepSpaceSaga.Client.Tests.Alpha5721.NoDebugEntry', 'DeepSpaceSaga.Client.Tests.Alpha5721.AmbushAndBaseRemain', 'DeepSpaceSaga.Client.Tests.Alpha5721.NoInvisibleHit') -Files @('src/DeepSpaceSaga.Client/UI/SkiaWindow.cs', 'src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.cs', 'src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.MapView.cs', 'src/DeepSpaceSaga.Client/GameSessionHandle.cs', 'tests/DeepSpaceSaga.Client.Tests/Alpha/Alpha5721.cs')
```

## Definition of Done

- Результат AC-01 воспроизведён, включая отрицательный случай. Проверены все перечисленные методы, приложены команды и результаты сборки и форматирования.
- Изменены только указанные файлы. Отдельно перечислены существующие падения, новые блокируют приёмку. Изменение интерфейса соответствует разделу Public API.
- Нет скрытых предположений и незакрытых зависимостей. Отметки о нативной и продуктовой проверке допустимы только при прямом наблюдении.

## Self-containment check

Граница — client, файлов с проверками — 5. Исходные условия и ожидаемый результат заданы выше. На уровне истории проверить следующий сценарий. Записать на одном клиенте отказ служебной клавиши и успешный вход в каждый из двух сюжетных боёв.

## Исполнение

Введена единая проверка доступности боя для карты и её активных областей. Добавлены отказ повторному событию с устаревшего экрана, защита запуска на шаттле и блокировка служебных точек на уровне сеанса. Остаётся штатная команда запуска засады и заказа. Реальный вход у базы дополнительно проверяется Engine EP-0053-US-0018. Сборка Release и проверка формата C# выполнены (журнал 21.log в каталоге [реестра](../../Tickets.md)). Тесты на момент публикации NOT RUN, запланированы методы Alpha5721 после всех тикетов истории. Результат и SHA см. в реестре.
