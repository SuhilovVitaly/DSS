# EP-0055 · Исполнение

База origin/main 3a0fdc7543bf8af4c6a2425db2908d1accdbb28f. Ветка origin/feature/ep-0055-navigation-commands. 17 декабря 2026.

Поручение — «Давай приступим к реализации эпика 55. Выполни его полностью.» Проверки выполняются после публикации истории. Игра и визуальная приёмка — NOT RUN, оператор. EP-0056 отдельно.

## Покрытие

Ожидаемый результат и сценарий осмотра заданы соответствующим AC в истории. Для каждой строки использовать перечисленные тесты тикета в его test_project. Проектные имена сверять с результатом TRX. Результаты по версиям приведены ниже. Исправления без новых методов проверяются повтором набора своей истории.

| История | Тикет | Критерии | Именованные проверки |
|---|---|---|---|
| [US-0001](EP-0055-US-0001-orders/EP-0055-US-0001-orders.md) | [TK-0001](EP-0055-US-0001-orders/EP-0055-US-0001-TK-0001-flight-dto/EP-0055-US-0001-TK-0001-flight-dto.md) | AC-1, AC-2, AC-3, AC-4 | RequestRoundTrip, MissingFieldsKeepLegacyShape, StateSeparatesRefusal, SingleIntentContract |
| [US-0001](EP-0055-US-0001-orders/EP-0055-US-0001-orders.md) | [TK-0002](EP-0055-US-0001-orders/EP-0055-US-0001-TK-0002-flight-catalog/EP-0055-US-0001-TK-0002-flight-catalog.md) | AC-1, AC-3, AC-4 | EngineOwnsFlightOrder, LegacyIdsOnce, LocaleKeysPaired, SingleIntentLabels |
| [US-0001](EP-0055-US-0001-orders/EP-0055-US-0001-orders.md) | [TK-0003](EP-0055-US-0001-orders/EP-0055-US-0001-TK-0003-orders/EP-0055-US-0001-TK-0003-orders.md) | AC-1, AC-2, AC-3, AC-4 | RejectBLeavesA, CancelMidTurn, DuplicateHasOneEffect, SingleIntentEngine |
| [US-0001](EP-0055-US-0001-orders/EP-0055-US-0001-orders.md) | [TK-0004](EP-0055-US-0001-orders/EP-0055-US-0001-TK-0004-persist/EP-0055-US-0001-TK-0004-persist.md) | AC-1, AC-2, AC-3, AC-4 | PendingAppliedOnce, SaveMidTurn, RejectedStateIsAtomic, SingleIntentEngine |
| [US-0001](EP-0055-US-0001-orders/EP-0055-US-0001-orders.md) | [TK-0005](EP-0055-US-0001-orders/EP-0055-US-0001-TK-0005-card/EP-0055-US-0001-TK-0005-card.md) | AC-1, AC-2, AC-3, AC-4 | SelectionDoesNotRetarget, StaleCancelIgnored, PendingIsNotSuccess, SingleIntentView |
| [US-0001](EP-0055-US-0001-orders/EP-0055-US-0001-orders.md) | [TK-0006](EP-0055-US-0001-orders/EP-0055-US-0001-TK-0006-atomic-flight-input/EP-0055-US-0001-TK-0006-atomic-flight-input.md) | AC-1, AC-3 | RejectForeignParameters, LostDestinationAfterEscape |
| [US-0001](EP-0055-US-0001-orders/EP-0055-US-0001-orders.md) | [TK-0007](EP-0055-US-0001-orders/EP-0055-US-0001-TK-0007-map-only/EP-0055-US-0001-TK-0007-map-only.md) | AC-1, AC-3 | MapOnlyPreservesGeography |
| [US-0001](EP-0055-US-0001-orders/EP-0055-US-0001-orders.md) | [TK-0008](EP-0055-US-0001-orders/EP-0055-US-0001-TK-0008-cancelled-receipt/EP-0055-US-0001-TK-0008-cancelled-receipt.md) | AC-1, AC-3 | CancelledBeforeFirstFrame |
| [US-0002](EP-0055-US-0002-axes/EP-0055-US-0002-axes.md) | [TK-0001](EP-0055-US-0002-axes/EP-0055-US-0002-TK-0001-axes/EP-0055-US-0002-TK-0001-axes.md) | AC-1, AC-2, AC-3, AC-4 | FreezeCourseWhileAccelerating, FreezeSpeedWhileTurning, StepAndRepeat, ReleaseAfterReplacement, AxesAfterFocusEngine |
| [US-0002](EP-0055-US-0002-axes/EP-0055-US-0002-axes.md) | [TK-0002](EP-0055-US-0002-axes/EP-0055-US-0002-TK-0002-keys/EP-0055-US-0002-TK-0002-keys.md) | AC-1, AC-2, AC-3, AC-4 | StepDoesNotRepeat, ShiftAndOppositeKeys, BlurClearsOnlyHeldInput, AxesAfterFocusView |
| [US-0002](EP-0055-US-0002-axes/EP-0055-US-0002-axes.md) | [TK-0003](EP-0055-US-0002-axes/EP-0055-US-0002-TK-0003-step-time/EP-0055-US-0002-TK-0003-step-time.md) | AC-2 | Повтор набора истории |
| [US-0002](EP-0055-US-0002-axes/EP-0055-US-0002-axes.md) | [TK-0004](EP-0055-US-0002-axes/EP-0055-US-0002-TK-0004-repeat-latch/EP-0055-US-0002-TK-0004-repeat-latch.md) | AC-3 | ShiftAfterRoute |
| [US-0003](EP-0055-US-0003-speed/EP-0055-US-0003-speed.md) | [TK-0001](EP-0055-US-0003-speed/EP-0055-US-0003-TK-0001-speed-plan/EP-0055-US-0003-TK-0001-speed-plan.md) | AC-1, AC-2, AC-3, AC-4 | ReachSixHundred, ThenTwoHundred, StopEqualsZero, RejectInvalidSpeed, StopMaxParityMotion |
| [US-0003](EP-0055-US-0003-speed/EP-0055-US-0003-speed.md) | [TK-0002](EP-0055-US-0003-speed/EP-0055-US-0003-TK-0002-execute-setspeed/EP-0055-US-0003-TK-0002-execute-setspeed.md) | AC-1, AC-2, AC-3, AC-4 | StopAtRestIsFree, SpeedKeepsTurn, PowerLossInterrupts, StopMaxParityEngine |
| [US-0003](EP-0055-US-0003-speed/EP-0055-US-0003-speed.md) | [TK-0003](EP-0055-US-0003-speed/EP-0055-US-0003-TK-0003-labels/EP-0055-US-0003-TK-0003-labels.md) | AC-1, AC-2, AC-3, AC-4 | LocalizedLabelsAndUnits, ReasonKeysAndArgumentsMatch, StopMaxParityLabels |
| [US-0003](EP-0055-US-0003-speed/EP-0055-US-0003-speed.md) | [TK-0004](EP-0055-US-0003-speed/EP-0055-US-0003-TK-0004-show-setspeed/EP-0055-US-0003-TK-0004-show-setspeed.md) | AC-1, AC-2, AC-3, AC-4 | SpeedInputBounds, StopSendsZero, BrakeStillAvailable, StopMaxParityView |
| [US-0004](EP-0055-US-0004-pass/EP-0055-US-0004-pass.md) | [TK-0001](EP-0055-US-0004-pass/EP-0055-US-0004-TK-0001-passage/EP-0055-US-0004-TK-0001-passage.md) | AC-1, AC-2, AC-4 | StraightAndLateral, ClosePointBehind, TangentAndLongStep, PassEntryParityMotion |
| [US-0004](EP-0055-US-0004-pass/EP-0055-US-0004-pass.md) | [TK-0002](EP-0055-US-0004-pass/EP-0055-US-0004-TK-0002-legacy-pass/EP-0055-US-0004-TK-0002-legacy-pass.md) | AC-1, AC-2, AC-3, AC-4 | OrbitPassesOnce, RedirectFromPose, RestoreLegacyOrbit, PassEntryParityEngine |
| [US-0004](EP-0055-US-0004-pass/EP-0055-US-0004-pass.md) | [TK-0003](EP-0055-US-0004-pass/EP-0055-US-0004-TK-0003-pass-labels/EP-0055-US-0004-TK-0003-pass-labels.md) | AC-1, AC-3, AC-4 | LegacyOrbitIdStable, PassLabelsDistinct, PassEntryParityLabels |
| [US-0004](EP-0055-US-0004-pass/EP-0055-US-0004-pass.md) | [TK-0004](EP-0055-US-0004-pass/EP-0055-US-0004-TK-0004-pass-input/EP-0055-US-0004-TK-0004-pass-input.md) | AC-1, AC-2, AC-3, AC-4 | CtrlClickSendsOrbit, RestNeedsSpeed, JournalUsesWorldPoint, PassEntryParityView |
| [US-0005](EP-0055-US-0005-goto/EP-0055-US-0005-goto.md) | [TK-0001](EP-0055-US-0005-goto/EP-0055-US-0005-TK-0001-arrival-plan/EP-0055-US-0005-TK-0001-arrival-plan.md) | AC-1, AC-2, AC-3, AC-4 | StartAtRest, StopInsideTolerance, TooShortForBraking, ExplicitCentreMotion |
| [US-0005](EP-0055-US-0005-goto/EP-0055-US-0005-goto.md) | [TK-0002](EP-0055-US-0005-goto/EP-0055-US-0005-TK-0002-execute-goto/EP-0055-US-0005-TK-0002-execute-goto.md) | AC-1, AC-2, AC-3, AC-4 | StayStoppedForMinute, HighSpeedPassIsNotArrival, ShuttleRunsDry, ExplicitCentreEngine |
| [US-0005](EP-0055-US-0005-goto/EP-0055-US-0005-goto.md) | [TK-0003](EP-0055-US-0005-goto/EP-0055-US-0005-TK-0003-labels/EP-0055-US-0005-TK-0003-labels.md) | AC-1, AC-2, AC-3, AC-4 | LocalizedLabelsAndUnits, ReasonKeysAndArgumentsMatch, ExplicitCentreLabels |
| [US-0005](EP-0055-US-0005-goto/EP-0055-US-0005-goto.md) | [TK-0004](EP-0055-US-0005-goto/EP-0055-US-0005-TK-0004-show-goto/EP-0055-US-0005-TK-0004-show-goto.md) | AC-1, AC-2, AC-3, AC-4 | ObjectPointIsFrozen, PreviewGoAround, RefusalLeavesDraft, ExplicitCentreView |
| [US-0006](EP-0055-US-0006-align/EP-0055-US-0006-align.md) | [TK-0001](EP-0055-US-0006-align/EP-0055-US-0006-TK-0001-bearing-plan/EP-0055-US-0006-TK-0001-bearing-plan.md) | AC-1, AC-2, AC-3, AC-4 | RightVersusUp, WrapAndHalfTurn, NoBearingAtCoincidence, AngleInputMotion |
| [US-0006](EP-0055-US-0006-align/EP-0055-US-0006-align.md) | [TK-0002](EP-0055-US-0006-align/EP-0055-US-0006-TK-0002-execute-alignto/EP-0055-US-0006-TK-0002-execute-alignto.md) | AC-1, AC-2, AC-3, AC-4 | AlignWithoutThrust, TargetMovesDuringTurn, LostOrCoincidentTarget, AngleInputEngine |
| [US-0006](EP-0055-US-0006-align/EP-0055-US-0006-align.md) | [TK-0003](EP-0055-US-0006-align/EP-0055-US-0006-TK-0003-labels/EP-0055-US-0006-TK-0003-labels.md) | AC-1, AC-2, AC-3, AC-4 | LocalizedLabelsAndUnits, ReasonKeysAndArgumentsMatch, AngleInputLabels |
| [US-0006](EP-0055-US-0006-align/EP-0055-US-0006-align.md) | [TK-0004](EP-0055-US-0006-align/EP-0055-US-0006-TK-0004-show-alignto/EP-0055-US-0006-TK-0004-show-alignto.md) | AC-1, AC-2, AC-3, AC-4 | BearingAndHeadingHaveDifferentArrows, UndefinedTargetReason, AngleInputView |
| [US-0007](EP-0055-US-0007-match/EP-0055-US-0007-match.md) | [TK-0001](EP-0055-US-0007-match/EP-0055-US-0007-TK-0001-velocity-plan/EP-0055-US-0007-TK-0001-velocity-plan.md) | AC-1, AC-2, AC-3, AC-4 | OppositeVelocities, MovingTangent, StaticTarget, TooFast, TutorialModesMotion |
| [US-0007](EP-0055-US-0007-match/EP-0055-US-0007-match.md) | [TK-0002](EP-0055-US-0007-match/EP-0055-US-0007-TK-0002-execute-matchvelocity/EP-0055-US-0007-TK-0002-execute-matchvelocity.md) | AC-1, AC-2, AC-3, AC-4 | PartialSyncPreserved, MatchAtSameTime, UnreachableNeverDocks, TutorialModesEngine |
| [US-0007](EP-0055-US-0007-match/EP-0055-US-0007-match.md) | [TK-0003](EP-0055-US-0007-match/EP-0055-US-0007-TK-0003-labels/EP-0055-US-0007-TK-0003-labels.md) | AC-1, AC-2, AC-3, AC-4 | LocalizedLabelsAndUnits, ReasonKeysAndArgumentsMatch, TutorialModesLabels |
| [US-0007](EP-0055-US-0007-match/EP-0055-US-0007-match.md) | [TK-0004](EP-0055-US-0007-match/EP-0055-US-0007-TK-0004-show-matchvelocity/EP-0055-US-0007-TK-0004-show-matchvelocity.md) | AC-1, AC-2, AC-3, AC-4 | SingleAxisVersusBoth, ResidualChanges, NoDockOnCompletion, TutorialModesView |
| [US-0007](EP-0055-US-0007-match/EP-0055-US-0007-match.md) | [TK-0005](EP-0055-US-0007-match/EP-0055-US-0007-TK-0005-dock-regression/EP-0055-US-0007-TK-0005-dock-regression.md) | AC-2 | Повтор набора истории |
| [US-0023](EP-0055-US-0023-cruise-limit/EP-0055-US-0023-cruise-limit.md) | [TK-0001](EP-0055-US-0023-cruise-limit/EP-0055-US-0023-TK-0001-plan/EP-0055-US-0023-TK-0001-plan.md) | AC-1, AC-2, AC-3 | AbsoluteOrPercent, LowerWhileMoving, FixedPassConflict |
| [US-0023](EP-0055-US-0023-cruise-limit/EP-0055-US-0023-cruise-limit.md) | [TK-0002](EP-0055-US-0023-cruise-limit/EP-0055-US-0023-TK-0002-execute/EP-0055-US-0023-TK-0002-execute.md) | AC-1, AC-2, AC-3 | ProfileChange, StaleEdit, PreservedIntent |
| [US-0023](EP-0055-US-0023-cruise-limit/EP-0055-US-0023-cruise-limit.md) | [TK-0003](EP-0055-US-0023-cruise-limit/EP-0055-US-0023-TK-0003-labels/EP-0055-US-0023-TK-0003-labels.md) | AC-1, AC-2, AC-3 | LocalizedInputs, ResultKeysMatch, ReasonPlaceholdersMatch |
| [US-0023](EP-0055-US-0023-cruise-limit/EP-0055-US-0023-cruise-limit.md) | [TK-0004](EP-0055-US-0023-cruise-limit/EP-0055-US-0023-TK-0004-view/EP-0055-US-0023-TK-0004-view.md) | AC-1, AC-2, AC-3 | PercentPreview, LowerCeilingWithoutStop, FixedPassReason |
| [US-0023](EP-0055-US-0023-cruise-limit/EP-0055-US-0023-cruise-limit.md) | [TK-0005](EP-0055-US-0023-cruise-limit/EP-0055-US-0023-TK-0005-cap-phase/EP-0055-US-0023-TK-0005-cap-phase.md) | AC-2 | Повтор набора истории |
| [US-0009](EP-0055-US-0009-intercept/EP-0055-US-0009-intercept.md) | [TK-0001](EP-0055-US-0009-intercept/EP-0055-US-0009-TK-0001-meeting-plan/EP-0055-US-0009-TK-0001-meeting-plan.md) | AC-1, AC-2, AC-3, AC-4 | CrossingFromRest, BetweenSamples, HorizonIsNotImpossible, EarlierContactMotion |
| [US-0009](EP-0055-US-0009-intercept/EP-0055-US-0009-intercept.md) | [TK-0002](EP-0055-US-0009-intercept/EP-0055-US-0009-TK-0002-execute-intercept/EP-0055-US-0009-TK-0002-execute-intercept.md) | AC-1, AC-2, AC-3, AC-4 | CrossAndSeparate, ReplanOnTurn, LossOrHorizonStops, EarlierContactEngine |
| [US-0009](EP-0055-US-0009-intercept/EP-0055-US-0009-intercept.md) | [TK-0003](EP-0055-US-0009-intercept/EP-0055-US-0009-TK-0003-labels/EP-0055-US-0009-TK-0003-labels.md) | AC-1, AC-2, AC-3, AC-4 | LocalizedLabelsAndUnits, ReasonKeysAndArgumentsMatch, EarlierContactLabels |
| [US-0009](EP-0055-US-0009-intercept/EP-0055-US-0009-intercept.md) | [TK-0004](EP-0055-US-0009-intercept/EP-0055-US-0009-TK-0004-show-intercept/EP-0055-US-0009-TK-0004-show-intercept.md) | AC-1, AC-2, AC-3, AC-4 | MarkerChangesOnTurn, HorizonReason, ContactLossClearsMarker, EarlierContactView |
| [US-0009](EP-0055-US-0009-intercept/EP-0055-US-0009-intercept.md) | [TK-0005](EP-0055-US-0009-intercept/EP-0055-US-0009-TK-0005-immediate-capture/EP-0055-US-0009-TK-0005-immediate-capture.md) | AC-4 | Повтор набора истории |
| [US-0011](EP-0055-US-0011-distance/EP-0055-US-0011-distance.md) | [TK-0001](EP-0055-US-0011-distance/EP-0055-US-0011-TK-0001-range-plan/EP-0055-US-0011-TK-0001-range-plan.md) | AC-1, AC-2, AC-4 | FromTwoAndEight, HysteresisAtFive, HeadingOnlyChange, FreePositionMotion |
| [US-0011](EP-0055-US-0011-distance/EP-0055-US-0011-distance.md) | [TK-0002](EP-0055-US-0011-distance/EP-0055-US-0011-TK-0002-execute-keepdistance/EP-0055-US-0011-TK-0002-execute-keepdistance.md) | AC-1, AC-2, AC-3, AC-4 | HoldForSixtySeconds, MovingCenter, CancelOrLoseTarget, FreePositionEngine |
| [US-0011](EP-0055-US-0011-distance/EP-0055-US-0011-distance.md) | [TK-0003](EP-0055-US-0011-distance/EP-0055-US-0011-TK-0003-labels/EP-0055-US-0011-TK-0003-labels.md) | AC-1, AC-2, AC-3, AC-4 | LocalizedLabelsAndUnits, ReasonKeysAndArgumentsMatch, FreePositionLabels |
| [US-0011](EP-0055-US-0011-distance/EP-0055-US-0011-distance.md) | [TK-0004](EP-0055-US-0011-distance/EP-0055-US-0011-TK-0004-show-keepdistance/EP-0055-US-0011-TK-0004-show-keepdistance.md) | AC-1, AC-2, AC-3, AC-4 | RangeBand, ActiveAfterEntry, TargetLockAndError, FreePositionView |
| [US-0012](EP-0055-US-0012-follow/EP-0055-US-0012-follow.md) | [TK-0001](EP-0055-US-0012-follow/EP-0055-US-0012-TK-0001-formation-plan/EP-0055-US-0012-TK-0001-formation-plan.md) | AC-1, AC-2, AC-4 | JoinFromRest, FollowTurn, StopAndRestart, AsternSwitchMotion |
| [US-0012](EP-0055-US-0012-follow/EP-0055-US-0012-follow.md) | [TK-0002](EP-0055-US-0012-follow/EP-0055-US-0012-TK-0002-execute-follow/EP-0055-US-0012-TK-0002-execute-follow.md) | AC-1, AC-2, AC-3, AC-4 | LeaderChangesSpeed, MissingHeading, UnreachableAndManualCancel, AsternSwitchEngine |
| [US-0012](EP-0055-US-0012-follow/EP-0055-US-0012-follow.md) | [TK-0003](EP-0055-US-0012-follow/EP-0055-US-0012-TK-0003-labels/EP-0055-US-0012-TK-0003-labels.md) | AC-1, AC-2, AC-3, AC-4 | LocalizedLabelsAndUnits, ReasonKeysAndArgumentsMatch, AsternSwitchLabels |
| [US-0012](EP-0055-US-0012-follow/EP-0055-US-0012-follow.md) | [TK-0004](EP-0055-US-0012-follow/EP-0055-US-0012-TK-0004-show-follow/EP-0055-US-0012-TK-0004-show-follow.md) | AC-1, AC-2, AC-3, AC-4 | AftMarker, FallbackOffer, ManualOverrideDoesNotResume, AsternSwitchView |
| [US-0013](EP-0055-US-0013-circle/EP-0055-US-0013-circle.md) | [TK-0001](EP-0055-US-0013-circle/EP-0055-US-0013-TK-0001-orbit-limit/EP-0055-US-0013-TK-0001-orbit-limit.md) | AC-2, AC-3, AC-5 | StaticLimit, MovingCenterWorldBounds, NoFeasibleSpeed, CircleModeMotion |
| [US-0013](EP-0055-US-0013-circle/EP-0055-US-0013-circle.md) | [TK-0002](EP-0055-US-0013-circle/EP-0055-US-0013-TK-0002-orbit-plan/EP-0055-US-0013-TK-0002-orbit-plan.md) | AC-1, AC-2, AC-3, AC-4, AC-5 | BothSidesInsideOutside, OverspeedEntry, MovingCircle, NoTeleport, CircleModeMotion |
| [US-0013](EP-0055-US-0013-circle/EP-0055-US-0013-circle.md) | [TK-0003](EP-0055-US-0013-circle/EP-0055-US-0013-TK-0003-execute-orbitobject/EP-0055-US-0013-TK-0003-execute-orbitobject.md) | AC-1, AC-2, AC-3, AC-4, AC-5 | BrakeToMaximum, RecheckMidOrbit, StillCirclingAfterLap, ImpossibleOrLost, CircleModeEngine |
| [US-0013](EP-0055-US-0013-circle/EP-0055-US-0013-circle.md) | [TK-0004](EP-0055-US-0013-circle/EP-0055-US-0013-TK-0004-labels/EP-0055-US-0013-TK-0004-labels.md) | AC-1, AC-2, AC-3, AC-4, AC-5 | LocalizedLabelsAndUnits, ReasonKeysAndArgumentsMatch, CircleModeLabels |
| [US-0013](EP-0055-US-0013-circle/EP-0055-US-0013-circle.md) | [TK-0005](EP-0055-US-0013-circle/EP-0055-US-0013-TK-0005-show-orbitobject/EP-0055-US-0013-TK-0005-show-orbitobject.md) | AC-1, AC-2, AC-3, AC-4, AC-5 | RadiusAndSide, BrakingBeforeEntry, UnavailableOrbitClears, CircleModeView |
| [US-0013](EP-0055-US-0013-circle/EP-0055-US-0013-circle.md) | [TK-0006](EP-0055-US-0013-circle/EP-0055-US-0013-TK-0006-limit-time/EP-0055-US-0013-TK-0006-limit-time.md) | AC-3 | Повтор набора истории |
| [US-0014](EP-0055-US-0014-dock/EP-0055-US-0014-dock.md) | [TK-0001](EP-0055-US-0014-dock/EP-0055-US-0014-TK-0001-dock-plan/EP-0055-US-0014-TK-0001-dock-plan.md) | AC-1, AC-2, AC-4 | DepartFromRest, InsideZoneSkipApproach, OrbitalArrival, OnePortRequestMotion |
| [US-0014](EP-0055-US-0014-dock/EP-0055-US-0014-dock.md) | [TK-0002](EP-0055-US-0014-dock/EP-0055-US-0014-TK-0002-execute-autodock/EP-0055-US-0014-TK-0002-execute-autodock.md) | AC-1, AC-2, AC-3, AC-4 | InsideAndBoundary, WrongDestinationOrBase, RejectedOnce, OwnerConsent, OnePortRequestEngine |
| [US-0014](EP-0055-US-0014-dock/EP-0055-US-0014-dock.md) | [TK-0003](EP-0055-US-0014-dock/EP-0055-US-0014-TK-0003-labels/EP-0055-US-0014-TK-0003-labels.md) | AC-1, AC-2, AC-3, AC-4 | LocalizedLabelsAndUnits, ReasonKeysAndArgumentsMatch, OnePortRequestLabels |
| [US-0014](EP-0055-US-0014-dock/EP-0055-US-0014-dock.md) | [TK-0004](EP-0055-US-0014-dock/EP-0055-US-0014-TK-0004-show-autodock/EP-0055-US-0014-TK-0004-show-autodock.md) | AC-1, AC-2, AC-3, AC-4 | ManualFirstDock, OperatorDeclines, OneRequestOnly, OnePortRequestView |
| [US-0014](EP-0055-US-0014-dock/EP-0055-US-0014-dock.md) | [TK-0005](EP-0055-US-0014-dock/EP-0055-US-0014-TK-0005-aurora-bridge/EP-0055-US-0014-TK-0005-aurora-bridge.md) | AC-1, AC-2, AC-3, AC-4 | BoundaryReady, LegacyAutoDockOnce, PermitAfterLoad, FirstManualThenAuto |
| [US-0014](EP-0055-US-0014-dock/EP-0055-US-0014-dock.md) | [TK-0006](EP-0055-US-0014-dock/EP-0055-US-0014-TK-0006-ai-owner/EP-0055-US-0014-TK-0006-ai-owner.md) | AC-2 | Повтор набора истории |
| [US-0014](EP-0055-US-0014-dock/EP-0055-US-0014-dock.md) | [TK-0007](EP-0055-US-0014-dock/EP-0055-US-0014-TK-0007-hostile-port/EP-0055-US-0014-TK-0007-hostile-port.md) | AC-2 | Повтор набора истории |
| [US-0019](EP-0055-US-0019-rendezvous/EP-0055-US-0019-rendezvous.md) | [TK-0001](EP-0055-US-0019-rendezvous/EP-0055-US-0019-TK-0001-plan/EP-0055-US-0019-TK-0001-plan.md) | AC-1, AC-2, AC-3 | ZoneOrOffset, CrossingIsNotArrival, SearchBudget |
| [US-0019](EP-0055-US-0019-rendezvous/EP-0055-US-0019-rendezvous.md) | [TK-0002](EP-0055-US-0019-rendezvous/EP-0055-US-0019-TK-0002-execute/EP-0055-US-0019-TK-0002-execute.md) | AC-1, AC-2, AC-3 | ObjectiveRadius, VelocityRequired, LostContact |
| [US-0019](EP-0055-US-0019-rendezvous/EP-0055-US-0019-rendezvous.md) | [TK-0003](EP-0055-US-0019-rendezvous/EP-0055-US-0019-TK-0003-labels/EP-0055-US-0019-TK-0003-labels.md) | AC-1, AC-2, AC-3 | LocalizedInputs, ResultKeysMatch, ReasonPlaceholdersMatch |
| [US-0019](EP-0055-US-0019-rendezvous/EP-0055-US-0019-rendezvous.md) | [TK-0004](EP-0055-US-0019-rendezvous/EP-0055-US-0019-TK-0004-view/EP-0055-US-0019-TK-0004-view.md) | AC-1, AC-2, AC-3 | RadiusPicker, MeetingVsFast, LostPreview |
| [US-0019](EP-0055-US-0019-rendezvous/EP-0055-US-0019-rendezvous.md) | [TK-0005](EP-0055-US-0019-rendezvous/EP-0055-US-0019-TK-0005-beacon-zone/EP-0055-US-0019-TK-0005-beacon-zone.md) | AC-1 | Повтор набора истории |
| [US-0015](EP-0055-US-0015-waypoints/EP-0055-US-0015-waypoints.md) | [TK-0001](EP-0055-US-0015-waypoints/EP-0055-US-0015-TK-0001-route-plan/EP-0055-US-0015-TK-0001-route-plan.md) | AC-1, AC-2, AC-4 | RepeatedPointInOrder, FutureCrossingIgnored, AllFiveEndModes, FinalActionMotion |
| [US-0015](EP-0055-US-0015-waypoints/EP-0055-US-0015-waypoints.md) | [TK-0002](EP-0055-US-0015-waypoints/EP-0055-US-0015-TK-0002-execute-waypoints/EP-0055-US-0015-TK-0002-execute-waypoints.md) | AC-1, AC-2, AC-3, AC-4 | InvalidRouteAtomic, LongStepInOrder, PauseSaveResume, CancelClears, FinalActionEngine |
| [US-0015](EP-0055-US-0015-waypoints/EP-0055-US-0015-waypoints.md) | [TK-0003](EP-0055-US-0015-waypoints/EP-0055-US-0015-TK-0003-route/EP-0055-US-0015-TK-0003-route.md) | AC-1, AC-3, AC-4 | AddDragReorder, RemoveClearRejectSeventeen, ConfirmOnce, FinalActionView |
| [US-0015](EP-0055-US-0015-waypoints/EP-0055-US-0015-waypoints.md) | [TK-0004](EP-0055-US-0015-waypoints/EP-0055-US-0015-TK-0004-labels/EP-0055-US-0015-TK-0004-labels.md) | AC-1, AC-2, AC-3, AC-4 | LocalizedLabelsAndUnits, ReasonKeysAndArgumentsMatch, FinalActionLabels |
| [US-0015](EP-0055-US-0015-waypoints/EP-0055-US-0015-waypoints.md) | [TK-0005](EP-0055-US-0015-waypoints/EP-0055-US-0015-TK-0005-route-preview/EP-0055-US-0015-TK-0005-route-preview.md) | AC-1, AC-2, AC-3, AC-4 | NumberingSurvivesReorder, PreviewAllFiveEndModes, ResumeAtNextPoint, FinalActionView |
| [US-0015](EP-0055-US-0015-waypoints/EP-0055-US-0015-waypoints.md) | [TK-0006](EP-0055-US-0015-waypoints/EP-0055-US-0015-TK-0006-single-port-slot/EP-0055-US-0015-TK-0006-single-port-slot.md) | AC-4 | Повтор набора истории |
| [US-0020](EP-0055-US-0020-escape/EP-0055-US-0020-escape.md) | [TK-0001](EP-0055-US-0020-escape/EP-0055-US-0020-TK-0001-plan/EP-0055-US-0020-TK-0001-plan.md) | AC-1, AC-2, AC-3 | SlowerFollower, TurnTieBreak, SweptMinimum |
| [US-0020](EP-0055-US-0020-escape/EP-0055-US-0020-escape.md) | [TK-0002](EP-0055-US-0020-escape/EP-0055-US-0020-TK-0002-execute/EP-0055-US-0020-TK-0002-execute.md) | AC-1, AC-2, AC-3 | VisibleInputsOnly, RouteSuspended, CaptureWins |
| [US-0020](EP-0055-US-0020-escape/EP-0055-US-0020-escape.md) | [TK-0003](EP-0055-US-0020-escape/EP-0055-US-0020-TK-0003-labels/EP-0055-US-0020-TK-0003-labels.md) | AC-1, AC-2, AC-3 | LocalizedInputs, ResultKeysMatch, ReasonPlaceholdersMatch |
| [US-0020](EP-0055-US-0020-escape/EP-0055-US-0020-escape.md) | [TK-0004](EP-0055-US-0020-escape/EP-0055-US-0020-TK-0004-view/EP-0055-US-0020-TK-0004-view.md) | AC-1, AC-2, AC-3 | ThreatMenu, ReturnByChoice, CaptureLocksInput |
| [US-0020](EP-0055-US-0020-escape/EP-0055-US-0020-escape.md) | [TK-0005](EP-0055-US-0020-escape/EP-0055-US-0020-TK-0005-separation/EP-0055-US-0020-TK-0005-separation.md) | AC-1 | Повтор набора истории |
| [US-0020](EP-0055-US-0020-escape/EP-0055-US-0020-escape.md) | [TK-0006](EP-0055-US-0020-escape/EP-0055-US-0020-TK-0006-restart/EP-0055-US-0020-TK-0006-restart.md) | AC-3 | Повтор набора истории |
| [US-0021](EP-0055-US-0021-fuel-preview/EP-0055-US-0021-fuel-preview.md) | [TK-0001](EP-0055-US-0021-fuel-preview/EP-0055-US-0021-TK-0001-estimate-dto/EP-0055-US-0021-TK-0001-estimate-dto.md) | AC-1, AC-2, AC-3 | FuelBasisRoundTrip, ReservedSeparate, UnknownIsNull |
| [US-0021](EP-0055-US-0021-fuel-preview/EP-0055-US-0021-fuel-preview.md) | [TK-0002](EP-0055-US-0021-fuel-preview/EP-0055-US-0021-TK-0002-plan/EP-0055-US-0021-TK-0002-plan.md) | AC-1, AC-2, AC-3 | FirstBoundary, CoveredLeg, UnknownEnd |
| [US-0021](EP-0055-US-0021-fuel-preview/EP-0055-US-0021-fuel-preview.md) | [TK-0003](EP-0055-US-0021-fuel-preview/EP-0055-US-0021-TK-0003-basis/EP-0055-US-0021-TK-0003-basis.md) | AC-1, AC-2, AC-3 | RescueBalance, QuoteIsReadOnly, UnsupportedCost |
| [US-0021](EP-0055-US-0021-fuel-preview/EP-0055-US-0021-fuel-preview.md) | [TK-0004](EP-0055-US-0021-fuel-preview/EP-0055-US-0021-TK-0004-labels/EP-0055-US-0021-TK-0004-labels.md) | AC-1, AC-2, AC-3 | LocalizedInputs, ResultKeysMatch, ReasonPlaceholdersMatch |
| [US-0021](EP-0055-US-0021-fuel-preview/EP-0055-US-0021-fuel-preview.md) | [TK-0005](EP-0055-US-0021-fuel-preview/EP-0055-US-0021-TK-0005-view/EP-0055-US-0021-TK-0005-view.md) | AC-1, AC-2, AC-3 | FirstArrivalCard, ReservedRouteReadOnly, StaleEstimateHidden |
| [US-0021](EP-0055-US-0021-fuel-preview/EP-0055-US-0021-fuel-preview.md) | [TK-0006](EP-0055-US-0021-fuel-preview/EP-0055-US-0021-TK-0006-same-inputs/EP-0055-US-0021-TK-0006-same-inputs.md) | AC-3 | Повтор набора истории |
| [US-0021](EP-0055-US-0021-fuel-preview/EP-0055-US-0021-fuel-preview.md) | [TK-0007](EP-0055-US-0021-fuel-preview/EP-0055-US-0021-TK-0007-voyage-stop/EP-0055-US-0021-TK-0007-voyage-stop.md) | AC-2 | Повтор набора истории |
| [US-0022](EP-0055-US-0022-time-assist/EP-0055-US-0022-time-assist.md) | [TK-0001](EP-0055-US-0022-time-assist/EP-0055-US-0022-TK-0001-plan/EP-0055-US-0022-TK-0001-plan.md) | AC-1, AC-2, AC-3 | ThresholdAtFive, ZoneWithinStep, FirstEventOnly |
| [US-0022](EP-0055-US-0022-time-assist/EP-0055-US-0022-time-assist.md) | [TK-0002](EP-0055-US-0022-time-assist/EP-0055-US-0022-TK-0002-execute/EP-0055-US-0022-TK-0002-execute.md) | AC-1, AC-2, AC-3 | SlowdownOnce, PauseInsideStep, MandatoryEventFirst |
| [US-0022](EP-0055-US-0022-time-assist/EP-0055-US-0022-time-assist.md) | [TK-0003](EP-0055-US-0022-time-assist/EP-0055-US-0022-TK-0003-labels/EP-0055-US-0022-TK-0003-labels.md) | AC-1, AC-2, AC-3 | LocalizedInputs, ResultKeysMatch, ReasonPlaceholdersMatch |
| [US-0022](EP-0055-US-0022-time-assist/EP-0055-US-0022-time-assist.md) | [TK-0004](EP-0055-US-0022-time-assist/EP-0055-US-0022-TK-0004-view/EP-0055-US-0022-TK-0004-view.md) | AC-1, AC-2, AC-3 | IndependentOptions, PausedShipStillMoving, OneReason |
| [US-0022](EP-0055-US-0022-time-assist/EP-0055-US-0022-time-assist.md) | [TK-0005](EP-0055-US-0022-time-assist/EP-0055-US-0022-TK-0005-swept-zone/EP-0055-US-0022-TK-0005-swept-zone.md) | AC-2 | Повтор набора истории |
| [US-0022](EP-0055-US-0022-time-assist/EP-0055-US-0022-time-assist.md) | [TK-0006](EP-0055-US-0022-time-assist/EP-0055-US-0022-TK-0006-intercept-time/EP-0055-US-0022-TK-0006-intercept-time.md) | AC-1 | FirstContactNotEndOfStep, CoastAfterContact |
| [US-0016](EP-0055-US-0016-panel/EP-0055-US-0016-panel.md) | [TK-0001](EP-0055-US-0016-panel/EP-0055-US-0016-TK-0001-layout/EP-0055-US-0016-TK-0001-layout.md) | AC-1, AC-3, AC-4, AC-5 | PanelOrderAndOwners, TenControlsAndNoRetiredActions, AvailabilityMatrix, TwoBlocksView |
| [US-0016](EP-0055-US-0016-panel/EP-0055-US-0016-panel.md) | [TK-0002](EP-0055-US-0016-panel/EP-0055-US-0016-TK-0002-forecast/EP-0055-US-0016-TK-0002-forecast.md) | AC-2, AC-3, AC-4, AC-5 | PreviewEqualsExecution, TargetChangeInvalidates, UnknownFutureStops, TwoBlocksView |
| [US-0016](EP-0055-US-0016-panel/EP-0055-US-0016-panel.md) | [TK-0003](EP-0055-US-0016-panel/EP-0055-US-0016-TK-0003-bilingual/EP-0055-US-0016-TK-0003-bilingual.md) | AC-1, AC-3, AC-4, AC-5 | RussianBounds, EnglishBounds, ConfirmEditCancelHitTests, TwoBlocksView |
| [US-0016](EP-0055-US-0016-panel/EP-0055-US-0016-panel.md) | [TK-0004](EP-0055-US-0016-panel/EP-0055-US-0016-TK-0004-locales/EP-0055-US-0016-TK-0004-locales.md) | AC-1, AC-3, AC-4, AC-5 | AllPanelLabels, NoMissingReasons, PlaceholderParity, TwoBlocksLabels |
| [US-0016](EP-0055-US-0016-panel/EP-0055-US-0016-panel.md) | [TK-0005](EP-0055-US-0016-panel/EP-0055-US-0016-TK-0005-panel-compatibility/EP-0055-US-0016-TK-0005-panel-compatibility.md) | AC-4 | Повтор набора истории |
| [US-0016](EP-0055-US-0016-panel/EP-0055-US-0016-panel.md) | [TK-0006](EP-0055-US-0016-panel/EP-0055-US-0016-TK-0006-connected-panel/EP-0055-US-0016-TK-0006-connected-panel.md) | AC-4 | Повтор набора истории |
| [US-0016](EP-0055-US-0016-panel/EP-0055-US-0016-panel.md) | [TK-0007](EP-0055-US-0016-panel/EP-0055-US-0016-TK-0007-contact-controls/EP-0055-US-0016-TK-0007-contact-controls.md) | AC-1, AC-5 | KnownTargetsOnly, OfferLeavesRouteAccessible |
| [US-0016](EP-0055-US-0016-panel/EP-0055-US-0016-panel.md) | [TK-0008](EP-0055-US-0016-panel/EP-0055-US-0016-TK-0008-map-only-actions/EP-0055-US-0016-TK-0008-map-only-actions.md) | AC-1, AC-5 | MapOnlyIsNotAContact |
| [US-0017](EP-0055-US-0017-resume/EP-0055-US-0017-resume.md) | [TK-0001](EP-0055-US-0017-resume/EP-0055-US-0017-TK-0001-restore-matrix/EP-0055-US-0017-TK-0001-restore-matrix.md) | AC-1, AC-3, AC-4 | AxesAndPointOrders, TrackingAndOrbit, PendingDockAndRoute, RestoreOrderEngine |
| [US-0017](EP-0055-US-0017-resume/EP-0055-US-0017-resume.md) | [TK-0002](EP-0055-US-0017-resume/EP-0055-US-0017-TK-0002-compatibility/EP-0055-US-0017-TK-0002-compatibility.md) | AC-1, AC-2, AC-4 | SupportedVersions, LegacyOrbitAndApproach, MissingTarget, CorruptionIsAtomic, RestoreOrderEngine |
| [US-0017](EP-0055-US-0017-resume/EP-0055-US-0017-resume.md) | [TK-0003](EP-0055-US-0017-resume/EP-0055-US-0017-TK-0003-restore-view/EP-0055-US-0017-TK-0003-restore-view.md) | AC-1, AC-2, AC-3, AC-4 | NoHeldInputAfterLoad, PausedRouteWaits, PendingDialogNotSentAgain, RestoreOrderView |
| [US-0017](EP-0055-US-0017-resume/EP-0055-US-0017-resume.md) | [TK-0004](EP-0055-US-0017-resume/EP-0055-US-0017-TK-0004-legacy-fixture/EP-0055-US-0017-TK-0004-legacy-fixture.md) | AC-2 | Повтор набора истории |
| [US-0018](EP-0055-US-0018-campaign/EP-0055-US-0018-campaign.md) | [TK-0001](EP-0055-US-0018-campaign/EP-0055-US-0018-TK-0001-lesson/EP-0055-US-0018-TK-0001-lesson.md) | AC-1, AC-4 | AuroraArrivalClock, FuelAtBoundary, FirstDockOnlyAfterConsent, CampaignLimitsEngine |
| [US-0018](EP-0055-US-0018-campaign/EP-0055-US-0018-campaign.md) | [TK-0002](EP-0055-US-0018-campaign/EP-0055-US-0018-TK-0002-chapter/EP-0055-US-0018-TK-0002-chapter.md) | AC-2, AC-4 | TwoSeparateDeliveries, ShipSwapRefreshesLimits, ExplicitScanOnce, CampaignLimitsEngine |
| [US-0018](EP-0055-US-0018-campaign/EP-0055-US-0018-campaign.md) | [TK-0003](EP-0055-US-0018-campaign/EP-0055-US-0018-TK-0003-journal-course/EP-0055-US-0018-TK-0003-journal-course.md) | AC-2, AC-4 | PierSevenCoordinates, JournalDoesNotDeliver, NewShipModuleSelected, CampaignLimitsView |
| [US-0018](EP-0055-US-0018-campaign/EP-0055-US-0018-campaign.md) | [TK-0004](EP-0055-US-0018-campaign/EP-0055-US-0018-TK-0004-trade-trip/EP-0055-US-0018-TK-0004-trade-trip.md) | AC-3, AC-4 | DetourAndResume, ReserveDebitedOnce, CaptureBlocksReplacement, CampaignLimitsEngine |
| [US-0018](EP-0055-US-0018-campaign/EP-0055-US-0018-campaign.md) | [TK-0005](EP-0055-US-0018-campaign/EP-0055-US-0018-TK-0005-route-regressions/EP-0055-US-0018-TK-0005-route-regressions.md) | AC-3 | Повтор набора истории |
| [US-0018](EP-0055-US-0018-campaign/EP-0055-US-0018-campaign.md) | [TK-0006](EP-0055-US-0018-campaign/EP-0055-US-0018-TK-0006-cluster-terms/EP-0055-US-0018-TK-0006-cluster-terms.md) | AC-3 | Повтор набора истории |
| [US-0018](EP-0055-US-0018-campaign/EP-0055-US-0018-campaign.md) | [TK-0007](EP-0055-US-0018-campaign/EP-0055-US-0018-TK-0007-point-and-tools/EP-0055-US-0018-TK-0007-point-and-tools.md) | AC-1, AC-3 | Повтор набора истории |
| [US-0018](EP-0055-US-0018-campaign/EP-0055-US-0018-campaign.md) | [TK-0008](EP-0055-US-0018-campaign/EP-0055-US-0018-TK-0008-balance-registry/EP-0055-US-0018-TK-0008-balance-registry.md) | AC-3 | Повтор набора истории |
| [US-0024](EP-0055-US-0024-documentation/EP-0055-US-0024-documentation.md) | [TK-0001](EP-0055-US-0024-documentation/EP-0055-US-0024-TK-0001-project-docs/EP-0055-US-0024-TK-0001-project-docs.md) | AC-1, AC-2, AC-3 | Сверка документов, ссылок и графа |

## Публикации и результаты

Публикация подтверждается сравнением SHA через git ls-remote. Отдельные статусы реализации и проверки указаны в карточках.

- EP-0055 — зафиксировать базу, карту покрытия и заключительную историю документации — 21959ca3d05da83c73e8c3cc4003780153859528 ✓

- EP-0055-US-0001-TK-0001-flight-dto — Связать приказ, цель и наблюдаемое состояние — 5813f9ec2ad23a24fced7b67ebd5f44131dee7eb ✓

- EP-0055-US-0001-TK-0002-flight-catalog — Зарегистрировать приказ на двигателе — 780da8eec17fef8cdde634e5c755ecff00a4c888 ✓

- EP-0055-US-0001-TK-0003-orders — Сохранить активный приказ при отказе и снять его без скачка — 37ac24c72d4216b3824d56ef34a786dbaa7021c9 ✓

- EP-0055-US-0001-TK-0004-persist — Сохранить подтверждённую команду вместе с миром — c5cdf8e1a9578578633d00947a74040715639978 ✓

- EP-0055-US-0001-TK-0005-card — Показать активный приказ и отмену по его ID — 7f548998fa7e27719e091648dca991765016e2bf ✓

## US-0001 · 7f548998fa7e27719e091648dca991765016e2bf

Ревью 21959ca3d..7f548998f. 20/20 обязательных тестов. Проверены сериализация, каталоги RU/EN, привязка приказа, отказ замены, повтор ID и восстановление цикла. Дополнительно для регрессии старого формата и часов пройдены 2/2 без пропусков и ошибок в DeepSpaceSaga.Engine.Tests с фильтром FullyQualifiedName=DeepSpaceSaga.Engine.Tests.EngineCommandTests.Calendar_and_active_turn_survive_pause_and_serialized_save_without_jumps|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.EngineCommandTests.Save_without_fractional_clock_field_defaults_to_zero на той же сборке, D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/5d37a9c784/DeepSpaceSaga.Engine.Tests0.trx. На этой стадии подключены отмена и проекция существующего цикла, режимы добавляются следующими историями. Вид карточки требует осмотра.

Точные фильтры соответствуют строкам карты покрытия. Для каждого проекта выполнены `dotnet build tests/<project> -c Release --artifacts-path D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/build -m:1 -nr:false -p:NuGetAudit=false -p:IncludeSourceRevisionInInformationalVersion=false --no-restore (при наличии project.assets.json)` и `dotnet test <Release DLL> --filter <точный список> --results-directory <каталог TRX> --logger trx;LogFileName=<имя TRX>`. Лимит 300000 мс. Проверки всех AC в пределах автоматизации. Визуальная приёмка NOT RUN, оператор.

- DeepSpaceSaga.Contracts.Tests — 4/4 PASS, 0 ошибок, 0 пропусков. D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/89ddab1a20/DeepSpaceSaga.Contracts.Tests0.trx
- DeepSpaceSaga.Client.Tests — 8/8 PASS, 0 ошибок, 0 пропусков. D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/89ddab1a20/DeepSpaceSaga.Client.Tests0.trx
- DeepSpaceSaga.Engine.Tests — 8/8 PASS, 0 ошибок, 0 пропусков. D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/89ddab1a20/DeepSpaceSaga.Engine.Tests0.trx

- EP-0055-US-0001 — результаты проверки истории — 3c9fcb228d9898bc40597f27cf2f76b706d2313e ✓

- EP-0055-US-0002-TK-0001-axes — Разделить поворот и продольную тягу — 0cfac9fbb3c0827828e0ff0c66bd611fd9c3b397 ✓

- EP-0055-US-0002-TK-0002-keys — Согласовать кнопки, Shift и потерю фокуса — 232becc45f0b12e7603b39b7ad47f02f0c6f8d00 ✓

- EP-0055-US-0002-TK-0003-step-time — Проверить шаг и повтор на времени движения — a7550a62768e58a579acd4660768dd4397b29d6d ✓

## US-0002 · a7550a62768e58a579acd4660768dd4397b29d6d

Ревью 3c9fcb228..a7550a627. Прерывание маршрута сохраняет позицию в плане. Фиксация каждой оси, интервал шага и повтор, порядок нажатий, Shift, сброс фокуса и отсутствие лишнего шага проверены после TK-0003. Дополнительная проверка повторной синхронизации и альтернативных клавиш, 2/2 PASS без пропусков в DeepSpaceSaga.Client.Tests, FullyQualifiedName=DeepSpaceSaga.Client.Tests.ManualManeuverInputTests.Alias_edges_ten_second_holds_and_opposite_stacks_send_only_axis_state_changes|FullyQualifiedName=DeepSpaceSaga.Client.Tests.ManualManeuverInputTests.Public_disabled_module_recovery_resends_held_axes_and_focus_resync_requires_fresh_edges, D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/6763fdef69/DeepSpaceSaga.Client.Tests0.trx. На 232becc45 тот же клиентский набор вместе с 4 тестами TK-0002 также дал 6/6 PASS без пропусков, D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/3a0670a830/DeepSpaceSaga.Client.Tests0.trx. Захват фокуса числовым редактором предстоит проверить после его появления в US-0003.

Точные фильтры соответствуют строкам карты покрытия. Для каждого проекта выполнены `dotnet build tests/<project> -c Release --artifacts-path D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/build -m:1 -nr:false -p:NuGetAudit=false -p:IncludeSourceRevisionInInformationalVersion=false -p:EnableSourceControlManagerQueries=false -p:EnableSourceLink=false -p:RunAnalyzers=false --no-restore (при наличии project.assets.json)` и `dotnet test <Release DLL> --filter <точный список> --results-directory <каталог TRX> --logger trx;LogFileName=<имя TRX>`. Лимит 300000 мс. Проверки всех AC в пределах автоматизации. Визуальная приёмка NOT RUN, оператор.

- DeepSpaceSaga.Engine.Tests — 5/5 PASS, 0 ошибок, 0 пропусков. D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/e84fe04abd/DeepSpaceSaga.Engine.Tests0.trx
- DeepSpaceSaga.Client.Tests — 4/4 PASS, 0 ошибок, 0 пропусков. D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/e84fe04abd/DeepSpaceSaga.Client.Tests0.trx

Исправление [EP-0055-US-0002-TK-0003-step-time](EP-0055-US-0002-axes/EP-0055-US-0002-TK-0003-step-time/EP-0055-US-0002-TK-0003-step-time.md) проверено в составе EP-0055-US-0002-TK-0001-axes.

- EP-0055-US-0002 — результаты проверки истории — cbfcd942d8f32b8032d63a39ab1298021e4fecb5 ✓

- EP-0055-US-0003-TK-0001-speed-plan — Ограничить разгон и торможение заданной скоростью — e5c3b306e3792d08e9d61c0cf66949292f362699 ✓

- EP-0055-US-0003-TK-0002-execute-setspeed — Исполнять Set Speed и Stop на границах движения — d0afaf616a3115c4e7a84343be72bde5c775217d ✓

- EP-0055-US-0003-TK-0003-labels — Подготовить тексты RU и EN для Set Speed и Stop — c5db747825d9145b8ecce4d22a302987ff5dbd86 ✓

- EP-0055-US-0003-TK-0004-show-setspeed — Задать скорость в м/с и увидеть остаток торможения — 4578a43598c0fde14e3095d13b868395ee6c2f34 ✓

## US-0003 · 4578a43598c0fde14e3095d13b868395ee6c2f34

Ревью cbfcd942d..4578a4359. 16/16. Сверены нормализация м/с, время достижения, путь и удержание поворота, отказ при потере питания, кнопки и захват клавиатуры на PlayerShipOnly. Сопоставлено с ручным торможением и автоматическим отпусканием тяги. Внешний вид и физические клавиши требуют осмотра. Дополнительно на той же сборке пройдены 1/1 без пропусков и ошибок, фильтр FullyQualifiedName=DeepSpaceSaga.Motion.Tests.HoldMotionTests.Straight_acceleration_and_stop_have_exact_distances_and_latch_releases_at_limit · D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/bd11731acc/DeepSpaceSaga.Motion.Tests0.trx.

Точные фильтры соответствуют строкам карты покрытия. Для каждого проекта выполнены `dotnet build tests/<project> -c Release --artifacts-path D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/build -m:1 -nr:false -p:NuGetAudit=false -p:IncludeSourceRevisionInInformationalVersion=false -p:EnableSourceControlManagerQueries=false -p:EnableSourceLink=false -p:RunAnalyzers=false --no-restore (при наличии project.assets.json)` и `dotnet test <Release DLL> --filter <точный список> --results-directory <каталог TRX> --logger trx;LogFileName=<имя TRX>`. Лимит 300000 мс. Проверки всех AC в пределах автоматизации. Визуальная приёмка NOT RUN, оператор.

- DeepSpaceSaga.Motion.Tests — 5/5 PASS, 0 ошибок, 0 пропусков. D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/7333ea9807/DeepSpaceSaga.Motion.Tests0.trx
- DeepSpaceSaga.Engine.Tests — 4/4 PASS, 0 ошибок, 0 пропусков. D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/7333ea9807/DeepSpaceSaga.Engine.Tests0.trx
- DeepSpaceSaga.Client.Tests — 7/7 PASS, 0 ошибок, 0 пропусков. D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/7333ea9807/DeepSpaceSaga.Client.Tests0.trx

- EP-0055-US-0003 — результаты проверки истории — f8dd99c13a9bfe68ccbee1d1aeb39e19a8427a9e ✓

- EP-0055-US-0004-TK-0001-passage — Найти первое пересечение допуска на участке — b0fd0841b84d02991ac6ab0a9684a53cba47b306 ✓

- EP-0055-US-0004-TK-0002-legacy-pass — Завершать engine.orbit один раз без торможения — 4bba3ad64cfc2c865e4c0b018cf49b885d4c348a ✓

- EP-0055-US-0004-TK-0003-pass-labels — Согласовать названия пролёта в каталоге и переводах — 7f4c9e33fdddfe221e0ae5612cb14963285863a8 ✓

- EP-0055-US-0004-TK-0004-pass-input — Показать Fly Through на карте и сохранить Ctrl+ЛКМ — a09370bbea19104021b57240b45b866d24270190 ✓

## US-0004 · a09370bbea19104021b57240b45b866d24270190

Ревью f8dd99c13..a09370bbe. 15/15, включая обе точки входа на карте, захват Ctrl+ЛКМ панелями, прежнюю запись без flight, выход из допуска по инерции и смену цели. Дополнительное покрытие старой навигации проверяет момент входа, разворот, дискретный курс и отмену. Команда журнала проверена до границы отправки, исполнение остановки следует в US-0005. Дополнительно на той же сборке пройдены 4/4 без пропусков и ошибок, фильтр FullyQualifiedName=DeepSpaceSaga.Engine.Tests.EngineCommandTests.Navigate_aimed_at_target_keeps_course_and_completes_after_overshoot|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.EngineCommandTests.Navigate_with_target_inside_turn_radius_starts_escape_turn_phase|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.EngineCommandTests.Navigate_turns_increments_only_on_cycle_steps_when_r_ge_R|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0001Tk0003Tests.CancelMidTurn · D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/bcfcd2713a/DeepSpaceSaga.Engine.Tests0.trx.

Точные фильтры соответствуют строкам карты покрытия. Для каждого проекта выполнены `dotnet build tests/<project> -c Release --artifacts-path D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/build -m:1 -nr:false -p:NuGetAudit=false -p:IncludeSourceRevisionInInformationalVersion=false -p:EnableSourceControlManagerQueries=false -p:EnableSourceLink=false -p:RunAnalyzers=false --no-restore (при наличии project.assets.json)` и `dotnet test <Release DLL> --filter <точный список> --results-directory <каталог TRX> --logger trx;LogFileName=<имя TRX>`. Лимит 300000 мс. Проверки всех AC в пределах автоматизации. Визуальная приёмка NOT RUN, оператор.

- DeepSpaceSaga.Motion.Tests — 4/4 PASS, 0 ошибок, 0 пропусков. D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/dce08dec47/DeepSpaceSaga.Motion.Tests0.trx
- DeepSpaceSaga.Engine.Tests — 4/4 PASS, 0 ошибок, 0 пропусков. D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/dce08dec47/DeepSpaceSaga.Engine.Tests0.trx
- DeepSpaceSaga.Client.Tests — 7/7 PASS, 0 ошибок, 0 пропусков. D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/dce08dec47/DeepSpaceSaga.Client.Tests0.trx

- EP-0055-US-0004 — результаты проверки истории — d6ebbfd78933dbc67bbcc7e0c00a2d88ba7025d9 ✓

- EP-0055-US-0005-TK-0001-arrival-plan — Рассчитать заход с остановкой в пределах 100 м — b989149cc993096f4a73d0ec799f00fdad858e32 ✓

- EP-0055-US-0005-TK-0002-execute-goto — Завершать заход только после полной остановки — c7e76c1fec694d434cc2875461b683bdcd81bb70 ✓

- EP-0055-US-0005-TK-0003-labels — Подготовить тексты RU и EN для Go To — 8ec65f0f5ebb7a7fb13ff23a97cd6a49db118ad3 ✓

- EP-0055-US-0005-TK-0004-show-goto — Предупредить о повторном заходе до отправки Go To — 01aa7f28d586d65e90bf47dc83ff97b4b856ce0e ✓

## US-0005 · 01aa7f28d586d65e90bf47dc83ff97b4b856ce0e

Ревью d6ebbfd78..01aa7f28d. 15/15. Измерены остановка и продолжение через минуту на двух двигателях, возврат после перелёта с сохранением, отключение при пустом баке и отказ с сохранением черновика. Дополнительная проверка расхода дробного остатка, остановки в покое и отличия от пролёта. Дополнительно на той же сборке пройдены 3/3 без пропусков и ошибок, фильтр FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0047Us0004Tk0002Tests.PreservesSubKilogramFuel|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0003Tk0002Tests.StopAtRestIsFree|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0004Tk0002Tests.OrbitPassesOnce · D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/8a4b0385a6/DeepSpaceSaga.Engine.Tests0.trx.

Точные фильтры соответствуют строкам карты покрытия. Для каждого проекта выполнены `dotnet build tests/<project> -c Release --artifacts-path D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/build -m:1 -nr:false -p:NuGetAudit=false -p:IncludeSourceRevisionInInformationalVersion=false -p:EnableSourceControlManagerQueries=false -p:EnableSourceLink=false -p:RunAnalyzers=false --no-restore (при наличии project.assets.json)` и `dotnet test <Release DLL> --filter <точный список> --results-directory <каталог TRX> --logger trx;LogFileName=<имя TRX>`. Лимит 300000 мс. Проверки всех AC в пределах автоматизации. Визуальная приёмка NOT RUN, оператор.

- DeepSpaceSaga.Motion.Tests — 4/4 PASS, 0 ошибок, 0 пропусков. D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/1486e53ee8/DeepSpaceSaga.Motion.Tests0.trx
- DeepSpaceSaga.Engine.Tests — 4/4 PASS, 0 ошибок, 0 пропусков. D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/1486e53ee8/DeepSpaceSaga.Engine.Tests0.trx
- DeepSpaceSaga.Client.Tests — 7/7 PASS, 0 ошибок, 0 пропусков. D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/1486e53ee8/DeepSpaceSaga.Client.Tests0.trx

- EP-0055-US-0005 — результаты проверки истории — 803bd7555631370805d61d1272e0e72806e62ade ✓

- EP-0055-US-0006-TK-0001-bearing-plan — Различить направление на цель и её собственный курс — 8c693554c3f61fbb22bfd009e2d4db4d54403756 ✓

- EP-0055-US-0006-TK-0002-execute-alignto — Снять поворот при первом выравнивании — c26bcabb6f923c7608680fd13dbe2ef63968d4fd ✓

- EP-0055-US-0006-TK-0003-labels — Подготовить тексты RU и EN для Align To — bb125ce0d0cc1fff652a404c5703cd4557c50abb ✓

- EP-0055-US-0006-TK-0004-show-alignto — Развести поворот на объект и синхронизацию направления — bfe72a686af1f63251bc00a0b52eae8272fe2974 ✓

## US-0006 · bfe72a686af1f63251bc00a0b52eae8272fe2974

Ревью 803bd7555..bfe72a686. 14/14. Проверены угол через север, пол-оборота, движущаяся и утраченная цели, однократность выравнивания, пеленг и направление. Повторены проверки независимости продольного и углового движения. Дополнительно на той же сборке пройдены 2/2 без пропусков и ошибок, фильтр FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0002Tk0001Tests.FreezeSpeedWhileTurning|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0003Tk0002Tests.SpeedKeepsTurn · D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/fe568bd402/DeepSpaceSaga.Engine.Tests0.trx.

Точные фильтры соответствуют строкам карты покрытия. Для каждого проекта выполнены `dotnet build tests/<project> -c Release --artifacts-path D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/build -m:1 -nr:false -p:NuGetAudit=false -p:IncludeSourceRevisionInInformationalVersion=false -p:EnableSourceControlManagerQueries=false -p:EnableSourceLink=false -p:RunAnalyzers=false --no-restore (при наличии project.assets.json)` и `dotnet test <Release DLL> --filter <точный список> --results-directory <каталог TRX> --logger trx;LogFileName=<имя TRX>`. Лимит 300000 мс. Проверки всех AC в пределах автоматизации. Визуальная приёмка NOT RUN, оператор.

- DeepSpaceSaga.Motion.Tests — 4/4 PASS, 0 ошибок, 0 пропусков. D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/f04c1a2845/DeepSpaceSaga.Motion.Tests0.trx
- DeepSpaceSaga.Engine.Tests — 4/4 PASS, 0 ошибок, 0 пропусков. D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/f04c1a2845/DeepSpaceSaga.Engine.Tests0.trx
- DeepSpaceSaga.Client.Tests — 6/6 PASS, 0 ошибок, 0 пропусков. D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/f04c1a2845/DeepSpaceSaga.Client.Tests0.trx

- EP-0055-US-0006 — результаты проверки истории — fc620d0fb9381812203c645c9dd56100666b3403 ✓

- EP-0055-US-0007-TK-0001-velocity-plan — Сопоставить векторы скорости в один момент — 24f2742021d586ce1066e8d1e80abd29071070b7 ✓

- EP-0055-US-0007-TK-0002-execute-matchvelocity — Проверить полную синхронизацию по правилам Dock — 0724232d45eb9c02892b937a9143a372463874dd ✓

- EP-0055-US-0007-TK-0003-labels — Подготовить тексты RU и EN для Match Velocity — 3427c1728df5f8befc23e1b16a92d7f442570735 ✓

- EP-0055-US-0007-TK-0004-show-matchvelocity — Показать остаточную относительную скорость — d5493062c4001711066f343ee1c230b36aeb8f9f ✓

- EP-0055-US-0007-TK-0005-dock-regression — Достигать станции действующей командой маршрута — 05aa1a9dc9dee49d57e6e994db21aa63bb45b9d9 ✓

## US-0007 · 05aa1a9dc9dee49d57e6e994db21aa63bb45b9d9

Ревью fc620d0fb..TK-0005. 16/16. Сверены общая и две частичные команды, встречные скорости, изменение орбитальной касательной, ограничение двигателя, сохранённые скаляры, отказ и успешная стыковка. Урок требует последующего сквозного прогона US-0018. Повтор регрессий стыковки после замены удалённого способа подхода в подготовке. Дополнительно на той же сборке пройдены 5/5 без пропусков и ошибок, фильтр FullyQualifiedName=DeepSpaceSaga.Engine.Tests.DockCommandTests.Dock_in_range_and_synchronized_succeeds_and_snaps_ship_onto_station|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.DockCommandTests.Dock_with_unsynchronized_speed_is_rejected|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.OrbitalDockingDepartureTests.DockHeadingWrapAndValidationRace|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.EngineCommandTests.Match_cycle_captured_scalars_survive_save_load|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.OrbitalDockingDepartureTests.V2DockAndDepartureAreContinuous · D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/4feeb031b3/DeepSpaceSaga.Engine.Tests0.trx.

Точные фильтры соответствуют строкам карты покрытия. Для каждого проекта выполнены `dotnet build tests/<project> -c Release --artifacts-path D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/build -m:1 -nr:false -p:NuGetAudit=false -p:IncludeSourceRevisionInInformationalVersion=false -p:EnableSourceControlManagerQueries=false -p:EnableSourceLink=false -p:RunAnalyzers=false --no-restore (при наличии project.assets.json)` и `dotnet test <Release DLL> --filter <точный список> --results-directory <каталог TRX> --logger trx;LogFileName=<имя TRX>`. Лимит 300000 мс. Проверки всех AC в пределах автоматизации. Визуальная приёмка NOT RUN, оператор.

- DeepSpaceSaga.Motion.Tests — 5/5 PASS, 0 ошибок, 0 пропусков. D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/e42716c3ea/DeepSpaceSaga.Motion.Tests0.trx
- DeepSpaceSaga.Engine.Tests — 4/4 PASS, 0 ошибок, 0 пропусков. D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/e42716c3ea/DeepSpaceSaga.Engine.Tests0.trx
- DeepSpaceSaga.Client.Tests — 7/7 PASS, 0 ошибок, 0 пропусков. D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/e42716c3ea/DeepSpaceSaga.Client.Tests0.trx

Исправление [EP-0055-US-0007-TK-0005-dock-regression](EP-0055-US-0007-match/EP-0055-US-0007-TK-0005-dock-regression/EP-0055-US-0007-TK-0005-dock-regression.md) проверено в составе EP-0055-US-0007-TK-0002-execute-matchvelocity.

- EP-0055-US-0007 — результаты проверки истории — 598d34b0d783209f7eea243e8455b53ddc1f85a1 ✓

- EP-0055-US-0023-TK-0001-plan — Разрешить потолок по профилю двигателя — 272e01dfb85130b775dca955767013ff12e44229 ✓

- EP-0055-US-0023-TK-0002-execute — Сохранить назначение при смене лимита — effd05781f9ecd75ce477e0b461a10dd912f62bd ✓

- EP-0055-US-0023-TK-0003-labels — Подготовить подписи и причины отказа для RU и EN — 89cda35668bf96fba353d08f3962325aa5e7d65a ✓

- EP-0055-US-0023-TK-0004-view — Встроить выбор потолка в карточку приказа — 1b61589832098dcbc13953ed2f3e229e85f9c9ea ✓

- EP-0055-US-0023-TK-0005-cap-phase — Пересчитать фазу на границе правки лимита — aa5364452690b7e4896d63107b0220aedef94d4b ✓

## US-0023 · aa5364452690b7e4896d63107b0220aedef94d4b

Ревью 598d34b0d..TK-0005. Подтверждены переключение MAX, абсолютный и относительный предел, сохранение цели, пересчёт при смене характеристик, немедленная фаза торможения, повтор ID и устаревшая правка. Дополнительно проверены заход с перелётом, согласование скорости и независимый ручной поворот. Дополнительно на той же сборке пройдены 3/3 без пропусков и ошибок, фильтр FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0005Tk0002Tests.HighSpeedPassIsNotArrival|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0007Tk0002Tests.MatchAtSameTime|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0003Tk0002Tests.SpeedKeepsTurn · D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/1ca2fecd99/DeepSpaceSaga.Engine.Tests0.trx.

Точные фильтры соответствуют строкам карты покрытия. Для каждого проекта выполнены `dotnet build tests/<project> -c Release --artifacts-path D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/build -m:1 -nr:false -p:NuGetAudit=false -p:IncludeSourceRevisionInInformationalVersion=false -p:EnableSourceControlManagerQueries=false -p:EnableSourceLink=false -p:RunAnalyzers=false --no-restore (при наличии project.assets.json)` и `dotnet test <Release DLL> --filter <точный список> --results-directory <каталог TRX> --logger trx;LogFileName=<имя TRX>`. Лимит 300000 мс. Проверки всех AC в пределах автоматизации. Визуальная приёмка NOT RUN, оператор.

- DeepSpaceSaga.Motion.Tests — 3/3 PASS, 0 ошибок, 0 пропусков. D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/3a1ae51bf0/DeepSpaceSaga.Motion.Tests0.trx
- DeepSpaceSaga.Engine.Tests — 3/3 PASS, 0 ошибок, 0 пропусков. D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/3a1ae51bf0/DeepSpaceSaga.Engine.Tests0.trx
- DeepSpaceSaga.Client.Tests — 6/6 PASS, 0 ошибок, 0 пропусков. D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/3a1ae51bf0/DeepSpaceSaga.Client.Tests0.trx

Исправление [EP-0055-US-0023-TK-0005-cap-phase](EP-0055-US-0023-cruise-limit/EP-0055-US-0023-TK-0005-cap-phase/EP-0055-US-0023-TK-0005-cap-phase.md) проверено в составе EP-0055-US-0023-TK-0002-execute.

- EP-0055-US-0023 — результаты проверки истории — b2c3d5e80d6f9873c4384f760a3b26877787e619 ✓

- EP-0055-US-0009-TK-0001-meeting-plan — Найти одновременное сближение на встречных траекториях — 9c529c1b95b31c5fa39d31c53e7d4a7ba31d4cab ✓

- EP-0055-US-0009-TK-0002-execute-intercept — Завершить встречу в момент первого входа в допуск — 17418b931d149b085c96533f7a84b31666764731 ✓

- EP-0055-US-0009-TK-0003-labels — Подготовить тексты RU и EN для Intercept — 5023b48114006033d1081e77c30288d092b40a51 ✓

- EP-0055-US-0009-TK-0004-show-intercept — Показать точку встречи, время и предел предсказания — 866b3d58e1a512de8a19fb3079322c8fa50c6ebf ✓

- EP-0055-US-0009-TK-0005-immediate-capture — Прерывать полёт при захвате до первого шага — a81b790b68c60e5cfad2d440fff413f48e9c046f ✓

## US-0009 · a81b790b68c60e5cfad2d440fff413f48e9c046f

Ревью b2c3d5e80..TK-0005. Проверены обе точки захвата и очистка прогноза, непрерывное пересечение, ограничение доступными наблюдениями, отсутствие автосинхронизации. Исправлен ранний контакт. Регрессия покрывает соседние захват, пролёт и согласование скоростей. Дополнительно на той же сборке пройдены 3/3 без пропусков и ошибок, фильтр FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Demo.Ep0035Us17Tk2Tests.AlreadyInsideCaptureCommitsEncounterBeforeReportCanBeDismissed|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0004Tk0002Tests.OrbitPassesOnce|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0007Tk0002Tests.MatchAtSameTime · D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/81806be338/DeepSpaceSaga.Engine.Tests0.trx.

Точные фильтры соответствуют строкам карты покрытия. Для каждого проекта выполнены `dotnet build tests/<project> -c Release --artifacts-path D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/build -m:1 -nr:false -p:NuGetAudit=false -p:IncludeSourceRevisionInInformationalVersion=false -p:EnableSourceControlManagerQueries=false -p:EnableSourceLink=false -p:RunAnalyzers=false --no-restore (при наличии project.assets.json)` и `dotnet test <Release DLL> --filter <точный список> --results-directory <каталог TRX> --logger trx;LogFileName=<имя TRX>`. Лимит 300000 мс. Проверки всех AC в пределах автоматизации. Визуальная приёмка NOT RUN, оператор.

- DeepSpaceSaga.Motion.Tests — 4/4 PASS, 0 ошибок, 0 пропусков. D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/dca5dd493b/DeepSpaceSaga.Motion.Tests0.trx
- DeepSpaceSaga.Engine.Tests — 4/4 PASS, 0 ошибок, 0 пропусков. D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/dca5dd493b/DeepSpaceSaga.Engine.Tests0.trx
- DeepSpaceSaga.Client.Tests — 7/7 PASS, 0 ошибок, 0 пропусков. D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/dca5dd493b/DeepSpaceSaga.Client.Tests0.trx

Исправление [EP-0055-US-0009-TK-0005-immediate-capture](EP-0055-US-0009-intercept/EP-0055-US-0009-TK-0005-immediate-capture/EP-0055-US-0009-TK-0005-immediate-capture.md) проверено в составе EP-0055-US-0009-TK-0002-execute-intercept.

- EP-0055-US-0009 — результаты проверки истории — e9516872f18fcfee00b50b86cf55d3a6625d6d5b ✓

- EP-0055-US-0011-TK-0001-range-plan — Удержать дистанцию с разными порогами входа и выхода — 783599c8d0a263417a55b96ce5de85087bac05b6 ✓

- EP-0055-US-0011-TK-0002-execute-keepdistance — Продолжать удержание после входа в диапазон — 608197a96fd47d1bfea1a3113e1b159860f0d35c ✓

- EP-0055-US-0011-TK-0003-labels — Подготовить тексты RU и EN для Keep Distance — 99602082c23810600600f235a6d5c2408fd11076 ✓

- EP-0055-US-0011-TK-0004-show-keepdistance — Показать диапазон удержания без привязки к корме — 42ea0f851b26f95fc648e9dde022975c3cf856df ✓

## US-0011 · 42ea0f851b26f95fc648e9dde022975c3cf856df

Ревью e9516872f..42ea0f851. Проверены радиальная ошибка, торможение с двух сторон, сохранение между порогами, нулевая угловая привязка и исчезновение кольца. Регрессия по общему вводу лимита и наблюдению цели. Дополнительно на той же сборке пройдены 3/3 без пропусков и ошибок, фильтр FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0055Us0023Tk0004Tests.PercentPreview|FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0055Us0023Tk0004Tests.LowerCeilingWithoutStop|FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0055Us0009Tk0004Tests.ContactLossClearsMarker · D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/3fb0df050c/DeepSpaceSaga.Client.Tests0.trx.

Точные фильтры соответствуют строкам карты покрытия. Для каждого проекта выполнены `dotnet build tests/<project> -c Release --artifacts-path D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/build -m:1 -nr:false -p:NuGetAudit=false -p:IncludeSourceRevisionInInformationalVersion=false -p:EnableSourceControlManagerQueries=false -p:EnableSourceLink=false -p:RunAnalyzers=false --no-restore (при наличии project.assets.json)` и `dotnet test <Release DLL> --filter <точный список> --results-directory <каталог TRX> --logger trx;LogFileName=<имя TRX>`. Лимит 300000 мс. Проверки всех AC в пределах автоматизации. Визуальная приёмка NOT RUN, оператор.

- DeepSpaceSaga.Motion.Tests — 4/4 PASS, 0 ошибок, 0 пропусков. D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/bfc28c2dff/DeepSpaceSaga.Motion.Tests0.trx
- DeepSpaceSaga.Engine.Tests — 4/4 PASS, 0 ошибок, 0 пропусков. D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/bfc28c2dff/DeepSpaceSaga.Engine.Tests0.trx
- DeepSpaceSaga.Client.Tests — 7/7 PASS, 0 ошибок, 0 пропусков. D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/bfc28c2dff/DeepSpaceSaga.Client.Tests0.trx

- EP-0055-US-0011 — результаты проверки истории — 44c842ad381c3d2ac2412bf76cf528b435458e9e ✓

- EP-0055-US-0012-TK-0001-formation-plan — Рассчитать подвижную позицию за кормой ведущего — 5ee99e3107005704d31eb142a6ef96c3ba0f81b6 ✓

- EP-0055-US-0012-TK-0002-execute-follow — Восстановить строй при изменении движения ведущего — e03ea55d074b7592ae9e474cfca867b75ca17fab ✓

- EP-0055-US-0012-TK-0003-labels — Подготовить тексты RU и EN для Follow — 3667add4461a2eab9a1f9cb521d33f5f7cfa0ece ✓

- EP-0055-US-0012-TK-0004-show-follow — Различить место в строю и свободное удержание дальности — 87dc4fef45041a550c726d7764c8902854f022c6 ✓

## US-0012 · 87dc4fef45041a550c726d7764c8902854f022c6

Ревью 44c842ad3..87dc4fef4. Проверены смена свободного положения на точку, сохранение курса при остановке, восстановление после разворота, снятие при ручном управлении и подтверждение альтернативы. Регрессия соседних режимов движения цели и синхронизации. Дополнительно на той же сборке пройдены 3/3 без пропусков и ошибок, фильтр FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0011Tk0002Tests.MovingCenter|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0011Tk0002Tests.FreePositionEngine|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0007Tk0002Tests.MatchAtSameTime · D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/268bbb2ae7/DeepSpaceSaga.Engine.Tests0.trx.

Точные фильтры соответствуют строкам карты покрытия. Для каждого проекта выполнены `dotnet build tests/<project> -c Release --artifacts-path D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/build -m:1 -nr:false -p:NuGetAudit=false -p:IncludeSourceRevisionInInformationalVersion=false -p:EnableSourceControlManagerQueries=false -p:EnableSourceLink=false -p:RunAnalyzers=false --no-restore (при наличии project.assets.json)` и `dotnet test <Release DLL> --filter <точный список> --results-directory <каталог TRX> --logger trx;LogFileName=<имя TRX>`. Лимит 300000 мс. Проверки всех AC в пределах автоматизации. Визуальная приёмка NOT RUN, оператор.

- DeepSpaceSaga.Motion.Tests — 4/4 PASS, 0 ошибок, 0 пропусков. D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/b2e0355f25/DeepSpaceSaga.Motion.Tests0.trx
- DeepSpaceSaga.Engine.Tests — 4/4 PASS, 0 ошибок, 0 пропусков. D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/b2e0355f25/DeepSpaceSaga.Engine.Tests0.trx
- DeepSpaceSaga.Client.Tests — 7/7 PASS, 0 ошибок, 0 пропусков. D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/b2e0355f25/DeepSpaceSaga.Client.Tests0.trx

- EP-0055-US-0012 — результаты проверки истории — b62e30e4e871a3a738fa64b36031827847890e23 ✓

- EP-0055-US-0013-TK-0001-orbit-limit — Вычислить наибольшую устойчивую скорость облёта — 54f5c5014523924531a399b5462035970b8fd1b9 ✓

- EP-0055-US-0013-TK-0002-orbit-plan — Пройти вход на касательную и полный оборот — 93b58879b7ee29d48fc79b665197559404f86d05 ✓

- EP-0055-US-0013-TK-0003-execute-orbitobject — Автоматически затормозить до устойчивой скорости — 7151f161f45a97eee80bb182351027ec640a00e4 ✓

- EP-0055-US-0013-TK-0004-labels — Локализовать режим «Облёт» в сопровождении — 823975e793437af40fc2fe94d84f4ee6a4e8a889 ✓

- EP-0055-US-0013-TK-0005-show-orbitobject — Показать радиус, сторону и автоматическое торможение — fb64037a165b39ba40e67aee76cd27eb2965151a ✓

- EP-0055-US-0013-TK-0006-limit-time — Зафиксировать момент изменения лимита на круге — e96b34025c2e4e99033ff96d08aa32de76e235cb ✓

## US-0013 · e96b34025c2e4e99033ff96d08aa32de76e235cb

Ревью b62e30e4e..TK-0006. Проверены две области достижимой скорости, оба направления, отсутствие скачка на входе, границы ускорения и устойчивость полного оборота. Исправлено время приёма лимита в тесте. Регрессия соседних режимов сопровождения и изменения лимита. Дополнительно на той же сборке пройдены 3/3 без пропусков и ошибок, фильтр FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0011Tk0002Tests.MovingCenter|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0012Tk0002Tests.AsternSwitchEngine|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0023Tk0002Tests.PreservedIntent · D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/802a741927/DeepSpaceSaga.Engine.Tests0.trx.

Точные фильтры соответствуют строкам карты покрытия. Для каждого проекта выполнены `dotnet build tests/<project> -c Release --artifacts-path D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/build -m:1 -nr:false -p:NuGetAudit=false -p:IncludeSourceRevisionInInformationalVersion=false -p:EnableSourceControlManagerQueries=false -p:EnableSourceLink=false -p:RunAnalyzers=false --no-restore (при наличии project.assets.json)` и `dotnet test <Release DLL> --filter <точный список> --results-directory <каталог TRX> --logger trx;LogFileName=<имя TRX>`. Лимит 300000 мс. Проверки всех AC в пределах автоматизации. Визуальная приёмка NOT RUN, оператор.

- DeepSpaceSaga.Motion.Tests — 9/9 PASS, 0 ошибок, 0 пропусков. D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/8bb1215c52/DeepSpaceSaga.Motion.Tests0.trx
- DeepSpaceSaga.Engine.Tests — 5/5 PASS, 0 ошибок, 0 пропусков. D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/8bb1215c52/DeepSpaceSaga.Engine.Tests0.trx
- DeepSpaceSaga.Client.Tests — 7/7 PASS, 0 ошибок, 0 пропусков. D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/8bb1215c52/DeepSpaceSaga.Client.Tests0.trx

Исправление [EP-0055-US-0013-TK-0006-limit-time](EP-0055-US-0013-circle/EP-0055-US-0013-TK-0006-limit-time/EP-0055-US-0013-TK-0006-limit-time.md) проверено в составе EP-0055-US-0013-TK-0003-execute-orbitobject.

- EP-0055-US-0013 — результаты проверки истории — 8d817fa126f4b9f7f7d0f2bc276ec6be2d2e816b ✓

- EP-0055-US-0014-TK-0001-dock-plan — Рассчитать вход в зону движущейся станции — 49e614a1510ab0ea14f86213880f9bbb42e3e151 ✓

- EP-0055-US-0014-TK-0002-execute-autodock — Разрешить один штатный запрос Dock после подхода — 0ccf2333f5f145c0c0c8a63d81335acb4bea2b14 ✓

- EP-0055-US-0014-TK-0003-labels — Подготовить тексты RU и EN для Auto Dock — 50d8a1233aec83cdfe099122344672d84395d0be ✓

- EP-0055-US-0014-TK-0004-show-autodock — Передать решение об условиях порта игроку — 02977ce76cd409239c7b43d7ab7ee17b56799f3a ✓

- EP-0055-US-0014-TK-0005-aurora-bridge — Перевести действующий автодок «Авроры» на общий подход — 8d4a13846104d967050151eefe43a325b1d0dacf ✓

- EP-0055-US-0014-TK-0006-ai-owner — Проверить запрет на базе ИИ с фактическим кораблём MarketProfiles — b2904b12165eb071c6c6bfe121d8d044029f3c1d ✓

- EP-0055-US-0014-TK-0007-hostile-port — Проверять запрет базы ИИ до выбора причины отказа диалога — 33ca26a6635b2f3859eaac0a054f143cdddb4f8a ✓

## US-0014 · 33ca26a6635b2f3859eaac0a054f143cdddb4f8a

Ревью от 8d817fa12. Проверены переход к штатному Dock, прерывание на одном времени, перенос старого подхода, отсутствие повторной оплаты и запроса после отказа. Регрессия первого визита и возврата, непрерывности орбитального вылета, рейса и доступа ИИ. Дополнительно на той же сборке пройдены 5/5 без пропусков и ошибок, фильтр FullyQualifiedName=DeepSpaceSaga.Engine.Tests.AuroraDockTests.FastFlightStopsAtFirstContactAndEachManualStep|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.AuroraDockTests.ReturnApproachSurvivesSaveAndAsksOnce|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.OrbitalDockingDepartureTests.V2DockAndDepartureAreContinuous|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.VoyageLifecycleTests.Undock_preserves_motion_and_wrong_destination_cannot_dock|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.AuthoritativeHostileAccessTests.RawDockAndDialogueCannotBypassAiGate · D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/37a8beb7d7/DeepSpaceSaga.Engine.Tests0.trx.

Точные фильтры соответствуют строкам карты покрытия. Для каждого проекта выполнены `dotnet build tests/<project> -c Release --artifacts-path D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/build -m:1 -nr:false -p:NuGetAudit=false -p:IncludeSourceRevisionInInformationalVersion=false -p:EnableSourceControlManagerQueries=false -p:EnableSourceLink=false -p:RunAnalyzers=false --no-restore (при наличии project.assets.json)` и `dotnet test <Release DLL> --filter <точный список> --results-directory <каталог TRX> --logger trx;LogFileName=<имя TRX>`. Лимит 300000 мс. Проверки всех AC в пределах автоматизации. Визуальная приёмка NOT RUN, оператор.

- DeepSpaceSaga.Motion.Tests — 4/4 PASS, 0 ошибок, 0 пропусков. D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/86f5da5e1e/DeepSpaceSaga.Motion.Tests0.trx
- DeepSpaceSaga.Engine.Tests — 9/9 PASS, 0 ошибок, 0 пропусков. D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/86f5da5e1e/DeepSpaceSaga.Engine.Tests0.trx
- DeepSpaceSaga.Client.Tests — 7/7 PASS, 0 ошибок, 0 пропусков. D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/86f5da5e1e/DeepSpaceSaga.Client.Tests0.trx

Исправление [EP-0055-US-0014-TK-0006-ai-owner](EP-0055-US-0014-dock/EP-0055-US-0014-TK-0006-ai-owner/EP-0055-US-0014-TK-0006-ai-owner.md) проверено в составе EP-0055-US-0014-TK-0002-execute-autodock.

Исправление [EP-0055-US-0014-TK-0007-hostile-port](EP-0055-US-0014-dock/EP-0055-US-0014-TK-0007-hostile-port/EP-0055-US-0014-TK-0007-hostile-port.md) проверено в составе EP-0055-US-0014-TK-0002-execute-autodock.

- EP-0055-US-0014 — результаты проверки истории — e5ea73534c5f476cd9f07aed4950deee85ba668a ✓

- EP-0055-US-0019-TK-0001-plan — Рассчитать одновременный выход на дальность и скорость — b4b6d25544c3fc53c20b49e02fbb355dbbefb035 ✓

- EP-0055-US-0019-TK-0002-execute — Завершить однократный подход без удержания — c6a4bf762e99c6ab88d898c854b5e2fa77fa96de ✓

- EP-0055-US-0019-TK-0005-beacon-zone — Различить маяк 17б и точку инспекции — 08133e0adccef2584525356353f48cc3c35658c8 ✓

- EP-0055-US-0019-TK-0003-labels — Подготовить подписи и причины отказа для RU и EN — bca5d642804c00b5b9db69fc4657a9800bcb8cee ✓

- EP-0055-US-0019-TK-0004-view — Дать выбор встречи и расстояния прибытия — 16aba761017ae160785f8c1e5cbe4df60d24ab0f ✓

## US-0019 · 16aba761017ae160785f8c1e5cbe4df60d24ab0f

Ревью e5ea73534..16aba7610. Проверены источник радиуса, непрерывный контакт задания, отказ до смены, разделение пролёта и встречи. Сверены доставка, осмотр, быстрый перехват и запрос порта. Предел поиска движущейся цели 600 с не ограничивает дальность неподвижной координаты. Дополнительно на той же сборке пройдены 4/4 без пропусков и ошибок, фильтр FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0053ChapterReviewTests.PassengerAndDeliveryContactMustAgreeWithLedger|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0053ChapterReviewTests.PaidInspectionCannotReopen|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0009Tk0002Tests.CrossAndSeparate|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0014Tk0002Tests.InsideAndBoundary · D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/2d009d86dd/DeepSpaceSaga.Engine.Tests0.trx.

Точные фильтры соответствуют строкам карты покрытия. Для каждого проекта выполнены `dotnet build tests/<project> -c Release --artifacts-path D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/build -m:1 -nr:false -p:NuGetAudit=false -p:IncludeSourceRevisionInInformationalVersion=false -p:EnableSourceControlManagerQueries=false -p:EnableSourceLink=false -p:RunAnalyzers=false --no-restore (при наличии project.assets.json)` и `dotnet test <Release DLL> --filter <точный список> --results-directory <каталог TRX> --logger trx;LogFileName=<имя TRX>`. Лимит 300000 мс. Проверки всех AC в пределах автоматизации. Визуальная приёмка NOT RUN, оператор.

- DeepSpaceSaga.Motion.Tests — 3/3 PASS, 0 ошибок, 0 пропусков. D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/159315fce8/DeepSpaceSaga.Motion.Tests0.trx
- DeepSpaceSaga.Engine.Tests — 3/3 PASS, 0 ошибок, 0 пропусков. D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/159315fce8/DeepSpaceSaga.Engine.Tests0.trx
- DeepSpaceSaga.Client.Tests — 6/6 PASS, 0 ошибок, 0 пропусков. D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/159315fce8/DeepSpaceSaga.Client.Tests0.trx

Исправление [EP-0055-US-0019-TK-0005-beacon-zone](EP-0055-US-0019-rendezvous/EP-0055-US-0019-TK-0005-beacon-zone/EP-0055-US-0019-TK-0005-beacon-zone.md) проверено в составе EP-0055-US-0019-TK-0002-execute.

- EP-0055-US-0019 — результаты проверки истории — aa7f4f761bdadfd368a1c0d519636bb5e1c5ac8b ✓

- EP-0055-US-0015-TK-0001-route-plan — Обработать точки в порядке прохождения за один шаг — f3572c7c0284846a7ebd250cf49269ccdf6c99ec ✓

- EP-0055-US-0015-TK-0002-execute-waypoints — Сохранить личный маршрут и возобновить с текущей позиции — 1cd646a2426d28fb4ac333c7671675eeffe14b5e ✓

- EP-0055-US-0015-TK-0003-route — Редактировать черновик маршрута без отправки — 1bdc260257ca428a4e37079bebf0d62e9ea151c7 ✓

- EP-0055-US-0015-TK-0004-labels — Подготовить тексты RU и EN для маршрута — 387c631a7b4e3560e263fc4d0a85265e14b51aa7 ✓

- EP-0055-US-0015-TK-0005-route-preview — Согласовать нумерацию карты, список и прогноз финиша — 1d87e80943a3ea0cbfc947093e9c3bc65d4c5d9c ✓

- EP-0055-US-0015-TK-0006-single-port-slot — Проверить единственный источник цели для стыковочного финиша — 88d817d12d726193d740cec56423a8f106f698f4 ✓

## US-0015 · 88d817d12d726193d740cec56423a8f106f698f4

Ревью от aa7f4f761. Сверены проверка всего списка до старта, движение через несколько участков, выдача остатка финишу, пауза и продолжение, отдельное хранение черновика. Регрессия существующих пяти финишей. Дополнительно на той же сборке пройдены 5/5 без пропусков и ошибок, фильтр FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0004Tk0002Tests.PassEntryParityEngine|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0005Tk0002Tests.StayStoppedForMinute|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0014Tk0002Tests.OnePortRequestEngine|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0019Tk0002Tests.ObjectiveRadius|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0012Tk0002Tests.LeaderChangesSpeed · D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/47ce69a08e/DeepSpaceSaga.Engine.Tests0.trx.

Точные фильтры соответствуют строкам карты покрытия. Для каждого проекта выполнены `dotnet build tests/<project> -c Release --artifacts-path D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/build -m:1 -nr:false -p:NuGetAudit=false -p:IncludeSourceRevisionInInformationalVersion=false -p:EnableSourceControlManagerQueries=false -p:EnableSourceLink=false -p:RunAnalyzers=false --no-restore (при наличии project.assets.json)` и `dotnet test <Release DLL> --filter <точный список> --results-directory <каталог TRX> --logger trx;LogFileName=<имя TRX>`. Лимит 300000 мс. Проверки всех AC в пределах автоматизации. Визуальная приёмка NOT RUN, оператор.

- DeepSpaceSaga.Motion.Tests — 4/4 PASS, 0 ошибок, 0 пропусков. D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/007efdc8b5/DeepSpaceSaga.Motion.Tests0.trx
- DeepSpaceSaga.Engine.Tests — 5/5 PASS, 0 ошибок, 0 пропусков. D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/007efdc8b5/DeepSpaceSaga.Engine.Tests0.trx
- DeepSpaceSaga.Client.Tests — 11/11 PASS, 0 ошибок, 0 пропусков. D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/007efdc8b5/DeepSpaceSaga.Client.Tests0.trx

Исправление [EP-0055-US-0015-TK-0006-single-port-slot](EP-0055-US-0015-waypoints/EP-0055-US-0015-TK-0006-single-port-slot/EP-0055-US-0015-TK-0006-single-port-slot.md) проверено в составе EP-0055-US-0015-TK-0002-execute-waypoints.

- EP-0055-US-0015 — результаты проверки истории — d072a9e5fa1aaf62534b4fc412741fe5832e26d0 ✓

- EP-0055-US-0020-TK-0001-plan — Сравнить достижимые направления отхода — f2df8ee12cfd10fbb94120fe2dfd0743ec7d3d26 ✓

- EP-0055-US-0020-TK-0002-execute — Выполнить ограниченную попытку отхода — 244d28baa20f68dfc0c817253bb2204da804fbfc ✓

- EP-0055-US-0020-TK-0003-labels — Подготовить подписи и причины отказа для RU и EN — b44fa8252858d8edaa6eed1f05ee393672f7cc1a ✓

- EP-0055-US-0020-TK-0004-view — Показать отход в меню наблюдаемой угрозы — 42e34e1fac3b5af7d9e46dd0323b0a040ce1e7bb ✓

- EP-0055-US-0020-TK-0005-separation — Проверить фактический разрыв с преследователем — 175f2c22564a9570f7a109d4258105c313361ead ✓

- EP-0055-US-0020-TK-0006-restart — Проверять продолжение захваченной встречи в новой сессии — 69ae068f867974d309bc6de892eb66d60349d0bc ✓

## US-0020 · 69ae068f867974d309bc6de892eb66d60349d0bc

Ревью от d072a9e5f. Проверены выбор по минимальному разрыву и независимость от будущих планов ИИ, приоритет захвата и сохранение маршрута на паузе. Регрессия соседних датчиков, захвата, паузы и перехвата. Дополнительно на той же сборке пройдены 4/4 без пропусков и ошибок, фильтр FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Demo.Ep0035Us17Tk2Tests.FastStepStopsAtSweptFirstDiscoveryAndSaveCannotAdvancePastPause|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Demo.Ep0035Us17Tk2Tests.AlreadyInsideCaptureCommitsEncounterBeforeReportCanBeDismissed|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0015Tk0002Tests.PauseSaveResume|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0009Tk0002Tests.EarlierContactEngine · D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/3f1b74a6ad/DeepSpaceSaga.Engine.Tests0.trx.

Точные фильтры соответствуют строкам карты покрытия. Для каждого проекта выполнены `dotnet build tests/<project> -c Release --artifacts-path D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/build -m:1 -nr:false -p:NuGetAudit=false -p:IncludeSourceRevisionInInformationalVersion=false -p:EnableSourceControlManagerQueries=false -p:EnableSourceLink=false -p:RunAnalyzers=false --no-restore (при наличии project.assets.json)` и `dotnet test <Release DLL> --filter <точный список> --results-directory <каталог TRX> --logger trx;LogFileName=<имя TRX>`. Лимит 300000 мс. Проверки всех AC в пределах автоматизации. Визуальная приёмка NOT RUN, оператор.

- DeepSpaceSaga.Motion.Tests — 3/3 PASS, 0 ошибок, 0 пропусков. D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/f787368c02/DeepSpaceSaga.Motion.Tests0.trx
- DeepSpaceSaga.Engine.Tests — 3/3 PASS, 0 ошибок, 0 пропусков. D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/f787368c02/DeepSpaceSaga.Engine.Tests0.trx
- DeepSpaceSaga.Client.Tests — 6/6 PASS, 0 ошибок, 0 пропусков. D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/f787368c02/DeepSpaceSaga.Client.Tests0.trx

Исправление [EP-0055-US-0020-TK-0005-separation](EP-0055-US-0020-escape/EP-0055-US-0020-TK-0005-separation/EP-0055-US-0020-TK-0005-separation.md) проверено в составе EP-0055-US-0020-TK-0001-plan.

Исправление [EP-0055-US-0020-TK-0006-restart](EP-0055-US-0020-escape/EP-0055-US-0020-TK-0006-restart/EP-0055-US-0020-TK-0006-restart.md) проверено в составе EP-0055-US-0020-TK-0002-execute.

- EP-0055-US-0020 — результаты проверки истории — 0f10e49be9191612c447b57e8c82eee3e6f6b6c6 ✓

- EP-0055-US-0021-TK-0001-estimate-dto — Отделить исходные данные расхода от списания — 0fcdd73d42b6dcb91eda197b4bf1216c66c6dd15 ✓

- EP-0055-US-0021-TK-0002-plan — Оценить время и расход по длине траектории — d9f0c21ff54240ba0757d28ea08a15235411b72b ✓

- EP-0055-US-0021-TK-0003-basis — Передать проверяемый остаток и покрытие рейса — 2282ecc2645359710a0fd17bb1bd0281f6b29d20 ✓

- EP-0055-US-0021-TK-0004-labels — Подготовить подписи и причины отказа для RU и EN — 8893ceb4ee59ec1cd357be3c9e3285add11b8e67 ✓

- EP-0055-US-0021-TK-0005-view — Показать оценку до отправки приказа — ae25df6cfd028ccec55253d451a40f198db2a983 ✓

- EP-0055-US-0021-TK-0006-same-inputs — Сравнить точки прогноза по значениям — c7e898e0211caf0ce232d0a13ab189b4fb9e5a4d ✓

- EP-0055-US-0021-TK-0007-voyage-stop — Пройти зарезервированный рейс через штатный маршрут с остановкой — 1de14ad680e0233ff69946f405b16d62e495a7ed ✓

## US-0021 · 1de14ad680e0233ff69946f405b16d62e495a7ed

Ревью от 0f10e49be. Проверены граница до центра, длительности, отсутствие изменения бака и резерва, инвалидирование по снимку и параметрам. Рейс без достоверного времени даёт только оценку топлива. Регрессии первого полёта, бронирования, разделения шага и окончательного расчёта. Дополнительно на той же сборке пройдены 5/5 без пропусков и ошибок, фильтр FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0053Us0009Tk0001Tests.RouteAcceptance|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.VoyageFuelLifecycleTests.Undock_reserves_selected_route_and_basis_once_without_motion_change|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.VoyageFuelLifecycleTests.Mid_voyage_load_preserves_reservation_and_command_receipt_without_second_debit|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.VoyageFuelLifecycleTests.Real_arrival_consumes_full_reservation_once_and_post_settlement_save_is_exact|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.RepeatableTradingVoyageTests.Snapshot_cadence_does_not_change_round_trip_receipts_or_approach_speed · D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/de5c6c24fb/DeepSpaceSaga.Engine.Tests0.trx.

Точные фильтры соответствуют строкам карты покрытия. Для каждого проекта выполнены `dotnet build tests/<project> -c Release --artifacts-path D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/build -m:1 -nr:false -p:NuGetAudit=false -p:IncludeSourceRevisionInInformationalVersion=false -p:EnableSourceControlManagerQueries=false -p:EnableSourceLink=false -p:RunAnalyzers=false --no-restore (при наличии project.assets.json)` и `dotnet test <Release DLL> --filter <точный список> --results-directory <каталог TRX> --logger trx;LogFileName=<имя TRX>`. Лимит 300000 мс. Проверки всех AC в пределах автоматизации. Визуальная приёмка NOT RUN, оператор.

- DeepSpaceSaga.Contracts.Tests — 3/3 PASS, 0 ошибок, 0 пропусков. D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/8e07c9bc34/DeepSpaceSaga.Contracts.Tests0.trx
- DeepSpaceSaga.Motion.Tests — 3/3 PASS, 0 ошибок, 0 пропусков. D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/8e07c9bc34/DeepSpaceSaga.Motion.Tests0.trx
- DeepSpaceSaga.Engine.Tests — 3/3 PASS, 0 ошибок, 0 пропусков. D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/8e07c9bc34/DeepSpaceSaga.Engine.Tests0.trx
- DeepSpaceSaga.Client.Tests — 6/6 PASS, 0 ошибок, 0 пропусков. D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/8e07c9bc34/DeepSpaceSaga.Client.Tests0.trx

Исправление [EP-0055-US-0021-TK-0006-same-inputs](EP-0055-US-0021-fuel-preview/EP-0055-US-0021-TK-0006-same-inputs/EP-0055-US-0021-TK-0006-same-inputs.md) проверено в составе EP-0055-US-0021-TK-0005-view.

Исправление [EP-0055-US-0021-TK-0007-voyage-stop](EP-0055-US-0021-fuel-preview/EP-0055-US-0021-TK-0007-voyage-stop/EP-0055-US-0021-TK-0007-voyage-stop.md) проверено в составе EP-0055-US-0021-TK-0003-basis.

- EP-0055-US-0021 — результаты проверки истории — d0406c166e9983cc78e25f2d4f304e150baa05de ✓

- EP-0055-US-0022-TK-0001-plan — Найти первую границу помощи во времени — f63ec51c6e264cf468e074a2ccc88efde7cad990 ✓

- EP-0055-US-0022-TK-0002-execute — Применить темп и паузу на границе события — 781dd2756669929269e47757271da9917645838e ✓

- EP-0055-US-0022-TK-0003-labels — Подготовить подписи и причины отказа для RU и EN — 4b7fa49d86d886eefc099a5c3a7ffe021f82b62b ✓

- EP-0055-US-0022-TK-0004-view — Показать раздельные настройки и причину смены темпа — bf6220101c14997340971fd71bd7413682aa200d ✓

- EP-0055-US-0022-TK-0005-swept-zone — Найти первый вход при перелёте зоны — 6986f883d93dbc142f9541eea7e1f480503ab37d ✓

## US-0022 · 6986f883d93dbc142f9541eea7e1f480503ab37d

Ревью от d0406c166. Прослежено продвижение обоих часов при сохранении и в снимке, приоритет диалога и датчика, сброс сообщения. Найден и устранён пропуск пролёта между концами шага, проверен вход на 232 мс. Смежные сценарии потери управления, прибытия и захвата. Дополнительно на той же сборке пройдены 6/6 без пропусков и ошибок, фильтр FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0005Tk0002Tests.HighSpeedPassIsNotArrival|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0005Tk0002Tests.ShuttleRunsDry|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0014Tk0002Tests.InsideAndBoundary|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0019Tk0002Tests.LostContact|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0020Tk0002Tests.CaptureWins|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Demo.Ep0035Us17Tk2Tests.FastStepStopsAtSweptFirstDiscoveryAndSaveCannotAdvancePastPause · D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/f7fcd20ba6/DeepSpaceSaga.Engine.Tests0.trx.

Точные фильтры соответствуют строкам карты покрытия. Для каждого проекта выполнены `dotnet build tests/<project> -c Release --artifacts-path D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/build -m:1 -nr:false -p:NuGetAudit=false -p:IncludeSourceRevisionInInformationalVersion=false -p:EnableSourceControlManagerQueries=false -p:EnableSourceLink=false -p:RunAnalyzers=false --no-restore (при наличии project.assets.json)` и `dotnet test <Release DLL> --filter <точный список> --results-directory <каталог TRX> --logger trx;LogFileName=<имя TRX>`. Лимит 300000 мс. Проверки всех AC в пределах автоматизации. Визуальная приёмка NOT RUN, оператор.

- DeepSpaceSaga.Motion.Tests — 3/3 PASS, 0 ошибок, 0 пропусков. D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/11d87c699e/DeepSpaceSaga.Motion.Tests0.trx
- DeepSpaceSaga.Engine.Tests — 3/3 PASS, 0 ошибок, 0 пропусков. D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/11d87c699e/DeepSpaceSaga.Engine.Tests0.trx
- DeepSpaceSaga.Client.Tests — 6/6 PASS, 0 ошибок, 0 пропусков. D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/11d87c699e/DeepSpaceSaga.Client.Tests0.trx

Исправление [EP-0055-US-0022-TK-0005-swept-zone](EP-0055-US-0022-time-assist/EP-0055-US-0022-TK-0005-swept-zone/EP-0055-US-0022-TK-0005-swept-zone.md) проверено в составе EP-0055-US-0022-TK-0002-execute.

- EP-0055-US-0022 — результаты проверки истории — 8d67bef2d500f0cc0a598c65ffc9ff722671d4f4 ✓

- EP-0055-US-0016-TK-0001-layout — Собрать два блока без дублирующих действий — 939a21920dfb3099723fa043ac232058c29293e0 ✓

- EP-0055-US-0016-TK-0002-forecast — Сопоставить прогноз до и после подтверждения — c917892e244c85f0385e7078a13a9f90a6e3a6b8 ✓

- EP-0055-US-0016-TK-0003-bilingual — Проверить параметры и карточку в RU и EN на 1280×720 — 9ac354372bf0827168f608be0d88bd9cb5cc18ef ✓

- EP-0055-US-0016-TK-0004-locales — Проверить полноту словарей навигации — e6eac5ba048b1267d813d3753e9f9bbff280589b ✓

- EP-0055-US-0016-TK-0005-panel-compatibility — Согласовать проверку адресации, удержаний и геометрии с двумя блоками — 31de70b63120b5505eb501b3e26916a1de379801 ✓

- EP-0055-US-0016-TK-0006-connected-panel — Проверять удержания при открытом соединении — 64ddd2358ff3f20907b01c171f1529193be704b6 ✓

## US-0016 · 64ddd2358ff3f20907b01c171f1529193be704b6

Ревью 8d67bef2d…64ddd2358. Проверены адресация, нажатия и отпускание, геометрия обеих локалей, данные карты, реакция на смену цели, маркировка неизвестного будущего и кэш для 1/16 точек. Первые 55 смежных тестов Client по полным именам из TK-0006 повторены 55/55, без ошибок и пропусков, D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/a82758785a/DeepSpaceSaga.Client.Tests0.trx. Ручной осмотр карты и читаемость остаются оператору. Дополнительно на той же сборке пройдены 28/28 без пропусков и ошибок, фильтр FullyQualifiedName=DeepSpaceSaga.Client.Tests.GameSessionNavigationTests.Ctrl_click_does_not_change_camera_focus|FullyQualifiedName=DeepSpaceSaga.Client.Tests.GameSessionNavigationTests.Ctrl_click_on_object_or_panel_sends_no_command|FullyQualifiedName=DeepSpaceSaga.Client.Tests.GameSessionNavigationTests.Navigation_trajectory_projection_shows_wait_turn_then_straight_to_target|FullyQualifiedName=DeepSpaceSaga.Client.Tests.GameSessionNavigationTests.Navigation_trajectory_arrives_for_lateral_miss_target|FullyQualifiedName=DeepSpaceSaga.Client.Tests.GameSessionNavigationTests.Navigation_trajectory_projects_escape_turn_for_close_target|FullyQualifiedName=DeepSpaceSaga.Client.Tests.GameSessionNavigationTests.Navigation_trajectory_completes_in_under_horizon|FullyQualifiedName=DeepSpaceSaga.Client.Tests.GameSessionNavigationTests.Approach_prediction_holds_current_target_point_until_next_snapshot|FullyQualifiedName=DeepSpaceSaga.Client.Tests.GameSessionNavigationTests.Approach_trajectory_projection_turns_toward_the_current_fixed_aim_point|FullyQualifiedName=DeepSpaceSaga.Client.Tests.GameSessionNavigationTests.Approach_trajectory_projection_runs_past_the_old_200s_cap_to_reach_the_aim_point|FullyQualifiedName=DeepSpaceSaga.Client.Tests.GameSessionNavigationTests.Approach_trajectory_projection_stops_at_closest_approach_when_the_target_cannot_be_caught|FullyQualifiedName=DeepSpaceSaga.Client.Tests.GameSessionNavigationTests.Approach_trajectory_projection_stops_at_the_target_when_arrival_happens_in_the_initial_phase|FullyQualifiedName=DeepSpaceSaga.Client.Tests.GameSessionNavigationTests.Approach_initial_phase_near_pass_ends_on_the_exact_aim_point|FullyQualifiedName=DeepSpaceSaga.Client.Tests.GameSessionNavigationTests.Approach_trail_phase_continues_from_behind_waypoint_to_the_target|FullyQualifiedName=DeepSpaceSaga.Client.Tests.GameSessionNavigationTests.Default_scenario_paused_start_asteroid_route_ends_at_the_confirmed_intercept|FullyQualifiedName=DeepSpaceSaga.Client.Tests.GameSessionNavigationTests.Approach_preview_uses_confirmed_intercept_solve_when_achievable|FullyQualifiedName=DeepSpaceSaga.Client.Tests.GameSessionNavigationTests.Approach_preview_resumes_a_persisted_confirmed_intercept_plan_and_completes_immediately|FullyQualifiedName=DeepSpaceSaga.Client.Tests.GameSessionNavigationTests.Approach_preview_after_a_full_loop_reorientation_ends_without_a_visible_kink|FullyQualifiedName=DeepSpaceSaga.Client.Tests.GameSessionNavigationTests.Legacy_approach_snapshot_without_route_uses_the_compatibility_fallback|FullyQualifiedName=DeepSpaceSaga.Client.Tests.GameSessionNavigationTests.Future_trajectory_projector_does_not_reference_engine|FullyQualifiedName=DeepSpaceSaga.Client.Tests.GameSessionNavigationTests.Navigation_trajectory_test_seam_is_empty_without_authoritative_target|FullyQualifiedName=DeepSpaceSaga.Client.Tests.GameSessionNavigationTests.Ctrl_click_then_ctrl_release_then_plain_click_and_drag_pans_without_second_navigation|FullyQualifiedName=DeepSpaceSaga.Client.Tests.GameSessionNavigationTests.Ctrl_click_with_ctrl_right_then_release_then_plain_click_does_not_pan_alone|FullyQualifiedName=DeepSpaceSaga.Client.Tests.GameSessionNavigationTests.Drag_after_plain_click_pans_camera_by_mouse_delta_in_real_time|FullyQualifiedName=DeepSpaceSaga.Client.Tests.GameSessionNavigationTests.Drag_stops_panning_after_mouse_up|FullyQualifiedName=DeepSpaceSaga.Client.Tests.GameSessionNavigationTests.Drag_starting_on_object_or_panel_does_not_pan_map|FullyQualifiedName=DeepSpaceSaga.Client.Tests.ModulePanelHealthTests.Native_regressions_keep_all_captions_reachable_and_panel_symbols_supported|FullyQualifiedName=DeepSpaceSaga.Client.Tests.ModulePanelHealthTests.Render_explains_ordinary_module_structure|FullyQualifiedName=DeepSpaceSaga.Client.Tests.ModulePanelHealthTests.Warm_actual_panel_render_allocates_nothing_and_invalidates_on_data_change · D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/c6f29028e5/DeepSpaceSaga.Client.Tests0.trx.

Точные фильтры соответствуют строкам карты покрытия. Для каждого проекта выполнены `dotnet build tests/<project> -c Release --artifacts-path D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/build -m:1 -nr:false -p:NuGetAudit=false -p:IncludeSourceRevisionInInformationalVersion=false -p:EnableSourceControlManagerQueries=false -p:EnableSourceLink=false -p:RunAnalyzers=false --no-restore (при наличии project.assets.json)` и `dotnet test <Release DLL> --filter <точный список> --results-directory <каталог TRX> --logger trx;LogFileName=<имя TRX>`. Лимит 300000 мс. Проверки всех AC в пределах автоматизации. Визуальная приёмка NOT RUN, оператор.

- DeepSpaceSaga.Client.Tests — 16/16 PASS, 0 ошибок, 0 пропусков. D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/daa0bf7457/DeepSpaceSaga.Client.Tests0.trx

Исправление [EP-0055-US-0016-TK-0005-panel-compatibility](EP-0055-US-0016-panel/EP-0055-US-0016-TK-0005-panel-compatibility/EP-0055-US-0016-TK-0005-panel-compatibility.md) проверено в составе EP-0055-US-0016-TK-0001-layout.

Исправление [EP-0055-US-0016-TK-0006-connected-panel](EP-0055-US-0016-panel/EP-0055-US-0016-TK-0006-connected-panel/EP-0055-US-0016-TK-0006-connected-panel.md) проверено в составе EP-0055-US-0016-TK-0001-layout.

- EP-0055-US-0016 — результаты проверки истории — 6babba1a9a7d280903bb9cc6978fde66fa3661a1 ✓

- EP-0055-US-0017-TK-0001-restore-matrix — Сверить непрерывный полёт и загрузку для всех режимов — 6ac2e7c86f22454924fea00563b1656804c82f50 ✓

- EP-0055-US-0017-TK-0002-compatibility — Прочитать старые слоты и отклонить повреждённую запись — d3321a6f50622f16931d06405fb75639d10c36e3 ✓

- EP-0055-US-0017-TK-0003-restore-view — Перестроить карту после смены сессии — 0636bba7ddb97381f9235b153906d2a387c7f454 ✓

- EP-0055-US-0017-TK-0004-legacy-fixture — Исключить состояние кампании Save22 из контрольных слотов Save20 и Save21 — 225b1a1b6e30d68bb3369e60a2996a5963b6a115 ✓

## US-0017 · 225b1a1b6e30d68bb3369e60a2996a5963b6a115

Ревью от 6babba1a9. Сверены реальные фазы планов с валидатором, контроль пути и расчётов на границе шага и внутри, сброс удержаний без отправки отпусканий и статус Permit. Разделены торможение облёта и события часов. Исправлена фикстура Save20/21 отдельным TK-0004. Исторические 18/19 проверены реальными файлами. Визуальная приёмка ожидается. Дополнительно на той же сборке пройдены 8/8 без пропусков и ошибок, фильтр FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0013Tk0003Tests.BrakeToMaximum|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0014Tk0002Tests.OnePortRequestEngine|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0022Tk0002Tests.PauseInsideStep|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0020Tk0002Tests.CaptureWins|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0019Tk0002Tests.LostContact|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0001Tk0004Tests.SaveMidTurn|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0004Tk0002Tests.RestoreLegacyOrbit|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0014Tk0005Tests.PermitAfterLoad · D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/f78fe18dc5/DeepSpaceSaga.Engine.Tests0.trx.

Точные фильтры соответствуют строкам карты покрытия. Для каждого проекта выполнены `dotnet build tests/<project> -c Release --artifacts-path D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/build -m:1 -nr:false -p:NuGetAudit=false -p:IncludeSourceRevisionInInformationalVersion=false -p:EnableSourceControlManagerQueries=false -p:EnableSourceLink=false -p:RunAnalyzers=false --no-restore (при наличии project.assets.json)` и `dotnet test <Release DLL> --filter <точный список> --results-directory <каталог TRX> --logger trx;LogFileName=<имя TRX>`. Лимит 300000 мс. Проверки всех AC в пределах автоматизации. Визуальная приёмка NOT RUN, оператор.

- DeepSpaceSaga.Engine.Tests — 9/9 PASS, 0 ошибок, 0 пропусков. D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/2821863791/DeepSpaceSaga.Engine.Tests0.trx
- DeepSpaceSaga.Client.Tests — 4/4 PASS, 0 ошибок, 0 пропусков. D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/2821863791/DeepSpaceSaga.Client.Tests0.trx

Исправление [EP-0055-US-0017-TK-0004-legacy-fixture](EP-0055-US-0017-resume/EP-0055-US-0017-TK-0004-legacy-fixture/EP-0055-US-0017-TK-0004-legacy-fixture.md) проверено в составе EP-0055-US-0017-TK-0002-compatibility.

- EP-0055-US-0017 — результаты проверки истории — cdf12f911ed7ed13222c48722f15a42519fb5007 ✓

- EP-0055-US-0018-TK-0001-lesson — Зафиксировать учебный перелёт и первый ручной Dock — 84c034f27f27c7444189a98603b0955f78128493 ✓

- EP-0055-US-0018-TK-0002-chapter — Проверить сквозной путь от Пирса 7 до поля обломков — 0a41e815c9acf283dba6c6f63ca558ef13a94523 ✓

- EP-0055-US-0018-TK-0003-journal-course — Проверить выбор курса из журнала Aurora — 69ede95e59aff40c3e951fca1ce4c445fd64755f ✓

- EP-0055-US-0018-TK-0004-trade-trip — Исключить повторный резерв и обход обязательной остановки — 4c7e82f8f181b89ecc697d9a7bb313f99fb191fa ✓

- EP-0055-US-0018-TK-0005-route-regressions — Перевести связанные сценарии текущей игры на маршрут вместо нового Approach — ae61299826301f2913acb004e43943e15e035090 ✓

- EP-0055-US-0018-TK-0006-cluster-terms — Разделить отказ без топлива и успешные рейсы в тестовой геометрии — bbc6e2494bbdec0ac80f1cf5d8834a141f28292e ✓

## US-0018 · bbc6e2494bbdec0ac80f1cf5d8834a141f28292e

Ревью от cdf12f911. Учебный путь даёт 864 с, три дня, 34,56 с при ×100 и остаток 38,6 кг. Первый Dock ручной. Реальные координаты пути, две передачи и отдельно инициированный скан проверены при ×1 и ×100. Вход в журнал теперь открывает один черновик. Смена корабля очищает состояние двигателя. Сравнение с отклонением подтверждает назначение, один резерв и расчёт. Бой в начале главы и средства при обмене подготовлены стендом. Коррекции TK-0005 и TK-0006 заменили запуск удалённого Approach в смежных сценариях и разделили случаи отказа и доступного рейса на двух конфигурациях. Доступность рейса на любой карте не гарантируется. Дополнительно 36/36 PASS, 0 ошибок и пропусков, включая наборы seed, D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/151d960640/DeepSpaceSaga.Engine.Tests0.trx. Фильтр FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0053Us0009Tk0001Tests.RouteAcceptance|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0053Us0020Tk0003Tests.ProofAcceptance|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.VoyageSaveLoadContinuityTests.V2ActiveVoyageHasExactlyOnceFuelSettlement|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.VoyageSaveLoadContinuityTests.Save_load_after_reservation_preserves_tank_and_escrow_conservation|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.VoyageSaveLoadContinuityTests.Arrival_after_load_settles_fuel_and_ledger_exactly_once|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.VoyageSaveLoadContinuityTests.Interrupted_voyage_after_load_refunds_unused_fuel_once|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0047Us0001Tk0002Tests.SoloCaptainFlies|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0047Us0004Tk0003Tests.CutsThrustAtDistance|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0047Us0005Tk0003Tests.RoundTripsShuttleJourney|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.DemoEp0043Us0005Tk0003Tests.ManualApproachDockAndRefuelUsesTheRecommendedStation|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0049Us0007Tk0001Tests.CampaignPath|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Demo.DemoEp0034Us0002Tk0002Tests.HappyPath_MatchesStory|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Demo.DemoEp0034Us0003Tk0002Tests.HappyPath_MatchesStory|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Demo.DemoEp0034Us0004Tk0002Tests.HappyPath_MatchesStory|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Demo.DemoEp0034Us0005Tk0001Tests.MixedVoyage_RoundTripsEveryBoundary|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Demo.DemoEp0034Us0006Tk0006Tests.PublishedDeadlines_AreFeasibleForRealFlights|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.OrbitalSynchronizationTests.CancelRepeatAndUnreachableTarget|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.RouteRiskIntegrationTests.Route_restriction_does_not_change_physical_acceleration_or_approach|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.VoyageLifecycleTests.Progress_stays_monotonic_after_course_change_and_flying_away|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.EconomyBalanceSeamTests.Repeated_target_is_idempotent_and_does_not_advance_motion|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.ResourceSurveyTests.Real_approach_and_active_scan_resume_together_without_changing_motion|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.ClusterVoyageIntegrationTests.OrbitVoyagePreservesApproachAndLedger|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.OrbitalSynchronizationTests.OrbitalApproachVisitIsFinite|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.GeneratedWorldPersistenceTests.ActiveApproachAndRealDockContinue|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0048Us0003Tk0004MeasureTests.VerifyMeasure|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.ClusterVoyageIntegrationTests.V2LocalAndInterclusterReturnUseCurrentGeometry|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.ClusterVoyageIntegrationTests.LocalTradeRoundTripThroughCommands|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.ClusterVoyageIntegrationTests.InterclusterReturnVoyageThroughCommands

Точные фильтры соответствуют строкам карты покрытия. Для каждого проекта выполнены `dotnet build tests/<project> -c Release --artifacts-path D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/build -m:1 -nr:false -p:NuGetAudit=false -p:IncludeSourceRevisionInInformationalVersion=false -p:EnableSourceControlManagerQueries=false -p:EnableSourceLink=false -p:RunAnalyzers=false --no-restore (при наличии project.assets.json)` и `dotnet test <Release DLL> --filter <точный список> --results-directory <каталог TRX> --logger trx;LogFileName=<имя TRX>`. Лимит 300000 мс. Проверки всех AC в пределах автоматизации. Визуальная приёмка NOT RUN, оператор.

- DeepSpaceSaga.Engine.Tests — 12/12 PASS, 0 ошибок, 0 пропусков. D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/f6955a6bcc/DeepSpaceSaga.Engine.Tests0.trx
- DeepSpaceSaga.Client.Tests — 4/4 PASS, 0 ошибок, 0 пропусков. D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/f6955a6bcc/DeepSpaceSaga.Client.Tests0.trx

Исправление [EP-0055-US-0018-TK-0005-route-regressions](EP-0055-US-0018-campaign/EP-0055-US-0018-TK-0005-route-regressions/EP-0055-US-0018-TK-0005-route-regressions.md) проверено в составе EP-0055-US-0018-TK-0004-trade-trip.

Исправление [EP-0055-US-0018-TK-0006-cluster-terms](EP-0055-US-0018-campaign/EP-0055-US-0018-TK-0006-cluster-terms/EP-0055-US-0018-TK-0006-cluster-terms.md) проверено в составе EP-0055-US-0018-TK-0004-trade-trip.

- EP-0055-US-0018 — результаты проверки истории — 532997b512d474e31cb71f0e1a2e9e2cf1093ed7 ✓

- EP-0055-US-0018-TK-0007-point-and-tools — Перевести рецепт прибытия и вспомогательные клиенты на актуальный приказ — 56a013a8a37680b260b26b301dd2642ce7508a5f ✓

- EP-0055-US-0018-TK-0008-balance-registry — Использовать один каталог для контрольного мира и стратегий — b98ee68ccf9db9565d643039722948d5a446cf4b ✓

## US-0018 · b98ee68ccf9db9565d643039722948d5a446cf4b

Повторное ревью 532997b51..b98ee68cc. Точки Aurora v1 и стенды больше не запускают снятый Approach. Сохранён потолок скорости медленного шаттла. Performance собран без запуска игры. Engine 40/40 PASS, 0 ошибок и пропусков, D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/59a8c1afba/DeepSpaceSaga.Engine.Tests0.trx, FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0053Us0009Tk0001Tests.RouteAcceptance|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0053Us0020Tk0003Tests.ProofAcceptance|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.VoyageSaveLoadContinuityTests.V2ActiveVoyageHasExactlyOnceFuelSettlement|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.VoyageSaveLoadContinuityTests.Save_load_after_reservation_preserves_tank_and_escrow_conservation|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.VoyageSaveLoadContinuityTests.Arrival_after_load_settles_fuel_and_ledger_exactly_once|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.VoyageSaveLoadContinuityTests.Interrupted_voyage_after_load_refunds_unused_fuel_once|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0047Us0001Tk0002Tests.SoloCaptainFlies|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0047Us0004Tk0003Tests.CutsThrustAtDistance|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0047Us0005Tk0003Tests.RoundTripsShuttleJourney|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.DemoEp0043Us0005Tk0003Tests.ManualApproachDockAndRefuelUsesTheRecommendedStation|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0049Us0007Tk0001Tests.CampaignPath|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Demo.DemoEp0034Us0002Tk0002Tests.HappyPath_MatchesStory|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Demo.DemoEp0034Us0003Tk0002Tests.HappyPath_MatchesStory|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Demo.DemoEp0034Us0004Tk0002Tests.HappyPath_MatchesStory|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Demo.DemoEp0034Us0005Tk0001Tests.MixedVoyage_RoundTripsEveryBoundary|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Demo.DemoEp0034Us0006Tk0006Tests.PublishedDeadlines_AreFeasibleForRealFlights|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.OrbitalSynchronizationTests.CancelRepeatAndUnreachableTarget|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.RouteRiskIntegrationTests.Route_restriction_does_not_change_physical_acceleration_or_approach|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.VoyageLifecycleTests.Progress_stays_monotonic_after_course_change_and_flying_away|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.EconomyBalanceSeamTests.Repeated_target_is_idempotent_and_does_not_advance_motion|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.ResourceSurveyTests.Real_approach_and_active_scan_resume_together_without_changing_motion|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.ClusterVoyageIntegrationTests.OrbitVoyagePreservesApproachAndLedger|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.OrbitalSynchronizationTests.OrbitalApproachVisitIsFinite|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.GeneratedWorldPersistenceTests.ActiveApproachAndRealDockContinue|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0048Us0003Tk0004MeasureTests.VerifyMeasure|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.ClusterVoyageIntegrationTests.V2LocalAndInterclusterReturnUseCurrentGeometry|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.ClusterVoyageIntegrationTests.LocalTradeRoundTripThroughCommands|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.ClusterVoyageIntegrationTests.InterclusterReturnVoyageThroughCommands|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0051Us0005Tk0003Tests.FuelFoodAndArrival|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0051Us0005Tk0003Tests.SlowFlightUsesActualRouteDuration|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0051Us0005Tk0004Tests.AllSevenDurable|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0051Us0005Tk0004Tests.ResumeManualAcrossRollback. EconomyBalance 2/2 PASS, 0 ошибок и пропусков, D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/34dd0c78a4/DeepSpaceSaga.EconomyBalance.Tests0.trx, FullyQualifiedName=DeepSpaceSaga.EconomyBalance.Tests.BalanceRunTests.Strategy_evidence_uses_quote_receipt_route_and_matching_authoritative_ledger|FullyQualifiedName=DeepSpaceSaga.EconomyBalance.Tests.BalanceRunTests.Passive_and_strategy_branches_are_isolated_clones.

Точные фильтры соответствуют строкам карты покрытия. Для каждого проекта выполнены `dotnet build tests/<project> -c Release --artifacts-path D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/build -m:1 -nr:false -p:NuGetAudit=false -p:IncludeSourceRevisionInInformationalVersion=false -p:EnableSourceControlManagerQueries=false -p:EnableSourceLink=false -p:RunAnalyzers=false --no-restore (при наличии project.assets.json)` и `dotnet test <Release DLL> --filter <точный список> --results-directory <каталог TRX> --logger trx;LogFileName=<имя TRX>`. Лимит 300000 мс. Проверки всех AC в пределах автоматизации. Визуальная приёмка NOT RUN, оператор.

- DeepSpaceSaga.Engine.Tests — 12/12 PASS, 0 ошибок, 0 пропусков. D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/52fd8b5114/DeepSpaceSaga.Engine.Tests0.trx
- DeepSpaceSaga.Client.Tests — 4/4 PASS, 0 ошибок, 0 пропусков. D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/52fd8b5114/DeepSpaceSaga.Client.Tests0.trx

Исправление [EP-0055-US-0018-TK-0005-route-regressions](EP-0055-US-0018-campaign/EP-0055-US-0018-TK-0005-route-regressions/EP-0055-US-0018-TK-0005-route-regressions.md) проверено в составе EP-0055-US-0018-TK-0004-trade-trip.

Исправление [EP-0055-US-0018-TK-0006-cluster-terms](EP-0055-US-0018-campaign/EP-0055-US-0018-TK-0006-cluster-terms/EP-0055-US-0018-TK-0006-cluster-terms.md) проверено в составе EP-0055-US-0018-TK-0004-trade-trip.

Исправление [EP-0055-US-0018-TK-0007-point-and-tools](EP-0055-US-0018-campaign/EP-0055-US-0018-TK-0007-point-and-tools/EP-0055-US-0018-TK-0007-point-and-tools.md) проверено в составе EP-0055-US-0018-TK-0004-trade-trip.

Исправление [EP-0055-US-0018-TK-0008-balance-registry](EP-0055-US-0018-campaign/EP-0055-US-0018-TK-0008-balance-registry/EP-0055-US-0018-TK-0008-balance-registry.md) проверено в составе EP-0055-US-0018-TK-0004-trade-trip.

- EP-0055-US-0018 — результаты проверки истории — 661e2e6aaa05e99c9d77a50b19303a7d4bd7f7d9 ✓

- EP-0055-US-0001-TK-0006-atomic-flight-input — Отклонять чужие параметры и возобновлять маршрут только после проверок — 7e48b9578a1d1ac789d105df9eb557bdbb053323 ✓

## US-0001 · 7e48b9578a1d1ac789d105df9eb557bdbb053323

Ревью 661e2e6aa..7e48b9578. R1 и R5 проверены реальными отказами и повторным чтением слота. Локальная переменная кандидата больше не изменяет подтверждённый полёт при отказе. Дополнительно на той же сборке пройдены 10/10 без пропусков и ошибок, фильтр FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0013Tk0003Tests.BrakeToMaximum|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0014Tk0002Tests.OnePortRequestEngine|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0022Tk0002Tests.PauseInsideStep|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0020Tk0002Tests.CaptureWins|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0019Tk0002Tests.LostContact|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0001Tk0004Tests.SaveMidTurn|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0004Tk0002Tests.RestoreLegacyOrbit|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0014Tk0005Tests.PermitAfterLoad|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0020Tk0002Tests.RouteSuspended|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0017Tk0001Tests.TrackingAndOrbit · D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/da13095f42/DeepSpaceSaga.Engine.Tests0.trx.

Точные фильтры соответствуют строкам карты покрытия. Для каждого проекта выполнены `dotnet build tests/<project> -c Release --artifacts-path D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/build -m:1 -nr:false -p:NuGetAudit=false -p:IncludeSourceRevisionInInformationalVersion=false -p:EnableSourceControlManagerQueries=false -p:EnableSourceLink=false -p:RunAnalyzers=false --no-restore (при наличии project.assets.json)` и `dotnet test <Release DLL> --filter <точный список> --results-directory <каталог TRX> --logger trx;LogFileName=<имя TRX>`. Лимит 300000 мс. Проверки всех AC в пределах автоматизации. Визуальная приёмка NOT RUN, оператор.

- DeepSpaceSaga.Contracts.Tests — 4/4 PASS, 0 ошибок, 0 пропусков. D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/600120bec1/DeepSpaceSaga.Contracts.Tests0.trx
- DeepSpaceSaga.Client.Tests — 8/8 PASS, 0 ошибок, 0 пропусков. D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/600120bec1/DeepSpaceSaga.Client.Tests0.trx
- DeepSpaceSaga.Engine.Tests — 10/10 PASS, 0 ошибок, 0 пропусков. D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/600120bec1/DeepSpaceSaga.Engine.Tests0.trx

Исправление [EP-0055-US-0001-TK-0006-atomic-flight-input](EP-0055-US-0001-orders/EP-0055-US-0001-TK-0006-atomic-flight-input/EP-0055-US-0001-TK-0006-atomic-flight-input.md) проверено в составе EP-0055-US-0001-TK-0003-orders.

- EP-0055-US-0001 — результаты проверки истории — a4fe1bd81ca9eda0e9cbbe45c2bffa7c410b0edc ✓

- EP-0055-US-0022-TK-0006-intercept-time — Считать замедление от времени контакта внутри шага — 2cc530065b4c774cb73d305f584265b7c16c2699 ✓

## US-0022 · 2cc530065b4c774cb73d305f584265b7c16c2699

После независимого ревью R4. Сверены исходный контакт и вход внутри длинного шага. Проверены оба результата, событие за 5 секунд и движение по инерции до конца запрошенного интервала.

Точные фильтры соответствуют строкам карты покрытия. Для каждого проекта выполнены `dotnet build tests/<project> -c Release --artifacts-path D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/build -m:1 -nr:false -p:NuGetAudit=false -p:IncludeSourceRevisionInInformationalVersion=false -p:EnableSourceControlManagerQueries=false -p:EnableSourceLink=false -p:RunAnalyzers=false --no-restore (при наличии project.assets.json)` и `dotnet test <Release DLL> --filter <точный список> --results-directory <каталог TRX> --logger trx;LogFileName=<имя TRX>`. Лимит 300000 мс. Проверки всех AC в пределах автоматизации. Визуальная приёмка NOT RUN, оператор.

- DeepSpaceSaga.Motion.Tests — 3/3 PASS, 0 ошибок, 0 пропусков. D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/e57e0e1a4a/DeepSpaceSaga.Motion.Tests0.trx
- DeepSpaceSaga.Engine.Tests — 5/5 PASS, 0 ошибок, 0 пропусков. D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/e57e0e1a4a/DeepSpaceSaga.Engine.Tests0.trx
- DeepSpaceSaga.Client.Tests — 6/6 PASS, 0 ошибок, 0 пропусков. D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/e57e0e1a4a/DeepSpaceSaga.Client.Tests0.trx

Исправление [EP-0055-US-0022-TK-0005-swept-zone](EP-0055-US-0022-time-assist/EP-0055-US-0022-TK-0005-swept-zone/EP-0055-US-0022-TK-0005-swept-zone.md) проверено в составе EP-0055-US-0022-TK-0002-execute.

Исправление [EP-0055-US-0022-TK-0006-intercept-time](EP-0055-US-0022-time-assist/EP-0055-US-0022-TK-0006-intercept-time/EP-0055-US-0022-TK-0006-intercept-time.md) проверено в составе EP-0055-US-0022-TK-0002-execute.

- EP-0055-US-0022 — результаты проверки истории — 2b23ceb4c7c707de56694f161f5ff363eeead368 ✓

- EP-0055-US-0002-TK-0004-repeat-latch — Распознать новый Shift после автоматического сброса разгона — dc9f25ec347da500f60a5f037c8dbd9959a4faef ✓

## US-0002 · dc9f25ec347da500f60a5f037c8dbd9959a4faef

После независимого ревью R2. Проверен повторный Shift на том же двигателе после передачи управления маршруту до достижения максимума.

Точные фильтры соответствуют строкам карты покрытия. Для каждого проекта выполнены `dotnet build tests/<project> -c Release --artifacts-path D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/build -m:1 -nr:false -p:NuGetAudit=false -p:IncludeSourceRevisionInInformationalVersion=false -p:EnableSourceControlManagerQueries=false -p:EnableSourceLink=false -p:RunAnalyzers=false --no-restore (при наличии project.assets.json)` и `dotnet test <Release DLL> --filter <точный список> --results-directory <каталог TRX> --logger trx;LogFileName=<имя TRX>`. Лимит 300000 мс. Проверки всех AC в пределах автоматизации. Визуальная приёмка NOT RUN, оператор.

- DeepSpaceSaga.Engine.Tests — 5/5 PASS, 0 ошибок, 0 пропусков. D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/82b5871c62/DeepSpaceSaga.Engine.Tests0.trx
- DeepSpaceSaga.Client.Tests — 5/5 PASS, 0 ошибок, 0 пропусков. D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/82b5871c62/DeepSpaceSaga.Client.Tests0.trx

Исправление [EP-0055-US-0002-TK-0003-step-time](EP-0055-US-0002-axes/EP-0055-US-0002-TK-0003-step-time/EP-0055-US-0002-TK-0003-step-time.md) проверено в составе EP-0055-US-0002-TK-0001-axes.

Исправление [EP-0055-US-0002-TK-0004-repeat-latch](EP-0055-US-0002-axes/EP-0055-US-0002-TK-0004-repeat-latch/EP-0055-US-0002-TK-0004-repeat-latch.md) проверено в составе EP-0055-US-0002-TK-0002-keys.

- EP-0055-US-0002 — результаты проверки истории — b276ab4a69076e52eb4905b8c9f9e0482e45005f ✓

- EP-0055-US-0016-TK-0007-contact-controls — Разделить предложение сопровождения и действия маршрута, исключить недопустимые цели — 8cfcaf8ce4a7ba6a504aba432c1aeed3b537012a ✓

## US-0016 · 8cfcaf8ce4a7ba6a504aba432c1aeed3b537012a

После независимого ревью R3 и R6. Проверены взаимное расположение кнопок и выбор допустимых целей. Физический клик остаётся оператору.

Точные фильтры соответствуют строкам карты покрытия. Для каждого проекта выполнены `dotnet build tests/<project> -c Release --artifacts-path D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/build -m:1 -nr:false -p:NuGetAudit=false -p:IncludeSourceRevisionInInformationalVersion=false -p:EnableSourceControlManagerQueries=false -p:EnableSourceLink=false -p:RunAnalyzers=false --no-restore (при наличии project.assets.json)` и `dotnet test <Release DLL> --filter <точный список> --results-directory <каталог TRX> --logger trx;LogFileName=<имя TRX>`. Лимит 300000 мс. Проверки всех AC в пределах автоматизации. Визуальная приёмка NOT RUN, оператор.

- DeepSpaceSaga.Client.Tests — 18/18 PASS, 0 ошибок, 0 пропусков. D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/41d4c42e9c/DeepSpaceSaga.Client.Tests0.trx

Исправление [EP-0055-US-0016-TK-0005-panel-compatibility](EP-0055-US-0016-panel/EP-0055-US-0016-TK-0005-panel-compatibility/EP-0055-US-0016-TK-0005-panel-compatibility.md) проверено в составе EP-0055-US-0016-TK-0001-layout.

Исправление [EP-0055-US-0016-TK-0006-connected-panel](EP-0055-US-0016-panel/EP-0055-US-0016-TK-0006-connected-panel/EP-0055-US-0016-TK-0006-connected-panel.md) проверено в составе EP-0055-US-0016-TK-0001-layout.

Исправление [EP-0055-US-0016-TK-0007-contact-controls](EP-0055-US-0016-panel/EP-0055-US-0016-TK-0007-contact-controls/EP-0055-US-0016-TK-0007-contact-controls.md) проверено в составе EP-0055-US-0016-TK-0001-layout.

- EP-0055-US-0016 — результаты проверки истории — 63859fa440b5008c70e86974ec3f3d346f3f013d ✓

- EP-0055-US-0001-TK-0007-map-only — Разделить картографические сведения и подтверждённую цель — 037125b1a402668cef51717db2cccac2f81ab0de ✓

- EP-0055-US-0001-TK-0008-cancelled-receipt — Освободить управление после вытеснения пролёта до первого снимка — 59bc5f25b6c08671daa10a0e3212cf0e9a632192 ✓

## US-0001 · 59bc5f25b6c08671daa10a0e3212cf0e9a632192

Дополнение R6 и R7. Проверены география с IsMapOnly, замена одиночного пролёта до первого снимка и повторная доставка старой отмены.

Точные фильтры соответствуют строкам карты покрытия. Для каждого проекта выполнены `dotnet build tests/<project> -c Release --artifacts-path D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/build -m:1 -nr:false -p:NuGetAudit=false -p:IncludeSourceRevisionInInformationalVersion=false -p:EnableSourceControlManagerQueries=false -p:EnableSourceLink=false -p:RunAnalyzers=false --no-restore (при наличии project.assets.json)` и `dotnet test <Release DLL> --filter <точный список> --results-directory <каталог TRX> --logger trx;LogFileName=<имя TRX>`. Лимит 300000 мс. Проверки всех AC в пределах автоматизации. Визуальная приёмка NOT RUN, оператор.

- DeepSpaceSaga.Contracts.Tests — 4/4 PASS, 0 ошибок, 0 пропусков. D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/5e64dcdfe3/DeepSpaceSaga.Contracts.Tests0.trx
- DeepSpaceSaga.Client.Tests — 9/9 PASS, 0 ошибок, 0 пропусков. D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/5e64dcdfe3/DeepSpaceSaga.Client.Tests0.trx
- DeepSpaceSaga.Engine.Tests — 11/11 PASS, 0 ошибок, 0 пропусков. D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/5e64dcdfe3/DeepSpaceSaga.Engine.Tests0.trx

Исправление [EP-0055-US-0001-TK-0006-atomic-flight-input](EP-0055-US-0001-orders/EP-0055-US-0001-TK-0006-atomic-flight-input/EP-0055-US-0001-TK-0006-atomic-flight-input.md) проверено в составе EP-0055-US-0001-TK-0003-orders.

Исправление [EP-0055-US-0001-TK-0007-map-only](EP-0055-US-0001-orders/EP-0055-US-0001-TK-0007-map-only/EP-0055-US-0001-TK-0007-map-only.md) проверено в составе EP-0055-US-0001-TK-0003-orders.

Исправление [EP-0055-US-0001-TK-0008-cancelled-receipt](EP-0055-US-0001-orders/EP-0055-US-0001-TK-0008-cancelled-receipt/EP-0055-US-0001-TK-0008-cancelled-receipt.md) проверено в составе EP-0055-US-0001-TK-0005-card.

- EP-0055-US-0001 — результаты проверки истории — 4b4f3ee30c36bf04887fe69b40472cc03cc73677 ✓

- EP-0055-US-0016-TK-0008-map-only-actions — Оставить выбор координат для объектов с известной географией без контакта — 10c19de11ca3c7be3a2bc767b479de9a61fd7517 ✓

## US-0016 · 10c19de11ca3c7be3a2bc767b479de9a61fd7517

Повтор R6 с IsMapOnly. Подтверждена доступность объекта только после идентификации.

Точные фильтры соответствуют строкам карты покрытия. Для каждого проекта выполнены `dotnet build tests/<project> -c Release --artifacts-path D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/build -m:1 -nr:false -p:NuGetAudit=false -p:IncludeSourceRevisionInInformationalVersion=false -p:EnableSourceControlManagerQueries=false -p:EnableSourceLink=false -p:RunAnalyzers=false --no-restore (при наличии project.assets.json)` и `dotnet test <Release DLL> --filter <точный список> --results-directory <каталог TRX> --logger trx;LogFileName=<имя TRX>`. Лимит 300000 мс. Проверки всех AC в пределах автоматизации. Визуальная приёмка NOT RUN, оператор.

- DeepSpaceSaga.Client.Tests — 19/19 PASS, 0 ошибок, 0 пропусков. D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/cc8f21b982/DeepSpaceSaga.Client.Tests0.trx

Исправление [EP-0055-US-0016-TK-0005-panel-compatibility](EP-0055-US-0016-panel/EP-0055-US-0016-TK-0005-panel-compatibility/EP-0055-US-0016-TK-0005-panel-compatibility.md) проверено в составе EP-0055-US-0016-TK-0001-layout.

Исправление [EP-0055-US-0016-TK-0006-connected-panel](EP-0055-US-0016-panel/EP-0055-US-0016-TK-0006-connected-panel/EP-0055-US-0016-TK-0006-connected-panel.md) проверено в составе EP-0055-US-0016-TK-0001-layout.

Исправление [EP-0055-US-0016-TK-0007-contact-controls](EP-0055-US-0016-panel/EP-0055-US-0016-TK-0007-contact-controls/EP-0055-US-0016-TK-0007-contact-controls.md) проверено в составе EP-0055-US-0016-TK-0001-layout.

Исправление [EP-0055-US-0016-TK-0008-map-only-actions](EP-0055-US-0016-panel/EP-0055-US-0016-TK-0008-map-only-actions/EP-0055-US-0016-TK-0008-map-only-actions.md) проверено в составе EP-0055-US-0016-TK-0007-contact-controls, EP-0055-US-0001-TK-0007-map-only.

- EP-0055-US-0016 — результаты проверки истории 04efdaabf7c4952a87129fad3713ce87cc23dec1 ✓
- EP-0055-US-0024-TK-0001-project-docs — Синхронизировать правила полёта, справку и реестр проверки — eed2292b0cf061c8bc1b0ec9ce59bf31b2fd2536 ✓

## US-0024 · eed2292b0cf061c8bc1b0ec9ce59bf31b2fd2536

Проверены AC-1…3. Сводка [влияния на документацию](DocumentationImpact.md) сопоставлена с diff от базы, картой тикетов и руководствами. 22 истории, 115 тикетов, 329 именованных проверок. Относительные пути и ссылки, методы, статусы, ID, зависимости и git diff --check проверены. История меняет Markdown. Сборка и игровые тесты в её рамках не требуются.

Graphify по рабочему дереву на 04efdaabf7c4952a87129fad3713ce87cc23dec1 с финальными текстами перед публикацией. В каталоге D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/graph сохранены verification.json, graph-semantic-ep0055.json и все файлы экспорта по списку artifact_sha256, включая graph.json, graph.html, GRAPH_REPORT.md, semantic-coverage.json и ast-warnings.json. Проверены хеши экспорта и 43 входов для 21 функциональной истории, документа полёта и 21 реализации. Offline rebuild дал 42511 узлов, 108681 связей, 0 потерянных ссылок на узлы, 0 отсутствующих файлов, 0 выходов за пределы строк, 0 петель в экспорте. AST частично разобрал ModulePanelLocalizationTests.cs на строке 25. Не разрешены и удалены при построении 2336 исходных рёбер. Смысловые связи выборочны и служат навигации. Входы включают параллельные локальные изменения портретов. Подробности в source-manifest.json.

- EP-0055-US-0024 — результаты сверки документов и графа — 4ebe78dc756d36fc992b11242cc9c0a98038cd61 ✓

## Итог эпика

[Сводка, критерии, итоговые TRX, ревью и публикации](FinalValidation.md). Проверен 4ebe78dc756d36fc992b11242cc9c0a98038cd61. Виза открыта.
