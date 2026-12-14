# Проверка EP-0053

[Исполнение и служебные SHA](Execution.md) · [Покрытие](Tickets.md) · [Карта документов](DocumentationImpact.md) · [Матрица оператора](Documentation.md#матрица-итоговой-проверки).

Код и поставки проверены на 183cee66e311aa5a824edc2e2460889a30878618. 97 проверок EP-0053 прошли после исправления Save22. В [US-0022](EP-0053-US-0022-release/EP-0053-US-0022-release.md) записаны также регрессии предыдущих глав и история исправлений. **Готово к визированию оператором.** Приёмка открыта.

## Тематические прогоны

Первый прогон us0023 на c283ee362d1b3233a6b77743d7cc14dc13415cb5 и повтор final после правки руководств на e4471325065171abddf7378e7e609c9f7a0f9689 дали **191/191** каждый, без пропусков и ошибок. После 183cee66e менялись только документы. Использованы те же проверенные DLL и поставки. Завершающая запись меняет только отчётность. SHA публикации передаётся отдельно.

| Прогон | Проект | Прошло | Результат |
|---|---|---|---|
| us0023 | Client | 70/70 | [TRX](D:/DeepSpaceSaga/artifacts/validation/ep-0053/e91f42e8b1b84e1781a6095d288e326f/us0023-Client-ee527804/results.trx) |
| us0023 | Contracts | 12/12 | [TRX](D:/DeepSpaceSaga/artifacts/validation/ep-0053/e91f42e8b1b84e1781a6095d288e326f/us0023-Contracts-30507088/results.trx) |
| us0023 | DialogueEditor | 6/6 | [TRX](D:/DeepSpaceSaga/artifacts/validation/ep-0053/e91f42e8b1b84e1781a6095d288e326f/us0023-DialogueEditor-5faa17c1/results.trx) |
| us0023 | Engine | 103/103 | [TRX](D:/DeepSpaceSaga/artifacts/validation/ep-0053/e91f42e8b1b84e1781a6095d288e326f/us0023-Engine-8b062658/results.trx) |
| final | Client | 70/70 | [TRX](D:/DeepSpaceSaga/artifacts/validation/ep-0053/e91f42e8b1b84e1781a6095d288e326f/final-Client-b31368ef/results.trx) |
| final | Contracts | 12/12 | [TRX](D:/DeepSpaceSaga/artifacts/validation/ep-0053/e91f42e8b1b84e1781a6095d288e326f/final-Contracts-723583d1/results.trx) |
| final | DialogueEditor | 6/6 | [TRX](D:/DeepSpaceSaga/artifacts/validation/ep-0053/e91f42e8b1b84e1781a6095d288e326f/final-DialogueEditor-7c6e6a8a/results.trx) |
| final | Engine | 103/103 | [TRX](D:/DeepSpaceSaga/artifacts/validation/ep-0053/e91f42e8b1b84e1781a6095d288e326f/final-Engine-fc00c276/results.trx) |

Проверка охватывает 97 уникальных именованных тестов из [карточек](Tickets.md) и 94 соседних проверки. Проверены v1, обе версии каталогов, Demo, обычный путь с боем и сканом, заказы, повреждённые слоты, граф диалогов и поставки. Полный запуск solution, длительные переборы, несвязанные механики, нативные окна, замеры и CI не входили в проверку. Исключён клиентский Ep0051Us0005Tk0005Tests, создающий SkiaWindow. Операторскую часть не засчитываем по результатам DLL.

Корень проверки R = D:/DeepSpaceSaga/artifacts/validation/ep-0053/e91f42e8b1b84e1781a6095d288e326f. Выполнялись сборки из DSS с командами ниже. P означает имя проекта из таблицы. Для редактора каталог tools, для остальных tests. D — уникальный абсолютный каталог соответствующего TRX. Фильтр F — объединение FullyQualifiedName~ подстрок ниже с исключением FullyQualifiedName!~Ep0051Us0005Tk0005Tests. Тайм-аут дерева 300000 мс. TEMP, TMP и DSS_VALIDATION_ROOT направлены в каталог проверки. DSS_CLIENT_OUTPUT указывал на R/build/bin/DeepSpaceSaga.Client/debug. Значение DSS_EP0053_PACKAGES было R/releaseFinal.

~~~text
dotnet build <каталог>/DeepSpaceSaga.P.Tests --artifacts-path R/build -m:1 -nr:false -p:NuGetAudit=false -p:IncludeSourceRevisionInInformationalVersion=false -p:UseSharedCompilation=false
dotnet publish src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj -c Release -p:DssPublicDemo=<false|true> --artifacts-path R/releaseFinal/build-<профиль> -o R/releaseFinal/<профиль> -m:1 -nr:false -p:NuGetAudit=false -p:UseSharedCompilation=false
dotnet test R/build/bin/DeepSpaceSaga.P.Tests/debug/DeepSpaceSaga.P.Tests.dll --filter F --results-directory D --logger "trx;LogFileName=results.trx"
dotnet format whitespace . --folder --verify-no-changes --include <пути C# карточки>
git diff --check b91bbe77e..HEAD
~~~

- Engine — Ep0053, Ep0051, Ep0049, Ep0048, DialogueTests, DemoEp0043Us0002, DemoEp0043Us0003, ScenarioRepositoryTests
- Client — Ep0053, Ep0051, Ep0049, Ep0048, DialogueLayout, PublicDemoProfile
- DialogueEditor — Ep0053
- Contracts — Ep0053, Ep0051, Ep0049, Ep0048, Dialogue

Профили [working](D:/DeepSpaceSaga/artifacts/validation/ep-0053/e91f42e8b1b84e1781a6095d288e326f/releaseFinal/working.log) и [public](D:/DeepSpaceSaga/artifacts/validation/ep-0053/e91f42e8b1b84e1781a6095d288e326f/releaseFinal/public.log) собраны в отдельных каталогах. В [инвентаризации](D:/DeepSpaceSaga/artifacts/validation/ep-0053/e91f42e8b1b84e1781a6095d288e326f/releaseFinal/inventory.json) 677 и 623 файла соответственно, хеши сценариев, настроек и основных сборок. Самостоятельные локальные комплекты и промежуточные результаты удалены после проверки. Для воспроизведения их нужно пересобрать.

## Ревью

Проверены совокупный diff с b91bbe77e, зависимости и критерии. Внешняя по отношению к реализации проверка агентом охватывала код до f4305c041. Повторное независимое ревью до c283ee362 подтвердило исправления и выявило две ошибки документации. TK-0006 в US-0023 уточнил запрет загрузки слотов поражения v2 и период приглашений по визитам. Эти изменения проверены исполнителем по SaveSlotRepository и AuroraShop.

| Наблюдение | Решение |
|---|---|
| Неверная размерность маршрута к базе | US-0022 TK-0008, подтверждены 121,85 км и исходный срок двое суток |
| Допускался повтор анкеты, удаление confirm или отсутствующий участник | TK-0010, отказ до экспорта. Проверены обратный переход и два языка |
| Выбор поля и команды по синтетической цели | TK-0011, после обнаружения выбирается поле, курс в журнале задаётся по координатам |
| Подмена личности пленной после эвакуации | TK-0012, связь с исходным боем проверяется до замены мира |
| Атрибут knowledge был на записи завершения | TK-0013, раздельные поля и повтор всех проверок главы |

## Осмотр оператором

1. Использовать рабочую сборку в отдельном профиле на проверенном меньшем дисплее. Для SkiaWindow задать DSS_VALIDATION_SMALL_MONITOR=1. Проверить П1, выбор двух кампаний и загрузку слота v1. В публичном профиле доступен только Demo.
2. На 1280×720 и 1920×1080 пройти пять сцен на двух языках. Проверить прокрутку, клавиши, фокус, отсутствие обрезания, чужих портретов и сырых ключей. В v2 проверить предбоевую загрузку до поражения. После него ни продолжение, ни явная загрузка обычного слота из того же каталога не должны возобновить проигранный запуск. В v1 проверить прежний повтор.
3. После победы проверить единственную пленную, допрос, анкету, возврат к спасению и стыковку. Отказ оставляет повтор доступным. После первой стыковки повтор закрыт.
4. Через Ctrl+J совместить груз и пассажира, сравнить чеки, отложить предложение покупателя и дождаться повтора. Проверить фактический темп накопления, обмен, перестановку модулей, найм и боевой вылет. Отдельно подтвердить уничтожение базы с оплатой. Автоматический обычный вылет дошёл до боя и провалил заказ. Успешный расчёт проверен на подготовленном состоянии.
5. Без отладки вернуться к маяку, выполнить скан и восстановить слот. Ожидаются единственное открытие поля и итог главы. Проверить отсутствие повторных выплат. В отдельной отладочной ветви сравнить next list, next и next 11 с обычными сохранениями.
6. В [редакторе](../../Documentation/06-Tooling/DialogueEditor.md) проверить на копии возврат К2 → К1, экспорт и повторное открытие. Подтвердить читаемость и сходство с принятым макетом.

Физический ввод, визуальная приёмка, звук, фактический баланс и производительность не измерялись. Браузерный осмотр и виза владельца открыты. Игру агент не запускал.


## Граф и сверка

Локальная команда graphify extract D:/DeepSpaceSaga/DSS --code-only --max-workers 4 --out "D:/DeepSpaceSaga/artifacts/validation/ep-0053/e91f42e8b1b84e1781a6095d288e326f/graph" при PYTHONHASHSEED=0 обработала 1939 файлов. [Граф](D:/DeepSpaceSaga/artifacts/validation/ep-0053/e91f42e8b1b84e1781a6095d288e326f/graph/graphify-out/graph.json) содержит 23584 узла, 70776 связей и 586 сообществ. Проверено наличие PrepareWreckScan. [Журнал](D:/DeepSpaceSaga/artifacts/validation/ep-0053/e91f42e8b1b84e1781a6095d288e326f/graph/extract.log) отмечает частичное извлечение ModulePanelLocalizationTests.cs на строке 25. Этот файл в diff не входит. Индекс кода не доказывает полноту связей. Markdown, данные и графика проверялись отдельно от разбора C#.

Проверены 23 карты, 121 карточка, 101 критерий и 97 уникальных именованных тестов. Номера и зависимости сопоставлены с порядком Git. В отчёте используются локальные пути файлов машины проверки.


После graphify cluster-only с параметрами --no-label --no-viz проверены [результат группировки](D:/DeepSpaceSaga/artifacts/validation/ep-0053/e91f42e8b1b84e1781a6095d288e326f/graph/graphify-out/GRAPH_REPORT.md), [журнал](D:/DeepSpaceSaga/artifacts/validation/ep-0053/e91f42e8b1b84e1781a6095d288e326f/graph/cluster.log), наличие ConfirmLieutenantCommand и ChapterPreviewSurvivesExport, отсутствие ссылок на отсутствующие узлы. [Граф ссылок документов](D:/DeepSpaceSaga/artifacts/validation/ep-0053/e91f42e8b1b84e1781a6095d288e326f/graph/documents.json) отдельно отражает явные связи Markdown после сверки статусов. Семантическая индексация внешними сервисами не проводилась.
