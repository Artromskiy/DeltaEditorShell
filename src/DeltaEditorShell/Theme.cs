using DeltaXAML.Abstractions;
using DeltaXAML.Core;

namespace DeltaEditorShell;

public static class DeltaEditorShellTheme
{
    public static UiTheme Default { get; } = CreateDefault();

    private static UiColor Color(UiResourceStore resources, string key, UiColor fallback)
        => resources.TryGet(key, out var value) && value is UiColor color ? color : fallback;

    private static UiTheme CreateDefault()
    {
        var resources = new UiResourceStore();
        resources.Set("Color.Window", new UiColor(31, 41, 51));
        resources.Set("Color.Toolbar", new UiColor(38, 53, 74));
        resources.Set("Color.Sidebar", new UiColor(52, 73, 94));
        resources.Set("Color.Inspector", new UiColor(61, 74, 92));
        resources.Set("Color.Status", new UiColor(32, 42, 54));
        resources.Set("Color.Text", new UiColor(230, 236, 244));
        resources.Set("Color.TextMuted", new UiColor(155, 166, 182));
        resources.Set("Color.Accent", new UiColor(76, 111, 164));
        resources.Set("Spacing.Page", new UiThickness(12, 12, 12, 12));
        resources.Set("Spacing.Row", new UiThickness(8, 6, 8, 6));
        resources.Set("Font.Body", "DeltaBody");
        resources.Set("Font.Mono", "DeltaMono");

        var styles = new List<IUiStyle>
        {
            new UiStyle("ShellRoot", "ComponentInspector", element =>
            {
                element.Background = Color(resources, "Color.Window", default);
                element.AutomationName = "Component Inspector";
                element.AutomationRole = UiAutomationRole.Window;
            }),
            new UiStyle("ShellRoot", "EditorShell", element =>
            {
                element.Background = Color(resources, "Color.Window", default);
                element.AutomationName = "Editor Shell";
                element.AutomationRole = UiAutomationRole.Window;
            }),
            new UiStyle("Title", "TextBlock", element =>
            {
                if (element is TextBlock text)
                {
                    text.Foreground = Color(resources, "Color.Text", default);
                    text.FontSize = 18;
                }
            }),
            new UiStyle("Muted", "TextBlock", element =>
            {
                if (element is TextBlock text)
                {
                    text.Foreground = Color(resources, "Color.TextMuted", default);
                    text.FontSize = 12;
                }
            }),
            new UiStyle("Toolbar", "Border", element => element.Background = Color(resources, "Color.Toolbar", default)),
            new UiStyle("Sidebar", "Border", element => element.Background = Color(resources, "Color.Sidebar", default)),
            new UiStyle("Inspector", "Border", element => element.Background = Color(resources, "Color.Inspector", default)),
            new UiStyle("Status", "Border", element => element.Background = Color(resources, "Color.Status", default)),
            new UiStyle("TextEditor", "TextBox", element =>
            {
                if (element is TextBox text)
                {
                    text.Background = new UiColor(19, 24, 32);
                    text.Foreground = Color(resources, "Color.Text", default);
                }
            }),
            new UiStyle("NumericEditor", "NumericEditor", element =>
            {
                if (element is NumericEditor text)
                {
                    text.Background = new UiColor(19, 24, 32);
                    text.Foreground = Color(resources, "Color.Text", default);
                }
            }),
            new UiStyle("Button", "Button", element =>
            {
                element.Background = Color(resources, "Color.Accent", default);
                element.AutomationRole = UiAutomationRole.Button;
            }),
        };

        var theme = new UiTheme(resources, styles);
        theme.RegisterTemplate("ButtonChrome", new UiTemplate(owner =>
        {
            var border = new Border { Padding = new UiThickness(8, 4, 8, 4), Background = new UiColor(76, 111, 164) };
            var label = new TextBlock { FontSize = 14, Foreground = Color(resources, "Color.Text", default) };
            border.Add(label);
            return border;
        }));
        theme.RegisterTemplate("EditorField", new UiTemplate(owner =>
        {
            var row = new Border { Padding = new UiThickness(8, 4, 8, 4) };
            row.Add(new TextBlock { FontSize = 14 });
            return row;
        }));
        return theme;
    }
}
