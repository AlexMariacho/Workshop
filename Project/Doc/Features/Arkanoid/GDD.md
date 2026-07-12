# Game Design Document — Arkanoid 3D

---

## 1. Overview

### 1.1 High Concept
3D-арканоид с фиксированной камерой сверху. Игрок управляет платформой-ракеткой в нижней части поля, отбивает мяч и разбивает блоки, выстроенные в сетку в верхней части экрана. Цель — разбить все разрушаемые блоки на уровне.

### 1.2 Platform & Controls
- **Платформа:** Windows (ПК)
- **Управление:** клавиатура (стандартный Unity Input, без New Input System)
- Мышь и геймпад — опционально, не входят в MVP

### 1.3 Target Audience
Казуальные и мидкор-игроки. Возраст 6+. Жанр: аркада / brick-breaker.

---

## 2. Core Gameplay

### 2.1 Gameplay Loop

```
[Запуск уровня] → [Мяч на ракетке] → (Space) → [Мяч в игре]
       ↕
[Отбивание мяча ракеткой] → [Разрушение блоков / сбор бонусов]
       ↕
[Мяч падает в DeathZone] → [Потеря жизни]
       ├── lives > 0 → респаун мяча на ракетке, продолжение уровня
       └── lives == 0 → Game Over
       ↕
[Все разрушаемые блоки разбиты] → Level Complete → Следующий уровень
       └── последний уровень пройден → Victory
```

**Внутриигровой цикл (второстепенный, на уровне одного розыгрыша мяча):**
1. Мяч стартует приклеенным к центру ракетки
2. Игрок целится, двигая ракетку влево-вправо (ось X в плоскости XZ)
3. Игрок нажимает `Space` — мяч запускается вверх с начальным углом
4. Мяч летит, отражаясь от стен, блоков и ракетки
5. При столкновении с блоком: блок теряет 1 HP, мяч отражается. Если HP блока ≤ 0 — блок разрушается, начисляются очки
6. Часть блоков при разрушении дропают power-up (падает вниз по оси Z к игроку)
7. Игрок ловит power-up ракеткой — эффект активируется
8. Если мяч пролетает мимо ракетки за нижнюю границу поля (DeathZone) — потеря жизни
9. Если жизни остались — мяч респаунится на ракетке, иначе Game Over

### 2.2 Win / Lose Conditions
| Событие | Результат |
|---------|-----------|
| Разрушены все разрушаемые блоки уровня | Level Complete → следующий уровень |
| Пройдены все уровни | Victory |
| Мяч упал в DeathZone, lives == 0 | Game Over |
| Мяч упал в DeathZone, lives > 0 | Потеря 1 жизни, респаун мяча |

### 2.3 Player Fantasy
Игрок ощущает контроль над хаосом: несколько мячей одновременно, цепные разрушения блоков, сбор бонусов, нарастающая скорость. «Ещё один уровень» — петля удержания.

---

## 3. Mechanics

### 3.1 Paddle (Ракетка)

| Параметр | Значение |
|----------|----------|
| Движение | По оси X (плоскость XZ) |
| Скорость (базовая) | 8 ед/с |
| Ширина (базовая) | 3 ед |
| Ширина (c Expand) | 5 ед |
| Угол отскока мяча | Зависит от места попадания на ракетку (край = острый угол, центр = почти вертикально вверх) |

- Управление через `Input.GetAxis("Horizontal")` — A/D и стрелки
- Ракетка ограничена левой и правой стеной (не выходит за границы)
- Мяч прилипает к ракетке в режиме ожидания (Aim Mode)

**Расчёт угла отскока от ракетки:**
```
float hitFactor = (ball.position.x - paddle.position.x) / (paddle.width / 2);
float angle = hitFactor * maxBounceAngle;  // maxBounceAngle ≈ 60°
ball.velocity = Quaternion.Euler(0, angle, 0) * Vector3.forward * ball.speed;
```

### 3.2 Ball (Мяч)

| Параметр | Значение |
|----------|----------|
| Скорость (стартовая) | 7 ед/с |
| Ускорение | +0.2 ед/с каждую секунду игры |
| Максимальная скорость | 15 ед/с |
| Радиус | 0.25 ед |
| Физика | Кастомная (velocity-based, без Unity Physics) |

- **Кастомная физика:** мяч хранит `Vector3 velocity`. Каждый `Update()` движение выполняется методом `transform.Translate()`:
  ```csharp
  float step = ballSpeed * Time.deltaTime;
  Vector3 direction = velocity.normalized;
  transform.Translate(direction * step, Space.World);
  ```
  Это даёт более плавное перемещение по сравнению с прямой записью `position`.
- **Коллизии:** `Physics.SphereCast` из текущей позиции мяча в направлении движения, с радиусом мяча. SphereCast точнее обычного Raycast, так как учитывает объём мяча и не даёт ему проходить сквозь углы блоков.
- **Саб-степпинг:** при высокой скорости мяч может пролететь сквозь тонкий объект за 1 кадр. Для предотвращения этого используется дробление шага перемещения на подшаги не длиннее радиуса мяча:
  ```csharp
  int subSteps = Mathf.CeilToInt(step / ballRadius);
  for (int i = 0; i < subSteps; i++)
  {
      float subStep = step / subSteps;
      // SphereCast на каждом подшаге
  }
  ```
- **Отскок:** `velocity = Vector3.Reflect(velocity, hitNormal)`
- **Нормализация:** после каждого отскока скорость нормализуется и умножается на текущий `ballSpeed` (чтобы скорость не гасилась при отражении под острым углом).
- **Коррекция позиции:** после отскока мяч выталкивается из коллайдера на `radius + 0.01f` вдоль нормали, чтобы избежать повторного срабатывания коллизии на следующем кадре.

### 3.3 Bricks (Блоки) — 5 типов

| # | Тип | HP | Очки | Цвет | Дропает power-up? | Примечание |
|---|-----|----|------|------|--------------------|------------|
| 1 | **Normal** | 1 | 100 | Синий `#4488FF` | Нет | Базовый блок. Разрушается с 1 удара |
| 2 | **Tough** | 2 | 200 | Оранжевый `#FF8844` | Нет | После 1-го удара меняет цвет на более тёмный |
| 3 | **Bonus** | 1 | 150 | Зелёный `#44FF44` | Да, случайный | Всегда дропает случайный power-up |
| 4 | **Armored** | 3 | 500 | Фиолетовый `#AA44FF` | Да, случайный | Этапы: фиолетовый → розовый → красный → разрушен |
| 5 | **Indestructible** | ∞ | 0 | Серый `#888888` | Нет | Стальной блок. Нельзя разрушить. Используется как препятствие на сетке |

**Механика HP блоков:**
- При попадании мяча: `brickHealth--`. Если `brickHealth <= 0` → Destroy + очки + VFX + возможный спаун power-up
- Отражение мяча происходит всегда, даже если блок не разрушен
- Визуальная обратная связь: блок «вспыхивает» белым на 0.05с при ударе, трясётся

**Размещение:**
- Блоки размещаются на фиксированной сетке (grid) в плоскости XZ в верхней трети поля
- Ячейка сетки: 1 × 0.5 ед (ширина × высота)
- Отступ от краёв поля: 0.5 ед
- Схема блоков задаётся в `LevelData` ScriptableObject (см. §6)

### 3.4 Power-ups (Бонусы) — 6 типов

При разрушении Bonus или Armored блока с вероятностью выпадения (определяется в конфиге блока) спаунится power-up. Power-up падает вниз по оси Z со скоростью 3 ед/с. Игрок ловит его ракеткой. Если power-up достигает DeathZone — исчезает.

| # | Тип | Эффект | Длительность | Визуал |
|---|-----|--------|--------------|--------|
| 1 | **Expand Paddle** | Ширина ракетки ×1.6 | 15 сек | Ракетка растягивается |
| 2 | **Multi Ball** | Текущий мяч делится на 3 (веером ±15°) | Мгновенный | 2 новых мяча спаунятся из позиции текущего |
| 3 | **Speed Down** | Скорость всех мячей −30% | 10 сек | Мячи меняют цвет на голубой |
| 4 | **Extra Life** | +1 жизнь | Мгновенный | Эффект на HUD |
| 5 | **Laser** | Из ракетки стреляют 2 лазера вверх, разрушают блоки при контакте | 10 сек | Красные лучи из краёв ракетки |
| 6 | **Sticky Ball** | Мяч прилипает к ракетке после следующего касания | До запуска | Мяч светится зелёным |

**Правила:**
- Одновременно активных power-up'ов с длительностью — не более 2. При подборе 3-го заменяется самый старый
- Мгновенные эффекты (Multi Ball, Extra Life) не учитываются в лимите
- При смерти и респауне мяча активные power-up с длительностью НЕ сбрасываются

### 3.5 Lives & Death Zone

- Начальное количество жизней: **3**
- Максимальное количество жизней: **5**
- DeathZone — коллайдер-триггер шириной во всё поле, расположенный за нижней границей (за позицией ракетки)
- При входе мяча в DeathZone: `lives--`, уничтожение всех мячей на сцене
- Если lives > 0: респаун 1 мяча на ракетке через 1.5 сек (с обратным отсчётом на HUD)
- Если lives == 0: переход в Game Over

---

## 4. Controls

Используется **стандартный Unity Input** (`Input` класс, без New Input System).

**Настройки Input Manager (Edit → Project Settings → Input Manager):**
- Ось `Horizontal` привязана к клавишам `A`/`D` и `LeftArrow`/`RightArrow`
- `Space` для запуска мяча
- `Escape` для паузы

### 4.1 Keyboard

| Действие | Клавиши | Код |
|----------|---------|-----|
| Движение ракетки влево | `A` / `←` | `Input.GetAxis("Horizontal")` |
| Движение ракетки вправо | `D` / `→` | `Input.GetAxis("Horizontal")` |
| Запуск мяча | `Space` | `Input.GetKeyDown(KeyCode.Space)` |
| Пауза / Продолжить | `Escape` | `Input.GetKeyDown(KeyCode.Escape)` |
| Быстрый перезапуск уровня | `R` | `Input.GetKeyDown(KeyCode.R)` |

### 4.2 Mouse (Post-MVP)

- Движение ракетки следует за позицией мыши по оси X
- Запуск мяча: левая кнопка мыши

### 4.3 Gamepad (Post-MVP)

- Левый стик / D-pad для движения ракетки
- `A` (South button) для запуска мяча
- `Start` для паузы

---

## 5. Game States & Flow

### 5.1 State List

| State | Вход | Выход | Действия игрока |
|-------|------|-------|-----------------|
| **MainMenu** | Запуск игры | Start → Playing | Навигация по меню |
| **AimMode** | Начало уровня / респаун | Space → Playing | Движение ракетки, прицеливание |
| **Playing** | Запуск мяча | Мяч в DeathZone / все блоки разбиты / Escape | Все основные |
| **Paused** | Escape из Playing | Escape / Resume → Playing | Меню паузы |
| **LevelComplete** | Все блоки разбиты | Авто / клик → AimMode следующего уровня | Просмотр результата |
| **GameOver** | lives == 0 | Restart → AimMode / MainMenu | Выбор действия |
| **Victory** | Пройден последний уровень | MainMenu / Quit | Просмотр финального счёта |

### 5.2 State Transitions Diagram (текстовый)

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

---

## 6. Levels & Progression

### 6.1 Level Structure

- Уровень — прямоугольное поле в плоскости XZ
- **Размер поля:** 12 × 10 ед (X × Z)
- **Сетка блоков:** 11 × 8 ячеек (колонок × рядов) в верхней части поля
- Ракетка расположена у нижней границы (Z ≈ −4.5)
- DeathZone на Z < −5.5

### 6.2 Difficulty Curve

| Уровень | Баз. скорость мяча | Типы блоков | Power-up шанс | Ускорение мяча |
|---------|-------------------|-------------|---------------|----------------|
| 1–2 | 6 | Normal, Bonus | 20% | +0.2/с |
| 3–5 | 7 | Normal, Tough, Bonus | 25% | +0.3/с |
| 6–8 | 8 | Все 5 типов | 30% | +0.35/с |
| 9+ | 9 | Все 5 типов, плотная сетка | 30% | +0.4/с |

### 6.3 Level Data Format

Уровень описывается `ScriptableObject`-ом `LevelData`:

```csharp
[CreateAssetMenu(menuName = "Arkanoid/LevelData")]
public class LevelData : ScriptableObject
{
    public string levelName;                // "Level 01"
    public float initialBallSpeed = 7f;      // стартовая скорость мяча
    public float ballAcceleration = 0.2f;    // ускорение мяча в секунду
    public BrickType[] grid;                 // 2D сетка, сериализована как 1D: grid[y * cols + x]
    public int cols = 11;                    // колонок
    public int rows = 8;                     // рядов
}
```

Где `BrickType` — enum:
```csharp
public enum BrickType
{
    Empty,          // 0 — пустая ячейка
    Normal,         // 1
    Tough,          // 2
    Bonus,          // 3
    Armored,        // 4
    Indestructible  // 5
}
```

---

## 7. Scoring

### 7.1 Point Values

| Тип блока | Очки |
|-----------|------|
| Normal | 100 |
| Tough | 200 |
| Bonus | 150 |
| Armored | 500 |
| Indestructible | 0 |

### 7.2 Combo (Post-MVP)

- Уничтожение нескольких блоков в течение 0.3 сек: множитель ×1, ×2, ×3…

### 7.3 High Score

- Сохраняется через `PlayerPrefs`
- 3 лучших результата на экране Game Over

---

## 8. Camera & View

### 8.1 Camera Position
- **Режим:** Orthographic, Size = 5
- **Позиция:** (0, 10, −0.5) — прямо над центром поля
- **Угол:** поворот на 60° по оси X (смотрит вниз с небольшим наклоном для ощущения глубины)

### 8.2 Field of View
- Камера неподвижна. Всё игровое поле видно полностью.
- Фон: тёмно-серый (#1A1A2E), стены и DeathZone за границами камеры не видны или слабо обозначены

---

## 9. Visual Style

### 9.1 Color Palette

| Элемент | Цвет | HEX |
|---------|------|-----|
| Фон | Тёмно-синий | `#1A1A2E` |
| Стена | Тёмно-серый | `#333344` |
| Ракетка | Белый / Голубой | `#66AAFF` |
| Мяч | Белый (светящийся) | `#FFFFFF` + emission |
| Normal Brick | Синий | `#4488FF` |
| Tough Brick | Оранжевый | `#FF8844` |
| Bonus Brick | Зелёный | `#44FF44` |
| Armored Brick | Фиолетовый | `#AA44FF` |
| Indestructible | Серый металлик | `#888899` |
| Power-up (капсула) | Жёлтый (цвет варьируется по типу) | `#FFCC00` |

### 9.2 Materials & Shapes

- Минималистичный flat-shaded стиль
- Блоки: кубы со скруглёнными краями (через bevel в Blender или ProBuilder / примитив Cube с фаской в материале)
- Ракетка: вытянутый параллелепипед (3×0.3×0.5)
- Мяч: сфера (радиус 0.25)
- Power-up: капсула (цилиндр + 2 полусферы)
- Все материалы используют Standard shader (URP Lit, если проект на URP)

### 9.3 Effects (VFX)

- Разрушение блока: спаун 5–8 мелких частиц цвета блока, разлетающихся в стороны и исчезающих за 0.5 сек
- Отскок мяча: кратковременная вспышка в точке контакта (белый sprite)
- Подбор power-up: кольцо расширяется от ракетки и гаснет
- Потеря жизни: красная вспышка на весь экран на 0.3 сек

---

## 10. Audio (Post-MVP)

### 10.1 Sound Effects
| Событие | Звук |
|---------|------|
| Отскок мяча от стены | Глухой удар |
| Отскок от ракетки | Звонкий «дзынь» |
| Разрушение блока | Хруст / треск |
| Подбор power-up | Восходящий «bling» |
| Потеря жизни | Низкий гул + сигнал тревоги |
| Level Complete | Триумфальная фанфара |
| Game Over | Мрачный нисходящий тон |

### 10.2 Music
- Фоновая музыка: энергичный lo-fi или чиптюн, зацикленный
- Интенсивность растёт с уменьшением количества блоков (опционально)

---

## 11. UI / HUD

### 11.1 In-Game HUD

| Элемент | Позиция | Отображение |
|---------|---------|-------------|
| Score | Top-Left | `SCORE: 0000` |
| Lives | Top-Right | Иконки сердечек (♡ ♡ ♡) |
| Level | Top-Center | `LEVEL 3` |
| Pause button | Top-Right corner | Иконка ⏸ (только UI, клавиша Escape) |
| Countdown (респаун) | Center | `3... 2... 1...` |

### 11.2 Menu Screens

| Экран | Содержание |
|-------|-----------|
| **Main Menu** | Заголовок «ARKANOID 3D», кнопки: Start, Quit |
| **Pause** | «PAUSED», кнопки: Resume, Restart, Main Menu |
| **Level Complete** | «LEVEL COMPLETE!», Score за уровень, кнопка: Next Level |
| **Game Over** | «GAME OVER», финальный счёт, High Scores, кнопки: Restart, Main Menu |
| **Victory** | «YOU WIN!», финальный счёт, кнопки: Main Menu, Quit |

### 11.3 Feedback & Juice

- Screen shake при разрушении Armored блока (амплитуда 0.05, 0.1 сек)
- Score pop-up (+100) вылетает из разрушенного блока
- Ракетка меняет цвет при активных power-up'ах

---

## 12. Technical Design (Unity-specific)

### 12.1 Physics Model

```
Кастомная физика (без Unity Physics, кроме SphereCast для детекции).
Движение через Transform.Translate — плавнее, чем прямая запись в position.

Переменные:
    Vector3 velocity;         // направление движения (единичный вектор)
    float ballSpeed;          // скалярная скорость
    float radius = 0.25f;     // радиус мяча

Ball.Update():
    float step = ballSpeed * Time.deltaTime;
    Vector3 direction = velocity.normalized;

    // Саб-степпинг: не даём мячу пролететь сквозь блоки
    int subSteps = Mathf.CeilToInt(step / radius);
    float subStep = step / subSteps;

    for (int i = 0; i < subSteps && !collided; i++)
    {
        // Проверяем столкновение с учётом радиуса мяча
        RaycastHit hit;
        if (Physics.SphereCast(transform.position, radius,
                               direction, out hit, subStep))
        {
            // Отражение
            velocity = Vector3.Reflect(velocity, hit.normal);

            // Двигаем мяч до точки касания
            float distance = hit.distance - radius; // минус радиус,
                                                     // чтобы не войти в геометрию
            if (distance > 0f)
                transform.Translate(direction * distance, Space.World);

            // Выталкиваем от поверхности
            transform.Translate(hit.normal * 0.01f, Space.World);

            // Колбэк столкновения
            OnCollide(hit.collider);
            collided = true;
        }
        else
        {
            transform.Translate(direction * subStep, Space.World);
        }
    }
```

### 12.2 Object Lifecycle

- **Ball:** Instantiate из префаба. Destroy при падении в DeathZone.
- **Brick:** Instantiate через `LevelManager` при загрузке уровня. Destroy при `health <= 0`.
- **PowerUp:** Instantiate из пула (Object Pool, макс. 10 одновременных). Destroy при касании ракетки или DeathZone.
- **Paddle:** Одна на сцену, не уничтожается между уровнями.

### 12.3 Scene Structure

```
GameScene
├── Main Camera
├── Directional Light
├── Background (Quad / Plane)
├── Walls (4 × Wall.cs — Left, Right, Top)
├── DeathZone (Trigger collider, DeathZone.cs)
├── Paddle (PaddleController.cs)
├── Bricks (динамически спаунятся)
├── ActiveBalls (динамически)
├── ActivePowerUps (динамически)
├── HUD Canvas (Screen Space - Overlay)
└── GameManager (CompositionRoot)
```

### 12.4 Data-Driven Configuration (ScriptableObject)

Игра настраивается через ScriptableObject-ы, что позволяет менять баланс без перекомпиляции:

| Asset Type | Назначение |
|------------|-----------|
| `GameSettings` | Глобальные параметры: макс. жизни, громкость, разрешение |
| `LevelData` | Сетка блоков + параметры уровня |
| `BrickConfig` | Параметры одного типа блока (HP, очки, цвет, материал, шанс дропа) |

### 12.5 Input Handling

Централизованный `InputService` (реализует `IInputService`):

```csharp
public interface IInputService
{
    float GetHorizontal();
    bool IsLaunchPressed();
    bool IsPausePressed();
}

public class InputService : IInputService
{
    public float GetHorizontal() => Input.GetAxis("Horizontal");
    public bool IsLaunchPressed() => Input.GetKeyDown(KeyCode.Space);
    public bool IsPausePressed() => Input.GetKeyDown(KeyCode.Escape);
}
```

- `PaddleController` дёргает `IInputService.GetHorizontal()` в `Update()`
- `GameManager` слушает `IsLaunchPressed()` / `IsPausePressed()` и меняет состояния
- Сервис регистрируется через ServiceLocator в CompositionRoot

---

## 13. Roadmap & Scope

### 13.1 MVP Scope (Task 001)
- [x] ~~Игровое поле, стены, DeathZone (кубы без материалов)~~ (ревертнуто)
- [ ] Paddle + движение через Input.GetAxis("Horizontal")
- [ ] Ball + кастомная физика (velocity + Raycast)
- [ ] 5 типов блоков (Normal, Tough, Bonus, Armored, Indestructible)
- [ ] 1 уровень, захардкоженный в LevelData
- [ ] 3 типа power-up: Expand, MultiBall, ExtraLife
- [ ] HUD: счёт, жизни, уровень
- [ ] Game States: AimMode, Playing, GameOver, LevelComplete
- [ ] Main Menu + Game Over экраны

### 13.2 Post-MVP
- [ ] Несколько уровней (3+)
- [ ] Все 6 типов power-up (Laser, Sticky Ball, Speed Down)
- [ ] Object Pool для мячей и power-up'ов
- [ ] VFX (частицы, screen shake)
- [ ] Аудио
- [ ] High Score (PlayerPrefs)
- [ ] Мышь и геймпад

### 13.3 Cut / Icebox
- Локальный мультиплеер (2 ракетки)
- Редактор уровней (in-game)
- Скины и кастомизация
- Мобильная версия
