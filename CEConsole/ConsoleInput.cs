namespace CEConsole;

public static class ConsoleInput
{
    public static string ReadString(string prompt)
    {
        Console.Write(prompt);
        string? input = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(input)) throw new ArgumentException("Ввод не может быть пустым.");
        return input;
    }
    public static int ReadInt(string prompt)
    {
        Console.Write(prompt);
        if (int.TryParse(Console.ReadLine(), out int result)) return result;
        throw new FormatException("Введено не число.");
    }
}