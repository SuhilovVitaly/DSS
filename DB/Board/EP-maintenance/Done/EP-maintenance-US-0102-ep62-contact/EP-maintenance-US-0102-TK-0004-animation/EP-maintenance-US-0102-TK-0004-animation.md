---
epic: EP-maintenance
story: EP-maintenance-US-0102-ep62-contact
ticket: EP-maintenance-US-0102-TK-0004-animation
title: "Показывать захват и удар после задержки кадра"
stage: implemented
approval: workflow
layer: client
test_project: tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj
files_touched: 4
depends_on: [EP-maintenance-US-0102-TK-0003-input-limit]
serves: [AC-04]
---
# Показывать захват и удар после задержки кадра

## Why

P2-04 · [EP-0062-US-0007](../../../../EP-0062-aurora-manual-docking/Documentation.md). Запоздалый кадр пропускает эффект. Отсчитать показ от первого отображения, проверить вспышку 1250 мс, стадии замков и единственный finish после 1450 мс. Сохранить физический момент контакта.

## Decisions

«Исправь все замечания по результатам ревью EP-0062 в автономном режиме. На каждое исправление заведи отдельный тикет, сделай коммит и пуш. После завершения проведи повторное ревью. На коммит и пуш у тебя есть разрешение»

## Assumptions

Срез b868654d2 служит основанием для проверки регрессий. Работа ведётся в текущей ветке эпика.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DockingView.cs` | P2-04 на b868654d2 | Показывать захват и удар после задержки кадра |
| `tests/DeepSpaceSaga.Client.Tests/Dock62Tests.cs` | P2-04 на b868654d2 | Регрессия Dock62Tests, Dock72Tests, Alpha6012, Dock64Tests |
| `tests/DeepSpaceSaga.Client.Tests/Dock72Tests.cs` | P2-04 на b868654d2 | Регрессия Dock62Tests, Dock72Tests, Alpha6012, Dock64Tests |
| `tests/DeepSpaceSaga.Client.Tests/Alpha/Alpha6012.cs` | P2-04 на b868654d2 | Регрессия Dock62Tests, Dock72Tests, Alpha6012, Dock64Tests |

## Public API after the change

No API change

## Implementation steps

Запоздалый кадр пропускает эффект. Отсчитать показ от первого отображения, проверить вспышку 1250 мс, стадии замков и единственный finish после 1450 мс. Сохранить физический момент контакта.

## Out of scope

Прочие сценарии, изменение экономики и операторская приёмка.

## Invariants

Проверка и расчёт принадлежат движку (DB/Documentation/01-Requirements/EngineRequirements.md:70). Сохраняется прежний слот при ошибке загрузки (там же, строка 18).

## Tests

Из корня DSS, лимит дерева процесса 300000 мс. Каталог прогона указан для TEMP, TMP, DSS_VALIDATION_ROOT. DSS_CLIENT_OUTPUT указывает на build/bin/DeepSpaceSaga.Client/debug в нём.

```powershell
dotnet build tests/DeepSpaceSaga.Client.Tests --artifacts-path D:/DeepSpaceSaga/artifacts/validation/ep0062-fixes/1798611667102/build -m:1 -nr:false -v:q -p:NuGetAudit=false -p:UseSharedCompilation=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test D:/DeepSpaceSaga/artifacts/validation/ep0062-fixes/1798611667102/build/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter 'FullyQualifiedName~Dock62Tests|FullyQualifiedName~Dock72Tests|FullyQualifiedName~Alpha6012|FullyQualifiedName~Dock64Tests' --results-directory D:/DeepSpaceSaga/artifacts/validation/ep0062-fixes/1798611667102 --logger 'trx;LogFileName=tk6.trx'
```

## Definition of Done

AC-04 выполнен, проверены указанные файлы и git diff --check. Результат зафиксирован перед публикацией.

## Self-containment check

Область ограничена таблицей, требуемый результат и проверка заданы выше.

## Проверка

17/17. Проверены задержка первого кадра, пропуск промежуточных кадров и переход к security. Проверка git diff --check перед коммитом.
