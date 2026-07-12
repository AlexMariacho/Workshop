# Task 004: Кор геймплей

Реализация игровых механик. Зависит от Task 001 (сервисы, ScriptableObjects, префабы). Может выполняться параллельно с Task 002 и 003.

## Steps

### 1. PaddleController
- [ ] `PaddleController : MonoBehaviour` в `Assets/Workshop/Scripts/Core/`
- [ ] `float speed` (из GameSettings, базовая = 8 ед/с)
- [ ] `float baseWidth = 3`, `float expandedWidth = 5`
- [ ] Движение по оси X: `Input.GetAxis("Horizontal") * speed * Time.deltaTime`
  - Получает `IInputService` через `ServiceLocator.Get<IInputService>()`
- [ ] Ограничение движения: `Mathf.Clamp(x, leftWall.x + halfWidth, rightWall.x - halfWidth)`
  - Границы определяются через ссылки на WallLeft/WallRight или через конфиг уровня
- [ ] **Aim Mode**: мяч приклеен к центру ракетки, позиция обновляется каждый кадр
  - Ссылка на текущий приклеенный мяч (`BallController attachedBall`)
  - При запуске: `attachedBall.Launch(...)`, затем `attachedBall = null`
- [ ] **PowerUp-эффекты**:
  - `SetExpanded(bool)` — увеличивает ширину до expandedWidth (через `transform.localScale`)
  - `EnableLaser(float duration)` — включает стрельбу лазерами (Post-MVP, см. Task 004 §9)
  - `EnableSticky()` — при следующем касании мяч прилипает
- [ ] Visual: назначить `M_Paddle` материал

### 2. Ball — кастомная физика
- [ ] `BallController : MonoBehaviour` в `Assets/Workshop/Scripts/Core/`
- [ ] **Параметры**:
  - `Vector3 velocity` — направление движения (единичный вектор)
  - `float speed` — скалярная скорость (стартовая из LevelData, ~7 ед/с)
  - `float maxSpeed = 15`
  - `float acceleration` — +0.2 ед/с (из LevelData)
  - `float radius = 0.25`
  - `LayerMask collisionMask` — блоки + стены + ракетка + DeathZone
- [ ] **Движение в Update()**:
  ```csharp
  float step = speed * Time.deltaTime;
  Vector3 direction = velocity.normalized;
  int subSteps = Mathf.CeilToInt(step / radius);
  float subStep = step / subSteps;
  for (int i = 0; i < subSteps; i++) {
      // Physics.SphereCast
      if (Physics.SphereCast(pos, radius, direction, out hit, subStep, collisionMask)) {
          // Reflect + resolve position
          velocity = Vector3.Reflect(velocity, hit.normal).normalized;
          float moveDistance = hit.distance - radius;
          if (moveDistance > 0f)
              transform.Translate(direction * moveDistance, Space.World);
          transform.Translate(hit.normal * 0.01f, Space.World);
          OnCollide(hit.collider);
          break;
      } else {
          transform.Translate(direction * subStep, Space.World);
      }
  }
  // Нормализация скорости после каждого кадра
  velocity = velocity.normalized;
  ```
- [ ] **Ускорение**: `speed = Mathf.Min(speed + acceleration * Time.deltaTime, maxSpeed)`
- [ ] **Запуск мяча** (`Launch(Vector3 direction)`):
  - Начальный угол: до 30° от вертикали вверх (Z+)
  - `velocity = Quaternion.Euler(0, Random.Range(-30f, 30f), 0) * Vector3.forward`
  - `speed = initialBallSpeed`
- [ ] **Отскок от ракетки** (GDD §3.1):
  ```csharp
  float hitFactor = (ball.x - paddle.x) / (paddle.width / 2);
  float angle = hitFactor * 60f; // maxBounceAngle = 60°
  velocity = Quaternion.Euler(0, angle, 0) * Vector3.forward;
  ```
- [ ] **Отскок от стен**: `velocity = Vector3.Reflect(velocity, hit.normal)`
- [ ] **Нормализация**: после каждого отскока `velocity = velocity.normalized * speed`
- [ ] **Speed Down (power-up)**: `speed *= 0.7f` на время действия
- [ ] **Sticky Ball**: при касании ракетки с активным Sticky — мяч прилипает (AimMode)

### 3. CollisionHandler
- [ ] `CollisionHandler : MonoBehaviour` в `Assets/Workshop/Scripts/Core/`
- [ ] Централизует обработку коллизий мяча:
  - `OnBallCollideBrick(BallController ball, Brick brick)`
  - `OnBallCollideWall(BallController ball, Wall wall)`
  - `OnBallCollidePaddle(BallController ball, PaddleController paddle)`
  - `OnBallCollideDeathZone(BallController ball, DeathZone zone)`
- [ ] Получает ссылки на `GameManager`, `ScoreManager`, `PowerUpManager` через `ServiceLocator.Get<T>()`
- [ ] Логика:
  - Brick → `brick.TakeDamage()`, `ScoreManager.AddScore(brick.points)`, шанс дропа power-up
  - DeathZone → `GameManager.OnBallLost()`
  - Paddle → отскок по формуле + проверка StickyBall
- [ ] Альтернатива: можно разнести логику по самим компонентам (BallController сам вызывает `brick.TakeDamage()`), но централизация упрощает поддержку

### 4. Brick
- [ ] `Brick : MonoBehaviour` в `Assets/Workshop/Scripts/Core/`
- [ ] `BrickType type` (из BrickConfig)
- [ ] `int currentHP` — текущее здоровье
- [ ] `bool indestructible` — если BrickType == Indestructible, урон не наносится
- [ ] `void TakeDamage()`:
  - Если `indestructible` → return
  - `currentHP--`
  - Визуальная обратная связь: вспышка белым на 0.05с (через корутину + material.color)
  - Тряска: `transform.position += Random.insideUnitSphere * 0.02f`, возврат через 0.1с
  - Если `currentHP <= 0` → `DestroyBrick()`
- [ ] `void DestroyBrick()`:
  - `ScoreManager.AddScore(config.points)`
  - VFX: спаун 5–8 мелких частиц цвета блока (простой ParticleSystem или Instantiate кубиков), исчезают через 0.5с
  - PowerUp drop: если `Random.value < config.dropChance` → PowerUpManager.SpawnPowerUp(position, randomType)
  - `Destroy(gameObject)`
  - Уведомить `LevelManager` о разрушении: `LevelManager.OnBrickDestroyed()`
- [ ] Инициализация: `Initialize(BrickConfig config)` — назначает тип, HP, цвет/материал

### 5. Level Builder
- [ ] `LevelBuilder : MonoBehaviour` в `Assets/Workshop/Scripts/Core/`
- [ ] Метод `BuildLevel(LevelData levelData)` — вызывается LevelManager при загрузке уровня
- [ ] Спаунит блоки согласно сетке `levelData.grid`
  - Ячейка сетки: 1 × 0.5 ед (ширина × высота)
  - Отступ от краёв: 0.5 ед
  - Позиция блоков в верхней трети поля (Z от 1 до 4.5)
  - `BrickType.Empty` = пропустить ячейку
  - Для каждого типа берёт `BrickConfig` из массива, переданного в `LevelManager` через `EntryPoint`
- [ ] Сохраняет ссылки на все заспауненные блоки для LevelManager

### 6. Walls & DeathZone
- [ ] `Wall : MonoBehaviour` — пустой компонент-маркер или с минимальной логикой (не нужна, коллизии обрабатывает Ball)
  - Left: X = -6, Right: X = 6, Top: Z = 5
  - Каждый имеет BoxCollider (isTrigger = false для Left/Right/Top)
- [ ] `DeathZone : MonoBehaviour` в `Assets/Workshop/Scripts/Core/`
  - BoxCollider с `isTrigger = true`, размер 12×1, позиция Z = -5.5
  - При входе мяча: вызывает `GameManager.OnBallLost()`

### 7. PowerUp
- [ ] `PowerUp : MonoBehaviour` в `Assets/Workshop/Scripts/Core/`
- [ ] `PowerUpType type`
- [ ] Падает вниз по Z со скоростью 3 ед/с
- [ ] `void Initialize(PowerUpType type)` — задаёт тип и цвет (GDD §9.1: капсула жёлтая `#FFCC00`)
- [ ] Коллизия с ракеткой: `OnTriggerEnter(Collider other)` → если `other.GetComponent<PaddleController>()`
  - Вызывает `PowerUpManager.ApplyEffect(type)`
  - Визуал подбора: кольцо расширяется от ракетки (простой эффект, опционально в MVP)
- [ ] Достижение DeathZone: `OnTriggerEnter` с DeathZone → `Destroy(gameObject)`
- [ ] Использует ObjectPool (пул на 10 объектов в PowerUpManager)

### 8. PowerUp Effects
- [ ] `PowerUpManager.ApplyEffect(PowerUpType type)` — реализация эффектов:
  - **ExpandPaddle**: увеличивает ширину ракетки в 1.6× (`PaddleController.SetExpanded(true)`)
    - Длительность 15 сек, через корутину с таймером, после истечения — `SetExpanded(false)`
  - **MultiBall**: делит текущий мяч на 3 веером ±15°
    - Берёт reference-мяч (первый в списке активных)
    - Для каждого нового мяча: `Quaternion.Euler(0, -15f + i*15f, 0) * ball.velocity`
    - Спаунит через ObjectPool
  - **ExtraLife**: `ScoreManager.AddLife()` (но не более макс. 5)
  - **SpeedDown** (Post-MVP): все мячи `ball.speed *= 0.7f`, длительность 10 сек
  - **Laser** (Post-MVP): PaddleController.EnableLaser(10f)
  - **StickyBall** (Post-MVP): до следующего касания
- [ ] Лимит: макс. 2 активных timed power-up одновременно
  - Хранить список `List<(PowerUpType, float endTime)>`, при добавлении 3-го удалять самый старый
- [ ] Мгновенные эффекты (MultiBall, ExtraLife) не учитываются в лимите
- [ ] При смерти и респауне активные timed power-up НЕ сбрасываются

### 9. Lasers (Post-MVP)
- [ ] `Laser : MonoBehaviour` в `Assets/Workshop/Scripts/Core/`
- [ ] Лучи из краёв ракетки (left/right), стреляют вверх по Z
- [ ] При контакте с блоком: вызывают `brick.TakeDamage()` каждый кадр (или с интервалом 0.1с)
- [ ] Скорость лазера: мгновенный луч (LineRenderer) или быстрый снаряд
- [ ] Активация на 10 сек

### 10. Screen Shake (базовый VFX)
- [ ] `ScreenShake : MonoBehaviour` в `Assets/Workshop/Scripts/Core/`
- [ ] Статический метод `Trigger(float intensity, float duration)`
- [ ] При разрушении Armored блока: `ScreenShake.Trigger(0.05f, 0.1f)`
- [ ] При потере жизни: красная вспышка на весь экран на 0.3 сек (Image overlay с альфа-анимацией)
