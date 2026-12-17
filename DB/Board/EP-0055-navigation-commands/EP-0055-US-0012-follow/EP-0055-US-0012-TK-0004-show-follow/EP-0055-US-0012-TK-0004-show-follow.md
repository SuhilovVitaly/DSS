---
epic: EP-0055-navigation-commands
story: EP-0055-US-0012-follow
ticket: EP-0055-US-0012-TK-0004-show-follow
title: "Различить место в строю и свободное удержание дальности"
stage: implemented
layer: client
test_project: DeepSpaceSaga.Client.Tests
depends_on: [EP-0055-US-0012-TK-0003-labels]
files_touched: 5
serves: [AC-1, AC-2, AC-3, AC-4]
created: 2026-12-14T16:13:12Z
previous_approval: workflow
revision: 5
approval: workflow
updated: 2026-12-17T08:47:24Z
---

# Различить место в строю и свободное удержание дальности

## Why

[US-0012](../EP-0055-US-0012-follow.md) · [EP-0055](../../Documentation.md) · Входные тикеты — [EP-0055/US-0012/TK-0003](../EP-0055-US-0012-TK-0003-labels/EP-0055-US-0012-TK-0003-labels.md).

Как капитан, я выбираю «Сопровождение → За кормой» и дистанцию за кормой ведущего. Корабль самостоятельно занимает место и поддерживает его на поворотах, при разгоне и торможении ведущего. Я вижу текущий разрыв и состояние удержания. В том же меню можно сменить положение.

Оставить один вход «Сопровождение» и визуально отличить требуемую точку за кормой от кольца дальности.

## Decisions

Историческое утверждение US-0012 от 2026-12-14T15:46:57Z — «утверждаю».

В редакции D-5 использовать [раскладку US-0016](../../EP-0055-US-0016-panel/EP-0055-US-0016-panel.md#состав-панелей).

[Поручение D-4](../../Documentation.md#сокращение-команд) — сократить и оптимизировать команды.

2026-12-16T07:35:30Z · «Создай все без моего утверждения и дай мне результат как саммари сторис с пояснением того что в них». Поручение относится к подготовке полного плана. Индивидуального согласования содержания не было.

2026-12-17T08:47:24Z · D-5. «Давай переделаем эпик 55 по твоим рекомендациям. Обнови все сторисы и тикеты и проверь, что нужно изменить в эпике 56 с учетом новых команд.»

## Assumptions

Граница текущей истории. При следовании корабль сразу занимает позицию за целью и удерживает её. Достижение позиции не завершает приказ. Разового режима выхода за цель нет.

A-1. Регистрировать действие через общий обработчик карточки и использовать переводы Flight.*. Учитывать только принятые снимки. Схема данных приведена в [US-0001/TK-0001](../../EP-0055-US-0001-orders/EP-0055-US-0001-TK-0001-flight-dto/EP-0055-US-0001-TK-0001-flight-dto.md).

## Code context

Пути от корня DSS. Исходные ориентиры сверены по рабочему дереву при HEAD `cb376a7fd`. Новые файлы зависимостей должны появиться к началу тикета.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.cs` | Расширение при исполнении | Общее подменю и отображение на карте принадлежат экрану сессии и общей карточке сопровождения. |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.KeepDistance.cs` | Расширение при исполнении | Общее подменю и отображение на карте принадлежат экрану сессии и общей карточке сопровождения. |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.FlightOrders.cs` | Запланирован в `EP-0055-US-0001-TK-0005-card` | Подключить Follow как единственный режим «Следования». Связать ввод и карточку с выбранным действием |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.Follow.cs` | Новый файл в этом тикете | Показать отступ, текущий разрыв, кормовой маркер и фазу восстановления |
| `tests/DeepSpaceSaga.Client.Tests/Ep0055Us0012Tk0004Tests.cs` | Новый файл в этом тикете | Именованные тесты результата |

## Public API after the change

No API change. Изменения ограничены внутренней реализацией и тестами.

## Implementation steps

1. `GameSessionScreen.FlightOrders.cs` — Подключить Follow как единственный режим «Следования». Связать ввод и карточку с выбранным действием. При отмене черновика оставить активный приказ и его прогноз.
2. `GameSessionScreen.Follow.cs` — Показать отступ, текущий разрыв, кормовой маркер и фазу восстановления. Без курса предложить Keep Distance с отдельным подтверждением. Убрать маркер после отмены, объяснить недостижимость.
3. `Ep0055Us0012Tk0004Tests.cs` — Добавить проверки `AftMarker`, `FallbackOffer`, `ManualOverrideDoesNotResume`.
4. В пределах перечисленных файлов выполнить проверку D-5. Оставить один вход «Сопровождение» и визуально отличить требуемую точку за кормой от кольца дальности. В Ep0055Us0012Tk0004Tests.cs добавить отдельный [Fact] AsternSwitchView.

## Out of scope

Не менять управление ведущим и не начинать стыковку. Не изменять файлы других слоёв и нормативные документы.

## Invariants

Клиент работает со снимками и командами сессии. Отрисовка не вызывает Engine и не раскрывает скрытые планы. Источник — `DB/Documentation/00-Process/CLAUDE.md:19–23`.

Follow регулирует обе оси и продолжается после выхода на позицию. Для объекта без определимого курса предложить Keep Distance.

Сохраняются ограничения двигателя и действующие правила расхода топлива.

## Tests

Целевые критерии истории для проверки своей части результата

- **AC-1.** С места занять заданную позицию за кормой более медленного ведущего. На прямом контрольном участке удерживать её минимум 60 физических секунд. Допустимое расстояние от корабля до заданной позиции — большее из 100 м и 5% дистанции следования.
- **AC-2.** После плавного поворота, разгона или торможения достижимой цели восстановить строй. При остановке ведущего затормозить в заданной позиции, используя его последний определённый курс. Когда ведущий снова тронется, продолжить следование.
- **AC-3.** Если ведущий становится недостижимым, предупредить игрока. При потере наблюдения завершить приказ с объяснением. При ручном вмешательстве отменить следование без автоматического возобновления. Запрос стыковки не отправлять.

Добавить отдельные методы [Fact] без параметров в `DeepSpaceSaga.Client.Tests.Ep0055Us0012Tk0004Tests`. В проверке без окна подать снимки и события ввода. Проверить показанное состояние и число отправок через подмену сессии. Отдельно проверить потерю цели и отмену. Ориентир для тестовой среды — `tests/DeepSpaceSaga.Client.Tests/GameSessionNavigationTests.cs:15–29`.

- **AC-4.** `AsternSwitchView` — Оставить один вход «Сопровождение» и визуально отличить требуемую точку за кормой от кольца дальности.

**Общий сценарий.** Режим «За кормой» выбирается внутри сопровождения. После подтверждённой смены со свободной позиции остаётся один ведущий, а ошибка измеряется до позиции за ним. Отказ не сбрасывает прежний режим.

Будущая проверка из корня DSS. Предел дерева процесса 300000 мс.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0055-us0012-tk0004/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:ArtifactsPath = "$run/build"
$env:UseArtifactsOutput = "true"
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -c Release --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
dotnet format src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.FlightOrders.cs src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.Follow.cs --report "$run/format-0"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
dotnet format tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Client.Tests/Ep0055Us0012Tk0004Tests.cs --report "$run/format-1"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
$dll = "$run/build/bin/DeepSpaceSaga.Client.Tests/release/DeepSpaceSaga.Client.Tests.dll"
$filter = 'FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0055Us0012Tk0004Tests.AftMarker|FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0055Us0012Tk0004Tests.FallbackOffer|FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0055Us0012Tk0004Tests.ManualOverrideDoesNotResume|FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0055Us0012Tk0004Tests.AsternSwitchView'
$proc = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test',$dll,'--filter',$filter,'--results-directory',$run,'--logger','trx;LogFileName=focused.trx')
if (-not $proc.WaitForExit(300000)) { $proc.Kill($true); $proc.WaitForExit(); throw 'Timeout 300000 ms' }
if ($proc.ExitCode -ne 0) { throw 'Tests failed' }
$trx = [xml](Get-Content -Raw -LiteralPath "$run/focused.trx")
if ([int]$trx.TestRun.ResultSummary.Counters.passed -ne 4) { throw 'Missing or skipped test' }
```

## Definition of Done

- Изменения ограничены файлами из Code context. Выполнены все шаги, сохранены границы API и инварианты.
- Для AC-1, AC-2, AC-3, AC-4 в пределах client зафиксированы ожидаемый и фактический результаты. Все именованные тесты обнаружены и прошли без пропусков.
- Сборка и проверка форматирования проходят. Исходные сбои воспроизведены и описаны отдельно, если они есть.
- Нет скрытых правок или открытых блокирующих решений. Приложены diff и путь к TRX. Проверка в игре оформляется отдельно владельцем.

## Self-containment check

Цель, исходные точки кода, разрешённые файлы, границы изменений и команды проверки перечислены выше. Входы предыдущих тикетов перечислены в зависимостях. При несовпадении базы сверить указанные символы и зафиксировать расхождение в Board.

## Исполнение

Кормовой маркер, восстановление строя, дистанция и относительная скорость. При no_heading повтор в свободном режиме только по отдельной кнопке.

Release DeepSpaceSaga.Client.Tests, dotnet format whitespace --folder --include (изменённые C#), git diff --check — PASS. Тесты NOT RUN до общего прогона US-0012. Игра — оператор.

Проверка истории на 87dc4fef45041a550c726d7764c8902854f022c6 — PASS для 4 именованных методов. См. [реестр](../../Tickets.md). Игровая проверка открыта.
