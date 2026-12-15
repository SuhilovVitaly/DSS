---
epic: EP-0055-navigation-commands
story: EP-0055-US-0008-approach
ticket: EP-0055-US-0008-TK-0002-capture-cycle
title: "Прекратить повторную погоню за недостижимой целью"
stage: approved
layer: engine
test_project: DeepSpaceSaga.Engine.Tests
depends_on: [EP-0055-US-0008-TK-0001-capture-result]
files_touched: 4
serves: [AC-1, AC-2, AC-3]
created: 2026-12-14T16:13:12Z
approval: workflow
revision: 1
---

# Прекратить повторную погоню за недостижимой целью

## Why

[История US-0008](../EP-0055-US-0008-approach.md) · [Эпик EP-0055](../../Documentation.md) · Требуются [US-0008/TK-0001](../../EP-0055-US-0008-approach/EP-0055-US-0008-TK-0001-capture-result/EP-0055-US-0008-TK-0001-capture-result.md).

Как пилот, я выбираю Approach для однократного выхода за цель на её курс с сохранением собственной скорости. Если догнать цель невозможно, я заранее вижу, к какой запасной точке лечу и чего достигну.

Проверять переходы мира и авторитетный результат команды. Выделенная часть критерия относится к слою `engine`.

## Decisions

Утверждение US-0008 от 2026-12-14T15:41:48Z — «утверждаю».

## Assumptions

A-1. Применять подтверждённую позу на времени движения и передавать причину через состояние приказа или штатную квитанцию. Схема данных приведена в [US-0001/TK-0001](../../EP-0055-US-0001-orders/EP-0055-US-0001-TK-0001-flight-dto/EP-0055-US-0001-TK-0001-flight-dto.md).

## Code context

Пути от корня DSS. Исходные ориентиры сверены по рабочему дереву при HEAD `cb376a7fd`. Новые файлы зависимостей должны появиться к началу тикета.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.cs:3957` · Продвижение Approach | Использовать классификацию PlanWithOutcome при запуске и в ApplyApproachStep |
| `src/DeepSpaceSaga.Engine/SimulationEngine.FlightOrders.cs` | Запланирован в `EP-0055-US-0001-TK-0003-orders` | Отразить фактический исход в фазе и причине |
| `src/DeepSpaceSaga.Engine/SimulationEngine.FlightSave.cs` | Запланирован в `EP-0055-US-0001-TK-0004-persist` | Сохранить результат выбора, маршрут, продвижение и опорное движение цели |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0055Us0008Tk0002Tests.cs` | Новый файл в этом тикете | Именованные тесты результата |

## Public API after the change

No API change. Изменения ограничены внутренней реализацией и тестами.

## Implementation steps

1. `SimulationEngine.cs` — Использовать классификацию PlanWithOutcome при запуске и в ApplyApproachStep. Отделить изменение вектора движения цели от ожидаемого смещения по траектории. Для неизменной цели закончить у запасной точки без перезапуска.
2. `SimulationEngine.FlightOrders.cs` — Отразить фактический исход в фазе и причине. Отклонять старт без движения. Новый ID начинает путь с текущей позы. Утрата наблюдения очищает план.
3. `SimulationEngine.FlightSave.cs` — Сохранить результат выбора, маршрут, продвижение и опорное движение цели. Загрузка в середине запасного участка не начинает погоню заново.
4. `Ep0055Us0008Tk0002Tests.cs` — Добавить проверки `CaptureFromCurrentPose`, `FallbackFinishesOnce`, `RestRejected`, `LostTargetClears`.

## Out of scope

Не превращать однократный заход в погоню или Follow. Не изменять файлы других слоёв и нормативные документы.

## Invariants

Движок проверяет владельца, цель, модуль и ресурсы. Повторная доставка не повторяет эффект. Источник — `DB/Documentation/01-Requirements/EngineRequirements.md:50–66`.

Сохранить существующие проверенные маршруты и ограниченный радиус поворота. Автоматический разгон и постоянное следование в Approach не добавляются.

Проверить оптимальность маршрута на эталонных траекториях, совпадение прогноза с фактическим движением и продолжение манёвра после загрузки.

## Tests

Целевые критерии истории для проверки своей части результата

- **AC-1.** Проверить неподвижную цель, более медленную попутную, более быструю встречную и почти равные скорости. При доступной встрече выход в штатную позицию в 1 км позади цели с её направлением сохраняет собственную скорость.
- **AC-2.** Если цель удаляется быстрее и догнать её невозможно, до начала манёвра показать предупреждение и предложить запасной путь к зафиксированной точке. При неизменном движении цели достижение запасной точки завершает манёвр без повторной погони. Выход на линию позади цели не обозначается как удержание дистанции или успешный перехват.
- **AC-3.** Пуск из покоя отклоняется. Реальное изменение движения инициирует пересчёт. Повторный осознанный приказ начинается с текущей позы. Утрата цели снимает сближение и прогноз.

Добавить отдельные методы [Fact] без параметров в `DeepSpaceSaga.Engine.Tests.Ep0055Us0008Tk0002Tests`. Сравнить паузу, ×1 и ×100 в один момент движения. Сверить непрерывный проход с сохранением и продолжением. Проверить отсутствие двойного расхода, повторной доставки эффекта и движения после отмены. Ориентир для тестовой среды — `tests/DeepSpaceSaga.Engine.Tests/EngineCommandTests.cs:197–244`.

Будущая проверка в отдельной сессии PowerShell 7 из корня DSS. При планировании не запускалась.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0055-us0008-tk0002/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:ArtifactsPath = "$run/build"
$env:UseArtifactsOutput = "true"
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj -c Release --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
dotnet format src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Engine/SimulationEngine.cs src/DeepSpaceSaga.Engine/SimulationEngine.FlightOrders.cs src/DeepSpaceSaga.Engine/SimulationEngine.FlightSave.cs --report "$run/format-0"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
dotnet format tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Engine.Tests/Ep0055Us0008Tk0002Tests.cs --report "$run/format-1"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
$dll = "$run/build/bin/DeepSpaceSaga.Engine.Tests/release/DeepSpaceSaga.Engine.Tests.dll"
$filter = 'FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0008Tk0002Tests.CaptureFromCurrentPose|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0008Tk0002Tests.FallbackFinishesOnce|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0008Tk0002Tests.RestRejected|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0008Tk0002Tests.LostTargetClears'
$proc = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test',$dll,'--filter',$filter,'--results-directory',$run,'--logger','trx;LogFileName=focused.trx')
if (-not $proc.WaitForExit(300000)) { $proc.Kill($true); $proc.WaitForExit(); throw 'Timeout 300000 ms' }
if ($proc.ExitCode -ne 0) { throw 'Tests failed' }
$trx = [xml](Get-Content -Raw -LiteralPath "$run/focused.trx")
if ([int]$trx.TestRun.ResultSummary.Counters.passed -ne 4) { throw 'Missing or skipped test' }
```

## Definition of Done

- Изменения ограничены файлами из Code context. Выполнены все шаги, сохранены границы API и инварианты.
- Для AC-1, AC-2, AC-3 в пределах engine зафиксированы ожидаемый и фактический результаты. Все именованные тесты обнаружены и прошли без пропусков.
- Сборка и проверка форматирования проходят. Исходные сбои воспроизведены и описаны отдельно, если они есть.
- Нет скрытых правок или открытых блокирующих решений. Приложены diff и путь к TRX. Проверка в игре оформляется отдельно владельцем.

## Self-containment check

Цель, исходные точки кода, разрешённые файлы, границы изменений и команды проверки перечислены выше. Входы предыдущих тикетов перечислены в зависимостях. При несовпадении базы сверить указанные символы и зафиксировать расхождение в Board.
