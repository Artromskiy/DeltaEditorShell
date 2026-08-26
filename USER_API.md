# DeltaEditorShell user API

This is the user-facing shell API.

`EditorShell` is the single shell view for toolbar, hierarchy, viewport,
inspector and status regions. `ComponentInspector` displays neutral property
schema/value records and presents validated inspector edits.

The shell is consumed through the explicit registry of the Delta XAML dialect.
Loader and source-binding mechanics are implementation details of the shell
composition boundary.

The shell API contains no ECS identity, storage, Roslyn object, reflection
handle, Engine lifecycle or renderer resource.
