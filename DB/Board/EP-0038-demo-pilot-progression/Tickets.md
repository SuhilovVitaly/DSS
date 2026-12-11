# EP-0038 — реестр исполнения

Общая ветка `feature/ep-0043-demo-sequence`. База эпика `5fb1503a`. Внешние тикеты EP-0032-US-0002-TK-0003 и EP-0033-US-0004-TK-0004 имеют статус implemented в канонических карточках. Сначала контракты и данные, затем Engine, локализация и экран по зависимостям каждой истории.

| Тикет | Состояние | Зависит от |
|---|---|---|
| [EP-0038-US-0001-TK-0001-contracts](EP-0038-US-0001-earned-experience/EP-0038-US-0001-TK-0001-contracts/EP-0038-US-0001-TK-0001-contracts.md) | Реализован | [EP-0032-US-0002-TK-0003-client, EP-0033-US-0004-TK-0004-client] |
| [EP-0038-US-0001-TK-0002-content](EP-0038-US-0001-earned-experience/EP-0038-US-0001-TK-0002-content/EP-0038-US-0001-TK-0002-content.md) | Реализован | [EP-0038-US-0001-TK-0001-contracts] |
| [EP-0038-US-0001-TK-0003-engine](EP-0038-US-0001-earned-experience/EP-0038-US-0001-TK-0003-engine/EP-0038-US-0001-TK-0003-engine.md) | Реализован | [EP-0038-US-0001-TK-0002-content] |
| [EP-0038-US-0001-TK-0004-client](EP-0038-US-0001-earned-experience/EP-0038-US-0001-TK-0004-client/EP-0038-US-0001-TK-0004-client.md) | Реализован | [EP-0038-US-0001-TK-0005-localized-feedback] |
| [EP-0038-US-0001-TK-0005-localized-feedback](EP-0038-US-0001-earned-experience/EP-0038-US-0001-TK-0005-localized-feedback/EP-0038-US-0001-TK-0005-localized-feedback.md) | Реализован | [EP-0038-US-0001-TK-0003-engine] |
| [EP-0038-US-0002-TK-0001-contracts](EP-0038-US-0002-two-promotions/EP-0038-US-0002-TK-0001-contracts/EP-0038-US-0002-TK-0001-contracts.md) | Реализован | [EP-0038-US-0001-TK-0004-client] |
| [EP-0038-US-0002-TK-0002-engine](EP-0038-US-0002-two-promotions/EP-0038-US-0002-TK-0002-engine/EP-0038-US-0002-TK-0002-engine.md) | Реализован | [EP-0038-US-0002-TK-0001-contracts] |
| [EP-0038-US-0002-TK-0003-client](EP-0038-US-0002-two-promotions/EP-0038-US-0002-TK-0003-client/EP-0038-US-0002-TK-0003-client.md) | Реализован | [EP-0038-US-0002-TK-0004-localized-feedback] |
| [EP-0038-US-0002-TK-0004-localized-feedback](EP-0038-US-0002-two-promotions/EP-0038-US-0002-TK-0004-localized-feedback/EP-0038-US-0002-TK-0004-localized-feedback.md) | Реализован | [EP-0038-US-0002-TK-0002-engine] |
| [EP-0038-US-0003-TK-0001-contracts](EP-0038-US-0003-crew-history/EP-0038-US-0003-TK-0001-contracts/EP-0038-US-0003-TK-0001-contracts.md) | Реализован | [EP-0038-US-0002-TK-0003-client] |
| [EP-0038-US-0003-TK-0002-engine](EP-0038-US-0003-crew-history/EP-0038-US-0003-TK-0002-engine/EP-0038-US-0003-TK-0002-engine.md) | Реализован | [EP-0038-US-0003-TK-0001-contracts] |
| [EP-0038-US-0003-TK-0003-client](EP-0038-US-0003-crew-history/EP-0038-US-0003-TK-0003-client/EP-0038-US-0003-TK-0003-client.md) | Реализован | [EP-0038-US-0003-TK-0004-localized-feedback] |
| [EP-0038-US-0003-TK-0004-localized-feedback](EP-0038-US-0003-crew-history/EP-0038-US-0003-TK-0004-localized-feedback/EP-0038-US-0003-TK-0004-localized-feedback.md) | Реализован | [EP-0038-US-0003-TK-0002-engine] |
| [EP-0038-US-0004-TK-0001-current-contracts](EP-0038-US-0004-documentation/EP-0038-US-0004-TK-0001-current-contracts/EP-0038-US-0004-TK-0001-current-contracts.md) | Реализован | [EP-0038-US-0001-TK-0004-client, EP-0038-US-0002-TK-0003-client, EP-0038-US-0003-TK-0003-client] |
| [EP-0038-US-0004-TK-0002-board-status](EP-0038-US-0004-documentation/EP-0038-US-0004-TK-0002-board-status/EP-0038-US-0004-TK-0002-board-status.md) | Реализован | [EP-0038-US-0004-TK-0001-current-contracts] |

## US-0001

TK-0001 c0d510e8, TK-0002 efb35f82, TK-0003 7cc0e963, TK-0005 72a0cd92, TK-0004 b673273f, исправление 93e804cc. Contracts 3/3, Engine 11/11, Client 7/7 (us1-Contracts, us1-Engine, us1-final-Client).

## US-0002

TK-0001 e4ae8d8a, TK-0002 65c607d8, TK-0004 fc224112, TK-0003 95c1bfa2. Contracts 6/6, Engine 12/12, Client 12/12.

## US-0003

TK-0001 f7177cb4, TK-0002 ed4b4078, TK-0004 fbba192e, TK-0003 a0bb0977. Contracts 9/9, Engine 13/13, Client 18/18.

## US-0004

TK-0001 fbf977ea, TK-0002 8b66092f. 4 истории, 15 тикетов, 0 циклов и недоступных ссылок; нормативные документы 7/7; тематический эпик 121/121.
