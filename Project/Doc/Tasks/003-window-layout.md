# Task 003: Верстка окон

Реализация UI-экранов и HUD. Зависит от Task 001 (ServiceLocator, сервисы) и Task 002 (GameManager + GameState).

## Структура UI
Все UI-элементы размещаются на Canvas (Screen Space - Overlay). Один Canvas на сцену.

### MainMenu (Canvas в сцене MainMenu)
### GameScene UI (Canvas в сцене GameScene): HUD + PauseMenu + GameOverScreen + LevelCompleteScreen + VictoryScreen

## Steps

### 1. MainMenu Screen
- [x] Canvas в сцене MainMenu, Screen Space - Overlay
- [x] Заголовок «ARKANOID 3D» — TextMeshPro, крупный шрифт, цвет белый, по центру-верху
- [x] Кнопка «START» — по центру, вызывает `SceneManager.LoadScene(1)` (GameScene)
- [x] Кнопка «QUIT» — под Start, вызывает `Application.Quit()`
- [x] Фон: тёмно-синий `#1A1A2E`
- [x] `MainMenuUI : MonoBehaviour` в `Assets/KvantWorkshop/Scripts/Ui/` — привязка OnClick в инспекторе

### 2. HUD — игровой интерфейс
- [x] `HUDController : MonoBehaviour` в `Assets/KvantWorkshop/Scripts/Ui/`
- [x] **Score** — Top-Left, TextMeshPro, формат `SCORE: 0000`
  - Подписка на `ScoreManager.OnScoreChanged`
- [x] **Lives** — Top-Right, иконки сердечек (♡), через TextMeshPro
  - Формат: `♡ ♡ ♡` (количество = текущим жизням)
  - Подписка на `ScoreManager.OnLivesChanged`
- [x] **Level** — Top-Center, TextMeshPro, формат `LEVEL 3`
  - Подписка на `LevelManager.OnLevelLoaded`
- [x] **Pause Button** — Top-Right corner, ⏸, OnClick → `GameManager.Pause()`
  - Показывается только в AimMode и Playing
- [x] **Countdown** — Center, TextMeshPro
  - Подписка на `GameManager.OnCountdown`, формат `3... 2... 1... GO!`
  - Скрывается после истечения таймера
- [x] Получение сервисов через `ServiceLocator.Get<T>()` в `Start()`
- [x] Подписка на события сервисов в `OnEnable()`, отписка в `OnDisable()`

### 3. Pause Screen
- [x] `PauseMenuUI : MonoBehaviour` в `Assets/KvantWorkshop/Scripts/Ui/`
- [x] Заголовок «PAUSED» — по центру
- [x] Кнопка «RESUME» — по центру, вызывает `GameManager.Resume()`
- [x] Кнопка «RESTART» — под Resume, вызывает `GameManager.Restart()`
- [x] Кнопка «MAIN MENU» — под Restart, вызывает `GameManager.ReturnToMenu()`
- [x] Полупрозрачный фон (затемнение игрового поля, Image с альфой 0.5)
- [x] `SetVisible(bool)` — вызывается ScreenVisibilityController через `OnStateChanged`

### 4. Level Complete Screen
- [x] `LevelCompleteUI : MonoBehaviour` в `Assets/KvantWorkshop/Scripts/Ui/`
- [x] Заголовок «LEVEL COMPLETE!» — по центру, цвет зелёный
- [x] Текст с очками за уровень — под заголовком (из ScoreManager)
- [x] Кнопка «NEXT LEVEL» — по центру
- [x] `SetVisible(bool, int score)`

### 5. Game Over Screen
- [x] `GameOverUI : MonoBehaviour` в `Assets/KvantWorkshop/Scripts/Ui/`
- [x] Заголовок «GAME OVER» — по центру, цвет красный
- [x] Финальный счёт — под заголовком (из ScoreManager)
- [ ] High Scores (3 лучших) — через `PlayerPrefs` (Post-MVP — заглушка)
- [x] Кнопка «RESTART» — по центру, вызывает `GameManager.Restart()`
- [x] Кнопка «MAIN MENU» — под Restart, вызывает `GameManager.ReturnToMenu()`
- [x] `SetVisible(bool, int finalScore)`

### 6. Victory Screen
- [x] `VictoryUI : MonoBehaviour` в `Assets/KvantWorkshop/Scripts/Ui/`
- [x] Заголовок «YOU WIN!» — по центру, цвет золотой/жёлтый
- [x] Финальный счёт — под заголовком
- [x] Кнопка «MAIN MENU» — по центру
- [x] Кнопка «QUIT» — под Main Menu
- [x] `SetVisible(bool, int finalScore)`

### 7. ScreenVisibilityController
- [x] `ScreenVisibilityController : MonoBehaviour` в `Assets/KvantWorkshop/Scripts/Ui/`
- [x] Хранит ссылки на все UI-панели (PauseMenuUI, GameOverUI, LevelCompleteUI, VictoryUI)
- [x] Подписка на `GameManager.OnStateChanged`
- [x] При смене состояния: скрывает все панели, показывает нужную
- [x] Логика:
  - `MainMenu` → скрыть всё
  - `AimMode` / `Playing` → скрыть все панели, HUD активен
  - `Paused` → показать PauseScreen
  - `LevelComplete` → показать LevelCompleteScreen
  - `GameOver` → показать GameOverScreen
  - `Victory` → показать VictoryScreen

### 8. Canvas и настройка растяжения
- [x] Canvas Scaler: Scale With Screen Size, Reference Resolution 1920×1080
- [x] Все элементы UI используют anchors для корректного позиционирования
- [ ] Проверить отображение при разрешениях 16:9 и 16:10 (требуется ручная проверка)
