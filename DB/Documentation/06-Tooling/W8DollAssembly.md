# Как собрать куклу W8 в сторонней программе

> **Архив W8.** Инструкция относится к прежнему набору. Ссылки на файлы W8 ведут к их версиям в Git. Пути внутри набора отсчитываются от архивной папки W8. Для текущего экипажа см. [W11 и M11](../03-Design/DialoguePortraits.md).

Кадр состоит из двух слоёв: внизу целое тело позы с шеей, поверх него — голова. Если лицо нарисовано на копии `*-BALD-HEAD.png`, полный слой уже совмещён с телом в **(0, 0)**. Если портрет упакован в игровой атлас, положи **одну полную ячейку** в `portrait.drawOrigin`. Это две формы хранения одного рисунка.

## Файлы и координаты

Размер холста, пути к эталонам, имя атласа, размеры ячейки и точку вставки бери из **клиентского манифеста выбранной позы**. Пути `referenceBody` и `referenceHead` отсчитываются от каталога соответствующего `pose.json`. Игровые атласы лежат в `W8/Portraits/<id>/`, имя каталога персонажа строчное.

| Поза и манифест | Нижний слой для примерки | Холст для рисования лица | Размер полного кадра | Игровой атлас | Ячейка | Вставка ячейки |
|---|---|---|---|---|---|---|
| [Стойка в три четверти вправо](https://github.com/SuhilovVitaly/DSS/blob/0de1185f0dddbb1e8be6cc3a4264ac8fbcc3cbdd/src/DeepSpaceSaga.Client/Images/Persons/W8/Clothes/ThreeQuarterOutfit/Templates/pose.json) | [STANDING-HEADLESS.png](https://github.com/SuhilovVitaly/DSS/blob/0de1185f0dddbb1e8be6cc3a4264ac8fbcc3cbdd/src/DeepSpaceSaga.Client/Images/Persons/W8/Templates/STANDING-HEADLESS.png) | [STANDING-BALD-HEAD.png](https://github.com/SuhilovVitaly/DSS/blob/0de1185f0dddbb1e8be6cc3a4264ac8fbcc3cbdd/src/DeepSpaceSaga.Client/Images/Persons/W8/Templates/STANDING-BALD-HEAD.png) | 282×747 | `threequarter.png`, 720×190 | 144×190 | **(60, 0)** |
| [Пленник](https://github.com/SuhilovVitaly/DSS/blob/0de1185f0dddbb1e8be6cc3a4264ac8fbcc3cbdd/src/DeepSpaceSaga.Client/Images/Persons/W8/Clothes/Prisoner/Templates/pose.json) | [PRISONER-MANNEQUIN.png](https://github.com/SuhilovVitaly/DSS/blob/0de1185f0dddbb1e8be6cc3a4264ac8fbcc3cbdd/src/DeepSpaceSaga.Client/Images/Persons/W8/Templates/PRISONER-MANNEQUIN.png) | [PRISONER-BALD-HEAD.png](https://github.com/SuhilovVitaly/DSS/blob/0de1185f0dddbb1e8be6cc3a4264ac8fbcc3cbdd/src/DeepSpaceSaga.Client/Images/Persons/W8/Templates/PRISONER-BALD-HEAD.png) | 480×747 | `prisoner.png`, 680×144 | 136×144 | **(75, 338)** |

Координаты отсчитываются от левого верхнего угла, X вправо, Y вниз. Если редактор отсчитывает координаты **от нижнего левого угла** и привязывает ячейку за её нижний левый угол, используй `(x, высота холста − y − высота ячейки)`. Получится **(60, 557)** для стойки и **(75, 265)** для пленника. Пока выставляешь слои, сохраняй прозрачные поля PNG.

## Примерка при рисовании на BALD-HEAD

1. Открой `referenceBody` в исходном размере. Поверх него положи **рабочую копию** `referenceHead` в `referenceDrawOrigin`, для обеих поз это (0, 0). В стойке файл `STANDING-MANNEQUIN.png` с уже нарисованной головой служит образцом пропорций. Для послойной сборки используй тело без головы из таблицы.
2. Рисуй лицо и эмоции внутри альфа-канала кожи шаблона. Сохраняй наклон черепа, посадку уха, форму и сглаживание края под челюстью. Волосы рисуй отдельным слоем поверх лица. Открытая шея и ворот принадлежат нижнему слою. Для каждой позы используй её собственную голову. [Промпт для портретов и эмоций W8](W8BaldHeadCharacterCodexPrompt.md)
3. При примерке включи тело. При 1:1 осмотри стык от ближнего уха до подбородка сначала с открытой шеей и отключёнными волосами, затем с причёской. У пленника голова должна закрывать наклонный срез шеи. На светлом и тёмном фоне проверь край на просветы и кайму. Во всех пяти выражениях голова остаётся на месте.
4. Для упаковки скрой тело, оставь лицо и волосы. С полного холста извлеки прямоугольник с левым верхним углом `portrait.drawOrigin` и размером `portrait.cellSize`. Проверь, что он вмещает все видимые пиксели головы, включая сглаженные кончики волос. Скопируй ячейку в атлас в её исходном размере.

## Сборка из игрового атласа

1. Положи тело позы или готовый костюм в (0, 0). Используй его целиком, включая верхний срез шеи.
2. Открой `Portraits/<id>/<portrait.file>`. Найди индекс эмоции `i` в массиве `expressions` манифеста, начиная с нуля. Если размер ячейки `w × h`, вырежи из атласа прямоугольник `(i × w, 0)` размером `w × h`. Оставь прозрачные поля вокруг лица.
3. Положи ячейку на тело в `portrait.drawOrigin` при масштабе 1:1, непрозрачности слоя 100% и режиме **Normal / source-over**. Голова из атласа занимает место контрольного слоя `BALD-HEAD`. Если импортёр уже обрезал слева и сверху `dx` и `dy` прозрачных пикселей, при привязке за верхний левый угол обрезанного изображения используй `(x + dx, y + dy)`.
4. Сохрани кадр на полном холсте позы в **PNG RGBA8 sRGB с прямой альфой**. Для проверки упаковки снова открой сохранённый атлас и собери все пять эмоций. Если доступен исходный слой портрета, сравни его с восстановленной ячейкой в координатах полного холста: альфа и RGB видимых пикселей должны совпасть.

| Левый край ячейки в атласе | neutral | pain | anger | joy | pleasure |
|---|---:|---:|---:|---:|---:|
| Стойка, X | 0 | 144 | 288 | 432 | 576 |
| Пленник, X | 0 | 136 | 272 | 408 | 544 |

**Пример — 73R83G, эмоция `joy`.** Для стойки вырежи из [threequarter.png](https://github.com/SuhilovVitaly/DSS/blob/3b3184249830c4a238b04dd4111ffc96503deb22/src/DeepSpaceSaga.Client/Images/Persons/W8/Portraits/73r83g/threequarter.png) ячейку 144×190 с начала (432, 0) и поставь её в (60, 0) на `STANDING-HEADLESS.png`. Для пленника вырежи из [prisoner.png](https://github.com/SuhilovVitaly/DSS/blob/3b3184249830c4a238b04dd4111ffc96503deb22/src/DeepSpaceSaga.Client/Images/Persons/W8/Portraits/73r83g/prisoner.png) ячейку 136×144 с начала (408, 0) и поставь её в (75, 338) на `PRISONER-MANNEQUIN.png`. [Примерки обеих поз при 1:1](https://github.com/SuhilovVitaly/DSS/blob/0de1185f0dddbb1e8be6cc3a4264ac8fbcc3cbdd/src/DeepSpaceSaga.Client/Images/Persons/W8/Templates/Preview/W8-portrait-fittings.png)

## Выбор размера костюма

Для новых дизайнов выпускается **Medium** в обеих позах. Одежда повторяет тело эталонного манекена. При смене позы выбери тот же зарегистрированный `outfitId` в её манифесте. Возьми PNG костюма из `outfits[outfitId]` и соответствующую маску открытой кожи из `masks.skinByOutfit[outfitId]`. Для стойки эти пути отсчитываются от корня W8, для пленника — от `Clothes/Prisoner/Templates`. Для примерки без зарегистрированного костюма используй `referenceBody`. [Правила выпуска костюмов](ThreeQuarterOutfitCodexPrompt.md)

Костюм заменяет нижний слой и сохраняет точку вставки головы. Базовый полутон открытой кожи задан в `referenceSkinTone` и в поле `skinTone` файла `Portraits/<id>/settings.json`. Для этих шаблонов это sRGB `#C98E6E`. При совпадении тона собирай PNG в исходных цветах. [Правила тона кожи W8](ThreeQuarterCharacterSkinTone.md)
