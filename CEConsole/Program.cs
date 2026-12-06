namespace CEConsole;

class Program
{
    static void Main()
    {
        var (context, repository, factory) = AppContextInitializer.Initialize();
        using (context)
        using (factory) { new Menu(repository).Run(); }
    }
}