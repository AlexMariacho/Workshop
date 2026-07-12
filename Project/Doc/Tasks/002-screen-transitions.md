# Task 002: Переходы между окнами

Реализация конечного автомата игровых состояний и переключения экранов. Зависит от Task 001 (ServiceLocator, GameManager).

## Схема переходов (из GDD §5.2)

```
MainMenu ──Start──→ AimMode ──Space──→ Playing ──все блоки──→ LevelComplete
                  ↑   ↑                  │   ↑                  │
                  │   │    lives>0       │   │ Escape           │ след. уровень
                  │   └──(респаун)───────┘   │                   │
                  │                          ├──Escape──→ Paused │
                  │    lives==0              │              ↑    │
                  └──GameOver←───────────────┘              └────┘
                                                        (Resume / Escape)

Playing ──все блоки последнего уровня──→ Victory → MainMenu
GameOver ──Restart──→ AimMode
GameOver ──Menu──→ MainMenu
```

## Steps

### 1. GameState enum
- [ ] Определить enum `GameState` в `Assets/Workshop/Scripts/Core/`:
  ```csharp
  public enum GameState { MainMenu, AimMode, Playing, Paused, LevelComplete, GameOver, Victory }
  ```

### 2. GameManager — конечный автомат
- [ ] `GameManager` (pure C#) в `Assets/Workshop/Scripts/Infrastracture/`
- [ ] Конструктор: `GameManager(GameSettings settings)` — принимает настройки (макс. жизней и т.д.)
- [ ] Ссылки на `ScoreManager`, `LevelManager`, `PowerUpManager` получает через `ServiceLocator.Get<T>()`
- [ ] `void Update()` — вызывается из `EntryPoint.Update()`, опрашивает ввод (см. §4)
- [ ] Свойство `GameState CurrentState { get; private set; }`
- [ ] `event Action<GameState, GameState> OnStateChanged` (старый, новый)
- [ ] Методы переходов:
  - `StartGame()` — MainMenu → AimMode, загружает GameScene если нужно, вызывает LevelManager.LoadLevel(0)
  - `LaunchBall()` — AimMode → Playing, запускает мяч (уведомление через событие)
  - `Pause()` — Playing → Paused, `Time.timeScale = 0`
  - `Resume()` — Paused → Playing, `Time.timeScale = 1`
  - `OnBallLost()` — Playing → AimMode (if lives > 0), иначе GameOver
  - `OnAllBricksDestroyed()` — Playing → LevelComplete / Victory
  - `NextLevel()` — LevelComplete → AimMode
  - `Restart()` — GameOver / LevelComplete → AimMode (сброс счёта)
  - `ReturnToMenu()` — GameOver / Victory → MainMenu (SceneManager.LoadScene)
  - `Quit()` — `Application.Quit()`
- [ ] Валидация: каждый переход доступен только из разрешённого состояния (логировать warning при невалидном)

### 3. SceneLoader
- [ ] `SceneLoader : MonoBehaviour` в `Assets/Workshop/Scripts/Infrastracture/`
- [ ] `void LoadScene(string sceneName)` / `void LoadScene(int buildIndex)`
- [ ] Использовать `SceneManager.LoadScene`
- [ ] Методы `LoadMainMenu()`, `LoadGameScene()`
- [ ] При загрузке GameScene — проверять, что EntryPoint корректно инициализируется

### 4. Интеграция с InputService
- [ ] В `GameManager.Update()` проверять:
  - `IInputService.IsLaunchPressed()` → если AimMode → `LaunchBall()`
  - `IInputService.IsPausePressed()` → если Playing → `Pause()`, если Paused → `Resume()`
  - `IInputService.IsQuickRestartPressed()` → если Playing/Paused/LevelComplete → `Restart()`
- [ ] GameManager получает IInputService через ServiceLocator

### 5. Интеграция со ScoreManager
- [ ] При `OnBallLost()` → `ScoreManager.LoseLife()`
- [ ] При `LevelComplete()` → сохранять финальный счёт (если нужно для High Score, Post-MVP)
- [ ] При `Restart()` → `ScoreManager.Reset()`

### 6. Интеграция с LevelManager
- [ ] Подписка на `LevelManager.OnAllBricksDestroyed` → вызов `OnAllBricksDestroyed()`
- [ ] Подписка на `LevelManager.OnLevelLoaded` → переход в AimMode (если ещё нет)
- [ ] Проверка `LevelManager.HasNextLevel` перед переходом LevelComplete → NextLevel или Victory

### 7. Респаун мяча (AimMode)
- [ ] При переходе в AimMode (после потери жизни или начале уровня):
  - Активировать countdown 1.5 сек (через корутину)
  - Инстанцировать мяч на ракетке (через ObjectPool или Instantiate)
  - Разблокировать запуск мяча через Space по истечении countdown
- [ ] `event Action<float> OnCountdown` — для отображения обратного отсчёта на HUD (Task 003)

### 8. Визуальная обратная связь состояний
- [ ] `event Action<GameState> OnStateChanged` — UI подписывается и показывает/прячет экраны
- [ ] Paused: `Time.timeScale = 0` при паузе, `Time.timeScale = 1` при выходе
- [ ] GameOver: задержка 0.5 сек перед показом экрана (для восприятия)
