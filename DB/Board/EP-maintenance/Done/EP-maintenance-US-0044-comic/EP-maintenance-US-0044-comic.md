---
epic: EP-maintenance
story: EP-maintenance-US-0044-comic
title: "Комикс для сюжетных диалогов"
stage: done
dependencies: []
created: 2026-12-15T10:33:55.117Z
source_request: "Да, давай сделаем комикс универсальным для всех сюжетных диалогов, как в старой засаде. И редактор диалогов тоже под это адаптируй."
current_review: complete
revision: 1
---

# Комикс для сюжетных диалогов

## Входное техническое задание
По поручению владельца распространить оформление BeaconStoryboard.Draw на сюжетные диалоги и предпросмотр. Связано с [EP-0053](../../../EP-0053-aurora-chapter-one/Documentation.md), US-0002 и US-0003.

## User story
Игрок видит реплики в облачках, крупные портреты и сюжетные иллюстрации, выбирает ответ мышью и клавиатурой.

## Acceptance criteria
- AC-1. [EP-maintenance-US-0044-TK-0001-view](EP-maintenance-US-0044-TK-0001-view/EP-maintenance-US-0044-TK-0001-view.md) — Передавать композицию и участника с ресурсами мира без изменения слота.
- AC-2. [EP-maintenance-US-0044-TK-0002-binding](EP-maintenance-US-0044-TK-0002-binding/EP-maintenance-US-0044-TK-0002-binding.md) — Проверять композицию и слушателя до открытия сценария и передавать их клиенту.
- AC-3. [EP-maintenance-US-0044-TK-0003-panels](EP-maintenance-US-0044-TK-0003-panels/EP-maintenance-US-0044-TK-0003-panels.md) — Вывести комикс с прокруткой, подписями, выбором ответа и прежним вводом.
- AC-4. [EP-maintenance-US-0044-TK-0004-scenes](EP-maintenance-US-0044-TK-0004-scenes/EP-maintenance-US-0044-TK-0004-scenes.md) — Поставить кадры пролёта, контакта, допроса и архива.
- AC-5. [EP-maintenance-US-0044-TK-0005-docking](EP-maintenance-US-0044-TK-0005-docking/EP-maintenance-US-0044-TK-0005-docking.md) — Проверить служебную стыковку в отдельном сценарии Default.

## Non-goals
Смена механики, специальной анкеты и состава служебных сцен редактора.

## Dependencies
Существующие DialogueScreen.Render и ScenarioResourcesView.

## Approved ticket map
Порядок соответствует критериям выше.

## Completion evidence
Кадры проверены в RU и EN, клиент рисовал без окна при 1280×720 и 1920×1080. В редакторе проверены выбор собеседника, отмена, экспорт и открытие пакета. В браузере проверены переходы на копии сборки.

## Gaps and backlog
Образцы динамических ролей в редакторе берутся из каталога.

## Review log
2026-12-15T10:33:55.117Z · Поручение на реализацию. Декомпозиция рабочая, приёмка открыта.

## Результат

Реализовано локально. [Проверки и кадры](D:/DeepSpaceSaga/artifacts/validation/dialogue-comic/1797330793581/Validation.md) · 18 Engine, 42 Client, 2 Contracts и 8 DialogueEditor прошли. Окно игры не запускалось. Приёмка владельцем открыта.
