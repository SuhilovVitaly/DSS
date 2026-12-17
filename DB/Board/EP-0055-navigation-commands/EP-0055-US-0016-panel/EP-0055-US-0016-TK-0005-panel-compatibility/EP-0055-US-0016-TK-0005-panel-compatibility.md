---
epic: EP-0055-navigation-commands
story: EP-0055-US-0016-panel
ticket: EP-0055-US-0016-TK-0005-panel-compatibility
title: "Согласовать проверку адресации, удержаний и геометрии с двумя блоками"
stage: implemented
layer: client
test_project: DeepSpaceSaga.Client.Tests
depends_on: [EP-0055-US-0016-TK-0001-layout]
files_touched: 8
serves: [AC-4]
approval: workflow
---

# Согласовать проверку адресации, удержаний и геометрии с двумя блоками

## Why

Исправление по результатам [истории](../EP-0055-US-0016-panel.md) и [тикета](../../EP-0055-US-0016-panel/EP-0055-US-0016-TK-0001-layout/EP-0055-US-0016-TK-0001-layout.md). На e6eac5ba048b1267d813d3753e9f9bbff280589b обязательные 16 PASS. Регрессия Client 29 PASS / 26 FAIL, 0 пропусков, D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/2051b2d710/DeepSpaceSaga.Client.Tests0.trx. Старые ожидания четырёх секций, разового ускорения, удалённых кнопок и тестовый порт без типа и радиуса несовместимы с D-5. Обнаружена адресация ручных удержаний первому двигателю массива вместо минимальной позиции. Проверить нажатие, отправку, удержание и выбор модуля. Исходная выборка по полным именам DeepSpaceSaga.Client.Tests: CommandsPanelSkeletonTests.Panels_are_declared_in_fixed_order_with_fixed_command_composition, CommandsPanelSkeletonTests.Panel_renders_top_left_with_caption_360x32_and_body_spans_all_four_panels, CommandsPanelSkeletonTests.Xenon_chrome_assets_are_loaded_without_changing_the_360x834_footprint, CommandsPanelSkeletonTests.Tabletop_panel_caption_and_module_bodies_are_fully_opaque, CommandsPanelSkeletonTests.Panel_state_is_AllPanels_by_default, CommandsPanelSkeletonTests.Five_panels_are_always_shown_regardless_of_installed_modules, CommandsPanelSkeletonTests.Click_on_caption_is_consumed_and_does_not_pan_camera, CommandsPanelSkeletonTests.Click_on_panel_caption_is_consumed_and_does_not_pan, CommandsPanelSkeletonTests.Click_on_panel_body_gap_is_consumed_and_sends_no_command, CommandsPanelSkeletonTests.Click_outside_panel_is_not_swallowed_and_drag_still_pans_camera, CommandsPanelSkeletonTests.Click_outside_panel_on_empty_map_sends_no_commands, CommandsPanelSkeletonTests.Toggle_button_is_26x26_at_caption_start, CommandsPanelSkeletonTests.Toggle_button_closes_panel_and_saves_previous_state, CommandsPanelSkeletonTests.Toggle_button_restores_previous_state_when_closed, CommandsPanelSkeletonTests.State_changes_do_not_send_engine_commands, CommandsPanelSkeletonTests.OnMouseMove_tracks_hover_over_toggle_button, CommandsPanelSkeletonTests.OnMouseUp_clears_pressed_button, CommandsPanelSkeletonTests.Panel_caption_is_full_width_36px_and_body_height_is_fixed_for_every_panel, CommandsPanelSkeletonTests.Panel_toggle_switches_Opened_state_for_that_panel_only, CommandsPanelSkeletonTests.Collapsed_panels_have_a_2px_gap_between_adjacent_captions_only, CommandsPanelSkeletonTests.Empty_installed_modules_still_shows_all_four_panels_with_disabled_buttons, CommandsPanelSkeletonTests.Opened_panel_draws_one_button_per_CommandTypeIds_entry_in_order, CommandsPanelSkeletonTests.Command_button_grid_layout_is_4_columns_with_expected_geometry, CommandsPanelSkeletonTests.Existing_commands_keep_icons, CommandsPanelSkeletonTests.Commands_without_a_declared_icon_have_none_loaded, CommandsPanelSkeletonTests.Missing_active_hover_file_would_still_load_the_normal_icon, CommandsPanelSkeletonTests.Icon_commands_render_bare_without_button_chrome_but_keep_the_clickable_rect, CommandsPanelSkeletonTests.Six_command_ids_wrap_into_two_rows_of_4_and_2, CommandsPanelSkeletonTests.Approach_button_requires_selection_like_scanner_commands, CommandsPanelSkeletonTests.Approach_button_disabled_without_any_installed_module_covering_it, CommandsPanelSkeletonTests.Collapsed_panel_has_no_command_buttons, CommandsPanelSkeletonTests.Hovering_a_command_button_shows_its_name_in_its_own_panels_status_bar_only, CommandsPanelSkeletonTests.No_command_name_is_shown_anywhere_when_no_command_button_is_hovered, CommandsPanelSkeletonTests.Each_panels_status_bar_overlays_the_bottom_of_its_own_body_without_growing_it, CommandsPanelSkeletonTests.Status_bar_is_absent_for_a_collapsed_panel, CommandsPanelSkeletonTests.OnMouseMove_tracks_hover_over_command_button, CommandsPanelSkeletonTests.Command_button_pressed_state_clears_on_mouse_up, CommandsPanelSkeletonTests.Click_engine_command_button_sends_player_command_to_engine_module, CommandsPanelSkeletonTests.Click_scanner_command_button_sends_command_to_scanner_module, CommandsPanelSkeletonTests.Click_resolves_the_installed_module_with_the_lowest_Position_when_several_modules_share_the_commandType, CommandsPanelSkeletonTests.Stations_list_button_is_always_disabled_even_when_navigation_computer_is_installed, CommandsPanelSkeletonTests.Command_without_any_installed_module_covering_it_is_disabled_and_does_not_send, CommandsPanelSkeletonTests.Scanner_buttons_disabled_without_selection_and_enabled_with_selection, CommandsPanelSkeletonTests.Match_command_buttons_require_selection_like_scanner_commands, CommandsPanelSkeletonTests.Command_button_click_never_moves_camera_or_changes_selection, CommandsPanelSkeletonTests.Orbit_button_is_always_disabled, CommandsPanelSkeletonTests.Right_click_on_command_button_does_not_clear_selection, CommandsPanelSkeletonTests.Structural_scan_sends_selected_target_and_resolved_module, CommandsPanelSkeletonTests.Structural_scan_disables_after_success_and_reenables_after_failure, GameSessionDockingRequestTests.Clicking_Dock_sends_the_navigation_request_directly, GameSessionDockingRequestTests.Clicking_Dock_waits_for_authoritative_dialogue, GameSessionDockingRequestTests.Other_command_types_are_unaffected_and_still_send_directly, ModulePanelEngineTests.New_snapshot_updates_limits_and_zero_rates_never_invent_a_duration, GameSessionNavigationTests.Ctrl_click_on_free_area_sends_exactly_one_navigate_command_with_world_coordinates, GameSessionNavigationTests.Plain_click_sends_no_command_and_does_not_change_focus.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `tests/DeepSpaceSaga.Client.Tests/CommandsPanelSkeletonTests.cs` | Расширение при исполнении | Согласовать проверку адресации, удержаний и геометрии с двумя блоками |
| `tests/DeepSpaceSaga.Client.Tests/GameSessionDockingRequestTests.cs` | Расширение при исполнении | Согласовать проверку адресации, удержаний и геометрии с двумя блоками |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.ManualAxes.cs` | Расширение при исполнении | Согласовать проверку адресации, удержаний и геометрии с двумя блоками |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.cs` | Расширение при исполнении | Согласовать проверку адресации, удержаний и геометрии с двумя блоками |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.EnginePanel.cs` | Расширение при исполнении | Согласовать проверку адресации, удержаний и геометрии с двумя блоками |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/Controls/CommandsPanel.cs` | Расширение при исполнении | Согласовать проверку адресации, удержаний и геометрии с двумя блоками |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.FlightEstimate.cs` | Расширение при исполнении | Согласовать проверку адресации, удержаний и геометрии с двумя блоками |
| `tests/DeepSpaceSaga.Client.Tests/Ep0055Us0016Tk0003Tests.cs` | Расширение при исполнении | Согласовать проверку адресации, удержаний и геометрии с двумя блоками |

## Implementation steps

1. Согласовать проверку адресации, удержаний и геометрии с двумя блоками.
2. Повторить набор истории после публикации, сверить с AC-4.

## Definition of Done

Сборка и форматирование без ошибок. Регрессия проверяется исходными именованными тестами EP-0055-US-0016-TK-0001-layout и полной выборкой истории. Осмотр в игре остаётся оператору.

## Исполнение

Адресация ручного управления и HUD совпадают при обратном порядке двигателей. Перенесены проверки сетки, ручного Dock и выбора во вложенных группах. Убран конфликт резерва и часов в длинном редакторе.

Release DeepSpaceSaga.Client.Tests, dotnet format whitespace --folder --include (изменённые C#), git diff --check — PASS. Тесты NOT RUN до общего прогона US-0016. Игра — оператор.

Регрессия в наборе истории на 64ddd2358ff3f20907b01c171f1529193be704b6 — PASS. См. [реестр](../../Tickets.md).

Регрессия в наборе истории на 8cfcaf8ce4a7ba6a504aba432c1aeed3b537012a — PASS. См. [реестр](../../Tickets.md).

Регрессия в наборе истории на 10c19de11ca3c7be3a2bc767b479de9a61fd7517 — PASS. См. [реестр](../../Tickets.md).
