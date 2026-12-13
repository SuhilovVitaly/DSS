---
epic: EP-0049-aurora-sabotage
story: EP-0049-US-0007-prologue-run
title: "Сквозное прохождение до зоны «Авроры Х»"
stage: implemented
approval_kind: delegated-planning
dependencies: [EP-0049-US-0005-ambush-defeat, EP-0049-US-0006-rescue-retry, EP-0048-US-0005-profile-regression]
created: 2026-12-12T08:43:25Z
source_request: "Доказать совместную работу этапов без обхода засады отладочными командами."
current_review: complete
revision: 1
---

# Сквозное прохождение до зоны «Авроры Х»

## Входное техническое задание

Доказать совместную работу этапов без обхода засады отладочными командами. [Решения и основания](../Documentation.md).

## User story

Игрок проходит штатным путём от старта до первого приказа шаттлу и может долететь до базы. Выбор андроида и сохранение на любом стабильном этапе дают согласованные результаты. Прежнее демо сохраняет исходное поведение.

## Acceptance criteria

- **AC-01** Без next и kill all пройти рабочую Aurora от вступления до спасения и проверить отказ от второго ареста, паузу и первый приказ. Отдельно проверить капсулу и оба поражения.
- **AC-02** На эталонном курсе при 100× первый вход в радиус 200 км через 1 000 000 мс движения с допуском одного физического шага, остаток 25 кг. После противоположного курса носителя прямой путь достижим без гарантии 40 с. Загрузка и пауза не меняют остаток на том же пути.
- **AC-03** Прежнее Demo в рабочем и публичном профилях сохраняет собственные пять станций, допрос и заправку. В Aurora совпадают карта, журнал и кадры RU/EN, точка повтора переживает перезапуск.

## Completion evidence

Выполнить две независимые проверки штатных соединений и представления. Сохранить наблюдаемые значения на контрольных границах.

- `Ep0049Us0007Tk0001Tests.CampaignPath` · AC-01, AC-02, AC-03 · Старт, победа, арест, допрос, 4 с на 1×, пауза и загрузка, 3 с на 2×, три кадра, передача, повтор, подход. Сопоставить координаты и остаток по обоим курсам. Для Demo проверить старый путь, для поражений — отсутствие перехода.
- `Ep0049Us0007Tk0002Tests.ProfileViews` · AC-01, AC-03 · Сравнить выбор сценариев, число станций, имя и кадры выбранного андроида, одну цель, отсутствие старого маркера заправки и экрана гибели, поведение меню поражения, смену языка и слота. Проверить отдельно сборку публичного профиля по EP-0048.

## Non-goals

Публикация игры, стыковка, сборы, заработок и отладочные команды.

## Invariants

Автоматизированный замер использует физические часы и перевод 25 физических секунд за реальную на 100×. Время реального окна, качество графики и ощущение темпа проверяет владелец отдельно. Прежние сессии Demo и публичная сборка сохраняют свои правила. Повторная доставка команды или загрузка не дублирует последствий.

## Dependencies

- EP-0049-US-0005-ambush-defeat — Поражение завершает прохождение даже при уцелевшем носителе.
- EP-0049-US-0006-rescue-retry — Повтор полёта с точки «После спасения».

- EP-0048-US-0005-profile-regression — проверенная изоляция двух поставок.

## Approved ticket map

| ID | Title | Layer | Dependencies | Served criteria |
|---|---|---|---|---|
| [EP-0049-US-0007-TK-0001-campaign-run](EP-0049-US-0007-TK-0001-campaign-run/EP-0049-US-0007-TK-0001-campaign-run.md) | Штатная сессия от боя до зоны | local-client | EP-0049-US-0005-TK-0004-loss-screen, EP-0049-US-0006-TK-0005-retry-menu, EP-0048-US-0005-TK-0002-matrix | AC-01, AC-02, AC-03 |
| [EP-0049-US-0007-TK-0002-view-run](EP-0049-US-0007-TK-0002-view-run/EP-0049-US-0007-TK-0002-view-run.md) | Проверка экрана и поставки двух профилей | client | EP-0049-US-0007-TK-0001-campaign-run | AC-01, AC-03 |

## Gaps and backlog

A-7 · Автоматизированный замер использует физические часы и перевод 25 физических секунд за реальную на 100×. Время реального окна, качество графики и ощущение темпа проверяет владелец отдельно.

G-7 · Проверки из Completion evidence ожидают реализации. За границами истории остаются следующие темы. Публикация игры, стыковка, сборы, заработок и отладочные команды.

## Review log

Поручение от владельца, время записи UTC 2026-12-12T08:43:25Z — «сделай все что считаешь правильным по результатам своего анализа - я хочу чтобы эпики были готовы к работе». Готовность плана определена по делегированному поручению. Отдельного согласования карточек, реализации и приёмки не было.

- D-4 · «По пройденному пути, включая манёвры. Топлива хватает с запасом на прямой маршрут, при долгом отклонении можно остаться без тяги.»
- D-2 · «Пока только в рабочей сборке. Публичное демо сохранить без изменений.»

## Проверка истории

Кампания проверена через реальные команды Move и Fire для победы и непобеды, без next и kill all. Остальные варианты корпуса и капсулы проверены отдельными управляемыми состояниями. Взяты реальные файлы слотов и два профиля публикации. Клиент проверен по частям без окна. Измерения используют контролируемые часы, не секундомер.

Проверено на `b026fed3b7566cc264af161e6f51f09ae5c39d83` в Debug. Игра NOT RUN, оператор. Команды и TRX сохранены в каталогах прогонов.

- us7-Engine — 51/51, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0049/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Engine.Tests/debug/DeepSpaceSaga.Engine.Tests.dll --filter FullyQualifiedName~Ep0049|FullyQualifiedName~Ep0048|FullyQualifiedName~DemoEp0043|FullyQualifiedName~Ep0047|FullyQualifiedName~Ep0050Us0006 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0049\20261212-01a2697f\us7-Engine --logger trx;LogFileName=us7-Engine.trx`.
- us7-Client — 49/49, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0049/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0049|FullyQualifiedName~Ep0048|FullyQualifiedName~DemoEp0043 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0049\20261212-01a2697f\us7-Client --logger trx;LogFileName=us7-Client.trx`.
- us7-Contracts — 4/4, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0049/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Contracts.Tests/debug/DeepSpaceSaga.Contracts.Tests.dll --filter FullyQualifiedName~Ep0049|FullyQualifiedName~Ep0050|FullyQualifiedName~Ep0047 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0049\20261212-01a2697f\us7-Contracts --logger trx;LogFileName=us7-Contracts.trx`.
- us7-dev-Client — 16/16, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0049/20261212-01a2697f/dev5/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0049Us0007|FullyQualifiedName~Ep0048Us0001|FullyQualifiedName~Ep0048Us0005|FullyQualifiedName~Ep0050Us0004|FullyQualifiedName~Ep0050Us0001Tk0004|FullyQualifiedName~Ep0050Us0003|FullyQualifiedName~Ep0050Us0008 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0049\20261212-01a2697f\us7-dev-Client --logger trx;LogFileName=us7-dev-Client.trx`.
- us7-dev-Performance — 4/4, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0049/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Performance.Tests/debug/DeepSpaceSaga.Performance.Tests.dll --filter FullyQualifiedName~Ep0048Us0005|FullyQualifiedName~Ep0050Us0004|FullyQualifiedName~DemoEp0041Us0003Tk0002Tests --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0049\20261212-01a2697f\us7-dev-Performance --logger trx;LogFileName=us7-dev-Performance.trx`.
- us7-pub-Client — 16/16, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0049/20261212-01a2697f/pub5/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0049Us0007|FullyQualifiedName~Ep0048Us0001|FullyQualifiedName~Ep0048Us0005|FullyQualifiedName~Ep0050Us0004|FullyQualifiedName~Ep0050Us0001Tk0004|FullyQualifiedName~Ep0050Us0003|FullyQualifiedName~Ep0050Us0008 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0049\20261212-01a2697f\us7-pub-Client --logger trx;LogFileName=us7-pub-Client.trx`.
- us7-pub-Performance — 4/4, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0049/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Performance.Tests/debug/DeepSpaceSaga.Performance.Tests.dll --filter FullyQualifiedName~Ep0048Us0005|FullyQualifiedName~Ep0050Us0004|FullyQualifiedName~DemoEp0041Us0003Tk0002Tests --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0049\20261212-01a2697f\us7-pub-Performance --logger trx;LogFileName=us7-pub-Performance.trx`.
