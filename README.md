# DeltaEditorShell

Editor controls, inspector views, theme data and the explicit XAML registry.

- [USER_API.md](USER_API.md) - shell controls and neutral inspector data API.
- [INTERNAL.md](INTERNAL.md) - retained-tree and source-binding notes.
- [WORKFLOW.md](WORKFLOW.md) - bounded Release harness and formatting commands.
- [TODO.md](TODO.md) - selected shell work.

The shell depends on DeltaXAML controls and receives neutral inspector data
from DeltaEditor. Engine, ECS, Roslyn, SDL, Vulkan and renderer ownership stay
outside this repository.
