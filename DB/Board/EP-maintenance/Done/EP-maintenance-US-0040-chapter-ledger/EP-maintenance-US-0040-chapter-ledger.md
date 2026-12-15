---
epic: EP-maintenance
stage: done
id: EP-maintenance-US-0040
title: "Проверка сохранений и квитанций заказов"
---

# Проверка сохранений и квитанций заказов

Исправления по ревью EP-0053.

- [EP-maintenance-US-0040-TK-0001](EP-maintenance-US-0040-TK-0001-payment/EP-maintenance-US-0040-TK-0001-payment.md) — Квитанция показывает удержание и чистую выплату.
- [EP-maintenance-US-0040-TK-0002](EP-maintenance-US-0040-TK-0002-proof/EP-maintenance-US-0040-TK-0002-proof.md) — Оплаченный заказ нельзя открыть повторно.
- [EP-maintenance-US-0040-TK-0003](EP-maintenance-US-0040-TK-0003-contacts/EP-maintenance-US-0040-TK-0003-contacts.md) — Отвергать потерю пассажирского договора и невозможный контакт.
- [EP-maintenance-US-0040-TK-0004](EP-maintenance-US-0040-TK-0004-scan/EP-maintenance-US-0040-TK-0004-scan.md) — Проверять исчезновение факта скана при чтении Save22.
- [EP-maintenance-US-0040-TK-0005](EP-maintenance-US-0040-TK-0005-receipt-ui/EP-maintenance-US-0040-TK-0005-receipt-ui.md) — В журнале и итогах боя показать удержание и сумму на руки.

## Проверка

Рабочие правки к cb376a7fd. Все 232 проверки прошли, включая 191 проверку из итоговой выборки EP-0053. [Engine, 121](D:/DeepSpaceSaga/artifacts/validation/ep0053-fixes/1797258310862/Engine.trx), [Client, 88](D:/DeepSpaceSaga/artifacts/validation/ep0053-fixes/1797258310862/Client.trx), [Contracts, 16](D:/DeepSpaceSaga/artifacts/validation/ep0053-fixes/1797258310862/Contracts.trx), [DialogueEditor, 7](D:/DeepSpaceSaga/artifacts/validation/ep0053-fixes/1797258310862/DialogueEditor.trx). Сборки Release [working](D:/DeepSpaceSaga/artifacts/validation/ep0053-fixes/1797258310862/working.log) и [public](D:/DeepSpaceSaga/artifacts/validation/ep0053-fixes/1797258310862/public.log) проверены без запуска игры. [Форматирование](D:/DeepSpaceSaga/artifacts/validation/ep0053-fixes/1797258310862/format.log) изменённых C# и git diff --check прошли. Визуальная приёмка владельцем остаётся открытой.
