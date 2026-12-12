# EP-0049 · Исполнение

Общая ветка `origin/feature/ep-0050-scenario-content`, https://github.com/SuhilovVitaly/DSS. База этого этапа `ad5ace9fe3f740dc8fc869f568bf3143e7892fc0`. Основание серии `9a5fba890eb295eb9673fb8f47b2a6861edab8f9`. Приоритет имеет заданная оператором последовательность 50 → 47 → 48 → 49 → 51. Статусы планирования и исторические оценки в исходных карточках датированы их созданием. Результаты исполнения указаны ниже. Виза открыта.

Этап 4 после структуры пакетов, шаттла и статического мира. Зависимости EP-0050/47/48 опубликованы в общей истории. В работе только сценарий Aurora и его переходы, изоляция старой кампании и восстановления. Порядок US-0001…0008.

Осмотр оператором после автоматических проверок. Пройти победу и поражение, проверить три сцены, паузу, экипаж и выбор повтора. Проверить обе локали и исходный Demo.

Для каждой функциональной истории запускаются указанные проверки и связанные регрессии в Debug из корня DSS. Выборки повторяются для интеграции. Лимит 300000 мс с остановкой дерева. В `D:/DeepSpaceSaga/artifacts/validation/ep-0049/20261212-01a2697f/<имя>` сохраняются command.txt и <имя>.trx. Для документов проверяются ссылки, контракты и публикации. Игра NOT RUN, оператор.

## Покрытие

| История | Критерии | Изменение | Проверка и ожидаемый результат |
|---|---|---|---|
| EP-0049-US-0001 | AC-01, AC-02 | [EP-0049-US-0001-TK-0001-one-captive](EP-0049-US-0001-android-captive/EP-0049-US-0001-TK-0001-one-captive/EP-0049-US-0001-TK-0001-one-captive.md) | План для `DeepSpaceSaga.Engine.Tests` из корня DSS. Новый тест `Ep0049Us0001Tk0001Tests.OneOfTwo` — А и Б доступны. Принять Б, повторить тот же CommandId, новым ID запросить А. Первый результат воспроизведён, А отклонён. Ноль подходящих пилотов даёт ровно одну капсулу. Проверить два ареста в прежнем мире по штатной вместимости. |
| EP-0049-US-0001 | AC-01, AC-03 | [EP-0049-US-0001-TK-0002-interrogation](EP-0049-US-0001-android-captive/EP-0049-US-0001-TK-0002-interrogation/EP-0049-US-0001-TK-0002-interrogation.md) | План для `DeepSpaceSaga.Client.Tests` из корня DSS. Новый тест `Ep0049Us0001Tk0002Tests.InterrogationContent` — Открыть каталог Aurora из рабочей поставки. Проверить достижимость reveal-outpost, обе локали и отсутствие обращения к соседнему сценарию. |
| EP-0049-US-0001 | AC-01, AC-02, AC-03 | [EP-0049-US-0001-TK-0003-captive-view](EP-0049-US-0001-android-captive/EP-0049-US-0001-TK-0003-captive-view/EP-0049-US-0001-TK-0003-captive-view.md) | План для `DeepSpaceSaga.Client.Tests` из корня DSS. Новый тест `Ep0049Us0001Tk0003Tests.SameCaptive` — Второй пилот выбран вместо первого. Сопоставить показанные имя и asset в обоих окнах до и после загрузки на двух языках, а также случай капсулы. Прежний сценарий сохраняет свои подписи. |
| EP-0049-US-0002 | AC-02, AC-03 | [EP-0049-US-0002-TK-0001-opening-view](EP-0049-US-0002-navigator-report/EP-0049-US-0002-TK-0001-opening-view/EP-0049-US-0002-TK-0001-opening-view.md) | План для `DeepSpaceSaga.Contracts.Tests` из корня DSS. Новый тест `Ep0049Us0002Tk0001Tests.OpeningRoundtrip` — Прочитать старый JSON без Aurora и сериализовать report и course. Проверить null для скрытых полей и сохранность прежних числовых кодов. |
| EP-0049-US-0002 | AC-01, AC-02, AC-03 | [EP-0049-US-0002-TK-0002-report-state](EP-0049-US-0002-navigator-report/EP-0049-US-0002-TK-0002-report-state/EP-0049-US-0002-TK-0002-report-state.md) | План для `DeepSpaceSaga.Engine.Tests` из корня DSS. Новый тест `Ep0049Us0002Tk0002Tests.ReportWithoutRefuel` — С пустым запасом станции завершить допрос, повторить последнюю команду, закрыть реплику и загрузить оба состояния. Проекция course одна, бак неизменен, время остановлено. У Demo сохраняется прежняя ошибка. |
| EP-0049-US-0002 | AC-01, AC-02 | [EP-0049-US-0002-TK-0003-report-text](EP-0049-US-0002-navigator-report/EP-0049-US-0002-TK-0003-report-text/EP-0049-US-0002-TK-0003-report-text.md) | План для `DeepSpaceSaga.Client.Tests` из корня DSS. Новый тест `Ep0049Us0002Tk0003Tests.ReportLocale` — В обоих каталогах открыть узел через reveal-outpost, проверить имя и должность, одну кнопку и переход к course. Неверный stationId отвергается до публикации. |
| EP-0049-US-0002 | AC-01, AC-02, AC-03 | [EP-0049-US-0002-TK-0004-map-goal](EP-0049-US-0002-navigator-report/EP-0049-US-0002-TK-0004-map-goal/EP-0049-US-0002-TK-0004-map-goal.md) | План для `DeepSpaceSaga.Client.Tests` из корня DSS. Новый тест `Ep0049Us0002Tk0004Tests.PausedMap` — Сверить экран доклада и карту вне/внутри границ видимости станции, журнал после загрузки, переключение на Demo. В обеих локалях нет прежней заправки в Aurora. |
| EP-0049-US-0003 | AC-01, AC-02 | [EP-0049-US-0003-TK-0001-motion-cut](EP-0049-US-0003-sabotage-scene/EP-0049-US-0003-TK-0001-motion-cut/EP-0049-US-0003-TK-0001-motion-cut.md) | План для `DeepSpaceSaga.Engine.Tests` из корня DSS. Новый тест `Ep0049Us0003Tk0001Tests.MotionBoundary` — Пройти 4 с на 1×, остановку без движения, загрузку и 3 с на 2×. Отдельно проверить 100× и перескок с 2499 на 3000 мс. Сравнить обе шкалы, позу и одиночное событие с разбитым шагом. |
| EP-0049-US-0003 | AC-02, AC-03 | [EP-0049-US-0003-TK-0002-scene-state](EP-0049-US-0003-sabotage-scene/EP-0049-US-0003-TK-0002-scene-state/EP-0049-US-0003-TK-0002-scene-state.md) | План для `DeepSpaceSaga.Engine.Tests` из корня DSS. Новый тест `Ep0049Us0003Tk0002Tests.RestoreFrame` — Открыть каждый узел, повторить доставку выбора и загрузить. На повторной доставке ревизия не растёт, кадр не перепрыгивает, ускорение и бой недоступны. Подменённый пленник отвергается. |
| EP-0049-US-0003 | AC-03 | [EP-0049-US-0003-TK-0003-scene-frames](EP-0049-US-0003-sabotage-scene/EP-0049-US-0003-TK-0003-scene-frames/EP-0049-US-0003-TK-0003-scene-frames.md) | План для `DeepSpaceSaga.Client.Tests` из корня DSS. Новый тест `Ep0049Us0003Tk0003Tests.SceneBundle` — По манифесту прочитать лист и JSON вне исходных папок. Проверить геометрию, различные изображения, ручной порядок трёх узлов. Визуальную проверку делает владелец отдельно. |
| EP-0049-US-0003 | AC-01, AC-02, AC-03 | [EP-0049-US-0003-TK-0004-scene-script](EP-0049-US-0003-sabotage-scene/EP-0049-US-0003-TK-0004-scene-script/EP-0049-US-0003-TK-0004-scene-script.md) | План для `DeepSpaceSaga.Client.Tests` из корня DSS. Новый тест `Ep0049Us0003Tk0004Tests.SceneGraph` — Из course в обеих локалях выполнить motionReached и пролистать до escape. Недопустимы потеря участника, отсутствие ресурса, автоматический пропуск и возврат к докладу. |
| EP-0049-US-0003 | AC-02, AC-03 | [EP-0049-US-0003-TK-0005-scene-view](EP-0049-US-0003-sabotage-scene/EP-0049-US-0003-TK-0005-scene-view/EP-0049-US-0003-TK-0005-scene-view.md) | План для `DeepSpaceSaga.Client.Tests` из корня DSS. Новый тест `Ep0049Us0003Tk0005Tests.FrameIdentity` — В headless-отрисовке сравнить двух разных пленных и капсулу. Текст читается при 1280×720 и 1920×1080, последний кадр не меняется от времени. Два нажатия до receipt дают один запрос. |
| EP-0049-US-0004 | AC-01, AC-02 | [EP-0049-US-0004-TK-0001-swap-ship](EP-0049-US-0004-captain-survives/EP-0049-US-0004-TK-0001-swap-ship/EP-0049-US-0004-TK-0001-swap-ship.md) | План для `DeepSpaceSaga.Engine.Tests` из корня DSS. Новый тест `Ep0049Us0004Tk0001Tests.AtomicSwap` — Потерять одного пилота до спасения и перенести только живого капитана. Сверить уникальные потери, состав судна, журнал, ноль токенов. Сбой построения сохраняет escape, повтор не удваивает потери. |
| EP-0049-US-0004 | AC-01, AC-02, AC-03 | [EP-0049-US-0004-TK-0002-rescue-load](EP-0049-US-0004-captain-survives/EP-0049-US-0004-TK-0002-rescue-load/EP-0049-US-0004-TK-0002-rescue-load.md) | План для `DeepSpaceSaga.Engine.Tests` из корня DSS. Новый тест `Ep0049Us0004Tk0002Tests.LoadAfterTransfer` — Загрузить на первом и последнем кадре, сразу после передачи и в полёте с расходом. Повтор команды не перезаполняет бак. Несовместимый объект, второй капитан или незакрытая добыча отклоняются до замены. |
| EP-0049-US-0004 | AC-01, AC-03 | [EP-0049-US-0004-TK-0003-rescue-node](EP-0049-US-0004-captain-survives/EP-0049-US-0004-TK-0003-rescue-node/EP-0049-US-0004-TK-0003-rescue-node.md) | План для `DeepSpaceSaga.Client.Tests` из корня DSS. Новый тест `Ep0049Us0004Tk0003Tests.OneExit` — Валидировать один выход после escape в rescued. Повторное событие не создаёт новый узел, из поражения переход отсутствует. |
| EP-0049-US-0004 | AC-01, AC-02, AC-03 | [EP-0049-US-0004-TK-0004-camera-reset](EP-0049-US-0004-captain-survives/EP-0049-US-0004-TK-0004-camera-reset/EP-0049-US-0004-TK-0004-camera-reset.md) | План для `DeepSpaceSaga.Client.Tests` из корня DSS. Новый тест `Ep0049Us0004Tk0004Tests.FirstOrder` — Применить поздний снимок носителя после смены ID. На карте сохраняется шаттл, пауза, доступен первый приказ к базе. Смена курса и загрузка не вызывают повторного перехода. |
| EP-0049-US-0005 | AC-01, AC-02 | [EP-0049-US-0005-TK-0001-terminal-state](EP-0049-US-0005-ambush-defeat/EP-0049-US-0005-TK-0001-terminal-state/EP-0049-US-0005-TK-0001-terminal-state.md) | План для `DeepSpaceSaga.Engine.Tests` из корня DSS. Новый тест `Ep0049Us0005Tk0001Tests.TerminalLoss` — Применить непобеду с целым и разрушенным носителем дважды, проверить отсутствие новых выдач и отказ ускорения. Повторить прежний проход Demo с уцелевшим кораблём. |
| EP-0049-US-0005 | AC-02 | [EP-0049-US-0005-TK-0002-loss-checkpoint](EP-0049-US-0005-ambush-defeat/EP-0049-US-0005-TK-0002-loss-checkpoint/EP-0049-US-0005-TK-0002-loss-checkpoint.md) | План для `DeepSpaceSaga.Engine.Tests` из корня DSS. Новый тест `Ep0049Us0005Tk0002Tests.KeepPrebattle` — Запомнить байты checkpoint до боя, закончить непобедой, дождаться очереди и перезапустить. Сравнить исходную запись, загрузить до боя. При отсутствии подходящего слота вернуть отсутствие. |
| EP-0049-US-0005 | AC-01 | [EP-0049-US-0005-TK-0003-loss-node](EP-0049-US-0005-ambush-defeat/EP-0049-US-0005-TK-0003-loss-node/EP-0049-US-0005-TK-0003-loss-node.md) | План для `DeepSpaceSaga.Client.Tests` из корня DSS. Новый тест `Ep0049Us0005Tk0003Tests.LossBranch` — Для обеих локалей выбрать ветку непобеды. Из неё недостижимы допрос, серия кадров и получение шаттла. |
| EP-0049-US-0005 | AC-01, AC-02 | [EP-0049-US-0005-TK-0004-loss-screen](EP-0049-US-0005-ambush-defeat/EP-0049-US-0005-TK-0004-loss-screen/EP-0049-US-0005-TK-0004-loss-screen.md) | План для `DeepSpaceSaga.Client.Tests` из корня DSS. Новый тест `Ep0049Us0005Tk0004Tests.LossActions` — В двух локалях проверить направления клавиатуры и кнопки для обоих исходов, затем ошибку загрузки и успешный старт. Прежний экран гибели в иных мирах сохраняется. |
| EP-0049-US-0006 | AC-01, AC-02, AC-03 | [EP-0049-US-0006-TK-0001-retry-api](EP-0049-US-0006-rescue-retry/EP-0049-US-0006-TK-0001-retry-api/EP-0049-US-0006-TK-0001-retry-api.md) | План для `DeepSpaceSaga.Contracts.Tests` из корня DSS. Новый тест `Ep0049Us0006Tk0001Tests.RetryContract` — Соединение без поддержки возвращает Unavailable и явный отказ. Второе соединение проверяется до замены первого, отмена не закрывает действующее. |
| EP-0049-US-0006 | AC-01, AC-03 | [EP-0049-US-0006-TK-0002-run-identity](EP-0049-US-0006-rescue-retry/EP-0049-US-0006-TK-0002-run-identity/EP-0049-US-0006-TK-0002-run-identity.md) | План для `DeepSpaceSaga.Engine.Tests` из корня DSS. Новый тест `Ep0049Us0006Tk0002Tests.RunMismatch` — Загрузить запись другого запуска, другой ветки и запись после расхода топлива. Каждая не подходит в качестве точки. Старый Demo продолжает загружаться обычным путём. |
| EP-0049-US-0006 | AC-01, AC-02, AC-03 | [EP-0049-US-0006-TK-0003-retry-storage](EP-0049-US-0006-rescue-retry/EP-0049-US-0006-TK-0003-retry-storage/EP-0049-US-0006-TK-0003-retry-storage.md) | План для `DeepSpaceSaga.Engine.Tests` из корня DSS. Новый тест `Ep0049Us0006Tk0003Tests.RescueRoundtrip` — Прервать до и после атомарной замены, возобновить операцию и загрузить checkpoint до и после перезапуска. Проверить байты отдельной точки после обычного autosave, чужой run и debug. В штатном корне нет записи отладки. |
| EP-0049-US-0006 | AC-02, AC-03 | [EP-0049-US-0006-TK-0004-retry-labels](EP-0049-US-0006-rescue-retry/EP-0049-US-0006-TK-0004-retry-labels/EP-0049-US-0006-TK-0004-retry-labels.md) | План для `DeepSpaceSaga.Client.Tests` из корня DSS. Новый тест `Ep0049Us0006Tk0004Tests.RetryLocale` — Сопоставить ключи и переменные, подтвердить наличие понятного предупреждения о возврате и отдельного объяснения потери тяги. |
| EP-0049-US-0006 | AC-01, AC-02, AC-03 | [EP-0049-US-0006-TK-0005-retry-menu](EP-0049-US-0006-rescue-retry/EP-0049-US-0006-TK-0005-retry-menu/EP-0049-US-0006-TK-0005-retry-menu.md) | План для `DeepSpaceSaga.Client.Tests` из корня DSS. Новый тест `Ep0049Us0006Tk0005Tests.RetryChoice` — Потерять тягу, отменить возврат, затем подтвердить. Проверить экран, полные запасы, прежнюю личность, паузу и отсутствие допроса. Испытать повреждение файла и повтор записи из Failed. |
| EP-0049-US-0007 | AC-01, AC-02, AC-03 | [EP-0049-US-0007-TK-0001-campaign-run](EP-0049-US-0007-prologue-run/EP-0049-US-0007-TK-0001-campaign-run/EP-0049-US-0007-TK-0001-campaign-run.md) | План для `DeepSpaceSaga.Engine.Tests` из корня DSS. Новый тест `Ep0049Us0007Tk0001Tests.CampaignPath` — Старт, победа, арест, допрос, 4 с на 1×, пауза и загрузка, 3 с на 2×, три кадра, передача, повтор, подход. Сопоставить координаты и остаток по обоим курсам. Для Demo проверить старый путь, для поражений — отсутствие перехода. |
| EP-0049-US-0007 | AC-01, AC-03 | [EP-0049-US-0007-TK-0002-view-run](EP-0049-US-0007-prologue-run/EP-0049-US-0007-TK-0002-view-run/EP-0049-US-0007-TK-0002-view-run.md) | План для `DeepSpaceSaga.Client.Tests` из корня DSS. Новый тест `Ep0049Us0007Tk0002Tests.ProfileViews` — Сравнить выбор сценариев, число станций, имя и кадры выбранного андроида, одну цель, отсутствие старого маркера заправки и экрана гибели, поведение меню поражения, смену языка и слота. Проверить отдельно сборку публичного профиля по EP-0048. |
| EP-0049-US-0008 | AC-01, AC-02 | [EP-0049-US-0008-TK-0001-contracts](EP-0049-US-0008-documentation/EP-0049-US-0008-TK-0001-contracts/EP-0049-US-0008-TK-0001-contracts.md) | ImpactReview — сверить команды, поля, единицы и ограничения с реализованными результатами функциональных историй и их проверками. Для каждого найденного документа есть изменение или проверенное объяснение его отсутствия. |
| EP-0049-US-0008 | AC-02, AC-03 | [EP-0049-US-0008-TK-0002-board](EP-0049-US-0008-documentation/EP-0049-US-0008-TK-0002-board/EP-0049-US-0008-TK-0002-board.md) | BoardTrace — открыть все ссылки, разрешить US/TK и проверить отсутствие циклов. Сверить количество карточек с файлами и соответствие публикаций истории Git. В отчёте разделены проверки кода, окна и приёмка владельцем. |
| EP-0049-US-0003 | AC-01 | [EP-0049-US-0003-TK-0006-clock-rate](EP-0049-US-0003-sabotage-scene/EP-0049-US-0003-TK-0006-clock-rate/EP-0049-US-0003-TK-0006-clock-rate.md) | Ep0049Us0003Tk0001Tests.MotionBoundary |
| EP-0049-US-0004 | AC-02 | [EP-0049-US-0004-TK-0005-map-order](EP-0049-US-0004-captain-survives/EP-0049-US-0004-TK-0005-map-order/EP-0049-US-0004-TK-0005-map-order.md) | Ep0049Us0004Tk0004Tests.FirstOrder |
| EP-0049-US-0006 | AC-01, AC-03 | [EP-0049-US-0006-TK-0006-rescue-identity](EP-0049-US-0006-rescue-retry/EP-0049-US-0006-TK-0006-rescue-identity/EP-0049-US-0006-TK-0006-rescue-identity.md) | Ep0049Us0006Tk0003Tests.RescueRoundtrip |
| EP-0049-US-0003 | AC-01, AC-02 | [EP-0049-US-0003-TK-0007-motion-quarter](EP-0049-US-0003-sabotage-scene/EP-0049-US-0003-TK-0007-motion-quarter/EP-0049-US-0003-TK-0007-motion-quarter.md) | Ep0049Us0003Tk0001Tests.MotionBoundary |
| EP-0049-US-0003 | AC-02, AC-03 | [EP-0049-US-0003-TK-0008-modal-save](EP-0049-US-0003-sabotage-scene/EP-0049-US-0003-TK-0008-modal-save/EP-0049-US-0003-TK-0008-modal-save.md) | Ep0049Us0003Tk0002Tests.RestoreFrame |
| EP-0049-US-0003 | AC-01 | [EP-0049-US-0003-TK-0009-course-speeds](EP-0049-US-0003-sabotage-scene/EP-0049-US-0003-TK-0009-course-speeds/EP-0049-US-0003-TK-0009-course-speeds.md) | Ep0049Us0003Tk0005Tests.FrameIdentity |
| EP-0049-US-0008 | AC-01, AC-02, AC-03 | [EP-0049-US-0008-TK-0003-review-sync](EP-0049-US-0008-documentation/EP-0049-US-0008-TK-0003-review-sync/EP-0049-US-0008-TK-0003-review-sync.md) | ImpactReview, BoardTrace |

## Публикации

### EP-0049-US-0001

AC-01…03. Прошли выбор второго кандидата, подтверждение и повтор, запрет следующего ареста, капсула, соответствие личности в диалоге и после загрузки, подписи RU/EN. Регрессия Demo оставляет прежние правила. Внешнее сходство оценивает оператор.

Проверено на `d366e33dd79fa3c83da8683014e640ac8c1eaf34` в Debug. Игра NOT RUN, оператор. Команды и TRX сохранены в каталогах прогонов.

- us1-Engine — 41/41, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0049/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Engine.Tests/debug/DeepSpaceSaga.Engine.Tests.dll --filter FullyQualifiedName~Ep0049|FullyQualifiedName~Ep0048|FullyQualifiedName~DemoEp0043|FullyQualifiedName~Ep0047|FullyQualifiedName~Ep0050Us0006 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0049\20261212-01a2697f\us1-Engine --logger trx;LogFileName=us1-Engine.trx`.
- us1-Client — 37/37, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0049/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0049|FullyQualifiedName~Ep0048|FullyQualifiedName~DemoEp0043 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0049\20261212-01a2697f\us1-Client --logger trx;LogFileName=us1-Client.trx`.

### EP-0049-US-0002

AC-01…03. Владелец проверяет станцию и назначение штурмана. Доклад и курс переживают загрузку, при пустом рынке и балансе бак не изменён. Подтверждены подписи RU/EN и совместимость Demo.

Проверено на `41976aad0539d592f9399614ca2bab48823628c7` в Debug. Игра NOT RUN, оператор. Команды и TRX сохранены в каталогах прогонов.

- us2-Engine — 42/42, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0049/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Engine.Tests/debug/DeepSpaceSaga.Engine.Tests.dll --filter FullyQualifiedName~Ep0049|FullyQualifiedName~Ep0048|FullyQualifiedName~DemoEp0043|FullyQualifiedName~Ep0047|FullyQualifiedName~Ep0050Us0006 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0049\20261212-01a2697f\us2-Engine --logger trx;LogFileName=us2-Engine.trx`.
- us2-Client — 39/39, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0049/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0049|FullyQualifiedName~Ep0048|FullyQualifiedName~DemoEp0043 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0049\20261212-01a2697f\us2-Client --logger trx;LogFileName=us2-Client.trx`.
- us2-Contracts — 3/3, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0049/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Contracts.Tests/debug/DeepSpaceSaga.Contracts.Tests.dll --filter FullyQualifiedName~Ep0049|FullyQualifiedName~Ep0050|FullyQualifiedName~Ep0047 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0049\20261212-01a2697f\us2-Contracts --logger trx;LogFileName=us2-Contracts.trx`.

### EP-0049-US-0003

Проверены часы на трёх скоростях, пауза, перескок порога и загрузка каждого узла. Первый прогон выявил неверный множитель в тесте, TK-0006 исправил его. Два портрета и три панели проверены на холсте Skia в RU/EN, оценка читаемости оператором остаётся ручной.

Проверено на `2a76e1d5557c553effcfbe85e96c9b4e1d344f68` в Debug. Игра NOT RUN, оператор. Команды и TRX сохранены в каталогах прогонов.

- us3b-Engine — 44/44, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0049/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Engine.Tests/debug/DeepSpaceSaga.Engine.Tests.dll --filter FullyQualifiedName~Ep0049|FullyQualifiedName~Ep0048|FullyQualifiedName~DemoEp0043|FullyQualifiedName~Ep0047|FullyQualifiedName~Ep0050Us0006 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0049\20261212-01a2697f\us3b-Engine --logger trx;LogFileName=us3b-Engine.trx`.
- us3b-Client — 42/42, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0049/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0049|FullyQualifiedName~Ep0048|FullyQualifiedName~DemoEp0043 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0049\20261212-01a2697f\us3b-Client --logger trx;LogFileName=us3b-Client.trx`.
- us3b-Contracts — 3/3, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0049/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Contracts.Tests/debug/DeepSpaceSaga.Contracts.Tests.dll --filter FullyQualifiedName~Ep0049|FullyQualifiedName~Ep0050|FullyQualifiedName~Ep0047 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0049\20261212-01a2697f\us3b-Contracts --logger trx;LogFileName=us3b-Contracts.trx`.

### EP-0049-US-0004

Проверены однократная смена корабля и мемориал, расход после передачи и отказ повреждённому сохранению, поздний снимок, доступность первого приказа и достижение радиуса через 40 секунд на 100×. Нативная смена окон остаётся оператору.

Проверено на `06da23501f7627ecfa6487c2fadb14e693b3daa0` в Debug. Игра NOT RUN, оператор. Команды и TRX сохранены в каталогах прогонов.

- us4-Engine — 46/46, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0049/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Engine.Tests/debug/DeepSpaceSaga.Engine.Tests.dll --filter FullyQualifiedName~Ep0049|FullyQualifiedName~Ep0048|FullyQualifiedName~DemoEp0043|FullyQualifiedName~Ep0047|FullyQualifiedName~Ep0050Us0006 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0049\20261212-01a2697f\us4-Engine --logger trx;LogFileName=us4-Engine.trx`.
- us4-Client — 44/44, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0049/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0049|FullyQualifiedName~Ep0048|FullyQualifiedName~DemoEp0043 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0049\20261212-01a2697f\us4-Client --logger trx;LogFileName=us4-Client.trx`.
- us4-Contracts — 3/3, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0049/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Contracts.Tests/debug/DeepSpaceSaga.Contracts.Tests.dll --filter FullyQualifiedName~Ep0049|FullyQualifiedName~Ep0050|FullyQualifiedName~Ep0047 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0049\20261212-01a2697f\us4-Contracts --logger trx;LogFileName=us4-Contracts.trx`.

### EP-0049-US-0005

Проверены оба исхода корпуса, запрет продолжения, идемпотентность подтверждения, байты предбоевой точки, выбор продолжения и соседняя кампания Demo. Для RU/EN проверены действия терминального экрана без окна.

Проверено на `cc404eed553efd18aa0d46fce85f297a5e69a859` в Debug. Игра NOT RUN, оператор. Команды и TRX сохранены в каталогах прогонов.

- us5-Engine — 48/48, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0049/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Engine.Tests/debug/DeepSpaceSaga.Engine.Tests.dll --filter FullyQualifiedName~Ep0049|FullyQualifiedName~Ep0048|FullyQualifiedName~DemoEp0043|FullyQualifiedName~Ep0047|FullyQualifiedName~Ep0050Us0006 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0049\20261212-01a2697f\us5-Engine --logger trx;LogFileName=us5-Engine.trx`.
- us5-Client — 46/46, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0049/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0049|FullyQualifiedName~Ep0048|FullyQualifiedName~DemoEp0043 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0049\20261212-01a2697f\us5-Client --logger trx;LogFileName=us5-Client.trx`.
- us5-Contracts — 3/3, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0049/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Contracts.Tests/debug/DeepSpaceSaga.Contracts.Tests.dll --filter FullyQualifiedName~Ep0049|FullyQualifiedName~Ep0050|FullyQualifiedName~Ep0047 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0049\20261212-01a2697f\us5-Contracts --logger trx;LogFileName=us5-Contracts.trx`.

### EP-0049-US-0006

Сверены границы обычного подключения, проверки владельца, два места отказа файловой записи, повтор и сохранность предыдущего слота, перезапуск, отмена и подтверждение в UI. Снятие тяги не вызывает автозагрузку.

Проверено на `c5e34754adbc51fca339537057a52457dd9385d3` в Debug. Игра NOT RUN, оператор. Команды и TRX сохранены в каталогах прогонов.

- us6-Engine — 50/50, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0049/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Engine.Tests/debug/DeepSpaceSaga.Engine.Tests.dll --filter FullyQualifiedName~Ep0049|FullyQualifiedName~Ep0048|FullyQualifiedName~DemoEp0043|FullyQualifiedName~Ep0047|FullyQualifiedName~Ep0050Us0006 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0049\20261212-01a2697f\us6-Engine --logger trx;LogFileName=us6-Engine.trx`.
- us6-Client — 48/48, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0049/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0049|FullyQualifiedName~Ep0048|FullyQualifiedName~DemoEp0043 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0049\20261212-01a2697f\us6-Client --logger trx;LogFileName=us6-Client.trx`.
- us6-Contracts — 4/4, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0049/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Contracts.Tests/debug/DeepSpaceSaga.Contracts.Tests.dll --filter FullyQualifiedName~Ep0049|FullyQualifiedName~Ep0050|FullyQualifiedName~Ep0047 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0049\20261212-01a2697f\us6-Contracts --logger trx;LogFileName=us6-Contracts.trx`.

### EP-0049-US-0007

Кампания проверена через реальные команды Move и Fire для победы и непобеды, без next и kill all. Остальные варианты корпуса и капсулы проверены отдельными управляемыми состояниями. Взяты реальные файлы слотов и два профиля публикации. Клиент проверен по частям без окна. Измерения используют контролируемые часы, не секундомер.

Проверено на `b026fed3b7566cc264af161e6f51f09ae5c39d83` в Debug. Игра NOT RUN, оператор. Команды и TRX сохранены в каталогах прогонов.

- us7-Engine — 51/51, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0049/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Engine.Tests/debug/DeepSpaceSaga.Engine.Tests.dll --filter FullyQualifiedName~Ep0049|FullyQualifiedName~Ep0048|FullyQualifiedName~DemoEp0043|FullyQualifiedName~Ep0047|FullyQualifiedName~Ep0050Us0006 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0049\20261212-01a2697f\us7-Engine --logger trx;LogFileName=us7-Engine.trx`.
- us7-Client — 49/49, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0049/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0049|FullyQualifiedName~Ep0048|FullyQualifiedName~DemoEp0043 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0049\20261212-01a2697f\us7-Client --logger trx;LogFileName=us7-Client.trx`.
- us7-Contracts — 4/4, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0049/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Contracts.Tests/debug/DeepSpaceSaga.Contracts.Tests.dll --filter FullyQualifiedName~Ep0049|FullyQualifiedName~Ep0050|FullyQualifiedName~Ep0047 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0049\20261212-01a2697f\us7-Contracts --logger trx;LogFileName=us7-Contracts.trx`.
- us7-dev-Client — 16/16, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0049/20261212-01a2697f/dev5/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0049Us0007|FullyQualifiedName~Ep0048Us0001|FullyQualifiedName~Ep0048Us0005|FullyQualifiedName~Ep0050Us0004|FullyQualifiedName~Ep0050Us0001Tk0004|FullyQualifiedName~Ep0050Us0003|FullyQualifiedName~Ep0050Us0008 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0049\20261212-01a2697f\us7-dev-Client --logger trx;LogFileName=us7-dev-Client.trx`.
- us7-dev-Performance — 4/4, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0049/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Performance.Tests/debug/DeepSpaceSaga.Performance.Tests.dll --filter FullyQualifiedName~Ep0048Us0005|FullyQualifiedName~Ep0050Us0004|FullyQualifiedName~DemoEp0041Us0003Tk0002Tests --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0049\20261212-01a2697f\us7-dev-Performance --logger trx;LogFileName=us7-dev-Performance.trx`.
- us7-pub-Client — 16/16, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0049/20261212-01a2697f/pub5/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0049Us0007|FullyQualifiedName~Ep0048Us0001|FullyQualifiedName~Ep0048Us0005|FullyQualifiedName~Ep0050Us0004|FullyQualifiedName~Ep0050Us0001Tk0004|FullyQualifiedName~Ep0050Us0003|FullyQualifiedName~Ep0050Us0008 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0049\20261212-01a2697f\us7-pub-Client --logger trx;LogFileName=us7-pub-Client.trx`.
- us7-pub-Performance — 4/4, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0049/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Performance.Tests/debug/DeepSpaceSaga.Performance.Tests.dll --filter FullyQualifiedName~Ep0048Us0005|FullyQualifiedName~Ep0050Us0004|FullyQualifiedName~DemoEp0041Us0003Tk0002Tests --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0049\20261212-01a2697f\us7-pub-Performance --logger trx;LogFileName=us7-pub-Performance.trx`.

### EP-0049-US-0008

Все AC документационной истории. Проверены зависимости и уникальность ID в рабочем дереве, соответствие каждой карточки опубликованному коммиту, итоговые правила и карта влияния. Проверка навигации и графа прошла с ограничениями в FinalValidation.md. Сверка на `f7522dece75a30bd14f5960eb8f4dcb1b39c664e`. Только Markdown, программные тесты неприменимы. Окно NOT RUN, оператор.

### EP-0049-US-0004

Повтор после ревью. Проверены первый приказ реальному двигателю шаттла, поздний снимок носителя и оба направления к станции. При незавершённой записи новые приказы недоступны, Esc оставляет путь к повтору.

Проверено на `ec9d2baffd7265c09d28a108bef0544e8bcc9ba1` в Debug. Игра NOT RUN, оператор. Команды и TRX сохранены в каталогах прогонов.

- us4b-Engine — 51/51, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0049/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Engine.Tests/debug/DeepSpaceSaga.Engine.Tests.dll --filter FullyQualifiedName~Ep0049|FullyQualifiedName~Ep0048|FullyQualifiedName~DemoEp0043|FullyQualifiedName~Ep0047|FullyQualifiedName~Ep0050Us0006 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0049\20261212-01a2697f\us4b-Engine --logger trx;LogFileName=us4b-Engine.trx`.
- us4b-Client — 49/49, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0049/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0049|FullyQualifiedName~Ep0048|FullyQualifiedName~DemoEp0043 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0049\20261212-01a2697f\us4b-Client --logger trx;LogFileName=us4b-Client.trx`.
- us4b-Contracts — 4/4, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0049/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Contracts.Tests/debug/DeepSpaceSaga.Contracts.Tests.dll --filter FullyQualifiedName~Ep0049|FullyQualifiedName~Ep0050|FullyQualifiedName~Ep0047 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0049\20261212-01a2697f\us4b-Contracts --logger trx;LogFileName=us4b-Contracts.trx`.

### EP-0049-US-0006

Повтор после ревью. Восстановление из предшествующего слота с повторной эвакуацией создаёт собственную точку. Перестановка файлов между развилками даёт отказ. Ввод при сбое блокируется на карте и в соединении.

Проверено на `78b1207624697aa696030663eac2dc25225433dc` в Debug. Игра NOT RUN, оператор. Команды и TRX сохранены в каталогах прогонов.

- us6b-Engine — 51/51, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0049/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Engine.Tests/debug/DeepSpaceSaga.Engine.Tests.dll --filter FullyQualifiedName~Ep0049|FullyQualifiedName~Ep0048|FullyQualifiedName~DemoEp0043|FullyQualifiedName~Ep0047|FullyQualifiedName~Ep0050Us0006 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0049\20261212-01a2697f\us6b-Engine --logger trx;LogFileName=us6b-Engine.trx`.
- us6b-Client — 49/49, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0049/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0049|FullyQualifiedName~Ep0048|FullyQualifiedName~DemoEp0043 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0049\20261212-01a2697f\us6b-Client --logger trx;LogFileName=us6b-Client.trx`.
- us6b-Contracts — 4/4, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0049/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Contracts.Tests/debug/DeepSpaceSaga.Contracts.Tests.dll --filter FullyQualifiedName~Ep0049|FullyQualifiedName~Ep0050|FullyQualifiedName~Ep0047 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0049\20261212-01a2697f\us6b-Contracts --logger trx;LogFileName=us6b-Contracts.trx`.

### EP-0049-US-0003

После ревью закрыты дробный остаток, целостность обязательной сцены и выбор 2× кнопкой на отрисованной панели и клавиатурой. Загрузка подозрительного кадра сохраняет предыдущий мир.

Проверено на `6d7305c68f2006de215bd053ed7594e5a6b1f217` в Debug. Игра NOT RUN, оператор. Команды и TRX сохранены в каталогах прогонов.

- us3c-Engine — 51/51, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0049/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Engine.Tests/debug/DeepSpaceSaga.Engine.Tests.dll --filter FullyQualifiedName~Ep0049|FullyQualifiedName~Ep0048|FullyQualifiedName~DemoEp0043|FullyQualifiedName~Ep0047|FullyQualifiedName~Ep0050Us0006 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0049\20261212-01a2697f\us3c-Engine --logger trx;LogFileName=us3c-Engine.trx`.
- us3c-Client — 49/49, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0049/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0049|FullyQualifiedName~Ep0048|FullyQualifiedName~DemoEp0043 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0049\20261212-01a2697f\us3c-Client --logger trx;LogFileName=us3c-Client.trx`.
- us3c-Contracts — 4/4, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0049/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Contracts.Tests/debug/DeepSpaceSaga.Contracts.Tests.dll --filter FullyQualifiedName~Ep0049|FullyQualifiedName~Ep0050|FullyQualifiedName~Ep0047 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0049\20261212-01a2697f\us3c-Contracts --logger trx;LogFileName=us3c-Contracts.trx`.

### EP-0049-US-0008

Все AC документационной истории. Проверены зависимости и уникальность ID в рабочем дереве, соответствие каждой карточки опубликованному коммиту, итоговые правила и карта влияния. Проверка навигации и графа прошла с ограничениями в FinalValidation.md. Сверка на `61fd05a37e65b958b70cef412c4f2f4181bcdbf5`. Только Markdown, программные тесты неприменимы. Окно NOT RUN, оператор.

| Изменение | SHA, подтверждённый на origin |
|---|---|
| EP-0049 Register scope and verification plan on shared branch | `89f6d6553faa98ab743dfb464025eeb4d2b4d57f` |
| EP-0049-US-0001-TK-0001 Limit the Aurora interrogation to the selected survivor | `20f1f0f48f61f86faf9a0c399f3e094f7b0bb6a6` |
| EP-0049-US-0001-TK-0002 Localize the interrogation and android capture limit | `dd9dedbc156e53f0eabf19f1ad346500a53c93ac` |
| EP-0049-US-0001-TK-0003 Show the chosen android and capture limit in battle results | `d366e33dd79fa3c83da8683014e640ac8c1eaf34` |
| EP-0049-US-0001 Record story checks and review | `d0132a749fb43aaa39f70e2b2d42cf8bcaef4b12` |
| EP-0049-US-0002-TK-0001 Expose the current Aurora phase without future events | `50bca67a1b2fe0fd1deb358a5aa4604f28673394` |
| EP-0049-US-0002-TK-0002 Dispatch the navigator report and rescue course through the scenario graph | `e0241d22435161eeaeff97f001472aa60493ac3b` |
| EP-0049-US-0002-TK-0003 Author the mandatory damage report and held course | `2124fc67509fb99dd9fc2ad0f5d0a0f4f196e85a` |
| EP-0049-US-0002-TK-0004 Prioritize Aurora and keep outpost intelligence in the journal | `41976aad0539d592f9399614ca2bab48823628c7` |
| EP-0049-US-0002 Record story checks and review | `ca0d8d8663bb23e0881f0db0b3a7cdd74ed882b9` |
| EP-0049-US-0003-TK-0001 Stop the carrier and calendar at the physical motion boundary | `abf8b67bbbcfcabfe8bf89c08536a44c538d81fc` |
| EP-0049-US-0003-TK-0002 Hold the three evacuation frames on the authoritative dialogue cursor | `8a84050b1597af0076512e2cf62075e1e4e846ec` |
| EP-0049-US-0003-TK-0003 Ship the original three-panel evacuation storyboard and dialogue | `1385fbb7dc96aeb5139ccc01e8751b0d010916e0` |
| EP-0049-US-0003-TK-0004 Connect actual motion to the local sabotage dialogue | `5a32ffa2d4c18b7c99a3786be114e92d14e4dc26` |
| EP-0049-US-0003-TK-0005 Present the accepted evacuation frame and selected captive | `0cfb43106f34a678fc48beec704256eefa461176` |
| EP-0049-US-0003-TK-0006 Verify the double-speed clock and pause | `2a76e1d5557c553effcfbe85e96c9b4e1d344f68` |
| EP-0049-US-0003 Record story checks and review | `de6f0f5b5fe4aab226205d79f34cccd8596e6329` |
| EP-0049-US-0004-TK-0001 Stage the rescue ship and record the final crew manifest | `76e7c65b8ca28f5ba075d4fac6f2550252def5c7` |
| EP-0049-US-0004-TK-0002 Commit the transfer from escape and validate saved provenance | `50b48fb7da1508a3fa242a04600be2bea4cbe0a2` |
| EP-0049-US-0004-TK-0003 Wire the single confirmed evacuation exit | `e754eb5ab24ec69a920271deef22d076b39e1aef` |
| EP-0049-US-0004-TK-0004 Rebind map controls and prediction to the rescue ship | `06da23501f7627ecfa6487c2fadb14e693b3daa0` |
| EP-0049-US-0004 Record story checks and review | `9e05bb18a8dd810636413ce62fac6fea96173e9c` |
| EP-0049-US-0005-TK-0001 End a lost Aurora ambush regardless of hull survival | `a5e2c20c905f6a97d4c93b4243a24adff447abd0` |
| EP-0049-US-0005-TK-0002 Protect the living checkpoint from a terminal continuation write | `9cbcaff7e962f5a4e8842c60eb4d390adce2951d` |
| EP-0049-US-0005-TK-0003 Author the terminal outcome and localized recovery choices | `25f2052c3e1bbb68f01dd32fd561b673581ed127` |
| EP-0049-US-0005-TK-0004 Show recovery actions after both Aurora defeat outcomes | `cc404eed553efd18aa0d46fce85f297a5e69a859` |
| EP-0049-US-0005 Record story checks and review | `52bfc7471f76a57dfb5aaaff1d165417087a4464` |
| EP-0049-US-0006-TK-0001 Expose cancellable rescue recovery on the session boundary | `9f2013f29bd6285a1f47a8d03cdaea6768908f1f` |
| EP-0049-US-0006-TK-0002 Validate rescue baseline and isolate campaign branch identities | `5f375cb812f92ac953884fa837d7d464d6cc7987` |
| EP-0049-US-0006-TK-0003 Persist the run-specific rescue point before releasing navigation | `00d00ba266dbd6bc144e8c919bf784eea7b6c228` |
| EP-0049-US-0006-TK-0004 Localize rescue recovery warnings and retry states | `fa535629ce96c4cc64ef2692f5be3a8a0126ed35` |
| EP-0049-US-0006-TK-0005 Confirm rescue recovery and surface pending or failed writes | `c5e34754adbc51fca339537057a52457dd9385d3` |
| EP-0049-US-0006 Record story checks and review | `91c6cb5d73e24e73803ecdcdfb47b2c7c4f1479d` |
| EP-0049-US-0007-TK-0001 Exercise the Aurora campaign via session commands and durable saves | `3621cf93ab762443e1210284320b20d10d28f192` |
| EP-0049-US-0007-TK-0002 Verify scenario ownership and localized views in both profiles | `b026fed3b7566cc264af161e6f51f09ae5c39d83` |
| EP-0049-US-0007 Record story checks and review | `c32b7fc50a41c11675a011bb09784c4f47f1eee2` |
| EP-0049-US-0008-TK-0001 Document the Aurora loss and recovery paths | `089349b2dbc6064c38233f6f51b9d72f99fbbc5e` |
| EP-0049-US-0008-TK-0002 Synchronize requirements evidence and graph after integration | `f7522dece75a30bd14f5960eb8f4dcb1b39c664e` |
| EP-0049-US-0008 Verify documentation and publication coverage | `1aaa1bca0d4d4c66f1ddee0a31cd42fecf9bfd5d` |
| EP-0049-US-0004-TK-0005 Target the installed shuttle engine and guard first input | `ec9d2baffd7265c09d28a108bef0544e8bcc9ba1` |
| EP-0049-US-0004 Record story checks and review | `28e1790a96a0916f76d43556ba384457fe2a00b1` |
| EP-0049-US-0006-TK-0006 Bind recovery to one evacuation within the campaign | `78b1207624697aa696030663eac2dc25225433dc` |
| EP-0049-US-0006 Record story checks and review | `b1e610a111fa60f94d79320d77009fa22763d1ed` |
| EP-0049-US-0003-TK-0007 Stop on the exact quarter clock boundary | `20edbea55d7ec4fd526010f112ad92c099e0ac58` |
| EP-0049-US-0003-TK-0008 Reject abortable or unowned evacuation frames before adoption | `0ad27b8ab57e7a09c8132685f35f253f09b91a95` |
| EP-0049-US-0003-TK-0009 Expose the double speed control on the paused Aurora course | `6d7305c68f2006de215bd053ed7594e5a6b1f217` |
| EP-0049-US-0003 Record story checks and review | `69a01941cdf314b4ea6d26f58a8ae68bd369c4dc` |
| EP-0049-US-0008-TK-0003 Synchronize requirements evidence and graph after integration | `61fd05a37e65b958b70cef412c4f2f4181bcdbf5` |
| EP-0049-US-0008 Verify documentation and publication coverage | `bb9a70f65d37fcb1ea79b90db53e5f763136e02e` |
