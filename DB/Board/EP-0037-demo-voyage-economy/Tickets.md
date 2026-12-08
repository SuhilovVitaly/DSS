# EP-0037 — реестр исполнения

Общая ветка `feature/ep-0043-demo-sequence`. База эпика `aa46b413`. Внешние зависимости EP-0032, EP-0033, EP-0034 и EP-0036 сверены по карточкам Board. Приоритет P0. Порядок внутри историй учитывает локализацию до потребляющего экрана.

| Тикет | Состояние | Зависит от |
|---|---|---|
| [EP-0037-US-0001-TK-0001-trade-balance](EP-0037-US-0001-trade-opportunities/EP-0037-US-0001-TK-0001-trade-balance/EP-0037-US-0001-TK-0001-trade-balance.md) | Реализован | [EP-0034-US-0001-TK-0004-client, EP-0032-US-0004-TK-0004-client, EP-0034-US-0002-TK-0003-client] |
| [EP-0037-US-0001-TK-0002-market-knowledge](EP-0037-US-0001-trade-opportunities/EP-0037-US-0001-TK-0002-market-knowledge/EP-0037-US-0001-TK-0002-market-knowledge.md) | Реализован | [EP-0037-US-0001-TK-0003-localized-feedback] |
| [EP-0037-US-0001-TK-0003-localized-feedback](EP-0037-US-0001-trade-opportunities/EP-0037-US-0001-TK-0003-localized-feedback/EP-0037-US-0001-TK-0003-localized-feedback.md) | Реализован | [EP-0037-US-0001-TK-0001-trade-balance] |
| [EP-0037-US-0002-TK-0001-contracts](EP-0037-US-0002-voyage-profit/EP-0037-US-0002-TK-0001-contracts/EP-0037-US-0002-TK-0001-contracts.md) | Реализован | [EP-0033-US-0001-TK-0004-client, EP-0033-US-0002-TK-0004-client, EP-0033-US-0005-TK-0003-client, EP-0034-US-0005-TK-0002-transport-flow, EP-0036-US-0004-TK-0002-reward-report] |
| [EP-0037-US-0002-TK-0002-engine](EP-0037-US-0002-voyage-profit/EP-0037-US-0002-TK-0002-engine/EP-0037-US-0002-TK-0002-engine.md) | Реализован | [EP-0037-US-0002-TK-0001-contracts] |
| [EP-0037-US-0002-TK-0003-client](EP-0037-US-0002-voyage-profit/EP-0037-US-0002-TK-0003-client/EP-0037-US-0002-TK-0003-client.md) | Реализован | [EP-0037-US-0002-TK-0004-localized-feedback] |
| [EP-0037-US-0002-TK-0004-localized-feedback](EP-0037-US-0002-voyage-profit/EP-0037-US-0002-TK-0004-localized-feedback/EP-0037-US-0002-TK-0004-localized-feedback.md) | Реализован | [EP-0037-US-0002-TK-0002-engine] |
| [EP-0037-US-0003-TK-0001-upgrade-offers](EP-0037-US-0003-first-upgrade/EP-0037-US-0003-TK-0001-upgrade-offers/EP-0037-US-0003-TK-0001-upgrade-offers.md) | Реализован | [EP-0033-US-0003-TK-0004-client, EP-0037-US-0001-TK-0002-market-knowledge] |
| [EP-0037-US-0003-TK-0002-upgrade-comparison](EP-0037-US-0003-first-upgrade/EP-0037-US-0003-TK-0002-upgrade-comparison/EP-0037-US-0003-TK-0002-upgrade-comparison.md) | Реализован | [EP-0037-US-0003-TK-0003-localized-feedback] |
| [EP-0037-US-0003-TK-0003-localized-feedback](EP-0037-US-0003-first-upgrade/EP-0037-US-0003-TK-0003-localized-feedback/EP-0037-US-0003-TK-0003-localized-feedback.md) | Реализован | [EP-0037-US-0003-TK-0001-upgrade-offers] |
| [EP-0037-US-0004-TK-0001-economy-corpus](EP-0037-US-0004-recovery-playtest/EP-0037-US-0004-TK-0001-economy-corpus/EP-0037-US-0004-TK-0001-economy-corpus.md) | Реализован | [EP-0037-US-0002-TK-0003-client, EP-0037-US-0003-TK-0002-upgrade-comparison, EP-0033-US-0004-TK-0004-client] |
| [EP-0037-US-0004-TK-0002-balance-calibration](EP-0037-US-0004-recovery-playtest/EP-0037-US-0004-TK-0002-balance-calibration/EP-0037-US-0004-TK-0002-balance-calibration.md) | Реализован | [EP-0037-US-0004-TK-0001-economy-corpus] |
| [EP-0037-US-0005-TK-0001-current-contracts](EP-0037-US-0005-documentation/EP-0037-US-0005-TK-0001-current-contracts/EP-0037-US-0005-TK-0001-current-contracts.md) | Реализован | [EP-0037-US-0001-TK-0002-market-knowledge, EP-0037-US-0002-TK-0003-client, EP-0037-US-0003-TK-0002-upgrade-comparison, EP-0037-US-0004-TK-0002-balance-calibration] |
| [EP-0037-US-0005-TK-0002-board-status](EP-0037-US-0005-documentation/EP-0037-US-0005-TK-0002-board-status/EP-0037-US-0005-TK-0002-board-status.md) | Реализован | [EP-0037-US-0005-TK-0001-current-contracts] |

## US-0001

TK-0001 `c78235f4`, TK-0003 `9aee84f8`, TK-0002 `cde4e0d9`. Client 84/84 (`us1-final-Client`).

## US-0002

TK-0001 `12dfd687`, TK-0002 `669e94d7`, TK-0004 `14295a56`, TK-0003 `22e9e1dd`, исправление `02daeaa5`. Contracts 3/3, Engine 7/7, Client 37/37 (`us2-Contracts`, `us2-receipts-Engine`, `us2-confirmed-Client`).

## US-0003

TK-0001 `547c9395`, TK-0003 `3f3a567c`, TK-0002 `82336f4f`. Engine 4/4, Client 16/16 (`us3-Engine`, `us3-Client`).

## US-0004

TK-0001 3c161b40, TK-0002 dd3f6f96. Engine 12/12 и Client 19/19, us4-Engine и us4-Client/result.trx.

## US-0005

TK-0001 3e265606, TK-0002 a061d2e7. 8 документов, 0 битых ссылок, Graphify 2569 проверенных файлов, 7 semantic hashes, 0 отсутствующих источников/висячих рёбер/ошибочных позиций; epic-final 156/156.
