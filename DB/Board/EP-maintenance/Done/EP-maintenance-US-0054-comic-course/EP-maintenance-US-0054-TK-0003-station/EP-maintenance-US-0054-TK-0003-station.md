---
epic: EP-maintenance
story: EP-maintenance-US-0054-comic-course
ticket: EP-maintenance-US-0054-TK-0003-station
title: Завершать видимое продолжение курса у станции
stage: done
approval_kind: workflow
layer: client
depends_on: []
files_touched: 4
serves: [AC3]
created: 2026-12-15T13:00:53.292Z
revision: 2
---

# Завершать видимое продолжение курса у станции

## Why
[История](../EP-maintenance-US-0054-comic-course.md), AC3. Капитан справа, собеседник на постоянной стороне. Масштаб персонажей сохраняется при смене говорящего и длины реплики. Линия курса до станции заканчивается на станции.

## Decisions
Сохранить действия, переходы и физику движения. Проверить представление через Skia без нативного окна.

## Уточнение AC3 от 17 декабря 2026
При перелёте Rescue к Aurora после выбора шаттла или другого объекта пунктир проходит сквозь станцию. В `LimitStationCourse` выделение перекрывает станцию из обзора системы. При отсутствии явной навигационной цели обе линии должны по-прежнему заканчиваться у станции на курсе. Проверить смену выделения на паузе в `AuroraCourseSurvivesSelectionChange`.

## Code context
| Файл | Область |
|---|---|
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.cs` | Завершать видимое продолжение курса у станции |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/TrajectoryViewportGeometry.cs` | Завершать видимое продолжение курса у станции |
| `tests/DeepSpaceSaga.Client.Tests/TrajectoryViewportTests.cs` | Завершать видимое продолжение курса у станции |
| `tests/DeepSpaceSaga.Client.Tests/Aurora/Ep0053Us0008Tk0004Tests.cs` | Завершать видимое продолжение курса у станции |

## Public API after the change
Без изменений команд и формата сохранений.

## Implementation steps
Завершать видимое продолжение курса у станции. Проверить поведение при смене узла или цели.

## Out of scope
Перерисовка ресурсов и изменение полёта.

## Invariants
Текст принадлежит говорящему. Обычный прогноз свободного полёта остаётся доступен.

## Tests
Целевые проверки клиента и редактора, лимит процесса 300000 мс.

## Definition of Done
AC3 подтверждён тестами.

## Self-containment check
Пути, область и проверки указаны.

## Результат

Выполнено. [Отчёт и контрольные кадры](D:/DeepSpaceSaga/artifacts/validation/comic-course/1797339626735/Validation.md). Прошли 234 проверки клиента и 8 проверок редактора. Проверки отрисовки выполнены без нативного окна.

### Повторная проверка AC3 от 17 декабря 2026

Исправлено в клиенте. Явная цель навигации сохраняет приоритет. Для начального курса Rescue карта учитывает станцию из обзора системы до выделенного объекта. Проверка пересечения траектории со станцией и физика полёта не менялись.

[До исправления](D:/DeepSpaceSaga/artifacts/validation/aurora-course/20261217-0739-f319/before/tests.trx) после выбора Rescue конец прогноза смещался с X = 240 на X = 960. [После исправления](D:/DeepSpaceSaga/artifacts/validation/aurora-course/20261217-0739-f319/after/tests.trx) прошли 86 из 86 проверок. Обе линии заканчиваются на станции при выборе станции, Rescue и другого корабля. Проверка через Skia без нативного окна.

```powershell
$r = 'D:/DeepSpaceSaga/artifacts/validation/aurora-course/20261217-0739-f319'
$env:DSS_CLIENT_OUTPUT = "$r/build/bin/DeepSpaceSaga.Client/release"
$env:TEMP = $env:TMP = $r
$env:DSS_VALIDATION_ROOT = "$r/after"
dotnet test tests/DeepSpaceSaga.Client.Tests -c Release --artifacts-path "$r/build" -m:1 -nr:false -p:NuGetAudit=false --results-directory "$r/after" --filter 'FullyQualifiedName~TrajectoryViewportTests|FullyQualifiedName~ExternalPlayerTrajectoryTests|FullyQualifiedName~FutureTrajectoryTests|FullyQualifiedName~Ep0053Us0008Tk0004Tests|FullyQualifiedName~TacticalMapSnapshotTests' --logger 'trx;LogFileName=tests.trx'
```
