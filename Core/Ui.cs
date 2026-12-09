namespace AiLearning.Core;

/// <summary>Tiny console helpers so lesson code stays focused on AI concepts.</summary>
public static class Ui
{
    public static void Header(string text)
    {
        Console.WriteLine();
        Write(new string('=', 60), ConsoleColor.DarkCyan);
        Write("  " + text, ConsoleColor.Cyan);
        Write(new string('=', 60), ConsoleColor.DarkCyan);
    }

    public static void Step(string text) => Write($"\n>> {text}", ConsoleColor.Yellow);
    public static void Info(string text) => Write(text, ConsoleColor.Gray);
    public static void Dim(string text) => Write(text, ConsoleColor.DarkGray);
    public static void Error(string text) => Write(text, ConsoleColor.Red);
    public static void Ai(string text) => Write(text, ConsoleColor.Green);

    public static void AiInline(string text)
    {
        var old = Console.ForegroundColor;
        Console.ForegroundColor = ConsoleColor.Green;
        Console.Write(text);
        Console.ForegroundColor = old;
    }

    /// <summary>Prompt the user; return the default when they just press Enter.</summary>
    public static string Ask(string prompt, string? defaultValue = null)
    {
        var old = Console.ForegroundColor;
        Console.ForegroundColor = ConsoleColor.White;
        Console.Write(defaultValue is null ? $"{prompt}: " : $"{prompt} [{defaultValue}]: ");
        Console.ForegroundColor = old;
        var input = Console.ReadLine()?.Trim();
        return string.IsNullOrEmpty(input) ? defaultValue ?? "" : input;
    }

    private static void Write(string text, ConsoleColor color)
    {
        var old = Console.ForegroundColor;
        Console.ForegroundColor = color;
        Console.WriteLine(text);
        Console.ForegroundColor = old;
    }
}
