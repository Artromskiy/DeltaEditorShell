using Delta.XAML;

namespace DeltaEditorShell;

/// <summary>Concrete V0.1 editor shell. ECS and inspector data are attached by a later slice.</summary>
public sealed class EditorShell : UiContentControl
{
    private readonly UiTextBlock _status;
    private readonly ComponentInspector _inspector;

    public EditorShell()
    {
        StyleKey = "ShellRoot";
        Background = new UiColor(31, 41, 51);

        var root = new UiStackPanel { Orientation = UiOrientation.Vertical };
        root.Add(CreateToolbar());
        root.Add(CreateBody(out _inspector));
        _status = new UiTextBlock { Text = "Ready", FontKey = "default", FontSize = 12, Foreground = new UiColor(155, 166, 182) };
        root.Add(_status);
        SetContent(root);
    }

    public ComponentInspector Inspector => _inspector;

    public string StatusText
    {
        get => _status.Text;
        set => _status.Text = value;
    }

    private static UiBorder CreateToolbar()
    {
        var toolbar = new UiBorder { Background = new UiColor(38, 53, 74), Padding = new UiThickness(12, 8, 12, 8) };
        var content = new UiStackPanel { Orientation = UiOrientation.Horizontal };
        content.Add(Text("Delta Editor", 18, new UiColor(230, 236, 244)));
        content.Add(Text("shell", 12, new UiColor(155, 166, 182)));
        content.Add(CreateButton("Save"));
        content.Add(CreateButton("Run"));
        toolbar.SetChild(content);
        return toolbar;
    }

    private static UiStackPanel CreateBody(out ComponentInspector inspector)
    {
        var body = new UiStackPanel { Orientation = UiOrientation.Horizontal, Fill = true };
        body.Add(CreatePanel("Hierarchy", "Scene graph is outside V0.1.", new UiColor(52, 73, 94)));
        body.Add(CreatePanel("Viewport", "RendererGraph preview", new UiColor(31, 41, 51)));
        inspector = new ComponentInspector();
        body.Add(inspector);
        return body;
    }

    private static UiBorder CreatePanel(string title, string message, UiColor background)
    {
        var panel = new UiBorder { Background = background, Padding = new UiThickness(10, 10, 10, 10), Fill = true };
        var content = new UiStackPanel { Orientation = UiOrientation.Vertical };
        content.Add(Text(title, 16, new UiColor(230, 236, 244)));
        content.Add(Text(message, 12, new UiColor(155, 166, 182)));
        panel.SetChild(content);
        return panel;
    }

    private static UiButton CreateButton(string text)
    {
        var button = new UiButton { Background = new UiColor(76, 111, 164), Padding = new UiThickness(8, 4, 8, 4) };
        button.SetContent(Text(text, 12, new UiColor(230, 236, 244)));
        return button;
    }

    private static UiTextBlock Text(string value, float size, UiColor color)
        => new() { Text = value, FontKey = "default", FontSize = size, Foreground = color };
}
