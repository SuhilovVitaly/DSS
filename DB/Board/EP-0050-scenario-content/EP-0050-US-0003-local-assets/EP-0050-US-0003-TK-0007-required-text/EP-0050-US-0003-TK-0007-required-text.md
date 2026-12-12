---
epic: EP-0050-scenario-content
story: EP-0050-US-0003-local-assets
ticket: EP-0050-US-0003-TK-0007-required-text
title: Проверять обязательные подписи даже без словарей
stage: implemented
approval_kind: workflow
layer: engine
depends_on: [EP-0050-US-0003-TK-0006-continue-slot]
files_touched: 6
serves: [AC-03]
---

# Проверять обязательные подписи даже без словарей

## Why

[AC-03](../EP-0050-US-0003-local-assets.md). Ревью fd5f86d0. Без поля locales или при удалении обеих версий подписи станции UI показывал ключ.

## Decisions

Отдельное исправление после 653d085da1c0fc4d60ef82386bb4e609b5700a49 по разделу 3 промта.

## Assumptions

Сохранить прежние проверки и их критерии.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/Content/ScenarioResources.cs` | См. воспроизведение | Проверить все ссылки по паре локальных либо общих словарей и явно перечислить обязательные подписи кампании |
| `src/DeepSpaceSaga.Engine/Content/ScenarioContent.cs` | См. воспроизведение | Проверить все ссылки по паре локальных либо общих словарей и явно перечислить обязательные подписи кампании |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0050Us0001Tk0001ManifestTests.cs` | См. воспроизведение | Проверить все ссылки по паре локальных либо общих словарей и явно перечислить обязательные подписи кампании |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0050Us0001Tk0002LoadScopeTests.cs` | См. воспроизведение | Проверить все ссылки по паре локальных либо общих словарей и явно перечислить обязательные подписи кампании |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0050Us0007Tk0001SharedImportTests.cs` | См. воспроизведение | Проверить все ссылки по паре локальных либо общих словарей и явно перечислить обязательные подписи кампании |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0050Us0003Tk0003AssetCheckTests.cs` | См. воспроизведение | Проверить все ссылки по паре локальных либо общих словарей и явно перечислить обязательные подписи кампании |

## Public API after the change

Без изменений.

## Implementation steps

Проверить все ссылки по паре локальных либо общих словарей и явно перечислить обязательные подписи кампании

## Out of scope

Несвязанные изменения поведения.

## Invariants

Сохранить независимые проверки исходных данных.

## Tests

VerifyAssetCheck, VerifyManifest, VerifySharedImport и переключение языков. Лимит 300000 мс. TRX в validation.

## Definition of Done

Воспроизведение устранено. Повторены проверки истории.

## Self-containment check

Источники и тесты доступны в checkout.

## Реализация

Проверка пар выполняется также для общих текстов без локального словаря. Явно проверены подписи брифинга, карты, журнала и раскадровки. Контрольные миры получили собственные пары переводов. Добавлены отрицательные случаи полного отсутствия локалей и удаления обеих подписей цели.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0003 по разделу Tests. [Реестр](../../Execution.md).
