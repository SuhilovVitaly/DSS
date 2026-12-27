---
epic: EP-0061-alpha-acceptance
story: EP-0061-US-0005-decision
ticket: EP-0061-US-0005-TK-0002-rollback
title: "Проверить возврат к последнему пригодному архиву"
stage: approved
approval_kind: workflow
layer: tooling
depends_on: ["EP-0061-US-0005-TK-0001-gates"]
files_touched: 3
serves: ["AC-02"]
created: 2026-12-24T06:54:11Z
revision: 3
---

# Проверить возврат к последнему пригодному архиву

[История](../EP-0061-US-0005-decision.md) · [Эпик](../../Documentation.md) · [Проверки](../../../AlphaChecks.md)

## Why

Как владелец я вижу, какие свидетельства относятся к конкретной сборке и какой круг тестеров допустим. Могу остановить выдачу, сохранить данные и вернуться к проверенной версии. Решение о передаче остаётся за мной.

**AC-02**. Предыдущий доступный архив стартует с новым тестовым профилем без открытия более нового слота. Если предыдущего архива нет, выход — остановка выдачи, без подмены на Demo.

## Decisions

D-01. «Ты работаешь сам». [Полный запрос](../../Documentation.md). Отдельного продуктового решения по этому тикету нет.

## Assumptions

A5. Оценка pilot разрешает только наблюдаемый тест, wave — следующую закрытую группу. Любое фактическое распространение отделено от расчёта. Вход US-0004 для pilot — готовность формы и правил подсчёта. Заполненные протоколы требуются только для wave.

Зависимости — [EP-0061-US-0005-TK-0001](../EP-0061-US-0005-TK-0001-gates/EP-0061-US-0005-TK-0001-gates.md).

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `tools/DeepSpaceSaga.Performance/Program.cs` | Команда demo-package имеет собственный обработчик. `tools/DeepSpaceSaga.Performance/Program.cs:37` | Добавить команду репетиции без изменения установки |
| `tools/DeepSpaceSaga.Performance/AlphaRollback.cs` | Новый файл в рамках тикета | Проверить отдельную распаковку и изоляцию профилей |
| `tools/DeepSpaceSaga.Performance.Tests/Alpha/Alpha6152.cs` | Новый файл проверок | Проверить AC-02 методами ниже |

## Public API after the change

Проектируется `alpha-rollback --commit <sha> --archive <sha256> --output <dir> [--previous <zip> --manifest <package.json>]` → rollback.json с commit и archive проверяемого кандидата, статусом, previousCommit и previousArchive прошлого кандидата при наличии, режимом restore или stop-only и исходными свидетельствами.

## Implementation steps

1. Сверить ZIP предыдущего одобренного пакета с его собственным package.json. Не подменять им метку проверяемого кандидата. Подтвердить прежний допуск по сохранённому решению, затем проверить состав, развернуть в новую пустую папку под output, выполнить тот же штатный профильный smoke. Не обращаться к исходному пользовательскому профилю.
2. На тестовой копии сверить файлы нового профиля до и после. Отказать попытке записи поверх существующего каталога или загрузки несовместимого состояния.
3. При первом выпуске зафиксировать и проверить процедуру stop-only с отключением дальнейшей раздачи оператором. В отчёте явно различить проверенную паузу и полноценный откат.

## Out of scope

Без автоматической рассылки, доступа к аккаунтам, загрузки в магазин, изменений критериев Demo и удаления пользовательских профилей.

## Invariants

Выходы только в диагностическом корне. Доказательства должны относиться к проверенной ревизии. `DB/Documentation/00-Process/AGENTS.md:39`.

Отдельно фиксируются автоматическая проверка, наблюдение, производительность и решение владельца. См. `DB/Documentation/01-Requirements/EngineRequirements.md:165`.

## Tests

Будущие проверки для AC-02. Проект `tools/DeepSpaceSaga.Performance.Tests/DeepSpaceSaga.Performance.Tests.csproj`. Каждый метод ниже запускать отдельно. Наблюдаемый результат указан в Why.

- `Alpha6152.PreviousArchiveOnly`
- `Alpha6152.NewerProfileUntouched`
- `Alpha6152.FirstReleaseStops`

Из корня DSS, после загрузки функции из [регламента проверки](../../../AlphaChecks.md). Функция задаёт абсолютный --results-directory и ограничивает дерево процесса 300000 мс.

```powershell
Invoke-DssAlphaChecks -Case 6152 -Project 'tools/DeepSpaceSaga.Performance.Tests/DeepSpaceSaga.Performance.Tests.csproj' -Methods @('Alpha6152.PreviousArchiveOnly', 'Alpha6152.NewerProfileUntouched', 'Alpha6152.FirstReleaseStops') -Files @('tools/DeepSpaceSaga.Performance/Program.cs', 'tools/DeepSpaceSaga.Performance/AlphaRollback.cs', 'tools/DeepSpaceSaga.Performance.Tests/Alpha/Alpha6152.cs')
```

## Definition of Done

- Результат AC-02 воспроизведён, включая отрицательный случай. Проверены все перечисленные методы, приложены команды и результаты сборки и форматирования.
- Изменены только указанные файлы. Отдельно перечислены существующие падения, новые блокируют приёмку. Изменение интерфейса соответствует разделу Public API.
- Нет скрытых предположений и незакрытых зависимостей. Отметки о нативной и продуктовой проверке допустимы только при прямом наблюдении.

## Self-containment check

Граница — tooling, файлов с проверками — 3. Исходные условия и ожидаемый результат заданы выше. На уровне истории проверить следующий сценарий. Получить решение pilot без будущих наблюдений. После репетиции отката предъявить отдельную оценку wave. Подстановка старого SHA или критического дефекта запрещает выдачу.
