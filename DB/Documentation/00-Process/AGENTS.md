# AGENTS.md

The sole diagnostic artifact root is `D:/DeepSpaceSaga/artifacts/validation/`.
Do not create `artifacts/` inside the repository; avoid relative `artifacts/...`
output paths when running repository commands. Tracked evidence explicitly
required inside Board remains part of the canonical task documentation.

## Game launches

Never launch or move the game onto the largest connected monitor. This applies
to manual checks, native benchmarks, screenshots and automated UI runs. Verify
the display layout first and use an isolated profile with an explicit smaller
monitor index. For SkiaWindow validation set `DSS_VALIDATION_SMALL_MONITOR=1`
so placement is checked before the window is shown. If no smaller monitor can
be verified, run headless checks only.

## DSS Board is the only task source

For Deep Space Saga, `DB/Board/` of the current checkout is the only authoritative
location for epics, user stories and tickets. Read, create and update these
artifacts only there, following the canonical Epic -> User Story -> Ticket
layout. Resolve IDs and dependencies against Board before planning,
implementation or review. Copies in chat, archives, other directories or old
reports are reference material and must not replace the current Board files.
If a supplied artifact is outside Board, locate its canonical Board version;
if none exists, record the gap and create a Board artifact only within the
user-authorized planning scope. Do not implement from an external copy.

## Исправления и доделки

- Для каждого исправления бага, регрессии или небольшой доделки заведи или обнови отдельный тикет в [постоянном эпике `EP-maintenance`](../../Board/EP-maintenance/Documentation.md). Укажи проблему или требуемый результат, а перед публикацией запиши статус и выполненные проверки.
- Продолжение уже заведённой работы веди в существующем тикете и его user story.
- После завершения тикета в `EP-maintenance` перенеси его папку в `EP-maintenance/Done/<папка истории>/`. Когда завершена вся история, перенеси её документ и оставшиеся материалы в ту же папку. Активные истории и тикеты держи вне `Done`. Ищи существующие ID в обеих частях эпика, сохраняй ID и обновляй ссылки при переносе.
- При `git push` исправления или доделки включай в тот же пуш в ту же удалённую ветку коммит с соответствующим новым или обновлённым тикетом. Если для тикета понадобилась новая user story, публикуй её тем же пушем.

## Validation artifacts

- Run builds and tests from the DSS repository root.
- Prefer in-memory tests and validation whenever possible. Run one-off checks inline or via stdin, capture stdout/stderr in memory and inspect intermediate data and images in memory. For checks that produce no files, skip run directory creation and cleanup commands.
- Preserve test coverage, required reports and evidence. Write files only when the task, tool or check requires them.
- For on-disk build, test, formatting, review and diagnostic outputs, create `D:\DeepSpaceSaga\artifacts\validation\<task>\<run>\` before running the command. Use a unique timestamp or identifier for each run.
- Use absolute paths for stdout/stderr redirection, logs, TRX, coverage, profiler output and temporary validation scripts. Pass `dotnet test --results-directory` explicitly.
- Do not write validation artifacts directly into the workspace or repository root, or create new task-specific validation folders beside `artifacts`.
- Never create temporary task folders (including `ep*`, probe, review, native-capture or cache folders) in either root. Use only the task's designated `artifacts\validation\<task>\<run>\` directory.
- The same prohibition covers baseline/comparison folders, extracted `git archive` snapshots and partial source copies such as `CombatPresentationBaseline`, whatever their name. Keep diagnostic outputs in the designated artifacts directory and use Codex-managed worktrees for source isolation. Do not create junctions or symlinks to production source inside disposable diagnostic folders.
- Before completing a task, stop task-owned processes using its temporary outputs and remove its disposable scripts, caches, probe projects, intermediate renders and test results. Retain only evidence explicitly required by the task or referenced by its final report, inside the designated artifacts directory; remove empty run folders. Preserve other tasks' files and active runs.
- Verify cleanup and ensure the task left no temporary files or folders in the workspace or repository root; correct accidental root output before reporting completion.
- New reports must reference the actual artifact paths. Historical report paths are not templates for new commands.

## Git worktrees

- Never create sibling repository copies or worktrees such as `D:\DeepSpaceSaga\DSS-EP-*`, or place additional checkouts inside the workspace or repository root.
- For necessary isolation, inspect existing Codex-managed worktrees and reuse a suitable one, or create one with Codex's `create_worktree` tool. Do not manually run `git worktree add` or `git clone` for task isolation.
- Before completing work, preserve needed commits, uncommitted changes and non-ignored untracked files in a recoverable snapshot or branch; preserve needed ignored files separately. Archive task-created managed worktrees using Codex's `archive_worktree` tool after preserving needed work. Preserve the primary checkout and other tasks' active checkouts.

### Claude Code sessions

Use the session checkout only. The launcher sets `DSS_ROOT`. With a direct project launch, verify the Git root against the solution and Board. Never create sibling checkouts or worktrees. Use the current branch unless the task calls for a branch, including a new epic under the execution prompt.

## Режим работы и объём чтения

Выбирай режим без согласования. Проверяй актуальные файлы и расширяй чтение по зависимостям.
Применяй общие правила операций и ограничения текущего запроса в любом режиме.

- **Простой** — вопрос, текст или локальная правка. Работай самостоятельно. Для исправления проверь тикет, код и затронутый контракт.
- **Стандартный** — обратимое изменение в известной области. Прочитай тикет, родительские историю и эпик, зависимости и контракты области. Выполни целевые проверки. Привлекай помощника при конкретной пользе и наличии полномочий.
- **Полный** — эпик, архитектура или изменение нескольких подсистем. Исследуй границы, составь план, реализуй и проведи независимое ревью, если доступно и разрешено. Прочитай все затронутые архитектурные контракты и зависимости. Только при явном поручении выполнить или продолжить весь эпик действуй по [промту исполнения](../../Board/EpicExecutionPrompt.md), включая чтение всей папки эпика.
- Для полного аудита документации проверь весь каталог. В остальных случаях используй [индекс](../README.md) и документы затронутых областей, включая релевантные разделы EngineRequirements. Повторно сверяй факты при изменении исходников.

Роли определяют ответственность. Grounding собирает факты, Plan формулирует решения, Execute реализует, Validate независимо проверяет. Game Architect и Narrative Designer нужны только для архитектурных решений и игровых текстов соответственно. Claude использует одноимённых агентов. Codex распределяет эти роли между основным исполнителем и доступными агентами в пределах разрешённого делегирования. Не создавай отдельного агента для каждого шага. Указывай, когда выполнена только самопроверка.

Для DSS сохраняй планы и задания только в Board. Обсуждение оставляй в чате. Ревью без поручения исправить — только чтение.
Обычные операции Git в рамках порученной задачи разрешены заранее. Уточняй только существенную неопределённость или действие за пределами поручения. Сохраняй чужие изменения, проверяй индекс перед коммитом. Для принудительной отправки, удаления веток, перезаписи истории, разрушающего сброса или смены назначения публикации требуется отдельное разрешение. Ограничения эпика сохраняются.

## Проверки

Для отдельной задачи выбирай именованные проверки затронутого проекта. Для эпика порядок и объём проверок задаёт только промт исполнения. Ограничивай каждый тестовый процесс 300000 мс с остановкой дерева. Длинные наборы дели по ID с контролем покрытия. Для правки Markdown проверь содержание, ссылки и `git diff --check`.
Сравнивай с базовой версией безопасно, по воспроизводимому результату для базового SHA или в разрешённом изолированном окружении. Не откатывай рабочие файлы ради сравнения. Без доказательства происхождение сбоя остаётся неустановленным.

## Requirements Engineering

For an explicit request to execute or continue an entire DSS epic, use `$epic-executor` for your tool, following `DB/Board/EpicExecutionPrompt.md`. Do not apply its execution/publication authorization to planning, discussion, skill maintenance or an unrelated single-ticket request.

For creating, refining or decomposing DSS Board epics, user stories and tickets, use `$epic-writer` for your tool. Its two references contain the epic/story and story/ticket workflows. Do not recreate the former workspace `Agents` directory.

For a standalone technical assignment, implementation specification, acceptance criteria or requirements analysis without requested Board artifacts, use `$requirements-engineer`. If that work also requests Board materialization, use `$epic-writer` for the Board portion.

For DSS feature specs:

- Read `DB/Documentation/00-Process/CLAUDE.md` and `DB/Documentation/01-Requirements/EngineRequirements.md` first.
- Treat `DB/Documentation/01-Requirements/EngineRequirements.md` as the source of truth.
- Return the feature task as Markdown in the response unless the user explicitly asks to save it.
- Ask one focused requirements question at a time when a design choice is genuinely open.
- Do not edit requirements documents unless the user explicitly asks to persist accepted decisions.

## Documentation curation

`DB/Documentation/` is a curated Markdown-only description of the game, current
contracts and contributor workflows. Follow `DocumentationSystem.md` in this
directory. Do not add test projects, run/review reports, logs, JSON/TRX, dumps,
archives, screenshots or copies of Board tasks here, including in nested folders.
Update the current contract instead of appending conflicting historical summaries.
Store execution history in Board and disposable outputs under workspace artifacts.
