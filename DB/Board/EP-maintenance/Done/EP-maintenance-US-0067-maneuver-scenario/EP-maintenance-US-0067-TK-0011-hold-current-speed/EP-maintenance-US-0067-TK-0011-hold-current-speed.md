---
ticket: EP-maintenance-US-0067-TK-0011
story: EP-maintenance-US-0067
stage: done
---

# Удерживать скорость на момент нажатия

[История](../EP-maintenance-US-0067-maneuver-scenario.md) · [Текущая скорость на шкале](../EP-maintenance-US-0067-TK-0010-speed-response/EP-maintenance-US-0067-TK-0010-speed-response.md)

В нижней панели кнопка «Держать скорость» задаёт скорость корабля на момент нажатия, включая разгон и торможение между снимками. Манёвр с управлением скоростью пилотом сохраняется. Пока команда ожидает подтверждения, повторное нажатие не отправляет второй приказ.

Область изменений — клиентские `GameSessionScreen.NavigationSpeed.cs`, `GameSessionScreen.ManualAxes.cs` и тесты `NavigationSpeedPanelTests`, `ManualManeuverInputTests`.

Кнопка расположена под ползунком, на узкой панели подписана «=». [Проверки клиента без окна игры](D:/DeepSpaceSaga/artifacts/validation/hold-current-speed/1797532005420/HoldSpeed.trx) прошли 57 из 57. Проверены разгон и торможение на маршруте и в свободном полёте, повторное нажатие и расположение при двух масштабах. Использован `-p:NoWarn=xUnit2031` из-за существующего замечания в `Ep0055Us0016Tk0003Tests.cs` на строке 60. Ручная приёмка открыта.
