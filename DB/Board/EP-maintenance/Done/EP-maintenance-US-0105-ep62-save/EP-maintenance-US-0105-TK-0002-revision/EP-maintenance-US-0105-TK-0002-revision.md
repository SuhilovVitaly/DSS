---
epic: EP-maintenance
story: EP-maintenance-US-0105-ep62-save
ticket: EP-maintenance-US-0105-TK-0002-revision
title: "Проверять наличие допуска по ревизии"
stage: implemented
approval: workflow
layer: engine
test_project: tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj
files_touched: 2
depends_on: [EP-maintenance-US-0105-TK-0001-structures]
serves: [AC-02]
---
# Проверять наличие допуска по ревизии

## Why

P2-01 · [EP-0062-US-0009](../../../../EP-0062-aurora-manual-docking/Documentation.md). После удаления Docking ревизия выданной попытки ошибочно открывает переговоры. Сохранить старый кадр 0 и отклонять потерю назначения при положительной ревизии, включая повторный визит.

## Decisions

«Исправь все замечания по результатам ревью EP-0062 в автономном режиме. На каждое исправление заведи отдельный тикет, сделай коммит и пуш. После завершения проведи повторное ревью. На коммит и пуш у тебя есть разрешение»

## Assumptions

Срез b868654d2 служит основанием для проверки регрессий. Работа ведётся в текущей ветке эпика.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.DockPermit.cs` | P2-01 на b868654d2 | Проверять наличие допуска по ревизии |
| `tests/DeepSpaceSaga.Engine.Tests/Dock91Tests.cs` | P2-01 на b868654d2 | Регрессия Dock91Tests |

## Public API after the change

No API change

## Implementation steps

После удаления Docking ревизия выданной попытки ошибочно открывает переговоры. Сохранить старый кадр 0 и отклонять потерю назначения при положительной ревизии, включая повторный визит.

## Out of scope

Прочие сценарии, изменение экономики и операторская приёмка.

## Invariants

Проверка и расчёт принадлежат движку (DB/Documentation/01-Requirements/EngineRequirements.md:70). Сохраняется прежний слот при ошибке загрузки (там же, строка 18).

## Tests

Из корня DSS, лимит дерева процесса 300000 мс. Каталог прогона указан для TEMP, TMP, DSS_VALIDATION_ROOT. DSS_CLIENT_OUTPUT указывает на build/bin/DeepSpaceSaga.Client/debug в нём.

```powershell
dotnet build tests/DeepSpaceSaga.Engine.Tests --artifacts-path D:/DeepSpaceSaga/artifacts/validation/ep0062-fixes/1798611667102/build -m:1 -nr:false -v:q -p:NuGetAudit=false -p:UseSharedCompilation=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test D:/DeepSpaceSaga/artifacts/validation/ep0062-fixes/1798611667102/build/bin/DeepSpaceSaga.Engine.Tests/debug/DeepSpaceSaga.Engine.Tests.dll --filter 'FullyQualifiedName~Dock91Tests' --results-directory D:/DeepSpaceSaga/artifacts/validation/ep0062-fixes/1798611667102 --logger 'trx;LogFileName=tk2.trx'
```

## Definition of Done

AC-02 выполнен, проверены указанные файлы и git diff --check. Результат зафиксирован перед публикацией.

## Self-containment check

Область ограничена таблицей, требуемый результат и проверка заданы выше.

## Проверка

Dock91Tests прошли 5/5, в том числе загрузка старого предложения и проверка двух ревизий допуска в обоих визитах. Проверка git diff --check перед коммитом.
