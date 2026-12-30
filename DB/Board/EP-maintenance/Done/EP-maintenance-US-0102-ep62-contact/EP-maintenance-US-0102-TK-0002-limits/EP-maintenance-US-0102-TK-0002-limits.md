---
epic: EP-maintenance
story: EP-maintenance-US-0102-ep62-contact
ticket: EP-maintenance-US-0102-TK-0002-limits
title: "Ограничить время пересечения при воспроизведении"
stage: implemented
approval: workflow
layer: motion
test_project: tests/DeepSpaceSaga.Motion.Tests/DeepSpaceSaga.Motion.Tests.csproj
files_touched: 2
depends_on: [EP-maintenance-US-0102-TK-0001-decision]
serves: [AC-02]
---
# Ограничить время пересечения при воспроизведении

## Why

P2-03 · [EP-0062-US-0006](../../../../EP-0062-aurora-manual-docking/Documentation.md). Replay принимает захват после предельного времени. Задать общие включённые пределы 65 536 импульсов и Int32.MaxValue мс, проверять вычисленное пересечение и соседние значения.

## Decisions

«Исправь все замечания по результатам ревью EP-0062 в автономном режиме. На каждое исправление заведи отдельный тикет, сделай коммит и пуш. После завершения проведи повторное ревью. На коммит и пуш у тебя есть разрешение»

## Assumptions

Срез b868654d2 служит основанием для проверки регрессий. Работа ведётся в текущей ветке эпика.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Motion/DockContact.cs` | P2-03 на b868654d2 | Ограничить время пересечения при воспроизведении |
| `tests/DeepSpaceSaga.Motion.Tests/Dock61Tests.cs` | P2-03 на b868654d2 | Регрессия Dock61Tests |

## Public API after the change

DockMotion.MaxInputs и DockMotion.MaxElapsedMs, открытые константы int.

## Implementation steps

Replay принимает захват после предельного времени. Задать общие включённые пределы 65 536 импульсов и Int32.MaxValue мс, проверять вычисленное пересечение и соседние значения.

## Out of scope

Прочие сценарии, изменение экономики и операторская приёмка.

## Invariants

Проверка и расчёт принадлежат движку (DB/Documentation/01-Requirements/EngineRequirements.md:70). Сохраняется прежний слот при ошибке загрузки (там же, строка 18).

## Tests

Из корня DSS, лимит дерева процесса 300000 мс. Каталог прогона указан для TEMP, TMP, DSS_VALIDATION_ROOT. DSS_CLIENT_OUTPUT указывает на build/bin/DeepSpaceSaga.Client/debug в нём.

```powershell
dotnet build tests/DeepSpaceSaga.Motion.Tests --artifacts-path D:/DeepSpaceSaga/artifacts/validation/ep0062-fixes/1798611667102/build -m:1 -nr:false -v:q -p:NuGetAudit=false -p:UseSharedCompilation=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test D:/DeepSpaceSaga/artifacts/validation/ep0062-fixes/1798611667102/build/bin/DeepSpaceSaga.Motion.Tests/debug/DeepSpaceSaga.Motion.Tests.dll --filter 'FullyQualifiedName~Dock61Tests' --results-directory D:/DeepSpaceSaga/artifacts/validation/ep0062-fixes/1798611667102 --logger 'trx;LogFileName=tk4.trx'
```

## Definition of Done

AC-02 выполнен, проверены указанные файлы и git diff --check. Результат зафиксирован перед публикацией.

## Self-containment check

Область ограничена таблицей, требуемый результат и проверка заданы выше.

## Проверка

Dock61Tests прошли 3/3. Проверены 65536 и 65537 действий, контакт на пределе времени и за ним. Проверка git diff --check перед коммитом.
