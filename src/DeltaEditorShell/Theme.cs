using Delta.XAML;

namespace DeltaEditorShell;

public static class DeltaEditorShellTheme
{
    public static void Apply(UiElement root)
    {
        ArgumentNullException.ThrowIfNull(root);
        root.Background = new UiColor(31, 41, 51);
    }
}
