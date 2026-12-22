---
ticket: EP-maintenance-US-0067-TK-0044
story: EP-maintenance-US-0067
stage: done
---

# Отмена прогноза после снятия паузы

[История](../EP-maintenance-US-0067-maneuver-scenario.md) · [EP-0055](../../../../EP-0055-navigation-commands/Documentation.md) · Зависимости TK-0039, TK-0041 и TK-0043 выполнены.

## Проблема и приёмка

В отладке на карте во время разгона к AST-0020 после снятия паузы пробелом Visual Studio прерывает исполнение на штатной отмене старого прогноза. Не выбрасывать исключение при замене фонового расчёта, включая ожидание и проверку группы шагов встречи. Устаревший расчёт не должен публиковать результат в новую линию. Сохранить действующий контракт ProjectBatch, лимит потоков, физику и управление.

## Code context

- src/DeepSpaceSaga.Client/UI/Screens/GameSession/ManeuverThrottleForecast.cs
- src/DeepSpaceSaga.Client/UI/Screens/GameSession/ManeuverForecastCache.cs
- src/DeepSpaceSaga.Motion/MeetingForecast.cs
- tests/DeepSpaceSaga.Client.Tests/ContactThrottleForecastTests.cs
- tests/DeepSpaceSaga.Motion.Tests/MeetingForecastTests.cs

## Проверка

Debug и Release. Отмена до старта, во время проверки и после публикации, повторная выдача прогноза, смена цели, пауза и продолжение пробелом. Проверить также штатный расчёт траектории.

## Результат 21 декабря 2026

В 08:18:03 после Space на карте Visual Studio остановила все потоки на строке 36 ManeuverThrottleForecast.Project. Исключение OperationCanceledException относилось к старому расчёту для AST-0020 на 11 989 мс движения. У нового расчёта того же приказа на 12 194 мс был другой, действующий источник отмены. Оба прогноза учитывали задание 6000 м/с. Поток интерфейса находился в отрисовке. [Диагностика](D:/DeepSpaceSaga/artifacts/validation/pause-hang/20261221-081906/Diagnosis.txt). Дамп удалён.

Клиент отбрасывает отменённый прогноз без исключения. Промежуточные результаты каждого расчёта изолированы. В Motion добавлен ProjectBatchOrNull с проверкой отмены при ожидании и после завершения проверок группы. Прежний ProjectBatch сохранил контракт для других вызывающих. Нет изменений в физике, вводе и настройках отладчика.

- До исправления обе проверки воспроизвели OperationCanceledException на исходной строке 36 — [Before.trx](D:/DeepSpaceSaga/artifacts/validation/pause-hang/20261221-081906/Before.trx).
- Debug и Release — по 140 тестов клиента и 119 тестов Motion без отказов и пропусков. Протоколы [DebugClient.trx](D:/DeepSpaceSaga/artifacts/validation/pause-hang/20261221-081906/DebugClient.trx), [DebugMotion.trx](D:/DeepSpaceSaga/artifacts/validation/pause-hang/20261221-081906/DebugMotion.trx), [ReleaseClient.trx](D:/DeepSpaceSaga/artifacts/validation/pause-hang/20261221-081906/ReleaseClient.trx), [ReleaseMotion.trx](D:/DeepSpaceSaga/artifacts/validation/pause-hang/20261221-081906/ReleaseMotion.trx).
- В отдельном процессе установлен обработчик AppDomain.CurrentDomain.FirstChanceException для OperationCanceledException. Повторены по 20 раз SpaceResumeAtAsteroidTwentyDiscardsStaleAccelerationForecastWithoutThrowing, CancellingAfterFirstPrefixStopsFurtherPublication и ReplacingAnInFlightMeetingCannotPublishTheOldTargetsLine. До исправления 44 исключения за 60 вызовов, после исправления 0 за 60 вызовов в каждой конфигурации. [FirstBefore.txt](D:/DeepSpaceSaga/artifacts/validation/pause-hang/20261221-081906/FirstBefore.txt), [FirstDebug.txt](D:/DeepSpaceSaga/artifacts/validation/pause-hang/20261221-081906/FirstDebug.txt), [FirstRelease.txt](D:/DeepSpaceSaga/artifacts/validation/pause-hang/20261221-081906/FirstRelease.txt).
- В отдельном процессе с удержанием семафора производителя 20 раз отменён расчёт в очереди, без исключений. Следующий расчёт вернул 16 шагов и освободил семафор. [Contention.txt](D:/DeepSpaceSaga/artifacts/validation/pause-hang/20261221-081906/Contention.txt).
- Обработчик пробела проверен без окна. В тесте использованы координаты и скорости из дампа, смена прогноза смоделирована явной отменой. Повторный запуск игры в Visual Studio не выполнялся. Тестовые сборки вынесены в каталог валидации. git diff --check прошёл.

Из D:/DeepSpaceSaga/DSS в PowerShell для нового запуска задать $r как новый абсолютный каталог под D:/DeepSpaceSaga/artifacts/validation/pause-hang/. Использованные команды для итоговых проверок

```powershell
New-Item -ItemType Directory -Path $r -ErrorAction Stop | Out-Null
$env:TEMP=$env:TMP=$env:DSS_VALIDATION_ROOT=$r
$env:DSS_VALIDATION_SMALL_MONITOR='1'
$filter='FullyQualifiedName~ContactThrottleForecastTests|FullyQualifiedName~MeetingForecastTests|FullyQualifiedName~SpeedPanelTests|FullyQualifiedName~ApproachTo|FullyQualifiedName~NavigationRegressionTests|FullyQualifiedName~ManeuverScenario|FullyQualifiedName~Meeting|FullyQualifiedName~Rendezvous|FullyQualifiedName~PilotSpeed|FullyQualifiedName~CoastIntercept'
foreach($config in 'Debug','Release'){
 $env:DSS_CLIENT_OUTPUT="$r/build/bin/DeepSpaceSaga.Client/"+$config.ToLowerInvariant()
 foreach($layer in 'Motion','Client'){
  $name="$config$layer"
  dotnet test "tests/DeepSpaceSaga.$layer.Tests" -c $config --artifacts-path "$r/build" -p:NuGetAudit=false -m:1 -nr:false --filter $filter --results-directory "$r" --logger "trx;LogFileName=$name.trx" *> "$r/$name.log"
  Get-Content "$r/$name.log" -Tail 3
  if($LASTEXITCODE -ne 0 -and !(Test-Path "$r/$name.trx")){throw $name}
 }
}
```
