# Редактирование портрета по фотографии и замечания автора

Продолжение [TETRARCH Face Studio](../../../EP-0045-tetrarch-portrait-studio/Documentation.md). Источник замечаний — шесть ZIP из папки «Отчёты» и запрос автора от 3 декабря 2026 года.

- [Исправить портреты из шести отчётов](EP-maintenance-US-0032-TK-0001-reported-portraits/EP-maintenance-US-0032-TK-0001-reported-portraits.md)
- [Собрать портрет по фотографии](EP-maintenance-US-0032-TK-0002-photo-parts/EP-maintenance-US-0032-TK-0002-photo-parts.md)

Версия 1.2.0 для Windows x64. Проверены распаковка MSI и запуск приложения из распакованного комплекта. [Установщик](D:/DeepSpaceSaga/artifacts/validation/tetrarch-face-studio/photo-1796327641672/Tetrarch-Face-Studio-1.2.0-x64.msi) · [Сверка 1247 файлов](D:/DeepSpaceSaga/artifacts/validation/tetrarch-face-studio/photo-1796327641672/review/installer.json)

- [Независимое отключение волос](EP-maintenance-US-0032-TK-0003-optional-hair/EP-maintenance-US-0032-TK-0003-optional-hair.md)

## Проверка версии 1.3.0

Выпуск 1.3.0 включает исправления присланных портретов, раздельную видимость волос и сборку по фото в стиле базового рисунка. Проверены 319 условий редактора, 31 сценарий окна, 15 472 измерения и 16 782 полных портрета. При извлечении MSI совпали все 1247 файлов. [Установщик](D:/DeepSpaceSaga/artifacts/validation/tetrarch-face-studio/session-style-1796369867952/Tetrarch-Face-Studio-1.3.0-x64.msi) · [Художественная сверка](D:/DeepSpaceSaga/artifacts/validation/tetrarch-face-studio/session-style-1796369867952/review/Review.html) · [Состав установщика](D:/DeepSpaceSaga/artifacts/validation/tetrarch-face-studio/session-style-1796369867952/review/installer.json)

## Посадка глаз в версии 1.4.0

В разделе «Глаза» художник выбирает форму лица и подгоняет текущий вид глаз стрелками. Файл для передачи сохраняется в JSON. [Установщик](D:/DeepSpaceSaga/artifacts/validation/tetrarch-face-studio/eye-spacing-1796371702881/Tetrarch-Face-Studio-1.4.0-x64.msi) · [Пример файла со значениями для 288 сочетаний](D:/DeepSpaceSaga/artifacts/validation/tetrarch-face-studio/eye-spacing-1796371702881/review/eye-spacing-handoff.json)

## Центр пары глаз в версии 1.5.0

Автор может независимо сдвигать центр пары по X и Y и менять расстояние между глазами. Для передачи используются один файл, постоянные идентификаторы лица и глаз и координаты всех трёх точек. [Установщик](D:/DeepSpaceSaga/artifacts/validation/tetrarch-face-studio/eye-center-1796372903310/Tetrarch-Face-Studio-1.5.0-x64.msi) · [Панель](D:/DeepSpaceSaga/artifacts/validation/tetrarch-face-studio/eye-center-1796372903310/review/eye-spacing-window.png)

4 декабря 2026 года. В TK-0002 добавлена передача фотографий из чата в виде редактируемых авторских пресетов с подсветкой новых частей и запуском готового образа. Первая поставка — версия 1.6.0.

В 1.7.0 у выбираемых модулей появилась отдельная команда снятия с портрета и удаление из личной библиотеки с восстановлением. Проверены пустая категория, старые сохранения и повторный запуск. [Установщик](D:/DeepSpaceSaga/artifacts/validation/tetrarch-face-studio/remove-elements-1796376442205/Tetrarch-Face-Studio-1.7.0-x64.msi).

С 4 декабря 2026 года поставка редактора доступна как автономная [HTML-страница](D:/DeepSpaceSaga/artifacts/validation/tetrarch-face-studio/html-1796378738784/index.html). Подробности миграции и проверки браузерного выпуска — в TK-0002.
