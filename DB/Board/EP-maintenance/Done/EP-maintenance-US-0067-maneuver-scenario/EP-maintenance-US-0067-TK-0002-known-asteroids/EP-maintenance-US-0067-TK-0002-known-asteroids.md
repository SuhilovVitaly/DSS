---
ticket: EP-maintenance-US-0067-TK-0002
story: EP-maintenance-US-0067
stage: done
---

# Сделать все 500 астероидов доступными для перехвата

[История](../EP-maintenance-US-0067-maneuver-scenario.md) · [Манёвры EP-0055](../../../../EP-0055-navigation-commands/Documentation.md)

В Default_500 половина астероидов отображалась только на карте, включая AST-0350. Для новой игры на полигоне все 500 исходных астероидов отмечены как известные. Изменены только 250 флагов isKnown. Правила наблюдения в других сценариях и существующие сохранения не менялись.

## Проверка

ManeuverScenarioTests.AllScenarioAsteroidsAreContactsAndAst0350AcceptsIntercept проверяет каждый ID от AST-0001 до AST-0500 и подтверждает выполнение Intercept для AST-0350 в локальной сессии. Сборка Release прошла. Пройдены все 12 проверок без запуска игры. Результаты в D:/DeepSpaceSaga/artifacts/validation/default-500-known/1797526607161/contacts.trx.
