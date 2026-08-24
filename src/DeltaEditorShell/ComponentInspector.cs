using System.Globalization;
using DeltaXAML.Abstractions;
using DeltaXAML.Core;

using UiDirtyFlags = DeltaXAML.Abstractions.UiDirtyMask;

namespace DeltaEditorShell;

public sealed class ComponentInspector : ContentControl
{
    private readonly StackPanel _root = new() { Orientation = UiOrientation.Vertical };
    private readonly Border _header = new();
    private readonly ScrollViewer _scroll = new();
    private readonly StackPanel _rows = new() { Orientation = UiOrientation.Vertical };
    private readonly TextBlock _status = new() { StyleKey = "Muted", AutomationName = "Diagnostics" };
    private readonly Dictionary<string, InspectorRow> _rowByKey = new(StringComparer.Ordinal);
    private readonly List<string> _activeKeys = new();
    private IUiPropertySource? _source;

    public ComponentInspector()
    {
        StyleKey = "ShellRoot";
        _header.StyleKey = "InspectorHeader";
        var toolbarRow = new StackPanel { Orientation = UiOrientation.Horizontal };
        toolbarRow.Add(new TextBlock { Text = "Component Inspector", StyleKey = "Title", AutomationName = "Inspector Title" });
        toolbarRow.Add(new TextBlock { Text = "live retained UI", StyleKey = "Muted", AutomationName = "Inspector Subtitle" });
        _header.Add(toolbarRow);
        _scroll.Content = _rows;
        _status.Text = "Ready";
        _root.Add(_header);
        _root.Add(_scroll);
        _root.Add(_status);
        Content = _root;
    }

    public IUiElement Rows => _rows;
    public string DiagnosticText => _status.Text;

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
            case UiPropertySourceChangeKind.Add:
            case UiPropertySourceChangeKind.Remove:
                ReconcileAll();
                break;
            case UiPropertySourceChangeKind.Change:
                RefreshChanged(change.Index);
                break;
        }

        Invalidate(UiDirtyFlags.Tree | UiDirtyFlags.Measure | UiDirtyFlags.Visual);
    }

    private void ReconcileAll()
    {
        var source = RequireSource();
        var nextKeys = new List<string>(source.Count);
        var nextRows = new List<InspectorRow>(source.Count);
        for (var index = 0; index < source.Count; index++)
        {
            var value = source.GetValue(index);
            var key = $"{value.Schema.ComponentKey}:{value.Schema.FieldKey}";
            if (!_rowByKey.TryGetValue(key, out var row))
            {
                row = new InspectorRow();
            }

            row.Bind(source, index, value, SetDiagnostic);
            nextKeys.Add(key);
            nextRows.Add(row);
        }

        foreach (var row in _rowByKey.Values)
        {
            if (!nextRows.Contains(row) && row.ActiveEditor is UiElement editor && editor.IsFocused)
            {
                editor.SetFocused(false);
            }
        }

        _rows.ClearChildren();
        _rowByKey.Clear();
        _activeKeys.Clear();
        for (var index = 0; index < nextRows.Count; index++)
        {
            var row = nextRows[index];
            _rowByKey[nextKeys[index]] = row;
            _activeKeys.Add(nextKeys[index]);
            _rows.Add(row);
        }
    }

    private void RefreshChanged(int index)
    {
        var source = RequireSource();
        if ((uint)index >= (uint)source.Count || (uint)index >= (uint)_activeKeys.Count)
        {
            ReconcileAll();
            return;
        }

        var value = source.GetValue(index);
        var key = $"{value.Schema.ComponentKey}:{value.Schema.FieldKey}";
        if (!string.Equals(_activeKeys[index], key, StringComparison.Ordinal) || !_rowByKey.TryGetValue(key, out var row))
        {
            ReconcileAll();
            return;
        }

        row.Bind(source, index, value, SetDiagnostic);
    }

    private IUiPropertySource RequireSource() => _source ?? throw new InvalidOperationException("A property source is required.");

    private void SetDiagnostic(string? diagnostic)
    {
        _status.Text = string.IsNullOrEmpty(diagnostic) ? "Ready" : diagnostic;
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
    private IUiPropertySource? _source;
    private Action<string?>? _setDiagnostic;
    private int _index = -1;
    private bool _updating;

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
        _editor.TextChanged += OnTextChanged;
        _numeric.TextChanged += OnNumericChanged;
    }

    public UiSchemaValue SchemaValue { get; private set; }
    public IUiElement ActiveEditor => SchemaValue.Schema.EditorKind == UiEditorKind.Numeric ? _numeric : _editor;

    public TextBox TextEditor => _editor;
    public NumericEditor NumericEditor => _numeric;
    public string DiagnosticText => _diagnostic.Text;

    public void Bind(IUiPropertySource source, int index, UiSchemaValue value, Action<string?> setDiagnostic)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(setDiagnostic);
        _source = source;
        _index = index;
        _setDiagnostic = setDiagnostic;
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
        _editor.IsEnabled = !value.Schema.IsReadOnly;
        _numeric.IsEnabled = !value.Schema.IsReadOnly;
        _updating = true;
        try
        {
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
        finally
        {
            _updating = false;
        }
    }

    private void OnTextChanged(object? sender, TextChangedEventArgs args)
    {
        if (_updating || _source is null || _index < 0 || SchemaValue.Schema.EditorKind != UiEditorKind.Text)
        {
            return;
        }

        TrySet(args.Text, _editor);
    }

    private void OnNumericChanged(object? sender, TextChangedEventArgs args)
    {
        if (_updating || _source is null || _index < 0 || SchemaValue.Schema.EditorKind != UiEditorKind.Numeric)
        {
            return;
        }

        if (!double.TryParse(args.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out var value))
        {
            Reject("Value is not a valid number.", _numeric);
            return;
        }

        TrySet(ToNumericValue(value), _numeric);
    }

    private void TrySet(object value, TextBox editor)
    {
        var previous = Convert.ToString(SchemaValue.Value, CultureInfo.InvariantCulture) ?? string.Empty;
        string? diagnostic = null;
        if (_source is not null && _source.TrySet(_index, value, out diagnostic))
        {
            _diagnostic.Text = string.Empty;
            _setDiagnostic?.Invoke(null);
            return;
        }

        Reject(diagnostic ?? "The value was rejected.", editor, previous);
    }

    private void Reject(string diagnostic, TextBox editor, string? previous = null)
    {
        _diagnostic.Text = diagnostic;
        _setDiagnostic?.Invoke(diagnostic);
        _updating = true;
        editor.SetText(previous ?? (Convert.ToString(SchemaValue.Value, CultureInfo.InvariantCulture) ?? string.Empty), false);
        _updating = false;
    }

    private object ToNumericValue(double value)
        => SchemaValue.Value switch
        {
            float => (float)value,
            decimal => (decimal)value,
            int => (int)value,
            uint => (uint)value,
            long => (long)value,
            ulong => (ulong)value,
            short => (short)value,
            ushort => (ushort)value,
            byte => (byte)value,
            sbyte => (sbyte)value,
            _ => value,
        };

    private static double ParseNumeric(string text) => double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var value) ? value : 0;
}
