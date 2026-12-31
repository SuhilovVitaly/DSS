---
epic: EP-maintenance
story: EP-maintenance-US-0106-ep62-contact
ticket: EP-maintenance-US-0106-TK-0003-input-limit
title: "Принимать последнее разрешённое действие в визире"
stage: implemented
approval: workflow
layer: client
test_project: tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj
files_touched: 2
depends_on: [EP-maintenance-US-0106-TK-0002-limits]
serves: [AC-03]
---
# Принимать последнее разрешённое действие в визире

## Why

P2-03 · [EP-0062-US-0006](../../../../EP-0062-aurora-manual-docking/Documentation.md). Заполненный журнал преждевременно прерывает полёт. Применить лимиты Motion, разрешить долёт без ввода и отклонить лишний импульс. Сверить итог с Replay.

## Decisions

«Исправь все замечания по результатам ревью EP-0062 в автономном режиме. На каждое исправление заведи отдельный тикет, сделай коммит и пуш. После завершения проведи повторное ревью. На коммит и пуш у тебя есть разрешение»

## Assumptions

Срез b868654d2 служит основанием для проверки регрессий. Работа ведётся в текущей ветке эпика.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DockingView.cs` | P2-03 на b868654d2 | Принимать последнее разрешённое действие в визире |
| `tests/DeepSpaceSaga.Client.Tests/Dock62Tests.cs` | P2-03 на b868654d2 | Регрессия Dock62Tests |

## Public API after the change

No API change

## Implementation steps

Заполненный журнал преждевременно прерывает полёт. Применить лимиты Motion, разрешить долёт без ввода и отклонить лишний импульс. Сверить итог с Replay.

## Out of scope

Прочие сценарии, изменение экономики и операторская приёмка.

## Invariants

Проверка и расчёт принадлежат движку (DB/Documentation/01-Requirements/EngineRequirements.md:70). Сохраняется прежний слот при ошибке загрузки (там же, строка 18).

## Tests

Из корня DSS, лимит дерева процесса 300000 мс. Каталог прогона указан для TEMP, TMP, DSS_VALIDATION_ROOT. DSS_CLIENT_OUTPUT указывает на build/bin/DeepSpaceSaga.Client/debug в нём.

```powershell
dotnet build tests/DeepSpaceSaga.Client.Tests --artifacts-path D:/DeepSpaceSaga/artifacts/validation/ep0062-fixes/1798611667102/build -m:1 -nr:false -v:q -p:NuGetAudit=false -p:UseSharedCompilation=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test D:/DeepSpaceSaga/artifacts/validation/ep0062-fixes/1798611667102/build/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter 'FullyQualifiedName~Dock62Tests' --results-directory D:/DeepSpaceSaga/artifacts/validation/ep0062-fixes/1798611667102 --logger 'trx;LogFileName=tk5.trx'
```

## Definition of Done

AC-03 выполнен, проверены указанные файлы и git diff --check. Результат зафиксирован перед публикацией.

## Self-containment check

Область ограничена таблицей, требуемый результат и проверка заданы выше.

## Проверка

Dock62Tests прошли 9/9, включая полный журнал и кадр позднее предельного времени. Проверка git diff --check перед коммитом.
