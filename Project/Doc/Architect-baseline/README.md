# Architect Baseline

Purpose:
- Document the architectural layers, boundaries, and constraints of the project.
- Define dependency rules between modules.
- Record the composition root strategy and module isolation approach.

Rules:
- Game-specific code lives under `Assets/KvantWorkshop/`.
- Scripts in `Core` must not reference Unity UI or platform-specific APIs directly.
- `Infrastracture` wires dependencies and bootstraps the project; gameplay logic belongs in `Core`.
- `Ui` depends on `Core` via abstractions; never directly instantiate services.

Update policy:
- Update this document when project behavior, architecture, dependencies, or workflow changes.
