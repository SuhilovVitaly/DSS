---
epic: EP-0057-alpha-build
story: EP-0057-US-0003-inspect
ticket: EP-0057-US-0003-TK-0002-manifest
title: "Сверить распакованный пакет и версию"
stage: implemented
approval_kind: workflow
layer: tooling
depends_on: ["EP-0057-US-0003-TK-0001-verify"]
files_touched: 5
serves: ["AC-02"]
created: 2026-12-24T06:54:11Z
revision: 3
---

# Сверить распакованный пакет и версию

[История](../EP-0057-US-0003-inspect.md) · [Эпик](../../Documentation.md) · [Проверки](../../../AlphaChecks.md)

## Why

Как ответственный за сборку я проверяю распакованный архив тем же исполняемым файлом, которым пользуется игрок. В отчёте вижу версию, полноту установки и результат восстановления.

**AC-02**. Лишний сценарий, отладочный файл, недостающий ресурс, неверный SHA или сбой EXE закрывают выдачу. Валидная распаковка имеет воспроизводимый перечень байтов.

## Decisions

D-01. «Ты работаешь сам». [Полный запрос](../../Documentation.md). Отдельного продуктового решения по этому тикету нет.

## Assumptions

A3. Хэши сверяются с эталонным архивом конкретного кандидата. Размеры считаются после публикации.

Зависимости — [EP-0057-US-0003-TK-0001](../EP-0057-US-0003-TK-0001-verify/EP-0057-US-0003-TK-0001-verify.md).

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `tools/DeepSpaceSaga.Performance/Program.cs` | Команда demo-package имеет собственный обработчик. `tools/DeepSpaceSaga.Performance/Program.cs:37` | Выделить команду проверки альфы |
| `tools/DeepSpaceSaga.Performance/ScenarioPackageCheck.cs` | В публичной проверке разрешены лишь Demo и _Shared. `tools/DeepSpaceSaga.Performance/ScenarioPackageCheck.cs:15` | Изолировать список допустимых сценариев от Demo |
| `tools/DeepSpaceSaga.Performance/AlphaPackage.cs` | Новый файл в рамках тикета | Свести состав, хэши и отчёт проверки EXE |
| `tools/DeepSpaceSaga.Performance.Tests/Alpha/Alpha5732.cs` | Новый файл проверок | Проверить AC-02 методами ниже |
| `tools/DeepSpaceSaga.Performance/DemoReleaseAcceptance.cs` | Общую проверку девяти звуковых файлов нужно переиспользовать без требования Demo/scenario.json и без дублирования правил. | Изменить в пределах AC |

Расширение границы исполнения. Общую проверку девяти звуковых файлов нужно переиспользовать без требования Demo/scenario.json и без дублирования правил.

## Public API after the change

Проектируемая команда `alpha-package --package <dir> --commit <sha> --output <dir> [--reference <package.json> --archive <zip>]` → package.json с полями commit, archive, files, verification, status. Пара параметров обязательна для проверки выдаваемого архива. Без неё допустим только эталон publish с archive=null.

## Implementation steps

1. Сверить ровно AuroraV2 и _Shared под Scenarios, настройки, обе локали, граф, фоны, портреты, звук, runtime и SHA пяти игровых сборок. Включить в манифест путь, байты и SHA-256 каждого файла. Для каждой поставляемой группы включить в контрольную ведомость источник, владельца и подтверждение допустимости передачи. Нерешённый случай пометить OPEN для rights.
2. Вызвать --verify-aurora-alpha на чистой папке внутри output вне установки. Сопоставить SHA и повторить инвентаризацию установки после проверки.
3. При наличии --reference сравнить с ранее полученным манифестом сборки. Не переписывать его при отклонении. Диагностика указывает первый путь и полный список различий.
4. В режиме сверки посчитать archive как SHA-256 байтов переданного ZIP. Сопоставить записи архива с эталоном и фактической распаковкой по относительным путям, размерам и SHA-256. Проверить один корень установки и отсутствие дубликатов с учётом регистра Windows. Не допускать совпадения по одному лишь коммиту. Эталон publish без archive не является результатом приёмки распаковки.
5. Записать package.json за пределами дерева раздачи. Внешние инструкции, протоколы и отчёты туда не добавлять. Два ZIP с теми же файлами и разными байтами должны дать разные значения archive.

## Out of scope

Не запускать окно для проверки состава. Не использовать личный профиль и не считать проверку запуском игрока.

## Invariants

Выходы только в диагностическом корне. Доказательства должны относиться к проверенной ревизии. `DB/Documentation/00-Process/AGENTS.md:39`.

Защита от отладки не перекрывает вход в сюжетный бой. Установку читают, личный профиль не используют. См. `src/DeepSpaceSaga.Client/Program.cs:84` и `src/DeepSpaceSaga.Client/UI/SkiaWindow.cs:1284`.

## Tests

Будущие проверки для AC-02. Проект `tools/DeepSpaceSaga.Performance.Tests/DeepSpaceSaga.Performance.Tests.csproj`. Каждый метод ниже запускать отдельно. Наблюдаемый результат указан в Why.

- `Alpha5732.MissingAssetFails`
- `Alpha5732.ExtraDebugPathFails`
- `Alpha5732.WrongBuildFails`
- `Alpha5732.RoundTripManifest`
- `Alpha5732.DifferentZipSameCommit`

Из корня DSS, после загрузки функции из [регламента проверки](../../../AlphaChecks.md). Функция задаёт абсолютный --results-directory и ограничивает дерево процесса 300000 мс.

```powershell
Invoke-DssAlphaChecks -Case 5732 -Project 'tools/DeepSpaceSaga.Performance.Tests/DeepSpaceSaga.Performance.Tests.csproj' -Methods @('Alpha5732.MissingAssetFails', 'Alpha5732.ExtraDebugPathFails', 'Alpha5732.WrongBuildFails', 'Alpha5732.RoundTripManifest', 'Alpha5732.DifferentZipSameCommit') -Files @('tools/DeepSpaceSaga.Performance/Program.cs', 'tools/DeepSpaceSaga.Performance/ScenarioPackageCheck.cs', 'tools/DeepSpaceSaga.Performance/AlphaPackage.cs', 'tools/DeepSpaceSaga.Performance.Tests/Alpha/Alpha5732.cs')
```

## Definition of Done

- Результат AC-02 воспроизведён, включая отрицательный случай. Проверены все перечисленные методы, приложены команды и результаты сборки и форматирования.
- Изменены только указанные файлы. Отдельно перечислены существующие падения, новые блокируют приёмку. Изменение интерфейса соответствует разделу Public API.
- Нет скрытых предположений и незакрытых зависимостей. Отметки о нативной и продуктовой проверке допустимы только при прямом наблюдении.

## Self-containment check

Граница — tooling, файлов с проверками — 4. Исходные условия и ожидаемый результат заданы выше. На уровне истории проверить следующий сценарий. В чистой копии пакета убрать один обязательный ресурс. Отказ должен указывать конкретный файл. Повторить с исходным пакетом и новым пустым профилем.

## Исполнение

alpha-package сверяет SHA сборок, зависимости win-x64, граф, локали, аудио, портретные архивы, пути и байты установки и ZIP. Выход за пределами установки, эталон не перезаписывается. Режим production требует успешного EXE и повторной инвентаризации. Тестовый вызов выполняет код проверки в процессе, помечает манифест TEST и не даёт эталон для выдачи. Права OPEN до решения владельцев. Сборка Release и проверка формата C# выполнены (журнал 32b.log в каталоге [реестра](../../Tickets.md)). Тесты на момент публикации NOT RUN, запланированы методы Alpha5732 после всех тикетов истории. Результат и SHA см. в реестре.
