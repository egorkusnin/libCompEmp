using libCompEmp;
using Xunit;
namespace libCompEmp.Tests;

public class EmployeeTests
{
    private (Repository, Company) SetupWithCompany() { var c = new ApplicationContext(); var r = new Repository(c); var f = new CEFactory(r); r.Factory = f; var comp = r.AddCompany("T")!; return (r, comp); }
    [Fact] public void AddEmployee_WithoutFactory_ReturnsNull() => Assert.Null(new Repository(new ApplicationContext()).AddEmployee("E", new Company("A", 1)));
    [Fact] public void AddEmployee_ByCompanyObject_ReturnsEmployee() { var (r, c) = SetupWithCompany(); Assert.NotNull(r.AddEmployee("E", c)); }
    [Fact] public void AddEmployee_ByCompanyId_ReturnsEmployee() { var (r, c) = SetupWithCompany(); Assert.NotNull(r.AddEmployee("E", c.Id)); }
    [Fact] public void AddEmployees_AddsAll() { var (r, c) = SetupWithCompany(); Assert.Equal(2, r.AddEmployees(new() { new("E1", 1, c.Id), new("E2", 2, c.Id) }, c)); }
    [Fact] public void GetEmployees_ReturnsAll() { var (r, c) = SetupWithCompany(); r.AddEmployee("E", c); Assert.Single(r.GetEmployees(c)); }
    [Fact] public void GetEmployee_ById_ReturnsEmployee() { var (r, c) = SetupWithCompany(); var e = r.AddEmployee("E", c)!; Assert.NotNull(r.GetEmployee(e.Id, c.Id)); }
    [Fact] public void GetEmployee_InvalidIds_ReturnsNull() { var (r, c) = SetupWithCompany(); Assert.Null(r.GetEmployee(99, c.Id)); Assert.Null(r.GetEmployee(1, 99)); }
    [Fact] public void UpdateEmployee_UpdatesName() { var (r, c) = SetupWithCompany(); var e = r.AddEmployee("E", c)!; e.Name = "E2"; r.UpdateEmployee(e, c); Assert.Equal("E2", c.Employees[0].Name); }
    [Fact] public void RemoveEmployee_DeletesFromCompany() { var (r, c) = SetupWithCompany(); var e = r.AddEmployee("E", c)!; r.RemoveEmployee(e, c); Assert.Empty(c.Employees); }
}