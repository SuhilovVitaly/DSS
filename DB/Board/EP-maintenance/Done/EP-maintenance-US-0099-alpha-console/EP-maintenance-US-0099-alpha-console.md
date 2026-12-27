---
epic: EP-maintenance
story: EP-maintenance-US-0099-alpha-console
title: Отладочные команды закрытой альфы
stage: done
dependencies: []
ticket_plan: approved
---
# Отладочные команды закрытой альфы

[Эпик](../../Documentation.md)

## Входное техническое задание

«отладочные команды надо вернуть»

## User story

Как тестировщик Aurora v2 я могу вызвать консоль, использовать боевые команды и перейти к контрольной точке.

## Acceptance criteria

- AC-01. Ctrl+Alt+P открывает консоль в альфе и рабочей сборке. Удержание не переключает её повторно. Команды debug.* и боевые команды проходят через сессию. Публичная Demo закрыта.
- AC-02. help перечисляет next в альфе и рабочей сборке. Правила занятости и диалога сохраняются.
- AC-03. Альфа содержит только точки Aurora v2. Список и переход доступны в сессии, обычный мир изолирован.
- AC-04. Проверка комплекта требует штатный каталог. Лишние отладочные данные запрещены.
- AC-05. В текущих инструкциях различаются альфа и публичная Demo.

## Non-goals

Изменение публичной Demo или доступа к отладочным слотам через обычное меню.

## Dependencies

Действующий профиль EP-0057. В исходной версии SkiaWindow.CanToggleConsole проверяет PublicDemoProfile.Enabled, а AuroraAlpha.targets исключает каталог точек. Запрос меняет эти правила.

## Approved ticket map

| Тикет | Слой | Зависит от | Покрытие |
|---|---|---|---|
| [Открыть консоль и передавать отладочные команды](EP-maintenance-US-0099-alpha-console-TK-0001-console/EP-maintenance-US-0099-alpha-console-TK-0001-console.md) | client | — | AC-01 |
| [Восстановить next в реестре консоли](EP-maintenance-US-0099-alpha-console-TK-0002-next/EP-maintenance-US-0099-alpha-console-TK-0002-next.md) | client | EP-maintenance-US-0099-alpha-console-TK-0001-console | AC-02 |
| [Доставить и загрузить каталог точек Aurora v2](EP-maintenance-US-0099-alpha-console-TK-0003-points/EP-maintenance-US-0099-alpha-console-TK-0003-points.md) | client | EP-maintenance-US-0099-alpha-console-TK-0002-next | AC-03 |
| [Проверять штатный каталог и отказывать при лишних файлах](EP-maintenance-US-0099-alpha-console-TK-0004-package/EP-maintenance-US-0099-alpha-console-TK-0004-package.md) | tooling | EP-maintenance-US-0099-alpha-console-TK-0003-points | AC-04 |
| [Согласовать инструкции к консоли и проверке канала](EP-maintenance-US-0099-alpha-console-TK-0005-guide/EP-maintenance-US-0099-alpha-console-TK-0005-guide.md) | docs | EP-maintenance-US-0099-alpha-console-TK-0004-package | AC-05 |

## Gaps and backlog

Визуальную проверку в окне учитывать отдельно.

## Completion evidence

Восстановлены Ctrl+Alt+P, передача обычных и боевых команд, список и переход к точкам в Aurora v2. При выборе точки используется отдельная отладочная ветка. Входы в песочницу и F12 остаются закрытыми. В публичной Demo консоль по-прежнему недоступна.

Проверка Release из корня DSS. Каталог `D:/DeepSpaceSaga/artifacts/validation/alpha-console/run-1798132311430`. В каждом наборе сохранены build.log, commands.txt, tests.log, tests.err и tests.trx. Применён предел 300000 мс на дерево dotnet test. В format и format-final сохранены вызовы dotnet format --verify-no-changes для изменённых файлов. Формат и git diff --check прошли.

- alpha-confirm 54/54, включая загрузку обычного слота, 11 точек, переход к точке 8, неизменность исходного слота и завершение сюжетного боя запросом AllEnemies.
- demo 4/4. Клавиши, запрет команд и недоступность next.
- package 5/5. Проверка версии, состава пакета, архивов и запрета лишних файлов.
- working-confirm 99/99. В начальном alpha прошли 76 из 98, 22 теста ожидали Demo и Tutorial, которых в альфе нет. Эти тесты проверены в рабочей сборке. В working 98/99, тест последнего дрона ожидал карту при обязательных итогах. В тесте устранено расхождение с обработчиком и соседней проверкой. Повторно подтверждены экран результатов, единственная проводка и отсутствие повторного выхода.

В pub/build.log команда локальной сборки от базы 38a96e291 с текущими правками. Aurora-alpha-console-local.zip проверен по именам, длинам и SHA-256 всех 849 файлов после распаковки. Сверка в archive-check.json. Игра не запускалась, физический ввод и осмотр окна остаются ручными.
