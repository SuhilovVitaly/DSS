---
epic: EP-maintenance
story: EP-maintenance-US-0039-battle-frame-stall
ticket: EP-maintenance-US-0039-TK-0001-cursor-lifetime
title: Освобождение нативного курсора при смене изображения
stage: done
layer: client
depends_on: []
files_touched: 2
serves: [AC-1]
created: 2026-12-13T06:53:00Z
revision: 1
---

# Освобождение нативного курсора при смене изображения

## Why

В SkiaWindow.OnMouseMove смена Image у Custom в Silk.NET 2.21.0 заменяет указатель без DestroyCursor. Отдельная проба GLFW показала рост на 200 USER и 600 GDI за 200 смен. Инцидент в сборке [EP-0052](../../../../EP-0052-movement-forecast/Documentation.md) после обновления из main.

## Decisions

D1. Локальная правка Client с проверкой в DeepSpaceSaga.Client.Tests. Автономное исполнение по запросу владельца. Отдельного продуктового утверждения нет.

## Assumptions

A1. Сохраняем hotspot (0, 0) и прежнюю обработку отсутствующих изображений.

## Code context

| Путь | Назначение |
| --- | --- |
| `src/DeepSpaceSaga.Client/UI/SkiaWindow.cs` | OnLoad и OnMouseMove |
| `tests/DeepSpaceSaga.Client.Tests/WindowCursorTests.cs` | Новый тест протокола ICursor |

## Public API after the change

Внешние контракты без изменений.

## Implementation steps

1. Использовать один путь для начальной установки и смены.
2. Игнорировать совпадающие изображения. Освободить предыдущий Custom через Standard до назначения нового.
3. Проверить последовательность и фактический расход дескрипторов.

## Out of scope

Никаких Win32-вызовов в продукте, смены ресурсов или визуального дизайна.

## Invariants

Никаких изменений команд, ревизий, RNG, сохранений и исходов боя. Состояние окна принадлежит оконному потоку.

## Tests

WindowCursorTests, проба реального GLFW без игры на невидимом окне меньшего монитора. Лимит дерева каждого запуска 300000 мс. Артефакты только под D:/DeepSpaceSaga/artifacts/validation/dss-hang/.

## Definition of Done

Выполнен AC-1, проверены целевые тесты и git diff --check. Записаны наблюдения и границы проверки. Приёмка владельцем в реальном окне ведётся отдельно.

## Self-containment check

Зависимостей нет. Разрешённые файлы перечислены выше. Трассировка процесса 32380 не содержит стеков, связь конкретного метода с инцидентом требует отдельного подтверждения.

## Результат проверки

Техническая проверка AC-1 пройдена. Тесты WindowCursorTests прошли в Debug и Release. На отдельном невидимом окне GLFW исходная последовательность за 200 смен прибавляла 200 USER и 600 GDI. С исправленным методом за 10 000 смен осталось 6 USER и 16 GDI. После освобождения осталось 5 USER и 13 GDI. Это отдельный дефект, его связь с паузой на 13-м ходу не доказана.

Свидетельства — cursor.txt и cursor-patched.txt.

Каталог проверки — D:/DeepSpaceSaga/artifacts/validation/dss-hang/20261213-083643/. Целевые тесты Debug и Release пройдены. Проверка git diff --check пройдена. Игровое окно и приёмка владельцем остаются открытыми.
