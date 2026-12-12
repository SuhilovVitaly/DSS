---
epic: EP-0049-aurora-sabotage
story: EP-0049-US-0006-rescue-retry
title: "Повтор полёта с точки «После спасения»"
stage: implemented
approval_kind: delegated-planning
dependencies: [EP-0049-US-0004-captain-survives]
created: 2026-12-12T08:43:25Z
source_request: "Позволить повторить путь после исчерпания топлива без нового боя и допроса."
current_review: complete
revision: 1
---

# Повтор полёта с точки «После спасения»

## Входное техническое задание

Позволить повторить путь после исчерпания топлива без нового боя и допроса. [Решения и основания](../Documentation.md).

## User story

Перед первым приказом шаттлу создаётся отдельная точка «После спасения». Игрок может выбрать её из игрового меню во время полёта, в том числе после потери тяги. После подтверждения возвращается тот же момент с исходным запасом и своим капитаном.

## Acceptance criteria

- **AC-01** До первого приказа доступна проверенная запись на паузе с точным состоянием передачи. Ручной слот, быстрое сохранение и обычное «Продолжить» используют прежний механизм. Последующий полёт и повторная загрузка не меняют точку.
- **AC-02** После исчерпания топлива нет автоматического возврата. Явный выбор возвращает тот же мир, прежний курс, время, баланс, 125 кг топлива, 12 пайков и пустые контейнеры. Нет повторной сцены, потерь или наград.
- **AC-03** При сбое записи видны ошибка и повтор без повторной катастрофы. Повреждённый файл и чужая кампания не меняют мир. Отладка не читает и не перезаписывает обычную точку.

## Completion evidence

Сравнить байты трёх категорий файлов, выполнить длинный манёвр, потерю тяги и повтор, затем перезапуск, отказ записи и повреждение точки.

- `Ep0049Us0006Tk0001Tests.RetryContract` · AC-01, AC-02, AC-03 · Соединение без поддержки возвращает Unavailable и явный отказ. Второе соединение проверяется до замены первого, отмена не закрывает действующее.
- `Ep0049Us0006Tk0002Tests.RunMismatch` · AC-01, AC-03 · Загрузить запись другого запуска, другой ветки и запись после расхода топлива. Каждая не подходит в качестве точки. Старый Demo продолжает загружаться обычным путём.
- `Ep0049Us0006Tk0003Tests.RescueRoundtrip` · AC-01, AC-02, AC-03 · Прервать до и после атомарной замены, возобновить операцию и загрузить checkpoint до и после перезапуска. Проверить байты отдельной точки после обычного autosave, чужой run и debug. В штатном корне нет записи отладки.
- `Ep0049Us0006Tk0004Tests.RetryLocale` · AC-02, AC-03 · Сопоставить ключи и переменные, подтвердить наличие понятного предупреждения о возврате и отдельного объяснения потери тяги.
- `Ep0049Us0006Tk0005Tests.RetryChoice` · AC-01, AC-02, AC-03 · Потерять тягу, отменить возврат, затем подтвердить. Проверить экран, полные запасы, прежнюю личность, паузу и отсутствие допроса. Испытать повреждение файла и повтор записи из Failed.

## Non-goals

Кнопки перехода к отладочным точкам, автоматический откат, новая выдача топлива в текущем мире.

## Invariants

Имя campaign-rescue, путь Checkpoints/<campaignRunId>/campaign-rescue.json внутри корня сохранений ветки. Открытие доступно из текущего спасённого мира, в том числе продолженного после перезапуска. EP-0051 маршрутизирует debug в DebugSaves/<scenarioId>/. Запись после спасения остаётся отдельной от штатной автозаписи закрытия сцены. Прежние сессии Demo и публичная сборка сохраняют свои правила. Повторная доставка команды или загрузка не дублирует последствий.

## Dependencies

- EP-0049-US-0004-captain-survives — Капитан остаётся один на шаттле.

## Approved ticket map

| ID | Title | Layer | Dependencies | Served criteria |
|---|---|---|---|---|
| [EP-0049-US-0006-TK-0001-retry-api](EP-0049-US-0006-TK-0001-retry-api/EP-0049-US-0006-TK-0001-retry-api.md) | Контракт безопасного повтора | contracts | EP-0049-US-0004-TK-0004-camera-reset | AC-01, AC-02, AC-03 |
| [EP-0049-US-0006-TK-0002-run-identity](EP-0049-US-0006-TK-0002-run-identity/EP-0049-US-0006-TK-0002-run-identity.md) | Связать точку с конкретным прохождением | engine | EP-0049-US-0006-TK-0001-retry-api | AC-01, AC-03 |
| [EP-0049-US-0006-TK-0003-retry-storage](EP-0049-US-0006-TK-0003-retry-storage/EP-0049-US-0006-TK-0003-retry-storage.md) | Отдельная атомарная запись и чтение | local-client | EP-0049-US-0006-TK-0002-run-identity | AC-01, AC-02, AC-03 |
| [EP-0049-US-0006-TK-0004-retry-labels](EP-0049-US-0006-TK-0004-retry-labels/EP-0049-US-0006-TK-0004-retry-labels.md) | Переводы ручного возврата | content-data | EP-0049-US-0006-TK-0003-retry-storage | AC-02, AC-03 |
| [EP-0049-US-0006-TK-0005-retry-menu](EP-0049-US-0006-TK-0005-retry-menu/EP-0049-US-0006-TK-0005-retry-menu.md) | Повторить полёт из текущей кампании | client | EP-0049-US-0006-TK-0004-retry-labels | AC-01, AC-02, AC-03 |
| [EP-0049-US-0006-TK-0006-rescue-identity](EP-0049-US-0006-TK-0006-rescue-identity/EP-0049-US-0006-TK-0006-rescue-identity.md) | Разделить повторные эвакуации одного прохождения | engine | EP-0049-US-0006-TK-0005-retry-menu | AC-01, AC-03 |

## Gaps and backlog

A-6 · Имя campaign-rescue, путь Checkpoints/<campaignRunId>/campaign-rescue.json внутри корня сохранений ветки. Открытие доступно из текущего спасённого мира, в том числе продолженного после перезапуска. EP-0051 маршрутизирует debug в DebugSaves/<scenarioId>/. Запись после спасения остаётся отдельной от штатной автозаписи закрытия сцены.

G-6 · Проверки из Completion evidence ожидают реализации. За границами истории остаются следующие темы. Кнопки перехода к отладочным точкам, автоматический откат, новая выдача топлива в текущем мире.

## Review log

Поручение от владельца, время записи UTC 2026-12-12T08:43:25Z — «сделай все что считаешь правильным по результатам своего анализа - я хочу чтобы эпики были готовы к работе». Готовность плана определена по делегированному поручению. Отдельного согласования карточек, реализации и приёмки не было.

- D-5 · «При передаче шаттла сохранить отдельную точку «После спасения». По выбору игрока повторить полёт с неё.»

## Проверка истории

Сверены границы обычного подключения, проверки владельца, два места отказа файловой записи, повтор и сохранность предыдущего слота, перезапуск, отмена и подтверждение в UI. Снятие тяги не вызывает автозагрузку.

Проверено на `c5e34754adbc51fca339537057a52457dd9385d3` в Debug. Игра NOT RUN, оператор. Команды и TRX сохранены в каталогах прогонов.

- us6-Engine — 50/50, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0049/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Engine.Tests/debug/DeepSpaceSaga.Engine.Tests.dll --filter FullyQualifiedName~Ep0049|FullyQualifiedName~Ep0048|FullyQualifiedName~DemoEp0043|FullyQualifiedName~Ep0047|FullyQualifiedName~Ep0050Us0006 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0049\20261212-01a2697f\us6-Engine --logger trx;LogFileName=us6-Engine.trx`.
- us6-Client — 48/48, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0049/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0049|FullyQualifiedName~Ep0048|FullyQualifiedName~DemoEp0043 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0049\20261212-01a2697f\us6-Client --logger trx;LogFileName=us6-Client.trx`.
- us6-Contracts — 4/4, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0049/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Contracts.Tests/debug/DeepSpaceSaga.Contracts.Tests.dll --filter FullyQualifiedName~Ep0049|FullyQualifiedName~Ep0050|FullyQualifiedName~Ep0047 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0049\20261212-01a2697f\us6-Contracts --logger trx;LogFileName=us6-Contracts.trx`.

Исправление добавлено после 28e1790a.

## Проверка истории

Повтор после ревью. Восстановление из предшествующего слота с повторной эвакуацией создаёт собственную точку. Перестановка файлов между развилками даёт отказ. Ввод при сбое блокируется на карте и в соединении.

Проверено на `78b1207624697aa696030663eac2dc25225433dc` в Debug. Игра NOT RUN, оператор. Команды и TRX сохранены в каталогах прогонов.

- us6b-Engine — 51/51, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0049/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Engine.Tests/debug/DeepSpaceSaga.Engine.Tests.dll --filter FullyQualifiedName~Ep0049|FullyQualifiedName~Ep0048|FullyQualifiedName~DemoEp0043|FullyQualifiedName~Ep0047|FullyQualifiedName~Ep0050Us0006 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0049\20261212-01a2697f\us6b-Engine --logger trx;LogFileName=us6b-Engine.trx`.
- us6b-Client — 49/49, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0049/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0049|FullyQualifiedName~Ep0048|FullyQualifiedName~DemoEp0043 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0049\20261212-01a2697f\us6b-Client --logger trx;LogFileName=us6b-Client.trx`.
- us6b-Contracts — 4/4, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0049/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Contracts.Tests/debug/DeepSpaceSaga.Contracts.Tests.dll --filter FullyQualifiedName~Ep0049|FullyQualifiedName~Ep0050|FullyQualifiedName~Ep0047 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0049\20261212-01a2697f\us6b-Contracts --logger trx;LogFileName=us6b-Contracts.trx`.
