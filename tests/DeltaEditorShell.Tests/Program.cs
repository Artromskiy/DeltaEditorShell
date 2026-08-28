using DeltaEditorShell;
using Delta.XAML;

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

internal static class Program
{
    public static void Main()
    {
        var result = EditorShellLoader.LoadFrame(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "EditorShell.xaml")));
        Assert.True(result.Success, string.Join(Environment.NewLine, result.Diagnostics.ToArray().Select(static item => item.Message)));
        if (result.Root is not EditorShell shell)
        {
            throw new InvalidOperationException("EditorShell did not produce the canonical root.");
        }

        Assert.Equal(960f, shell.Width, "XAML width");
        Assert.Equal(540f, shell.Height, "XAML height");
        Assert.True(shell.Inspector is not null, "shell owns one concrete inspector placeholder");
        Assert.True(shell.Children.Count == 1, "shell content is retained once");
    }
}
