---
ticket: EP-maintenance-US-0067-TK-0004
story: EP-maintenance-US-0067
stage: done
---

# Оставить на полигоне 20 известных движущихся целей

[История](../EP-maintenance-US-0067-maneuver-scenario.md)

В рабочем каталоге полигон называется Maneuver Range - 20 Asteroids. Идентификатор default_500 и путь сохранены. На старте AST-0001…AST-0020 видны и известны. При создании мира генератор задаёт каждому из них курс в пределах полного оборота и скорость от 10 до 90 % максимума двигателя. Цели летят по прямой и могут покидать экран. Станция и процедурные пояса сохранены.

## Проверка

ManeuverScenarioTests проверяет первый кадр 1280×720 и 1920×1080, контакты, выполнение приказов встречи и изменения скорости, повторяемость по зерну мира, смену курсов и скоростей на другом зерне и восстановление из сохранения. В итоговых подборках прошли 327 клиентских и 156 движковых проверок. Ручная приёмка открыта.

В расширенной подборке движка прошли 46 из 57 проверок. Девять ошибок в CatalogCompatibilityTests и две в ScenarioGroupTranslationTests касаются контекста сохранений, каталога, ресурсов и списка поставляемых сценариев. Эти проверки остаются открытыми.

[ClientFinal](D:/DeepSpaceSaga/artifacts/validation/maneuvers20/1797526843569/ClientFinal.trx) [EngineFinal](D:/DeepSpaceSaga/artifacts/validation/maneuvers20/1797526843569/EngineFinal.trx) [Engine](D:/DeepSpaceSaga/artifacts/validation/maneuvers20/1797526843569/Engine.trx)
