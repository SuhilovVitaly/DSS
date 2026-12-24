---
epic: EP-0061-alpha-acceptance
story: EP-0061-US-0004-pilot
ticket: EP-0061-US-0004-TK-0001-protocol
title: "Подготовить протокол первого прохождения"
stage: approved
approval_kind: workflow
layer: tooling
depends_on: ["EP-0061-US-0002-TK-0002-p99", "EP-0061-US-0003-TK-0002-audio"]
files_touched: 4
serves: ["AC-01"]
created: 2026-12-24T06:54:11Z
revision: 3
---

# Подготовить протокол первого прохождения

[История](../EP-0061-US-0004-pilot.md) · [Эпик](../../Documentation.md) · [Проверки](../../../AlphaChecks.md)

## Why

Как дизайнер я вижу не только длительность сессии, но и момент, в который игрок перестал понимать задачу. Отличаю проигрыш по правилам от тупика, ошибки интерфейса и помощи ведущего. Знаю, что перепроверять после правки.

**AC-01**. Пустой протокол остаётся OPEN. После подсказки результат этапа и дальнейшее прохождение считаются с помощью. Поражение и повтор остаются в истории одного участника.

## Decisions

D-01. «Ты работаешь сам». [Полный запрос](../../Documentation.md). Отдельного продуктового решения по этому тикету нет.

## Assumptions

A4. Предлагаемый порог для решения о следующей волне — ≥4 из 5 доходят до первого оплаченного рейса с возвратом, ≥3 из 5 завершают скан без помощи. Допустим самостоятельный перезапуск после поражения. Для разработки и проверки инструмента достаточно синтетических примеров. До допуска pilot новых участников не приглашать.

Зависимости — [EP-0061-US-0002-TK-0002](../../EP-0061-US-0002-native/EP-0061-US-0002-TK-0002-p99/EP-0061-US-0002-TK-0002-p99.md), [EP-0061-US-0003-TK-0002](../../EP-0061-US-0003-presentation/EP-0061-US-0003-TK-0002-audio/EP-0061-US-0003-TK-0002-audio.md).

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `tools/DeepSpaceSaga.Performance/DemoPlaytestProtocol.cs` | Для Demo выделен протокол плейтеста. `tools/DeepSpaceSaga.Performance/DemoPlaytestProtocol.cs:3` | Переиспользовать только общие проверки, не менять длительность Demo |
| `tools/DeepSpaceSaga.Performance/Program.cs` | Команда demo-package имеет собственный обработчик. `tools/DeepSpaceSaga.Performance/Program.cs:37` | Добавить раздельные режимы шаблона и импорта |
| `tools/DeepSpaceSaga.Performance/AlphaObservation.cs` | Новый файл в рамках тикета | Описать этапы, попытки, вмешательства и итог |
| `tools/DeepSpaceSaga.Performance.Tests/Alpha/Alpha6141.cs` | Новый файл проверок | Проверить AC-01 методами ниже |

## Public API after the change

Проектируется `alpha-observe --commit <sha> --archive <sha256> --output <dir> [--input <observation.json>]` → template.json либо observation-result.json. Шаблон и результат содержат commit, archive, participantCode, locale, attempts[], resume, debrief.

## Implementation steps

1. Дать наблюдателю шаблон с этапами start, ambush, pilot, dock, paidReturn, kit, scan и необязательным resume. Считать монотонные минуты от запуска, игровое время записывать отдельно, паузу помечать.
2. Сохранить обезличенный код, SHA, archive из манифеста переданной сборки, язык, порядковый номер попытки, действие, факт, задержку, вмешательство, причину остановки и желание продолжить своими словами. Не показывать сценарий наблюдателя тестеру.
3. Проверять порядок стадий, пропуски, новую попытку после поражения и явное завершение наблюдения. Пустой шаблон и прогон с отладкой не допускаются как самостоятельный успех.

## Out of scope

Не заменять человека ботом, не объявлять малую выборку статистикой аудитории и не собирать персональные данные.

## Invariants

Выходы только в диагностическом корне. Доказательства должны относиться к проверенной ревизии. `DB/Documentation/00-Process/AGENTS.md:39`.

Отдельно фиксируются автоматическая проверка, наблюдение, производительность и решение владельца. См. `DB/Documentation/01-Requirements/EngineRequirements.md:165`.

## Tests

Будущие проверки для AC-01. Проект `tools/DeepSpaceSaga.Performance.Tests/DeepSpaceSaga.Performance.Tests.csproj`. Каждый метод ниже запускать отдельно. Наблюдаемый результат указан в Why.

- `Alpha6141.BlankIsOpen`
- `Alpha6141.AssistancePropagates`
- `Alpha6141.SameParticipantRetry`
- `Alpha6141.ImpossibleOrderFails`

Из корня DSS, после загрузки функции из [регламента проверки](../../../AlphaChecks.md). Функция задаёт абсолютный --results-directory и ограничивает дерево процесса 300000 мс.

```powershell
Invoke-DssAlphaChecks -Case 6141 -Project 'tools/DeepSpaceSaga.Performance.Tests/DeepSpaceSaga.Performance.Tests.csproj' -Methods @('Alpha6141.BlankIsOpen', 'Alpha6141.AssistancePropagates', 'Alpha6141.SameParticipantRetry', 'Alpha6141.ImpossibleOrderFails') -Files @('tools/DeepSpaceSaga.Performance/DemoPlaytestProtocol.cs', 'tools/DeepSpaceSaga.Performance/Program.cs', 'tools/DeepSpaceSaga.Performance/AlphaObservation.cs', 'tools/DeepSpaceSaga.Performance.Tests/Alpha/Alpha6141.cs')
```

## Definition of Done

- Результат AC-01 воспроизведён, включая отрицательный случай. Проверены все перечисленные методы, приложены команды и результаты сборки и форматирования.
- Изменены только указанные файлы. Отдельно перечислены существующие падения, новые блокируют приёмку. Изменение интерфейса соответствует разделу Public API.
- Нет скрытых предположений и незакрытых зависимостей. Отметки о нативной и продуктовой проверке допустимы только при прямом наблюдении.

## Self-containment check

Граница — tooling, файлов с проверками — 4. Исходные условия и ожидаемый результат заданы выше. На уровне истории проверить следующий сценарий. Сначала проверить на искусственных примерах разметку помощи, ухода и повтора. После допуска pilot приложить пять реальных наблюдений и одно продолжение на следующий день для решения wave.
