---
epic: EP-maintenance
story: EP-maintenance-US-0065-event-portraits
stage: done
dependencies: [EP-0046, EP-0053, EP-maintenance-US-0064-crew-portraits-11]
---

# Портреты событий и пленных

По поручению пользователя продолжаем перенос на W11 и M11. Три роли сохраняют свою личность. Случайные персонажи получают портрет из отдельного набора своего пола. Проверяем выбор, доступность в поставке и повторную загрузку.

- [EP-maintenance-US-0065-TK-0001-art](EP-maintenance-US-0065-TK-0001-art/EP-maintenance-US-0065-TK-0001-art.md) — Собрать десять новых женских образов, мужской резерв и три знакомых лица. Проверить мастера и архивы.
- [EP-maintenance-US-0065-TK-0002-events](EP-maintenance-US-0065-TK-0002-events/EP-maintenance-US-0065-TK-0002-events.md) — Назначать портреты событий по полу, сохранять личность пленного и совместимость сохранений.
- [EP-maintenance-US-0065-TK-0003-release](EP-maintenance-US-0065-TK-0003-release/EP-maintenance-US-0065-TK-0003-release.md) — Обновить ресурсы ролей, проверить диалоги, карточки и поставку Release.

## Проверки

В [галерее](D:/DeepSpaceSaga/DSS-Images/Characters/Crew11/events/index.html) проверены 135 вариантов, переключение вида и увеличение. Сверены все 90 пар выражений с нейтральными мастерами, прозрачность и область тела совпадают. Из 45 нейтральных фигур 44 получили PASS после сверки кистей. В [отчёте W11](D:/DeepSpaceSaga/DSS-Images/Characters/Crew11/events-W11-report/index.html) у Lucia_Benitez в Aegis остался REVIEW из-за разброса замеров суставов. При осмотре фигуры и общей формы отклонений не видно. Все замеры головы в допуске. [M11](D:/DeepSpaceSaga/DSS-Images/Characters/Crew11/events-M11-report/index.html) прошли 6 из 6.

[Проверка Release](D:/DeepSpaceSaga/artifacts/validation/portraits-11/20261217-144807-release) включает журналы сборки, сверку всех 486 кадров архивов и результаты тестов. [Движок](D:/DeepSpaceSaga/artifacts/validation/portraits-11/20261217-144807-release/tests/events-engine-final.trx) прошёл 46 проверок, [клиент](D:/DeepSpaceSaga/artifacts/validation/portraits-11/20261217-144807-release/tests/events-client.trx) прошёл 18. В клиентских тестах замечание xUnit2031 в Ep0055Us0016Tk0003Tests.cs понижено до предупреждения только на время запуска. Release собран без предупреждений.

По хешам пикселей в отрисованных без окна кадрах проверены [экипаж и пленник M11](D:/DeepSpaceSaga/artifacts/validation/portraits-11/20261217-144807-release/events-frames.log), [пленная W11 и три роли](D:/DeepSpaceSaga/artifacts/validation/portraits-11/20261217-144807-release/role-frames.log). Допрос и прибытие воспроизведены по сценарию. Обе сцены торговцев запущены напрямую через StartDialogue. [Кадры ролей](D:/DeepSpaceSaga/DSS-Images/Characters/Crew11/events/roles.png).

