# DeltaEditorShell agent guide

Scope: the editor-owned shell and property inspector composition built on top
of DeltaXAML controls and neutral property-source contracts.

The ownership of this repository belongs to Энджи (DeltaEngine/DeltaEditor).
DeltaEditorShell may depend on DeltaXAML, but DeltaXAML must not depend on
this repository, DeltaEngine, DeltaECS, SDL, Vulkan, or editor storage.

Keep component discovery, ECS handles, reflection objects, scripting types,
and engine scheduling outside this repository. Adapt them to
`IUiPropertySource` at the application boundary.

- [README.md](README.md) describes stable ownership and integration.
- [TODO.md](TODO.md) contains selected shell work.
- [WORKFLOW.md](WORKFLOW.md) contains bounded checks.
- The shared editor milestone is [../EDITOR_UI_TODO.md](../EDITOR_UI_TODO.md).
- Cross-project ownership is indexed in [../CONTRACTS.md](../CONTRACTS.md);
  the shell/UiHost/App milestone is in [../EDITOR_UI_TODO.md](../EDITOR_UI_TODO.md).
