---
ticket: EP-maintenance-US-0036-TK-0002
story: EP-maintenance-US-0036
stage: done
layer: engine
files_touched: 2
---

# Выбор фона текущего узла

При построении снимка выбрать фон узла, затем фон диалога. Старые определения поддерживают оба отсутствующих поля.

## Code context

- `src/DeepSpaceSaga.Engine/Content/DialogueDefinition.cs`
- `src/DeepSpaceSaga.Engine/Dialogue/SimulationEngine.Dialogue.cs`

## Приёмка

Проверить передачу настройки из JSON до экрана на реальных данных пролога и штатный фон у диалога с пропущенным полем.

Прошли [15 тестов движка](D:/DeepSpaceSaga/artifacts/validation/dialogue-background/20261208-01a25522/Engine.trx). Переход к следующему узлу проверен также на [кадре с Верой и Астрид](D:/DeepSpaceSaga/artifacts/validation/dialogue-background/20261208-01a25522/scanner.png).
