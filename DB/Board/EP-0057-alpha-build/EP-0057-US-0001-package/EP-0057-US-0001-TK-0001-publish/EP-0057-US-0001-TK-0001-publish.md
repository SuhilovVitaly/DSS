---
epic: EP-0057-alpha-build
story: EP-0057-US-0001-package
ticket: EP-0057-US-0001-TK-0001-publish
title: "Получить чистые выходы build и publish"
stage: implemented
approval_kind: workflow
layer: client
depends_on: []
files_touched: 3
serves: ["AC-01"]
created: 2026-12-24T06:54:11Z
revision: 3
---

# Получить чистые выходы build и publish

[История](../EP-0057-US-0001-package.md) · [Эпик](../../Documentation.md) · [Проверки](../../../AlphaChecks.md)

## Why

Как тестер я запускаю новую игру без выбора сценария и вижу журнал на паузе. Неверная сборка сообщает о несовместимости до начала игры. В папке нет отладочных точек.

**AC-01**. В build и publish альфы один Settings.json, есть AuroraV2 и _Shared, ссылка debugPoints отсутствует. Двойной флаг даёт ошибку сборки.

## Decisions

D-01. «Ты работаешь сам». [Полный запрос](../../Documentation.md). Отдельного продуктового решения по этому тикету нет.

## Assumptions

A1. Отдельное свойство DssAuroraAlpha. Значение campaignProfile остаётся demo для прямого старта. Канал определяется сборкой.

Зависимости — нет.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj` | Условие DssPublicDemo выбирает Demo и _Shared. `src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj:319` | Выбрать профиль и завести отдельные правила копирования |
| `src/DeepSpaceSaga.Client/AuroraAlpha.targets` | Новый файл в рамках тикета | Сформировать производные настройки и манифест в промежуточной папке сборки |
| `tests/DeepSpaceSaga.Client.Tests/Alpha/Alpha5711.cs` | Новый файл проверок | Проверить AC-01 методами ниже |

## Public API after the change

Проектируемое свойство MSBuild DssAuroraAlpha (по умолчанию false).

## Implementation steps

1. Добавить DssAuroraAlpha=true, определить DSS_AURORA_ALPHA и DSS_PUBLIC_DEMO для существующих запретов. Конфликт с DssPublicDemo=true остановить до копирования. До завершения TK-0002 полученный пакет предназначен только для сверки состава, его нельзя выдавать.
2. В альфе исключить оба старых набора сценариев и Settings. Из рабочих Settings.json и AuroraV2/ScenarioContent.json получить две выходные копии без debugPoints в манифесте. Явно сохранить defaultScenario AuroraV2 и профиль demo. Не править входы.
3. Включить только игровые файлы двух каталогов, без DebugPoints, Tests, Fixtures и *.test.json. Проверить исходные хэши и отсутствие дублей после повторного publish в пустые папки.
4. Проверить фактически вычисленные элементы проекта. У рабочих правил для Settings.json и Scenarios в `src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj:306` и строке 317 добавить условие отключения при DssAuroraAlpha. Одной константы DSS_PUBLIC_DEMO недостаточно, она не меняет свойство MSBuild. Оставить Data и общие игровые ассеты. У производных файлов ровно по одному TargetPath для build и publish, исходный манифест туда не копировать.
5. Не использовать общий выход между профилями. Повторить публикацию поверх собственной копии с добавленным чужим сценарием. Отказать при обнаружении постороннего файла в пакете, не удалять его автоматически. Проверить до передачи на контроль состава.

## Out of scope

Не менять публичную Demo, дефолт рабочей сборки, загрузчик или исходный пакет главы.

## Invariants

Показывать только подтверждённое состояние. Не блокировать рендер запросом мира. `DB/Documentation/01-Requirements/EngineRequirements.md:20`.

Защита от отладки не перекрывает вход в сюжетный бой. Установку читают, личный профиль не используют. См. `src/DeepSpaceSaga.Client/Program.cs:84` и `src/DeepSpaceSaga.Client/UI/SkiaWindow.cs:1284`.

## Tests

Будущие проверки для AC-01. Проект `tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj`. Каждый метод ниже запускать отдельно. Наблюдаемый результат указан в Why.

- `DeepSpaceSaga.Client.Tests.Alpha5711.OnlyChapterShips`
- `DeepSpaceSaga.Client.Tests.Alpha5711.DoubleFlagFails`
- `DeepSpaceSaga.Client.Tests.Alpha5711.InputsUnchanged`
- `DeepSpaceSaga.Client.Tests.Alpha5711.StaleScenarioBlocksReuse`

Из корня DSS, после загрузки функции из [регламента проверки](../../../AlphaChecks.md). Функция задаёт абсолютный --results-directory и ограничивает дерево процесса 300000 мс.

```powershell
Invoke-DssAlphaChecks -Case 5711 -Project 'tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj' -Methods @('DeepSpaceSaga.Client.Tests.Alpha5711.OnlyChapterShips', 'DeepSpaceSaga.Client.Tests.Alpha5711.DoubleFlagFails', 'DeepSpaceSaga.Client.Tests.Alpha5711.InputsUnchanged', 'DeepSpaceSaga.Client.Tests.Alpha5711.StaleScenarioBlocksReuse') -Files @('src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj', 'src/DeepSpaceSaga.Client/AuroraAlpha.targets', 'tests/DeepSpaceSaga.Client.Tests/Alpha/Alpha5711.cs')
```

## Definition of Done

- Результат AC-01 воспроизведён, включая отрицательный случай. Проверены все перечисленные методы, приложены команды и результаты сборки и форматирования.
- Изменены только указанные файлы. Отдельно перечислены существующие падения, новые блокируют приёмку. Изменение интерфейса соответствует разделу Public API.
- Нет скрытых предположений и незакрытых зависимостей. Отметки о нативной и продуктовой проверке допустимы только при прямом наблюдении.

## Self-containment check

Граница — client, файлов с проверками — 3. Исходные условия и ожидаемый результат заданы выше. На уровне истории проверить следующий сценарий. Сверить содержимое трёх чистых поставок, затем дважды открыть альфу без сети и доступа на запись в каталог игры.

## Исполнение

Введён отдельный профиль с производными JSON и защитой от повторного использования смешанного выхода. Исправлена несовместимость inline-задачи с runtime-сборкой Newtonsoft, используется копия под net472 из SDK. Alpha win-x64 self-contained publish собран, 33 файла сценариев, два каталога, одни настройки. Это промежуточная версия без готового старта. Сборка Release и проверка формата C# выполнены (журнал 11b.log в каталоге [реестра](../../Tickets.md)). Тесты на момент публикации NOT RUN, запланированы методы Alpha5711 после всех тикетов истории. Результат и SHA см. в реестре.
