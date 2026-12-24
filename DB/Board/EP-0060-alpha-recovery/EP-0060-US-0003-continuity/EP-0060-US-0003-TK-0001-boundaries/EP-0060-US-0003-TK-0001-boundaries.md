---
epic: EP-0060-alpha-recovery
story: EP-0060-US-0003-continuity
ticket: EP-0060-US-0003-TK-0001-boundaries
title: "Сравнить состояния на двух сторонах важных переходов"
stage: implemented
approval_kind: workflow
layer: local-client
depends_on: ["EP-0060-US-0002-TK-0004-retry", "EP-0057-US-0003-TK-0002-manifest", "EP-0059-US-0004-TK-0002-detour", "EP-0059-US-0005-TK-0004-warning"]
files_touched: 2
serves: ["AC-01"]
created: 2026-12-24T06:54:11Z
revision: 2
---

# Сравнить состояния на двух сторонах важных переходов

[История](../EP-0060-US-0003-continuity.md) · [Эпик](../../Documentation.md) · [Проверки](../../../AlphaChecks.md)

## Why

После выхода я продолжаю с последней пригодной записи. Предметы, долги и решения соответствуют сохранённому моменту. Финальный скан и поражение нельзя получить дважды.

**AC-01**. После нового соединения сохраняются герой, цель, остаток топлива, груз, платежи, модули и итог. Предбоевой мир начинает бой сначала, проигравший запуск не воскресает.

## Decisions

D-01. «Ты работаешь сам». [Полный запрос](../../Documentation.md). Отдельного продуктового решения по этому тикету нет.

## Assumptions

A3. Матрица проверяет реальное закрытие соединения и создание нового. Нативный перезапуск поставленного EXE остаётся отдельной проверкой.

Зависимости — [EP-0060-US-0002-TK-0004](../../EP-0060-US-0002-disk/EP-0060-US-0002-TK-0004-retry/EP-0060-US-0002-TK-0004-retry.md), [EP-0057-US-0003-TK-0002](../../../EP-0057-alpha-build/EP-0057-US-0003-inspect/EP-0057-US-0003-TK-0002-manifest/EP-0057-US-0003-TK-0002-manifest.md), [EP-0059-US-0004-TK-0002](../../../EP-0059-alpha-voyage/EP-0059-US-0004-economy/EP-0059-US-0004-TK-0002-detour/EP-0059-US-0004-TK-0002-detour.md), [EP-0059-US-0005-TK-0004](../../../EP-0059-alpha-voyage/EP-0059-US-0005-return-range/EP-0059-US-0005-TK-0004-warning/EP-0059-US-0005-TK-0004-warning.md).

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `tests/DeepSpaceSaga.Client.Tests/Alpha/AlphaRestartPath.cs` | Новый файл в рамках тикета | Подготовить путь без точек отладки через локальную сессию |
| `tests/DeepSpaceSaga.Client.Tests/Alpha/Alpha6031.cs` | Новый файл проверок | Проверить AC-01 методами ниже |

## Public API after the change

No API change. В этом тикете изменяется только проверочный код.

## Implementation steps

1. Открыть нормальный пакет, зафиксировать обе стороны засады, профиля, первой стыковки, оплаты пары, обмена, найма и скана. В каждом случае дождаться стабильной записи и закрыть соединение.
2. Пройти от чтения диска до первого снимка дважды. Сравнить runId, экипаж, факты, деньги, время, занятые места и позиции на одинаковой игровой границе. Повтор старой команды после загрузки не должен менять последствия.
3. Проверить отдельный терминальный запуск и активный бой базы, где Save запрещён. Проверки делить по методам.

## Out of scope

Не смешивать слоты разных профилей для миграции. Не сериализовать активный ход боя. Не лечить дефект изменением эталона задним числом.

## Invariants

Проверять кандидата до смены сессии. Исходное сохранение остаётся доступным при отказе. `DB/Documentation/01-Requirements/EngineRequirements.md:163`.

Сохраняется владелец aurora/2 и идентификатор запуска. Поражённый запуск не восстанавливается. См. `src/DeepSpaceSaga.Engine.LocalClient/SaveSlotRepository.cs:15`.

## Tests

Будущие проверки для AC-01. Проект `tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj`. Каждый метод ниже запускать отдельно. Наблюдаемый результат указан в Why.

- `DeepSpaceSaga.Client.Tests.Alpha6031.OpeningAndPilot`
- `DeepSpaceSaga.Client.Tests.Alpha6031.PierAndPayment`
- `DeepSpaceSaga.Client.Tests.Alpha6031.HullAndScan`
- `DeepSpaceSaga.Client.Tests.Alpha6031.DefeatAndBase`

Из корня DSS, после загрузки функции из [регламента проверки](../../../AlphaChecks.md). Функция задаёт абсолютный --results-directory и ограничивает дерево процесса 300000 мс.

```powershell
Invoke-DssAlphaChecks -Case 6031 -Project 'tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj' -Methods @('DeepSpaceSaga.Client.Tests.Alpha6031.OpeningAndPilot', 'DeepSpaceSaga.Client.Tests.Alpha6031.PierAndPayment', 'DeepSpaceSaga.Client.Tests.Alpha6031.HullAndScan', 'DeepSpaceSaga.Client.Tests.Alpha6031.DefeatAndBase') -Files @('tests/DeepSpaceSaga.Client.Tests/Alpha/AlphaRestartPath.cs', 'tests/DeepSpaceSaga.Client.Tests/Alpha/Alpha6031.cs')
```

## Definition of Done

- Результат AC-01 воспроизведён, включая отрицательный случай. Проверены все перечисленные методы, приложены команды и результаты сборки и форматирования.
- Изменены только указанные файлы. Отдельно перечислены существующие падения, новые блокируют приёмку. Изменение интерфейса соответствует разделу Public API.
- Нет скрытых предположений и незакрытых зависимостей. Отметки о нативной и продуктовой проверке допустимы только при прямом наблюдении.

## Self-containment check

Граница — local-client, файлов с проверками — 2. Исходные условия и ожидаемый результат заданы выше. На уровне истории проверить следующий сценарий. Для каждого контрольного перехода сопоставить исходную и повторно открытую сессии. Повредить только тестовую копию, подтвердить выбор более старого мира и владельца.

## Исполнение

Два чтения первого снимка и повтор команды после перезапуска. Проверяются обычные соединения и Save22 без сценарных точек. В тесте боя детерминированно задаётся исход дронов. Для поздних границ используются подготовка оплаченного рейса, заданный баланс и координаты. Экономический маршрут проверяется отдельно. Сборка Release и проверка формата изменённых файлов C# прошли. Журналы в каталоге 31 [реестра](../../Tickets.md). Тесты на этом этапе NOT RUN. Методы из Tests и регрессии запланированы после публикации всех тикетов US-0003.
