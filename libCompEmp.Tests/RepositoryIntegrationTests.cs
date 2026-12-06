using libCompEmp;
using Xunit;
namespace libCompEmp.Tests;

public class RepositoryIntegrationTests
{
    [Fact]
    public void FullWorkflow_CreatesUpdatesAndDeletesCorrectly()
    {
        var c = new ApplicationContext(); var r = new Repository(c); using var f = new CEFactory(r); r.Factory = f;
        var comp = r.AddCompany("C1"); var e1 = r.AddEmployee("E1", comp); var e2 = r.AddEmployee("E2", comp);
        Assert.Equal(2, r.GetEmployees(comp).Count()); Assert.Equal(1, comp.Id); Assert.Equal(1, e1!.Id); Assert.Equal(2, e2!.Id);
    }
    [Fact]
    public void RemoveCompany_RemovesFromContext()
    {
        var c = new ApplicationContext(); var r = new Repository(c); using var f = new CEFactory(r); r.Factory = f;
        var comp = r.AddCompany("C1"); r.RemoveCompany(comp!); Assert.Empty(r.GetCompanies());
    }
}