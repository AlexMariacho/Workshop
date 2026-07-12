# Arkanoid MVP — Implementation Guide

Этот файл задаёт общие числа и проверяемый результат для всех четырёх задач. Не заменять их «примерными» значениями без причины, найденной на playtest.

## 1. Техническая база

- Unity `6000.3.5f2`, URP.
- Все новые игровые файлы: `Assets/KvantWorkshop/`.
- Единственная игровая сцена: `Assets/KvantWorkshop/Scenes/Game.unity`.
- Единственная сборочная сцена: `Game.unity`; удалить `SampleScene` из Build Settings.
- Геймплей лежит в плоскости `XY`, центр поля `(0, 0, 0)`.
- Использовать встроенную 3D Physics: `Rigidbody`, `Collider`, `PhysicsMaterial`.
- Не смешивать 2D и 3D physics.
- Для UI использовать uGUI. Если TextMeshPro уже готов и не вызывает import dialog — можно TMP; иначе обычный `UnityEngine.UI.Text`.
- Scene/prefab/asset wiring выполнять в Unity Editor или через Unity MCP. Не редактировать `.unity`, `.prefab`, `.asset` YAML вручную.

## 2. Поле и камера

Логические границы поля:

- X: `-4.5 .. 4.5`;
- Y: `-8 .. 8`;
- ракетка: около `Y = -6.6`;
- DeathZone: центр около `Y = -8.35`;
- блоки: примерно `Y = 1.5 .. 6.4`;
- стены находятся у левой, правой и верхней границ и имеют видимую толщину.

Камера:

- `Orthographic = true`;
- позиция `(0, 0, -10)`, rotation `(0, 0, 0)`;
- смотрит вдоль `+Z` на плоскость `XY`;
- целевой дизайн `9 × 16` world units;
- `CameraFitter` на старте и при изменении размера окна вычисляет:

```csharp
orthographicSize = Mathf.Max(designHeight * 0.5f,
                             designWidth / (2f * camera.aspect)) + padding;
```

`padding` — небольшой запас `0.25–0.4`. Камера никогда не обрезает стены, ракетку, DeathZone или верхний ряд блоков.

Player Settings для mobile: portrait, autorotation отключён. В Editor/Standalone при landscape поле остаётся полностью видимым; свободное место заполняется фоном.

Обязательные проверки Game View: `1080×1920`, `720×1280`, `1080×2340`, `1920×1080`.

## 3. Рекомендуемая иерархия сцены

```text
Game
├── Systems
│   ├── GameController
│   ├── LevelController
│   └── InputController
├── World
│   ├── Background
│   ├── Walls
│   ├── Paddle
│   ├── BallSpawn
│   ├── Bricks
│   ├── Effects
│   └── DeathZone
├── Main Camera
├── Directional Light
├── Canvas
│   ├── SafeArea
│   │   ├── HUD
│   │   ├── StartPanel
│   │   ├── PausePanel
│   │   ├── LevelCompletePanel
│   │   ├── GameOverPanel
│   │   └── VictoryPanel
│   └── InputBlocker/optional
└── EventSystem
```

`SafeArea` должен применять `Screen.safeArea`. HUD и кнопки не привязывать к абсолютным пикселям краёв экрана.

## 4. Физика мяча

- `Rigidbody.useGravity = false`;
- constraints: freeze position Z, freeze all rotation;
- `CollisionDetectionMode.ContinuousDynamic`;
- interpolation: `Interpolate`;
- PhysicsMaterial: friction `0`, bounciness `1`, combine `Minimum` для friction и `Maximum` для bounce;
- движение и нормализация `linearVelocity` выполняются в `FixedUpdate`;
- после столкновения сохранять модуль текущей скорости;
- после ракетки направление рассчитывается явно по offset точки контакта;
- минимальный модуль вертикальной компоненты направления: `0.25`;
- один и тот же блок не должен получать два урона от одного контакта.

Не реализовывать SphereCast/sub-step физику, если Rigidbody проходит проверки без tunneling.

## 5. Примитивы и стиль

| Объект | Примитив | Примерный scale | Цвет |
| --- | --- | --- | --- |
| Background | Quad | покрывает весь viewport | `#11152F` |
| Paddle | Cube | `2.2 × 0.32 × 0.45` | `#F7FBFF` + cyan accent |
| Ball | Sphere | diameter `0.44` | `#FFFFFF`, emission |
| Normal brick | Cube | `0.9 × 0.42 × 0.35` | cyan/violet/coral/yellow по рядам |
| Tough brick | Cube | то же | более тёмный вариант + светлая вставка |
| Walls | Cube | толщина `0.18–0.25` | `#28305F` |

Материалы — URP Lit/Unlit, не Standard shader. Для «мягкого» вида достаточно небольших bevel-like пропорций, света, теней и аккуратных промежутков; не импортировать модели.

## 6. UI

- Canvas Scaler: `Scale With Screen Size`, reference `1080 × 1920`, match `0.5`.
- HUD: score слева, level по центру, lives справа; всё внутри SafeArea.
- Start panel: название, короткая подсказка `DRAG TO MOVE • TAP TO LAUNCH`, большая кнопка `PLAY`.
- Pause: `RESUME`, `RESTART`.
- Level Complete: `NEXT LEVEL`.
- Game Over: счёт, `TRY AGAIN`.
- Victory: итоговый счёт, `PLAY AGAIN`.
- Полноэкранные панели затемняют фон, но игровое поле остаётся различимо.
- Не добавлять Quit/Main Menu: отдельного главного меню в MVP нет.

## 7. Definition of Done для всей игры

- проект компилируется без ошибок и новых warnings;
- Play Mode стартует с Start panel, а не сразу запускает мяч;
- каждый основной путь работает: start, launch, lose life, pause/resume, level complete, next level, game over, victory, restart;
- три уровня реально проходимы;
- мяч не проходит сквозь стены/блоки и не зависает горизонтально дольше 3 секунд;
- ракетка не выходит за стены и не реагирует на нажатие UI;
- поле целиком видно на четырёх указанных разрешениях;
- UI не попадает под notch/safe area;
- в Console нет `NullReferenceException`, missing reference и повторяющихся physics warnings;
- ни один обязательный Inspector reference не оставлен пустым;
- результат проверен в Play Mode, а не только по компиляции.
