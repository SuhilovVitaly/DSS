---
epic: EP-maintenance
story: EP-maintenance-US-0107-ep62-checks
ticket: EP-maintenance-US-0107-TK-0001-contract
title: "Проверять сериализацию реальных импульсов"
stage: implemented
approval: workflow
layer: contracts
test_project: tests/DeepSpaceSaga.Contracts.Tests/DeepSpaceSaga.Contracts.Tests.csproj
files_touched: 1
depends_on: []
serves: [AC-01]
---
# Проверять сериализацию реальных импульсов

## Why

P3-01 · [EP-0062-US-0002](../../../../EP-0062-aurora-manual-docking/Documentation.md). Тест использует неизвестные ключи. Проверить обратное чтение настоящего журнала с числовым делением и без лишних полей.

## Decisions

«Исправь все замечания по результатам ревью EP-0062 в автономном режиме. На каждое исправление заведи отдельный тикет, сделай коммит и пуш. После завершения проведи повторное ревью. На коммит и пуш у тебя есть разрешение»

## Assumptions

Срез b868654d2 служит основанием для проверки регрессий. Работа ведётся в текущей ветке эпика.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `tests/DeepSpaceSaga.Contracts.Tests/Dock21Tests.cs` | P3-01 на b868654d2 | Регрессия Dock21Tests |

## Public API after the change

No API change

## Implementation steps

Тест использует неизвестные ключи. Проверить обратное чтение настоящего журнала с числовым делением и без лишних полей.

## Out of scope

Прочие сценарии, изменение экономики и операторская приёмка.

## Invariants

Проверка и расчёт принадлежат движку (DB/Documentation/01-Requirements/EngineRequirements.md:70). Сохраняется прежний слот при ошибке загрузки (там же, строка 18).

## Tests

Из корня DSS, лимит дерева процесса 300000 мс. Каталог прогона указан для TEMP, TMP, DSS_VALIDATION_ROOT. DSS_CLIENT_OUTPUT указывает на build/bin/DeepSpaceSaga.Client/debug в нём.

```powershell
dotnet build tests/DeepSpaceSaga.Contracts.Tests --artifacts-path D:/DeepSpaceSaga/artifacts/validation/ep0062-fixes/1798611667102/build -m:1 -nr:false -v:q -p:NuGetAudit=false -p:UseSharedCompilation=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test D:/DeepSpaceSaga/artifacts/validation/ep0062-fixes/1798611667102/build/bin/DeepSpaceSaga.Contracts.Tests/debug/DeepSpaceSaga.Contracts.Tests.dll --filter 'FullyQualifiedName~Dock21Tests' --results-directory D:/DeepSpaceSaga/artifacts/validation/ep0062-fixes/1798611667102 --logger 'trx;LogFileName=tk7.trx'
```

## Definition of Done

AC-01 выполнен, проверены указанные файлы и git diff --check. Результат зафиксирован перед публикацией.

## Self-containment check

Область ограничена таблицей, требуемый результат и проверка заданы выше.

## Проверка

Dock21Tests 1/1. Проверены форма прежней команды, идентификаторы, порядок и параметры импульсов. Проверка git diff --check перед коммитом.
