---
ticket: EP-maintenance-US-0084-TK-0004
story: EP-maintenance-US-0084
stage: done
---

# Восстановление движения объектов после загрузки

[История](../EP-maintenance-US-0084-slow-orbital-pass.md) · [EP-0055](../../../../EP-0055-navigation-commands/Documentation.md)

## Задача и проверка

Проверить матрицу сохранений шести сценариев штатным путём чтения Save22. Сверить положения, скорость, время и орбиты сразу после загрузки и после продвижения симуляции.

## Code context

- tests/DeepSpaceSaga.Engine.Tests/GeneratedWorldPersistenceTests.cs
- tests/DeepSpaceSaga.Engine.Tests/AuthoritativeOrbitRuntimeTests.cs
- tests/DeepSpaceSaga.Engine.Tests/FullMapCorrectnessCorpusTests.cs
- tests/DeepSpaceSaga.Engine.Tests/SystemCorrectnessCorpusTests.cs

## Результат

Восстановлена проверка позиций и курсов шести пакетов через штатную фабрику сохранений, старый генератор использует единичный масштаб. Все проверки геометрии и непрерывности в обеих версиях генерации прошли.

Проверка выполнена в Release. Протокол — `D:/DeepSpaceSaga/artifacts/validation/solar-navigation/20261221-084853/OrbitWorldEngine.trx`.
