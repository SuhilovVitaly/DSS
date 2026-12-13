---
epic: EP-0051-scenario-debug-points
story: EP-0051-US-0001-point-list
title: "Список точек текущего сценария"
stage: implemented
approval_kind: delegated-planning
dependencies: [EP-0051-US-0006-point-validation, EP-0030-US-0001-global-console, EP-0030-US-0004-console-discovery, EP-0050-US-0001-scenario-scope]
created: 2026-12-12T08:22:40Z
source_request: "Список, номера и отметка фактического положения нужны автору для переходов через DebugConsole."
current_review: complete
revision: 2
---

# Список точек текущего сценария

## Входное техническое задание

Список, номера и отметка фактического положения нужны автору для переходов через DebugConsole. [Решения и состояния](../Documentation.md).

## User story

Сценарист вводит `next list` и видит названия, описания и номера этапов. При обычном продвижении отметка перемещается без команд отладки. В диалоге список доступен для чтения, а для мира без точек есть понятное сообщение.

## Grounding

Опорные участки текущего кода — `src/DeepSpaceSaga.Contracts/IGameSessionConnection.cs:11`, `src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.cs:41`, `src/DeepSpaceSaga.Client/UI/DebugConsole/DebugCommandCatalog.cs:6`, `src/DeepSpaceSaga.Client/GameSessionHandle.cs:14`, `src/DeepSpaceSaga.Client/Program.cs:66`. Идентичность сценария, режим ветки и новые операции задаются планом. Реализация на этой стадии не подтверждена.

## Acceptance criteria

- **AC-01.** До старта, точно на рубеже, между двумя рубежами, в открытом диалоге и после финала положение совпадает с подтверждённой фазой Engine. До первой точки указан номер 1 как следующий, после последней следующего номера нет.
- **AC-02.** В рабочей сборке help и поиск находят next. Команда next list выдаёт номера, названия и описания на выбранном языке, положение и ближайший следующий номер либо причину отсутствия списка.
- **AC-03.** Повторный запрос в диалоге или при смене мира не меняет время, RNG и сохранения. Запоздалый ответ другой сессии не показывает чужой список. В публичной сборке нет регистрации или выполнения команды.

## Completion evidence

- `Ep0051Us0001Tk0001Tests.ImmutableListContract` — Проверить пустую ветку, обязательные поля, неизменяемость коллекции, отмену запроса и неподдерживаемый транспорт.
- `Ep0051Us0001Tk0002Tests.ProgressWithoutMutation` — Воспроизвести обычный прогресс до, на и между рубежами, в диалоге и после финала. Сравнить время, RNG, revision и инвентарь до и после двух чтений на паузе.
- `Ep0051Us0001Tk0003Tests.ListOnlySession` — Сравнить две сессии с разными эпохами, отмену и закрытое соединение. Без разрешения ожидать отказ. Временный профиль без Saves остаётся без записей.
- `Ep0051Us0001Tk0004Tests.ListInConsole` — Проверить help, RU/EN, смену мира при ожидании, отсутствие текущего мира и пустой каталог. В варианте DssPublicDemo=true команда и её подсказка отсутствуют.

## Non-goals

Без выполнения переходов, создания слотов и игровых кнопок.

## Dependencies

- EP-0051-US-0006-point-validation
- EP-0030-US-0001-global-console
- EP-0030-US-0004-console-discovery
- EP-0050-US-0001-scenario-scope

## Invariants

Чтение не двигает мир и не открывает пользовательские данные другого сценария. Повтор команды безопасен.

## Approved ticket map

| Тикет | Результат | Слой | Зависимости | Критерии |
|---|---|---|---|---|
| [EP-0051-US-0001-TK-0001-point-query](EP-0051-US-0001-TK-0001-point-query/EP-0051-US-0001-TK-0001-point-query.md) | Неизменяемый запрос списка и текущего положения | contracts | EP-0051-US-0006-TK-0002-load-points, EP-0030-US-0001-TK-0003-overlay-integration, EP-0030-US-0004-TK-0002-list-units, EP-0050-US-0001-TK-0004-output | AC-01, AC-02, AC-03 |
| [EP-0051-US-0001-TK-0002-point-progress](EP-0051-US-0001-TK-0002-point-progress/EP-0051-US-0001-TK-0002-point-progress.md) | Определение рубежа при обычной игре | engine | EP-0051-US-0001-TK-0001-point-query | AC-01, AC-03 |
| [EP-0051-US-0001-TK-0003-list-transport](EP-0051-US-0001-TK-0003-list-transport/EP-0051-US-0001-TK-0003-list-transport.md) | Доставка списка в локальной сессии | local-client | EP-0051-US-0001-TK-0002-point-progress | AC-01, AC-02, AC-03 |
| [EP-0051-US-0001-TK-0004-console-list](EP-0051-US-0001-TK-0004-console-list/EP-0051-US-0001-TK-0004-console-list.md) | Обнаружение next и вывод списка | client | EP-0051-US-0001-TK-0003-list-transport | AC-02, AC-03 |
| [EP-0051-US-0001-TK-0005-confirmed-choice](EP-0051-US-0001-TK-0005-confirmed-choice/EP-0051-US-0001-TK-0005-confirmed-choice.md) | Проверять курсор после закрытия диалога | engine | EP-0051-US-0001-TK-0004-console-list | AC-01 |
| [EP-0051-US-0001-TK-0006-console-languages](EP-0051-US-0001-TK-0006-console-languages/EP-0051-US-0001-TK-0006-console-languages.md) | Использовать имена языков клиента | client | EP-0051-US-0001-TK-0005-confirmed-choice | AC-02 |

## Decisions and review log

- «первый бой. я не хочу каждый раз его проходить. в сценарии должна быть команда некст для консоли которая доводит сценарий до новой точки. в нашем случае первый некст - все дроны врага уничтожены доступен 1 пленный. Эти точки сценария нужно продумать и хранить в сценарии»
- «бой да диалог нет»

Время записи UTC 2026-12-12T08:43:58Z. Запрос «сделай все что считаешь правильным по результатам своего анализа - я хочу чтобы эпики были готовы к работе». Готовность планирования делегирована. Карта тикетов принята процессом epic-writer без отдельного утверждения человеком. Реализация и приёмка не проводились.

## Gaps and backlog

**A-01.** Список читает один срез состояния без ускорения часов, описывает прогресс с начала текущего мира и не зависит от истории ввода консоли.

**G-01.** Доказательства выполнения появятся при реализации и проверке задачи. Без выполнения переходов, создания слотов и игровых кнопок.

Исправление добавлено после c0df6a5e.

Исправление добавлено после c39fb3bd.

## Проверка истории

AC-01…03. В us1 уточнены две проверки через TK-0005/6. Курсор меняется на последнем выборе. Подписи проверены на обоих языках. Без разрешения адаптер не выдаёт список, чтение сохраняет сериализованный мир. Сквозные фазы и сборка public проверяются в US-0005.

Проверено на `0b9e708801b325fd64809f0c408eff4185134919` в Debug. Игра NOT RUN, оператор. Команды и TRX сохранены в каталогах прогонов.

- us1b-Engine — 58/58, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0051/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Engine.Tests/debug/DeepSpaceSaga.Engine.Tests.dll --filter FullyQualifiedName~Ep0051|FullyQualifiedName~Ep0050|FullyQualifiedName~Ep0049|FullyQualifiedName~Ep0048Us0003|FullyQualifiedName~DemoEp0043 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0051\20261212-01a2697f\us1b-Engine --logger trx;LogFileName=us1b-Engine.trx`.
- us1b-Client — 39/39, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0051/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0051|FullyQualifiedName~Ep0049|FullyQualifiedName~DebugCommandCatalog|FullyQualifiedName~DebugConsoleController|FullyQualifiedName~Ep0048Us0001 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0051\20261212-01a2697f\us1b-Client --logger trx;LogFileName=us1b-Client.trx`.
- us1b-Contracts — 4/4, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0051/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Contracts.Tests/debug/DeepSpaceSaga.Contracts.Tests.dll --filter FullyQualifiedName~Ep0051|FullyQualifiedName~Ep0049|FullyQualifiedName~Ep0050 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0051\20261212-01a2697f\us1b-Contracts --logger trx;LogFileName=us1b-Contracts.trx`.
