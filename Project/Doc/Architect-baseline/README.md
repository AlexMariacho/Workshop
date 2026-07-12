# Architect Baseline

## Project boundaries

- Все игровые assets и код находятся под `Assets/KvantWorkshop/`.
- `Scripts/Core/` содержит gameplay-компоненты и данные.
- `Scripts/Infrastracture/` содержит composition, input, camera fitting и интеграцию с Unity.
- `Scripts/Ui/` содержит только UI и safe-area поведение; UI не реализует игровые правила.
- Не создавать новый архитектурный слой без необходимости из текущей задачи.

## Arkanoid MVP

- Следовать `Doc/ADR/ADR-001-arkanoid-architecture.md`.
- Использовать явные serialized references; DI framework и ServiceLocator запрещены в текущем MVP.
- Одна сцена, один источник состояния игры (`GameController`).
- Компоненты не ищут зависимости каждый кадр; ссылки кэшируются.
- События отписываются симметрично подпискам.
- Editor-код хранится только в папках `Editor`.

Обновлять этот файл только при изменении долговременных архитектурных правил.
