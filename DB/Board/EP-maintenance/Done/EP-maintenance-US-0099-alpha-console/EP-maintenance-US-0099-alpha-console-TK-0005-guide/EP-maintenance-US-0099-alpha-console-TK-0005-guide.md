---
epic: EP-maintenance
story: EP-maintenance-US-0099-alpha-console
ticket: EP-maintenance-US-0099-alpha-console-TK-0005-guide
stage: done
layer: docs
depends_on: ["EP-maintenance-US-0099-alpha-console-TK-0004-package"]
files_touched: 4
serves: ["AC-05"]
---
# Согласовать инструкции к консоли и проверке канала

[История](../EP-maintenance-US-0099-alpha-console.md) · [Исходное решение EP-0057](../../../../EP-0057-alpha-build/Documentation.md)

## Why

Запрос игрока отменяет запрет консольных команд закрытой альфы.

## Decisions

В текущих инструкциях различаются альфа и публичная Demo.

## Assumptions

Остальные ограничения альфы сохраняются.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `DB/Documentation/04-Engineering/DebugConsole.md` | Правило EP-0057 | Согласовать инструкции к консоли и проверке канала |
| `DB/Documentation/06-Tooling/DemoRelease.md` | Правило EP-0057 | Согласовать инструкции к консоли и проверке канала |
| `DB/Board/AlphaChecks.md` | Правило EP-0057 | Согласовать инструкции к консоли и проверке канала |
| `DB/Board/PlayableAlpha.md` | Правило EP-0057 | Согласовать инструкции к консоли и проверке канала |

## Public API after the change

Существующий интерфейс команд сохраняется.

## Implementation steps

Согласовать инструкции к консоли и проверке канала. Проверить по AC-05 истории.

## Out of scope

Песочница, панель настройки двигателей и выбор кампании.

## Invariants

Сценарий aurora/2, отдельный профиль и изоляция обычного продолжения.

## Tests

Сверка относительных ссылок и git diff --check. Проверка Release, лимит 300000 мс на процесс тестов.

## Definition of Done

Критерий подтверждён, проверен diff, результаты записаны в истории.

## Self-containment check

См. перечень файлов и требуемое поведение выше.

## Проверка

Выполнено. [Результаты и пути к доказательствам](../EP-maintenance-US-0099-alpha-console.md#completion-evidence).
