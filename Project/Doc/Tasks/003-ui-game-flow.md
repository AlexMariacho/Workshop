# Task 003: Законченный game flow и UI

## Результат

После задачи игрок видит полноценную игру, а не сцену для разработчика: понятный старт, HUD, паузу, переходы уровней, поражение и победу. UI корректен в portrait, safe area и landscape fallback.

## Scope

### 1. Адаптивная UI-основа

- [ ] Один Canvas, `Scale With Screen Size`, reference `1080×1920`, match `0.5`.
- [ ] Реализовать `SafeAreaPanel`, обновляющий anchors при изменении `Screen.safeArea` или размера окна.
- [ ] Все основные панели растянуты на viewport; интерактивный контент находится внутри SafeArea.
- [ ] Использовать единую палитру, размеры кнопок, шрифт и полупрозрачный overlay.

### 2. HUD

- [ ] Верхняя строка: `SCORE` слева, `LEVEL 1/3` по центру, три понятных индикатора жизни справа.
- [ ] HUD получает данные через события `GameController`, не опрашивает их в `Update`.
- [ ] Изменение score/lives даёт короткий scale/color feedback.
- [ ] Добавить небольшую pause button с достаточной touch-area.

### 3. Панели состояний

- [ ] `StartPanel`: `ARKANOID`, подсказка `DRAG TO MOVE • TAP TO LAUNCH`, `PLAY`.
- [ ] В `Ready` показать короткую подсказку `TAP TO LAUNCH`, которая исчезает после запуска.
- [ ] `PausePanel`: `PAUSED`, `RESUME`, `RESTART`.
- [ ] `LevelCompletePanel`: номер завершённого уровня, текущий score, `NEXT LEVEL`.
- [ ] `GameOverPanel`: `GAME OVER`, итоговый score, `TRY AGAIN`.
- [ ] `VictoryPanel`: `YOU WIN!`, итоговый score, `PLAY AGAIN`.
- [ ] `ScreenController` на каждую смену state сначала скрывает все modal panels, затем показывает ровно одну нужную.
- [ ] Кнопки вызывают публичные команды `GameController`; игровая логика не находится в UI.

### 4. Переходы

- [ ] Появление панелей: простая fade + scale анимация продолжительностью 0.15–0.25 сек, работающая при pause через unscaled time.
- [ ] Перед `LevelComplete` и `GameOver` дать 0.25–0.4 сек увидеть результат последнего события.
- [ ] Во время modal panel игровой input заблокирован.

## Не делать

MainMenu scene, Settings, Authors, Quit, high score, localization, сложный animation framework.

## Acceptance checks

- [ ] Пройти полный маршрут Start → Ready → Playing → LevelComplete → Next Level → Victory → Play Again.
- [ ] Пройти маршрут Playing → Paused → Resume и Playing → GameOver → Try Again.
- [ ] В любой момент показана не более чем одна modal panel; HUD не перекрывает кнопки.
- [ ] Проверить четыре разрешения из guide и симуляцию safe area/notch.
- [ ] Нажатие каждой кнопки срабатывает один раз и не двигает ракетку.
- [ ] Нет переполнения/обрезания текста и Console errors.
