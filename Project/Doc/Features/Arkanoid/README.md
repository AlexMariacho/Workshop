# Arkanoid 3D

## Concept
3D-арканоид с камерой сверху. Игрок управляет платформой (paddle), отбивает мяч и разбивает блоки.

## Core Mechanics

### Paddle (Ракетка)
- Движение по оси X (в плоскости XZ)
- Управление: клавиши A/D или стрелки (мышь — опционально)
- Мяч прилипает к ракетке до запуска (Space)

### Ball (Мяч)
- Кастомная физика: `velocity` + ручная проверка коллизий
- Отскок: отражение velocity относительно нормали поверхности
- Ускорение: `ballSpeed += speedIncrement * Time.deltaTime`
- Падение в DeathZone = потеря жизни

### Bricks (Блоки)
- Размещаются на сетке (grid) с отступами
- Конфигурируются через `BrickConfig` (очки, прочность, цвет)
- Разрушаются когда `health <= 0`
- При разрушении: particle effect, звук, возможный дроп power-up

### Power-ups
- `ExpandPaddle` — увеличение ракетки
- `MultiBall` — разделение мяча на 3
- `SpeedUp` / `SlowDown` — изменение скорости мяча
- `ExtraLife` — дополнительная жизнь

## Controls
| Action | Key |
|--------|-----|
| Move Left | A / Left Arrow |
| Move Right | D / Right Arrow |
| Launch Ball | Space |
| Pause | Escape |

## Scoring
- Обычный блок: 100 очков
- Прочный блок: 200 очков
- Бонусные блоки: 500 очков

## Levels
- Каждый уровень — `LevelData` ScriptableObject с 2D-массивом типов блоков
- Прогрессия: скорость мяча растёт, блоков больше
