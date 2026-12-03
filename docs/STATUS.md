# Статус и план работ

Обновлять после каждого этапа. Пункт отмечать `[x]` только после фактической проверки.

## Текущий этап

**Выпущен 0.1.0** (тег `v0.1.0`, 2026-12-04). Дальше — по новым запросам. Отложенное: prev/next сцены и галочки-переключатели в Debug Commands (`docs/requests/magiccards.md` п.4), backlog AGENTS.md §11.

## Что где лежит

| Путь | Что |
|---|---|
| `AGENTS.md` | Исходное ТЗ (спецификация) |
| `docs/DECISIONS.md` | Решения владельца, они важнее AGENTS.md |
| `docs/STATUS.md` | Этот файл: прогресс, проверки, следующие шаги |
| `Tools/` | Dev-проект Unity 6000.3.10f1 |
| `Tools/Packages/com.tonyzub.editor-tools/` | Сам пакет (только он уходит пользователям) |
| `…/Editor/Settings` | Preferences: `FeatureToggle`, `EditorToolsPreferences`, `EditorToolsSettingsProvider` |
| `…/Editor/TimeScale` | `TimeScaleController` (логика + ownership), `TimeScaleOwnership` (чистая логика), `TimeScaleToolbar` (UI) |
| `…/Editor/Scenes` | `SceneCatalog` (кэш списка), `SceneOpenService` (безопасное открытие), `SceneSelectorToolbar` (UI) |
| `…/Runtime` | `EditorTools.Attributes`: `[ClearSavesHandler]`, `[DebugCommand]`. Только атрибуты, их применения вырезаются из билда |
| `…/Editor/Core` | `AttributedMethods`: поиск/валидация/вызов static-методов с атрибутами пакета |
| `…/Editor/ClearSaves` | `SaveCleaner`, `ClearSavesToolbar` |
| `…/Editor/DebugCommands` | `DebugCommandsToolbar` |
| `…/Editor/PlayFromBootstrap` | `BootstrapPlayMode` (логика playModeStartScene), `PlayFromBootstrapToolbar` |
| `…/Editor/SelectionHistory` | `NavigationHistory` (чистая логика), `SelectionHistoryToolbar` (UI + shortcuts) |
| `Tools/Assets/DevSamples` | Примеры `[DebugCommand]`/`[ClearSavesHandler]` для ручной проверки (не в пакете) |
| `…/Tests/Editor` | Edit Mode tests |

## Milestones

- [x] M0: структура пакета, package.json, asmdef, README, CHANGELOG, .gitignore, docs
- [x] M1: Preferences + Time Scale (код + тесты логики)
- [x] M2: Scene Selector (код + тесты логики)
- [x] Clear Saves (код + тесты валидации)
- [x] M3: ручной smoke-test, Git URL установка, release 0.1.0 (тег `v0.1.0`, 2026-12-04)

### Milestone 4 — вторая волна тулзов (входит в 0.1.0, пока не было релиза)

- [x] 4.1 Runtime-сборка `EditorTools.Attributes` (только атрибуты) + перенос `[ClearSavesHandler]`; Clear Saves → ПКМ «Open Save Folder»
- [x] 4.2 Debug Commands: `[DebugCommand("Path/Name")]` → выпадающий список в тулбаре (Play Mode)
- [x] 4.3 Play From Bootstrap: переключатель в тулбаре, старт с первой сцены Build Profiles
- [x] 4.4 Selection History: назад/вперёд по выделению (кнопки + shortcuts)
- Find References — не делаем, используем Asset Usage Detector (см. DECISIONS)

### Milestone 5 — запросы MagicCards (`docs/requests/magiccards.md`), входит в 0.1.0

- [x] 5.1 Bootstrap не ломает PlayMode-тесты (стартовая сцена снимается на время прогона)
- [x] 5.2 Debug Commands с параметрами + `[DebugOptions]` + «повторить последнюю»
- [x] 5.3 Публичный `SaveCleaner.Clear()` без диалога
- Отложено: кнопки prev/next сцены, галочки-переключатели (п.4 запроса, «по желанию»)

## Проверки

| Проверка | Статус |
|---|---|
| Компиляция Roslyn'ом из Unity 6000.3.10f1 по его DLL (вне редактора) | ✅ 2026-12-03, 0 ошибок, 0 warnings (main + tests) |
| Импорт/компиляция в самом Unity, генерация `.meta` | ✅ 2026-12-03, 0 ошибок в Editor.log, meta закоммичены |
| Edit Mode tests (Test Runner в `Tools/`) | ✅ 2026-12-03, все прошли (запуск владельцем) |
| Ручная проверка фич в dev-проекте | ✅ 2026-12-03, владелец: «всё работает» (Time Scale вкл. Edit Mode, Scenes, Clear Saves). Полная matrix §8.2 (Domain Reload off, Git URL, player build) не пройдена |
| Ручная проверка Milestone 4 (Debug Commands, Bootstrap, Selection History + shortcuts, Open Save Folder) | ✅ 2026-12-03, владелец: «всё круто», тесты зелёные |
| EditMode tests после Milestone 5 | ✅ 2026-12-04, 52/52, запуск агентом через unity-mcp (HTTP, порт 8082) |
| Player build без кода пакета | не проверялось |
| Установка по Git URL в другой проект | ✅ 2026-12-04, владелец: подключено в MagicCards, «всё норм» |

## Ручная проверка (для владельца)

1. Открыть `Tools/` в Unity 6000.3.10f1, Window → General → Test Runner → EditMode → Run All.
2. Если элементов нет в тулбаре, включить их через ПКМ по тулбару.
3. Time Scale: в Edit Mode выставить 0.5 → Play → игра стартует с 0.5. В Play двигать slider, кнопка значения → 1×, ПКМ → пресеты. Stop → Project Settings > Time > Time Scale не изменился, `git status` по ProjectSettings чистый.
4. Scenes: создать сцену вне Build Profiles и пару одноимённых сцен в разных папках, открыть из меню. Изменить сцену → выбрать другую → Cancel ничего не меняет.
5. Clear Saves: `PlayerPrefs.SetInt` из любого скрипта → кнопка → подтверждение → ключ удалён.
6. Preferences → Editor Tools: выключить/включить каждую фичу.
7. Debug Commands: в Play Mode → Commands → Coins/Add 100 (лог), Throw Exception (исключение в Console, редактор жив). В Edit Mode dropdown disabled.
8. Bootstrap: добавить 2 сцены в Build Profiles, открыть вторую, включить Bootstrap → Play стартует с первой → Stop возвращает вторую. Выключить → Play с текущей.
9. Selection History: выделить A, B, C → ← ← → / Alt+Left/Right; удалить B → он пропускается.
10. Clear Saves → ПКМ → Open Save Folder открывает Explorer.
11. Debug Commands с параметрами (DevSamples): Coins/Add — окно с 250, Enter → лог, окно закрылось; снова открыть — значение запомнилось. Items/Give — ▾ открывает поиск по 40 предметам, выбор подставляется в поле. Buffs/Apply — все типы полей, Flags-enum. Throw With Parameter — исключение в Console, окно осталось. Unsupported/Teleport — серый с причиной. Первый пункт меню ↻ повторяет последнюю команду.
12. Bootstrap + PlayMode-тест: включить Bootstrap, запустить любой PlayMode-тест — тест стартует; после прогона Bootstrap снова указывает на свою сцену.

## Открытые вопросы / риски

- Не проверено вживую, как `MainToolbarSlider` ведёт себя при `MainToolbar.Refresh` соседнего элемента во время drag.

## Следующие шаги

1. Новые фичи/исправления → версия 0.1.x / 0.2.0 по SemVer: обновить `package.json`, CHANGELOG, тег в README, затем новый тег (опубликованные теги не переносить).
2. Не проверено: player build с пакетом (что в билд попадают только пустые классы атрибутов), Domain Reload off.
