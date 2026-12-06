using libCompEmp;
using Xunit;
namespace libCompEmp.Tests;

public class CompanyTests
{
    private (Repository, CEFactory) Setup() { var c = new ApplicationContext(); var r = new Repository(c); var f = new CEFactory(r); r.Factory = f; return (r, f); }
    [Fact] public void AddCompany_WithoutFactory_ReturnsNull() => Assert.Null(new Repository(new ApplicationContext()).AddCompany("T"));
    [Fact] public void AddCompany_WithFactory_ReturnsCompany() { var (r, _) = Setup(); Assert.NotNull(r.AddCompany("T")); }
    [Fact] public void AddCompanies_AddsAll() { var (r, _) = Setup(); Assert.Equal(2, r.AddCompanies(new() { new("A", 1), new("B", 2) })); }
    [Fact] public void GetCompanies_ReturnsAll() { var (r, _) = Setup(); r.AddCompany("A"); r.AddCompany("B"); Assert.Equal(2, r.GetCompanies().Count()); }
    [Fact] public void GetCompany_ById_ReturnsCompany() { var (r, _) = Setup(); var c = r.AddCompany("A"); Assert.NotNull(r.GetCompany(c!.Id)); }
    [Fact] public void GetCompany_InvalidId_ReturnsNull() { var (r, _) = Setup(); Assert.Null(r.GetCompany(99)); }
    [Fact] public void UpdateCompany_UpdatesName() { var (r, _) = Setup(); var c = r.AddCompany("A")!; c.Name = "B"; r.UpdateCompany(c); Assert.Equal("B", r.GetCompany(c.Id)!.Name); }
    [Fact] public void RemoveCompany_DeletesFromContext() { var (r, _) = Setup(); var c = r.AddCompany("A")!; r.RemoveCompany(c); Assert.Null(r.GetCompany(c.Id)); }
}