# DeltaEditorShell

Editor-owned composition for the DeltaXAML retained UI: `EditorShell`,
`ComponentInspector`, inspector rows, shell theme data, and the XAML loader
registry that binds editor element names to their factories.

Ownership: this repository is the responsibility of Энджи. DeltaEditorShell
is a consumer of DeltaXAML and contains no ECS, DeltaEngine, SDL, Vulkan,
reflection, or renderer implementation dependency.
`Delta.Editor.UiHost` adapts its draw output to Engine/Render and
`Delta.Editor.App` is the only composition root; neither should implement a
second shell or inspector.

```text
editor schema/value adapter -> IUiPropertySource
  -> ComponentInspector / EditorShell
  -> DeltaXAML UiFrame and IUiDrawList
  -> application-owned engine/render adapter
```

`IUiPropertySource`, `UiPropertySchema`, and `UiSchemaValue` are neutral
contracts from DeltaXAML.Abstractions. The editor supplies an implementation;
the shell does not know how the values were discovered or stored.

The shell-specific XAML types are registered explicitly through
`EditorShellLoader.CreateRegistry()`. DeltaXAML's default loader remains
usable without this repository.

## Commands

```bash
dotnet restore DeltaEditorShell.slnx
dotnet build DeltaEditorShell.slnx -c Release --no-restore \
  --disable-build-servers -m:1 /p:UseSharedCompilation=false -v:minimal
dotnet run --project tests/DeltaEditorShell.Tests/DeltaEditorShell.Tests.csproj \
  -c Release --no-build
```

No full BenchmarkDotNet suite is required for this repository.

## Boundaries

The shell emits the same renderer-neutral `IUiDrawList` as DeltaXAML. Text
shaping, glyph rasterization, atlas ownership, clipping submission, and GPU
resource lifetime remain downstream responsibilities.
