# Выполнение EP-0057

База feature/playable-alpha-roadmap `263069b06be5aa81c1355464aab4630589b76e8b`, origin, ветка `feature/ep-0057-alpha-build`. [Эпик](Documentation.md). Внешних зависимостей нет. Порядок ниже следует depends_on, US-0004 замыкает все три истории.

Приняты технические допущения A1–A3 из карточек. Виза и выдача открыты. Окно и запуск игрового EXE, включая режим проверки, оставлены оператору по [регламенту](../EpicExecutionPrompt.md). Для автоматической проверки вызываем код в процессе тестов.

| История / AC | Тикет | Проверка | Ожидается |
|---|---|---|---|
| US-0001 / AC-01 | [EP-0057-US-0001-TK-0001-publish](EP-0057-US-0001-package/EP-0057-US-0001-TK-0001-publish/EP-0057-US-0001-TK-0001-publish.md) | Alpha5711 | Только глава и общие файлы, отказ при конфликте и загрязнении |
| US-0001 / AC-02 | [EP-0057-US-0001-TK-0002-start](EP-0057-US-0001-package/EP-0057-US-0001-TK-0002-start/EP-0057-US-0001-TK-0002-start.md) | Alpha5712 | Журнал на паузе, отказ чужому пути и версии |
| US-0001 / AC-03 | [EP-0057-US-0001-TK-0003-isolate](EP-0057-US-0001-package/EP-0057-US-0001-TK-0003-isolate/EP-0057-US-0001-TK-0003-isolate.md) | Alpha5713 | Раздельные записи, сохранены предпочтения |
| US-0002 / AC-01 | [EP-0057-US-0002-TK-0001-controls](EP-0057-US-0002-surface/EP-0057-US-0002-TK-0001-controls/EP-0057-US-0002-TK-0001-controls.md) | Alpha5721 | Нет служебного входа, доступны два сюжетных |
| US-0002 / AC-02 | [EP-0057-US-0002-TK-0002-owners](EP-0057-US-0002-surface/EP-0057-US-0002-TK-0002-owners/EP-0057-US-0002-TK-0002-owners.md) | Alpha5722 | Continue пропускает чужие, ручной отказ атомарен |
| US-0003 / AC-01 | [EP-0057-US-0003-TK-0001-verify](EP-0057-US-0003-inspect/EP-0057-US-0003-TK-0001-verify/EP-0057-US-0003-TK-0001-verify.md) | Alpha5731 | Восстановление и повторное открытие в новом профиле |
| US-0003 / AC-02 | [EP-0057-US-0003-TK-0002-manifest](EP-0057-US-0003-inspect/EP-0057-US-0003-TK-0002-manifest/EP-0057-US-0003-TK-0002-manifest.md) | Alpha5732 | Сравнение состава, SHA и архива, отказ с путём |
| US-0004 / AC-01, AC-02 | [EP-0057-US-0004-TK-0001-guide](EP-0057-US-0004-documentation/EP-0057-US-0004-TK-0001-guide/EP-0057-US-0004-TK-0001-guide.md) | Сверка Markdown и графа | Инструкция, история, навигация и граф согласованы |

## Проверки

Каталог доказательств `D:/DeepSpaceSaga/artifacts/validation/ep-0057/run-1798114038615/`. От корня DSS, SDK 10.0.400. Сборки тикетов — dotnet build tests/DeepSpaceSaga.Client.Tests (для 5732 tools/DeepSpaceSaga.Performance.Tests) -c Release --artifacts-path <каталог>/b -m:1 -nr:false. Для изменённых C# — dotnet format <проект> --verify-no-changes --no-restore --include <пути>. У всех коммитов проверка diff --cached --check. Отказы sandbox при соединении с MSBuild pipe устранены запуском сборки и форматирования вне sandbox.

### US-0001 · bfce433925590d677bc5751ee8e651dd29e7874b

AC-01–03. Release, Alpha5711–13 в alpha 11/11 (us1), рабочая сборка 7/7 (dev), Demo 8/8 (demo), падений и пропусков 0. Проверены оба старта через фабрику, активный журнал, пауза, раздельные записи и прежние профили EP-0048. Матрицы us1/devwin/demowin-matrix.txt и журналы *-publish.log фиксируют разные чистые win-x64 build и publish. Повторный publish прошёл, добавление Scenarios/Demo/scenario.json остановило копирование с сохранением чужого файла (reuse.log, stale.log). После NETSDK1047 из-за смены RID повторено с restore. Ревью путей и diff выявило необходимость убрать возврат к выбору на ошибке, учтено в TK-0002. Запись F10, ACL каталога и реальный бой проверяет оператор. Во всех запусках команды и точные фильтры находятся в <имя>/commands.txt, результаты — <имя>/summary.txt и <имя>/<метод>/result.trx. Каждый процесс ограничен 300000 мс с остановкой дерева.

### US-0002 · 434ebc7f8a2f4b9a5bea5573f1395f267820bcfa

AC-01–02. Release, us2 — 21/21 (Alpha5721–22, EP-0053 засада и заказ, EP-0051, SaveSlotRepository). dev2 — 6/6 Client, включая F8 с createNativeWindow=false, и 2/2 Engine.Tests EP-0053-US-0018 (dev2/engine/result.trx). Падений и пропусков 0. Тесты проверили переход до засады и повтор запроса, условия старта у базы, действительный бой после оснащения и загрузки, ручную и быструю загрузку и продолжение среди разных владельцев. Ревью показало обход валидатора при отсутствии ресурсов, закрытый GetLatestOwnedSlot в TK-0002. Блокировка debug-ключа, ранее действовавшая в SlotKey, проверена и до разбора ключа. Нативную последовательность на одном клиенте и двойной клик проверяет оператор.
