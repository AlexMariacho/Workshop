# Task 003: Верстка окон

Реализация UI-экранов и HUD. Зависит от Task 001 (ServiceLocator, сервисы) и Task 002 (GameManager + GameState).

## Структура UI
Все UI-элементы размещаются на Canvas (Screen Space - Overlay). Один Canvas на сцену.

### MainMenu (Canvas в сцене MainMenu)
### GameScene UI (Canvas в сцене GameScene): HUD + PauseMenu + GameOverScreen + LevelCompleteScreen + VictoryScreen

## Steps

### 1. MainMenu Screen
- [ ] Canvas в сцене MainMenu, Screen Space - Overlay
- [ ] Заголовок «ARKANOID 3D» — TextMeshPro, крупный шрифт, цвет белый, по центру-верху
- [ ] Кнопка «START» — по центру, вызывает `GameManager.StartGame()` (через SceneLoader загружает GameScene)
- [ ] Кнопка «QUIT» — под Start, вызывает `Application.Quit()`
- [ ] Фон: тёмно-синий `#1A1A2E`
- [ ] `MainMenuUI : MonoBehaviour` в `Assets/Workshop/Scripts/Ui/` — привязка OnClick в инспекторе

### 2. HUD — игровой интерфейс
- [ ] `HUDController : MonoBehaviour` в `Assets/Workshop/Scripts/Ui/`
- [ ] **Score** — Top-Left, TextMeshPro, формат `SCORE: 0000`
  - Подписка на `ScoreManager.OnScoreChanged`
- [ ] **Lives** — Top-Right, иконки сердечек (♡), через TextMeshPro или Image
  - Формат: `♡ ♡ ♡` (количество = текущим жизням)
  - Подписка на `ScoreManager.OnLivesChanged`
- [ ] **Level** — Top-Center, TextMeshPro, формат `LEVEL 3`
  - Подписка на `LevelManager.OnLevelLoaded`
- [ ] **Pause Button** — Top-Right corner, иконка ⏸ (TextMeshPro или Image), OnClick → `GameManager.Pause()`
  - Показывается только в AimMode и Playing
- [ ] **Countdown** — Center, TextMeshPro
  - Подписка на `GameManager.OnCountdown` (Task 002 §7), формат `3... 2... 1... GO!`
  - Скрывается после истечения таймера
- [ ] Получение сервисов через `ServiceLocator.Get<T>()` в `Start()`
- [ ] Подписка на события сервисов в `OnEnable()`, отписка в `OnDisable()`

### 3. Pause Screen
- [ ] `PauseMenuUI : MonoBehaviour` в `Assets/Workshop/Scripts/Ui/`
- [ ] Заголовок «PAUSED» — по центру
- [ ] Кнопка «RESUME» — по центру, вызывает `GameManager.Resume()`
- [ ] Кнопка «RESTART» — под Resume, вызывает `GameManager.Restart()`
- [ ] Кнопка «MAIN MENU» — под Restart, вызывает `GameManager.ReturnToMenu()`
- [ ] Полупрозрачный фон (затемнение игрового поля, Image с альфой 0.5)
- [ ] `SetVisible(bool)` — метод, вызывается GameManager через событие `OnStateChanged`

### 4. Level Complete Screen
- [ ] `LevelCompleteUI : MonoBehaviour` в `Assets/Workshop/Scripts/Ui/`
- [ ] Заголовок «LEVEL COMPLETE!» — по центру, цвет зелёный
- [ ] Текст с очками за уровень — под заголовком (из ScoreManager)
- [ ] Кнопка «NEXT LEVEL» (или «VICTORY» если последний уровень) — по центру
- [ ] `SetVisible(bool, int score)`

### 5. Game Over Screen
- [ ] `GameOverUI : MonoBehaviour` в `Assets/Workshop/Scripts/Ui/`
- [ ] Заголовок «GAME OVER» — по центру, цвет красный
- [ ] Финальный счёт — под заголовком (из ScoreManager)
- [ ] High Scores (3 лучших) — через `PlayerPrefs` (Post-MVP — можно сделать заглушку)
- [ ] Кнопка «RESTART» — по центру, вызывает `GameManager.Restart()`
- [ ] Кнопка «MAIN MENU» — под Restart, вызывает `GameManager.ReturnToMenu()`
- [ ] `SetVisible(bool, int finalScore)`

### 6. Victory Screen
- [ ] `VictoryUI : MonoBehaviour` в `Assets/Workshop/Scripts/Ui/`
- [ ] Заголовок «YOU WIN!» — по центру, цвет золотой/жёлтый
- [ ] Финальный счёт — под заголовком
- [ ] Кнопка «MAIN MENU» — по центру
- [ ] Кнопка «QUIT» — под Main Menu
- [ ] `SetVisible(bool, int finalScore)`

### 7. ScreenVisibilityController
- [ ] `ScreenVisibilityController : MonoBehaviour` в `Assets/Workshop/Scripts/Ui/`
- [ ] Хранит ссылки на все UI-панели (PauseMenuUI, GameOverUI, LevelCompleteUI, VictoryUI)
- [ ] Подписка на `GameManager.OnStateChanged`
- [ ] При смене состояния: скрывает все панели, показывает нужную
- [ ] Логика:
  - `MainMenu` → скрыть всё (или неактуально — это другая сцена)
  - `AimMode` → скрыть все панели, показать HUD
  - `Playing` → скрыть все панели, показать HUD
  - `Paused` → показать PauseScreen
  - `LevelComplete` → показать LevelCompleteScreen
  - `GameOver` → показать GameOverScreen
  - `Victory` → показать VictoryScreen

### 8. Canvas и настройка растяжения
- [ ] Canvas Scaler: Scale With Screen Size, Reference Resolution 1920×1080
- [ ] Все элементы UI используют anchors для корректного позиционирования
- [ ] Проверить отображение при разрешениях 16:9 и 16:10
