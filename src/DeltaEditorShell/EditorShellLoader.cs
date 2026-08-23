using DeltaXAML.Abstractions;
using DeltaXAML.Core;

namespace DeltaEditorShell;

public static class EditorShellLoader
{
    public static XamlTypeRegistry CreateRegistry()
    {
        var registry = new XamlTypeRegistry();
        registry.Register("ComponentInspector", static () => new ComponentInspector());
        registry.Register("EditorShell", static () => new EditorShell());
        return registry;
    }

    public static XamlFrameLoadResult LoadFrame(string source)
    {
        var result = XamlLoader.LoadFrame(source, CreateRegistry());
        if (result.Frame is not null)
        {
            DeltaEditorShellTheme.Default.Apply(result.Frame.Root);
        }

        return result;
    }
}
