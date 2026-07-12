# Initial Project Cleanup

## Removed Files

- `Assets/TutorialInfo/` — tutorial scripts, icons, layout from URP template
- `Assets/Readme.asset` — template readme asset
- `Assets/Scenes/SampleScene.unity` — default sample scene
- `Assets/InputSystem_Actions.inputactions` — default input actions (Input System removed)

## Removed Packages

- `com.unity.inputsystem` — not needed for the project

## Added Packages

- `com.coplaydev.unity-mcp` — MCP for Unity (git URL)

## Kept Intentionally

- `Assets/Settings/` — URP render pipeline settings
- `Assets/KvantWorkshop/` — project game-specific folder
- `Doc/` — memory bank and project documentation
- `Packages/`, `ProjectSettings/` — core Unity configuration

## DI Framework

- Not yet selected; `Doc/Dependency-injection/README.md` marked as TBD.

## Validation

- Unity package manifest updated.
- Package restore and compilation pending — open Unity to complete setup.
