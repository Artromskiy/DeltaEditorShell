# DeltaEditorShell TODO

- [ ] Keep this repository limited to editor controls/views and its explicit
  XAML registry; the DeltaEditor-owned adapter supplies schema and values.
- [ ] Add this library to `Delta.Editor.App` and register the shell through
  the app composition root, not through a second UiHost shell.
- [ ] Connect selection, validated edits, diagnostics, focus cleanup, and
  script/component lifetime to the neutral `IUiPropertySource` boundary.
- [ ] Keep DeltaXAML independent of this editor-owned repository.

Contract order is in
[../HIGH_PRIORITY_TODO.md](../HIGH_PRIORITY_TODO.md); shared acceptance is in
[../EDITOR_UI_TODO.md](../EDITOR_UI_TODO.md).
