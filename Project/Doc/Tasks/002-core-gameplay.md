# Task 002: Проходимый core gameplay

## Результат

После задачи игру можно пройти от запуска мяча до победы на третьем уровне или проиграть, потеряв три жизни. Временный минимальный debug UI допустим только для score/lives/level; финальный UI будет в Task 003.

## Scope

### 1. Мяч

- [ ] Создать `Ball.prefab` со Sphere, Rigidbody, Collider, PhysicsMaterial и TrailRenderer.
- [ ] Реализовать `BallController` по правилам физики из guide: attach к ракетке, launch, стабильная скорость, ContinuousDynamic, freeze Z/rotation.
- [ ] Тап/клик вне UI или Space запускает только прикреплённый мяч.
- [ ] Отскок от ракетки зависит от offset и всегда направляет мяч вверх.
- [ ] После стен/блоков скорость сохраняется; слишком горизонтальное направление корректируется.
- [ ] DeathZone сообщает о потере мяча ровно один раз.

### 2. Блоки и уровни

- [ ] Создать `Brick.prefab` и `Brick` с двумя вариантами: Normal (1 HP, 100) и Tough (2 HP, 250).
- [ ] Tough после первого удара визуально меняется; очки начисляются только при уничтожении.
- [ ] Создать простой `LevelData` ScriptableObject: размеры сетки и 1D cells (`Empty`, `Normal`, `Tough`).
- [ ] Создать ровно три assets `Level01`, `Level02`, `Level03` по GDD.
- [ ] `LevelController` очищает старые блоки, строит сетку с ровными gap и сообщает, когда уничтожен последний блок.

### 3. GameController

- [ ] Единственный `GameController` хранит state, level index, score и lives.
- [ ] Реализовать состояния `Start`, `Ready`, `Playing`, `Paused`, `LevelComplete`, `GameOver`, `Victory` и валидные переходы.
- [ ] Пока финального UI нет, `Enter`/`Space` из `Start` запускает сессию; Task 003 привяжет ту же команду к кнопке `PLAY`.
- [ ] На старте сессии: level 1, score 0, lives 3, мяч на ракетке.
- [ ] Потеря мяча: lives уменьшается один раз; при lives > 0 новый мяч в `Ready`, иначе `GameOver`.
- [ ] Последний блок: `LevelComplete`; после level 3 — `Victory`.
- [ ] Restart полностью очищает runtime objects и создаёт чистую новую сессию без дублирующихся подписок.
- [ ] Pause останавливает gameplay и корректно восстанавливает `Time.timeScale` при restart/выходе из Play Mode.

### 4. Минимальная обратная связь

- [ ] Каждый удар даёт короткий flash/punch без создания нового материала каждый кадр.
- [ ] Уничтожение блока создаёт простой particle burst и затем корректно уничтожает effect object.
- [ ] Счёт, жизни и номер уровня доступны событиями для будущего UI.

## Не делать

Power-up, multiball, pooling, combo, high score, audio, отдельные сцены, постоянные UI panels.

## Acceptance checks

- [ ] Последовательно пройти все три уровня и получить `Victory`.
- [ ] Трижды отправить мяч в DeathZone и получить `GameOver`.
- [ ] Проверить pause/resume и restart из `Playing`, `Paused`, `GameOver`, `Victory`.
- [ ] Мяч не проходит через блоки/стены и не остаётся почти горизонтальным более 3 секунд.
- [ ] Повторный restart не создаёт второй мяч, второй уровень или двойное начисление очков.
- [ ] Нет compile/Console errors и пустых Inspector references.
