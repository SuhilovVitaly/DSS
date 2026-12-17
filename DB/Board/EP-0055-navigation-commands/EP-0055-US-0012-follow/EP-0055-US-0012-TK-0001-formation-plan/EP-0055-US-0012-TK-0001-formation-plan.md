---
epic: EP-0055-navigation-commands
story: EP-0055-US-0012-follow
ticket: EP-0055-US-0012-TK-0001-formation-plan
title: "Рассчитать подвижную позицию за кормой ведущего"
stage: implemented
layer: motion
test_project: DeepSpaceSaga.Motion.Tests
depends_on: [EP-0055-US-0011-TK-0004-show-keepdistance]
files_touched: 2
serves: [AC-1, AC-2, AC-4]
created: 2026-12-14T16:13:12Z
previous_approval: workflow
revision: 4
approval: workflow
updated: 2026-12-17T08:47:24Z
---

# Рассчитать подвижную позицию за кормой ведущего

## Why

[US-0012](../EP-0055-US-0012-follow.md) · [EP-0055](../../Documentation.md) · Входные тикеты — [EP-0055/US-0011/TK-0004](../../EP-0055-US-0011-distance/EP-0055-US-0011-TK-0004-show-keepdistance/EP-0055-US-0011-TK-0004-show-keepdistance.md).

Как капитан, я выбираю «Сопровождение → За кормой» и дистанцию за кормой ведущего. Корабль самостоятельно занимает место и поддерживает его на поворотах, при разгоне и торможении ведущего. Я вижу текущий разрыв и состояние удержания. В том же меню можно сменить положение.

Вычислять ошибку относительно кормовой точки, при остановке использовать последний определённый курс ведущего.

## Decisions

Историческое утверждение US-0012 от 2026-12-14T15:46:57Z — «утверждаю».

[Поручение D-4](../../Documentation.md#сокращение-команд) — сократить и оптимизировать команды.

2026-12-16T07:35:30Z · «Создай все без моего утверждения и дай мне результат как саммари сторис с пояснением того что в них». Поручение относится к подготовке полного плана. Индивидуального согласования содержания не было.

2026-12-17T08:47:24Z · D-5. «Давай переделаем эпик 55 по твоим рекомендациям. Обнови все сторисы и тикеты и проверь, что нужно изменить в эпике 56 с учетом новых команд.»

## Assumptions

Граница текущей истории. При следовании корабль сразу занимает позицию за целью и удерживает её. Достижение позиции не завершает приказ. Разового режима выхода за цель нет.

A-1. Сохранять детерминированность при одинаковых входах. Пределы брать из входного состояния, не из констант конкретного корабля. Схема данных приведена в [US-0001/TK-0001](../../EP-0055-US-0001-orders/EP-0055-US-0001-TK-0001-flight-dto/EP-0055-US-0001-TK-0001-flight-dto.md).

## Code context

Пути от корня DSS. Исходные ориентиры сверены по рабочему дереву при HEAD `cb376a7fd`. Новые файлы зависимостей должны появиться к началу тикета.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Motion/FormationPlan.cs` | Новый файл в этом тикете | Построить кормовую точку по последнему определённому курсу ведущего |
| `tests/DeepSpaceSaga.Motion.Tests/Ep0055Us0012Tk0001Tests.cs` | Новый файл в этом тикете | Именованные тесты результата |

## Public API after the change

Новый метод `public static FlightStep FormationPlan.Step(FlightFrame frame)`. Вход и результат определены в US-0001/TK-0001. Без чтения часов и глобального состояния.

## Implementation steps

1. `FormationPlan.cs` — Построить кормовую точку по последнему определённому курсу ведущего. Довести скорость с упреждением торможения до скорости этой точки. При остановке удерживать позицию, при возобновлении хода продолжать. Проверить ошибку относительно точки ≤max(100 м, 5% отступа) на прямой длиной 60 с движения.
2. `Ep0055Us0012Tk0001Tests.cs` — Добавить проверки `JoinFromRest`, `FollowTurn`, `StopAndRestart`.
3. В пределах перечисленных файлов выполнить проверку D-5. Вычислять ошибку относительно кормовой точки, при остановке использовать последний определённый курс ведущего. В Ep0055Us0012Tk0001Tests.cs добавить отдельный [Fact] AsternSwitchMotion.

## Out of scope

Не менять управление ведущим и не начинать стыковку. Не изменять файлы других слоёв и нормативные документы.

## Invariants

Время шага измеряется по движению. Одна единица карты равна 100 м, скорость задана в км/с, угол растёт по часовой стрелке от направления вверх. Источник — `DB/Documentation/01-Requirements/EngineRequirements.md:36–48`.

Follow регулирует обе оси и продолжается после выхода на позицию. Для объекта без определимого курса предложить Keep Distance.

Сохраняются ограничения двигателя и действующие правила расхода топлива.

## Tests

Целевые критерии истории для проверки своей части результата

- **AC-1.** С места занять заданную позицию за кормой более медленного ведущего. На прямом контрольном участке удерживать её минимум 60 физических секунд. Допустимое расстояние от корабля до заданной позиции — большее из 100 м и 5% дистанции следования.
- **AC-2.** После плавного поворота, разгона или торможения достижимой цели восстановить строй. При остановке ведущего затормозить в заданной позиции, используя его последний определённый курс. Когда ведущий снова тронется, продолжить следование.

Добавить отдельные методы [Fact] без параметров в `DeepSpaceSaga.Motion.Tests.Ep0055Us0012Tk0001Tests`. Сравнить один длинный интервал и его разбиение при одинаковом времени. Нулевой шаг не продвигает позу. Ограничить ошибку по критериям истории. Ориентир для тестовой среды — `tests/DeepSpaceSaga.Motion.Tests/NavigationWaypointMathTests.cs:3–12`.

- **AC-4.** `AsternSwitchMotion` — Вычислять ошибку относительно кормовой точки, при остановке использовать последний определённый курс ведущего.

**Общий сценарий.** Режим «За кормой» выбирается внутри сопровождения. После подтверждённой смены со свободной позиции остаётся один ведущий, а ошибка измеряется до позиции за ним. Отказ не сбрасывает прежний режим.

Будущая проверка из корня DSS. Предел дерева процесса 300000 мс.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0055-us0012-tk0001/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:ArtifactsPath = "$run/build"
$env:UseArtifactsOutput = "true"
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Motion.Tests/DeepSpaceSaga.Motion.Tests.csproj -c Release --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
dotnet format src/DeepSpaceSaga.Motion/DeepSpaceSaga.Motion.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Motion/FormationPlan.cs --report "$run/format-0"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
dotnet format tests/DeepSpaceSaga.Motion.Tests/DeepSpaceSaga.Motion.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Motion.Tests/Ep0055Us0012Tk0001Tests.cs --report "$run/format-1"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
$dll = "$run/build/bin/DeepSpaceSaga.Motion.Tests/release/DeepSpaceSaga.Motion.Tests.dll"
$filter = 'FullyQualifiedName=DeepSpaceSaga.Motion.Tests.Ep0055Us0012Tk0001Tests.JoinFromRest|FullyQualifiedName=DeepSpaceSaga.Motion.Tests.Ep0055Us0012Tk0001Tests.FollowTurn|FullyQualifiedName=DeepSpaceSaga.Motion.Tests.Ep0055Us0012Tk0001Tests.StopAndRestart|FullyQualifiedName=DeepSpaceSaga.Motion.Tests.Ep0055Us0012Tk0001Tests.AsternSwitchMotion'
$proc = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test',$dll,'--filter',$filter,'--results-directory',$run,'--logger','trx;LogFileName=focused.trx')
if (-not $proc.WaitForExit(300000)) { $proc.Kill($true); $proc.WaitForExit(); throw 'Timeout 300000 ms' }
if ($proc.ExitCode -ne 0) { throw 'Tests failed' }
$trx = [xml](Get-Content -Raw -LiteralPath "$run/focused.trx")
if ([int]$trx.TestRun.ResultSummary.Counters.passed -ne 4) { throw 'Missing or skipped test' }
```

## Definition of Done

- Изменения ограничены файлами из Code context. Выполнены все шаги, сохранены границы API и инварианты.
- Для AC-1, AC-2, AC-4 в пределах motion зафиксированы ожидаемый и фактический результаты. Все именованные тесты обнаружены и прошли без пропусков.
- Сборка и проверка форматирования проходят. Исходные сбои воспроизведены и описаны отдельно, если они есть.
- Нет скрытых правок или открытых блокирующих решений. Приложены diff и путь к TRX. Проверка в игре оформляется отдельно владельцем.

## Self-containment check

Цель, исходные точки кода, разрешённые файлы, границы изменений и команды проверки перечислены выше. Входы предыдущих тикетов перечислены в зависимостях. При несовпадении базы сверить указанные символы и зафиксировать расхождение в Board.

## Исполнение

Точка за кормой строится по направлению движения. На стоянке сохраняется последний наблюдавшийся курс. Слежение продолжается после выхода в допуск.

Release DeepSpaceSaga.Motion.Tests, dotnet format whitespace --folder --include (изменённые C#), git diff --check — PASS. Тесты NOT RUN до общего прогона US-0012. Игра — оператор.

Проверка истории на 87dc4fef45041a550c726d7764c8902854f022c6 — PASS для 4 именованных методов. См. [реестр](../../Tickets.md). Игровая проверка открыта.
