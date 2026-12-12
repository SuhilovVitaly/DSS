---
epic: EP-0048-aurora-system
story: EP-0048-US-0001-scenario-selection
title: "Рабочая новая игра и явный выбор Demo"
stage: implemented
approval_kind: delegated-planning
dependencies: [EP-0048-US-0004-single-station]
created: 2026-12-12T08:10:55Z
source_request: "В рабочей сборке дать прямой старт в Авроре и возможность явно выбрать прежнее демо."
current_review: complete
revision: 2
---

# Рабочая новая игра и явный выбор Demo

## Входное техническое задание

В рабочей сборке дать прямой старт в Авроре и возможность явно выбрать прежнее демо. [Решения и фактические ограничения](../Documentation.md).

## User story

Игрок начинает «Аврору» кнопкой новой игры независимо от наличия сохранений. Отдельное действие выбора предлагает «Аврору» и прежнее Demo. Публичная версия сохраняет старое меню.

## Acceptance criteria

- **AC-01.** С пустым и заполненным каталогом слотов «Новая игра» в рабочем профиле открывает aurora. В списке ровно два выбора, явный Demo запускает пять станций и исходную засаду.
- **AC-02.** Скрытые и служебные каталоги не появляются. Отмена выбора сохраняет прежнюю сессию и слоты. Ошибка загрузки возвращает понятное сообщение, доступен исправный другой сценарий.
- **AC-03.** В public как с чистым, так и со старым профилем доступны только прежние запуск и продолжение. Выбор Aurora через явный путь отклонён.

## Completion evidence

В public как с чистым, так и со старым профилем доступны только прежние запуск и продолжение. Выбор Aurora через явный путь отклонён. Сохранить свидетельства проверок из карты и отдельно указать, что проверялось только автоматически.

## Non-goals

Изменение командной строки, прямой технический запуск тестовых миров, вмешательство в чужие сохранения.

## Dependencies

- [EP-0048-US-0004-single-station](../EP-0048-US-0004-single-station/EP-0048-US-0004-single-station.md) — Одностанционный мир с доступной засадой.

## Invariants

Только профиль aurora рабочей сборки использует мир с единственной станцией и вступление без межстанционной экономики. Demo сохраняет прежние правила и пять станций.

## Decisions and review log

D. «Сделать отдельный одностанционный сценарий по умолчанию, прежний оставить доступным для выбора.» Уточнение — «Пока только в рабочей сборке. Публичное демо сохранить без изменений.» Замер — «100×, максимальная скорость времени на карте.» Время записи решений см. в [журнале эпика](../Documentation.md).

Запись UTC 2026-12-12T08:48:30Z. «сделай все что считаешь правильным по результатам своего анализа - я хочу чтобы эпики были готовы к работе». Разрешена самостоятельная детализация. План и карта тикетов приняты по процедуре подготовки. Персонального утверждения этой редакции и приёмки реализации нет.

## Approved ticket map

| ID | Результат | Layer | Зависит от | Критерии |
|---|---|---|---|---|
| [EP-0048-US-0001-TK-0001-catalog](EP-0048-US-0001-TK-0001-catalog/EP-0048-US-0001-TK-0001-catalog.md) | Список и разрешение старта | local-client | EP-0048-US-0004-TK-0005-opening-only | AC-01, AC-02 |
| [EP-0048-US-0001-TK-0002-settings](EP-0048-US-0001-TK-0002-settings/EP-0048-US-0001-TK-0002-settings.md) | Два профиля настроек запуска | content-data | EP-0048-US-0001-TK-0001-catalog | AC-01, AC-03 |
| [EP-0048-US-0001-TK-0003-public-default](EP-0048-US-0001-TK-0003-public-default/EP-0048-US-0001-TK-0003-public-default.md) | Загрузка настроек по профилю | client | EP-0048-US-0001-TK-0002-settings | AC-01, AC-03 |
| [EP-0048-US-0001-TK-0004-menu](EP-0048-US-0001-TK-0004-menu/EP-0048-US-0001-TK-0004-menu.md) | Явный выбор в меню рабочей сборки | client | EP-0048-US-0001-TK-0003-public-default | AC-01, AC-02, AC-03 |
| [EP-0048-US-0001-TK-0005-profile-assumptions](EP-0048-US-0001-TK-0005-profile-assumptions/EP-0048-US-0001-TK-0005-profile-assumptions.md) | Проверить обе политики запуска и явные импорты | engine | EP-0048-US-0001-TK-0004-menu | AC-01 |
| [EP-0048-US-0001-TK-0006-unique-owner](EP-0048-US-0001-TK-0006-unique-owner/EP-0048-US-0001-TK-0006-unique-owner.md) | Проверить единственного владельца до запуска | client | EP-0048-US-0001-TK-0005-profile-assumptions | AC-02 |
| [EP-0048-US-0001-TK-0007-catalog-crew](EP-0048-US-0001-TK-0007-catalog-crew/EP-0048-US-0001-TK-0007-catalog-crew.md) | Показать численность экипажа из проверенного мира | engine | EP-0048-US-0001-TK-0006-unique-owner | AC-01 |

## Gaps and backlog

A. Существующий профиль development сохраняет свои служебные возможности. Профиль обычной рабочей сборки выставляет defaultScenario Aurora. Публичный пакет использует отдельную настройку Demo, включая старые пользовательские профили. Реализация и доказательства проверок запланированы. Приёмка в реальном окне остаётся владельцу.

Исправление добавлено после cd1016e6.

## Проверка истории

AC-01…03. Сверил прямой старт с двумя состояниями каталога слотов, обработчики выбора, отказов и отмены и public с прежней настройкой. В us1 обнаружено старое ожидание импорта задания для default. TK-0005 проверяет оба профиля. В us1b-Public использована сборка pub1 с DssPublicDemo=true. Нативная навигация остаётся оператору.

Проверено на `4bff6ed91d0c618c2ea491d90a422a2799db953a` в Debug. Игра NOT RUN, оператор. Команды и TRX сохранены в каталогах прогонов.

- us1b-Engine — 43/43, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0048/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Engine.Tests/debug/DeepSpaceSaga.Engine.Tests.dll --filter FullyQualifiedName~Ep0048|FullyQualifiedName~Ep0050|FullyQualifiedName~DemoEp0043 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0048\20261212-01a2697f\us1b-Engine --logger trx;LogFileName=us1b-Engine.trx`.
- us1b-Client — 12/12, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0048/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0048|FullyQualifiedName~Ep0050Us0001Tk0004|FullyQualifiedName~Ep0050Us0008 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0048\20261212-01a2697f\us1b-Client --logger trx;LogFileName=us1b-Client.trx`.
- us1b-Public — 4/4, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0048/20261212-01a2697f/pub1/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0048Us0001|FullyQualifiedName~Ep0050Us0001Tk0004|FullyQualifiedName~Ep0048Us0005 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0048\20261212-01a2697f\us1b-Public --logger trx;LogFileName=us1b-Public.trx`.

Исправление добавлено после f46f55ce.

Исправление добавлено после 752d1667.

## Проверка истории

Повтор после ревью. В review1 недоставало файла носителя в тестовой копии. review1b проверил отказ до старта при дубликате, численность обоих экипажей, доступность служб и меню. Поставка public повторно проверяется на итоговой версии.

Проверено на `82c5cc4318cc4dc4588f2d26d34f0789b0f5af46` в Debug. Игра NOT RUN, оператор. Команды и TRX сохранены в каталогах прогонов.

- review1b-Engine — 56/56, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0048/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Engine.Tests/debug/DeepSpaceSaga.Engine.Tests.dll --filter FullyQualifiedName~Ep0048|FullyQualifiedName~Ep0050|FullyQualifiedName~DemoEp0043|FullyQualifiedName~Ep0047 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0048\20261212-01a2697f\review1b-Engine --logger trx;LogFileName=review1b-Engine.trx`.
- review1b-Client — 15/15, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0048/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0048|FullyQualifiedName~Ep0050Us0001Tk0004|FullyQualifiedName~Ep0050Us0008 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0048\20261212-01a2697f\review1b-Client --logger trx;LogFileName=review1b-Client.trx`.
