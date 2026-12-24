---
epic: EP-maintenance
story: EP-maintenance-US-0099-alpha-console
ticket: EP-maintenance-US-0099-alpha-console-TK-0002-next
stage: done
layer: client
depends_on: ["EP-maintenance-US-0099-alpha-console-TK-0001-console"]
files_touched: 5
serves: ["AC-02"]
---
# Восстановить next в реестре консоли

[История](../EP-maintenance-US-0099-alpha-console.md) · [Исходное решение EP-0057](../../../../EP-0057-alpha-build/Documentation.md)

## Why

Запрос игрока отменяет запрет консольных команд закрытой альфы.

## Decisions

help перечисляет next в альфе и рабочей сборке. Правила занятости и диалога сохраняются.

## Assumptions

Остальные ограничения альфы сохраняются.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/DebugConsole/DebugCommandCatalog.cs` | Правило EP-0057 | Восстановить next в реестре консоли |
| `src/DeepSpaceSaga.Client/UI/DebugConsole/NextDebugCommand.cs` | Правило EP-0057 | Восстановить next в реестре консоли |
| `tests/DeepSpaceSaga.Client.Tests/Ep0051Us0001Tk0004Tests.cs` | Правило EP-0057 | Восстановить next в реестре консоли |
| `tests/DeepSpaceSaga.Client.Tests/Ep0051Us0004Tk0003Tests.cs` | Правило EP-0057 | Восстановить next в реестре консоли |
| `tests/DeepSpaceSaga.Client.Tests/Ep0051Us0005Tk0005Tests.cs` | Правило EP-0057 | Восстановить next в реестре консоли |

## Public API after the change

Существующий интерфейс команд сохраняется.

## Implementation steps

Восстановить next в реестре консоли. Проверить по AC-02 истории.

## Out of scope

Песочница, панель настройки двигателей и выбор кампании.

## Invariants

Сценарий aurora/2, отдельный профиль и изоляция обычного продолжения.

## Tests

Ep0051Us0001Tk0004Tests, Ep0051Us0004Tk0003Tests, Ep0051Us0005Tk0005Tests. Проверка Release, лимит 300000 мс на процесс тестов.

## Definition of Done

Критерий подтверждён, проверен diff, результаты записаны в истории.

## Self-containment check

См. перечень файлов и требуемое поведение выше.

## Проверка

Выполнено. [Результаты и пути к доказательствам](../EP-maintenance-US-0099-alpha-console.md#completion-evidence).
