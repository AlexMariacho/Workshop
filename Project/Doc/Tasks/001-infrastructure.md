# Task 001: Проектирование инфраструктуры

Фундамент проекта. Все последующие задачи зависят от этой.

## Steps

### 1. ScriptableObject-конфиги
- [x] `GameSettings` — глобальные параметры (макс. жизней = 5, стартовые жизни = 3, размер поля 12×10, скорость ракетки 8 ед/с)
- [x] `BrickConfig` — параметры типа блока: HP, очки, цвет (HEX), материал, шанс дропа power-up
- [x] `BrickType` — enum: Empty, Normal, Tough, Bonus, Armored, Indestructible
- [x] `PowerUpType` — enum: ExpandPaddle, MultiBall, SpeedDown, ExtraLife, Laser, StickyBall
- [x] `LevelData` — имя уровня, начальная скорость мяча (`initialBallSpeed`), ускорение (`ballAcceleration`), сетка `BrickType[]` (1D массив, cols=11, rows=8)
- [x] Для каждого BrickType создать `BrickConfig` asset (5 штук, Indestructible включая)

### 2. ServiceLocator
- [x] Статический класс `ServiceLocator` с методами `Register<T>(T service)`, `Get<T>()`, `Unregister<T>()`
- [x] Проверка на дубликаты при регистрации (логирование warning)
- [x] Проверка на отсутствие сервиса при `Get<T>()` (логирование error + default)

### 3. Сервисы
- [x] `IInputService` (интерфейс) + `InputService` (реализация, pure C#):
  - `float GetHorizontal()` → `Input.GetAxis("Horizontal")`
  - `bool IsLaunchPressed()` → `Input.GetKeyDown(KeyCode.Space)`
  - `bool IsPausePressed()` → `Input.GetKeyDown(KeyCode.Escape)`
  - `bool IsQuickRestartPressed()` → `Input.GetKeyDown(KeyCode.R)`
- [x] `GameManager` (pure C#) — конечный автомат состояний:
  - `GameState State { get; }` (enum: MainMenu, AimMode, Playing, Paused, LevelComplete, GameOver, Victory)
  - `void StartGame()`, `void LaunchBall()`, `void Pause()`, `void Resume()`, `void OnBallLost()`, `void OnAllBricksDestroyed()`, `void NextLevel()`, `void Restart()`, `void ReturnToMenu()`, `void Quit()`
  - Событие `event Action<GameState, GameState> OnStateChanged`
- [x] `ScoreManager` (pure C#):
  - `int Score { get; }`, `int Lives { get; }`
  - `void AddScore(int points)`, `void LoseLife()`, `void AddLife()`, `void Reset()`
  - `event Action<int> OnScoreChanged`, `event Action<int> OnLivesChanged`
- [x] `LevelManager` (pure C#):
  - `void LoadLevel(int index)`, `void LoadNextLevel()`, `bool HasNextLevel`
  - `LevelData CurrentLevelData { get; }`
  - `event Action<LevelData> OnLevelLoaded`
  - `int RemainingBricks { get; }` (считает разрушаемые блоки)
  - `event Action OnAllBricksDestroyed`
- [x] `PowerUpManager` (pure C#):
  - `void SpawnPowerUp(Vector3 position, PowerUpType type)`
  - `void ApplyEffect(PowerUpType type)`
  - Ограничение: макс. 2 активных timed power-up одновременно
- [x] `ObjectPool<T>` — generic-класс (pure C#), для мячей и power-up:
  - `T Get()`, `void Return(T obj)`, предзаполнение до `initialSize`

### 4. EntryPoint
- [x] `EntryPoint : MonoBehaviour` в `Assets/Workshop/Scripts/Infrastracture/` — точка входа сцены, выполняется в `Awake()`
- [x] Создаёт и регистрирует все сервисы в ServiceLocator:
  - `new InputService()` → `ServiceLocator.Register<IInputService>(...)`
  - `new GameManager(gameSettings)` → `ServiceLocator.Register<GameManager>(...)`
  - `new ScoreManager(gameSettings)` → `ServiceLocator.Register<ScoreManager>(...)`
  - `new LevelManager(levelDataAssets, brickConfigs, brickPrefab, bricksContainer)` → `ServiceLocator.Register<LevelManager>(...)`
  - `new PowerUpManager(powerUpPrefab, powerUpsContainer)` → `ServiceLocator.Register<PowerUpManager>(...)`
- [x] Ссылки на `GameSettings`, массив `LevelData[]`, массив `BrickConfig[]`, `Brick.prefab`, `PowerUp.prefab` — через инспектор
- [x] Ссылки на контейнеры `bricksContainer`, `activePowerUps` — через инспектор
- [x] После регистрации всех сервисов вызывает `GameManager.StartGame()`
- [x] В `Update()` пробрасывает вызов `gameManager.Update()` (для опроса ввода и смены состояний)

### 5. Сцены
- [x] `MainMenu` — сцена главного меню (пустая, только Canvas + MainMenuUI, см. Task 003)
- [x] `GameScene` — игровая сцена (структура согласно GDD §12.3):
  - Main Camera (Orthographic, Size=5, позиция (0,10,-0.5), поворот 60° по X)
  - Directional Light
  - Background (Quad/Plane, цвет #1A1A2E)
  - Walls: Left, Right, Top (Wall.cs с коллайдерами, цвет #333344)
  - DeathZone (триггер-коллайдер, Z < -5.5)
  - Paddle (GameObject + PaddleController, см. Task 004)
  - EntryPoint (инициализация всех сервисов)
  - Bricks (контейнер, динамически заполняется LevelBuilder)
  - ActiveBalls (контейнер)
  - ActivePowerUps (контейнер)
  - HUD Canvas (Screen Space - Overlay, см. Task 003)
- [x] Добавить сцены в Build Settings (MainMenu = index 0, GameScene = index 1)

### 6. Настройка Input Manager
- [x] Ось `Horizontal`: A/D + LeftArrow/RightArrow (стандартно)
- [x] Клавиши: Space, Escape, R — через KeyCode (не требуют отдельных осей)

### 7. Prefabs (заглушки / базовая геометрия)
- [x] `Brick.prefab` — Cube (1×0.5×0.5), компонент Brick.cs (см. Task 004), материал назначается через BrickConfig
- [x] `Ball.prefab` — Sphere (радиус 0.25), компонент BallController.cs (см. Task 004)
- [x] `PowerUp.prefab` — Capsule, компонент PowerUp.cs (см. Task 004)
- [x] Создать материалы для 5 типов блоков по палитре GDD §9.1

### 8. Материалы
- [x] `M_NormalBrick` — синий `#4488FF`
- [x] `M_ToughBrick` — оранжевый `#FF8844`
- [x] `M_BonusBrick` — зелёный `#44FF44`
- [x] `M_ArmoredBrick` — фиолетовый `#AA44FF`
- [x] `M_IndestructibleBrick` — серый металлик `#888899`
- [x] `M_Paddle` — бело-голубой `#66AAFF`
- [x] `M_Ball` — белый `#FFFFFF`
- [x] Все на Standard shader (или URP Lit, если проект URP)
