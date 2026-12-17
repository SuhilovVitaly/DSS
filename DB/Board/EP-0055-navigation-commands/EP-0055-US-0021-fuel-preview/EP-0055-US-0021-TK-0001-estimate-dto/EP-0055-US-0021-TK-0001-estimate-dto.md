---
epic: EP-0055-navigation-commands
story: EP-0055-US-0021-fuel-preview
title: "Отделить исходные данные расхода от списания"
stage: implemented
created: 2026-12-17T08:47:24Z
revision: 1
approval: workflow
ticket: EP-0055-US-0021-TK-0001-estimate-dto
layer: contracts
test_project: DeepSpaceSaga.Contracts.Tests
files_touched: 3
depends_on: [EP-0055-US-0015-TK-0005-route-preview, EP-0055-US-0020-TK-0004-view]
serves: [AC-1, AC-2, AC-3]
---

# Отделить исходные данные расхода от списания

## Why

[US-0021](../EP-0055-US-0021-fuel-preview.md) · [EP-0055](../../Documentation.md) · Входные тикеты — [EP-0055/US-0015/TK-0005](../../EP-0055-US-0015-waypoints/EP-0055-US-0015-TK-0005-route-preview/EP-0055-US-0015-TK-0005-route-preview.md), [EP-0055/US-0020/TK-0004](../../EP-0055-US-0020-escape/EP-0055-US-0020-TK-0004-view/EP-0055-US-0020-TK-0004-view.md).

Как капитан, я вижу время до выбранного события, топливо на борту, ожидаемый расход и остаток. У торгового рейса отдельно вижу уже обеспеченный резерв. Смена финиша или скорости обновляет расчёт до отправки.

Отделить исходные данные расхода от списания.

## Decisions

2026-12-17T08:47:24Z · D-5. «Давай переделаем эпик 55 по твоим рекомендациям. Обнови все сторисы и тикеты и проверь, что нужно изменить в эпике 56 с учетом новых команд.»

## Assumptions

Использовать существующий расход и правила резерва. При удержании допускается оценка до занятия позиции с подписью этапа. Не создавать новую экономику и не отправлять платную команду для просмотра.

Проект общих данных — [FlightRequest, FlightState и FlightFrame](../../EP-0055-US-0001-orders/EP-0055-US-0001-TK-0001-flight-dto/EP-0055-US-0001-TK-0001-flight-dto.md). Длина в км, скорость ввода в м/с, состояние движения в км/с, интервалы в мс.

## Code context

Пути от DSS при b871688b5. Зависимости обозначают планируемые изменения.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Contracts/FlightContracts.cs` | План — [EP-0055-US-0001-TK-0001-flight-dto](../../EP-0055-US-0001-orders/EP-0055-US-0001-TK-0001-flight-dto/EP-0055-US-0001-TK-0001-flight-dto.md) | Задать необязательные компоненты расчёта, единицы и причину отсутствия результата. Различать неизвестное значение и ноль. |
| `src/DeepSpaceSaga.Contracts/AuthoritativeSnapshot.cs` | src/DeepSpaceSaga.Contracts/AuthoritativeSnapshot.cs:11 | Добавить необязательную проекцию расчётных данных игрока для предварительной оценки, без закрытых сведений мира. |
| `tests/DeepSpaceSaga.Contracts.Tests/Ep0055Us0021Tk0001Tests.cs` | Новый файл в этом тикете | Добавить [Fact] без параметров для своего слоя — FuelBasisRoundTrip, ReservedSeparate, UnknownIsNull. |

## Public API after the change

Проект FlightFuelBasis(Revision, AvailableKg?, KmPerKg?, ReservedKg?, CoveredRouteId?, Reason?) и необязательное поле FlightFuelBasis? FlightFuel в снимке. AvailableKg — свободный запас после резерва. FlightEstimate(MotionMs?, CalendarMs?, CostKg?, RemainingKg?, DeficitKg?, ThroughPhase, Reason?).

## Implementation steps

1. `FlightContracts.cs` — Задать необязательные компоненты расчёта, единицы и причину отсутствия результата. Различать неизвестное значение и ноль.
2. `AuthoritativeSnapshot.cs` — Добавить необязательную проекцию расчётных данных игрока для предварительной оценки, без закрытых сведений мира.
3. `Ep0055Us0021Tk0001Tests.cs` — Добавить [Fact] без параметров для своего слоя — FuelBasisRoundTrip, ReservedSeparate, UnknownIsNull.

Покрытый участок уменьшает показанный резерв только в прогнозе. Из свободного остатка вычитать лишь известный непокрытый расход. Для смешанного пути разделить участки и не обещать возврат при неизвестной стоимости.

## Out of scope

Изменения экономики, правил боя, ролей экипажа и орбитальной модели исключены. Не менять другие слои и файлы вне таблицы.

## Invariants

Engine проверяет состояние мира и повторную доставку. Прогноз не меняет состояние и не раскрывает планы NPC. См. DB/Documentation/01-Requirements/EngineRequirements.md:18–34,51–66.

## Tests

Для DeepSpaceSaga.Contracts.Tests.Ep0055Us0021Tk0001Tests использовать изолированные входы. Проверять только результат своего слоя. Для локализации проверить пары ключей и подстановок, для интерфейса — показанное состояние и число отправок, для вычислений — результат при одинаковом времени движения.

- **AC-1.** `FuelBasisRoundTrip` — Для эталонного пути до первой границы «Авроры» сверить 864 км, 864 с движения, 72 календарных часа, 125 − 86,4 = 38,6 кг. Не путать границу и центр. Учитывать фактическую длину дуг, торможение и известные коррекции.
- **AC-2.** `ReservedSeparate` — В рейсе с резервом показать его отдельно, не вычитать повторно. Два просмотра, пауза, перепрокладка и загрузка не меняют бак, резерв и баланс. Для известного дефицита указать недостающее количество без отрицательного физического остатка.
- **AC-3.** `UnknownIsNull` — Сменить лимит, двигатель, цель и финиш. Пересчитать оценку. Для неизвестного расхода, бесконечного удержания или недостоверного движения показать границу оценки либо «Нет данных». Не подставлять ноль. Возврат оценивать только для заданного и полностью рассчитанного обратного пути.

Будущая проверка из корня DSS. Предел дерева процесса 300000 мс.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0055-us0021-tk0001/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:ArtifactsPath = "$run/build"
$env:UseArtifactsOutput = "true"
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Contracts.Tests/DeepSpaceSaga.Contracts.Tests.csproj -c Release --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
dotnet format src/DeepSpaceSaga.Contracts/DeepSpaceSaga.Contracts.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Contracts/FlightContracts.cs src/DeepSpaceSaga.Contracts/AuthoritativeSnapshot.cs --report "$run/format-0"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
dotnet format tests/DeepSpaceSaga.Contracts.Tests/DeepSpaceSaga.Contracts.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Contracts.Tests/Ep0055Us0021Tk0001Tests.cs --report "$run/format-1"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
$dll = "$run/build/bin/DeepSpaceSaga.Contracts.Tests/release/DeepSpaceSaga.Contracts.Tests.dll"
$filter = 'FullyQualifiedName=DeepSpaceSaga.Contracts.Tests.Ep0055Us0021Tk0001Tests.FuelBasisRoundTrip|FullyQualifiedName=DeepSpaceSaga.Contracts.Tests.Ep0055Us0021Tk0001Tests.ReservedSeparate|FullyQualifiedName=DeepSpaceSaga.Contracts.Tests.Ep0055Us0021Tk0001Tests.UnknownIsNull'
$proc = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test',$dll,'--filter',$filter,'--results-directory',$run,'--logger','trx;LogFileName=focused.trx')
if (-not $proc.WaitForExit(300000)) { $proc.Kill($true); $proc.WaitForExit(); throw 'Timeout 300000 ms' }
if ($proc.ExitCode -ne 0) { throw 'Tests failed' }
$trx = [xml](Get-Content -Raw -LiteralPath "$run/focused.trx")
if ([int]$trx.TestRun.ResultSummary.Counters.passed -ne 3) { throw 'Missing or skipped test' }
```

## Definition of Done

Завершены все шаги в разрешённых файлах. Для AC-1, AC-2, AC-3 сопоставлены ожидаемый и наблюдаемый результаты. Все именованные проверки обнаружены и пройдены. Приложить diff, путь к TRX, результат сборки и форматирования. Отдельно указать исходные сбои и открытые ограничения. Нативная приёмка отдельно.

## Self-containment check

Входы, единицы, границы файлов, проверки и зависимости указаны выше. При отличии базы зафиксировать расхождение в Board до расширения границ.

## Исполнение

Снимок передаёт свободное топливо, покрытие конкретного рейса, границу и причину неопределённости. Ноль отделён от отсутствующих данных.

Release DeepSpaceSaga.Contracts.Tests, dotnet format whitespace --folder --include (изменённые C#), git diff --check — PASS. Тесты NOT RUN до общего прогона US-0021. Игра — оператор.

Проверка истории на 1de14ad680e0233ff69946f405b16d62e495a7ed — PASS для 3 именованных методов. См. [реестр](../../Tickets.md). Игровая проверка открыта.
