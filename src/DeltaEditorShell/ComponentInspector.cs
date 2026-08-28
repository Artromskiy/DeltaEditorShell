using Delta.XAML;

namespace DeltaEditorShell;

/// <summary>V0.1 inspector placeholder; live ECS editing is intentionally not part of the windowed slice.</summary>
public sealed class ComponentInspector : UiContentControl
{
    public ComponentInspector()
    {
        Background = new UiColor(61, 74, 92);
        Padding = new UiThickness(10, 10, 10, 10);
        Fill = true;
        var content = new UiStackPanel { Orientation = UiOrientation.Vertical };
        content.Add(new UiTextBlock
        {
            Text = "Inspector",
            FontKey = "default",
            FontSize = 16,
            Foreground = new UiColor(230, 236, 244),
        });
        content.Add(new UiTextBlock
        {
            Text = "Live component editing is outside V0.1.",
            FontKey = "default",
            FontSize = 12,
            Foreground = new UiColor(155, 166, 182),
        });
        SetContent(content);
    }
}
