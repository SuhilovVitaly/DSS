---
epic: EP-0053-aurora-chapter-one
story: EP-0053-US-0020-balance
ticket: EP-0053-US-0020-TK-0004-provisions
title: "Дать игроку пополнить запасы перед следующим рейсом"
stage: implemented
approval_kind: workflow
layer: client
depends_on: [EP-0053-US-0020-TK-0002-tune]
files_touched: 7
serves: [AC-4]
created: 2026-12-14T10:51:03Z
revision: 1
---

# Дать игроку пополнить запасы перед следующим рейсом

## Why

[Прохождение на доходы от 5–8 заданий](../EP-0053-US-0020-balance.md). Игрок без начального капитала оплачивает перелёты, замену шаттла и сканер. Он достигает маяка через обычные заказы без обязательного боя и скрытой выдачи денег.

## Decisions

D5 · «Думаю сам полет на максимальной скорости должен занять 30-40 секунд и пройти без проишествий.»

D7 · «задания должны быть общие, зависят от обвеса корабля.»

D8 · «Добавим интеракции - к игроку будут переодически приходить люди на "Авроре" с предложением куить шаттл»

D10 · «Установка сканера и путешествия до маяка республиканского корабля»

## Assumptions

G1. Диапазон — ориентир для нормального прохождения. Номер задания не служит условием разблокировки. См. [договорённости по реализации](../../Documentation.md#условия-реализации).

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/Screens/Station/AuroraShopScreen.cs` | Вводится в US-0014-TK-0004 | Дать игроку пополнить запасы перед следующим рейсом |
| `src/DeepSpaceSaga.Client/UI/Screens/Station/StationScreen.cs` | `src/DeepSpaceSaga.Client/UI/Screens/Station/StationScreen.cs:33` · public sealed class StationScreen : IScreen | Дать игроку пополнить запасы перед следующим рейсом |
| `src/DeepSpaceSaga.Client/GameSessionHandle.DemoCampaign.cs` | `src/DeepSpaceSaga.Client/GameSessionHandle.DemoCampaign.cs:6` · public sealed partial class GameSessionHandle | Дать игроку пополнить запасы перед следующим рейсом |
| `src/DeepSpaceSaga.Client/UI/Screens/Contracts/ContractsScreen.cs` | `src/DeepSpaceSaga.Client/UI/Screens/Contracts/ContractsScreen.cs:25` · public sealed class ContractsScreen : IScreen | Дать игроку пополнить запасы перед следующим рейсом |
| `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Locale/Russian.json` | Существующий файл | Подписать стоимость пополнения, прогноз и риск в двух языках. |
| `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Locale/English.json` | Существующий файл | Подписать стоимость пополнения, прогноз и риск в двух языках. |
| `tests/DeepSpaceSaga.Client.Tests/Aurora/Ep0053Us0020Tk0004Tests.cs` | Новый файл по плану | Проверить AC-4 через ProvisionsAcceptance |

## Public API after the change

Без изменения внешнего API.

## Implementation steps

1. Показать текущий запас, стоимость, расчёт туда и обратно и риск дефицита по готовой оценке Engine. Не вычислять дальность по прямой в интерфейсе.
2. Отправлять выбранное количество с актуальной котировкой. Дождаться подтверждения и обновить баланс, бак и человеко-дни. Проверить повтор клика, истёкшую цену, пустой склад, полный бак и покупку после первого договора.

## Out of scope

G1. Диапазон — ориентир для нормального прохождения. Номер задания не служит условием разблокировки. Границы записи определяет таблица Code context.

## Invariants

Миром владеет Engine, UI читает подтверждённое состояние. Сбой и повтор не дублируют событие, новый пакет проверяется до подмены сессии. См. DB/Documentation/01-Requirements/EngineRequirements.md:13, :44, :156.

## Tests

**AC-4** У причала игрок видит доступный объём, цену и остаток после покупки топлива и еды. Отказ сохраняет запасы. При нуле средств виден доступный первый рейс.

Проект `tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj`. Добавить одиночный тест `ProvisionsAcceptance` для AC-4. Выполнить после истории в [подготовленном окружении с лимитом 300000 мс](../../Documentation.md#проверки-при-исполнении).

~~~powershell
Invoke-AuroraCheck tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj DeepSpaceSaga.Client.Tests.Ep0053Us0020Tk0004Tests.ProvisionsAcceptance 'src/DeepSpaceSaga.Client/UI/Screens/Station/AuroraShopScreen.cs','src/DeepSpaceSaga.Client/UI/Screens/Station/StationScreen.cs','src/DeepSpaceSaga.Client/GameSessionHandle.DemoCampaign.cs','src/DeepSpaceSaga.Client/UI/Screens/Contracts/ContractsScreen.cs','tests/DeepSpaceSaga.Client.Tests/Aurora/Ep0053Us0020Tk0004Tests.cs'
~~~

## Definition of Done

- Выполнены все шаги в пределах Code context и соблюдены инварианты.
- Подтверждён AC-4. У причала игрок видит доступный объём, цену и остаток после покупки топлива и еды. Отказ сохраняет запасы. При нуле средств виден доступный первый рейс.
- Проверки функциональности, сборки и формата выполнены на версии истории. Отдельно указать исходные сбои и проверки оператора.
- Фактический результат и оставшиеся ограничения записаны в Board.

## Self-containment check

Условия и контрольные значения — [в эпике](../../Documentation.md#условия-реализации). Порядок указан в [карте истории](../EP-0053-US-0020-balance.md#approved-ticket-map). Результат проверяется по AC-4.

## Уточнение перед реализацией

Подписать стоимость пополнения, прогноз и риск в двух языках.

## Исполнение

Строка заказа показывает оценку полного рейса, чистый доход и риски. Магазин рассчитывает максимум целых единиц и сумму после подтверждения.

Сборка Debug прошла. Формат C# проверен. Проверка истории US-0020 пройдена на 7b3362933ea1ec9a69ffea428ed8142b5b018ca4. Игра не запускалась.
