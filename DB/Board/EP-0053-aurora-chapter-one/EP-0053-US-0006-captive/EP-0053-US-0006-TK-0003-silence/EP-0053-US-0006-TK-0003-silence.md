---
epic: EP-0053-aurora-chapter-one
story: EP-0053-US-0006-captive
ticket: EP-0053-US-0006-TK-0003-silence
title: "Оформить три кадра допроса"
stage: implemented
approval_kind: workflow
layer: content-data
depends_on: [EP-0053-US-0006-TK-0002-conceal]
files_touched: 5
serves: [AC-3]
created: 2026-12-14T10:27:42Z
revision: 2
---

# Оформить три кадра допроса

## Why

[Гарантированная пленная и безрезультатный допрос](../EP-0053-US-0006-captive.md). Любая победа приводит к короткому допросу одной пилотки. Игрок слышит отказ отвечать и приказывает отправить её в обычную тюремную камеру.

## Decisions

D2 · «Противник не выходит на связь несмотря на попытки капитана связаться с ним.»

D3 · «Игрок узнает об этом только на "Авроре" от особиста»

## Assumptions

A4. Информация о природе пленной закрыта до встречи с оперативником. См. [договорённости по реализации](../../Documentation.md#условия-реализации).

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Dialogues/interrogation.json` | Новый файл по плану | Оформить три кадра допроса |
| `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Locale/Russian.json` | Вводится в US-0004-TK-0003 | Согласовать ключи и подстановки RU для этой истории |
| `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Locale/English.json` | Вводится в US-0004-TK-0003 | Согласовать ключи и подстановки EN для этой истории |
| `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Story/opening.json` | Вводится в US-0004-TK-0005 | Оформить три кадра допроса |
| `tests/DeepSpaceSaga.Client.Tests/Aurora/Ep0053Us0006Tk0003Tests.cs` | Новый файл по плану | Проверить AC-3 через SilenceAcceptance |

## Public API after the change

Пакет aurora v2. Dialogues/interrogation.json, Locale/Russian.json, Locale/English.json, Story/opening.json. Ссылки и словари проверяет загрузчик пакета.

## Implementation steps

1. Собрать Д1–Д3, сохранить фактическую личность и фон обычной камеры.
2. Привязать оба вопроса к молчанию и единому выходу.
3. Гарантировать сценарный резерв пилотки даже при отсутствии подходящих кандидатов среди обычной добычи.
4. Использовать реальную личность из результата. Д3 подтверждает заключение. Финальную регистрацию сцены и фона выполняет TK-0005.

## Out of scope

A4. Информация о природе пленной закрыта до встречи с оперативником. Границы записи определяет таблица Code context.

## Invariants

Миром владеет Engine, UI читает подтверждённое состояние. Сбой и повтор не дублируют событие, новый пакет проверяется до подмены сессии. См. DB/Documentation/01-Requirements/EngineRequirements.md:13, :44, :156.

## Tests

**AC-3** При каждом выборе один и тот же портрет переходит из итогов в допрос, выход не возвращает на прежний курс.

Проект `tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj`. Добавить одиночный тест `SilenceAcceptance` для AC-3. Выполнить после истории в [подготовленном окружении с лимитом 300000 мс](../../Documentation.md#проверки-при-исполнении).

~~~powershell
Invoke-AuroraCheck tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj DeepSpaceSaga.Client.Tests.Ep0053Us0006Tk0003Tests.SilenceAcceptance 'tests/DeepSpaceSaga.Client.Tests/Aurora/Ep0053Us0006Tk0003Tests.cs'
~~~

## Definition of Done

- Выполнены все шаги в пределах Code context и соблюдены инварианты.
- Подтверждён AC-3. При каждом выборе один и тот же портрет переходит из итогов в допрос, выход не возвращает на прежний курс.
- Проверки функциональности, сборки и формата выполнены на версии истории. Отдельно указать исходные сбои и проверки оператора.
- Фактический результат и оставшиеся ограничения записаны в Board.

## Self-containment check

Условия и контрольные значения — [в эпике](../../Documentation.md#условия-реализации). Порядок указан в [карте истории](../EP-0053-US-0006-captive.md#approved-ticket-map). Результат проверяется по AC-3.

## Исполнение

Добавлены три кадра Д1–Д3, варианты вопросов и локализации. Закрытие итогов открывает сцену для подтверждённой пленной. Фон и резерв регистрируются в TK-0005.

Сборка Debug прошла. Формат C# проверен. Проверка истории US-0006 пройдена на 15302a299df3708ab15bc47ac96e8fa606b513e1. Игра не запускалась.
