---
epic: EP-maintenance
story: EP-maintenance-US-0105-ep62-save
stage: implemented
approval: workflow
---
# Сохранение ручного захода

## Входное техническое задание

По [ревью EP-0062](../../../EP-0062-aurora-manual-docking/Documentation.md) на b868654d2. Поручение на автономное исправление и публикацию получено в чате. План подготовлен автоматически.

## User story

При загрузке я получаю исходное назначение. Ошибка чтения оставляет мой текущий рейс доступным.

## Acceptance criteria

- AC-01. Parameters, Progress и StationAccessStates могут отсутствовать в JSON. Отклонить повреждённые данные через ScenarioException до установки мира и проверить следующий снимок старого рейса.
- AC-02. После удаления Docking ревизия выданной попытки ошибочно открывает переговоры. Сохранить старый кадр 0 и отклонять потерю назначения при положительной ревизии, включая повторный визит.

## Non-goals

Не менять тарифы, правила замков, формат Save22 или границы сценария.

## Dependencies

Реализованные истории EP-0062. Внутри истории порядок указан ниже.

## Approved ticket map

- [TK-0001](EP-maintenance-US-0105-TK-0001-structures/EP-maintenance-US-0105-TK-0001-structures.md) → AC-01 · P1-01 · Отклонять неполный кадр до установки мира
- [TK-0002](EP-maintenance-US-0105-TK-0002-revision/EP-maintenance-US-0105-TK-0002-revision.md) → AC-02 · P2-01 · Проверять наличие допуска по ревизии

## Completion evidence

Результаты каждого шага приведены в его карточке.

## Gaps and backlog

Операторская приёмка EP-0062 остаётся открытой.
