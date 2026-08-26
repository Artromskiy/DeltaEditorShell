# DeltaEditorShell user API

This is the user-facing shell API.

`EditorShell` is the single composition root for toolbar, hierarchy, viewport,
inspector and status regions. `ComponentInspector` displays neutral property
schema/value records and sends validated edits through `IUiPropertySource`.

`EditorShellLoader.CreateRegistry()` returns the explicit registry required to
load shell elements from the Delta XAML dialect. `EditorShell.PropertySource`
forwards the current neutral source to its single inspector instance and
handles source replacement.

The shell API contains no ECS identity, storage, Roslyn object, reflection
handle, Engine lifecycle or renderer resource.
