---
epic: EP-0048-aurora-system
story: EP-0048-US-0005-profile-regression
ticket: EP-0048-US-0005-TK-0003-installed-assets
title: Проверить установленные профили с полным набором ресурсов
stage: implemented
approval_kind: workflow
layer: client
depends_on: [EP-0048-US-0005-TK-0002-matrix]
files_touched: 2
serves: [AC-01]
---

# Проверить установленные профили с полным набором ресурсов

## Why

[AC-01](../EP-0048-US-0005-profile-regression.md). us5-dev ожидал Demo в обоих профилях и не копировал общие кадры в отрицательном примере.

## Decisions

Отдельное исправление после db7a0bf1dda93d264064e88b4132fb6a23e5f26c по разделу 3 промта.

## Assumptions

Сохранить прежние проверки и их критерии.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `tests/DeepSpaceSaga.Client.Tests/Ep0050Us0004Tk0001PublishContentTests.cs` | См. воспроизведение | Сверять установленного владельца и копировать полный перечень зависимостей перед поломкой одного кадра. |
| `tools/DeepSpaceSaga.Performance.Tests/Ep0048Us0005Tk0002MatrixTests.cs` | См. воспроизведение | Сверять установленного владельца и копировать полный перечень зависимостей перед поломкой одного кадра. |

## Public API after the change

Без изменений.

## Implementation steps

Сверять установленного владельца и копировать полный перечень зависимостей перед поломкой одного кадра.

## Out of scope

Несвязанные изменения поведения.

## Invariants

Сохранить независимые проверки исходных данных.

## Tests

VerifyPublishContent и VerifyMatrix, us5b. Лимит 300000 мс. TRX в validation.

## Definition of Done

Воспроизведение устранено. Повторены проверки истории.

## Self-containment check

Источники и тесты доступны в checkout.

## Реализация

Ожидания привязаны к профилю, отрицательная копия содержит все зависимости из проверенного списка.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0005 по разделу Tests. [Реестр](../../Execution.md).
