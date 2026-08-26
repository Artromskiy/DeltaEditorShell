# DeltaEditorShell internal notes

This file is explicitly internal.

The shell owns retained controls and source event subscription. Inspector row
identity is reconciled by stable component/field keys; removed rows release
focus and capture. Rejected edits restore the prior display value and publish
the diagnostic through the neutral source boundary.

`EditorShellLoader` is the only shell element registry. DeltaEditor is the
composition root and may adapt ECS/tooling data before assigning the source;
this repository must not acquire that dependency or create another registry.
