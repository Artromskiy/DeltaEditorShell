# DeltaEditorShell internal notes

This file is explicitly internal.

The shell owns retained controls and source event subscription. Inspector row
identity is reconciled by stable component/field keys; removed rows release
focus and capture. Rejected edits restore the prior display value and publish
the diagnostic through the neutral source boundary.

The current `DeltaXAML.Abstractions` retained-tree bridge, its
`IUiPropertySource`, `EditorShell.PropertySource` forwarding, and the
`EditorShellLoader` registry are migration-only implementation details owned by
DeltaEditorShell. DeltaEditor is the composition root and may adapt
ECS/tooling data before assigning the source; this repository must not acquire
that dependency or create another registry.

Remove this bridge when the producer-side canonical Delta XAML shell loading,
retained-tree and property-source contracts are available and DeltaEditor no
longer references the old abstractions. Do not expose these legacy types as
user API or create a replacement XAML contract in this repository.
