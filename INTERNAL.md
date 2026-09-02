# DeltaEditorShell internal notes

This file is explicitly internal.

The shell owns retained controls and source event subscription. Inspector row
identity is reconciled by stable component/field keys; removed rows release
focus and capture. Rejected edits restore the prior display value and publish
the diagnostic through the neutral source boundary.

The shell exposes only its concrete controls/views and explicit XAML registry.
It has no ECS, reflection, `IUiDrawList` or legacy `IUiPropertySource` bridge.
DeltaEditor remains the composition root and may adapt ECS/tooling data through
the canonical neutral UI contract; this repository must not acquire that
dependency or create another registry.

Historical `DeltaXAML.Abstractions` bridge code was removed after its consumers
left the active path. Do not reintroduce those legacy types as user API or add a
replacement XAML contract in this repository.
