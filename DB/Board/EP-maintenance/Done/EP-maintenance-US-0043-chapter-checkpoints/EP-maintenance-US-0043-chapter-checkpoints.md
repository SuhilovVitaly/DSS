---
epic: EP-maintenance
stage: done
id: EP-maintenance-US-0043
title: "Надёжность команд и сохранения главы"
---

# Надёжность команд и сохранения главы

Исправления по ревью EP-0053.

- [EP-maintenance-US-0043-TK-0001](EP-maintenance-US-0043-TK-0001-receipts/EP-maintenance-US-0043-TK-0001-receipts.md) — Чтение диалога не забирает квитанции мира.
- [EP-maintenance-US-0043-TK-0002](EP-maintenance-US-0043-TK-0002-retry/EP-maintenance-US-0043-TK-0002-retry.md) — После сбоя записи сессия ждёт повтора исходной команды.
- [EP-maintenance-US-0043-TK-0003](EP-maintenance-US-0043-TK-0003-client/EP-maintenance-US-0043-TK-0003-client.md) — Магазин, анкета и скан повторяют запись без второй операции.

## Проверка

Рабочие правки к cb376a7fd. Все 232 проверки прошли, включая 191 проверку из итоговой выборки EP-0053. [Engine, 121](D:/DeepSpaceSaga/artifacts/validation/ep0053-fixes/1797258310862/Engine.trx), [Client, 88](D:/DeepSpaceSaga/artifacts/validation/ep0053-fixes/1797258310862/Client.trx), [Contracts, 16](D:/DeepSpaceSaga/artifacts/validation/ep0053-fixes/1797258310862/Contracts.trx), [DialogueEditor, 7](D:/DeepSpaceSaga/artifacts/validation/ep0053-fixes/1797258310862/DialogueEditor.trx). Сборки Release [working](D:/DeepSpaceSaga/artifacts/validation/ep0053-fixes/1797258310862/working.log) и [public](D:/DeepSpaceSaga/artifacts/validation/ep0053-fixes/1797258310862/public.log) проверены без запуска игры. [Форматирование](D:/DeepSpaceSaga/artifacts/validation/ep0053-fixes/1797258310862/format.log) изменённых C# и git diff --check прошли. Визуальная приёмка владельцем остаётся открытой.
