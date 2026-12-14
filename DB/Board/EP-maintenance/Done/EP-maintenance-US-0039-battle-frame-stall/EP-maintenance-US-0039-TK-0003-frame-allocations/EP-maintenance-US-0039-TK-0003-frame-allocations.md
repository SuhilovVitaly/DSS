---
epic: EP-maintenance
story: EP-maintenance-US-0039-battle-frame-stall
ticket: EP-maintenance-US-0039-TK-0003-frame-allocations
title: Сокращение выделений при рисовании тактического боя
stage: done
layer: client
depends_on: []
files_touched: 4
serves: [AC-3]
created: 2026-12-13T06:53:00Z
revision: 1
---

# Сокращение выделений при рисовании тактического боя

## Why

Профиль 440 кадров исходной сборки выявил повторные создания SKPaint и внутренних таблиц SkiaSharp в BattleDesign.Stroke и BattleTypography.TextPaint. Инцидент в сборке [EP-0052](../../../../EP-0052-movement-forecast/Documentation.md) после обновления из main.

## Decisions

D1. Локальная правка Client с проверкой в DeepSpaceSaga.Client.Tests. Автономное исполнение по запросу владельца. Отдельного продуктового утверждения нет.

## Assumptions

A1. Растровое сравнение при том же времени проверяет пиксели программного рендера. Целевой FPS требует отдельной нативной проверки.

## Code context

| Путь | Назначение |
| --- | --- |
| `src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/BattleDesign.cs` | Stroke, Measure, T и Round |
| `src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalBattleScreen.cs` | Границы покадрового использования |
| `src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/BattleFramePaints.cs` | Локальное владение красками |
| `tests/DeepSpaceSaga.Client.Tests/TacticalBattle/BattleFramePaintsTests.cs` | Сравнение растрового результата и выделений |

## Public API after the change

Внешние контракты без изменений.

## Implementation steps

1. Переиспользовать одинаково настроенные краски в границах кадра.
2. Проверить смену цветов, шрифтов, выравнивания, заливки и штриха. Не оставлять эффект предыдущего вызова.
3. Сравнить результат с исходной сборкой на одних данных.

## Out of scope

Не менять стили, контракты скинов и работу GPU.

## Invariants

Никаких изменений команд, ревизий, RNG, сохранений и исходов боя. Состояние окна принадлежит оконному потоку.

## Tests

BattleFramePaintsTests, тематические тесты и попарное сравнение контрольных кадров, метрик и выделенных байтов. Лимит дерева каждого запуска 300000 мс. Артефакты только под D:/DeepSpaceSaga/artifacts/validation/dss-hang/.

## Definition of Done

Выполнен AC-3, проверены целевые тесты и git diff --check. Записаны наблюдения и границы проверки. Приёмка владельцем в реальном окне ведётся отдельно.

## Self-containment check

Зависимостей нет. Разрешённые файлы перечислены выше. Трассировка процесса 32380 не содержит стеков, связь конкретного метода с инцидентом требует отдельного подтверждения.

## Результат проверки

Техническая проверка AC-3 пройдена. BattleFramePaintsTests проверяют пиксели, вложенность и освобождение ресурсов при исключении. В четырёх режимах по 110 кадров среднее выделение управляемой памяти уменьшилось на 64–69% с учётом TK-0005. 17 отдельных хешей и 4 групповых хеша по 6 кадров совпали. Проверка проводилась на растровой поверхности 3440×1439. Прирост FPS в окне не измерялся. Фабрика BattleTypography осталась прежней.

Свидетельства — allocation-profile.txt, baseline.txt и frame-final.txt.

Каталог проверки — D:/DeepSpaceSaga/artifacts/validation/dss-hang/20261213-083643/. Целевые тесты Debug и Release пройдены. Проверка git diff --check пройдена. Игровое окно и приёмка владельцем остаются открытыми.
