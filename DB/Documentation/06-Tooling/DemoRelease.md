# Поставка Demo и закрытой альфы «Авроры»

## Публичная сборка и проверка демо

В рабочей сборке `Settings.json` выбирает Scenarios/AuroraV2/scenario.json. Старый пакет Aurora нужен для загрузки слотов v1. При `DssPublicDemo=true` файл `Settings.Public.json` попадает в поставку под именем `Settings.json` и задаёт Demo. Отдельного второго файла настроек нет. Существующие предпочтения игрока сохраняются. Для проверки обоих профилей в отдельных чистых каталогах используйте также `FullyQualifiedName~Ep0048Us0005`.

При `DssPublicDemo=true` сборка и публикация включают только `Scenarios/Demo` и `Scenarios/_Shared`. Точки отладки, тестовые каталоги и альтернативные старты исключены. Для сравнения чистых выходов задайте `DSS_CLIENT_OUTPUT` и `DSS_PACKAGE_PUBLISH` абсолютными путями к build и publish, `DSS_PACKAGE_PUBLIC` равным 1 для public или 0 для разработки. Фильтр `FullyQualifiedName~Ep0050Us0004` в Client.Tests и Performance.Tests проверяет прежний профиль, локальные сессии, два восстановления и повреждение установки без запуска клиента. `ScenarioPackageCheck.Inspect` сравнивает состав пакетов, загружает графы и разрешает общие изображения. Нативная проверка остаётся отдельной.

Публичная сборка Windows x64 включает игровой клиент, .NET runtime, нативные библиотеки, демо-сценарий, локализации и аудио. В главном меню доступны новая кампания и продолжение валидного сохранения. Профиль хранится в `%LOCALAPPDATA%/DeepSpaceSaga/Demo`. Для изолированного запуска задайте абсолютный `DSS_DEMO_PROFILE_ROOT`. Базовые ресурсы читаются из установки, настройки и слоты сохраняются в профиле. После неудачной записи вступительного checkpoint кнопка запуска засады позволяет повторить операцию.

## Создание кандидата

Запускайте команды из корня DSS. Используйте полный SHA исходного коммита и абсолютные каталоги в диагностическом корне рабочей области. Для PowerShell обозначения `$sha`, `$run` и `$tool` означают версию кандидата, уникальный каталог проверки и собранный `DeepSpaceSaga.Performance.dll`.

```powershell
dotnet publish src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj -c Release -r win-x64 --self-contained true -p:DssPublicDemo=true -p:SourceRevisionId=$sha --artifacts-path "$run/build" -o "$run/publish"
dotnet $tool demo-package --package "$run/publish" --output "$run/package" --commit $sha
dotnet $tool demo-continuity --output "$run/continuity"
dotnet $tool demo-playtest --output "$run/playtest"
dotnet $tool demo-owner --commit $sha --output "$run/owner"
dotnet $tool demo-native --frames "$run/native/frames" --commit $sha --output "$run/performance"
dotnet $tool demo-release-matrix --output "$run/matrix" --commit $sha
```

Проверка пакета сверяет версии пяти сборок, обязательные файлы, маршрутизацию и хэши девяти записей в аудиоманифесте. Поставленный EXE открывает одноразовый новый профиль, записывает игру, повреждает в нём checkpoint, находит запасной слот и восстанавливает игру штатной фабрикой. Полный манифест содержит SHA-256 файлов пакета. Существующий профиль как цель проверки отклоняется.

Сквозной сценарий проверяет боевые потери, расчёт вылета, восстановление корабля и экипажа, боеприпасы, повтор команд и второй боевой вылет после загрузки. Протокол первого игрока фиксирует машину, локаль, seed, маршрут, реальное и игровое время, журнал денег и состояние компании до и после. Заполненные наблюдения передаются через `--input`. Владелец отдельно фиксирует решение, имя нового игрока, длительность 60–120 минут и свидетельства по обязательным пунктам.

## Физические измерения

До запуска проверьте геометрию дисплеев. Выберите меньший монитор в изолированном профиле и установите `DSS_VALIDATION_SMALL_MONITOR=1`, `DSS_VALIDATION_ROOT` и `DSS_DEMO_FRAME_ROOT` в абсолютные каталоги проверки. При отсутствии проверенного меньшего дисплея используйте headless. Игра пишет кадры после 120 кадров прогрева и 600 измеренных интервалов между завершениями swap. Требуются карта, маршрут, корабль, журнал, встреча и бой с облаками. Сводка пересчитывает P99 и сравнивает с 12,5 мс при цели 80 FPS. При ограничении VSync ниже 80 Гц результат помечается `display-limited`.

Матрица читает критерии канонического Board из Git-коммита кандидата. Для оценки передайте JSON-массив через `--gates` с полями `Id`, `Status`, `Commit`, `Evidence` и необязательным `CriticalDefect`. Для положительной оценки производительности нужны шесть успешных нативных измерений, для продуктовой — заполненный протокол владельца. Остальные положительные строки ссылаются на JSON со своим SHA, ID, статусом PASS, наблюдением и абсолютным путём к исходному свидетельству (`commit`, `id`, `status`, `observation`, `artifact`). Пропущенный критерий остаётся OPEN. Общий выпуск требует положительных результатов всех категорий и каждого критерия. Физическое прослушивание и независимое прохождение фиксируются отдельно. [Звуковой контракт](../04-Engineering/DemoAudio.md).

## Контрольные точки в поставке

Рабочий профиль включает каталоги DebugPoints обеих версий Aurora и обе локали. Сверьте [команды](../04-Engineering/DebugConsole.md) в help и вывод next list. Новая игра показывает 11 строк, восстановленный пролог v1 показывает 7. В списке кампаний доступны Aurora и Demo. Отдельный Demo не объявляет точки. Публичный каталог Scenarios включает Demo и _Shared. В нём отсутствуют обе версии Aurora, каталог точек и доступ к отладочным слотам. [Редактор](DialogueEditor.md) поставляется отдельно. Проверяйте профили в разных чистых каталогах сборки и публикации.

## Закрытая альфа «Авроры» для Windows x64

В одноразовом профиле проверьте [первую стоянку](../02-FirstRelease/Screens/GameMenu.md), [выход после отказа записи](../02-FirstRelease/Screens/Save.md) и [продолжение](../02-FirstRelease/Screens/Load.md) с датой предыдущего слота. Для проверки пропуска повредите только тестовую копию самой свежей записи. Сверьте ручной слот, повторный вход и отсутствие второй оплаты. Используйте отдельный тестовый том для моделирования нехватки места.

При проверке канала проиграйте засаду и подтвердите выход из результатов. В победной ветке дойдите до [скана маяка](../04-Engineering/DemoCampaign.md). В RU и EN после записи проверьте отметку конца альфы на карте, Ctrl+J и доступность заказов. После Continue сохраняется итог без повторного подтверждения скана. Предложение искать детали в этой версии означает ошибку поставки.

Для этой поставки задайте только `DssAuroraAlpha=true`. Сочетание с `DssPublicDemo=true` останавливает сборку. Используйте разные чистые каталоги build и publish для каждого канала. В каталоге Scenarios остаются AuroraV2 и _Shared. В ScenarioContent.json поле `debugPoints` указывает на `DebugPoints/points.json`. Включён только этот каталог точек AuroraV2. Посторонние файлы отладки запрещены. Значение `campaignProfile=demo` задаёт прямой старт, принадлежность каналу задаёт сборка.

Из корня чистого checkout DSS в PowerShell 7. На машине сборщика нужен SDK .NET 10. Проверяемый компьютер получает автономный клиент. Сначала зафиксируйте полный SHA и создайте новую папку.

```powershell
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
if (git status --porcelain) { throw 'Expected a clean checkout' }
$sha = git rev-parse HEAD
$run = "D:/DeepSpaceSaga/artifacts/validation/aurora-alpha/$([guid]::NewGuid().ToString('N'))"
New-Item -ItemType Directory -Path $run | Out-Null
$env:TEMP = $env:TMP = $run
dotnet publish src/DeepSpaceSaga.Client -c Release -r win-x64 --self-contained true -p:DssAuroraAlpha=true -p:SourceRevisionId=$sha --artifacts-path "$run/alpha" -o "$run/install"
dotnet build tools/DeepSpaceSaga.Performance -c Release -p:SourceRevisionId=$sha --artifacts-path "$run/tools"
$tool = "$run/tools/bin/DeepSpaceSaga.Performance/release/DeepSpaceSaga.Performance.dll"
```

Следующий этап выполняет оператор. Обе команды инструмента запускают поставленный EXE в режиме проверки без окна. Используйте отдельные каталоги отчётов вне установки и профилей. При любом отказе остановитесь и проверьте диагностический путь. Не заменяйте эталон распаковкой.

```powershell
dotnet $tool alpha-package --package "$run/install" --commit $sha --output "$run/ref"
$zip = "$run/Aurora-alpha.zip"
[IO.Compression.ZipFile]::CreateFromDirectory("$run/install", $zip)
[IO.Compression.ZipFile]::ExtractToDirectory($zip, "$run/unpacked")
dotnet $tool alpha-package --package "$run/unpacked" --commit $sha --output "$run/check" --reference "$run/ref/package.json" --archive $zip
Get-FileHash -Algorithm SHA256 $zip
```

В первом `package.json` поле archive пустое (null). Во втором оно содержит SHA-256 именно этого ZIP. В обоих отчётах files перечисляет пути, группы, байты и SHA-256. Сравниваются эталон, записи ZIP и извлечённые файлы. Проверяются в том числе версии игровых сборок, зависимости win-x64, локали и ресурсы. Изменение установки во время проверки считается ошибкой. Новый ZIP требует повторной сверки даже при тех же файлах. Сохраните версию инструмента, эталон и оба отчёта отдельно от ZIP. Для допуска к дальнейшей проверке нужны `mode=exe` и `status=PASS`. Результат `TEST` служит для автоматических тестов. Записи rights со статусом OPEN требуют подтверждения владельцем до выдачи.

Отдельный вызов `DeepSpaceSaga.Client.exe --verify-aurora-alpha <абсолютный-путь-к-новому-профилю>` создаёт verification.json с commit, runId, владельцем aurora/2 и результатами проверки журнала, паузы, локалей, ресурсов, восстановления запасного слота и повторной загрузки. Существующий каталог проверки и пересечения с установкой или пользовательскими профилями запрещены. Команда Demo остаётся отдельной.

### Данные игрока

По умолчанию используется `%LOCALAPPDATA%/DeepSpaceSaga/AuroraAlpha`. Для изолированного осмотра укажите новый абсолютный `DSS_ALPHA_PROFILE_ROOT` вне установки и Demo. При первом запуске клиент копирует Settings.json. Повторный запуск сохраняет настройки. Контент и путь сценария берутся из установки. Saves, Interface.log, снимки F10 и метрики боя относятся к профилю. Для обычной игры оставьте диагностические переменные окружения пустыми. Замеры старта включаются явно через `DSS_STARTUP_DIAG=1`.

Новая игра открывает журнал «Лонгли» на паузе. Откройте [консоль](../04-Engineering/DebugConsole.md) через Ctrl+Alt+P, проверьте `help` и `next list` с 11 точками. После диалога проверьте переход по номеру. Отладочная ветка не попадает в обычное продолжение. Прямая песочница, панель F12 и экспорт карты отключены. Засада и заказ на бой у базы сохраняют штатные входы. См. [главное меню](../02-FirstRelease/Screens/MainMenu.md) и [правила загрузки](../02-FirstRelease/Screens/Load.md).
