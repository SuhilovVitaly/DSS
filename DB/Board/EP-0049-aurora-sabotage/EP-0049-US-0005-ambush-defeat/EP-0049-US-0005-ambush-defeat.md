---
epic: EP-0049-aurora-sabotage
story: EP-0049-US-0005-ambush-defeat
title: "Поражение завершает прохождение даже при уцелевшем носителе"
stage: implemented
approval_kind: delegated-planning
dependencies: [EP-0049-US-0001-android-captive, EP-0049-US-0002-navigator-report]
created: 2026-12-12T08:43:25Z
source_request: "Закрыть прежний путь к межстанционной кампании после неудачи в засаде."
current_review: complete
revision: 1
---

# Поражение завершает прохождение даже при уцелевшем носителе

## Входное техническое задание

Закрыть прежний путь к межстанционной кампании после неудачи в засаде. [Решения и основания](../Documentation.md).

## User story

Если победы нет, игрок завершает прохождение и видит возможность загрузить сохранение или начать заново. Это относится и к целому носителю. Допрос, катастрофа и спасательный шаттл не выдаются.

## Acceptance criteria

- **AC-01** Зафиксированный исход без победы при целых и при уничтоженных корпусах приводит к терминальному экрану. Недоступны старый доклад диспетчера, добыча для победителя, движение и спасение.
- **AC-02** Загрузка валидного предбоевого слота или новая игра начинают соответствующую сессию. Ошибка загрузки сохраняет экран. Повтор обработки исхода и перезапуск не дают свободного полёта.

## Completion evidence

Закончить бой без победы с живым носителем и с уничтоженным. Проверить обе кнопки, ошибку загрузки и прежнюю ветку Demo.

- `Ep0049Us0005Tk0001Tests.TerminalLoss` · AC-01, AC-02 · Применить непобеду с целым и разрушенным носителем дважды, проверить отсутствие новых выдач и отказ ускорения. Повторить прежний проход Demo с уцелевшим кораблём.
- `Ep0049Us0005Tk0002Tests.KeepPrebattle` · AC-02 · Запомнить байты checkpoint до боя, закончить непобедой, дождаться очереди и перезапустить. Сравнить исходную запись, загрузить до боя. При отсутствии подходящего слота вернуть отсутствие.
- `Ep0049Us0005Tk0003Tests.LossBranch` · AC-01 · Для обеих локалей выбрать ветку непобеды. Из неё недостижимы допрос, серия кадров и получение шаттла.
- `Ep0049Us0005Tk0004Tests.LossActions` · AC-01, AC-02 · В двух локалях проверить направления клавиатуры и кнопки для обоих исходов, затем ошибку загрузки и успешный старт. Прежний экран гибели в иных мирах сохраняется.

## Non-goals

Изменение правил победы, поражения других сценариев и создание отладочных исходов.

## Invariants

Неуспешная команда входа в бой, закрытие программы и отсутствие завершённого результата не считаются проигрышем. Предбоевой checkpoint сохраняется до новой кампании или загрузки игроком. Прежние сессии Demo и публичная сборка сохраняют свои правила. Повторная доставка команды или загрузка не дублирует последствий.

## Dependencies

- EP-0049-US-0001-android-captive — Пленный андроид выдаёт координаты аванпоста.
- EP-0049-US-0002-navigator-report — Штурман направляет капитана к «Авроре Х».

## Approved ticket map

| ID | Title | Layer | Dependencies | Served criteria |
|---|---|---|---|---|
| [EP-0049-US-0005-TK-0001-terminal-state](EP-0049-US-0005-TK-0001-terminal-state/EP-0049-US-0005-TK-0001-terminal-state.md) | Зафиксировать терминальный исход Aurora | engine | EP-0049-US-0001-TK-0003-captive-view, EP-0049-US-0002-TK-0004-map-goal | AC-01, AC-02 |
| [EP-0049-US-0005-TK-0002-loss-checkpoint](EP-0049-US-0005-TK-0002-loss-checkpoint/EP-0049-US-0005-TK-0002-loss-checkpoint.md) | Оставить предбоевой снимок доступным | local-client | EP-0049-US-0005-TK-0001-terminal-state | AC-02 |
| [EP-0049-US-0005-TK-0003-loss-node](EP-0049-US-0005-TK-0003-loss-node/EP-0049-US-0005-TK-0003-loss-node.md) | Описать завершение сценария | content-data | EP-0049-US-0005-TK-0002-loss-checkpoint | AC-01 |
| [EP-0049-US-0005-TK-0004-loss-screen](EP-0049-US-0005-TK-0004-loss-screen/EP-0049-US-0005-TK-0004-loss-screen.md) | Загрузить слот или начать заново | client | EP-0049-US-0005-TK-0003-loss-node | AC-01, AC-02 |

## Gaps and backlog

A-5 · Неуспешная команда входа в бой, закрытие программы и отсутствие завершённого результата не считаются проигрышем. Предбоевой checkpoint сохраняется до новой кампании или загрузки игроком.

G-5 · Проверки из Completion evidence ожидают реализации. За границами истории остаются следующие темы. Изменение правил победы, поражения других сценариев и создание отладочных исходов.

## Review log

Поручение от владельца, время записи UTC 2026-12-12T08:43:25Z — «сделай все что считаешь правильным по результатам своего анализа - я хочу чтобы эпики были готовы к работе». Готовность плана определена по делегированному поручению. Отдельного согласования карточек, реализации и приёмки не было.

- D-6 · «Закончить прохождение с возможностью загрузки или новой игры.»

## Проверка истории

Проверены оба исхода корпуса, запрет продолжения, идемпотентность подтверждения, байты предбоевой точки, выбор продолжения и соседняя кампания Demo. Для RU/EN проверены действия терминального экрана без окна.

Проверено на `cc404eed553efd18aa0d46fce85f297a5e69a859` в Debug. Игра NOT RUN, оператор. Команды и TRX сохранены в каталогах прогонов.

- us5-Engine — 48/48, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0049/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Engine.Tests/debug/DeepSpaceSaga.Engine.Tests.dll --filter FullyQualifiedName~Ep0049|FullyQualifiedName~Ep0048|FullyQualifiedName~DemoEp0043|FullyQualifiedName~Ep0047|FullyQualifiedName~Ep0050Us0006 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0049\20261212-01a2697f\us5-Engine --logger trx;LogFileName=us5-Engine.trx`.
- us5-Client — 46/46, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0049/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0049|FullyQualifiedName~Ep0048|FullyQualifiedName~DemoEp0043 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0049\20261212-01a2697f\us5-Client --logger trx;LogFileName=us5-Client.trx`.
- us5-Contracts — 3/3, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0049/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Contracts.Tests/debug/DeepSpaceSaga.Contracts.Tests.dll --filter FullyQualifiedName~Ep0049|FullyQualifiedName~Ep0050|FullyQualifiedName~Ep0047 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0049\20261212-01a2697f\us5-Contracts --logger trx;LogFileName=us5-Contracts.trx`.
