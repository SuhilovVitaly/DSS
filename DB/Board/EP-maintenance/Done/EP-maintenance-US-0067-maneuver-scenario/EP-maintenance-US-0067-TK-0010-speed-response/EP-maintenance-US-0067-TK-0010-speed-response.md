---
ticket: EP-maintenance-US-0067-TK-0010
story: EP-maintenance-US-0067
stage: done
---

# Снизить ускорение и плавно показывать текущую скорость

[История](../EP-maintenance-US-0067-maneuver-scenario.md) · [Шкала скорости](../EP-maintenance-US-0067-TK-0009-speed-markers/EP-maintenance-US-0067-TK-0009-speed-markers.md)

Для двигателя `module.engine.basic` установить разгон и торможение 40 м/с² при прежнем пределе 6 000 м/с. Засечка и число под шкалой следуют скорости корабля в каждом кадре между снимками состояния. Цель сохраняется, на паузе показание замирает.

Область изменений — клиентские `modules-engine.json`, `GameSessionScreen.NavigationSpeed.cs` и проверки `NavigationSpeedPanelTests`, `VoyageFuelContentTests`.

[Клиентские тесты](D:/DeepSpaceSaga/artifacts/validation/speed-response/1797531638462/SpeedResponse.trx) прошли 57 из 57. Проверены разгон и торможение между снимками, пауза, переход с ×1 на ×5, достижение цели без перелёта и настройки двигателя. Для этого запуска применён `-p:NoWarn=xUnit2031` из-за существующего замечания в `Ep0055Us0016Tk0003Tests.cs` на строке 60. Ручная приёмка открыта.
