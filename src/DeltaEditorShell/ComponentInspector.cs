using System.Globalization;
using DeltaXAML.Abstractions;
using DeltaXAML.Core;

using UiDirtyFlags = DeltaXAML.Abstractions.UiDirtyMask;

namespace DeltaEditorShell;

public sealed class ComponentInspector : ContentControl
{
    private readonly StackPanel _root = new() { Orientation = UiOrientation.Vertical };
    private readonly Border _toolbar = new();
    private readonly Grid _body = new();
    private readonly Border _hierarchy = new();
    private readonly Border _viewport = new();
    private readonly ScrollViewer _scroll = new();
    private readonly StackPanel _rows = new() { Orientation = UiOrientation.Vertical };
    private readonly Border _status = new();
    private readonly Dictionary<string, InspectorRow> _rowByKey = new(StringComparer.Ordinal);
    private readonly List<string> _activeKeys = new();
    private IUiPropertySource? _source;

    public ComponentInspector()
    {
        StyleKey = "ShellRoot";
        _toolbar.StyleKey = "Toolbar";
        _hierarchy.StyleKey = "Sidebar";
        _viewport.StyleKey = "Inspector";
        _status.StyleKey = "Status";
        var toolbarRow = new StackPanel { Orientation = UiOrientation.Horizontal };
        toolbarRow.Add(new TextBlock { Text = "Component Inspector", StyleKey = "Title", AutomationName = "Inspector Title" });
        toolbarRow.Add(new TextBlock { Text = "live retained UI", StyleKey = "Muted", AutomationName = "Inspector Subtitle" });
        _toolbar.Add(toolbarRow);
        var hierarchyContent = new StackPanel { Orientation = UiOrientation.Vertical };
        hierarchyContent.Add(new TextBlock { Text = "Hierarchy", StyleKey = "Title" });
        hierarchyContent.Add(new TextBlock { Text = "Placeholder tree", StyleKey = "Muted" });
        _hierarchy.Add(hierarchyContent);
        var viewportContent = new StackPanel { Orientation = UiOrientation.Vertical };
        viewportContent.Add(new TextBlock { Text = "Viewport", StyleKey = "Title" });
        viewportContent.Add(new TextBlock { Text = "Renderer-neutral scene placeholder", StyleKey = "Muted" });
        _viewport.Add(viewportContent);
        _scroll.Content = _rows;
        _body.SetColumns(GridLength.Fixed(220), GridLength.Star(), GridLength.Fixed(280));
        _body.SetRows(GridLength.Star());
        _body.Add(_hierarchy);
        _body.Add(_viewport);
        _body.Add(_scroll);
        _status.Add(new TextBlock { Text = "Ready", StyleKey = "Muted", AutomationName = "Diagnostics" });
        _root.Add(_toolbar);
        _root.Add(_body);
        _root.Add(_status);
        Content = _root;
    }

    public IUiElement Rows => _rows;

    public IUiPropertySource? PropertySource
    {
        get => _source;
        set
        {
            if (_source is not null)
            {
                _source.Changed -= OnSourceChanged;
            }

            _source = value;
            if (_source is not null)
            {
                _source.Changed += OnSourceChanged;
            }

            Refresh(new UiPropertySourceChange(UiPropertySourceChangeKind.Reset, 0, _source?.Count ?? 0));
        }
    }

    public void Refresh() => Refresh(new UiPropertySourceChange(UiPropertySourceChangeKind.Reset, 0, _source?.Count ?? 0));

    public bool TrySetValue(int index, object? value, out string? diagnostic)
    {
        if (_source is null)
        {
            diagnostic = "A property source is required.";
            return false;
        }

        return _source.TrySet(index, value, out diagnostic);
    }

    private void OnSourceChanged(object? sender, UiPropertySourceChangeEventArgs args) => Refresh(args.Change);

    private void Refresh(UiPropertySourceChange change)
    {
        if (_source is null)
        {
            _rows.ClearChildren();
            _rowByKey.Clear();
            _activeKeys.Clear();
            return;
        }

        switch (change.Kind)
        {
            case UiPropertySourceChangeKind.Reset:
                SyncAll();
                break;
            case UiPropertySourceChangeKind.Add:
            case UiPropertySourceChangeKind.Remove:
            case UiPropertySourceChangeKind.Change:
                SyncRange(change.Index, change.Count);
                break;
        }

        CleanupRemovedFocus(change);
        Invalidate(UiDirtyFlags.Tree | UiDirtyFlags.Measure | UiDirtyFlags.Visual);
    }

    private void SyncAll()
    {
        var source = RequireSource();
        _activeKeys.Clear();
        for (var index = 0; index < source.Count; index++)
        {
            ApplyValue(index);
        }

        Trim(source.Count);
    }

    private void SyncRange(int index, int count)
    {
        var source = RequireSource();
        index = Math.Max(0, index);
        count = Math.Max(0, count);
        for (var current = index; current < Math.Min(source.Count, index + count); current++)
        {
            ApplyValue(current);
        }

        if (index == 0 && _activeKeys.Count == 0 && source.Count > 0)
        {
            SyncAll();
        }

        Trim(source.Count);
    }

    private void ApplyValue(int index)
    {
        var value = RequireSource().GetValue(index);
        var key = $"{value.Schema.ComponentKey}:{value.Schema.FieldKey}";
        if (!_rowByKey.TryGetValue(key, out var row))
        {
            row = new InspectorRow();
            _rowByKey[key] = row;
            _rows.Add(row);
        }

        row.Apply(value);
        if (index >= _activeKeys.Count)
        {
            _activeKeys.Add(key);
        }
        else
        {
            _activeKeys[index] = key;
        }
    }

    private IUiPropertySource RequireSource() => _source ?? throw new InvalidOperationException("A property source is required.");

    private void Trim(int count)
    {
        while (_activeKeys.Count > count)
        {
            var removed = _activeKeys[^1];
            _activeKeys.RemoveAt(_activeKeys.Count - 1);
            if (_rowByKey.Remove(removed, out var row))
            {
                _rows.Remove(row);
            }
        }
    }

    private void CleanupRemovedFocus(UiPropertySourceChange change)
    {
        if (change.Kind != UiPropertySourceChangeKind.Remove || change.Count == 0)
        {
            return;
        }

        foreach (var row in _rowByKey.Values)
        {
            if (row.ActiveEditor is UiElement editor && editor.IsFocused)
            {
                editor.SetFocused(false);
            }
        }
    }
}

public sealed class InspectorRow : Border
{
    private readonly StackPanel _grid = new() { Orientation = UiOrientation.Horizontal };
    private readonly TextBlock _label = new();
    private readonly TextBlock _value = new();
    private readonly TextBlock _diagnostic = new() { StyleKey = "Muted" };
    private readonly TextBox _editor = new() { Focusable = true };
    private readonly NumericEditor _numeric = new() { Focusable = true };

    public InspectorRow()
    {
        StyleKey = "InspectorRow";
        Padding = new UiThickness(6, 4, 6, 4);
        _grid.Add(_label);
        _grid.Add(_value);
        _grid.Add(_diagnostic);
        _grid.Add(_editor);
        _grid.Add(_numeric);
        Add(_grid);
    }

    public UiSchemaValue SchemaValue { get; private set; }
    public IUiElement ActiveEditor => SchemaValue.Schema.EditorKind == UiEditorKind.Numeric ? _numeric : _editor;

    public void Apply(UiSchemaValue value)
    {
        var previous = SchemaValue;
        SchemaValue = value;
        var valueText = Convert.ToString(value.Value, CultureInfo.InvariantCulture) ?? string.Empty;
        AutomationName = value.Schema.Label;
        AutomationRole = value.Schema.EditorKind switch
        {
            UiEditorKind.Numeric => UiAutomationRole.NumericEditor,
            UiEditorKind.Text => UiAutomationRole.TextBox,
            _ => UiAutomationRole.Unknown,
        };
        if (!string.Equals(previous.Schema.Label, value.Schema.Label, StringComparison.Ordinal))
        {
            _label.Text = value.Schema.Label;
        }

        _value.Visibility = UiVisibility.Collapsed;
        _diagnostic.Text = string.Empty;
        var numeric = value.Schema.EditorKind == UiEditorKind.Numeric;
        if (numeric)
        {
            if (!string.Equals(Convert.ToString(previous.Value, CultureInfo.InvariantCulture), valueText, StringComparison.Ordinal))
            {
                _numeric.Initialize(ParseNumeric(valueText));
            }

            _numeric.Visibility = UiVisibility.Visible;
            _editor.Visibility = UiVisibility.Collapsed;
        }
        else
        {
            if (!string.Equals(Convert.ToString(previous.Value, CultureInfo.InvariantCulture), valueText, StringComparison.Ordinal))
            {
                _editor.SetText(valueText, false);
            }

            _editor.Visibility = UiVisibility.Visible;
            _numeric.Visibility = UiVisibility.Collapsed;
        }
    }

    private static double ParseNumeric(string text) => double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var value) ? value : 0;
}
