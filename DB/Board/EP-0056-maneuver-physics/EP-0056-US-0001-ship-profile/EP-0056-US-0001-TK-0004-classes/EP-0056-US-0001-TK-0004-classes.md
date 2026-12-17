---
epic: EP-0056-maneuver-physics
story: EP-0056-US-0001-ship-profile
ticket: EP-0056-US-0001-TK-0004-classes
title: "Настроить классы карты и подписи параметров"
stage: approved
layer: content-data
test_project: DeepSpaceSaga.Client.Tests
depends_on: [EP-0056-US-0001-TK-0003-resolve]
files_touched: 4
serves: [AC-1, AC-2, AC-3, AC-4]
created: 2026-12-16T07:35:30Z
approval: workflow
revision: 2
updated: 2026-12-17T08:47:24Z
---

# Настроить классы карты и подписи параметров

## Why

[US-0001](../EP-0056-US-0001-ship-profile.md) · [EP-0056](../../Documentation.md) · Входные тикеты — [EP-0056/US-0001/TK-0003](../EP-0056-US-0001-TK-0003-resolve/EP-0056-US-0001-TK-0003-resolve.md).

Как капитан, я вижу минимальный радиус своего класса, компенсацию перегрузки и доступное ускорение. При смене корабля я могу сравнить тормозные пути при одинаковой начальной скорости.

Развести подписи профиля, доступного максимума и лимита игрока.

## Decisions

2026-12-16T07:35:30Z · «Создай все без моего утверждения и дай мне результат как саммари сторис с пояснением того что в них». Поручение относится к подготовке полного плана. Индивидуального согласования содержания не было.

2026-12-17T08:47:24Z · D-5. «Давай переделаем эпик 55 по твоим рекомендациям. Обнови все сторисы и тикеты и проверь, что нужно изменить в эпике 56 с учетом новых команд.»

## Assumptions

Для первого прохода использовать следующие пары радиуса в метрах и коэффициента K. rescue-shuttle — 3000 и 5, tetrarch — 12000 и 15, mukha — 3000 и 5, shmel — 3000 и 5. Для двух последних временно используется профиль малого корпуса до отдельной балансировки. Экипажный предел G = 2, время нарастания до полного усилия 2 с. Это допущения для разработки с открытой балансировкой.

## Code context

Пути от корня DSS при `3d8df5d06`. Ссылки на задачи обозначают ожидаемую базу после зависимостей. Границы слоя — content-data.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/Data/Ships/ship-classes.json` | `src/DeepSpaceSaga.Client/Data/Ships/ship-classes.json:2–6` | Задать пары радиуса в метрах и коэффициента для четырёх классов по A1 |
| `src/DeepSpaceSaga.Client/Data/Locale/Russian.json` | `src/DeepSpaceSaga.Client/Data/Locale/Russian.json:1` | Добавить ключи Flight.Physics для радиуса, компенсации, предела, пути остановки, единиц, фаз, повторного захода, невозможного радиуса, отсутствия профиля и невозможности поворота из покоя |
| `src/DeepSpaceSaga.Client/Data/Locale/English.json` | `src/DeepSpaceSaga.Client/Data/Locale/English.json:1` | Зеркально добавить ключи EN, проверить имена, плейсхолдеры и отсутствие подстановки заголовка вместо значения |
| `tests/DeepSpaceSaga.Client.Tests/Ep0056Us0001Tk0004Tests.cs` | Новый файл проверок | Проверки ниже для слоя content-data |

## Public API after the change

Схема класса из TK-0003. Поля minTurnRadiusM и inertialCompensation. Пары ключей Flight.Physics.* в RU и EN с одинаковыми местами подстановки.

## Implementation steps

1. `ship-classes.json` — Задать пары радиуса в метрах и коэффициента для четырёх классов по A1. Сохранить hullMax, tacticalManeuver и appearanceId. Проверить отсутствие дублирующихся typeId.
2. `Russian.json` — Добавить ключи Flight.Physics для радиуса, компенсации, предела, пути остановки, единиц, фаз, повторного захода, невозможного радиуса, отсутствия профиля и невозможности поворота из покоя.
3. `English.json` — Зеркально добавить ключи EN, проверить имена, плейсхолдеры и отсутствие подстановки заголовка вместо значения.
4. В `Ep0056Us0001Tk0004Tests.cs` добавить указанные ниже методы [Fact] без параметров. Для каждого отдельный начальный снимок и проверка наблюдаемого результата этого слоя.
5. В пределах перечисленных файлов выполнить проверку D-5. Развести подписи профиля, доступного максимума и лимита игрока. В Ep0056Us0001Tk0004Tests.cs добавить отдельный [Fact] LimitProfileLabels.

## Out of scope

Не изменять другие слои, управление в тактическом бою, экономику и состав команд EP-0055. Не добавлять моделирование здоровья пилота.

## Invariants

Время в секундах движения, координаты карты × 100 дают метры, км/с × 1000 дают м/с. Общий предел a = min(ускорение двигателя, 9,81 × G × K). Сумма квадратов продольной и боковой компонент ≤ a². Для v > 0 кривизна по модулю ≤ min(1/Rmin, ωmax/v), боковая компонента равна v² × кривизна. При v = 0 сохранять курс. Для переходов ограничить изменение каждой компоненты в осях движения величиной a за время нарастания с одновременной проверкой суммарного предела.

Изменять только перечисленные данные и проверку загрузки. Числа в СИ. Не подменять радиус карты тактической манёвренностью. Основания — `DB/Documentation/00-Process/CLAUDE.md:12–25`, `DB/Documentation/01-Requirements/EngineRequirements.md:29–65` и [правила EP-0056](../../Documentation.md#общие-проверки).

## Tests

В `DeepSpaceSaga.Client.Tests.Ep0056Us0001Tk0004Tests` проверить вклад своего слоя в критерии истории. Для соседних слоёв брать детерминированные входные и ожидаемые данные по контракту. Проверки не заменяют итоговую демонстрацию истории.

- **AC-1.** `ClassPairsAreDistinct` — На двух тестовых корпусах с одинаковым двигателем и пределом экипажа отличаются расчётный радиус и тормозной путь согласно их параметрам. Предел класса сохраняется после смены двигателя.
- **AC-2.** `BothLocalesShowUnits` — На одном корпусе увеличить компенсацию вдвое. Доступное ускорение растёт только до предела установленного двигателя. Смена корабля обновляет расчёт и единицы в карточке.
- **AC-3.** `AllMapClassesHaveValidPairs` — Все классы, доступные на карте, имеют проверяемый профиль. Отсутствующее значение в старой записи восстанавливается по классу. Повреждённая конфигурация даёт диагностику без бесконечной тяги.

- **AC-4.** `LimitProfileLabels` — Развести подписи профиля, доступного максимума и лимита игрока.

**Общий сценарий.** При смене корабля процентный потолок пересчитывается от нового Vmax, абсолютное задание сохраняет единицы. До подтверждения показать новое ограничение или причину недоступности.

Будущая проверка из корня DSS. Предел дерева процесса 300000 мс.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0056-us0001-tk0004/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:ArtifactsPath = "$run/build"
$env:UseArtifactsOutput = "true"
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -c Release --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
Get-Content -Raw -LiteralPath 'src/DeepSpaceSaga.Client/Data/Ships/ship-classes.json' | ConvertFrom-Json -ErrorAction Stop | Out-Null
Get-Content -Raw -LiteralPath 'src/DeepSpaceSaga.Client/Data/Locale/Russian.json' | ConvertFrom-Json -ErrorAction Stop | Out-Null
Get-Content -Raw -LiteralPath 'src/DeepSpaceSaga.Client/Data/Locale/English.json' | ConvertFrom-Json -ErrorAction Stop | Out-Null
dotnet format tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Client.Tests/Ep0056Us0001Tk0004Tests.cs --report "$run/format-1"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
$dll = "$run/build/bin/DeepSpaceSaga.Client.Tests/release/DeepSpaceSaga.Client.Tests.dll"
$filter = 'FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0056Us0001Tk0004Tests.ClassPairsAreDistinct|FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0056Us0001Tk0004Tests.BothLocalesShowUnits|FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0056Us0001Tk0004Tests.AllMapClassesHaveValidPairs|FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0056Us0001Tk0004Tests.LimitProfileLabels'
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
