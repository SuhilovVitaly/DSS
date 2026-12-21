---
ticket: EP-maintenance-US-0067-TK-0034
story: EP-maintenance-US-0067
epic: EP-maintenance
stage: done
layer: Client
depends_on: [EP-maintenance-US-0067-TK-0029]
files_touched: 5
created: 2026-12-18T08:56:27Z
---

# Развёртка миниатюры перехвата

[История](../EP-maintenance-US-0067-maneuver-scenario.md) · [Панель](../EP-maintenance-US-0067-TK-0029-navigation-dashboard/EP-maintenance-US-0067-TK-0029-navigation-dashboard.md) · [Перехват](../../../../EP-0055-navigation-commands/EP-0055-US-0009-intercept/EP-0055-US-0009-intercept.md)

По запросу игрока вертикальная линия проходит слева направо за две секунды. Между проходами две секунды видна обычная панель. При паузе игры (Speed0) также сразу отключаются линия, свечение и изменение яркости траектории. Следующий проход начинается через четыре секунды от начала предыдущего. Траектория сразу за ней становится ярче. Впереди остаётся читаемый приглушённый прогноз. Использовать время интерфейса и текущие точки без задержки расчётов. Эффект действует только внутри миниатюры при наличии прогноза сближения с выбранной целью. Сетка, подпись, маркеры и показатели сохраняют читаемость. Команды, карта, физика и публичный API без изменений.

## Code context

| Файл | Изменение |
|---|---|
| src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.cs | Передать время кадра из Render |
| src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.NavigationSpeed.cs | Передать время через DrawNavigationPanels |
| src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.NavigationDashboard.cs | Передать время через DrawDashboard |
| src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.NavigationPlot.cs | Отрисовать развёртку в DrawDashboardPlot |
| tests/DeepSpaceSaga.Client.Tests/NavigationDashboardTests.cs | Проверить кадры Skia с заданным временем |

## Приёмка

Тест ForecastSweepPausesForTwoSecondsBetweenPasses проверяет направление, двухсекундную паузу, совпадение с обычной панелью при остановке игры, возобновление, период, яркость траектории, границы и отключение без прогноза. Запустить NavigationDashboardTests в Release с лимитом 300000 мс, проверить git diff --check.

## Результат

Реализовано для миниатюры с точкой сближения, включая «Интерсепт», «Встречу» и ApproachTo. [Анимация с проходом 2 с и паузой 2 с](D:/DeepSpaceSaga/artifacts/validation/plot-sweep/1797584465506/sweep.gif) из кадров Skia. [Все 26 тестов прошли](D:/DeepSpaceSaga/artifacts/validation/plot-sweep/1797584465506/client.trx), git diff --check без ошибок. При Speed0 и между проходами миниатюры совпали пиксель в пиксель на неизменном прогнозе. Нативную игру не запускали.

В исходном Ep0055Us0016Tk0003Tests.cs на строке 60 анализатор xUnit2031 блокирует стандартную сборку тестов. Только для запуска оставлен уровнем warning. Лимит процесса 300000 мс.

~~~powershell
dotnet test tests/DeepSpaceSaga.Client.Tests -c Release --artifacts-path D:/DeepSpaceSaga/artifacts/validation/plot-sweep/1797584465506/build -m:1 -nr:false -p:NuGetAudit=false -p:WarningsNotAsErrors=xUnit2031 --filter 'FullyQualifiedName~NavigationDashboardTests|FullyQualifiedName~CoastInterceptViewTests' --results-directory D:/DeepSpaceSaga/artifacts/validation/plot-sweep/1797584465506 --logger 'trx;LogFileName=client.trx'
~~~
