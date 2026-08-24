using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Runtime.InteropServices;
using DeltaEditorShell;
using DeltaXAML.Abstractions;
using DeltaXAML.Core;

static class Assert
{
    public static void True(bool value, string message)
    {
        if (!value)
        {
            throw new InvalidOperationException(message);
        }
    }

    public static void Equal<T>(T expected, T actual, string message)
    {
        if (!EqualityComparer<T>.Default.Equals(expected, actual))
        {
            throw new InvalidOperationException($"{message}: {expected} != {actual}");
        }
    }
}

sealed class PropertySource : IUiPropertySource
{
    private readonly List<UiSchemaValue> _values = [];
    private uint _version;
    public bool RaiseChanged { get; set; } = true;

    public PropertySource()
    {
        Add("Transform", "Name", "Name", "Core", UiEditorKind.Text);
        Add("Transform", "PositionX", "Position X", 1f, UiEditorKind.Numeric);
        Add("Transform", "Speed", "Speed", 2f, UiEditorKind.Numeric);
    }

    public int Count => _values.Count;
    public event EventHandler<UiPropertySourceChangeEventArgs>? Changed;
    public UiSchemaValue GetValue(int index) => _values[index];

    public bool TrySet(int index, object? value, [NotNullWhen(false)] out string? diagnostic)
    {
        diagnostic = null;
        if (index < 0 || index >= _values.Count)
        {
            diagnostic = "Property index is outside the source.";
            return false;
        }

        var current = _values[index];
        if (current.Schema.EditorKind == UiEditorKind.Numeric &&
            !float.TryParse(Convert.ToString(value, CultureInfo.InvariantCulture), NumberStyles.Float, CultureInfo.InvariantCulture, out _))
        {
            diagnostic = "Value is not a valid number.";
            return false;
        }

        _values[index] = current with { Value = value, Source = UiValueSource.Handle, Version = ++_version };
        if (RaiseChanged)
        {
            Changed?.Invoke(this, new UiPropertySourceChangeEventArgs(new(UiPropertySourceChangeKind.Change, index)));
        }
        return true;
    }

    public void Add(string component, string field, string label, object? value, UiEditorKind editorKind)
    {
        var valueType = value?.GetType().FullName ?? "System.String";
        var schema = new UiPropertySchema(component, field, label, valueType, editorKind);
        _values.Add(new UiSchemaValue(schema, value, UiValueSource.Binding, ++_version));
    }

    public void NotifyReset() => Changed?.Invoke(this, new UiPropertySourceChangeEventArgs(new(UiPropertySourceChangeKind.Reset, 0, _values.Count)));

    public void Replace(params (string Component, string Field, string Label, object? Value, UiEditorKind Kind)[] values)
    {
        _values.Clear();
        foreach (var value in values)
        {
            Add(value.Component, value.Field, value.Label, value.Value, value.Kind);
        }

        NotifyReset();
    }

    public void RemoveAt(int index)
    {
        _values.RemoveAt(index);
        Changed?.Invoke(this, new UiPropertySourceChangeEventArgs(new(UiPropertySourceChangeKind.Remove, index)));
    }
}

internal static class Program
{
    public static void Main()
    {
        LoadAndLayoutShell();
        PropertySourceRowsReuse();
        ShellOwnsSingleInspectorAndForwardsEdits();
        DrawStorageStability();
    }

    private static void LoadAndLayoutShell()
    {
        var shellPath = Path.Combine(AppContext.BaseDirectory, "EditorShell.xaml");
        var result = EditorShellLoader.LoadFrame(File.ReadAllText(shellPath));
        Assert.True(result.Success, string.Join(Environment.NewLine, result.Diagnostics.Select(static item => item.Message)));
        if (result.Frame is not { } frame)
        {
            throw new InvalidOperationException("EditorShell did not produce a frame.");
        }

        Assert.True(frame.Root is EditorShell, "registered shell root type");
        frame.Layout(new(960, 540), 1);
        var list = frame.ExtractDrawList(new UiFrameContext(new(960, 540), 1, 1));
        Assert.True(list.Commands.Length > 0, "shell emits draw commands");
        Assert.True(list.TextRuns.Length >= 6, "shell emits text runs");
        foreach (var command in list.Commands.Span)
        {
            Assert.True(command.Clip.IsInside(new UiRect(0, 0, 960, 540)), "shell clip stays inside viewport");
        }
    }

    private static void PropertySourceRowsReuse()
    {
        var source = new PropertySource();
        var inspector = new ComponentInspector { Width = 320, Height = 240, PropertySource = source };
        var first = inspector.Rows.Children[0];
        var frame = new UiFrame(inspector);
        frame.Layout(new(320, 240), 1);
        var initial = frame.ExtractDrawList(new UiFrameContext(new(320, 240), 1, 1));
        Assert.True(initial.TextRuns.Length > 0, "inspector emits text runs");
        Assert.True(inspector.TrySetValue(1, "4.5", out var error) && error is null, "neutral source accepts editor value");
        Assert.True(ReferenceEquals(first, inspector.Rows.Children[0]), "source change keeps row identity");
        source.NotifyReset();
        Assert.True(ReferenceEquals(first, inspector.Rows.Children[0]), "reset keeps row identity");
        source.RemoveAt(2);
        Assert.Equal(2, inspector.Rows.Children.Count, "remove updates rows incrementally");
        if (inspector.Rows.Children[0] is not InspectorRow row)
        {
            throw new InvalidOperationException("Inspector row was not retained.");
        }

        Assert.Equal("Name", row.SchemaValue.Schema.Label, "row exposes neutral schema");
    }

    private static void DrawStorageStability()
    {
        var shell = new EditorShell { Width = 960, Height = 540 };
        var frame = new UiFrame(shell);
        frame.Layout(new(960, 540), 1);
        var list = frame.ExtractDrawList(new UiFrameContext(new(960, 540), 1, 1));
        var textVersions = list.TextRuns.ToArray();
        Assert.True(MemoryMarshal.TryGetArray(list.Commands, out ArraySegment<UiDrawCommand> first), "command storage available");
        for (var index = 0; index < 10; index++)
        {
            frame.Layout(new(960, 540), 1);
            var next = frame.ExtractDrawList(new UiFrameContext(new(960, 540), 1, (uint)(index + 2)));
            Assert.Equal(textVersions.Length, next.TextRuns.Length, "unchanged frame keeps text count");
            for (var textIndex = 0; textIndex < textVersions.Length; textIndex++)
            {
                Assert.Equal(textVersions[textIndex].Version, next.TextRuns.Span[textIndex].Version, "unchanged frame keeps text version");
            }
        }

        Assert.True(MemoryMarshal.TryGetArray(list.Commands, out ArraySegment<UiDrawCommand> second), "second command storage available");
        Assert.True(ReferenceEquals(first.Array, second.Array), "unchanged frame reuses draw storage");
    }

    private static void ShellOwnsSingleInspectorAndForwardsEdits()
    {
        var first = new PropertySource();
        var second = new PropertySource();
        var shell = new EditorShell { Width = 960, Height = 540, PropertySource = first };

        Assert.Equal(1, CountText(shell, "Hierarchy"), "shell owns the only hierarchy header");
        Assert.Equal(1, CountText(shell, "Viewport"), "shell owns the only viewport header");
        Assert.Equal(1, CountText(shell, "Component Inspector"), "shell owns the only inspector header");
        Assert.Equal(3, shell.Inspector.Rows.Children.Count, "shell forwards the initial source");

        shell.PropertySource = second;
        first.RemoveAt(0);
        Assert.Equal(3, shell.Inspector.Rows.Children.Count, "old source is detached");

        second.Replace(
            ("Other", "A", "A", "a", UiEditorKind.Text),
            ("Other", "B", "B", "b", UiEditorKind.Text));
        Assert.Equal(2, shell.Inspector.Rows.Children.Count, "source replacement removes stale rows");

        if (shell.Inspector.Rows.Children[0] is not InspectorRow textRow ||
            shell.Inspector.Rows.Children[1] is not InspectorRow secondRow)
        {
            throw new InvalidOperationException("Shell did not create inspector rows.");
        }

        textRow.TextEditor.SetText("Edited");
        Assert.Equal("Edited", second.GetValue(0).Value, "text edit reaches neutral source");
        second.RemoveAt(0);
        Assert.Equal("B", ((InspectorRow)shell.Inspector.Rows.Children[0]).SchemaValue.Schema.Label, "remove first restores source order");
        second.Replace(
            ("Other", "A", "A", "a", UiEditorKind.Text),
            ("Other", "B", "B", "b", UiEditorKind.Text),
            ("Other", "C", "C", "c", UiEditorKind.Text),
            ("Other", "D", "D", "d", UiEditorKind.Text));
        var preserved = shell.Inspector.Rows.Children[1];
        second.RemoveAt(2);
        Assert.Equal(3, shell.Inspector.Rows.Children.Count, "remove middle updates count");
        Assert.True(ReferenceEquals(preserved, shell.Inspector.Rows.Children[1]), "surviving row identity is preserved");

        second.Replace(
            ("Other", "Name", "Name", "a", UiEditorKind.Text),
            ("Other", "Speed", "Speed", 1f, UiEditorKind.Numeric));
        if (shell.Inspector.Rows.Children[1] is not InspectorRow numericRow)
        {
            throw new InvalidOperationException("Numeric row was not created.");
        }

        numericRow.NumericEditor.SetText("4.5");
        Assert.Equal(4.5d, second.GetValue(1).Value, "valid numeric edit reaches neutral source");
        numericRow.NumericEditor.SetText("invalid");
        Assert.Equal("Value is not a valid number.", shell.Inspector.DiagnosticText, "rejected edit is visible");
        Assert.Equal("Value is not a valid number.", numericRow.DiagnosticText, "row diagnostic is visible");
        Assert.Equal("4.5", numericRow.NumericEditor.Text, "rejected edit reverts the editor");
        second.RaiseChanged = false;
        numericRow.NumericEditor.SetText("6.5");
        Assert.Equal("Ready", shell.Inspector.DiagnosticText, "successful edit clears diagnostic");
        Assert.Equal(string.Empty, numericRow.DiagnosticText, "successful edit clears row diagnostic without Changed");
    }

    private static int CountText(IUiElement root, string text)
    {
        var count = root is TextBlock block && block.Text == text ? 1 : 0;
        foreach (var child in root.Children)
        {
            count += CountText(child, text);
        }

        return count;
    }
}
