---
epic: EP-0063-w4-to-w11
title: "Замена женских портретов W4 на W11 и вывод W4 из игры"
stage: draft
created: 2026-12-30T06:34:45Z
source_request: "сделай анализ использования портретов персонажей вида W4 и замену на W11 с последующим выведением из игры ненужных ассетов старого типа и лишнего кода. Составь эпик для этой замены. Потом создай еще один эпик с поиском и удалением нерабочего кода, неиспользуемых ассетов, логик и модулей. в этом эпике сделай стори на оптимизацию и очистку всех скиллов и правил от мусора"
current_review: US-0001-review
---

# Замена женских портретов W4 на W11 и вывод W4 из игры

## Задание и решения

> сделай анализ использования портретов персонажей вида W4 и замену на W11 с последующим выведением из игры ненужных ассетов старого типа и лишнего кода. Составь эпик для этой замены. Потом создай еще один эпик с поиском и удалением нерабочего кода, неиспользуемых ассетов, логик и модулей. в этом эпике сделай стори на оптимизацию и очистку всех скиллов и правил от мусора

**D-01.** Первая часть запроса задаёт порядок работ. Сначала заменить портреты, затем вывести из игры ненужные файлы и код W4. Общая очистка относится к [EP-0064](../EP-0064-project-cleanup/Documentation.md).

**D-02.** Ответ пользователя, записан 2026-12-30T06:34:45Z, время записи по UTC.

> Использовать только текущие W11 и допустить повторы у второстепенных персонажей

Новые лица и костюмы не требуются. Совпадение внешности не объединяет персонажей, их диалоги и данные. Приложений нет. Запрос и ответ определяют продуктовый результат. Правила работы взяты из [руководства](../../Documentation/00-Process/AGENTS.md), игровой контракт из [требований](../../Documentation/01-Requirements/EngineRequirements.md). Исторические карточки объясняют старые ссылки.

## Анализ использования W4

Срез рабочего дерева на базе `615f6b4c7`. Пути ниже относительно корня DSS. Проверены исходники, JSON, список файлов и контрольные суммы. Игра не запускалась.

### Что попадёт под замену

| Набор | Фактический состав | Значение для замены |
|---|---|---|
| W4 | В `src/DeepSpaceSaga.Client/Images/Persons/W4` есть 55 PNG в Portraits, три PNG одежды в Clothes и два JSON. 60 файлов под маской поставки занимают 23 945 334 байта (22,84 МиБ). | Это объём исходных файлов под маской, экономию проверять по двум сопоставимым поставкам. Три явно описанных портрета не исчерпывают набор. Остальные находятся обходом папки. |
| W11 | `src/DeepSpaceSaga.Client/Images/Persons/W11.pack/manifest.json:4` содержит 20 архивов и 360 записей кадров. SHA-256 всех 20 ZIP совпал с манифестом. По 180 кадров portrait 512×512 и full 1024×2048. | 20 лиц × 3 костюма × 3 эмоции × 2 размера. Для диалогов использовать зарегистрированный кадр portrait. Совпадение хешей архива не доказывает правильную отрисовку. |

Источники подсчёта — `src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj:18-27`, `src/DeepSpaceSaga.Client/Images/Persons/W4/parts.json:3`, `src/DeepSpaceSaga.Client/Portraits/PortraitAssetRepository.cs:66-86`. Сверка W11 по полям packs и frames. Костюмы IVORYFLIGHT, ONYXWING, OXBLOODAEGIS, выражения indifference, fear, rage. [Регистрация кадров](../../Documentation/03-Design/DialoguePortraits.md).

Все 20 лиц уже имеют назначения. Десять входят в женский набор событий (`src/DeepSpaceSaga.Engine/EventPortraits.cs:9-25`). Остальные десять встречаются в стартовом экипаже, ролях и найме (`src/DeepSpaceSaga.Client/Data/Ships/starter-carrier.json:152-201`, `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/ScenarioContent.json:32-48`, `src/DeepSpaceSaga.Engine/SimulationEngine.CrewRecruitment.cs:121`). Колода событий перемешивается и расходуется отдельно. Выбор лица второстепенного сотрудника не должен менять следующего пленного.

### Откуда приходит портрет

В JSON каталогов `src/DeepSpaceSaga.Client/Data` и `src/DeepSpaceSaga.Client/Scenarios` прямых ссылок W4 не обнаружено. Разбор поля gameState.spaceObjects[].stationCrew в восьми scenario.json показал десять записей. У девяти отсутствует portraitImage.

| Сценарий и строки в Scenarios/…/scenario.json | Назначение |
|---|---|
| Default:35, Default_500:157, Tutorial:36, Demo:36, Aurora:36 | По одному оператору без явного портрета. |
| Docked:235, Undocked:234 | По два сотрудника без портрета. Одного имени недостаточно для различения ролей. |
| AuroraV2:36–41 | У CHR-0003 задана Marina_Ayala в OXBLOODAEGIS. У того же ID в Default другое имя и явного портрета нет. |

1. **Новая игра, выбор сценария и загрузка.** `src/DeepSpaceSaga.Engine/Content/EngineContentLoader.cs:72,99,127,192-201` перечисляет PNG из FemaleFolder в стабильном порядке. В `src/DeepSpaceSaga.Contracts/CharacterPortraits.cs:6-9` и папка, и DefaultFemale ведут в W4. При пустом списке используется этот же старый набор через запасной путь (`src/DeepSpaceSaga.Engine/SimulationEngine.cs:146`). Простое исключение файлов оставит битую ссылку.
2. **Станция.** `src/DeepSpaceSaga.Engine/SimulationEngine.cs:2202-2237` отдаёт приоритет явному значению. Иначе seed мира, ID станции и сотрудника определяют выбор из списка. Запись слота сохраняет выбранную строку, снимок передаёт её оператору (`src/DeepSpaceSaga.Engine/SimulationEngine.cs:944,1527-1536`, `src/DeepSpaceSaga.Contracts/ObjectMotionSnapshot.cs:85`). При восстановлении слота LocalClient создаёт и проверяет мир (`src/DeepSpaceSaga.Engine.LocalClient/SaveSlotRepository.cs:58-63`).
3. **Активный разговор.** `src/DeepSpaceSaga.Engine/Dialogue/SimulationEngine.Dialogue.cs:82-115,173` уже сопоставляет часть старых W10/M10 и сравнивает данные собеседника с кадром. Один портрет может повторяться в нескольких полях. Несогласованная замена способна сделать слот нечитаемым. Текущий формат 22, учитывать переходы с 18–21 (`src/DeepSpaceSaga.Engine/Scenario/ScenarioData.cs:41`, `src/DeepSpaceSaga.Engine/Scenario/ScenarioLoader.cs:133-142`).
4. **Диалоги и обучение.** `src/DeepSpaceSaga.Client/UI/Portraits/DialoguePortraitComposer.cs:14-62` умеет декодировать W11, но собирает старую женскую ветку, включая null и Persons/W/, через W4. Потребители — `src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DialogueScreen.cs:360-367`, `src/DeepSpaceSaga.Client/UI/Screens/Tutorial/TutorialSession.cs:222`, `src/DeepSpaceSaga.Client/UI/Screens/GameSession/DockingTutorial.cs:38-51`. Ключ станции и ключ участника могут различаться. Согласованное назначение должно доходить до обоих экранов. Сохранить обработку asset: и shared:.
5. **Бой и пленные.** Карточка предпочитает явный путь, затем допускает подстановку по псевдониму (`src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/PilotPortraitCatalog.cs:50-79`). У пленного отдельный декодер (`src/DeepSpaceSaga.Client/UI/Portraits/PrisonerPortraits.cs:12-24`). В истории боя и добыче есть проверки равенства портретов (`src/DeepSpaceSaga.Engine/Scenario/DemoCampaignData.cs:234,283,293`). Исправление одного экрана не покрывает эти пути.
6. **Мастерская.** Вне публичной демоверсии доступна кнопка TempCharacterImage (`src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.cs:558-559,2897-2900`, `src/DeepSpaceSaga.Client/UI/SkiaWindow.cs:1602-1607`). По умолчанию выбран W4, есть переключение на M4 и отдельный пресет (`src/DeepSpaceSaga.Client/UI/Screens/TempCharacterImage/TempCharacterImageScreen.cs:45-60,208-213`). Общая инфраструктура нужна для M4. В `src/DeepSpaceSaga.Client/Portraits/PortraitModels.cs:55` также есть префикс W4.
7. **Поставка и инструменты.** Клиент копирует W4 и проверяет оба JSON до сборки (`src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj:24-27,86-89`). W11 уже поставляется и сверяется отдельно (`src/DeepSpaceSaga.Client/W10PortraitPack.targets:24,86`, `tools/DeepSpaceSaga.Performance/AlphaPackage.cs:260`). TetrarchDeck копирует W4 и знает старые имена (`tools/DeepSpaceSaga.TetrarchDeck/DeepSpaceSaga.TetrarchDeck.csproj:19`, `tools/DeepSpaceSaga.TetrarchDeck/Crew.cs:69-72,97`). Отдельная команда подготовки W4 есть в `tools/DeepSpaceSaga.PortraitAssets/Program.cs:7-11`. Внутри Portraits лежит смешанный навык для W4 и M4 (`src/DeepSpaceSaga.Client/Images/Persons/W4/Portraits/character-generator/SKILL.md:1-4`). Удаление каталога целиком заденет и его.
8. **Тесты.** Проверки в `tests/DeepSpaceSaga.Client.Tests/DialoguePortraitComposerTests.cs:16-25,72-86`, `tests/DeepSpaceSaga.Client.Tests/DialogueIntegrationTests.cs:83`, `tests/DeepSpaceSaga.Client.Tests/Carrier/Ep0029Us0010Tk0001Tests.cs:11-12,88-97` привязаны к папке, пикселям или настоящему PNG. Разделить проверку чтения старых ID и проверку актуальной поставки. Синтетические старые входы сохраняют ценность.

### Сопоставление именных назначений

Исходные соответствия из [EP-0029](../EP-0029-unified-carrier-and-torpedoes/Documentation.md) строки 129–136 подтверждает `tests/DeepSpaceSaga.Engine.Tests/Carrier/Ep0029Us0011Tk0001Tests.cs:320-336`. Цели проверены по `src/DeepSpaceSaga.Client/Data/Ships/starter-carrier.json:152-201` и `src/DeepSpaceSaga.Client/Data/Ships/demo-starter-carrier.json:168-208`. В таблице у W4 опущен общий префикс CHR-20260915-, у W11 показаны персонаж и костюм.

| ID члена экипажа | W4 | Текущее назначение W11 |
|---|---|---|
| CHR-PLAYER-DEFENSE | 104309-12BAB0.png | Vera_Lisova / IVORYFLIGHT |
| CHR-PLAYER-EVELYN | 102445-3C5C5D.png | Eleanor_Pike / IVORYFLIGHT |
| CHR-PLAYER-AUDREY | 102448-E2757F.png | Haruka_Senda / ONYXWING |
| CHR-PLAYER-CLAIRE | 104315-4DF131.png | Milagros_Vidal / IVORYFLIGHT |
| CHR-PLAYER-RACHEL | 102447-5F3DEF.png | Eleanor_Pike / OXBLOODAEGIS |

Это ориентир для известных пар роли и прежней ссылки. Смена рисунка не переименовывает сохранённого офицера и не меняет характеристики. У Эвелин и Рэйчел сохраняются разные формы. У сотрудника станции тот же PNG не подтверждает принадлежность к крылу.

## Границы и риски

- **A-01.** Зафиксировать воспроизводимое соответствие для всех 55 известных путей с учётом роли. Для прочих второстепенных лиц допустимы повторы из текущего состава. Не зависеть от порядка ZIP, локали, времени, изменяемого общего RNG или наличия старой папки. Новые назначения и повторная запись поддерживаемого слота используют W11.
- **A-02.** Сохранить прежний формат, проверку целостности и правила недоступного изображения. Не превращать произвольный путь, повреждённую пару полей или неизвестный ID в допустимого героя. Поддержка старых входных строк возможна без растров и сборщика W4.
- **A-03.** Убираем из игры женскую мастерскую W4 и её зависимости, сохраняем рабочую мужскую часть и исходники художника. W10, M10, M4 и M11 не выводятся этим эпиком. Внешние инструменты не должны возвращать W4 в поставку. Изменение общих инструкций ведёт EP-0064.
- **G-01.** Предстоит сверить исторические пути вне нынешних 55, поддерживаемые версии слотов и реальные случаи отсутствующих полей. Нужны воспроизводимые примеры активного разговора, крыла и добычи. Не предполагать, что все версии содержат каждое поле.
- **G-02.** Реальную разницу размера, содержимое обновлённой установки и качество кадрирования в игре ещё не измеряли. До удаления зависимостей проверить потребителей вне клиента.
- **Связанные работы.** [EP-0025](../EP-0025-modular-character-portraits/Documentation.md) описывает прежнюю композицию. [EP-0046](../EP-0046-w10-portrait-pack/Documentation.md) сохранял W4 вне своей области. Учитывать [экипаж](../EP-maintenance/Done/EP-maintenance-US-0064-crew-portraits-11/EP-maintenance-US-0064-crew-portraits-11.md), [события](../EP-maintenance/Done/EP-maintenance-US-0065-event-portraits/EP-maintenance-US-0065-event-portraits.md) и [стыковку](../EP-0062-aurora-manual-docking/Documentation.md). Перенос этих систем заново не требуется.
- **Backlog.** Новые рисунки, изменение сюжета, полная замена мужской мастерской и удаление оригиналов художника вне объёма.

## Предварительный порядок и зависимости

| История | Результат | После |
|---|---|---|
| [EP-0063-US-0001](EP-0063-US-0001-identity-map/EP-0063-US-0001-identity-map.md) | Один и тот же персонаж узнаваем после замены | — |
| [EP-0063-US-0002](EP-0063-US-0002-station-crew/EP-0063-US-0002-station-crew.md) | Новая игра назначает персоналу станций только W11 | US-0001 |
| [EP-0063-US-0003](EP-0063-US-0003-legacy-saves/EP-0063-US-0003-legacy-saves.md) | Старые сохранения продолжают игру с W11 | US-0001 |
| [EP-0063-US-0004](EP-0063-US-0004-screens/EP-0063-US-0004-screens.md) | Собеседник и пилот выглядят одинаково на связанных экранах | US-0002, US-0003 |
| [EP-0063-US-0005](EP-0063-US-0005-workshop/EP-0063-US-0005-workshop.md) | Мастерская и инструменты работают без игровой папки W4 | US-0001 |
| [EP-0063-US-0006](EP-0063-US-0006-retire-code/EP-0063-US-0006-retire-code.md) | Клиент и движок обходятся без старого генератора W4 | US-0004, US-0005 |
| [EP-0063-US-0007](EP-0063-US-0007-delivery/EP-0063-US-0007-delivery.md) | Чистая и обновлённая поставки не содержат W4 | US-0006 |

Сначала определить соответствия, затем проверить новые игры и старые слоты. После сверки экранов можно снять зависимость от мастерской, удалить лишний код и исключить ресурсы из поставки. Независимая проверка инструментов может начаться после US-0001.

## Проверки при реализации

Проверить актуальные назначения, переходы старых слотов и отрисовку на примерах из DialoguePortraitComposerTests, DialogueIntegrationTests, AuroraDockTests, Crew11Tests, EventPortraitTests, PilotPortraitCatalogTests, MalePortraitTests и тестов перевозчика EP-0029. Отдельно сравнить две поставки одного профиля. Оператор проверяет стыковку, разговор, обучение и бой в игровом масштабе.

Проверки автоматизации, ручной осмотр и приёмка владельцем фиксируются отдельно. Для будущих тестов лимит дерева процессов 300000 мс, длинные серии делить по точным ID. Диагностику сохранять в `D:/DeepSpaceSaga/artifacts/validation/ep-0063/<run>/` по [правилам проекта](../../Documentation/00-Process/AGENTS.md).

## Review log

2026-12-30T06:34:45Z — запрос записан в source_request. Решение о составе W11 записано в D-02. Первая история вынесена на рассмотрение. Утверждений историй нет.

## Epic review log

Состав и порядок предложены. Эпик не утверждён, реализация и приёмка не проводились.
