---
epic: EP-0056-maneuver-physics
story: EP-0056-US-0001-ship-profile
ticket: EP-0056-US-0001-TK-0003-resolve
title: "Выбирать профиль по классу корабля и установленному двигателю"
stage: approved
layer: engine
test_project: DeepSpaceSaga.Engine.Tests
depends_on: [EP-0056-US-0001-TK-0002-envelope]
files_touched: 5
serves: [AC-1, AC-2, AC-3, AC-4]
created: 2026-12-16T07:35:30Z
approval: workflow
revision: 2
updated: 2026-12-17T08:47:24Z
---

# Выбирать профиль по классу корабля и установленному двигателю

## Why

[US-0001](../EP-0056-US-0001-ship-profile.md) · [EP-0056](../../Documentation.md) · Входные тикеты — [EP-0056/US-0001/TK-0002](../EP-0056-US-0001-TK-0002-envelope/EP-0056-US-0001-TK-0002-envelope.md).

Как капитан, я вижу минимальный радиус своего класса, компенсацию перегрузки и доступное ускорение. При смене корабля я могу сравнить тормозные пути при одинаковой начальной скорости.

Пересчитать максимум по установленному двигателю без изменения запомненного процента.

## Decisions

2026-12-16T07:35:30Z · «Создай все без моего утверждения и дай мне результат как саммари сторис с пояснением того что в них». Поручение относится к подготовке полного плана. Индивидуального согласования содержания не было.

2026-12-17T08:47:24Z · D-5. «Давай переделаем эпик 55 по твоим рекомендациям. Обнови все сторисы и тикеты и проверь, что нужно изменить в эпике 56 с учетом новых команд.»

## Assumptions

Для первого прохода использовать следующие пары радиуса в метрах и коэффициента K. rescue-shuttle — 3000 и 5, tetrarch — 12000 и 15, mukha — 3000 и 5, shmel — 3000 и 5. Для двух последних временно используется профиль малого корпуса до отдельной балансировки. Экипажный предел G = 2, время нарастания до полного усилия 2 с. Это допущения для разработки с открытой балансировкой.

## Code context

Пути от корня DSS при `3d8df5d06`. Ссылки на задачи обозначают ожидаемую базу после зависимостей. Границы слоя — engine.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/Content/ShipClassDefinition.cs` | `src/DeepSpaceSaga.Engine/Content/ShipClassDefinition.cs:9–13` | Добавить необязательные параметры класса из схемы |
| `src/DeepSpaceSaga.Engine/Content/EngineContentLoader.cs` | `src/DeepSpaceSaga.Engine/Content/EngineContentLoader.cs:284–300` | В LoadShipClasses проверять заданные значения и полноту пары |
| `src/DeepSpaceSaga.Engine/SimulationEngine.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.cs:890,1157,3583,4202` | При создании, чтении слота и смене корабля получить класс и реальный двигатель |
| `src/DeepSpaceSaga.Engine/RuntimeMotion.cs` | `src/DeepSpaceSaga.Engine/RuntimeMotion.cs:10` | Сохранить привязку к профилю при построении позы |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0056Us0001Tk0003Tests.cs` | Новый файл проверок | Проверки ниже для слоя engine |

## Public API after the change

Расширение данных класса (необязательные double? minTurnRadiusM и inertialCompensation). Источник экипажного предела и времени нарастания в первой итерации общий по A1. Публичные команды не меняются.

## Implementation steps

1. `ShipClassDefinition.cs` — Добавить необязательные параметры класса из схемы. Сохранить порядок прежних аргументов.
2. `EngineContentLoader.cs` — В LoadShipClasses проверять заданные значения и полноту пары. При ошибке указать класс и параметр. Различить отсутствие старых полей и явный ноль.
3. `SimulationEngine.cs` — При создании, чтении слота и смене корабля получить класс и реальный двигатель. Перевести угловой темп в радианы в секунду. Применить A1 и передать Profile в доступную позу. Не затрагивать тактические характеристики.
4. `RuntimeMotion.cs` — Сохранить привязку к профилю при построении позы. Для старой записи без профиля использовать проверенный класс, для неизвестного класса без параметров запретить новые автоматические команды с причиной.
5. В `Ep0056Us0001Tk0003Tests.cs` добавить указанные ниже методы [Fact] без параметров. Для каждого отдельный начальный снимок и проверка наблюдаемого результата этого слоя.
6. В пределах перечисленных файлов выполнить проверку D-5. Пересчитать максимум по установленному двигателю без изменения запомненного процента. В Ep0056Us0001Tk0003Tests.cs добавить отдельный [Fact] LimitProfileEngine.

## Out of scope

Не изменять другие слои, управление в тактическом бою, экономику и состав команд EP-0055. Не добавлять моделирование здоровья пилота.

## Invariants

Время в секундах движения, координаты карты × 100 дают метры, км/с × 1000 дают м/с. Общий предел a = min(ускорение двигателя, 9,81 × G × K). Сумма квадратов продольной и боковой компонент ≤ a². Для v > 0 кривизна по модулю ≤ min(1/Rmin, ωmax/v), боковая компонента равна v² × кривизна. При v = 0 сохранять курс. Для переходов ограничить изменение каждой компоненты в осях движения величиной a за время нарастания с одновременной проверкой суммарного предела.

Engine отвечает за принятый приказ, дедупликацию, наблюдаемость и фактический расход. Запрос не подтверждает выполнение. Не менять тактическое движение и торговые правила. Основания — `DB/Documentation/00-Process/CLAUDE.md:12–25`, `DB/Documentation/01-Requirements/EngineRequirements.md:29–65` и [правила EP-0056](../../Documentation.md#общие-проверки).

## Tests

В `DeepSpaceSaga.Engine.Tests.Ep0056Us0001Tk0003Tests` проверить вклад своего слоя в критерии истории. Для соседних слоёв брать детерминированные входные и ожидаемые данные по контракту. Проверки не заменяют итоговую демонстрацию истории.

- **AC-1.** `EngineSwapKeepsHullRadius` — На двух тестовых корпусах с одинаковым двигателем и пределом экипажа отличаются расчётный радиус и тормозной путь согласно их параметрам. Предел класса сохраняется после смены двигателя.
- **AC-2.** `ShipSwitchRefreshesLimits` — На одном корпусе увеличить компенсацию вдвое. Доступное ускорение растёт только до предела установленного двигателя. Смена корабля обновляет расчёт и единицы в карточке.
- **AC-3.** `LegacyShipAndInvalidPair` — Все классы, доступные на карте, имеют проверяемый профиль. Отсутствующее значение в старой записи восстанавливается по классу. Повреждённая конфигурация даёт диагностику без бесконечной тяги.

- **AC-4.** `LimitProfileEngine` — Пересчитать максимум по установленному двигателю без изменения запомненного процента.

**Общий сценарий.** При смене корабля процентный потолок пересчитывается от нового Vmax, абсолютное задание сохраняет единицы. До подтверждения показать новое ограничение или причину недоступности.

Будущая проверка из корня DSS. Предел дерева процесса 300000 мс.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0056-us0001-tk0003/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:ArtifactsPath = "$run/build"
$env:UseArtifactsOutput = "true"
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj -c Release --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
dotnet format src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Engine/Content/ShipClassDefinition.cs src/DeepSpaceSaga.Engine/Content/EngineContentLoader.cs src/DeepSpaceSaga.Engine/SimulationEngine.cs src/DeepSpaceSaga.Engine/RuntimeMotion.cs --report "$run/format-0"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
dotnet format tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Engine.Tests/Ep0056Us0001Tk0003Tests.cs --report "$run/format-1"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
$dll = "$run/build/bin/DeepSpaceSaga.Engine.Tests/release/DeepSpaceSaga.Engine.Tests.dll"
$filter = 'FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0056Us0001Tk0003Tests.EngineSwapKeepsHullRadius|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0056Us0001Tk0003Tests.ShipSwitchRefreshesLimits|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0056Us0001Tk0003Tests.LegacyShipAndInvalidPair|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0056Us0001Tk0003Tests.LimitProfileEngine'
$proc = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test',$dll,'--filter',$filter,'--results-directory',$run,'--logger','trx;LogFileName=focused.trx')
if (-not $proc.WaitForExit(300000)) { $proc.Kill($true); $proc.WaitForExit(); throw 'Timeout 300000 ms' }
if ($proc.ExitCode -ne 0) { throw 'Tests failed' }
$trx = [xml](Get-Content -Raw -LiteralPath "$run/focused.trx")
if ([int]$trx.TestRun.ResultSummary.Counters.passed -ne 4) { throw 'Missing or skipped test' }
```

## Definition of Done

- Выполнены все шаги только в файлах из Code context. Интерфейсы и границы слоя соблюдены.
- Для AC-1, AC-2, AC-3, AC-4 зафиксированы фактический результат и путь к TRX. Обнаружены и прошли все 4 именованные проверки без пропусков.
- Проверены сборка и форматирование своего слоя. Исходное падение, если оно есть, воспроизведено отдельно.
- Нет скрытых правок или блокирующих вопросов. Нативная оценка владельцем учитывается отдельно.

## Self-containment check

Слой, разрешённые пути, ожидаемые входы и результаты заданы выше. Зависимые изменения использовать только после появления указанного контракта. При расхождении сохранить границы тикета и зафиксировать фактическую разницу в Board.
