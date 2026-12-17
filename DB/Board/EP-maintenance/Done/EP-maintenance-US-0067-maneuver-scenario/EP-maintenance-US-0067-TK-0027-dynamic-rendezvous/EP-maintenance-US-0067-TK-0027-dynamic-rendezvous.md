---
ticket: EP-maintenance-US-0067-TK-0027
story: EP-maintenance-US-0067
stage: done
depends_on: [EP-maintenance-US-0067-TK-0026]
---

# Динамическая «Встреча» на панели навигации

[История](../EP-maintenance-US-0067-maneuver-scenario.md) · [Условия встречи](../../../../EP-0055-navigation-commands/EP-0055-US-0019-rendezvous/EP-0055-US-0019-rendezvous.md)

Кнопка в GameSessionScreen.NavigationSpeed запускает встречу с выбранным контактом одним нажатием. Без доступной цели она неактивна. В PilotNavigation и CoastIntercept проверять сближение раз в секунду движения, сохранять подходящую траекторию и пересчитывать её при изменениях. При временной недостижимости преследовать цель. Сохранять тягу пилота до финального согласования скорости и курса через RendezvousPlan.

## Проверка

Прошли [62 теста движения](D:/DeepSpaceSaga/artifacts/validation/dynamic-rendezvous/1797541835513/Motion.trx), [45 тестов движка](D:/DeepSpaceSaga/artifacts/validation/dynamic-rendezvous/1797541835513/Engine.trx) и [160 тестов клиента](D:/DeepSpaceSaga/artifacts/validation/dynamic-rendezvous/1797541835513/Client.trx). CoastInterceptTests проверяют повторное использование курса, пересчёт при изменении позиции, курса и скорости цели, неравные шаги и переход к торможению. PilotSpeedEngineTests проверяют сохранение тяги, преследование, восстановление траектории и загрузку сохранения. CoastInterceptViewTests проверяют кнопку при масштабах 100% и 150%, блокировку без контакта, одиночную отправку приказа и прогноз до синхронизации без маркера пролёта. Ручная приёмка открыта.
