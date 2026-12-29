# EP-0062 · Реестр исполнения

Ветка `origin/feature/ep-0062-aurora-manual-docking` от `49ee0cce98789b968c83928cba2ee4ab4bed5caa`. Карточки перенесены из `23132bad495ef71e6a0d9d578c4f52845488ad51` без других правок ветки альфы.

[Порядок](Documentation.md) · [Завершающая сверка](EP-0062-US-0010-documentation/EP-0062-US-0010-documentation.md). В таблицах историй сопоставлены критерии и тикеты. Фильтры, версии и результаты приведены далее. Исходный прогон US-0003 на 3307f4054 дал 37/38 в 3-Client-582a90.trx. Причина и повтор раскрыты в TK-0004 этой истории. В остальных строках PASS учитываются только успешные прогоны. Игра не запускается. Приёмка оператором открыта.

| Критерии истории | Тикет | Именованный тест |
|---|---|---|
| [AC-01] | [EP-0062-US-0001-TK-0001-arrival-lines](EP-0062-US-0001-port-guidance/EP-0062-US-0001-TK-0001-arrival-lines/EP-0062-US-0001-TK-0001-arrival-lines.md) | DeepSpaceSaga.Client.Tests.Dock11Tests.FirstCallExplainsManualEntry |
| [AC-01, AC-02, AC-03] | [EP-0062-US-0001-TK-0002-map-cue](EP-0062-US-0001-port-guidance/EP-0062-US-0001-TK-0002-map-cue/EP-0062-US-0001-TK-0002-map-cue.md) | DeepSpaceSaga.Client.Tests.Dock12Tests.RefusalRestoresNextAction |
| [AC-01, AC-02, AC-03] | [EP-0062-US-0002-TK-0001-permit-contract](EP-0062-US-0002-assigned-airlock/EP-0062-US-0002-TK-0001-permit-contract/EP-0062-US-0002-TK-0001-permit-contract.md) | DeepSpaceSaga.Contracts.Tests.Dock21Tests.PermitRoundTripsWithoutVerdict |
| [AC-01, AC-02, AC-03] | [EP-0062-US-0002-TK-0002-berth](EP-0062-US-0002-assigned-airlock/EP-0062-US-0002-TK-0002-berth/EP-0062-US-0002-TK-0002-berth.md) | DeepSpaceSaga.Engine.Tests.Dock22Tests.PermitReservesOnlyFreeBerth |
| [AC-01, AC-02, AC-03] | [EP-0062-US-0002-TK-0003-ready-view](EP-0062-US-0002-assigned-airlock/EP-0062-US-0002-TK-0003-ready-view/EP-0062-US-0002-TK-0003-ready-view.md) | DeepSpaceSaga.Client.Tests.Dock23Tests.ReadyViewShowsOnlyAssignedGate |
| [AC-01, AC-02] | [EP-0062-US-0003-TK-0001-linear-motion](EP-0062-US-0003-translation/EP-0062-US-0003-TK-0001-linear-motion/EP-0062-US-0003-TK-0001-linear-motion.md) | DeepSpaceSaga.Motion.Tests.Dock31Tests.OppositePulseReducesDrift |
| [AC-01, AC-02, AC-03] | [EP-0062-US-0003-TK-0002-one-press](EP-0062-US-0003-translation/EP-0062-US-0003-TK-0002-one-press/EP-0062-US-0003-TK-0002-one-press.md) | DeepSpaceSaga.Client.Tests.Dock32Tests.HoldingDoesNotRepeat |
| [AC-01, AC-02, AC-03, AC-04] | [EP-0062-US-0003-TK-0003-translation-hud](EP-0062-US-0003-translation/EP-0062-US-0003-TK-0003-translation-hud/EP-0062-US-0003-TK-0003-translation-hud.md) | DeepSpaceSaga.Client.Tests.Dock33Tests.AxisReadoutsMatchPilotMotion |
| [AC-01, AC-02, AC-03] | [EP-0062-US-0004-TK-0001-relative-roll](EP-0062-US-0004-roll-match/EP-0062-US-0004-TK-0001-relative-roll/EP-0062-US-0004-TK-0001-relative-roll.md) | DeepSpaceSaga.Motion.Tests.Dock41Tests.MatchRatePreservesOffset |
| [AC-01, AC-02, AC-03, AC-04] | [EP-0062-US-0004-TK-0002-roll-display](EP-0062-US-0004-roll-match/EP-0062-US-0004-TK-0002-roll-display/EP-0062-US-0004-TK-0002-roll-display.md) | DeepSpaceSaga.Client.Tests.Dock42Tests.FrozenStationCanRemainMisaligned |
| [AC-01, AC-02, AC-03] | [EP-0062-US-0005-TK-0001-pilot-lexicon](EP-0062-US-0005-flight-guidance/EP-0062-US-0005-TK-0001-pilot-lexicon/EP-0062-US-0005-TK-0001-pilot-lexicon.md) | DeepSpaceSaga.Client.Tests.Dock51Tests.SightLocalesHaveMatchingArguments |
| [AC-01, AC-02] | [EP-0062-US-0005-TK-0002-approach-cues](EP-0062-US-0005-flight-guidance/EP-0062-US-0005-TK-0002-approach-cues/EP-0062-US-0005-TK-0002-approach-cues.md) | DeepSpaceSaga.Client.Tests.Dock52Tests.StopTakesPriorityOverBraking |
| [AC-01, AC-02, AC-03] | [EP-0062-US-0005-TK-0003-live-help](EP-0062-US-0005-flight-guidance/EP-0062-US-0005-TK-0003-live-help/EP-0062-US-0005-TK-0003-live-help.md) | DeepSpaceSaga.Client.Tests.Dock53Tests.HelpToggleNeverStopsFlight |
| [AC-01, AC-02] | [EP-0062-US-0006-TK-0001-contact](EP-0062-US-0006-capture/EP-0062-US-0006-TK-0001-contact/EP-0062-US-0006-TK-0001-contact.md) | DeepSpaceSaga.Motion.Tests.Dock61Tests.FirstIntersectionDecidesOutcome |
| [AC-01, AC-02] | [EP-0062-US-0006-TK-0002-seal-report](EP-0062-US-0006-capture/EP-0062-US-0006-TK-0002-seal-report/EP-0062-US-0006-TK-0002-seal-report.md) | DeepSpaceSaga.Client.Tests.Dock62Tests.SealWaitsForAuthoritativeResult |
| [AC-01, AC-03, AC-04] | [EP-0062-US-0006-TK-0003-chapter-route](EP-0062-US-0006-capture/EP-0062-US-0006-TK-0003-chapter-route/EP-0062-US-0006-TK-0003-chapter-route.md) | DeepSpaceSaga.Engine.Tests.Dock63Tests.ReferenceRunCoversEveryStationRate |
| [AC-02, AC-03, AC-04] | [EP-0062-US-0006-TK-0004-alpha-route](EP-0062-US-0006-capture/EP-0062-US-0006-TK-0004-alpha-route/EP-0062-US-0006-TK-0004-alpha-route.md) | DeepSpaceSaga.Client.Tests.Dock64Tests.AlphaJourneyWaitsForSecurity |
| [AC-01, AC-02, AC-03, AC-04] | [EP-0062-US-0006-TK-0005-commit](EP-0062-US-0006-capture/EP-0062-US-0006-TK-0005-commit/EP-0062-US-0006-TK-0005-commit.md) | DeepSpaceSaga.Engine.Tests.Dock65Tests.FirstVisitRequiresVerifiedLock |
| [AC-01, AC-02, AC-03] | [EP-0062-US-0007-TK-0001-reset-permit](EP-0062-US-0007-failed-approach/EP-0062-US-0007-TK-0001-reset-permit/EP-0062-US-0007-TK-0001-reset-permit.md) | DeepSpaceSaga.Engine.Tests.Dock71Tests.StaleFinishCannotDockAfterRetry |
| [AC-01, AC-02, AC-03] | [EP-0062-US-0007-TK-0002-impact](EP-0062-US-0007-failed-approach/EP-0062-US-0007-TK-0002-impact/EP-0062-US-0007-TK-0002-impact.md) | DeepSpaceSaga.Client.Tests.Dock72Tests.ImpactExplainsFailureAndAllowsExit |
| [AC-01, AC-02, AC-03] | [EP-0062-US-0008-TK-0001-protocol](EP-0062-US-0008-return-assist/EP-0062-US-0008-TK-0001-protocol/EP-0062-US-0008-TK-0001-protocol.md) | DeepSpaceSaga.Engine.Tests.Dock81Tests.ComputerCannotBypassFirstVisit |
| [AC-01, AC-02, AC-03] | [EP-0062-US-0008-TK-0002-mode-choice](EP-0062-US-0008-return-assist/EP-0062-US-0008-TK-0002-mode-choice/EP-0062-US-0008-TK-0002-mode-choice.md) | DeepSpaceSaga.Client.Tests.Dock82Tests.CaptainChoosesFinalApproach |
| [AC-01, AC-02, AC-03] | [EP-0062-US-0009-TK-0001-restore-permit](EP-0062-US-0009-resume/EP-0062-US-0009-TK-0001-restore-permit/EP-0062-US-0009-TK-0001-restore-permit.md) | DeepSpaceSaga.Engine.Tests.Dock91Tests.RestoredPermitIsBoundToItsWorld |
| [AC-01, AC-02] | [EP-0062-US-0009-TK-0002-durable-result](EP-0062-US-0009-resume/EP-0062-US-0009-TK-0002-durable-result/EP-0062-US-0009-TK-0002-durable-result.md) | DeepSpaceSaga.Client.Tests.Dock92Tests.RetryAfterWriteFaultKeepsOneVisit |
| [AC-01, AC-02, AC-03] | [EP-0062-US-0009-TK-0003-resume-ui](EP-0062-US-0009-resume/EP-0062-US-0009-TK-0003-resume-ui/EP-0062-US-0009-TK-0003-resume-ui.md) | DeepSpaceSaga.Client.Tests.Dock93Tests.ContinueShowsOnePlayableState |
| [AC-04] | [EP-0062-US-0003-TK-0004-projection-scale](EP-0062-US-0003-translation/EP-0062-US-0003-TK-0004-projection-scale/EP-0062-US-0003-TK-0004-projection-scale.md) | Dock33Tests.AxisReadoutsMatchPilotMotion |
| [AC-01, AC-02] | [EP-0062-US-0006-TK-0006-capture-boundary](EP-0062-US-0006-capture/EP-0062-US-0006-TK-0006-capture-boundary/EP-0062-US-0006-TK-0006-capture-boundary.md) | Dock61Tests.CaptureRadiusIncludesExactIntersection |
| [AC-01, AC-02] | [EP-0062-US-0009-TK-0004-sight-layout](EP-0062-US-0009-resume/EP-0062-US-0009-TK-0004-sight-layout/EP-0062-US-0009-TK-0004-sight-layout.md) | Dock93Tests.ContinueShowsOnePlayableState |
| [AC-02, AC-03] | [EP-0062-US-0009-TK-0005-storage-input](EP-0062-US-0009-resume/EP-0062-US-0009-TK-0005-storage-input/EP-0062-US-0009-TK-0005-storage-input.md) | DialogueScreenTests.PendingCancelBlocksNativeManeuversAndFocusResume |
| [AC-01, AC-02] | [EP-0062-US-0010-TK-0001-sync](EP-0062-US-0010-documentation/EP-0062-US-0010-TK-0001-sync/EP-0062-US-0010-TK-0001-sync.md) | Сверка источников, ссылок и графа |

## Осмотр оператором

В Aurora v2 после прибытия отказаться, повторить запрос, проверить назначение и блокировку до старта. На 1366×768, 1920×1080 и 3440×1440 проверить видимость приборов и управление мышью и клавиатурой. Выполнить остановку, отход, коррекцию X/Y и совмещение замков вручную и с C. Войти слишком быстро, проверить вспышку, повторить успешно, продолжить после загрузки и вернуться с компьютером. Отдельно проверить смену языка, потерю фокуса, отказ записи. Признаки ошибки — двойная команда, перекрытие приборов, пропуск разрешения, изменение баланса до захвата и повторный первый визит.

## Выполнение

Debug, dotnet build tests/DeepSpaceSaga.<проект>.Tests -m:1 и dotnet test <ArtifactsPath>/bin/DeepSpaceSaga.<проект>.Tests/debug/DeepSpaceSaga.<проект>.Tests.dll --filter <фильтр> --results-directory <run> --logger trx;LogFileName=<TRX>. ArtifactsPath = <run>/build. Лимит дерева 300000 мс. Для PASS ноль ошибок и пропусков. Отбор по критериям таблицы и соседним маршрутам. Окно NOT RUN, оператор.

Run — D:/DeepSpaceSaga/artifacts/validation/ep-0062/exec-1798569122880/
- EP-0062-US-0001-TK-0001-arrival-lines — e3c59b485d00dcf862866e478e21b065f0502a74 · push подтверждён
- EP-0062-US-0001-TK-0002-map-cue — 9c2f669f0948f9c2a0633d4d180ab3b193ca1acc · push подтверждён

### EP-0062-US-0001-port-guidance · PASS

AC-01–03. Проверены обе локали, ширина реплик, граница зоны, пауза, отказ и приоритет дрейфа. По ревью подсветка остаётся привязана к доступной команде без изменения времени.

| SHA | Проект | Фильтр | Прошли / всего | TRX |
|---|---|---|---|---|
| 9c2f669f0948f9c2a0633d4d180ab3b193ca1acc | Client | FullyQualifiedName~Dock11Tests\|FullyQualifiedName~Dock12Tests\|FullyQualifiedName~AuroraDockHintTests\|FullyQualifiedName~Alpha5823\|FullyQualifiedName~Alpha5824 | 9/9 | 1-Client-a8bd2e.trx |

- EP-0062-US-0002-TK-0001-permit-contract — ab7d2661e96faaafc13f66285cdd547b7ea65e85 · push подтверждён
- EP-0062-US-0002-TK-0002-berth — e896c8bf12af95f70363155c76467e876e66bfe5 · push подтверждён
- EP-0062-US-0002-TK-0003-ready-view — f351cdb3a6be24ab5390c9e29345dcaacc0d645f · push подтверждён

### EP-0062-US-0002-assigned-airlock · PASS

AC-01–03. Проверены JSON, раскладка на 128 seed, выбор и готовность. Подключение PrepareChoice, отказ станции и сверка балансов отнесены к сквозному US-0006 согласно TK-0002.

| SHA | Проект | Фильтр | Прошли / всего | TRX |
|---|---|---|---|---|
| f351cdb3a6be24ab5390c9e29345dcaacc0d645f | Contracts | FullyQualifiedName~Dock21Tests | 1/1 | 2-Contracts-a1e202.trx |
| f351cdb3a6be24ab5390c9e29345dcaacc0d645f | Engine | FullyQualifiedName~Dock22Tests | 1/1 | 2-Engine-03db94.trx |
| f351cdb3a6be24ab5390c9e29345dcaacc0d645f | Client | FullyQualifiedName~Dock23Tests | 1/1 | 2-Client-bb470f.trx |

- EP-0062-US-0003-TK-0001-linear-motion — 9d4efff94df922dcee6e32ef2ef9e66e72b25e56 · push подтверждён
- EP-0062-US-0003-TK-0002-one-press — 5ffd7a044f977ec3b5ce2a792d7499677cb273e4 · push подтверждён
- EP-0062-US-0003-TK-0003-translation-hud — 3307f4054f9bc07e9a936c7e300ba1b4ac0e4ae5 · push подтверждён
- EP-0062-US-0003-TK-0004-projection-scale — e5a6702af845dcd2f18b65a84f79a065e58e6b96 · push подтверждён

### EP-0062-US-0003-translation · PASS

AC-01–04. Проверены шаги, скорость, ползунок, проекция и равенство 30/120 кадров. При ревью перенос возобновления часов из Render в активацию и возврат фокуса исключил учёт времени под меню.

| SHA | Проект | Фильтр | Прошли / всего | TRX |
|---|---|---|---|---|
| e5a6702af845dcd2f18b65a84f79a065e58e6b96 | Motion | FullyQualifiedName~Dock31Tests | 1/1 | 3-Motion-890f83.trx |
| e5a6702af845dcd2f18b65a84f79a065e58e6b96 | Client | FullyQualifiedName~Dock23Tests\|FullyQualifiedName~Dock32Tests\|FullyQualifiedName~Dock33Tests\|FullyQualifiedName~KeyboardEdgeTrackerTests | 38/38 | 3-Client-6049e4.trx |

- EP-0062-US-0004-TK-0001-relative-roll — 6a8809af805d377a6ba4bdca19b40197deba6539 · push подтверждён
- EP-0062-US-0004-TK-0002-roll-display — bfd8ea814fcb0a4d8a6a027a9adb3ef88ea6f7f4 · push подтверждён

### EP-0062-US-0004-roll-match · PASS

AC-01–04. Сверены шесть скоростей, Q/E/C, границы периода, неподвижная ошибка и выбор повёрнутого шлюза. Индексы пилота остаются в системе корабля.

| SHA | Проект | Фильтр | Прошли / всего | TRX |
|---|---|---|---|---|
| bfd8ea814fcb0a4d8a6a027a9adb3ef88ea6f7f4 | Motion | FullyQualifiedName~Dock41Tests\|FullyQualifiedName~Dock31Tests | 2/2 | 4-Motion-a51fb6.trx |
| bfd8ea814fcb0a4d8a6a027a9adb3ef88ea6f7f4 | Client | FullyQualifiedName~Dock42Tests\|FullyQualifiedName~Dock33Tests\|FullyQualifiedName~Dock32Tests | 3/3 | 4-Client-f9b8c1.trx |

- EP-0062-US-0005-TK-0001-pilot-lexicon — 664f2da6b4b718f2d8c201eb8a1394503d982f9b · push подтверждён
- EP-0062-US-0005-TK-0002-approach-cues — 024ea03f7efb4f2f534083dbe548a925524bf53c · push подтверждён
- EP-0062-US-0005-TK-0003-live-help — b8ed64ce8e6fa499751455c3954f4061ff03555a · push подтверждён

### EP-0062-US-0005-flight-guidance · PASS

AC-01–03. Проверены локали, ETA, границы срочности, три размера и одинаковый полёт без советов. Проверка геометрии кнопок не подтверждает читаемость в окне.

| SHA | Проект | Фильтр | Прошли / всего | TRX |
|---|---|---|---|---|
| b8ed64ce8e6fa499751455c3954f4061ff03555a | Client | FullyQualifiedName~Dock51Tests\|FullyQualifiedName~Dock52Tests\|FullyQualifiedName~Dock53Tests\|FullyQualifiedName~Dock33Tests\|FullyQualifiedName~Dock42Tests\|FullyQualifiedName~AuroraDockHintTests | 8/8 | 5-Client-fa0c72.trx |

- EP-0062-US-0006-TK-0001-contact — 885bdc0a8f9170479521bfc86983cad2db1a4414 · push подтверждён
- EP-0062-US-0006-TK-0002-seal-report — f1428541ef61735e74953391dfab7d2bd4468b9a · push подтверждён
- EP-0062-US-0006-TK-0003-chapter-route — 51bd2d8d802cb4fd3735a9b05570ec58d8faefbe · push подтверждён
- EP-0062-US-0006-TK-0004-alpha-route — 7da1f6edd9dc50cc93f60080125d360de927c3af · push подтверждён
- EP-0062-US-0006-TK-0005-commit — c6c9c19bc945c08a07c3035eff9138f4a55100b5 · push подтверждён

### EP-0062-US-0006-capture · PASS

AC-01–04 и US-0002. Контакт внутри шага, границы, воспроизведение, задержка замков, реальные сценарии главы, старые команды и обе стороны платежа. Тариф изменён только в тестовом runtime, сценарий требует нулевой. Проверены независимые проверки сюжета и атомарное применение кандидата.

| SHA | Проект | Фильтр | Прошли / всего | TRX |
|---|---|---|---|---|
| c6c9c19bc945c08a07c3035eff9138f4a55100b5 | Client | FullyQualifiedName~Dock62Tests\|FullyQualifiedName~Dock64Tests\|FullyQualifiedName~Alpha6012\|FullyQualifiedName~Alpha6031 | 11/11 | 6-Client-6e16d0.trx |
| c6c9c19bc945c08a07c3035eff9138f4a55100b5 | Engine | FullyQualifiedName~Dock63Tests\|FullyQualifiedName~Dock65Tests\|FullyQualifiedName~AuroraDockTests\|FullyQualifiedName~Ep0053ChapterReviewTests\|FullyQualifiedName~Ep0051Us0005Tk0002Tests | 29/29 | 6-Engine-a776b7.trx |
| c6c9c19bc945c08a07c3035eff9138f4a55100b5 | Motion | FullyQualifiedName~Dock61Tests\|FullyQualifiedName~Dock41Tests\|FullyQualifiedName~Dock31Tests | 3/3 | 6-Motion-83dd3d.trx |

- EP-0062-US-0007-TK-0001-reset-permit — e120df5d699fe378b406f07cab745d3497dce527 · push подтверждён
- EP-0062-US-0007-TK-0002-impact — b9eef1a5c835c417f589d44326de805d228aaff1 · push подтверждён

### EP-0062-US-0007-failed-approach · PASS

AC-01–03. Проверены длительность эффекта, причины, отказ от разрешения, повтор с тем же местом, поздний finish и новый запрос. Столкновение не меняет мир.

| SHA | Проект | Фильтр | Прошли / всего | TRX |
|---|---|---|---|---|
| b9eef1a5c835c417f589d44326de805d228aaff1 | Client | FullyQualifiedName~Dock72Tests\|FullyQualifiedName~Dock62Tests\|FullyQualifiedName~Dock64Tests | 3/3 | 7-Client-007fe7.trx |
| b9eef1a5c835c417f589d44326de805d228aaff1 | Motion | FullyQualifiedName~Dock61Tests | 1/1 | 7-Motion-40d02d.trx |
| b9eef1a5c835c417f589d44326de805d228aaff1 | Engine | FullyQualifiedName~Dock71Tests\|FullyQualifiedName~Dock65Tests\|FullyQualifiedName~AuroraDockTests | 10/10 | 7-Engine-c8b55e.trx |

- EP-0062-US-0008-TK-0001-protocol — b2413e96aa8671b5e4f5b98c557d8c903a7c0b6f · push подтверждён
- EP-0062-US-0008-TK-0002-mode-choice — a83a68793ed180089164d041323b6824eb93d8e8 · push подтверждён

### EP-0062-US-0008-return-assist · PASS

AC-01–03. До посещения auto отвергается. Проверены оба повторных режима, старое согласие, отказ, ожидание связи, продолжение и контрольная точка 11. Для получения услуг требуется подтверждённая стоянка.

| SHA | Проект | Фильтр | Прошли / всего | TRX |
|---|---|---|---|---|
| a83a68793ed180089164d041323b6824eb93d8e8 | Engine | FullyQualifiedName~Dock81Tests\|FullyQualifiedName~AuroraDockTests\|FullyQualifiedName~Dock65Tests\|FullyQualifiedName~Ep0053Us0021Tk0002Tests | 11/11 | 8-Engine-f2e752.trx |
| a83a68793ed180089164d041323b6824eb93d8e8 | Client | FullyQualifiedName~Dock82Tests\|FullyQualifiedName~DialogueScreenTests\|FullyQualifiedName~Alpha6031 | 20/20 | 8-Client-99937a.trx |

- EP-0062-US-0009-TK-0001-restore-permit — c2b6d7a558ec0acaa12eb81ca06f49383e02b280 · push подтверждён
- EP-0062-US-0009-TK-0002-durable-result — e0b745239f5aecf4baaa681748485a3abd824d85 · push подтверждён
- EP-0062-US-0009-TK-0003-resume-ui — 8e90c328629be6f3c99482466ffcb32bae54e110 · push подтверждён

### EP-0062-US-0009-resume · PASS

AC-01–03. Проверены допустимые и повреждённые миры, старые сценарии, два сбоя before_replace, повтор с новым массивом, неизменность ручной записи, восстановление допуска и security. Raster в памяти не подтверждает нативное окно.

| SHA | Проект | Фильтр | Прошли / всего | TRX |
|---|---|---|---|---|
| 8e90c328629be6f3c99482466ffcb32bae54e110 | Engine | FullyQualifiedName~Dock91Tests\|FullyQualifiedName~Dock81Tests\|FullyQualifiedName~Dock71Tests\|FullyQualifiedName~Dock65Tests\|FullyQualifiedName~AuroraDockTests\|FullyQualifiedName~Ep0050Us0001Tk0003SwitchWorldsTests\|FullyQualifiedName~Ep0050Us0005Tk0004ContinueOwnerTests | 14/14 | 9-Engine-631e64.trx |
| 8e90c328629be6f3c99482466ffcb32bae54e110 | Client | FullyQualifiedName~Dock92Tests\|FullyQualifiedName~Dock93Tests\|FullyQualifiedName~Alpha6012\|FullyQualifiedName~Alpha6021\|FullyQualifiedName~Alpha6031\|FullyQualifiedName~DialogueScreenTests | 30/30 | 9-Client-5e9035.trx |


### EP-0062-US-0006-capture · повтор после ревью · PASS

AC-01–02. Учтён точный радиус захвата на обеих осях и превышение при дробном времени контакта. Пересобраны зависимые сборки. Прежние проверки сохранены.

- [EP-0062-US-0006-TK-0006-capture-boundary](EP-0062-US-0006-capture/EP-0062-US-0006-TK-0006-capture-boundary/EP-0062-US-0006-TK-0006-capture-boundary.md) — ec75dd3e54ef271c5b97a8138f0d8ffdaa00611a · push подтверждён

| SHA | Проект | Фильтр | Прошли / всего | TRX |
|---|---|---|---|---|
| ec75dd3e54ef271c5b97a8138f0d8ffdaa00611a | Client | FullyQualifiedName~Dock62Tests\|FullyQualifiedName~Dock64Tests\|FullyQualifiedName~Alpha6012\|FullyQualifiedName~Alpha6031 | 11/11 | review6-Client-98f320.trx |
| ec75dd3e54ef271c5b97a8138f0d8ffdaa00611a | Engine | FullyQualifiedName~Dock63Tests\|FullyQualifiedName~Dock65Tests\|FullyQualifiedName~AuroraDockTests\|FullyQualifiedName~Ep0053ChapterReviewTests\|FullyQualifiedName~Ep0051Us0005Tk0002Tests | 29/29 | review6-Engine-a10d27.trx |
| ec75dd3e54ef271c5b97a8138f0d8ffdaa00611a | Motion | FullyQualifiedName~Dock61Tests\|FullyQualifiedName~Dock41Tests\|FullyQualifiedName~Dock31Tests | 4/4 | review6-Motion-076d5c.trx |


### EP-0062-US-0009-resume · повтор после ревью · PASS

AC-01–03. Проверены оба пути ввода, перехват пробела при отказе и ошибке записи, восстановление фокуса и обзор кораблей 04 и 05 у крайнего назначения. Повторены связанные наборы US-0001–0008. На растровом кадре в памяти проверены стрелки, подпись C и положение приборов. Нативное окно остаётся у оператора.

- [EP-0062-US-0009-TK-0004-sight-layout](EP-0062-US-0009-resume/EP-0062-US-0009-TK-0004-sight-layout/EP-0062-US-0009-TK-0004-sight-layout.md) — 68f29ce7c355adff439b806c75d2733c6c85de76 · push подтверждён
- [EP-0062-US-0009-TK-0005-storage-input](EP-0062-US-0009-resume/EP-0062-US-0009-TK-0005-storage-input/EP-0062-US-0009-TK-0005-storage-input.md) — 4dfcd1224b46e4295bf44667fb474265771096cd · push подтверждён

| SHA | Проект | Фильтр | Прошли / всего | TRX |
|---|---|---|---|---|
| 4dfcd1224b46e4295bf44667fb474265771096cd | Engine | FullyQualifiedName~Dock91Tests\|FullyQualifiedName~Dock81Tests\|FullyQualifiedName~Dock71Tests\|FullyQualifiedName~Dock65Tests\|FullyQualifiedName~AuroraDockTests\|FullyQualifiedName~Ep0050Us0001Tk0003SwitchWorldsTests\|FullyQualifiedName~Ep0050Us0005Tk0004ContinueOwnerTests | 14/14 | review9-Engine-8b6fce.trx |
| 4dfcd1224b46e4295bf44667fb474265771096cd | Client | FullyQualifiedName~Dock23Tests\|FullyQualifiedName~Dock32Tests\|FullyQualifiedName~Dock33Tests\|FullyQualifiedName~Dock42Tests\|FullyQualifiedName~Dock51Tests\|FullyQualifiedName~Dock52Tests\|FullyQualifiedName~Dock53Tests\|FullyQualifiedName~Dock62Tests\|FullyQualifiedName~Dock72Tests\|FullyQualifiedName~Dock82Tests\|FullyQualifiedName~KeyboardEdgeTrackerTests\|FullyQualifiedName~Dock92Tests\|FullyQualifiedName~Dock93Tests\|FullyQualifiedName~Alpha6012\|FullyQualifiedName~Alpha6021\|FullyQualifiedName~Alpha6031\|FullyQualifiedName~DialogueScreenTests | 76/76 | review9-Client-2ceea4.trx |
| 4dfcd1224b46e4295bf44667fb474265771096cd | Client | FullyQualifiedName~Dock64Tests\|FullyQualifiedName~AuroraDockHintTests\|FullyQualifiedName~Dock11Tests\|FullyQualifiedName~Dock12Tests\|FullyQualifiedName~Alpha5823\|FullyQualifiedName~Alpha5824 | 10/10 | review9-Client-12f623.trx |
| 4dfcd1224b46e4295bf44667fb474265771096cd | Motion | FullyQualifiedName~Dock31Tests\|FullyQualifiedName~Dock41Tests\|FullyQualifiedName~Dock61Tests | 4/4 | review9-Motion-3650c4.trx |
| 4dfcd1224b46e4295bf44667fb474265771096cd | Contracts | FullyQualifiedName~Dock21Tests | 1/1 | review9-Contracts-7838b3.trx |
| 4dfcd1224b46e4295bf44667fb474265771096cd | Engine | FullyQualifiedName~Dock22Tests\|FullyQualifiedName~Dock63Tests\|FullyQualifiedName~Ep0053ChapterReviewTests\|FullyQualifiedName~Ep0051Us0005Tk0002Tests\|FullyQualifiedName~Ep0053Us0021Tk0002Tests | 22/22 | review9-Engine-feb642.trx |

## Проверка документации

До синхронизации в src и tests изменены 52 файла. Проверены сценарий Aurora v2, словари RU/EN, клиент, контракты, общая математика, движок, транспорт и тестовые маршруты. Обновлены 12 документов игры, вход из Board и 11 файлов EP-0062. Карта источников в US-0010-TK-0001. Внешние README, инструкции сборки, инструменты и прежние отчёты не задают нового управления визиром. Исторические срезы оставлены без изменения. Условия выпуска альфы и продуктовая оценка времени пилота отдельно.

По состоянию до публикации проверены 55 Markdown-файлов, 699 относительных ссылок, 10 историй, 30 тикетов и связи ID. Битых путей нет, в Documentation нет посторонних форматов. Программные проверки для изменения только Markdown неприменимы. Graphify обновлён на опубликованном срезе.

### EP-0062-US-0010-documentation · PASS

- EP-0062-US-0010-TK-0001-sync — bdb195e9fef7504cfd061575719878463b3663ea · push подтверждён.
- AC-01. Сверены фактические переходы permit → ручной захват → security → freeport, условия автоматизации, клавиши и формат Save22. Независимое повторное ревью всего diff 49ee0cce9..bdb195e9f подтвердило соответствие документации и закрытие замечаний.
- AC-02. Проверены ID, статусы, карты и публикации. Offline Graphify через tools/graphify/rebuild.py на bdb195e9f. В каталоге запуска сохранены graph-semantic-docking.json и экспорт graph/ по перечню graph/verification.json, включая graph/graph.json, graph/GRAPH_REPORT.md, graph/input-evidence.json и результаты аудита. Проверены хеши экспорта, 3486 исходников, 11 семантических источников и присутствие контракта, движения и визира. 44 442 узла, 115 997 связей. Ноль пропавших файлов, неверных позиций, висячих связей и петель после обработки.
- Ограничения графа. Семантика выборочная, EP-0062 включён отдельным фрагментом. Служебные записи реестра, README документации и JSON локалей не входят в структурное покрытие. Парсер частично разобрал неизменённый ModulePanelLocalizationTests.cs на строке 25. Отсечены 2489 неразрешённых рёбер и 2150 петель, у 6260 ссылочных узлов нет локальной декларации. HTML агрегирован. Граф служит навигации.

## Итоговый тематический прогон

**Готово к визированию оператором.** Приёмка открыта. Проверенный SHA bd7add989b54b344bcd2c2d8d075ecbded9d9a2d. Публикация в origin, https://github.com/SuhilovVitaly/DSS, ветка feature/ep-0062-aurora-manual-docking. Последующий коммит содержит только этот отчёт. Слияние и публикация сборки не выполнялись.

**PASS — 214 выполнено, 214 прошли, 0 упали, 0 пропущено.** После US-0010 заново собраны четыре тестовых проекта Debug, без ошибок и предупреждений. Команды и корень TRX указаны выше. В таблицах PASS выполнены все тесты из столбца «всего», упало и пропущено по нулю. Для исходного сбоя 3-Client-582a90.trx действуют тот же фильтр Client истории 3, конфигурация и команда, выполнены 38, прошли 37, упал 1, пропущено 0. Для воспроизведения разделитель альтернатив в фильтре — вертикальная черта без экранирования Markdown. Переменные TEMP, TMP и DSS_VALIDATION_ROOT указывают на каталог запуска, DSS_CLIENT_OUTPUT на build/bin/DeepSpaceSaga.Client/debug в нём.

| SHA | Проект | Фильтр | Прошли / всего | TRX |
|---|---|---|---|---|
| bd7add989b54b344bcd2c2d8d075ecbded9d9a2d | Engine | FullyQualifiedName~Dock22Tests\|FullyQualifiedName~Dock63Tests\|FullyQualifiedName~Dock65Tests\|FullyQualifiedName~Dock71Tests\|FullyQualifiedName~Dock81Tests\|FullyQualifiedName~Dock91Tests\|FullyQualifiedName~AuroraDockTests\|FullyQualifiedName~Ep0053ChapterReviewTests\|FullyQualifiedName~Ep0051Us0005Tk0002Tests\|FullyQualifiedName~Ep0053Us0021Tk0002Tests\|FullyQualifiedName~Ep0050Us0001Tk0003SwitchWorldsTests\|FullyQualifiedName~Ep0050Us0005Tk0004ContinueOwnerTests\|FullyQualifiedName~DeepSpaceSaga.Engine.Tests.DialogueTests\|FullyQualifiedName~Ep0053Us0020Tk0003Tests\|FullyQualifiedName~Ep0055Us0018Tk0002Tests\|FullyQualifiedName~Ep0055Us0014Tk0005Tests\|FullyQualifiedName~DockCommandTests\|FullyQualifiedName~DialogueEffectTests\|FullyQualifiedName~OrbitalDockingDepartureTests\|FullyQualifiedName~Ep0050Us0009Tk0001DockFixtureTests | 83/83 | final-Engine-9f5372.trx |
| bd7add989b54b344bcd2c2d8d075ecbded9d9a2d | Contracts | FullyQualifiedName~Dock21Tests\|FullyQualifiedName~DialogueContractTests | 2/2 | final-Contracts-f8a386.trx |
| bd7add989b54b344bcd2c2d8d075ecbded9d9a2d | Motion | FullyQualifiedName~Dock31Tests\|FullyQualifiedName~Dock41Tests\|FullyQualifiedName~Dock61Tests | 4/4 | final-Motion-0e229c.trx |
| bd7add989b54b344bcd2c2d8d075ecbded9d9a2d | Client | FullyQualifiedName~Dock11Tests\|FullyQualifiedName~Dock12Tests\|FullyQualifiedName~Dock23Tests\|FullyQualifiedName~Dock32Tests\|FullyQualifiedName~Dock33Tests\|FullyQualifiedName~Dock42Tests\|FullyQualifiedName~Dock51Tests\|FullyQualifiedName~Dock52Tests\|FullyQualifiedName~Dock53Tests\|FullyQualifiedName~Dock62Tests\|FullyQualifiedName~Dock64Tests\|FullyQualifiedName~Dock72Tests\|FullyQualifiedName~Dock82Tests\|FullyQualifiedName~Dock92Tests\|FullyQualifiedName~Dock93Tests\|FullyQualifiedName~AuroraDockHintTests\|FullyQualifiedName~Alpha5823\|FullyQualifiedName~Alpha5824\|FullyQualifiedName~KeyboardEdgeTrackerTests\|FullyQualifiedName~Alpha6012\|FullyQualifiedName~Alpha6031\|FullyQualifiedName~Alpha6021\|FullyQualifiedName~DialogueScreenTests\|FullyQualifiedName~DockingTutorialTests\|FullyQualifiedName~ComicDialogueTests\|FullyQualifiedName~DialogueIntegrationTests\|FullyQualifiedName~DockingZoneTests\|FullyQualifiedName~GameSessionDockingRequestTests\|FullyQualifiedName~GameSessionDockAutoOpenTests | 125/125 | final-Client-b7559a.trx |

### Покрытие и ревью

В итоговых TRX найдены все 25 именованных проверок из таблицы критериев, регрессии CaptureRadiusIncludesExactIntersection и PendingCancelBlocksNativeManeuversAndFocusResume. Для каждой строки AC выше действуют результаты её истории и одноимённой проверки итогового прогона. Все выбранные фильтры дали тесты.

| Истории | Совместная проверка | Что остаётся оператору |
|---|---|---|
| 1–2 | RU/EN, урок на карте, отказ и повтор, сериализация, назначение, видимость шести шлюзов | Понятность первого вызова и маркировки |
| 3–5 | Общая математика Motion, разбиение времени, все скорости вращения, удержание, шаги, ползунок, подсказки и прогноз | Реальные клавиатура, мышь, раскладки, масштаб и фокус |
| 6–7 | Первый контакт, захват и удар, отзыв старой попытки, отказ и повтор, платёж, сюжет, полный маршрут первой главы | Эффект удара, звук если применим, читаемость замков |
| 8–9 | Возврат, разрешение компьютеру, загрузка старых слотов, ошибка записи, защита от повтора, непрерывность сессии | Продолжение в окне, возврат из меню |
| 10 | Сверка 55 файлов, 700 путей с итоговой ссылкой US-0010, Graphify и публикации | Виза на переданную версию |

Ревью 49ee0cce9..7005b5928 выявило ошибку на границе 0,42 м, закрытые приборами корабли и обход блокировки ввода при записи. Исправления US-0006-TK-0006 и US-0009-TK-0004/0005 проверены повторными наборами 44 и 127 тестов. US-0003-TK-0004 устранил сравнение разных дистанций в тесте проекции. Независимый ревьюер закрыл все три замечания на bdb195e9f. После него изменены только отчёты в Board. Проверка совокупного diff подтвердила разделение ответственности. Contracts передаёт допуск и импульсы, Motion вычисляет пересечение, Engine владеет назначением, проверкой и расчётом, LocalClient удерживает результат до записи, Client показывает прогноз и подтверждённый этап.

Глобальный прогон, длительные серии seed, калибровка экономики и замеры производительности не входят в критерии. Нативное окно и продуктовая оценка — NOT RUN, оператор. Агент игру не запускал. Для осмотра по сценарию выше использовать изолированный профиль и проверенный меньший монитор. Отметить длительность до захвата, число попыток и место запроса помощи. После удара не должно быть ущерба или списания, после загрузки до контакта ожидается готовность с тем же шлюзом, после захвата — один визит. CI и релиз не проверялись.

## Служебные коммиты

Коммиты 30 тикетов приведены отдельно выше. Ниже перечислены все остальные коммиты до публикации итогового отчёта. Для каждого проверено присутствие в истории опубликованной ветки.

| Назначение | SHA | Push |
|---|---|---|
| EP-0062: record approval, scope, coverage and publication baseline | 2d06b97b8be814baccb10c931fd8b0e6e3073c94 | подтверждён |
| EP-0062-US-0001-port-guidance проверка и ревью | 1a454a93d797eb8cdd6eacc14c0dce3f7ebe97ac | подтверждён |
| EP-0062-US-0002-assigned-airlock проверка и ревью | 22f0360f2a54982e4ab0165be31b3caf3faa7d67 | подтверждён |
| EP-0062-US-0003-translation проверка и ревью | d99afc3960a59a5ddc7539b0a7394b541a3cd6c4 | подтверждён |
| EP-0062-US-0004-roll-match проверка и ревью | 7727d0365fdae18eea27c7c5a85d6d3ce2f2a62a | подтверждён |
| EP-0062-US-0005-flight-guidance проверка и ревью | fce1fc8f1b771daea214a59a0888371d5064a0de | подтверждён |
| EP-0062-US-0006-capture проверка и ревью | e2da05a5947d954f9c522cc7d126e0e5fa90db1e | подтверждён |
| EP-0062-US-0007-failed-approach проверка и ревью | fef8c4f68930c538d2ea5bcee95e0175f8640e4e | подтверждён |
| EP-0062-US-0008-return-assist проверка и ревью | 6f49da21f23ef77fcb5c406a88c805e9d3c1a422 | подтверждён |
| EP-0062-US-0009-resume проверка и ревью | 7005b5928327a2c3670f1f46d15c1f14faccaf4c | подтверждён |
| EP-0062-US-0006-capture повторная проверка после ревью | 9c89303e4b128e5f6c8688b31d5fb4605e4587f0 | подтверждён |
| EP-0062-US-0009-resume повторная проверка после ревью | 31da69ea068391ee6221ef3dbca92898f66a9819 | подтверждён |
| EP-0062-US-0010-documentation Проверка документации, навигации и графа | bd7add989b54b344bcd2c2d8d075ecbded9d9a2d | подтверждён |
