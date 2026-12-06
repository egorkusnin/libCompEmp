using libCompEmp;
namespace CEConsole;

public static class AppContextInitializer
{
    public static (ApplicationContext, Repository, CEFactory) Initialize()
    {
        var context = new ApplicationContext();
        var repository = new Repository(context);
        var factory = new CEFactory(repository);
        repository.Factory = factory;
        return (context, repository, factory);
    }
}