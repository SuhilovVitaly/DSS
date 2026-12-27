---
epic: EP-0061-alpha-acceptance
story: EP-0061-US-0001-report
ticket: EP-0061-US-0001-TK-0001-identity
title: "Сделать номер кандидата доступным из меню паузы"
stage: approved
approval_kind: workflow
layer: client
depends_on: ["EP-0057-US-0003-TK-0002-manifest"]
files_touched: 4
serves: ["AC-01"]
created: 2026-12-24T06:54:11Z
revision: 2
---

# Сделать номер кандидата доступным из меню паузы

[История](../EP-0061-US-0001-report.md) · [Эпик](../../Documentation.md) · [Проверки](../../../AlphaChecks.md)

## Why

Как тестер я могу сообщить номер версии и ситуацию, в которой застрял. Сам решаю, отправлять ли описание. Проверяющий отличает два разных запуска и видит ожидаемое действие.

**AC-01**. На чистой машине в меню и паузе видны Aurora α и те же первые 12 знаков SHA. Неизвестная версия явно помечена.

## Decisions

D-01. «Ты работаешь сам». [Полный запрос](../../Documentation.md). Отдельного продуктового решения по этому тикету нет.

## Assumptions

A1. Для небольшой группы достаточно номера версии в игре и заполняемой вручную карточки рядом с памяткой тестера.

Зависимости — [EP-0057-US-0003-TK-0002](../../../EP-0057-alpha-build/EP-0057-US-0003-inspect/EP-0057-US-0003-TK-0002-manifest/EP-0057-US-0003-TK-0002-manifest.md).

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/Screens/GameMenu/GameMenuScreen.cs` | Меню использует статус возврата к спасению. `src/DeepSpaceSaga.Client/UI/Screens/GameMenu/GameMenuScreen.cs:115` | Вывести тот же номер, что при старте |
| `src/DeepSpaceSaga.Client/UI/Screens/MainMenu/MainMenuScreen.cs` | Профиль и право выбора сценария различены. `src/DeepSpaceSaga.Client/UI/Screens/MainMenu/MainMenuScreen.cs:47` | Привести метку к общей форме |
| `src/DeepSpaceSaga.Client/AlphaBuildLabel.cs` | Новый файл в рамках тикета | Разобрать версию сборки без чтения Git |
| `tests/DeepSpaceSaga.Client.Tests/Alpha/Alpha6111.cs` | Новый файл проверок | Проверить AC-01 методами ниже |

## Public API after the change

No API change

## Implementation steps

1. Получить InformationalVersion установленной сборки, извлечь полный SHA, показать префикс в ограниченном профиле альфы. Для отсутствующего SHA вывести α ?. Не читать .git.
2. Проверить смену языка, узкое окно, меню с возвратом и обычную сборку без метки.

## Out of scope

Без фоновой отправки, сбора контактов, имён героев, пути профиля, записи голоса и автоматического прикрепления скриншотов или слотов.

## Invariants

Показывать только подтверждённое состояние. Не блокировать рендер запросом мира. `DB/Documentation/01-Requirements/EngineRequirements.md:20`.

Отдельно фиксируются автоматическая проверка, наблюдение, производительность и решение владельца. См. `DB/Documentation/01-Requirements/EngineRequirements.md:165`.

## Tests

Будущие проверки для AC-01. Проект `tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj`. Каждый метод ниже запускать отдельно. Наблюдаемый результат указан в Why.

- `DeepSpaceSaga.Client.Tests.Alpha6111.SameLabelOnPause`
- `DeepSpaceSaga.Client.Tests.Alpha6111.UnknownVersionVisible`
- `DeepSpaceSaga.Client.Tests.Alpha6111.NoLabelInDemo`

Из корня DSS, после загрузки функции из [регламента проверки](../../../AlphaChecks.md). Функция задаёт абсолютный --results-directory и ограничивает дерево процесса 300000 мс.

```powershell
Invoke-DssAlphaChecks -Case 6111 -Project 'tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj' -Methods @('DeepSpaceSaga.Client.Tests.Alpha6111.SameLabelOnPause', 'DeepSpaceSaga.Client.Tests.Alpha6111.UnknownVersionVisible', 'DeepSpaceSaga.Client.Tests.Alpha6111.NoLabelInDemo') -Files @('src/DeepSpaceSaga.Client/UI/Screens/GameMenu/GameMenuScreen.cs', 'src/DeepSpaceSaga.Client/UI/Screens/MainMenu/MainMenuScreen.cs', 'src/DeepSpaceSaga.Client/AlphaBuildLabel.cs', 'tests/DeepSpaceSaga.Client.Tests/Alpha/Alpha6111.cs')
```

## Definition of Done

- Результат AC-01 воспроизведён, включая отрицательный случай. Проверены все перечисленные методы, приложены команды и результаты сборки и форматирования.
- Изменены только указанные файлы. Отдельно перечислены существующие падения, новые блокируют приёмку. Изменение интерфейса соответствует разделу Public API.
- Нет скрытых предположений и незакрытых зависимостей. Отметки о нативной и продуктовой проверке допустимы только при прямом наблюдении.

## Self-containment check

Граница — client, файлов с проверками — 4. Исходные условия и ожидаемый результат заданы выше. На уровне истории проверить следующий сценарий. Создать локальную карточку после стыковки и после скана. Сверить версию с манифестом, осмотреть каждое поле до ручной передачи.
