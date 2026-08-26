# DeltaEditorShell TODO

- [x] Keep this repository limited to editor controls/views and its explicit
  XAML registry; the DeltaEditor-owned adapter supplies schema and values.
- [x] Add this library to `DeltaEditor.App` and register the shell through
  the app composition root, not through a second UiHost shell.
- [x] Connect validated edits, diagnostics, focus cleanup, and source replacement
  through the migration-only `IUiPropertySource` adapter. Selection and
  script/component lifetime remain in DeltaEditor.
- [x] Keep DeltaXAML independent of this editor-owned repository.

Contract order is in
[../HIGH_PRIORITY_TODO.md](../HIGH_PRIORITY_TODO.md); shared acceptance is in
[../EDITOR_UI_TODO.md](../EDITOR_UI_TODO.md).
