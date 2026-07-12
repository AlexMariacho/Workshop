# Architect Baseline

Purpose:
- Document the project architecture layers, main constraints, dependency rules, and module boundaries.
- Provide a reference for developers and AI agents before making architectural changes.

Rules:
- All game-specific code resides under Assets/Workshop/.
- Core gameplay logic (Assets/Workshop/Scripts/Core/) must not depend on UI.
- Infrastructure (Assets/Workshop/Scripts/Infrastracture/) contains wiring, composition root, and integrations.
- UI (Assets/Workshop/Scripts/Ui/) receives dependencies via DI or explicit initialization.
- Localization (Assets/Workshop/Scripts/Localization/) stores adapters and keys, not business logic.

Update policy:
- Update this document when project behavior, architecture, dependencies, or workflow changes.
