---
epic: EP-0058-alpha-first-run
story: EP-0058-US-0001-ambush
ticket: EP-0058-US-0001-TK-0003-outcome
title: "Показать цену исхода до выхода из результатов"
stage: implemented
approval_kind: workflow
layer: client
depends_on: ["EP-0058-US-0001-TK-0002-turn"]
files_touched: 3
serves: ["AC-03"]
created: 2026-12-24T06:54:11Z
revision: 2
---

# Показать цену исхода до выхода из результатов

[История](../EP-0058-US-0001-ambush.md) · [Эпик](../../Documentation.md) · [Проверки](../../../AlphaChecks.md)

## Why

Я понимаю, что проигрыш в засаде завершит этот запуск. Знаю, как перейти от движения к огню и снова открыть подсказки. После боя вижу последствие своего решения до выхода со страницы результатов.

**AC-03**. Поражение не предлагает продолжить проигранный запуск даже при уцелевшем корпусе. Победа сохраняет единственную пленную при повторе подтверждения.

## Decisions

D-01. «Ты работаешь сам». [Полный запрос](../../Documentation.md). Отдельного продуктового решения по этому тикету нет.

## Assumptions

A1. Дать краткую памятку рядом с существующим действием и журналом H. Не добавлять обучающий бой.

Зависимости — [EP-0058-US-0001-TK-0002](../EP-0058-US-0001-TK-0002-turn/EP-0058-US-0001-TK-0002-turn.md).

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/BattleResultsScreen.cs` | В результатах показываются сведения о пленной. `src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/BattleResultsScreen.cs:70` | Различить поражение, пленную и обычную добычу |
| `src/DeepSpaceSaga.Client/UI/SkiaWindow.cs` | У засады одновременно установлены признаки обучения и обязательных результатов. `src/DeepSpaceSaga.Client/UI/SkiaWindow.cs:1284` | Проверить переход в главное меню или к допросу |
| `tests/DeepSpaceSaga.Client.Tests/Alpha/Alpha5813.cs` | Новый файл проверок | Проверить AC-03 методами ниже |

## Public API after the change

No API change

## Implementation steps

1. При подтверждённой развязке вступления вывести victory или loss и однозначное действие выхода. Сохранить штатную запись исхода и повтор после ошибки.
2. Проверить обе ветви, двойной Enter, восстановленный итог и отдельный бой у базы. Не менять содержимое наград.

## Out of scope

Без автопобеды, пропуска пролога, снятия последствий, изменения AI и подсказок о скрытых намерениях.

## Invariants

Показывать только подтверждённое состояние. Не блокировать рендер запросом мира. `DB/Documentation/01-Requirements/EngineRequirements.md:20`.

Ни подсказка, ни просмотр прогноза не подтверждают действие. Скан однократный, бой у базы добровольный. См. `DB/Documentation/01-Requirements/EngineRequirements.md:7`.

## Tests

Будущие проверки для AC-03. Проект `tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj`. Каждый метод ниже запускать отдельно. Наблюдаемый результат указан в Why.

- `DeepSpaceSaga.Client.Tests.Alpha5813.LossWithIntactHull`
- `DeepSpaceSaga.Client.Tests.Alpha5813.OneCaptiveAfterRetry`
- `DeepSpaceSaga.Client.Tests.Alpha5813.BaseUnaffected`

Из корня DSS, после загрузки функции из [регламента проверки](../../../AlphaChecks.md). Функция задаёт абсолютный --results-directory и ограничивает дерево процесса 300000 мс.

```powershell
Invoke-DssAlphaChecks -Case 5813 -Project 'tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj' -Methods @('DeepSpaceSaga.Client.Tests.Alpha5813.LossWithIntactHull', 'DeepSpaceSaga.Client.Tests.Alpha5813.OneCaptiveAfterRetry', 'DeepSpaceSaga.Client.Tests.Alpha5813.BaseUnaffected') -Files @('src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/BattleResultsScreen.cs', 'src/DeepSpaceSaga.Client/UI/SkiaWindow.cs', 'tests/DeepSpaceSaga.Client.Tests/Alpha/Alpha5813.cs')
```

## Definition of Done

- Результат AC-03 воспроизведён, включая отрицательный случай. Проверены все перечисленные методы, приложены команды и результаты сборки и форматирования.
- Изменены только указанные файлы. Отдельно перечислены существующие падения, новые блокируют приёмку. Изменение интерфейса соответствует разделу Public API.
- Нет скрытых предположений и незакрытых зависимостей. Отметки о нативной и продуктовой проверке допустимы только при прямом наблюдении.

## Self-containment check

Граница — client, файлов с проверками — 3. Исходные условия и ожидаемый результат заданы выше. На уровне истории проверить следующий сценарий. Новичок своими словами объясняет угрозу, даёт приказ и открывает итог. Отдельно зафиксировать поражение и победу с одной пленной.

## Исполнение

Ранее автоматический выход мог опередить показ поражения. До подтверждения итог принадлежит модальному экрану. При поражении блокируется загрузка, при победе штатное завершение ведёт к допросу. Проверки используют реальные сцены и принудительную развязку в тестовом движке. Сборка Release и scoped format пройдены. Журналы в каталоге 13 [реестра](../../Tickets.md). До публикации истории тесты NOT RUN. Запланированы методы Alpha5813 из раздела Tests и соседние сценарии.
