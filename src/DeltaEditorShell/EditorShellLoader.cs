using Delta.XAML;

namespace DeltaEditorShell;

public static class EditorShellLoader
{
    public static XamlTypeCatalog CreateRegistry()
    {
        var registry = new XamlTypeCatalog();
        registry.Register(new XamlQualifiedName(string.Empty, "EditorShell"), static () => new EditorShell());
        registry.Register(new XamlQualifiedName(string.Empty, "ComponentInspector"), static () => new ComponentInspector());
        return registry;
    }

    public static XamlLoadResult LoadFrame(string source)
    {
        ArgumentNullException.ThrowIfNull(source);
        var resources = new UiResourceCatalog();
        var context = new XamlLoadContext(CreateRegistry(), resources);
        var result = new XamlLoader().Load(source, in context);
        if (result.Root is not null)
        {
            DeltaEditorShellTheme.Apply(result.Root);
        }

        return result;
    }
}
