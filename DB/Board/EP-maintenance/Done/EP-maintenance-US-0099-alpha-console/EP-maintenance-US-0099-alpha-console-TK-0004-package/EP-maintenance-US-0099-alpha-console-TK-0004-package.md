---
epic: EP-maintenance
story: EP-maintenance-US-0099-alpha-console
ticket: EP-maintenance-US-0099-alpha-console-TK-0004-package
stage: done
layer: tooling
depends_on: ["EP-maintenance-US-0099-alpha-console-TK-0003-points"]
files_touched: 3
serves: ["AC-04"]
---
# Проверять штатный каталог и отказывать при лишних файлах

[История](../EP-maintenance-US-0099-alpha-console.md) · [Исходное решение EP-0057](../../../../EP-0057-alpha-build/Documentation.md)

## Why

Запрос игрока отменяет запрет консольных команд закрытой альфы.

## Decisions

Проверка комплекта требует штатный каталог. Лишние отладочные данные запрещены.

## Assumptions

Остальные ограничения альфы сохраняются.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `tools/DeepSpaceSaga.Performance/AlphaPackage.cs` | Правило EP-0057 | Проверять штатный каталог и отказывать при лишних файлах |
| `tools/DeepSpaceSaga.Performance/ScenarioPackageCheck.cs` | Правило EP-0057 | Проверять штатный каталог и отказывать при лишних файлах |
| `tools/DeepSpaceSaga.Performance.Tests/Alpha/Alpha5732.cs` | Правило EP-0057 | Проверять штатный каталог и отказывать при лишних файлах |

## Public API after the change

Существующий интерфейс команд сохраняется.

## Implementation steps

Проверять штатный каталог и отказывать при лишних файлах. Проверить по AC-04 истории.

## Out of scope

Песочница, панель настройки двигателей и выбор кампании.

## Invariants

Сценарий aurora/2, отдельный профиль и изоляция обычного продолжения.

## Tests

Alpha5732.MissingAssetFails, Alpha5732.ExtraDebugPathFails, Alpha5732.RoundTripManifest. Проверка Release, лимит 300000 мс на процесс тестов.

## Definition of Done

Критерий подтверждён, проверен diff, результаты записаны в истории.

## Self-containment check

См. перечень файлов и требуемое поведение выше.

## Проверка

Выполнено. [Результаты и пути к доказательствам](../EP-maintenance-US-0099-alpha-console.md#completion-evidence).
