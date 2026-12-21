---
story: EP-maintenance-US-0072
epic: EP-maintenance
stage: done
---

# Воспроизводимые проверки карты и маршрутов

Как разработчик я хочу проверять карту, полёт, стыковку и загрузку на совместимых сценариях и сравнивать результат по одинаковому набору тестов. Основа — [EP-0055](../../../EP-0055-navigation-commands/Documentation.md) и [полигон US-0067](../EP-maintenance-US-0067-maneuver-scenario/EP-maintenance-US-0067-maneuver-scenario.md). Новые команды в интерфейс не добавлять.

## Тикеты и критерии приёмки

- [EP-maintenance-US-0072-TK-0001](./EP-maintenance-US-0072-TK-0001-map-fixtures/EP-maintenance-US-0072-TK-0001-map-fixtures.md) — Загружать согласованный мир для проверок подписей, ресурсов и карты. Устранить ошибку сборки xUnit2031.
- [EP-maintenance-US-0072-TK-0002](./EP-maintenance-US-0072-TK-0002-selection/EP-maintenance-US-0072-TK-0002-selection.md) — Проверять выбор реальной станции и обработку мыши после изменения размера с учётом меню.
- [EP-maintenance-US-0072-TK-0003](./EP-maintenance-US-0072-TK-0003-save-checks/EP-maintenance-US-0072-TK-0003-save-checks.md) — Повторить проверку восстановления старого курса и активного сканирования с корректным контрактом сохранения.
- [EP-maintenance-US-0072-TK-0004](EP-maintenance-US-0072-TK-0004-station-save/EP-maintenance-US-0072-TK-0004-station-save.md) — Проверить загрузку станции в пакете исходного сценария для Client.
- [EP-maintenance-US-0072-TK-0005](EP-maintenance-US-0072-TK-0005-station-save/EP-maintenance-US-0072-TK-0005-station-save.md) — Проверить загрузку станции в пакете исходного сценария для Engine.

## Результат

Обновлены тестовые миры, привязка сохранений к сценариям и проверки выбора на карте. Результаты приведены ниже.

## Повторное ревью и тестирование 20 декабря 2026

Проверено рабочее дерево `feature/ep-0055-navigation-commands` поверх `3d47a12e0`, включая имеющиеся локальные изменения. Сверены обработчики команд, шаг физики, прогноз карты и сохранение. Проверены пятнадцать замечаний из историй US-0069–0071. Новых кнопок, пунктов меню, горячих клавиш и типов команд нет.

- Наведение и скорость. При переключении целей сохраняется тяга пилота. После короткого поворота или пролёта незавершённое торможение продолжается, в том числе после загрузки. Для ручного радиуса 8 км проверены границы 7,6 и 8,4 км. При потере контакта снимается наведение. При нулевой скорости время ухода продолжает отсчитываться.
- Прогноз. Для двух видов перехвата сравнили предварительное и активное время при разгоне с 3200 до 5000 м/с. Повторное ревью выявило включение торможения после точки в прогноз короткого пролёта. Исправлено. При 1 км/с, торможении 0,04 км/с² и точке через 0,5 км прогноз заканчивается через 505–506 мс. Физика продолжает торможение.
- Маршрут. Проверены возврат через «Маршрут» и «Начать» без правок, новый приказ после перестановки точек, индикатор за границей экрана, охват оставшегося пути камерой, пунктир во время паузы и отсутствие ложного времени прибытия.
- Карта. Проверены ввод поверх панели, радио, выбор станции, первый и следующий кадры полигона, меню направлений, стрелки редактора и причина ожидания орбиты. Использованы реальные методы отрисовки Skia без запуска окна игры. Приёмка на физическом дисплее не проводилась.

### Результаты

[Исходный прогон](D:/DeepSpaceSaga/artifacts/validation/navigation-review/20261220-084827/) содержал 1708 уникальных проверок по полным именам. В новом прогоне есть все эти имена и 28 новых. Из 28 исходных падений 23 теперь проходят. В их числе проверки с исправленными тестовыми мирами и моментами чтения состояния. Это не число исправленных дефектов игры.

| Выборка | Пройдено | Протоколы |
|---|---:|---|
| Только добавленные тесты | 28/28 | [Client](D:/DeepSpaceSaga/artifacts/validation/navigation-fix/20261220-0910-n1/RegressionClient.trx), [Engine](D:/DeepSpaceSaga/artifacts/validation/navigation-fix/20261220-0910-n1/RegressionEngine.trx), [Motion](D:/DeepSpaceSaga/artifacts/validation/navigation-fix/20261220-0910-n1/RegressionMotion.trx) |
| Расширенная, штатный параллелизм | 1730/1736 | [Client](D:/DeepSpaceSaga/artifacts/validation/navigation-fix/20261220-0910-n1/ReleaseClient.trx), [Engine](D:/DeepSpaceSaga/artifacts/validation/navigation-fix/20261220-0910-n1/ReleaseEngine.trx), [Motion](D:/DeepSpaceSaga/artifacts/validation/navigation-fix/20261220-0910-n1/ReleaseMotion.trx), [Contracts](D:/DeepSpaceSaga/artifacts/validation/navigation-fix/20261220-0910-n1/ReleaseContracts.trx) |
| Повтор Engine с тем же фильтром | 346/347 | [RepeatEngine.trx](D:/DeepSpaceSaga/artifacts/validation/navigation-fix/20261220-0910-n1/RepeatEngine.trx) |
| Engine без параллелизма коллекций | 347/347 | [SerialEngine.trx](D:/DeepSpaceSaga/artifacts/validation/navigation-fix/20261220-0910-n1/SerialEngine.trx) |
| Дополнительный поиск по именам команд и карты | 978/979 | [Client](D:/DeepSpaceSaga/artifacts/validation/navigation-fix/20261220-0910-n1/NavClient.trx), [Engine](D:/DeepSpaceSaga/artifacts/validation/navigation-fix/20261220-0910-n1/NavEngine.trx), [Motion](D:/DeepSpaceSaga/artifacts/validation/navigation-fix/20261220-0910-n1/NavMotion.trx), [Contracts](D:/DeepSpaceSaga/artifacts/validation/navigation-fix/20261220-0910-n1/NavContracts.trx) |

Выборки пересекаются. Дополнительный поиск включил ещё 79 уникальных проверок, в том числе проверки переходов между экранами. Из 979 тестов 16 относятся к пространству имён TacticalBattle. Остальные 963 прошли. До исправлений падали 9 из 11 новых тестов движения и 5 из 5 первых тестов движка — [RedMotion.trx](D:/DeepSpaceSaga/artifacts/validation/navigation-fix/20261220-0910-n1/RedMotion.trx) и [RedEngine.trx](D:/DeepSpaceSaga/artifacts/validation/navigation-fix/20261220-0910-n1/RedEngine.trx).

### Оставшиеся отклонения

- Те же пять падений, что и в исходном клиенте. `NoDronesWithLiveShipReturnsMap` и `ShipDeathCannotNavigateToLiveMap` исчерпывают время в CreateBattleAsync. В `ActualWindowF5WritesOpenLootWithoutClosingMap` уже открыт экран результатов вместо боя. Два варианта `DebriefLessonsMatchTheCatalogAndQuoteToMap` расходятся с текстом возврата на карту на русском и английском.
- В дополнительном прогоне `PhaseOutcomeTests.Outcome_panel_and_navigation_match_reference` ожидает 21 ход и видит 24. Проверка останавливается до щелчка по кнопке выхода из боя.
- В двух параллельных прогонах `PauseSimulationTests.Snapshot_while_paused_has_speed0` получил Speed1 после запроса Speed0. Тест читает следующий элемент неограниченной очереди без проверки момента его создания. Возможна задержка чтения ранее созданного снимка. При последовательном запуске весь проект прошёл. Точная причина не установлена. Сценарий теста не выдаёт навигационных приказов.

Экраны боя, их эталоны и общую паузу симуляции в этой задаче не меняли.

### Воспроизведение

Каталог доказательств — [протоколы, настройки и кадры](D:/DeepSpaceSaga/artifacts/validation/navigation-fix/20261220-0910-n1/). Фильтры расширенной выборки — [Client](D:/DeepSpaceSaga/artifacts/validation/navigation-fix/20261220-0910-n1/ReleaseClient.runsettings), [Engine](D:/DeepSpaceSaga/artifacts/validation/navigation-fix/20261220-0910-n1/ReleaseEngine.runsettings), [Motion](D:/DeepSpaceSaga/artifacts/validation/navigation-fix/20261220-0910-n1/ReleaseMotion.runsettings), [Contracts](D:/DeepSpaceSaga/artifacts/validation/navigation-fix/20261220-0910-n1/ReleaseContracts.runsettings). Отдельно сохранены [SerialEngine.runsettings](D:/DeepSpaceSaga/artifacts/validation/navigation-fix/20261220-0910-n1/SerialEngine.runsettings) и [Navigation.runsettings](D:/DeepSpaceSaga/artifacts/validation/navigation-fix/20261220-0910-n1/Navigation.runsettings). Кадры привязаны к тикетам US-0070 и US-0071.

Из `D:/DeepSpaceSaga/DSS` задать `$out` как новый абсолютный каталог в `D:/DeepSpaceSaga/artifacts/validation/navigation-fix/`, `$evidence` как указанный выше каталог доказательств. Для первичного прогона использовать следующие команды PowerShell.

```powershell
New-Item -ItemType Directory -Path $out -ErrorAction Stop | Out-Null
$env:TEMP = $env:TMP = $env:DSS_VALIDATION_ROOT = $env:DSS_NAVIGATION_RENDER_DIR = $out
$env:DSS_VALIDATION_SMALL_MONITOR = '1'
$env:DSS_CLIENT_OUTPUT = "$out/final/bin/DeepSpaceSaga.Client/release"
foreach ($layer in 'Client','Engine','Motion','Contracts') {
    dotnet test "tests/DeepSpaceSaga.$layer.Tests" -c Release --artifacts-path "$out/final" -p:NuGetAudit=false -m:1 -nr:false --settings "$evidence/Release$layer.runsettings" --results-directory "$out" --logger "trx;LogFileName=Release$layer.trx" *> "$out/Release$layer.log"
}
```

Для повторных проверок использовать ту же сборку с `--no-build --no-restore`, соответствующий файл настроек и новые имена протоколов. Для добавленных тестов вместо `--settings` в Client, Engine и Motion использовать `--filter 'FullyQualifiedName~NavigationRegressionTests|FullyQualifiedName~PilotSpeedEngineTests.ChangingGuidanceDoesNotDiscardPreset|FullyQualifiedName~PilotSpeedEngineTests.StopSurvivesShortFlightAndReload'`.
