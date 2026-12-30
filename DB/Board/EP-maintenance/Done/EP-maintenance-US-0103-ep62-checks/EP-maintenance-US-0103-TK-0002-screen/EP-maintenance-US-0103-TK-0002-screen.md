---
epic: EP-maintenance
story: EP-maintenance-US-0103-ep62-checks
ticket: EP-maintenance-US-0103-TK-0002-screen
title: "Проверить экран визира и продолжение через локальную сессию"
stage: implemented
approval: workflow
layer: client
test_project: tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj
files_touched: 5
depends_on: [EP-maintenance-US-0103-TK-0001-contract]
serves: [AC-02]
---
# Проверить экран визира и продолжение через локальную сессию

## Why

P3-01 · [EP-0062-US-0009](../../../../EP-0062-aurora-manual-docking/Documentation.md). Разделить прогоны 30 и 120 FPS. Проверить панели RU/EN, клавиатуру и мышь выбора режима, отказ записи finish, повтор и продолжение с реальным слотом через экран и локальную сессию.

## Decisions

«Исправь все замечания по результатам ревью EP-0062 в автономном режиме. На каждое исправление заведи отдельный тикет, сделай коммит и пуш. После завершения проведи повторное ревью. На коммит и пуш у тебя есть разрешение»

## Assumptions

Срез b868654d2 служит основанием для проверки регрессий. Работа ведётся в текущей ветке эпика.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `tests/DeepSpaceSaga.Client.Tests/Dock33Tests.cs` | P3-01 на b868654d2 | Регрессия Dock33Tests, Dock53Tests, Dock62Tests, Dock82Tests, Dock93Tests |
| `tests/DeepSpaceSaga.Client.Tests/Dock53Tests.cs` | P3-01 на b868654d2 | Регрессия Dock33Tests, Dock53Tests, Dock62Tests, Dock82Tests, Dock93Tests |
| `tests/DeepSpaceSaga.Client.Tests/Dock62Tests.cs` | P3-01 на b868654d2 | Регрессия Dock33Tests, Dock53Tests, Dock62Tests, Dock82Tests, Dock93Tests |
| `tests/DeepSpaceSaga.Client.Tests/Dock82Tests.cs` | P3-01 на b868654d2 | Регрессия Dock33Tests, Dock53Tests, Dock62Tests, Dock82Tests, Dock93Tests |
| `tests/DeepSpaceSaga.Client.Tests/Dock93Tests.cs` | P3-01 на b868654d2 | Регрессия Dock33Tests, Dock53Tests, Dock62Tests, Dock82Tests, Dock93Tests |

## Public API after the change

No API change

## Implementation steps

Разделить прогоны 30 и 120 FPS. Проверить панели RU/EN, клавиатуру и мышь выбора режима, отказ записи finish, повтор и продолжение с реальным слотом через экран и локальную сессию.

## Out of scope

Прочие сценарии, изменение экономики и операторская приёмка.

## Invariants

Проверка и расчёт принадлежат движку (DB/Documentation/01-Requirements/EngineRequirements.md:70). Сохраняется прежний слот при ошибке загрузки (там же, строка 18).

## Tests

Из корня DSS, лимит дерева процесса 300000 мс. Каталог прогона указан для TEMP, TMP, DSS_VALIDATION_ROOT. DSS_CLIENT_OUTPUT указывает на build/bin/DeepSpaceSaga.Client/debug в нём.

```powershell
dotnet build tests/DeepSpaceSaga.Client.Tests --artifacts-path D:/DeepSpaceSaga/artifacts/validation/ep0062-fixes/1798611667102/build -m:1 -nr:false -v:q -p:NuGetAudit=false -p:UseSharedCompilation=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test D:/DeepSpaceSaga/artifacts/validation/ep0062-fixes/1798611667102/build/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter 'FullyQualifiedName~Dock33Tests|FullyQualifiedName~Dock53Tests|FullyQualifiedName~Dock62Tests|FullyQualifiedName~Dock82Tests|FullyQualifiedName~Dock93Tests' --results-directory D:/DeepSpaceSaga/artifacts/validation/ep0062-fixes/1798611667102 --logger 'trx;LogFileName=tk8.trx'
```

## Definition of Done

AC-02 выполнен, проверены указанные файлы и git diff --check. Результат зафиксирован перед публикацией.

## Self-containment check

Область ограничена таблицей, требуемый результат и проверка заданы выше.

## Проверка

21/21. Проверены независимые частоты кадров, выбор режима, отказ записи и повтор, загрузка слота. Для RU и EN проверены границы и отрисовка панелей на трёх разрешениях. При сравнении цвета учтено сглаживание, видимы минимум 98% контрольных пикселей. Проверка git diff --check перед коммитом.
