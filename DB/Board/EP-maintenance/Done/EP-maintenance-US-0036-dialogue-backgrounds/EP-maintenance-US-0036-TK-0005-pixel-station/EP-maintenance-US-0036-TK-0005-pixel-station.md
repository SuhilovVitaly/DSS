---
ticket: EP-maintenance-US-0036-TK-0005
story: EP-maintenance-US-0036
stage: done
layer: content-data
files_touched: 3
---

# Пиксельный фон поста управления для пролога

На экране связи приборы прежнего фона отвлекали внимание от лиц. Нарисовать отдельный квадратный фон для двух реплик пролога. В центре оставить крупные спокойные плоскости, по краям разместить консоль и световой индикатор. Проверить оба кадра в штатном размере.

## Code context

- `src/DeepSpaceSaga.Client/Images/Persons/Background/station-flight-control-pixel.png`
- `src/DeepSpaceSaga.Client/Data/Dialogues/demo-opening-ambush.json`
- `tests/DeepSpaceSaga.Client.Tests/DialogueScreenTests.cs`

## Запрос для встроенного ImageGen

Проверены оба кадра первого диалога в размере игры. Участники видны на новом фоне станции. [Первый кадр](D:/DeepSpaceSaga/artifacts/validation/dialogue-pixel-station/20261208-01a25522/engineer.png), [второй кадр](D:/DeepSpaceSaga/artifacts/validation/dialogue-pixel-station/20261208-01a25522/scanner.png), [10 пройденных тестов](D:/DeepSpaceSaga/artifacts/validation/dialogue-pixel-station/20261208-01a25522/dialogue.trx).

Square opaque pixel-art background plate for a 296 × 296 character portrait in Deep Space Saga. Empty orbital station flight control, eye-level view from beside a crew workstation. Compose for a large bust placed later in the center. The middle two thirds are broad unbroken muted blue-grey steel wall planes, softly lit, mid-dark values to silhouette both pale hair and a dark uniform. At the far left only, a cropped low sloped console with one dim desaturated teal glass display; at the far right a single dark recessed bulkhead jamb with one small muted amber indicator. An understated chamfer at the ceiling suggests depth. Draw like a carefully hand-pixelled 1990s PC adventure-game background, native 128 by 128 sprite enlarged with crisp square pixels, stepped silhouettes, large contiguous pixel clusters, flat shading in a restrained 12-color slate/teal palette. Quiet middle, no highlights behind the head. Full-bleed environment only. No people, no UI, no frame, no text, no repeated consoles, no tiny knobs, rivets, cables, noise, dithering, blur or photographic textures.
