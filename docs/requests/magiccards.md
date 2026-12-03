# Доработки пакета com.tonyzub.editor-tools — запросы MagicCards

Пакет — отдельный репозиторий пользователя (`TonyZub/unity-tools`). Здесь всё, что нужно MagicCards, по порядку
важности. Подключение в проекте — [editor-tools.md](editor-tools.md). После выхода версии с доработкой `architect`
переводит наши хуки на неё и убирает свои обходы.

## 1. Play From Bootstrap не должен ломать PlayMode-прогоны тестов — ошибка

**Сейчас.** При включённом Play From Bootstrap `EditorSceneManager.playModeStartScene` действует и на Test Runner.
Раннер входит в Play Mode из своей `InitTestScene…`, а Unity грузит BootstrapScene. Тесты не стартуют (0 тестов),
раннер виснет до таймаута. Воспроизведено при подключении (#117).

**Нужно.** На время PlayMode-прогона стартовая сцена снимается, после прогона возвращается.

**Как у нас сейчас** (`Scripts/Editor/Mcp/TestRunsSkipStartScene.cs`, ~20 строк):
- на `ExitingEditMode`, если стартовая сцена задана и активная сцена начинается с `InitTestScene`, путь сцены
  кладётся в `SessionState`, а `playModeStartScene` обнуляется;
- на `EnteredEditMode` сцена возвращается из `SessionState`. `SessionState` переживает перезагрузку домена во время прогона.

В пакете то же надёжнее сделать через `UnityEditor.TestTools.TestRunner.Api.ICallbacks` (`RunStarted` / `RunFinished`),
а не по имени сцены. С PlayMode-прогоном проверено: 47/47, стартовая сцена после прогона на месте. Когда это
появится в пакете, наш файл удаляется.

## 2. Debug Commands с параметрами — главное

**Сейчас.** Команда — статический метод без параметров. Поэтому нельзя поставить флаг DS (их десятки), выдать
конкретный предмет, позвать конкретного гостя или добавить денег на любую сумму. На каждое значение пришлось бы
писать свой метод.

**Нужно.** Команда — статический метод с параметрами; пакет сам строит окно с полями.

```csharp
[DebugCommand("Money/Add")]
static void AddMoney(int amount = 100) { … }

[DebugCommand("Items/Give")]
static void GiveItem([DebugOptions(nameof(ItemIds))] string id) { … }

[DebugCommand("Flags/Set")]
static void SetFlag([DebugOptions(nameof(FlagNames))] string flag, bool value = true) { … }

// Источник вариантов: статический метод того же класса без параметров. Вызывается при открытии окна,
// то есть в Play Mode из живой игры.
static IEnumerable<string> ItemIds() => …;
static IEnumerable<string> FlagNames() => …;
```

**Поведение в редакторе:**
- Метод без параметров — запускается сразу, как сейчас.
- Метод с параметрами — по клику в меню открывается всплывающее окно под кнопкой тулбара
  (`PopupWindow.Show` + `PopupWindowContent`). Поле на каждый параметр:

  | Тип параметра | Поле |
  |---|---|
  | `int`, `long` | `IntegerField` / `LongField` |
  | `float`, `double` | `FloatField` / `DoubleField` |
  | `string` | `TextField` |
  | `bool` | `Toggle` |
  | `enum` | `EnumField` (или `EnumFlagsField` для `[Flags]`) |
  | `string` с `[DebugOptions]` | выпадающий список с поиском (`AdvancedDropdown`): флагов и предметов десятки |

- Подпись поля — имя параметра (`amount` → «Amount»). Начальное значение — значение по умолчанию из C#.
- Окно запоминает последние введённые значения на сессию редактора (`SessionState`, ключ «полное имя метода +
  параметр»). Повтор той же команды — открыл и Enter.
- **Run** и Enter запускают команду, Esc закрывает окно. Исключение команды уходит в консоль, окно остаётся
  открытым — поправить значение и запустить снова.
- Метод с неподдерживаемым типом параметра виден в меню серым, в подсказке — причина. Сейчас такой метод молча
  пропадает, и непонятно почему.

**Что меняется в пакете:**
- `Runtime`: `DebugOptionsAttribute(string methodName)` для параметра, с `[Conditional("UNITY_EDITOR")]`, как
  у `DebugCommand`: в сборку игры не попадает.
- `Editor/Core/AttributedMethods`: вместо `FindStaticParameterless` — поиск статических методов, у которых все параметры
  поддерживаемых типов. Плюс проверка, что источник из `[DebugOptions]` существует и возвращает `IEnumerable<string>`.
- `Editor/DebugCommands`: окно параметров. `DebugCommandsToolbar.Run` открывает его, если у метода есть параметры.
- Тесты: какие сигнатуры принимаются; значения по умолчанию попадают в поля; `[DebugOptions]` находит источник, а при
  его отсутствии — понятная ошибка.

**Что сделаем у себя после выхода:** `Money/Add (amount)`, `Items/Give (id)`, `Flags/Set (flag, value)`,
`Duel/Challenge (guest)`. Команды `Money/+100`, `Items/Give all` и `Duel/Challenge first guest` останутся как быстрые.

## 3. Clear Saves из кода без диалога — желательно

**Сейчас.** Есть только `ClearWithConfirmation()` с модальным `DisplayDialog`. Из скрипта, теста или агента через
MCP (Unity без фокуса) кнопку не нажать: диалог блокирует редактор.

**Нужно.** Публичный `SaveCleaner.Clear()` без подтверждения: `PlayerPrefs.DeleteAll` + все `[ClearSavesHandler]`.
Кнопка на тулбаре по-прежнему спрашивает.

## 4. Мелочи — по желанию

- **«Повторить последнюю»** первым пунктом меню Debug Commands: «↻ Money/Add (250)».
- **Scene Selector: кнопки «предыдущая / следующая сцена»** по списку Build Profiles. Они были в нашей удалённой панели
  `MagicCards Scenes`.
- **Галочки у команд-переключателей.** Для `bool`-состояний (флаг DS включён или нет) — метод-поставщик пунктов меню:
  путь, состояние, действие. Нужен, только если после п. 2 окажется, что «Flags/Set» с поиском неудобен.
