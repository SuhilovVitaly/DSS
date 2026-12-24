---
epic: EP-0057-alpha-build
story: EP-0057-US-0001-package
ticket: EP-0057-US-0001-TK-0003-isolate
title: "Разнести настройки и данные профилей"
stage: implemented
approval_kind: workflow
layer: client
depends_on: ["EP-0057-US-0001-TK-0002-start"]
files_touched: 5
serves: ["AC-03"]
created: 2026-12-24T06:54:11Z
revision: 2
---

# Разнести настройки и данные профилей

[История](../EP-0057-US-0001-package.md) · [Эпик](../../Documentation.md) · [Проверки](../../../AlphaChecks.md)

## Why

Как тестер я запускаю новую игру без выбора сценария и вижу журнал на паузе. Неверная сборка сообщает о несовместимости до начала игры. В папке нет отладочных точек.

**AC-03**. После изменения языка, боя, F10 и перезапуска изменяется только профиль альфы. Файлы установки, рабочие слоты и Demo совпадают побайтно.

## Decisions

D-01. «Ты работаешь сам». [Полный запрос](../../Documentation.md). Отдельного продуктового решения по этому тикету нет.

## Assumptions

A1. Отдельное свойство DssAuroraAlpha. Значение campaignProfile остаётся demo для прямого старта. Канал определяется сборкой.

Зависимости — [EP-0057-US-0001-TK-0002](../EP-0057-US-0001-TK-0002-start/EP-0057-US-0001-TK-0002-start.md).

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/PublicDemoProfile.cs` | Публичный StartPath жёстко выбирает Demo. `src/DeepSpaceSaga.Client/PublicDemoProfile.cs:20` | Развести путь профиля и переменную для проверок |
| `src/DeepSpaceSaga.Client/Program.cs` | Фабрика проверяет путь до разрешения владельца сценария. `src/DeepSpaceSaga.Client/Program.cs:84` | Разделить изменяемые данные и каталоги установки |
| `src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalBattleMetrics.cs` | Обычная папка боевых метрик общая для профилей. `src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalBattleMetrics.cs:23` | Отделить отчёты боя альфы |
| `src/DeepSpaceSaga.Client/UI/SkiaWindow.cs` | Ручной снимок использует папку журнала. `src/DeepSpaceSaga.Client/UI/SkiaWindow.cs:1166` | Вынести подробную диагностику запуска за явный признак проверки и проверить F10 |
| `tests/DeepSpaceSaga.Client.Tests/Alpha/Alpha5713.cs` | Новый файл проверок | Проверить AC-03 методами ниже |

## Public API after the change

Новая переменная процесса DSS_ALPHA_PROFILE_ROOT, только абсолютный путь к изолированному профилю.

## Implementation steps

1. Для альфы по умолчанию использовать LocalApplicationData/DeepSpaceSaga/AuroraAlpha, игнорировать DSS_DEMO_PROFILE_ROOT. При проверке принимать абсолютный отдельный DSS_ALPHA_PROFILE_ROOT вне установки. Не заменять имеющиеся предпочтения.
2. Перенести боевые и учебные метрики под профиль, сохранить приоритет явного DSS_VALIDATION_ROOT. В Program и SkiaWindow ограничить STARTUP DIAG режимом диагностики. При отказе записи профиля ещё до инициализации журнала показать понятное сообщение и завершить запуск без изменения слотов.
3. Проверить путь с пробелами и кириллицей, два запуска и игровую папку только для чтения.

## Out of scope

Не менять публичную Demo, дефолт рабочей сборки, загрузчик или исходный пакет главы.

## Invariants

Показывать только подтверждённое состояние. Не блокировать рендер запросом мира. `DB/Documentation/01-Requirements/EngineRequirements.md:20`.

Защита от отладки не перекрывает вход в сюжетный бой. Установку читают, личный профиль не используют. См. `src/DeepSpaceSaga.Client/Program.cs:84` и `src/DeepSpaceSaga.Client/UI/SkiaWindow.cs:1284`.

## Tests

Будущие проверки для AC-03. Проект `tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj`. Каждый метод ниже запускать отдельно. Наблюдаемый результат указан в Why.

- `DeepSpaceSaga.Client.Tests.Alpha5713.SeparateRoots`
- `DeepSpaceSaga.Client.Tests.Alpha5713.KeepsPreferences`
- `DeepSpaceSaga.Client.Tests.Alpha5713.ReadOnlyInstall`

Из корня DSS, после загрузки функции из [регламента проверки](../../../AlphaChecks.md). Функция задаёт абсолютный --results-directory и ограничивает дерево процесса 300000 мс.

```powershell
Invoke-DssAlphaChecks -Case 5713 -Project 'tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj' -Methods @('DeepSpaceSaga.Client.Tests.Alpha5713.SeparateRoots', 'DeepSpaceSaga.Client.Tests.Alpha5713.KeepsPreferences', 'DeepSpaceSaga.Client.Tests.Alpha5713.ReadOnlyInstall') -Files @('src/DeepSpaceSaga.Client/PublicDemoProfile.cs', 'src/DeepSpaceSaga.Client/Program.cs', 'src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalBattleMetrics.cs', 'src/DeepSpaceSaga.Client/UI/SkiaWindow.cs', 'tests/DeepSpaceSaga.Client.Tests/Alpha/Alpha5713.cs')
```

## Definition of Done

- Результат AC-03 воспроизведён, включая отрицательный случай. Проверены все перечисленные методы, приложены команды и результаты сборки и форматирования.
- Изменены только указанные файлы. Отдельно перечислены существующие падения, новые блокируют приёмку. Изменение интерфейса соответствует разделу Public API.
- Нет скрытых предположений и незакрытых зависимостей. Отметки о нативной и продуктовой проверке допустимы только при прямом наблюдении.

## Self-containment check

Граница — client, файлов с проверками — 5. Исходные условия и ожидаемый результат заданы выше. На уровне истории проверить следующий сценарий. Сверить содержимое трёх чистых поставок, затем дважды открыть альфу без сети и доступа на запись в каталог игры.

## Исполнение

Настройки копируются один раз. У альфы свой профиль и BattleMetrics, учебные отчёты берут тот же путь, F10 следует InterfaceLog. Явный DSS_VALIDATION_ROOT имеет приоритет для диагностики. Проверяем доступность профиля до инициализации журнала, STARTUP DIAG включается через DSS_STARTUP_DIAG=1. Проверка реальных ACL и ввода оставлена оператору. Сборка Release и проверка формата C# выполнены (журнал 13.log в каталоге [реестра](../../Tickets.md)). Тесты на момент публикации NOT RUN, запланированы методы Alpha5713 после всех тикетов истории. Результат и SHA см. в реестре.
