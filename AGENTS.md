# Unity Editor Tools — спецификация и инструкция для coding agents

> **Важно:** решения владельца в [`docs/DECISIONS.md`](docs/DECISIONS.md) имеют приоритет над этим документом (раскладка репозитория, package ID, фича Clear Saves, стиль кода). Текущий прогресс — [`docs/STATUS.md`](docs/STATUS.md).

**Статус:** проектирование / старт разработки  
**Первая целевая версия:** 0.1.0 (MVP)  
**Минимальная версия Unity:** 6.3 LTS (6000.3)  
**Тип:** самостоятельный Editor-only UPM package, распространяемый через Git URL  
**Рабочее имя:** Unity Editor Tools (`com.yourname.editor-tools` — заменить на постоянный идентификатор владельца до первого публичного релиза).

Этот файл является исходным техническим заданием и инструкцией для Codex, Claude Code и других coding agents. Требования с пометкой MVP обязательны для первой версии; backlog не является разрешением реализовать всё сразу. Если существующий код противоречит документу, сначала изучить репозиторий, описать конфликт и не уничтожать уже сделанную работу.

## 1. Цель проекта

Создать личную библиотеку небольших улучшений Unity Editor (Quality of Life), которую можно подключить к любому совместимому Unity-проекту через Package Manager. Каждый инструмент решает отдельную повторяющуюся задачу разработчика. Пакет не является фреймворком игрового runtime, не требует компонентов на сцене, не зависит от игровой архитектуры и не добавляет код в player build.

Основной принцип: установить пакет один раз в конкретный проект и получить полезные инструменты без обязательной ручной настройки. Разработчик может скрывать неиспользуемые инструменты и управлять их поведением из Preferences.

Приоритеты: корректность и безопасность данных проекта; стабильность на поддерживаемых версиях Unity; ненавязчивый UX; низкая стоимость обслуживания; расширяемость без избыточной абстракции.

### Scope 0.1.0 (MVP)

- Каркас UPM-пакета, Editor-only assembly, README и CHANGELOG.
- Time Scale Slider в основном тулбаре Unity, с быстрым сбросом к 1×.
- Scene Selector в основном тулбаре, перечисляющий все сцены из Assets, включая не добавленные в Build Profiles.
- Настройки видимости каждого инструмента (Preferences → Editor Tools), безопасное управление жизненным циклом и обновлением UI.
- Edit Mode tests для тестируемой логики и воспроизводимый ручной smoke-test.
- Подготовка к установке из локальной папки и по Git URL.

Не входит в MVP: поддержка Unity 6.0–6.2 и более ранних версий, reflection-инъекции в тулбар, облачные сервисы, внешние зависимости, собственный runtime, полноценная система плагинов/DI, массовая реализация backlog.

## 2. Технологические решения и ограничения

| Параметр | Решение |
|---|---|
| Движок | Unity 6.3 LTS, проверять на конкретном установленном патче 6000.3.x |
| Язык | C#, поддерживаемый целевой версией Unity |
| UI | Официальный `UnityEditor.Toolbars` для main toolbar; UI Toolkit или IMGUI для Preferences/всплывающих окон по необходимости |
| Зависимости | Unity Editor API; без сторонних пакетов, включая Zenject/Odin |
| Distribution | Unity Package Manager, Git URL; SemVer + неизменяемые Git tags |
| Runtime | Отсутствует; никаких runtime assemblies в MVP |
| UI language | English; код и документация для конечного пользователя — English по умолчанию |
| Storage | `EditorPrefs` для пользовательских опций; GUID сцен для будущих закладок |
| License | Не определена владельцем. Не выбирать и не добавлять лицензию автоматически |

Unity 6.3 предоставляет официальный API кастомизации основного тулбара. Не использовать доступ к внутренним Unity-классам через reflection, Harmony или копирование внутренних стилей/дерева VisualElement. Проверять доступность конкретных API по документации именно 6000.3 и установленным assemblies, не переносить без проверки примеры из 6.5/6.6/6.7.

Значение `unity` в package.json — минимальная версия, а не доказательство совместимости со всеми будущими релизами. Более новые версии поддерживаются после smoke-test; более старые не обещать.

## 3. Репозиторий и структура пакета

Корень репозитория является корнем UPM-пакета. Полноценный Unity-проект не должен лежать внутри него в MVP. Использовать отдельный sandbox-проект рядом с репозиторием.

```text
unity-editor-tools/
├── AGENTS.md                         # данный документ
├── package.json
├── README.md
├── CHANGELOG.md
├── .gitignore
├── .gitattributes                    # опционально, если нужна нормализация LF
├── Editor/
│   ├── EditorTools.Editor.asmdef
│   ├── Core/
│   │   └── ToolbarElementIds.cs
│   ├── Settings/
│   │   ├── EditorToolsPreferences.cs
│   │   └── EditorToolsSettingsProvider.cs
│   ├── TimeScale/
│   │   ├── TimeScaleToolbar.cs
│   │   └── TimeScaleController.cs
│   ├── Scenes/
│   │   ├── SceneSelectorToolbar.cs
│   │   ├── SceneCatalog.cs
│   │   ├── SceneInfo.cs
│   │   └── SceneOpenService.cs
│   └── Icons/                        # только при реальной необходимости
├── Tests/
│   └── Editor/
│       ├── EditorTools.Editor.Tests.asmdef
│       └── ...
└── Documentation~/
    └── Manual.md                     # при необходимости отдельного руководства
```

Структура ориентировочная: не создавать пустые классы, папки и интерфейсы только ради соответствия дереву. Группировать по feature, не раздувать Core. `.meta` файлы опущены в дереве для читаемости; реально они должны храниться в Git для импортируемых файлов и папок, которые Unity отслеживает. Не игнорировать `*.meta`. Не генерировать их повторно при каждом запуске агента. После подключения локального пакета проверить генерацию Unity, зафиксировать стабильные GUID. Для специальных папок вида `Documentation~` действуют правила импорта UPM; не создавать фиктивные meta.

### 3.1. package.json (начальная версия)

```json
{
  "name": "com.yourname.editor-tools",
  "version": "0.1.0",
  "displayName": "Editor Tools",
  "description": "Small quality-of-life improvements for the Unity Editor.",
  "unity": "6000.3",
  "keywords": ["editor", "toolbar", "productivity", "tools"],
  "dependencies": {}
}
```

Если пакет уже имеет реальный identifier, сохранить его. Если нет — временно использовать указанный placeholder, явно отметить в README. Не придумывать имя владельца, URL или лицензию. Изменение package name после релиза нарушает идентичность зависимости, поэтому согласовать до публикации. Поля author/repository/documentationUrl можно добавить, когда известны реальные данные.

### 3.2. Editor assembly

`Editor/EditorTools.Editor.asmdef`:

```json
{
  "name": "EditorTools.Editor",
  "rootNamespace": "EditorTools",
  "references": [],
  "includePlatforms": ["Editor"],
  "excludePlatforms": [],
  "allowUnsafeCode": false,
  "autoReferenced": true
}
```

Все исходники инструментов — внутри этой assembly. Не полагаться исключительно на имя папки Editor в UPM. Не добавлять `#if UNITY_EDITOR` в каждый файл без причины. Для тестов создать отдельную Editor-only test assembly с ссылкой на основную assembly и корректной конфигурацией Unity Test Framework, проверенной на целевой версии. Если нужны internal members, использовать точечный `InternalsVisibleTo`, не превращать внутреннюю реализацию в публичный API ради тестов.

### 3.3. .gitignore

Минимальный пример (адаптировать к существующим правилам):

```gitignore
/Library/
/Temp/
/Obj/
/Logs/
/UserSettings/
/.vs/
/.idea/
*.csproj
*.sln
*.slnx
*.user
*.suo
.DS_Store
Thumbs.db
```

Не игнорировать package.json, asmdef, исходники, meta, документацию. Не использовать правило «игнорировать весь проект кроме Editor». Не коммитить ключи, токены, локальные настройки агента с секретами и абсолютные пути конкретной машины. Не добавлять Git LFS без необходимости.

## 4. Архитектура

```text
Unity main toolbar / Preferences
            │
            ├─ TimeScaleToolbar ── TimeScaleController ── Unity Time API
            │
            └─ SceneSelectorToolbar ── SceneCatalog ── AssetDatabase
                         │
                         └─ SceneOpenService ── EditorSceneManager

EditorToolsPreferences ── пользовательские настройки и событие изменений
```

Toolbar-классы отвечают за создание дескрипторов и callbacks, а не за хранение данных и бизнес-логику. Сервисы используют публичные Unity API. Unity-операции производятся на main thread. Простые static utility methods допустимы; не создавать Service Locator, event bus, фабрики фабрик или глобальный singleton-контейнер. Общее извлекать после появления повторяемости.

Рекомендуемые namespace: `EditorTools.Settings`, `EditorTools.TimeScale`, `EditorTools.Scenes`, `EditorTools.Core`. Из-за потенциальной коллизии с namespace TimeScale обращаться к `UnityEngine.Time` явно, если нужно. Большинство типов — internal, методы и свойства с минимально необходимой видимостью. Не зависеть от MonoBehaviour, объектов сцены, render pipeline, Build Profile, игровых assemblies или используемой в проекте DI.

### 4.1. Main toolbar integration

Использовать `MainToolbarElementAttribute` на static factory methods и `MainToolbarSlider`, `MainToolbarDropdown`, при необходимости `MainToolbarButton`. Идентификаторы элементов — постоянные, например `Editor Tools/Time Scale`, `Editor Tools/Scenes`, `Editor Tools/Reset Time Scale`. Не менять их при косметическом переименовании UI: они используются для Refresh и могут быть связаны с layout пользователя.

Для изменения UI применять `MainToolbar.Refresh(id)` только когда изменились данные или состояние; не перестраивать тулбар каждый кадр. Проверить `defaultDockPosition` и настройки видимости по API целевой версии. Использовать доступные официальные свойства `enabled` / `displayed` там, где это уместно. Не принуждать layout пользователя и не перезаписывать встроенные настройки тулбара. В README указать, как найти/показать элементы через штатную кастомизацию, если они не видны после установки. Проверить первый запуск на чистом layout.

### 4.2. Lifecycle

Подписки на `EditorApplication.playModeStateChanged`, `EditorApplication.projectChanged`, `EditorApplication.update` (если нужен), `AssemblyReloadEvents.beforeAssemblyReload`, события `EditorSceneManager` добавлять ровно один раз, с симметричной отпиской, где применимо. Допустимы `[InitializeOnLoad]` и static init, но без тяжёлого поиска ассетов до готовности AssetDatabase. Учитывать повторные Play sessions, Reload Domain enabled/disabled, компиляцию и открытие проекта. Не создавать бесконечный `delayCall` или polling без обоснования.

## 5. Feature A — Time Scale Slider (MVP)

### 5.1. Пользовательский сценарий

Войти в Play Mode, менять скорость симуляции непосредственно из главного тулбара, не добавляя в сцену debug scripts. UI показывает текущее значение и позволяет одним действием вернуть 1×.

- Диапазон slider: 0–5 по умолчанию (предлагаемый продуктовый default); значения 0, 0.25, 0.5, 1, 2, 5 должны быть доступны. Не обязательно делать отдельные preset-кнопки в MVP.
- Шаг отображения: до двух знаков после запятой; callback может сохранять float без дополнительного округления. Использовать понятный label/tooltip и кнопку `1×` либо эквивалентный явно доступный reset.
- Активен только в Play Mode, включая паузу редактора, если Unity API позволяет корректное взаимодействие. В Edit Mode — disabled, не менять `Time.timeScale` и ProjectSettings.
- 0× означает остановку scaled time, не подменять этим Editor Pause; unscaled updates, UI и другая логика могут продолжать выполняться.
- Не менять `Time.fixedDeltaTime`, `maximumDeltaTime`, физические настройки и TimeManager автоматически. Это инструмент изменения `Time.timeScale`, а не универсальный контроллер физики или паузы.

### 5.2. Ownership и синхронизация

- Источник истины — фактический `UnityEngine.Time.timeScale`, а не независимое сохранённое значение slider.
- При начале Play Mode не навязывать 1×: проект может иметь свой начальный timeScale. Запомнить исходное значение перед первой пользовательской записью текущей сессии.
- Не писать timeScale каждый кадр и не бороться с игровыми скриптами. При внешнем изменении обновлять отображение без обратной записи. Если требуется polling — только когда инструмент включён и Play Mode активен, с интервалом порядка 100–200 мс, с проверкой изменения до Refresh.
- Если игровая логика выставила значение выше 5, не обрезать его автоматически. Отобразить фактическое значение (например, label и расширенный диапазон до текущего значения); при следующем пользовательском действии применить выбранное значение. Обработать неожиданное невалидное значение без записи NaN/Infinity/negative.
- При завершении Play Mode не оставлять созданное инструментом изменение в редакторе: на `ExitingPlayMode`, если контроллер менял значение и текущее значение всё ещё равно последнему записанному им (с float tolerance), восстановить значение до первой записи. Если игровой код уже изменил значение, не перетирать его. Это best-effort ownership policy, а не гарантия различения всех записей разных систем.
- Сбрасывать внутреннее состояние сессии независимо от Reload Domain; при recompilation во время Play Mode по возможности сохранить transient ownership через `SessionState`, очищая его на выходе, либо документировать и проверить безопасное поведение. Не сохранять выбранную скорость в постоянных Preferences и не менять настройки проекта при перезапуске Unity.
- Если инструмент выключили через Preferences во время Play Mode, применить тот же безопасный release ownership (если был владельцем) и прекратить polling.

### 5.3. Реализация

`TimeScaleToolbar`: static factory, label, slider callback, reset callback, Refresh. `TimeScaleController`: validation, session state, write/reset, restore ownership, синхронизация внешних изменений. Использовать конструктор `MainToolbarSlider` согласно 6000.3; точный способ вывода числового значения и reset определить после проверки штатных возможностей API. Не имитировать несуществующий custom toolbar API.

### 5.4. Acceptance criteria

- [ ] Тулбар доступен в чистом Unity 6.3 проекте после установки/штатного включения элемента.
- [ ] В Play Mode переключения 0, 0.25, 0.5, 1, 2, 5 меняют фактический timeScale; reset возвращает 1.
- [ ] В Edit Mode callbacks не изменяют время или ProjectSettings.
- [ ] Изменение timeScale внешним скриптом видно в UI; контроллер его не перезаписывает.
- [ ] Внешнее значение >5 не изменяется от одного открытия UI.
- [ ] После Stop / повторного Play / domain reload нет зависшего значения по вине пакета, дублированных подписок или ошибок. Проверить Reload Domain on/off.
- [ ] Выключение feature не оставляет polling и не перетирает чужое состояние.

## 6. Feature B — Scene Selector (MVP)

### 6.1. Пользовательский сценарий

В основном тулбаре есть `Scenes` dropdown. Он показывает сцены проекта, позволяет открыть любую сцену без поиска в Project window и не зависит от списка сцен в Build Profiles. При наличии активной сохранённой сцены отображать её имя в label или tooltip и отметить в меню. Несохранённая сцена — `Untitled`/понятный эквивалент.

Источником списка является:

```csharp
AssetDatabase.FindAssets("t:SceneAsset", new[] { "Assets" });
```

Конвертировать GUID в путь через `AssetDatabase.GUIDToAssetPath`, проверять существование, расширение `.unity` и ограничение `Assets/`. Сцены во внешних packages по умолчанию не включать (избежать открытия package sample/internal assets). Не сканировать файловую систему вручную. Сцены из Assets/Samples включаются как обычные assets. В MVP не нужно исключать test scenes автоматически.

### 6.2. SceneCatalog

`SceneInfo` содержит GUID, asset path и display name. GUID — стабильная identity для переименования/перемещения, path — текущее расположение. Не хранить прямые `SceneAsset` ссылки без необходимости.

- Список детерминированно сортируется по пути (например, OrdinalIgnoreCase + Ordinal tie-break).
- Одноимённые сцены различимы: отображать структуру папок либо добавлять относительный путь. Для MVP `GenericMenu` с вложенными папками подходит; корректно обработать специальные символы в именах и коллизии пунктов.
- Кэш строится лениво при первом открытии. `EditorApplication.projectChanged` помечает его dirty; следующий запрос обновляет список. При необходимости использовать AssetPostprocessor с узкой фильтрацией `.unity`, но не дублировать механизмы без причины.
- Не сканировать AssetDatabase на `EditorApplication.update`, на каждый repaint, при изменении timeScale и в каждом вызове toolbar factory. Добавить ручной `Refresh` пункт, если это полезно для восстановления stale cache.
- Удалённые/перемещённые сцены проверять по актуальному GUID перед открытием. При невозможности открыть — понятное сообщение, без unhandled exception и без удаления других сцен.
- Пустой проект: `No scenes found` disabled item. Проект с сотнями сцен: не зависать на постоянных пересканированиях; поиск/виртуализированный popup — следующий этап (см. backlog).

### 6.3. SceneOpenService — защита несохранённых данных

- Обычный выбор открывает сцену через `EditorSceneManager.OpenScene(path, OpenSceneMode.Single)` только в Edit Mode; не загружает её в runtime и не меняет Build Profiles.
- До переключения проверять `EditorApplication.isPlayingOrWillChangePlaymode`, компиляцию и другие явно неподходящие состояния. В Play Mode отключить открытие (не останавливать игру автоматически). Проверять состояние повторно в callback, даже если dropdown уже открыто.
- Перед открытием вызывать `EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()`. При Cancel немедленно завершить действие. Не сохранять/отбрасывать изменения без согласия пользователя. Учитывать dirty scenes при multi-scene setup и несохранённые сцены.
- Prefab Mode: в MVP не выполнять переключение сцены, пока открыт prefab stage (проверить публичный `PrefabStageUtility` API); показать понятную причину. Не закрывать prefab stage молча.
- Если целевая сцена уже является единственной открытой и активной — no-op. Если открыто несколько сцен, не сворачивать setup неожиданно; для выбора уже открытой сцены допустимо просто сделать её активной. При переходе к другой сцене явно соблюдать Single-mode UX (закрытие существующего набора сцен после стандартного save prompt).
- Не модифицировать сцены, не добавлять компоненты, не переписывать пользовательские файлы и не менять selection, если это не требуется Unity при открытии.
- Отслеживать смену активной сцены и открытие/закрытие сцен для актуального label (публичные events EditorSceneManager). Не обновлять SceneCatalog лишь из-за смены активной сцены.

### 6.4. Acceptance criteria

- [ ] Сцена вне Build Profiles доступна для выбора.
- [ ] Сцены в разных папках с одинаковым именем различимы.
- [ ] Создание, удаление, rename/move сцены отражается при следующем открытии списка без рестарта Unity.
- [ ] Cancel в save prompt оставляет текущую сцену/изменения нетронутыми.
- [ ] Save и Don’t Save работают через стандартный Unity flow; multi-scene setup не теряется без ожидаемого подтверждения.
- [ ] В Play Mode, при компиляции и Prefab Mode открытие не выполняется.
- [ ] Пустой список и удаление сцены между открытием меню и кликом обработаны безопасно.
- [ ] Нет сканирования AssetDatabase каждый frame; повторное открытие чистого кэша не запускает FindAssets.

## 7. Preferences (MVP)

Добавить `SettingsProvider` с `SettingsScope.User` и путём `Preferences/Editor Tools` (проверить путь и отображение в целевой Unity). Минимум две настройки: `Show Time Scale` и `Show Scene Selector`, обе включены по умолчанию. Опционально `Restore defaults` для настроек пакета, без изменения game settings.

Хранить пользовательские bool в `EditorPrefs` с уникальным префиксом package ID, например `com.yourname.editor-tools.TimeScale.Enabled`. По умолчанию они глобальные для пользователя Unity, а не для отдельного проекта. Не добавлять ProjectSettings asset для этих настроек. При будущих project-specific preferences использовать стабильный project identity и не хранить absolute path в Git. Favorites в будущем должны быть изолированы по проекту.

Изменение настройки должно немедленно обновить соответствующий toolbar descriptor и lifecycle feature. Штатная скрытость/позиция тулбара Unity остаётся под контролем пользователя; Preferences не должны заставлять скрытый штатными средствами элемент снова появляться. Если конкретный API 6.3 ограничивает динамическую видимость, использовать поддерживаемое поведение и явно документировать его.

## 8. Тесты и качество

### 8.1. Автоматические проверки

- Edit Mode tests: сортировка/представление сцен, одинаковые имена, filtering, инвалидация кэша (через минимальный seam либо реальные временные assets), validation timeScale, ownership restoration на чистой логике, defaults и persistence preferences с cleanup.
- Для интеграционных AssetDatabase tests создавать отдельную уникальную временную папку в Assets sandbox-проекта и удалять её в teardown. Не трогать существующие сцены пользователя. Не писать destructive tests, которые открывают сцены в рабочем проекте.
- Test assembly подключать в sandbox через `testables` в `Packages/manifest.json` при необходимости; не добавлять тестовый framework в runtime или обычные зависимости пакета только ради обнаружения тестов.
- Не пытаться юнит-тестировать native toolbar через reflection. Toolbar UX проверять вручную на реальном Unity.

### 8.2. Ручная smoke-test matrix

| Сценарий | Ожидание |
|---|---|
| Пустой проект Unity 6.3 LTS, local package | Успешный import, ноль ошибок компиляции, инструменты доступны |
| Светлая/тёмная тема и узкий layout | Читаемые labels, нет сломанной вёрстки |
| Play/Stop повторно, Domain Reload on/off | Нет duplicate callbacks, корректный timeScale |
| Script recompilation и restart Unity | Preferences сохраняются, инструменты восстанавливаются, нет stale subscriptions |
| Грязные сцены, multi-scene, Prefab Mode | Выполнены правила безопасного открытия |
| Много сцен, повторные открытия меню | Кэш используется, изменения подтягиваются |
| Disable/enable каждой feature | UI обновляется, чужие инструменты продолжают работу |
| Player build тестового проекта | Editor assembly и код пакета не попадают в player |
| Установка по Git URL в новом проекте | Пакет работает без зависимости от sandbox и абсолютных путей |
| Удаление пакета | Нет новых ошибок компиляции, отсутствует runtime dependency |

Проверять сначала Windows (основная dev среда), далее macOS, если доступна. Не объявлять платформу протестированной без запуска. Опционально CI после стабильной локальной проверки; не добавлять лицензирование Unity CI, секреты или платные workflow автоматически.

### 8.3. Команды Unity (пример для PowerShell)

```powershell
& $UnityExe -batchmode -nographics -projectPath $SandboxPath `
  -runTests -testPlatform EditMode `
  -testResults "$SandboxPath/TestResults.xml" `
  -logFile "$SandboxPath/EditModeTests.log"
```

Использовать реальный Unity executable, корректный sandbox и доступную лицензию; не придумывать пути и результаты. Не добавлять `-quit` к запуску tests без проверки поведения установленного Unity Test Framework. Анализировать test results и логи, а не только exit code. Не запускать второй Unity instance на уже открытом проекте. Если Unity недоступна, сделать статическую проверку JSON, структуры и кода, явно отметить «not compiled/tested in Unity» и дать человеку короткую инструкцию для запуска.

## 9. Локальная разработка

```text
Development/
├── unity-editor-tools/      # git clone; здесь код и package.json
└── UnityEditorToolsSandbox/ # отдельный Unity 6.3 проект
    ├── Assets/
    ├── Packages/
    └── ProjectSettings/
```

1. Создать пустой Unity 6.3 LTS sandbox через Hub.
2. Package Manager → `+` → `Install package from disk` → выбрать package.json из репозитория.
3. Изменять код непосредственно в git clone. Unity импортирует локальный пакет и перекомпилирует изменения; при необходимости выполнить Refresh.
4. Убедиться в генерации `.meta` и добавить их в Git.
5. Запустить Edit Mode tests и ручную smoke-test matrix. Для тестов разрешено добавить `testables` в manifest sandbox:

```json
"testables": ["com.yourname.editor-tools"]
```

Вставить как отдельное поле project manifest, сохранив остальные поля. Sandbox не нужен конечному пользователю. Не коммитить его в корень UPM. Для будущего интеграционного test project можно пересмотреть layout (пакет в подпапке + Git URL `?path=`), но MVP придерживается простой схемы.

## 10. Distribution, Git и Release

Установить Git и убедиться, что Unity видит `git` через PATH. GitHub repository может быть public или private. Private: настроить доступ через поддерживаемые Git/UPM credentials либо SSH; каждый разработчик/CI должен иметь собственный доступ. Не встраивать token в URL или manifest, не коммитить credentials. GitHub Release — опциональный интерфейс для release notes; UPM скачивает Git revision, а не release ZIP.

Примеры URL (USERNAME и имя репозитория — placeholders):

```text
https://github.com/USERNAME/unity-editor-tools.git
https://github.com/USERNAME/unity-editor-tools.git#main
https://github.com/USERNAME/unity-editor-tools.git#v0.1.0
https://github.com/USERNAME/unity-editor-tools.git#<full-commit-sha>
ssh://git@github.com/USERNAME/unity-editor-tools.git#v0.1.0
```

Package Manager → `+` → `Install package from git URL`. Для воспроизводимых рабочих проектов предпочитать version tag либо полный commit SHA; не использовать короткий SHA как гарантированно поддерживаемый UPM revision. Пример записи в `Packages/manifest.json` другого проекта:

```json
{
  "dependencies": {
    "com.yourname.editor-tools": "https://github.com/USERNAME/unity-editor-tools.git#v0.1.0"
  }
}
```

Добавлять только новую dependency, не заменять существующий manifest целиком. Git URL зависимости фиксируются lock-файлом `packages-lock.json`; push в main не означает автоматическое обновление на всех машинах. Для обновления предпочтительно поменять тег в manifest или установить новый URL через Package Manager, проверить lock-файл и закоммитить его в consuming project. Установленный Git package считать read-only; не редактировать `Library/PackageCache`.

### Release checklist

- Убедиться, что package ID окончательный, license/visibility согласованы владельцем.
- Пройти критерии MVP, compile/test и Git install smoke-test; если какой-то тест недоступен, зафиксировать это до релиза.
- Обновить `package.json` и `CHANGELOG.md` (одинаковая версия), README с установкой/совместимостью/ограничениями.
- Сделать review diff; создать commit и tag версии. Пример команд для человека (не выполнять автоматически без разрешения):

```bash
git add .
git commit -m "Release editor tools 0.1.0"
git tag -a v0.1.0 -m "Editor Tools 0.1.0"
git push origin main
git push origin v0.1.0
```

Перед `git add .` проверить staged/untracked files и отсутствие чужих изменений/секретов; агенту предпочтительно stage только свои файлы при явно разрешённом commit. Не перемещать опубликованные tags. SemVer: patch — исправления, minor — новые совместимые функции, major — breaking changes после 1.0; для 0.x отдельно описывать breaking changes. GitHub Release создавать при желании, без обязательной сборки артефактов. Не публиковать автоматически.

## 11. Roadmap после MVP (backlog, не реализовывать сейчас)

| Приоритет | Инструмент | Предварительная идея / границы |
|---|---|---|
| P1 | Favorite Scenes | GUID-based избранное, отдельное на каждый проект; сначала в Scene Selector |
| P1 | Scene Search | Поиск по имени/пути, keyboard navigation; отдельный popup при больших каталогах |
| P1 | Play From Bootstrap | Использовать публичный `EditorSceneManager.playModeStartScene`, сохранять/восстанавливать чужую настройку; без потери текущей сцены |
| P1 | Asset Bookmarks | Быстрые переходы в папки/ассеты, GUID вместо path |
| P2 | FPS Counter | Показатель Editor/Game View с явно определённой метрикой, не обещать точный player FPS без проверки |
| P2 | Transform Reset | Reset position/rotation/scale по отдельности; Undo и multi-selection |
| P2 | Missing References Finder | Сканер сначала для открытых сцен/выбранных assets; read-only, без auto-fix |
| P2 | PlayerPrefs Editor | Typed read/write/delete известных ключей; учитывать платформенные ограничения перечисления, подтверждение destructive actions |
| P2 | Quick Screenshots | Сохранение Game View кадра в пользовательскую папку, без reflection при возможности |
| P3 | Game View Resolution | Быстрое переключение размеров только через устойчивый поддерживаемый API; исследовать feasibility |
| P3 | Quick Build | Использовать активный Build Profile и официальные API; подтверждать путь/overwrite |

Каждая новая feature должна иметь самостоятельную настройку включения, документацию, lifecycle и acceptance criteria. Не считать таблицу доказательством наличия публичного API для всех идей; исследовать feasibility каждой до реализации. Не расширять MVP ради унификации интерфейса будущих функций.

## 12. Пошаговый план реализации для агента

### Milestone 0 — исследование и scaffolding

- Проверить рабочую директорию, `git status`, существующие инструкции, package.json, Unity installation/sandbox. Если репозиторий непустой, сохранить его решения и пользовательские изменения.
- Проверить публичный toolbar API в 6000.3, в том числе конструкторы, видимость, docking и Refresh. Проверить API Prefab Stage и settings provider.
- Создать package manifest, asmdef, README, CHANGELOG, ignore rules и минимум структуры. Не создавать полноценный Unity-проект в корне.
- Верифицировать import/compile в sandbox, если доступен.

### Milestone 1 — настройки и Time Scale

- Реализовать Preferences и стабильные toolbar IDs.
- Реализовать TimeScaleController, session ownership и toolbar UI.
- Проверить external changes, pause, reset, Stop, disable и domain reload.
- Добавить тесты логики и обновить README.

### Milestone 2 — Scene Selector

- Реализовать SceneInfo, SceneCatalog, lazy cache, sorting.
- Реализовать SceneOpenService с save/cancel и state guards.
- Подключить toolbar dropdown, активную сцену и Preferences.
- Добавить тесты и пройти сценарии create/move/delete/duplicate name.

### Milestone 3 — стабилизация 0.1.0

- Review lifecycle, allocations, лишних зависимостей, обработки ошибок, meta GUIDs, пользовательской видимости.
- Пройти smoke-test, убедиться в Editor-only build. Проверить документацию установки из локальной папки и Git URL.
- Подготовить changelog и release checklist. Не делать push/tag/release без явного разрешения владельца.

## 13. Правила работы Codex / Claude Code

- Начинай с чтения этого файла и существующих файлов репозитория. Сначала кратко обозначь текущий milestone и намерение, затем выполняй работу. При наличии очевидного безопасного default не останавливайся ради необязательных уточнений; документируй решение.
- Делай небольшие законченные изменения. Не реализуй backlog без запроса. Не рефактори посторонний код, не удаляй пользовательские файлы и не меняй package ID/минимальную Unity version/лицензию без согласования.
- Используй публичные API и проверяй их на реальной версии. Не заявляй «compile passed», если запускалась только статическая проверка. Не создавай фиктивные test results или `.meta` с меняющимися GUID.
- Не используй новые NuGet/UPM зависимости, unsafe, native hooks и reflection без явного согласования. Не выполняй сетевую телеметрию, не отправляй project content третьим лицам, не используй секреты.
- Не выполняй destructive Git commands, `reset --hard`, force push, clean, commit/tag/push/release без соответствующего явного разрешения. Не трогай реальные проекты, кроме назначенного sandbox.
- Соблюдай читаемый C#: предсказуемые имена, явная ответственность, минимальная доступность типов, комментарии объясняют причины, а не пересказывают код. UI strings на английском. Не вводи framework ради двух features.
- README должен оставаться понятным человеку: требования, установка, локальная разработка, включение/скрытие toolbar elements, поведение timeScale, безопасность Scene Selector, известные ограничения.
- После этапа дай отчёт: изменённые файлы, решения и отклонения, фактически запущенные проверки с результатом, непроверенные сценарии, следующий milestone. Поддерживай checklist в этом файле или отдельном status документе, не помечая непроверенное как completed.

### Definition of Done для 0.1.0

- [ ] Package structure и метаданные валидны, meta-файлы стабильны.
- [ ] Unity 6.3 успешно импортирует и компилирует пакет.
- [ ] Time Scale и Scene Selector выполняют все обязательные acceptance criteria.
- [ ] Preferences управляют обеими features, настройки сохраняются.
- [ ] Edit Mode tests пройдены, ручная matrix задокументирована.
- [ ] Editor-only код не попадает в player build.
- [ ] Git URL установка проверена на отдельном проекте (после разрешённого push либо доступной тестовой Git revision).
- [ ] README, CHANGELOG и release checklist актуальны; известные ограничения явно описаны.

## 14. Официальные источники для проверки API

Проверять страницы с версией 6000.3; ссылки на более новые примеры используются лишь для понимания концепции, не как контракт совместимости.

- [Unity 6.3 LTS — What's new](https://docs.unity.com/en-us/engine/6000.3/manual/whats-new/unity63)
- [Unity 6.3 LTS announcement (unified toolbar API)](https://unity.com/blog/unity-6-3-lts-is-now-available)
- [MainToolbar (Unity 6000.3)](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityeditor/toolbars/maintoolbar)
- [MainToolbarSlider (Unity 6000.3, ScriptReference)](https://docs.unity3d.com/6000.3/Documentation/ScriptReference/Toolbars.MainToolbarSlider.html)
- [MainToolbarElementAttribute (Unity 6000.3, ScriptReference)](https://docs.unity3d.com/6000.3/Documentation/ScriptReference/Toolbars.MainToolbarElementAttribute.html)
- [Create custom packages](https://docs.unity.com/en-us/engine/6000.0/manual/packages-list/cus-pkg-development/custom-packages)
- [Git dependencies](https://docs.unity.com/en-us/engine/6000.0/manual/packages-list/upm-git)
- [Unity 6.3 ScriptReference — AssetDatabase.FindAssets](https://docs.unity3d.com/6000.3/Documentation/ScriptReference/AssetDatabase.FindAssets.html)
- [Unity 6.3 ScriptReference — SaveCurrentModifiedScenesIfUserWantsTo](https://docs.unity3d.com/6000.3/Documentation/ScriptReference/SceneManagement.EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo.html)

## 15. Стартовая команда (для владельца)

Открой Codex или Claude Code в корне git-репозитория и дай инструкцию:

> Прочитай AGENTS.md полностью. Изучи текущий репозиторий и доступную Unity environment. Начни Milestone 0, затем реализуй MVP по Milestone 1–3 последовательными проверяемыми этапами. Не реализуй backlog. Используй официальный Unity 6.3 API, не применяй reflection. Если Unity недоступна, подготовь код и тесты, но не заявляй о прохождении компиляции/тестов. Не выполняй commit, push, tag или release без моего разрешения. В конце перечисли изменения, результаты проверок и оставшиеся ограничения.

Claude Code может использовать `CLAUDE.md` как автоматически читаемый файл; для единого источника требований достаточно вручную дать указание прочитать AGENTS.md или создать небольшой CLAUDE.md с импортом `@AGENTS.md`, не дублируя спецификацию.
